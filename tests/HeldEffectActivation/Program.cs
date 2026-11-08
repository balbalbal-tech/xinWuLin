using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
foreach(int index in new[]{int.MinValue,-1,0,1,int.MaxValue})foreach(byte active in new byte[]{0,1,2,255})foreach(bool found in new[]{false,true})foreach(bool match in new[]{false,true})
{
 var owner=new HeldEffectActivation();var record=new ActivationRecord([],active){SourceIndex28=index,Identity24=31,Count34=255};owner.AppendObserved(HeldEffectList.A98,record);
 int lookups=0,ids=0,calls=0;object npc=new();
 owner.EnableReached60dbae(_=>{lookups++;return found?npc:null;},_=>{ids++;return match?31:32;},call=>{calls++;Check(record.Active36==1&&owner.CD4==1);Check(ReferenceEquals(call.Source,index>0&&found&&match?npc:null));Check(call.SignedCount==-1&&call.FinalFlag==0);});
 Check(lookups==(index>0?1:0));Check(ids==(index>0&&found?1:0));Check(calls==(active==0?1:0));Check(record.Active36==(active==0?1:active));
}
for(int count=0;count<256;count++)
{
 var o=new HeldEffectActivation();o.AppendObserved(HeldEffectList.B58,new ActivationRecord([]){Count34=(byte)count});o.EnableReached60dbae(_=>null,_=>0,c=>Check(c.SignedCount==(count<128?count:count-256)));
}
var dynamicOwner=new HeldEffectActivation();var order=new List<int>();
ActivationRecord Rec(int id)=>new([]){Skill18=id};
dynamicOwner.AppendObserved(HeldEffectList.A98,Rec(1));dynamicOwner.AppendObserved(HeldEffectList.AC8,Rec(3));dynamicOwner.AppendObserved(HeldEffectList.B58,Rec(4));
dynamicOwner.EnableReached60dbae(_=>null,_=>0,c=>{order.Add(c.Record.Skill18);if(c.Record.Skill18==1)dynamicOwner.AppendObserved(HeldEffectList.A98,Rec(2));});Check(order.SequenceEqual(new[]{1,2,3,4}));
dynamicOwner.EnableReached60dbae(_=>null,_=>0,_=>throw new Exception("already active"));Check(dynamicOwner.CD4==1);
var failed=new HeldEffectActivation();var first=Rec(1);var later=Rec(2);failed.AppendObserved(HeldEffectList.A98,first);failed.AppendObserved(HeldEffectList.A98,later);
try{failed.EnableReached60dbae(_=>null,_=>0,_=>throw new ApplicationException());}catch(ApplicationException){Check(failed.Faulted&&first.Active36==1&&later.Active36==0&&failed.CD4==1);}
try{failed.EnableReached60dbae(_=>null,_=>0,_=>{});throw new Exception();}catch(InvalidOperationException){Check(true);}
var lookupFailure=new HeldEffectActivation();var unresolved=new ActivationRecord([]){SourceIndex28=1};lookupFailure.AppendObserved(HeldEffectList.A98,unresolved);
try{lookupFailure.EnableReached60dbae(_=>throw new ApplicationException(),_=>0,_=>throw new Exception());}catch(ApplicationException){Check(lookupFailure.CD4==1&&unresolved.Active36==0&&lookupFailure.Faulted);}
// Finite real state composition: entry attributes -> actual reserve handler -> post-loop.
byte[] bytes=new byte[8];BinaryPrimitives.WriteInt16LittleEndian(bytes,0x172);BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(4),500);
var held=new NonPlayerDefenseRefresh(new int[0x174]);var pipeline=new HeldEffectActivation();var effect=new ActivationRecord(bytes){Skill18=695,Level1C=1,Count34=1,SourceIndex28=7,Identity24=88,Deadline2C=-1,Argument38=4};pipeline.AppendObserved(HeldEffectList.A98,effect);
int applyCount=0;object source=new();
void Apply(ActivationCall call)
{
 applyCount++;var r=call.Record;
 held.WriteReachedEffectDispatchContext(r.Skill18,r.Level1C,r.Deadline2C,r.Argument38,call.Source is null?null:()=>7);
 var items=new AbsorbItemDispatch(r.Items3C.Span,call.SignedCount,held);
 while(items.Boundary==AbsorbDispatchBoundary.Ready){items.DispatchReachedCurrent();items.ContinueReachedNoAttenuation(call.FinalFlag!=0,new HashSet<int>());}
 Check(items.Boundary==AbsorbDispatchBoundary.PostLoop);new EffectPostLoop().ExecuteReached(r.Skill18,r.Level1C,r.Deadline2C,new Tail());
}
pipeline.EnableReached60dbae(_=>source,_=>88,Apply);pipeline.EnableReached60dbae(_=>source,_=>88,Apply);
Check(applyCount==1&&held.ReadAttribute(0x172)==500&&held.ReadAttribute(0x127)==695&&held.ReadAttribute(0x12a)==7);
Console.WriteLine($"PASS {checks} checks; owned activation and reserve composition, explicit full-dispatch boundary.");
sealed class Tail:IEffectPostLoopCalls
{
 public int QuerySkillFamily5d740e(int s)=>0;public int ReadGlobalFrame1C()=>-1;public object? ResolveTarget5ffb94()=>throw new Exception();
 public void Notify70f7a0(int a,object b,int c,int d)=>throw new Exception();public void Dispatch5ab1b0(int a,long b,int c,int d,int e,int f)=>throw new Exception();public void ApplyRules6c278a(int a,int b)=>throw new Exception();
}
