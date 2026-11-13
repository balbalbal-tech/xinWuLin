"""Exact expected controlled snapshots; expectations are not runtime observations."""
from pathlib import Path
import argparse,copy,json
def move(revision,x):return {"Opcode":63002,"Request":{"MapEpoch":7,"Revision":revision,"TargetX":x,"TargetZ":0}}
def travel(revision,key):return {"MapEpoch":7,"Revision":revision,"PortalKey":key}
def expected(mode):
 assert mode in ["baseline","candidate"];rows=[]
 def row(id,pending=None,queued=None,command=None,rev=20,moves=None,travels=None,sent=False,ready=True,closed=1,npc=1,task=1,attack=0,contact=0,cancel=False,status=""):
  moves=[]if moves is None else moves;travels=[]if travels is None else travels
  rows.append(dict(Id=id,Pending=pending,Queued=queued,Command=command,CommandEpoch=7,TravelSent=sent,Ready=ready,Revision=rev,Moves=moves,Travels=travels,MapClosed=closed,PointFeedbackCleared=attack,NpcClosed=npc,TaskCancel=task,AttackCancel=attack,NpcApproachCancel=len(travels),Health=len(travels),Contact=contact,FieldClear=0,EscapeHandled=int(cancel),Feedback=int(cancel),Status=status))
 isnew=mode=="candidate";extra=int(isnew)
 row("gap:selected","B",[0,0]if isnew else None,20,npc=1+extra,task=1+extra,attack=extra,contact=1-extra)
 row("gap:away","B",command=21 if isnew else None,rev=21,moves=[move(21,0)]if isnew else [],npc=1+extra,task=1+extra,attack=extra,contact=0 if isnew else 2)
 row("completion:once","B",rev=22,moves=[move(21,0)]if isnew else [],travels=[travel(22,"B")],sent=True,npc=1+extra,task=1+extra,attack=extra,contact=1 if isnew else 3)
 row("newer:C","C",rev=22,moves=[move(21,10)],travels=[travel(22,"C")],sent=True,closed=2,npc=3+extra,task=3+extra,attack=1+extra,contact=1 if isnew else 3)
 cancelled="已取消传送意图；已发送的步行仍由服务器处理，不会自动传送"
 row("cancel:retained_old_command",command=20,npc=1+extra,task=1+extra,attack=extra,contact=1-extra,cancel=True,status=cancelled)
 row("cancel:late_position",rev=21,npc=1+extra,task=1+extra,attack=extra,contact=1-extra,cancel=True,status=cancelled)
 for guard in ["sent","stale_epoch","unavailable","member","health"]:
  row("guard:"+guard,sent=guard=="sent",closed=0,npc=0 if guard=="health"else 1,status="目标地图或到达坐标未通过当前导航检查（不代表原版资源不存在）"if guard=="unavailable"else"")
 row("existing:near","B",travels=[travel(20,"B")],sent=True,contact=2)
 row("existing:far","B",rev=21,moves=[move(20,0)],travels=[travel(21,"B")],sent=True,npc=2,task=2,attack=1,contact=2)
 row("existing:retired",ready=False,npc=1+extra,task=1+extra,attack=extra,contact=1-extra)
 assert len(rows)==14
 return dict(Schema="portal-newer-selection-controlled-v1",Mode=mode,Groups=6,Rows=rows)
def compare(before,after):
 for mode,value in [("baseline",before),("candidate",after)]:
  target=expected(mode)
  assert value==target,"controlled expected snapshots differ: "+mode
  def strict(actual,wanted):
   if isinstance(wanted,bool):assert type(actual)is bool
   elif isinstance(wanted,dict):
    for k in wanted:strict(actual[k],wanted[k])
   elif isinstance(wanted,list):
    for a,b in zip(actual,wanted):strict(a,b)
   elif isinstance(wanted,(int,float)):assert type(actual)in(int,float)
  strict(value,target)
 return dict(status="ACTUAL_CONTROLLED_NEWER_SELECTION_EXPECTATIONS_MATCHED",groups=6,snapshots_each=14,baseline_gap_observed=True,candidate_return_queued=True,newer_C_only=True,cancel_retains_old_command=True,guard_near_far_retirement_checked=True,real_Main=False,real_AcceptPosition=False,real_contact_health_UI_sender=False,server_or_Godot=False)
def read(path):
 b=Path(path).read_bytes();assert len(b)<1048576 and b.endswith(b"\n")and b.count(b"\n")==1
 return json.loads(b)
def selftest():
 old=expected("baseline");new=expected("candidate");compare(old,new)
 cases=[]
 for label,which,index,key,value in [
  ("baseline_gap_hidden","baseline",1,"Moves",[move(21,0)]),
  ("candidate_queue_absent","candidate",0,"Queued",None),
  ("candidate_wrong_target","candidate",1,"Moves",[move(21,10)]),
  ("travel_before_contact","candidate",1,"Travels",[travel(21,"B")]),
  ("newer_C_sends_B","candidate",3,"Moves",[move(21,0)]),
  ("cancel_clears_old_command","candidate",4,"Command",None),
  ("sent_guard_sends","candidate",6,"Moves",[move(20,0)]),
  ("near_adds_move","candidate",11,"Moves",[move(20,0)]),
  ("retired_intent_survives","candidate",13,"Pending","B"),
  ("bool_integer","candidate",0,"Ready",1)]:
  a=copy.deepcopy(old);b=copy.deepcopy(new);(a if which=="baseline"else b)["Rows"][index][key]=value
  try:compare(a,b)
  except AssertionError:cases.append(label)
  else:raise AssertionError("bad expected trace accepted")
 assert len(cases)==10
 return dict(status="EXPECTED_TRACE_ORACLE_MODELS_ONLY",negative_models=cases,negative_count=10,actual_CSharp_execution=False)
if __name__=="__main__":
 p=argparse.ArgumentParser();p.add_argument("--self-test",action="store_true");p.add_argument("baseline",nargs="?");p.add_argument("candidate",nargs="?");a=p.parse_args()
 print(json.dumps(selftest()if a.self_test else compare(read(a.baseline),read(a.candidate)),ensure_ascii=False,indent=2))
