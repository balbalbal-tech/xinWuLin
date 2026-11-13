"""Read preserved evidence and source relations only. Never starts .NET."""
from pathlib import Path
import argparse,copy,hashlib,json
import compare_runs
ROOT=Path(__file__).resolve().parent
PINNED={'GlobalUsings.cs': '1aa6d530d0d47131aeb83299b6b6166aca830d1405d2e17cb1e8a196995ddef8', 'ControlledDeclarations.cs': '1bf92f7e105147e2f4ddd9b6b0ede5a5f8d49380e3403c4611f3e44da873bbbe', 'NewConfiguredWorldStopProtocol.cs': 'c24f2da786ada31858f8bd034796f0900c36f4e6dda481ecdef784f9fd4570c8', 'NewConfiguredPortalFeedback.cs': 'b8ac1c1f6f5eaadee871f5f7221cd9920f835a91cea18c71a26ed4826b5a250c', 'Program.cs': '8bfaf17735408ab5ce2653670f8ef4d6d89ee0e83cf6b39427b5b992af0aea8f', 'baseline/ControlledStopReceipt.cs': 'c9491598dc3ae6084fe00845d711f92b55c5300447fcea6b0befbb1b8fffabff', 'candidate/ControlledStopReceipt.cs': '9267c32e7384cbc4de012a046978bcd7e85296c96e0d210953cddf59b26f9bfc', 'runtimeconfig.json': 'ef12e78685ddf1834ed7949bbaae1aa908165e247ae02464afab667fcf02ce60', 'compare_runs.py': 'd883e1f6433d9b2fd57bf0c795374dbb3c451c26c6e1bdc7a20bfd6691d80b50'}
ARTIFACTS=[{'filename': 'StopReceipt.Before.Checks.dll', 'sha256': '63de8e1ca123b1009522a1c766cd506c546985cc9fa45039baecdc22075e5174', 'bytes': 52736}, {'filename': 'StopReceipt.Before.Checks.pdb', 'sha256': 'ee5450af6101136e21bc1ead587633397516ae51c780e22f9afc08aa3b64afa9', 'bytes': 25560}, {'filename': 'StopReceipt.Candidate.Checks.dll', 'sha256': '467a3b9dd09bd8564f8366f1b3c3c86965c8bc1561f816aaa3dedb8edfe7847c', 'bytes': 52736}, {'filename': 'StopReceipt.Candidate.Checks.pdb', 'sha256': 'd52b8747fb153fa462942e11ac3ac2f80153487f2187cd7223d1cac59b7693e3', 'bytes': 25536}]
def digest(b):return hashlib.sha256(b).hexdigest()
def body(text,mark):
 start=text.index(mark);opening=text.index("{",start);depth=0
 for i in range(opening,len(text)):
  if text[i]=="{":depth+=1
  if text[i]=="}":
   depth-=1
   if depth==0:return text[start:i+1]+"\n"
 raise AssertionError(mark)
