using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check {checks}");}
DamageCountedScaling Begin(){var o=new DamageCountedScaling(101);o.RunReached5ca10c(new Empty());o.ContinueAt5ca2e9(11,_=>0,_=>0,()=>0,()=>0);o.ContinueAt5ca5fe(_=>0,_=>0,()=>null,_=>null,_=>99);o.ContinueAt5ca8d1(new Empty());return o;}
foreach(int percent in new[]{-100,-1,0,1,50,100,200})foreach(int missing in new[]{0,1,2})
{
 var list=new Entries(new HeldDamageEntry(1,0),new HeldDamageEntry(2,0),new HeldDamageEntry(3,1));var a=new Npc(100);var b=new Npc(200);var o=Begin();var messages=new List<byte[]>();
 o.ContinueNonNullHeldAt5caa7b(list,id=>{Check(id==0x16c);return percent;},id=>(sbyte)id,id=>id==missing?null:id==1?a:b,(npc,msg,budget)=>{Check(budget==100);messages.Add(msg);});
 int total=101*percent/100,remain=total,count=2;long amount=101;int writes=0;
 if(percent!=0)foreach(int id in new[]{1,2}){if(id==missing)continue;int share=remain/count;remain-=share;count--;amount-=share;Check(messages[writes][0]==0x35&&messages[writes][9]==2&&BinaryPrimitives.ReadInt32LittleEndian(messages[writes].AsSpan(5))==share);writes++;}
 Check(o.Amount==amount&&o.ReachedTeamDistribution&&messages.Count==writes);
 if(percent!=0)Check(o.HeldRemainingBudget==remain&&o.HeldRemainingCount==count);
}
var dynamicList=new Entries(new HeldDamageEntry(1,0),new HeldDamageEntry(2,0));var first=new Npc(1);var second=new Npc(2);var dynamicOwner=Begin();
first.AfterWrite=()=>dynamicList.Items.RemoveAt(1);
dynamicOwner.ContinueNonNullHeldAt5caa7b(dynamicList,_=>100,_=>0,id=>id==1?first:second,(_,_,_)=>{});
Check(dynamicOwner.Amount==51&&second.Writes==0&&dynamicOwner.HeldRemainingCount==1);
try{dynamicOwner.ContinueTo5cb2f0(null,new Empty());throw new Exception("team bypass");}catch(InvalidOperationException){checks++;}
var fault=Begin();var faultNpc=new Npc(1){AfterWrite=()=>throw new ApplicationException()};try{fault.ContinueNonNullHeldAt5caa7b(new Entries(new HeldDamageEntry(1,0)),_=>100,_=>0,_=>faultNpc,(_,_,_)=>{});}catch(ApplicationException){}
Check(fault.Faulted&&fault.Amount==101&&faultNpc.Hp==899&&fault.HeldRemainingBudget==101);
var third=Begin();var thirdNpc=new Npc(77);third.ContinueNonNullHeldAt5caa7b(new Entries(new HeldDamageEntry(9,99)),_=>100,_=>-1,_=>thirdNpc,(_,msg,_)=>Check(BinaryPrimitives.ReadInt32LittleEndian(msg.AsSpan(1))==77));Check(third.Amount==0&&thirdNpc.Hp==899);
var empty=Begin();empty.ContinueNonNullHeldAt5caa7b(new Entries(),_=>throw new Exception(),_=>throw new Exception(),_=>throw new Exception(),(_,_,_)=>throw new Exception());Check(empty.ReachedTeamDistribution&&empty.Amount==101);
Console.WriteLine($"PASS {checks}; non-null mutable held recipients, synthetic HP owner and notification callback");
sealed class Empty:ICountedDamageTarget{public int ReadAttribute(int id)=>0;public void Write60abe0(int i,int v,int m)=>throw new Exception();}
sealed class Entries(params HeldDamageEntry[] items):IHeldDamageEntries{public List<HeldDamageEntry>Items=items.ToList();public int ReadCount52cf82()=>Items.Count;public HeldDamageEntry ReadEntry52cfbc(int i)=>Items[i];}
sealed class Npc(int identity):IHeldDamageNpc{public int Hp=1000,Writes;public Action?AfterWrite;public int ReadIdentity4b9eca()=>identity;public void Write60abe0(int attr,int value,int mode){if(attr!=2||mode!=1)throw new Exception();Hp=unchecked(Hp+value);Writes++;AfterWrite?.Invoke();}}
