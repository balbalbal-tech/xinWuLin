using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
StateEffectFinalization Make(StateEffectRule? rule,int? count)=>new(rule is null?[]:new[]{KeyValuePair.Create(0x172,rule)},count is null?[]:new[]{KeyValuePair.Create(0x172,count.Value)});
var rule=new StateEffectRule(0,3,0,10,0,100,5);var actual=Make(rule,2).FinalizeReachedAbsorb(0x172,1000,100,100);Check(actual.Value==940&&actual.Duration==34&&actual.Accepted); // divide first:10/3*2=6, not6.666
Check(Make(rule,100).FinalizeReachedAbsorb(0x172,1000,100,100).Duration==5);
Check(Make(new(0,0,100,0,100,0,50),null).FinalizeReachedAbsorb(0x172,100,100,100)==new StateEffectFinalizationResult(0,0,false,true));
foreach(int original in new[]{-1,0,1,100})foreach(int duration in new[]{int.MinValue,-1,0,1,100})foreach(int value in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int? count in new int?[]{null,-1,0,1,2,3,100}){
 var got=Make(rule,count).FinalizeReachedAbsorb(0x172,value,duration,original);bool applies=count is null||count>=0;int current=count is null?0:Math.Min(count.Value,3);
 int expectedValue=applies?unchecked(value*(100-current*3))/100:value;
 int time=duration;if(applies&&original>0){time=unchecked(duration*(100-current*33))/100;if(time>0&&time<5)time=5;}if(original<=0)time=original;
 Check(got==new StateEffectFinalizationResult(expectedValue,time,original<=0||time>0,applies));
}
Check(!Make(null,null).FinalizeReachedAbsorb(0x172,5,0,1).Accepted);Check(Make(new(2,2,25,99,10,99,0),1).FinalizeReachedAbsorb(0x172,100,10,10).Value==100);
var owner=new NonPlayerDefenseRefresh(new int[0x174]);int prepared=owner.PrepareReachedAbsorbStateValue(0x172,1000,0,0);var decision=Make(rule,2).FinalizeReachedAbsorb(0x172,prepared,100,100);Check(owner.ReadAttribute(0x172)==0);
// Registration is still separate: only an explicitly reached handler is executed.
if(decision.Accepted)owner.ApplyReachedReserveEffect(0x172,decision.Value,0);Check(owner.ReadAttribute(0x172)==940);
var rejection=Make(new(0,0,0,0,100,100,0),null).FinalizeReachedAbsorb(0x172,prepared,100,100);Check(!rejection.Accepted&&owner.ReadAttribute(0x172)==940);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,rulesAndCountsObservedSynthetic=true,registrationNotExecuted=true,hostIntegrated=false}));
