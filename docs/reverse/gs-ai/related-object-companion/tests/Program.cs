using GsAiStaticRecovery.RelatedObject;
using System.Text.Json;
int checks=0, scenarios=0, operations=0;
void Test(string name, Action<QueueMemory,RelatedObjectCore> run) {
    var m=new QueueMemory(); var c=new RelatedObjectCore(m); run(m,c);
    if(m.Q.Count!=0)throw new Exception(name+": unread operations");
    operations+=m.Operations;scenarios++;
}
void Eq(ulong a,ulong b){checks++;if(a!=b)throw new Exception($"{a:x}!={b:x}");}
foreach(int flags in new[]{0,1,0x100,0x400, int.MinValue,unchecked((int)0xfffffdff)})
 Test("flag clear",(m,c)=>{m.I(0x1138,flags);Eq(c.Resolve5FFB94(0x1000),0);});
foreach(int flags in new[]{0x200,0x201,-1,unchecked((int)0x80000200)})
 Test("flag mask",(m,c)=>{m.I(0x1138,flags);Eq((ulong)c.Flags138And200_4B9EEE(0x1000),0x200);});
foreach(int index in new[]{-1,int.MinValue}) {
 Test("negative direct",(m,c)=>Eq(c.PoolLookup4D4F3C(0,index),0));
 Test("negative resolve roots still read",(m,c)=>{
 m.I(0x1138,0x200);m.I(0x113c,index);m.U(0x1e8e4c8,0x2000);m.U(0x12c9e0,0);
 Eq(c.Resolve5FFB94(0x1000),0);});
}
foreach(var pair in new[]{(0,0),(0,-1),(0,int.MinValue),(1,1),(2,1),(int.MaxValue,int.MaxValue)})
 Test("signed capacity reject",(m,c)=>{m.I(0x3008,pair.Item2);Eq(c.PoolLookup4D4F3C(0x3000,pair.Item1),0);});
foreach(var pair in new[]{(0,1),(1,2),(int.MaxValue-1,int.MaxValue)})
 foreach(ulong value in new[]{0UL,0x5000UL,ulong.MaxValue})
 Test("valid slot identity",(m,c)=>{
 m.I(0x3008,pair.Item2);m.U(0x3000,0x4000);m.U(0x4000+((ulong)pair.Item1<<3),value);
 Eq(c.PoolLookup4D4F3C(0x3000,pair.Item1),value);});
Test("root and slot are fresh each call",(m,c)=>{
 for(ulong n=0;n<2;n++){
 m.I(0x1138,0x200);m.I(0x113c,(int)n);m.U(0x1e8e4c8,0x2000+n*0x1000);
 m.U(0x12c9e0+n*0x1000,0x6000+n*0x1000);m.I(0x6008+n*0x1000,2);
 m.U(0x6000+n*0x1000,0x9000);m.U(0x9000+n*8,0xa000+n);
 Eq(c.Resolve5FFB94(0x1000),0xa000+n);}
});
Test("wrap addresses",(m,c)=>{
 ulong a=ulong.MaxValue-0x100;
 m.I(unchecked(a+0x138),0x200);m.I(unchecked(a+0x13c),1);
 m.U(0x1e8e4c8,ulong.MaxValue);m.U(0x12a9df,ulong.MaxValue-3);
 m.I(4,2);m.U(ulong.MaxValue-3,ulong.MaxValue-3);m.U(4,0xabc);
 Eq(c.Resolve5FFB94(a),0xabc);
});
Test("null pool not silently guarded",(m,c)=>{
 bool threw=false;try{c.PoolLookup4D4F3C(0,0);}catch(InvalidOperationException){threw=true;}
 Eq(threw?1UL:0,1);
});
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",scenarios,checks,strictOperations=operations,originalExecuted=false,productionAdapterProvided=false},new JsonSerializerOptions{WriteIndented=true}));
sealed class QueueMemory:IRelatedMemory {
 public Queue<(bool Wide,ulong Address,ulong Value)> Q=new();public int Operations;
 public void I(ulong a,int v)=>Q.Enqueue((false,a,unchecked((uint)v)));
 public void U(ulong a,ulong v)=>Q.Enqueue((true,a,v));
 ulong Read(bool wide,ulong a){if(Q.Count==0)throw new InvalidOperationException("unsupplied read");var e=Q.Dequeue();if(e.Wide!=wide||e.Address!=a)throw new Exception($"read order/address mismatch {a:x}");Operations++;return e.Value;}
 public int ReadI32(ulong a)=>unchecked((int)Read(false,a));public ulong ReadU64(ulong a)=>Read(true,a);
}
