using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;
void Check(bool value,string name){checks++;if(!value)throw new Exception(name);}
string instance=new('a',32);var owner=new NewAll31ClientScope(1,1,1000001,1,1,instance);
var rows=new Dictionary<uint,NewConfiguredAll31HealthRow>{{17,new(17,1,$"{instance}:17:1",1,100,100)},{18,new(18,2,$"{instance}:18:2",2,70,100)}};
var selection=new NewConfiguredBasicAttackSelection();
Check(selection.TryCaptureSelection(owner,instance,rows,17,1),"capture direct confirmed health without constructing attack");
Check(selection.TryResolve(owner,instance,rows,true,true,out var id)&&id==17,"resolve selected life");
var first=rows[17];
foreach(var bad in new[]{first with{EntityId=18},first with{Generation=2},first with{TargetRevision=0},first with{Hp=0},first with{Hp=-1},first with{MaxHp=0},first with{Hp=101},first with{LifeId="wrong"}})
{rows[17]=bad;Check(!selection.TryCaptureSelection(owner,instance,rows,17,1),"invalid row not captured");}
rows[17]=first;
foreach(var bad in new[]{owner with{ConnectionGeneration=0},owner with{MapId=0},owner with{RuntimeMapId=0},owner with{MapEpoch=0},owner with{EntryWorldRevision=0},owner with{ExpectedInstanceId=new string('b',32)}})
Check(!selection.TryCaptureSelection(bad,instance,rows,17,1),"invalid owner not captured");
Check(!selection.TryCaptureSelection(null,instance,rows,17,1),"missing owner");
Check(!selection.TryCaptureSelection(owner,"bad",rows,17,1),"malformed instance");
Check(!selection.TryCaptureSelection(owner,new string('A',32),rows,17,1),"uppercase instance rejected");
Check(!selection.TryCaptureSelection(owner,instance,rows,0,1),"zero entity");
Check(!selection.TryCaptureSelection(owner,instance,rows,17,0),"zero generation");
Check(!selection.TryCaptureSelection(owner,instance,rows,999,1),"missing row");
Check(selection.TryResolve(owner,instance,rows,true,true,out id)&&id==17,"failed capture did not fabricate replacement");
Check(selection.TryCaptureSelection(owner,instance,rows,18,2),"selection can change without issuing attack");
Check(selection.TryResolve(owner,instance,rows,true,true,out id)&&id==18,"new current life selected");
foreach(var changed in new[]{owner with{ConnectionGeneration=2},owner with{MapId=2},owner with{RuntimeMapId=1000002},owner with{MapEpoch=2}})
{Check(selection.TryCaptureSelection(owner,instance,rows,18,2),"reset scope fixture");Check(!selection.TryResolve(changed,instance,rows,true,true,out _),"scope change retires selection");}
selection.TryCaptureSelection(owner,instance,rows,18,2);Check(!selection.TryResolve(owner,instance,rows,false,true,out _),"disconnect retires");
selection.TryCaptureSelection(owner,instance,rows,18,2);Check(!selection.TryResolve(owner,instance,rows,true,false,out _),"player death retires");
selection.TryCaptureSelection(owner,instance,rows,18,2);rows[18]=rows[18] with{Generation=3,LifeId=$"{instance}:18:3"};Check(!selection.TryResolve(owner,instance,rows,true,true,out _),"respawn does not inherit selection");
// Reuse the already existing NEW cycle, with only current-pass objects; no reference is retained across snapshots.
var candidates=rows.Values.Select(row=>new MobilePracticeCycleEntry(row.EntityId,row,row,true,row.Hp>0,true)).Reverse().ToArray();
var next=MobilePracticeTargetCycle.Next(candidates,null);Check(next?.Id==17,"existing deterministic ascending first");
next=MobilePracticeTargetCycle.Next(candidates,next);Check(next?.Id==18,"existing next");
next=MobilePracticeTargetCycle.Next(candidates,next);Check(next?.Id==17,"existing wrap");
Check(MobilePracticeTargetCycle.Next([],null) is null,"empty cycle has no target");
// Keep the old issued-attack API unchanged and verify it can still capture after read-only selection.
selection.CaptureIssued(owner,instance,new(1,10,1,1,1,17,1,1));Check(selection.TryResolve(owner,instance,rows,true,true,out id)&&id==17,"old issued capture still works");
Console.WriteLine($"PASS {checks} isolated read-only selection/cycle component checks; no Main admission, keyboard or server send exercised");
