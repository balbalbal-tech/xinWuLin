using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
ActivationRecord Record(int skill,byte active=1)=>new(new byte[160],active){Skill18=skill,Count34=255};
foreach(int skill in new[]{0,80,81})foreach(int requested in new[]{0,80,90})foreach(bool exists in new[]{false,true})foreach(int family in new[]{0,80,90})foreach(int type in new[]{1,10,25})foreach(int following in new[]{0,90})
{
 var owner=new HeldEffectActivation();var record=Record(skill);owner.AppendObserved(HeldEffectList.A98,record);
 var log=new List<string>();int result=owner.RemoveNullTargetReached60c60c(HeldEffectList.A98,requested,
  ()=>{log.Add("target");return null;},s=>{log.Add("exists");return exists?1:0;},s=>{log.Add("family");return family;},s=>{log.Add("type");return type;},s=>{log.Add("following");return following;},
  s=>log.Add("associated"),c=>{Check(c.Record.Active36==0&&c.SignedCount==-1&&c.Stack10==1&&c.Stack18 is null&&c.Stack20==0);log.Add("revoke");},r=>{Check(r.RetiredByMutexRemoval);log.Add("release");});
 bool matched=skill!=0&&(skill==requested||exists&&(family==requested||type==10&&following==requested));
 Check(result==(matched?1:0)&&record.RetiredByMutexRemoval==matched);
 var expected=new List<string>{"target"};if(skill!=0&&skill!=requested){expected.Add("exists");if(exists){expected.Add("family");if(family!=requested){expected.Add("type");if(type==10)expected.Add("following");}}}
 if(matched)expected.AddRange(new[]{"type","associated","revoke","release"});Check(log.SequenceEqual(expected));
 if(matched){try{new HeldEffectActivation().AppendObserved(HeldEffectList.A98,record);throw new Exception();}catch(InvalidOperationException){checks++;}}
}
// Callback-created next node is visited because next is read after revoke, not before.
var dynamicOwner=new HeldEffectActivation();dynamicOwner.AppendObserved(HeldEffectList.A98,Record(80));int removed=0;
dynamicOwner.RemoveNullTargetReached60c60c(HeldEffectList.A98,80,()=>null,_=>0,_=>0,_=>1,_=>0,_=>{},c=>{if(removed==0)dynamicOwner.AppendObserved(HeldEffectList.A98,Record(80,0));},r=>removed++);Check(removed==2);
// Associated cleanup can change the active byte; it must be re-read before revocation.
var recheck=new HeldEffectActivation();var changed=Record(80);recheck.AppendObserved(HeldEffectList.A98,changed);
Check(recheck.RemoveNullTargetReached60c60c(HeldEffectList.A98,80,()=>null,_=>0,_=>0,_=>1,_=>0,_=>changed.Active36=0,_=>throw new Exception(),_=>{})==1);
// A real finite registration followed by removal leaves no node for later activation.
var registered=new HeldEffectActivation();var held=Record(695,0);
registered.RegisterNewReached60b7d0(HeldEffectList.A98,held,0,0,_=>null,_=>0,(_,_)=>0,_=>1,(_,_)=>{},()=>null,_=>{});
Check(registered.HasRegistrationMarkBB8(695));
Check(registered.RemoveNullTargetReached60c60c(HeldEffectList.A98,695,()=>null,_=>0,_=>0,_=>1,_=>0,_=>{},_=>throw new Exception(),_=>{})==1);
registered.EnableReached60dbae(_=>null,_=>0,_=>throw new Exception());Check(registered.HasRegistrationMarkBB8(695)); // no invented BB8 clear
// Resolve target after head capture: appending to an initially empty list is not visited.
var captured=new HeldEffectActivation();Check(captured.RemoveNullTargetReached60c60c(HeldEffectList.A98,80,()=>{captured.AppendObserved(HeldEffectList.A98,Record(80));return null;},_=>0,_=>0,_=>1,_=>0,_=>{},_=>{},_=>throw new Exception())==0);
// Non-null target is an explicit stop before matching/removal, not an assumed null adapter.
var unsupported=new HeldEffectActivation();try{unsupported.RemoveNullTargetReached60c60c(HeldEffectList.A98,80,()=>new object(),_=>throw new Exception(),_=>0,_=>1,_=>0,_=>{},_=>{},_=>{});throw new Exception();}catch(NotSupportedException){checks++;}Check(unsupported.Faulted);
// Release exception happens after unlink, with no rollback or retry.
var failure=new HeldEffectActivation();var f=Record(80);failure.AppendObserved(HeldEffectList.A98,f);try{failure.RemoveNullTargetReached60c60c(HeldEffectList.A98,80,()=>null,_=>0,_=>0,_=>1,_=>0,_=>{},_=>{},_=>throw new ApplicationException());throw new Exception();}catch(ApplicationException){}
Check(failure.Faulted&&f.RetiredByMutexRemoval&&f.Active36==0);
// Fixed original BuffLevelRules keys exercise registration and direct-ID removal on actual held records.
var rules=new BuffLevelRules();rules.AppendPinnedOriginal(File.ReadAllBytes(args[0]),_=>1);
foreach(int id in new[]{80,81,83,85,86,87})
{
 Check(rules.Contains(id));var owner=new HeldEffectActivation();var record=Record(id,0);
 new TimedEffectRegistration().Run(owner,record,rules,0,0,s=>s,_=>throw new Exception(),_=>throw new Exception(),(r,a,b)=>owner.RegisterNewReached60b7d0(HeldEffectList.A98,r,a,b,_=>null,_=>0,(_,_)=>0,_=>1,(_,_)=>{},()=>null,_=>{}));
 Check(owner.RemoveNullTargetReached60c60c(HeldEffectList.A98,id,()=>null,_=>0,_=>0,_=>1,_=>0,_=>{},_=>{},_=>{})==1);
}
Console.WriteLine($"PASS {checks} checks; finite null-target mutex unlink/revoke ordering, no live NPC/Host.");
