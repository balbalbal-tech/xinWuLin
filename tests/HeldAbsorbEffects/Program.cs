using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
foreach(byte gate in new byte[]{0,1,2,255})foreach(int arg in new[]{-1,0,1})foreach(int attr in new[]{0x172,0x173}){
 var owner=new HeldAbsorbEffects();var target=new NonPlayerDefenseRefresh(new int[0x174]);var decision=new StateEffectFinalization([],[]).FinalizeReachedAbsorb(attr,100,18,18);Check(decision.Accepted);
 var record=owner.CreateObservedRecord(900,attr,decision.Value);int added=0,removed=0,released=0;
 owner.AppendReached60c3e9(record,gate,arg,r=>{Check(r.Linked&&r.Active36&&owner.Count==1&&owner.ReadMarkBB8(900)==null);target.ApplyReachedReserveEffect(r.Attribute,r.Value,0);added++;});
 bool active=gate!=0&&arg!=0;Check(added==(active?1:0)&&record.Active36==active&&owner.ReadMarkBB8(900)==1);
 target.ApplyReachedAbsorption(10,20,(byte)(attr==0x172?0:1),()=>throw new Exception());
 owner.RemoveReached60c90c(record,r=>{Check(r.Linked&&!r.Active36&&owner.Count==1);target.ApplyReachedReserveEffect(r.Attribute,r.Value,1);removed++;},r=>{Check(!r.Linked&&owner.Count==0&&!r.Retired);released++;});
 Check(removed==(active?1:0)&&released==1&&record.Retired&&target.ReadAttribute(attr)==0);
}
var failed=new HeldAbsorbEffects();var pending=failed.CreateObservedRecord(1,0x172,5);try{failed.AppendReached60c3e9(pending,1,1,_=>throw new ApplicationException());}catch(ApplicationException){}
Check(failed.Faulted&&pending.Linked&&pending.Active36&&failed.ReadMarkBB8(1)==null);
bool blocked=false;try{failed.RemoveReached60c90c(pending,_=>{},_=>{});}catch(InvalidOperationException){blocked=true;}Check(blocked);
var removal=new HeldAbsorbEffects();var victim=removal.CreateObservedRecord(2,0x173,5);removal.AppendReached60c3e9(victim,1,1,_=>{});try{removal.RemoveReached60c90c(victim,_=>throw new ApplicationException(),_=>throw new Exception());}catch(ApplicationException){}
Check(removal.Faulted&&victim.Linked&&!victim.Active36&&!victim.Retired);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,callbackHarnessExplicit=true,fullDispatchBodiesNotImplemented=true,hostIntegrated=false}));
