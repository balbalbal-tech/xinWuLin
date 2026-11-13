"""Read preserved controlled evidence and exact source slices. Never starts .NET."""
from pathlib import Path
import argparse,copy,hashlib,json
import compare_runs
ROOT=Path(__file__).resolve().parent
PINNED={'Program.cs': 'fa2b2effaaa44ed5acd856c3adacfee0c96de3d66f18ceb1345bdefc6131ac69', 'GlobalUsings.cs': 'c647a78bda483374e7b4335330661626974f55246653f6662ed4ae3ad59e6d48', 'ControlledDeclarations.cs': '57ab45c421ebbab4beacc170e7f2251782da369a726d61675e1e5c3997b10fa0', 'NewConfiguredPortalFeedback.cs': 'b8ac1c1f6f5eaadee871f5f7221cd9920f835a91cea18c71a26ed4826b5a250c', 'baseline/ControlledPortalSelection.cs': '4fc4bf5f7d50ef6362ba1622e1705c745bebd5220c8d02ff6cbdd6bb1ef3073f', 'candidate/ControlledPortalSelection.cs': '2008ffd881f6e1f2669d9c08b819dfde6ed52ece49f5d28f507c15a54b17a7e5', 'compare_runs.py': 'cc86217850c4aa243dbd71e70d0addc851a772293de88f8a811e45a20c23e655', 'runtimeconfig.json': 'ef12e78685ddf1834ed7949bbaae1aa908165e247ae02464afab667fcf02ce60'}
def digest(b):return hashlib.sha256(b).hexdigest()
def method(text,name):
 start=text.index("    private void "+name+"(");opening=text.index("{",start);depth=0
 for i in range(opening,len(text)):
  if text[i]=="{":depth+=1
  if text[i]=="}":
   depth-=1
   if depth==0:return text[start:i+1]+"\n"
 raise AssertionError(name)
def verify(root,repo=None,strict_publication=False,record=None):
 for name,h in PINNED.items():assert digest((root/name).read_bytes())==h,"actual source identity: "+name
 b=json.loads((root/"SOURCE-BINDINGS.json").read_text())
 before=(root/"baseline/ControlledPortalSelection.cs").read_text();after=(root/"candidate/ControlledPortalSelection.cs").read_text()
 assert before.replace(b["old_predicate"],b["new_predicate"])==after
 for version,host in[("baseline",before),("candidate",after)]:
  for name,body in b["baseline_methods"].items():
   expected=body.replace(b["old_predicate"],b["new_predicate"])if version=="candidate"else body
   assert method(host,name)==expected,"exact real method: "+name
  for key in["command_clear_fragment","cancel_branch","retirement_fragment"]:assert b[key]in host
 dto=(root/"ControlledDeclarations.cs").read_text()
 for declaration in b["declarations"].values():assert declaration in dto
 r=json.loads((root/"RECORDED.json").read_text())if record is None else record
 assert r["schema"]=="portal-newer-selection-controlled-record-v1"and r["status"]=="PASSED"
 assert r["source_sha256"]==PINNED and r["scope"]=="exact-method controlled BCL fixture only"
 assert [x["name"]for x in r["stages"]]==["baseline-csc","baseline-run","candidate-csc","candidate-run"]
 for x in r["files"]:
  p=Path(x["path"]);assert not p.is_absolute()and".."not in p.parts
  data=(root/p).read_bytes();assert digest(data)==x["sha256"]and len(data)==x["bytes"],"recorded file: "+str(p)
 for x in r["stages"]:
  assert x["exit_code"]==0 and x["process_group_closed"]is True and x["termination_reason"]is None
  for kind in["stdout","stderr"]:
   name="actual/"+x["name"]+"."+kind+".log";assert x[kind]["path"]==name
   data=(root/name).read_bytes();assert len(data)==x[kind]["bytes"]and digest(data)==x[kind]["sha256"]
   if kind=="stderr"or x["name"].endswith("csc"):assert not data
 actual=compare_runs.compare(compare_runs.read(root/"actual/baseline-run.stdout.log"),compare_runs.read(root/"actual/candidate-run.stdout.log"))
 assert actual==json.loads((root/"actual/MATRIX-COMPARISON.json").read_text())==r["comparison"]
 if repo is not None:
  main=(repo/"client/Business/New_ConfiguredWorldMain.cs").read_bytes();text=main.decode()
  assert text.count(b["new_predicate"])==1 and b["old_predicate"]not in text
  for name,body in b["baseline_methods"].items():assert method(text,name)==body.replace(b["old_predicate"],b["new_predicate"]),"current production method: "+name
  assert text.count(b["command_clear_fragment"])==1 and b["cancel_branch"]in text
  assert text.count("if(changed){"+b["retirement_fragment"]+"roster.Clear();")==1
  if strict_publication:assert digest(main)==b["publication_candidate_main_sha256"],"exact publication Main (not a later revision)"
 return dict(status="PRESERVED_CONTROLLED_PORTAL_SELECTION_RECORDS_VERIFIED",groups=6,snapshots_each=14,baseline_gap=True,candidate_queues_return=True,production_methods_checked=repo is not None,strict_publication_main_checked=strict_publication,new_CSharp_execution=False,real_Main=False,server_or_Godot=False)
def selftest(root):
 original=json.loads((root/"RECORDED.json").read_text());verify(root)
 mutations=[]
 a=copy.deepcopy(original);a["stages"][0]["exit_code"]=1;mutations.append(a)
 a=copy.deepcopy(original);a["stages"][1]["process_group_closed"]=False;mutations.append(a)
 a=copy.deepcopy(original);a["comparison"]["groups"]=7;mutations.append(a)
 a=copy.deepcopy(original);a["files"][0]["sha256"]="0"*64;mutations.append(a)
 for a in mutations:
  try:verify(root,record=a)
  except AssertionError:pass
  else:raise AssertionError("bad record accepted")
 return dict(record_negative_models=4,new_CSharp_execution=False)
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("--repo",type=Path);p.add_argument("--strict-publication-main",action="store_true");p.add_argument("--self-test",action="store_true");a=p.parse_args()
 assert not a.strict_publication_main or a.repo is not None
 result=verify(ROOT,a.repo,a.strict_publication_main)
 if a.self_test:result.update(selftest(ROOT))
 print(json.dumps(result,indent=2))
