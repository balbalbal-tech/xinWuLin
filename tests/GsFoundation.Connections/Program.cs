using System.Collections.Concurrent;
using System.Text.Json;
using Jianxia2.Server.GS;
using R = Jianxia2.Server.GS.Recovered_LinkResult;

int assertions=0,scenarios=0;
void Check(bool condition,string message){Interlocked.Increment(ref assertions);if(!condition)throw new Exception(message);}
void Run(string name,Action action){int n=assertions;action();scenarios++;Console.WriteLine($"PASS {name}: {assertions-n:N0} assertions");}
Recovered_LinkHandle Connect(Recovered_LinkPool p,object? connection=null,uint time=100){Check(p.Recovered_OnConnected(connection??new object(),time,out var h)==R.Success,"connect");return h;}
Recovered_LinkSnapshot Read(Recovered_LinkPool p,Recovered_LinkHandle h){Check(p.Recovered_Read(h,out var s)==R.Success,"read");return s;}

Run("ELF evidence and explicit diagnostic labels",()=>{
 using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"connection-evidence.json")));
 Check(doc.RootElement.GetProperty("elfSha256").GetString()==Recovered_LinkEvidence.ElfSha256,"ELF pin");
 Check(Recovered_LinkEvidence.NativeRecordStride==136,"0x88");
 var labels=doc.RootElement.GetProperty("diagnosticStateLabels");Check(labels.GetProperty("notAnEnumSymbol").GetBoolean(),"not invented enum");
 foreach(var row in labels.GetProperty("entries").EnumerateArray())Check(Recovered_LinkEvidence.DiagnosticStateLabels[row.GetProperty("rawState").GetInt32()]==row.GetProperty("label").GetString(),"original diagnostic label");
 foreach(var f in doc.RootElement.GetProperty("functions").EnumerateArray())Check(f.GetProperty("exactDynamicSymbols").GetArrayLength()==0,"no original method/class invention");
});
Run("initialization, original positive-capacity boundary and NEW budget",()=>{
 var p=new Recovered_LinkPool();Check(p.Capacity==0&&p.UsedCount==0,"empty initial");
 Check(p.Recovered_OnConnected(new object(),0,out _)==R.Uninitialized,"uninitialized");
 foreach(int n in new[]{int.MinValue,-1,0,Recovered_LinkPool.NewMaximumCapacity+1,int.MaxValue})Check(p.Recovered_Init(n)==R.InvalidCapacity,"capacity guard");
 Check(p.Recovered_Init(4)==R.Success,"init4");var h=Connect(p);
 Check(p.Recovered_Init(0)==R.InvalidCapacity&&p.Capacity==4&&p.UsedCount==1,"rejected init preserves live pool");Read(p,h);
});
Run("instruction-derived dense permutation release/reuse sequence",()=>{
 var p=new Recovered_LinkPool();p.Recovered_Init(4);var handles=Enumerable.Range(0,4).Select(_=>Connect(p)).ToArray();
 Check(handles.Select(h=>h.RawLinkId).SequenceEqual(new[]{0,1,2,3}),"initial one-based allocation minus1");
 Check(p.Recovered_OnConnected(new object(),0,out _)==R.PoolFull&&p.Capacity==4,"full does not expand");
 Check(p.Recovered_ReleaseSlot(handles[1],out _)==R.Success,"remove position2 swaps final index4");
 Check(p.Recovered_ActiveRawLinkIds().SequenceEqual(new[]{0,3,2}),"used permutation 1,4,3");
 Check(p.Recovered_ReleaseSlot(handles[0],out _)==R.Success,"remove position1 swaps current final index3");
 Check(p.Recovered_ActiveRawLinkIds().SequenceEqual(new[]{2,3}),"used permutation 3,4");
 var before=p.Recovered_ActiveRawLinkIds();Check(p.Recovered_ReleaseSlot(handles[1],out _)==R.InvalidHandle,"duplicate release NEW rejection");
 Check(p.Recovered_ActiveRawLinkIds().SequenceEqual(before)&&p.UsedCount==2,"duplicate leaves original allocator unchanged");
 var a=Connect(p);var b=Connect(p);Check(a.RawLinkId==0&&b.RawLinkId==1,"freed slots reused in actual original order");
 Check(p.Recovered_ActiveRawLinkIds().SequenceEqual(new[]{2,3,0,1}),"final dense order");
});
Run("OnConnected raw fields, unknown clock units, explicit modular arithmetic",()=>{
 var p=new Recovered_LinkPool();p.Recovered_Init(2);var h=Connect(p,time:uint.MaxValue-20);var s=Read(p,h);
 Check(s.RawStateAt0x60==0&&s.RawPlayerIndexAt0x5c==0,"native initial fields");Check(s.RawValueAt0x48==69&&s.RawValueAt0x4c==5,"raw add90 wraps32bits, not guessed milliseconds");
 for(int raw=0;raw<5;raw++){Check(p.Recovered_SetRawState(h,raw)==R.Success,"raw state store");Check(Read(p,h).RawStateAt0x60==raw,"raw state load");}
 foreach(int bad in new[]{int.MinValue,-1,5,int.MaxValue})Check(p.Recovered_SetRawState(h,bad)==R.InvalidRawState,"NEW state domain");
 Check(p.Recovered_SetRawPlayerIndex(h,123)==R.Success&&Read(p,h).RawPlayerIndexAt0x5c==123,"raw player store/load, no role attach");
 Check(p.Recovered_SetRawPlayerIndex(h,-1)==R.InvalidPlayerIndex,"NEW nonnegative domain");
 Check(p.Recovered_SetRawPlayerIndex(h,0)==R.Success,"clear raw field");
 var copy=p.Recovered_ActiveRawLinkIds();copy[0]=999;Check(p.Recovered_ActiveRawLinkIds()[0]==h.RawLinkId,"observations cannot alter permutation");
});
Run("null and duplicate opaque references without invoking user code",()=>{
 var p=new Recovered_LinkPool();p.Recovered_Init(2);Check(p.Recovered_OnConnected(null,0,out _)==R.NullConnection,"null source check");
 object key=new ExplosiveEquality();var h=Connect(p,key);Check(p.Recovered_OnConnected(key,0,out _)==R.DuplicateConnection,"NEW reference duplicate");
 Connect(p,new ExplosiveEquality());Check(p.UsedCount==2,"reference equality, never user Equals/GetHashCode");
 p.Recovered_ReleaseSlot(h,out _);var reuse=Connect(p,key);Check(reuse.RawLinkId==h.RawLinkId&&reuse.NewGeneration>h.NewGeneration,"reference can reconnect after local release");
});
Run("generation, cross-pool and out-of-bounds safety",()=>{
 var p=new Recovered_LinkPool();p.Recovered_Init(1);var h=Connect(p);p.Recovered_ReleaseSlot(h,out _);var n=Connect(p);
 Check(p.Recovered_Read(h,out _)==R.InvalidHandle&&p.Recovered_SetRawState(h,3)==R.InvalidHandle&&p.Recovered_ReleaseSlot(h,out _)==R.InvalidHandle,"old life cannot touch reused slot");
 var q=new Recovered_LinkPool();q.Recovered_Init(1);var other=Connect(q);Check(p.Recovered_Read(other,out _)==R.InvalidHandle,"cross-pool");
 foreach(var bad in new[]{default(Recovered_LinkHandle),n with{RawLinkId=-1},n with{RawLinkId=1},n with{RawLinkId=int.MaxValue},n with{NewGeneration=0},n with{NewGeneration=ulong.MaxValue}})
 {Check(p.Recovered_Read(bad,out _)==R.InvalidHandle,"bad handle read");Check(p.Recovered_ReleaseSlot(bad,out _)==R.InvalidHandle,"bad handle release");}
 Check(p.UsedCount==1&&Read(p,n).RawStateAt0x60==0,"invalid operations preserve record");
});
Run("reinit/clear invalidate handles and never reset generation",()=>{
 var p=new Recovered_LinkPool();p.Recovered_Init(3);var old=Connect(p);Check(p.Recovered_Init(5)==R.Success&&p.Capacity==5&&p.UsedCount==0,"explicit reinit resets, not online expand");
 var fresh=Connect(p);Check(fresh.RawLinkId==0&&fresh.NewGeneration>old.NewGeneration&&p.Recovered_Read(old,out _)==R.InvalidHandle,"reinit stale guard");
 p.Recovered_ClearLocal();p.Recovered_ClearLocal();Check(p.Capacity==0&&p.UsedCount==0,"idempotent local clear");
 Check(p.Recovered_Read(fresh,out _)==R.InvalidHandle,"clear invalidates");p.Recovered_Init(1);var last=Connect(p);Check(last.NewGeneration>fresh.NewGeneration,"generation survives clear/init");
});
Run("NEW generation exhaustion refuses without slot mutation",()=>{
 var p=new Recovered_LinkPool(ulong.MaxValue-1);p.Recovered_Init(1);var h=Connect(p);Check(h.NewGeneration==ulong.MaxValue,"last allowed generation");p.Recovered_ReleaseSlot(h,out _);
 Check(p.Recovered_OnConnected(new object(),0,out _)==R.GenerationExhausted&&p.UsedCount==0,"no wrap or allocation");p.Recovered_Init(2);
 Check(p.Recovered_OnConnected(new object(),0,out _)==R.GenerationExhausted&&p.UsedCount==0,"init cannot reset exhaustion");
});
Run("20,000 random steps against independent dense-order model",()=>{
 const int cap=31;var p=new Recovered_LinkPool();p.Recovered_Init(cap);var permutation=Enumerable.Range(0,cap).ToList();var live=new Dictionary<int,Recovered_LinkHandle>();int used=0;var random=new Random(0x49c282);
 for(int step=0;step<20000;step++){
  if(random.Next(2)==0){var result=p.Recovered_OnConnected(new object(),(uint)step,out var h);if(used==cap)Check(result==R.PoolFull,"model full");else{Check(result==R.Success&&h.RawLinkId==permutation[used],"model next order entry");live.Add(h.RawLinkId,h);used++;}}
  else if(used>0){int position=random.Next(used);int id=permutation[position];var h=live[id];Check(p.Recovered_ReleaseSlot(h,out _)==R.Success,"model release");(permutation[position],permutation[used-1])=(permutation[used-1],permutation[position]);used--;live.Remove(id);Check(p.Recovered_ReleaseSlot(h,out _)==R.InvalidHandle,"repeat release no mutation");}
  Check(p.UsedCount==used&&p.Capacity==cap,"model count");Check(p.Recovered_ActiveRawLinkIds().SequenceEqual(permutation.Take(used)),"model dense prefix");
 }
});
Run("NEW synchronized local pool under concurrent allocation/release",()=>{
 const int cap=64;var p=new Recovered_LinkPool();p.Recovered_Init(cap);var handles=new ConcurrentBag<Recovered_LinkHandle>();
 Parallel.For(0,256,_=>{var result=p.Recovered_OnConnected(new object(),0,out var h);Check(result is R.Success or R.PoolFull,"parallel outcome");if(result==R.Success)handles.Add(h);});
 Check(handles.Count==cap&&handles.Select(h=>h.RawLinkId).Distinct().Count()==cap&&p.UsedCount==cap,"no concurrent duplicate slot");
 Parallel.ForEach(handles,h=>Check(p.Recovered_ReleaseSlot(h,out _)==R.Success,"parallel release"));Check(p.UsedCount==0,"all local slots released");
});
Console.WriteLine($"PASS {scenarios}/{scenarios} scenarios; {assertions:N0} assertions. In-memory bookkeeping only; no native GS, port, authentication, role attach or worlddb.");
sealed class ExplosiveEquality
{
 public override bool Equals(object? obj)=>throw new Exception("must not call external Equals");
 public override int GetHashCode()=>throw new Exception("must not call external GetHashCode");
}
