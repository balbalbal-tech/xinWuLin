using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int n=0;void Check(bool b){n++;if(!b)throw new Exception($"check {n}");}
ActivationRecord Record(int skill,int time,int slot,int value,byte count=0){byte[] b=new byte[160];if(slot>=0)BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(slot*8+4),value);return new(b){Skill18=skill,Deadline2C=time,Count34=count};}
int[] values={int.MinValue,-1,0,1,int.MaxValue};
for(int slot=0;slot<20;slot++)foreach(int a in values)foreach(int b in values)foreach(int at in values)foreach(int bt in values)
{
 var owner=new HeldEffectActivation();owner.AppendObserved(HeldEffectList.A98,Record(695,at,slot,a));bool result=owner.HasStrongerReached60b252(Record(695,bt,slot,b),_=>0);Check(result==(a>b||(a==b&&(uint)at>(uint)bt)));
}
// First related weaker record ends search; a later stronger one must not change false.
var first=new HeldEffectActivation();first.AppendObserved(HeldEffectList.A98,Record(695,0,0,1));first.AppendObserved(HeldEffectList.A98,Record(695,0,0,100));Check(!first.HasStrongerReached60b252(Record(695,0,0,2),_=>0));
var otherLists=new HeldEffectActivation();otherLists.AppendObserved(HeldEffectList.AC8,Record(695,-1,0,100));otherLists.AppendObserved(HeldEffectList.B58,Record(695,-1,0,100));Check(!otherLists.HasStrongerReached60b252(Record(695,0,0,1),_=>0));
// Native re-queries held family; callback state can change between calls.
var queried=new HeldEffectActivation();queried.AppendObserved(HeldEffectList.A98,Record(800,0,19,2));var log=new List<int>();int heldCalls=0;Check(queried.HasStrongerReached60b252(Record(695,0,19,1),s=>{log.Add(s);return s==695?10:++heldCalls==1?20:10;}));Check(log.SequenceEqual(new[]{695,800,800}));
// Equal zero families are still a relation. Signed value comparison and count0 retained.
var zero=new HeldEffectActivation();zero.AppendObserved(HeldEffectList.A98,Record(800,0,19,1,0));Check(zero.HasStrongerReached60b252(Record(695,0,19,0,0),_=>0));
// Actual constructed candidate's positive deadline is converted before registration query.
byte[] bytes=new byte[160];BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(4),5);
var candidate=ActivationRecord.CreateReached70f453(bytes,1,695);candidate.CaptureSourceReached70f49c(0,0,_=>null,_=>0);candidate.PopulateReached70f511(10,1,0,0,new Metadata());
var prior=new HeldEffectActivation();prior.AppendObserved(HeldEffectList.A98,Record(695,20,0,5));var routing=new Router(prior);candidate.RouteReached70f662(0,0,bytes,routing);Check(candidate.Deadline2C==15&&routing.Rejected); // explicit rule-present test domain
Console.WriteLine($"PASS {n} checks; original first-related signed-value / unsigned-deadline comparison.");
sealed class Metadata:IEffectConstructionCalls{public byte ReadSourceD2(object s)=>0;public int QueryFamily6166da(int s)=>0;public int QueryFamilyRule6c3cc8(int f)=>0;public object? ResolveSkill6c0140(int s,int l,int a,int b)=>null;public int QueryVirtual10(object s,int f)=>0;}
sealed class Router(HeldEffectActivation owner):IEffectConstructionRouting
{
 public bool Rejected;public int ReadFrame4d4a8a()=>5;
 public void Register(EffectConstructionRoute route,ActivationRecord r,int a,int b){if(route!=EffectConstructionRoute.RegisterA98)throw new Exception();Rejected=owner.HasStrongerReached60b252(r,_=>0);}
 public void Apply70f8ae(ImmediateEffectCall c)=>throw new Exception();public void ReleaseVirtual8(ActivationRecord r)=>throw new Exception();
}