def verify(root,repo=None,record=None,sources=None):
 for name,h in PINNED.items():assert digest((root/name).read_bytes())==h,"actual source: "+name
 b=json.loads((root/"SOURCE-BINDINGS.json").read_text())
 assert b["source_sha256"]==PINNED
 before=(root/"baseline/ControlledStopReceipt.cs").read_text()
 after=(root/"candidate/ControlledStopReceipt.cs").read_text()
 assert before.count(b["old"])==1 and before.replace(b["old"],b["new"])==after
 for name,method in b["methods"].items():
  for text,version in [(before,"baseline"),(after,"candidate")]:
   expected=method.replace(b["old"],b["new"])if version=="candidate"else method
   assert body(text,"    private void "+name+"(")==expected
 for text in [before,after]:assert text.count(b["command_clear"])==1
 r=json.loads((root/"RECORDED.json").read_text())if record is None else record
 assert r["schema"]=="explorer-stop-receipt-controlled-record-v1"and r["status"]=="PASSED"
 assert r["source_sha256"]==PINNED and r["artifacts"]==ARTIFACTS
 assert r["original_receipt_sha256"]=="e652e2df2ac73d1e981e424e59926cf3e803d5badf691144b840fdcf79e30cdc"
 assert [x["name"]for x in r["stages"]]==["baseline-csc","baseline-run","candidate-csc","candidate-run"]
 for x in r["files"]:
  path=Path(x["path"]);assert not path.is_absolute()and".."not in path.parts
  data=(root/path).read_bytes();assert digest(data)==x["sha256"]and len(data)==x["bytes"]
 for x in r["stages"]:
  assert x["exit_code"]==0 and x["termination_reason"]is None and x["process_group_closed"]is True
  for kind in ["stdout","stderr"]:
   expected="actual/"+x["name"]+"."+kind+".log";assert x[kind]["path"]==expected
   data=(root/expected).read_bytes();assert digest(data)==x[kind]["sha256"]and len(data)==x[kind]["bytes"]
   if kind=="stderr"or x["name"].endswith("-csc"):assert not data
 assert r["stages"][1]["executed_input_sha256"]==ARTIFACTS[0]["sha256"]
 assert r["stages"][3]["executed_input_sha256"]==ARTIFACTS[2]["sha256"]
 matrix=compare_runs.compare(compare_runs.read(root/"actual/baseline-run.stdout.log"),compare_runs.read(root/"actual/candidate-run.stdout.log"))
 assert matrix==json.loads((root/"actual/MATRIX-COMPARISON.json").read_text())==r["comparison"]
 relation=None
 if repo is not None:
  assert sources is None
  sources=dict(stop=(repo/"client/Business/New_ConfiguredWorldMain.Stop.cs").read_text(),
   main=(repo/"client/Business/New_ConfiguredWorldMain.cs").read_text(),
   host=(repo/"server-business/Online/New_ConfiguredWorldHost.cs").read_text())
 if sources is not None:
  stop=sources["stop"];main=sources["main"];host=sources["host"]
  assert digest(stop.encode())==b["candidate_stop_sha256"],"exact one-literal Stop candidate"
  assert stop.count(b["new"])==1 and digest(stop.replace(b["new"],b["old"]).encode())==b["baseline_stop_sha256"]
  for name in ["RequestExplorerStop","AcceptExplorerStop"]:
   assert body(stop,"    private void "+name+"(")==b["methods"][name].replace(b["old"],b["new"])
  for name in ["Move","FlushMove"]:assert body(main,"    private void "+name+"(")==b["methods"][name]
  selector=body(main,"    private void SelectPortal(")
  original=b["methods"]["SelectPortal"]
  known=original.replace("if(!PortalContactReady(p))Move(p.X,p.Z,preservePortal:true);","if(commandRevision is not null||!PortalContactReady(p))Move(p.X,p.Z,preservePortal:true);")
  assert selector in [original,known],"unreviewed SelectPortal source relation"
  relation="historical_selector"if selector==original else "separately_known_queue_guard_not_reexecuted_here"
  assert main.count(b["command_clear"])==1
  assert "position=next;noStateSeconds=0;ObservePlayerHealthPosition(next);"in main
  assert "worldMap.SetLocation(next.ClientMapId,next.X,next.Z,next.MapEpoch);FlushMove();}"in main
  assert host.count(b["host_stop_branch"])==1,"Host StopResult then State closure"
 return dict(status="PRESERVED_STOP_RECEIPT_RECORDS_VERIFIED",groups=6,snapshots_each=19,status_changes=10,
  production_sources_checked=sources is not None,selector_relation=relation,new_CSharp_execution=False,
  whole_AcceptPosition=False,Main_or_Host_or_Godot=False)
def selftest(root):
 original=json.loads((root/"RECORDED.json").read_text())
 mutations=[]
 for field,value in [("exit_code",1),("process_group_closed",False),("termination_reason","timeout")]:
  x=copy.deepcopy(original);x["stages"][0][field]=value;mutations.append(x)
 x=copy.deepcopy(original);x["artifacts"][0]["sha256"]="0"*64;mutations.append(x)
 x=copy.deepcopy(original);x["comparison"]["groups"]=7;mutations.append(x)
 for x in mutations:
  try:verify(root,record=x)
  except AssertionError:pass
  else:raise AssertionError("bad record accepted")
 return dict(record_negative_models=len(mutations))
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("--repo",type=Path);p.add_argument("--self-test",action="store_true");a=p.parse_args()
 result=verify(ROOT,a.repo)
 if a.self_test:result.update(selftest(ROOT))
 print(json.dumps(result,indent=2))
