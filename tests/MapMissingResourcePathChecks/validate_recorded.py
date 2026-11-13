"""Read-only recorded evidence and exact throw-source validation; never starts a process."""
from pathlib import Path
import argparse,copy,hashlib,json,runpy
ROOT=Path(__file__).resolve().parent
def h(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,r):assert p.stat().st_size==r["bytes"] and h(p)==r["sha256"],str(p)
def validate(r,root):
 assert r["status"]=="PASSED_CONTROLLED_BCL" and r["runtime_scope"]=="exact throws and recovery predicate only"
 assert r["seconds"]==2.065 and r["full_MapLoader_Main_Godot_resource_IO"] is False
 expected=["baseline-csc","baseline-run","candidate-csc","candidate-run"]
 assert [c["name"]for c in r["stages"]]==expected
 for c in r["stages"]:
  assert c["exit_code"]==0 and c["process_group_closed"] is True and c["termination_reason"] is None
  assert 0<=c["seconds"]<=(30 if c["name"].endswith("-csc")else 15)
  for k in ["stdout","stderr"]:
   assert c[k]["path"]=="recorded/"+c["name"]+"."+k+".log"
   check(root/c[k]["path"],c[k])
   if k=="stderr"or c["name"].endswith("-csc"):assert c[k]["bytes"]==0
 names=["MapMissingPath.Before.Checks.dll","MapMissingPath.Before.Checks.pdb","MapMissingPath.Candidate.Checks.dll","MapMissingPath.Candidate.Checks.pdb"]
 assert [x["name"]for x in r["artifacts"]]==names
 for a in r["artifacts"]:assert a["bytes"]>0 and len(a["sha256"])==64
 assert r["stages"][1]["executed_input_sha256"]==r["artifacts"][0]["sha256"]
 assert r["stages"][3]["executed_input_sha256"]==r["artifacts"][2]["sha256"]
 assert r["stages"][0]["executed_input_sha256"]==r["stages"][2]["executed_input_sha256"]
 assert [x["path"]for x in r["fixture_inputs"]]==["Program.cs","RecoveryFilter.cs","baseline/ControlledThrows.cs","candidate/ControlledThrows.cs","runtimeconfig.json"]
 for x in r["fixture_inputs"]:check(root/x["path"],x)
 m=runpy.run_path(str(root/"compare_runs.py"))
 result=m["compare"](m["read"](root/"recorded/baseline-run.stdout.log"),m["read"](root/"recorded/candidate-run.stdout.log"))
 assert result==json.loads((root/"recorded/MATRIX-COMPARISON.json").read_text())==r["comparison"]
 return result
def source(root,repo=None):
 b=json.loads((root/"SOURCE-BINDINGS.json").read_text())
 assert b["baseline_loader_sha256"]=="81471e953fc4fcae4b621cbb0790c4ecba66fa88ff569837a413efc95c37407f"
 assert b["candidate_loader_sha256"]=="156e3a20f403777448c8425ddfe530cfb10aee20bcd184d1da50a233d6570a68"
 before=(root/"baseline/ControlledThrows.cs").read_text();after=(root/"candidate/ControlledThrows.cs").read_text()
 expected=before
 for x in b["sites"]:
  assert before.count("throw "+x["old"]+";")==after.count("throw "+x["new"]+";")==1
  expected=expected.replace(x["old"],x["new"])
 assert expected==after and b["recovery_predicate"]in(root/"RecoveryFilter.cs").read_text()
 if repo is not None:
  loader=repo/"client/World/MapLoader.cs";assert h(loader)==b["candidate_loader_sha256"]
  text=loader.read_text()
  for x in b["sites"]:
   assert text.count("throw "+x["new"]+";")==1
   text=text.replace(x["new"],x["old"])
  assert hashlib.sha256(text.encode()).hexdigest()==b["baseline_loader_sha256"]
  assert hashlib.sha1(b"blob "+str(len(text.encode())).encode()+b"\0"+text.encode()).hexdigest()==b["loader_blob"]
  main=(repo/"client/Business/New_ConfiguredWorldMain.cs").read_text()
  for fragment in b["display_chain"]["exact_fragments"]:assert fragment in main
  assert b["recovery_predicate"]in(repo/"client/Business/New_ConfiguredWorldClientInputs.cs").read_text()
 return {"exact_throw_sites":5,"production_and_display_fragments_checked":repo is not None,"UI_or_retry_executed":False}
def verify(root=ROOT,repo=None,selftest=False):
 r=json.loads((root/"RECORDED.json").read_text());result=validate(r,root);binding=source(root,repo);n=0
 if selftest:
  mutations=[]
  for key,value in [("exit_code",1),("process_group_closed",False),("termination_reason","timeout")]:
   x=copy.deepcopy(r);x["stages"][0][key]=value;mutations.append(x)
  x=copy.deepcopy(r);x["artifacts"][0]["sha256"]="0"*64;mutations.append(x)
  x=copy.deepcopy(r);x["fixture_inputs"][0]["sha256"]="0"*64;mutations.append(x)
  for x in mutations:
   try:validate(x,root)
   except AssertionError:n+=1
   else:raise AssertionError("invalid record accepted")
 return dict(status="RECORDED_BCL_VERIFIED",comparison=result,source=binding,record_negative_models=n,new_CSharp_execution=False)
if __name__=="__main__":
 a=argparse.ArgumentParser(description=__doc__);a.add_argument("--repo",type=Path);a.add_argument("--self-test",action="store_true");args=a.parse_args()
 print(json.dumps(verify(repo=args.repo,selftest=args.self_test),indent=2))
