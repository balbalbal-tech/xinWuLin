using Jianxia2.SourceComponents;
using System.Text.Json;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
foreach(int skill in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(int sourceIndex in new[]{int.MinValue,-1,0,1,int.MaxValue}){
 var attrs=Enumerable.Repeat(123,0x174).ToArray();var target=new NonPlayerDefenseRefresh(attrs);int reads=0;
 target.WriteReachedEffectDispatchContext(skill,22,33,44,()=>{reads++;Check(target.ReadAttribute(0x127)==skill&&target.ReadAttribute(0x128)==22&&target.ReadAttribute(0x129)==33);Check(target.ReadAttribute(0x12a)==123&&target.ReadAttribute(0x12b)==123);return sourceIndex;});
 Check(reads==1&&target.ReadAttribute(0x12a)==sourceIndex&&target.ReadAttribute(0x12b)==44&&target.ReadAttribute(0x172)==123);
 target.WriteReachedEffectDispatchContext(9,8,7,6,null);Check(target.ReadAttribute(0x12a)==0&&target.ReadAttribute(0x127)==9);
}
var owner=new HeldAbsorbEffects();var held=new NonPlayerDefenseRefresh(new int[0x174]);var record=owner.CreateObservedRecord(695,0x172,50);
owner.AppendReached60c3e9(record,1,1,r=>{
 held.WriteReachedEffectDispatchContext(r.Skill18,11,12,13,()=>{Check(r.Linked&&r.Active36&&owner.ReadMarkBB8(695)==null);return 42;});
 // Explicit later reached-handler harness; the intervening item loop is not restored.
 held.ApplyReachedReserveEffect(r.Attribute,r.Value,0);
});
Check(held.ReadAttribute(0x127)==695&&held.ReadAttribute(0x12a)==42&&held.ReadAttribute(0x172)==50&&owner.ReadMarkBB8(695)==1);
var faulted=new HeldAbsorbEffects();var r2=faulted.CreateObservedRecord(7,0x173,50);try{faulted.AppendReached60c3e9(r2,1,1,r=>held.WriteReachedEffectDispatchContext(7,8,9,10,()=>throw new ApplicationException()));}catch(ApplicationException){}
Check(faulted.Faulted&&held.ReadAttribute(0x127)==7&&held.ReadAttribute(0x129)==9&&held.ReadAttribute(0x12a)==42&&held.ReadAttribute(0x12b)==13&&held.ReadAttribute(0x173)==0);
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,sourceIndexObservedSynthetic=true,itemLoopNotExecuted=true,hostIntegrated=false}));
