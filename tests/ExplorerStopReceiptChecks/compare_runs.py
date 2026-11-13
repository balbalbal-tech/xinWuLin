"""Exact independent expected snapshots; no C# execution by this script."""
import copy,json,sys
from pathlib import Path
OLD="服务器已确认停止步行；后续传送/NPC意图已取消。"
NEW="服务器已确认本次停止步行请求"
WAIT="已请求停止步行，等待服务器确认。"
def expected(mode):
 rows=[]
 for name in ["none","ground","B","C","reject","old_id"]:
  n={"none":0,"ground":1,"B":1,"C":2,"reject":1,"old_id":1}[name]
  portal=name not in ["none","ground"]
  key="C"if name=="C"else"B"if portal else None
  target=20 if name=="C"else 10 if portal else 30 if name=="ground"else None
  r=dict(Id=name+":queued",Pending=key,Queued=[target,0]if target is not None else None,
   Command=20,CommandEpoch=7,TravelSent=False,Revision=20,StopPending=[1,1,7,20],StopSeconds=0,
   Stops=[dict(Opcode=63069,Request=dict(RequestId=1,MapEpoch=7,Revision=20))],Moves=[],PositionCalls=0,
   MapClosed=n if portal else 0,PointFeedbackCleared=1+n,NpcClosed=1+n*(2 if portal else 1),
   TaskCancel=1+n*(2 if portal else 1),AttackCancel=1+n,NpcApproachCancel=1,
   Contact=n if portal else 0,StopRetired=0,StopRefresh=1,Status=WAIT)
  rows.append(copy.deepcopy(r))
  if name=="old_id":
   r["Id"]="old_id:ignored";rows.append(copy.deepcopy(r))
  r.update(Id=name+":receipt",StopPending=None,StopRetired=1,StopRefresh=2)
  if name=="reject":r.update(Command=None,Status="停止步行未完成：controlled_rejection")
  else:
   r.update(Revision=21,PositionCalls=1,Queued=None,Command=21 if target is not None else None,Status=OLD if mode=="baseline"else NEW)
   if target is not None:r["Moves"]=[dict(Opcode=63002,Request=dict(MapEpoch=7,Revision=21,TargetX=target,TargetZ=0))]
  rows.append(copy.deepcopy(r))
  r["Id"]=name+":state";r["PositionCalls"]+=1
  if name=="reject":
   r.update(Queued=None,Command=20)
   r["Moves"]=[dict(Opcode=63002,Request=dict(MapEpoch=7,Revision=20,TargetX=10,TargetZ=0))]
  rows.append(copy.deepcopy(r))
 return dict(Schema="portal-stop-receipt-controlled-v1",Mode=mode,Groups=6,Rows=rows)
def read(path):
 def pairs(items):
  d={}
  for k,v in items:
   if k in d:raise AssertionError("duplicate JSON key")
   d[k]=v
  return d
 def reject(value):raise AssertionError("nonfinite JSON")
 return json.loads(Path(path).read_text(),object_pairs_hook=pairs,parse_constant=reject)
def compare(before,after):
 assert before==expected("baseline"),"baseline exact matrix"
 assert after==expected("candidate"),"candidate exact matrix"
 differences=[]
 for b,a in zip(before["Rows"],after["Rows"]):
  for key in b:
   if b[key]!=a[key]:
    assert key=="Status"and b[key]==OLD and a[key]==NEW
    differences.append(b["Id"])
 assert len(differences)==10 and len(before["Rows"])==19
 return dict(status="CONTROLLED_MATRICES_MATCH",groups=6,snapshots_each=19,status_changes=10,
  changed_rows=differences,all_non_status_fields_identical=True,actual_Main=False,actual_server=False,actual_Godot=False)
def selftest():
 b=expected("baseline");a=expected("candidate");compare(b,a)
 mutations=[]
 for field,value in [("Pending",None),("Command",None),("TravelSent",True),("StopPending",[9]),("NpcClosed",99),("PositionCalls",99),("Status","wrong")]:
  v=copy.deepcopy(a);v["Rows"][7][field]=value;mutations.append(v)
 v=copy.deepcopy(a);v["Rows"].pop();mutations.append(v)
 v=copy.deepcopy(a);v["Rows"][0],v["Rows"][1]=v["Rows"][1],v["Rows"][0];mutations.append(v)
 v=copy.deepcopy(a);v["Rows"][7]["Moves"].append(copy.deepcopy(v["Rows"][7]["Moves"][0]));mutations.append(v)
 v=copy.deepcopy(a);v["Rows"][17]["Stops"]=[];mutations.append(v)
 v=copy.deepcopy(a);v["Groups"]=7;mutations.append(v)
 for v in mutations:
  try:compare(b,v)
  except AssertionError:pass
  else:raise AssertionError("bad synthetic matrix accepted")
 # A baseline failure must not be hidden by a matching candidate.
 broken=copy.deepcopy(b);broken["Rows"][0]["Command"]=None
 try:compare(broken,a)
 except AssertionError:pass
 else:raise AssertionError("bad baseline accepted")
 return dict(synthetic_negative_models=len(mutations)+1,expected_rows=19,expected_status_changes=10,new_CSharp_execution=False)
if __name__=="__main__":
 if sys.argv[1:]==["--self-test"]:print(json.dumps(selftest(),indent=2))
 else:
  assert len(sys.argv)==3
  print(json.dumps(compare(read(sys.argv[1]),read(sys.argv[2])),ensure_ascii=False,indent=2))
