using System.Buffers.Binary;
using Jianxia2.Server.GS.CacheReset;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.PlayerCheckerBinding;
using Jianxia2.Server.GS.PlayerCallbackBinding;
using Jianxia2.Server.GS.PlayerPreCheckerBusinessLeaves;
using Jianxia2.Server.GS.PlayerCheckerTail;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;

int passed=0,failed=0;
void Check(bool value,string reason="assertion") { if(!value) throw new Exception(reason); }
void Throws<T>(Action call) where T:Exception {try{call();}catch(T){return;}throw new Exception("Expected "+typeof(T).Name);}
void Test(string name,Action call){try{call();passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine("FAIL "+name+": "+e);}}
Test("Binding preserves every borrowed byte and source identity",()=>{
 var f=new Fixture();var before=f.Bytes.ToArray();var b=f.Bind(applyReset:false);Check(before.SequenceEqual(f.Bytes));Check(ReferenceEquals(b.PlayerLifetime,f.Owner));Check(b.CheckerAddress==Fixture.C&&b.PlayerAddress==Fixture.P&&b.CheckerGeneration==1);Check(f.Memory.Trace.Count==0&&!b.HasAppliedOwnerReset);
});
Test("Constructor null owner is not readiness; reached reset binds owner and slot zero",()=>{
 var f=new Fixture();var b=f.Bind(applyReset:false);Check(b.Read64(Fixture.C+0x1a0)==0);Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C));b.Write32(Fixture.C+0xa0,7);b.Write32(Fixture.C+0xb0,123);b.ApplyReachedOwnerResetAt4dafa4();Check(b.HasAppliedOwnerReset&&b.Read64(Fixture.C+0x1a0)==Fixture.P&&f.Slot==0&&b.Read32(Fixture.C+0xb0)==0);Check(f.Memory.Trace.Count==0);Throws<InvalidOperationException>(()=>b.ApplyReachedOwnerResetAt4dafa4());
});
Test("Supplying owner word alone does not replace reached reset event",()=>{
 var f=new Fixture();BinaryPrimitives.WriteUInt64LittleEndian(f.Bytes.AsSpan(0x1a0),Fixture.P);var b=f.Bind(applyReset:false);Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C));Check(!b.HasAppliedOwnerReset&&f.Memory.Trace.Count==0);
});
Test("All raw widths read the same little-endian checker bytes",()=>{
 var f=new Fixture();var b=f.Bind();for(int i=0;i<8;i++)f.Bytes[0xa8+i]=(byte)(i+1);Check(b.Read8(Fixture.C+0xa8)==1);Check(b.Read16(Fixture.C+0xa8)==0x0201);Check(b.Read32(Fixture.C+0xa8)==0x04030201);Check(b.Read64(Fixture.C+0xa8)==0x0807060504030201);Check(f.Memory.Trace.Count==0);
});
Test("Writes update canonical backing without copyback",()=>{
 var f=new Fixture();var b=f.Bind();b.Write32(Fixture.C+0xb0,0x11223344);b.Write8(Fixture.C+0xb1,0x99);Check(BinaryPrimitives.ReadUInt32LittleEndian(f.Bytes.AsSpan(0xb0))==0x11229944);Check(f.Memory.Trace.Count==0);
});
Test("External widths forward once and unknown bytes still fail",()=>{
 var f=new Fixture();var b=f.Bind();f.Memory.Put(0x500000,0x0807060504030201,8);Check(b.Read8(0x500000)==1&&b.Read16(0x500000)==0x0201&&b.Read32(0x500000)==0x04030201&&b.Read64(0x500000)==0x0807060504030201);Check(f.Memory.Trace.SequenceEqual(new[]{"r1:500000","r2:500000","r4:500000","r8:500000"}));Throws<InvalidOperationException>(()=>b.Read32(0x600000));
});
Test("External writes preserve caller-owned state",()=>{
 var f=new Fixture();var b=f.Bind();b.Write32(Fixture.P+0x2fc,9);b.Write8(Fixture.P+0xbc,1);Check(f.Memory.Read32(Fixture.P+0x2fc)==9&&f.Memory.Read8(Fixture.P+0xbc)==1);
});
Test("Crossing canonical range fails before any outside fallback",()=>{
 var f=new Fixture();var b=f.Bind();Throws<InvalidOperationException>(()=>b.Read16(Fixture.C-1));Throws<InvalidOperationException>(()=>b.Read32(Fixture.C+447));Throws<InvalidOperationException>(()=>b.Read64(Fixture.C+444));Throws<InvalidOperationException>(()=>b.Write32(Fixture.C-2,1));Check(f.Memory.Trace.Count==0);
});
Test("Exact first and last bytes stay in canonical range",()=>{
 var f=new Fixture();var b=f.Bind();b.Write8(Fixture.C,0x12);b.Write8(Fixture.C+447,0x34);Check(f.Bytes[0]==0x12&&f.Bytes[447]==0x34);Check(b.Read8(Fixture.C+447)==0x34);Check(f.Memory.Trace.Count==0);
});
Test("Address overflow is rejected",()=>{
 var f=new Fixture();var b=f.Bind();Throws<OverflowException>(()=>b.Read64(ulong.MaxValue-3));Throws<OverflowException>(()=>f.Bind(player:ulong.MaxValue-1));
});
Test("Binding rejects wrong owner shape null and zero generation",()=>{
 var f=new Fixture();Throws<ArgumentException>(()=>f.Bind(bytes:new byte[447]));Throws<ArgumentOutOfRangeException>(()=>f.Bind(player:0));Throws<ArgumentOutOfRangeException>(()=>f.Bind(generation:0));Throws<ArgumentNullException>(()=>f.Bind(owner:null));BinaryPrimitives.WriteUInt64LittleEndian(f.Bytes.AsSpan(0x1a0),Fixture.P+1);Throws<InvalidOperationException>(()=>f.Bind());
});
Test("Only the exact reached P plus 5cf0 address invokes checker",()=>{
 var f=new Fixture();var b=f.Bind();Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C+1));Check(f.Slot==8&&f.Memory.Trace.Count==0&&b.LastNormalOutcome is null);b.CallChecker52f74e(Fixture.C);Check(f.Slot==9&&b.LastNormalOutcome==CheckerTickOutcome.Completed);
});
Test("Owner rebinding cannot silently move an existing lifetime",()=>{
 var f=new Fixture();var b=f.Bind();BinaryPrimitives.WriteUInt64LittleEndian(f.Bytes.AsSpan(0x1a0),Fixture.P+8);Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C));Check(f.Memory.Trace.Count==0);
});
Test("Tail retirement uses canonical external counter and link",()=>{
 var f=new Fixture();var b=f.Bind();f.Memory.Put(Fixture.P+0x8731c,1,4);var result=Recovered_PlayerCheckerTail.RunAt4dc7a0(Fixture.P,b,b);Check(result==New_PlayerCheckerContinuation.EnclosingEpilogue4dcea0&&f.Slot==8&&b.LastNormalOutcome is null);Check(f.Memory.Read32(Fixture.P+0x2fc)==uint.MaxValue);
});
Test("Tail reaches the real composition over persistent member bytes",()=>{
 var f=new Fixture();var b=f.Bind();f.Memory.Put(Fixture.P+0x8731c,2,4);var result=Recovered_PlayerCheckerTail.RunAt4dc7a0(Fixture.P,b,b);Check(result==New_PlayerCheckerContinuation.AfterChecker4dc7f8&&f.Slot==9&&b.LastNormalOutcome==CheckerTickOutcome.Completed);Check(b.Read32(Fixture.C+0xa0)==9&&f.Memory.Read32(Fixture.P+0x8731c)==1);
});
Test("Negative source link remains a real checker exit",()=>{
 var f=new Fixture();var b=f.Bind();f.Memory.Put(Fixture.P+0x2fc,uint.MaxValue,4);b.CallChecker52f74e(Fixture.C);Check(f.Slot==8&&b.LastNormalOutcome==CheckerTickOutcome.NegativeLink);Check(f.Memory.Trace.SequenceEqual(new[]{"r4:1002fc"}));
});
Test("Provider failure preserves the tail committed prefix",()=>{
 var f=new Fixture();var b=f.Bind();f.Memory.Put(Fixture.P+0x8731c,2,4);f.Memory.Remove(Fixture.P+0x2fc,4);Throws<InvalidOperationException>(()=>Recovered_PlayerCheckerTail.RunAt4dc7a0(Fixture.P,b,b));Check(f.Memory.Read32(Fixture.P+0x8731c)==1&&f.Slot==8&&b.LastNormalOutcome is null);b.Retire();Check(b.IsRetired);
});
Test("Existing reset writes are immediately visible without rebinding",()=>{
 var f=new Fixture();var b=f.Bind();b.Write32(Fixture.C+0xb0,123);Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(f.Bytes);Check(b.Read32(Fixture.C+0xb0)==0&&b.Read32(Fixture.C+0xa0)==8);
});
Test("Task facade and checker share one member backing",()=>{
 var f=new Fixture();var b=f.Bind();using var task=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(Fixture.P+0x68f8);using var config=Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(0xa00000,new UnusedFactory());var memory=new New_PlayerSegmentMemory(task,config,b);memory.Write32(Fixture.C+0xb0,456);Check(b.Read32(Fixture.C+0xb0)==456&&BinaryPrimitives.ReadUInt32LittleEndian(f.Bytes.AsSpan(0xb0))==456);memory.Write32(task.Address+4,99);Check(memory.Read32(task.Address+4)==99&&f.Memory.Trace.Count==0);
});
Test("Business facade keeps QWORD stores in same checker and external backing",()=>{
 var f=new Fixture();var b=f.Bind();using var task=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(Fixture.P+0x68f8);using var config=Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(0xa00000,new UnusedFactory());var memory=new New_PlayerBusinessMemory(task,config,b);memory.Write64(Fixture.C+0xa8,0x1122334455667788);Check(memory.Read64(Fixture.C+0xa8)==0x1122334455667788&&BinaryPrimitives.ReadUInt64LittleEndian(f.Bytes.AsSpan(0xa8))==0x1122334455667788);memory.Write64(Fixture.P+0xb0,0x8877665544332211);Check(f.Memory.Read64(Fixture.P+0xb0)==0x8877665544332211);Throws<InvalidOperationException>(()=>memory.Write64(Fixture.C+444,1));
});
Test("Retirement revokes every access without destroying borrowed bytes",()=>{
 var f=new Fixture();var b=f.Bind();var before=f.Bytes.ToArray();b.Retire();b.Retire();Throws<InvalidOperationException>(()=>b.Read8(Fixture.C));Throws<InvalidOperationException>(()=>b.Read32(Fixture.P+0x2fc));Throws<InvalidOperationException>(()=>b.Write8(Fixture.C,0));Throws<InvalidOperationException>(()=>b.Write32(Fixture.P+0x2fc,0));Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C));Check(before.SequenceEqual(f.Bytes));
});
Test("Address reuse gets a new binding and cannot revive old object",()=>{
 var f=new Fixture();var old=f.Bind();old.Retire();var replacement=f.Bind(owner:new object(),generation:2);replacement.CallChecker52f74e(Fixture.C);Check(f.Slot==9&&!ReferenceEquals(old.PlayerLifetime,replacement.PlayerLifetime));Throws<InvalidOperationException>(()=>old.CallChecker52f74e(Fixture.C));
});
Test("Reentry fails before nested source work and releases only call guard",()=>{
 var f=new Fixture();var b=f.Bind();f.Memory.BeforeRead=()=>b.CallChecker52f74e(Fixture.C);Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C));Check(f.Slot==8);f.Memory.BeforeRead=null;b.CallChecker52f74e(Fixture.C);Check(f.Slot==9);
});
Test("Active alias write and retirement are explicit NEW refusals",()=>{
 var f=new Fixture();var b=f.Bind();f.Memory.BeforeRead=()=>b.Write32(Fixture.C+0xb0,42);Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C));Check(b.Read32(Fixture.C+0xb0)==0);f.Memory.BeforeRead=()=>b.Retire();Throws<InvalidOperationException>(()=>b.CallChecker52f74e(Fixture.C));Check(!b.IsRetired&&f.Slot==8);
});
Test("19d8 setter writes Player before fresh resolver then exact NPC",()=>{
 var f=new Fixture();var b=f.Bind();var setter=new Recovered_PlayerNpcFlag19d8(b);setter.SetAt4e7c5a(Fixture.P,7);Check(f.Memory.Trace.SequenceEqual(new[]{"w4:192978","r4:100178","r4:100178","r8:1e8e4c8","r8:32a9e8","r4:300008","r8:300000","r8:400008","w4:7019d8"}));Check(f.Memory.Read32(Fixture.P+0x92978)==7&&f.Memory.Read32(Fixture.N+0x19d8)==7);Check(f.Slot==8&&b.LastNormalOutcome is null);
});
Test("19d8 setter null NPC preserves Player write and skips NPC store",()=>{
 var f=new Fixture();f.Memory.Put(Fixture.Table+8,0,8);var setter=new Recovered_PlayerNpcFlag19d8(f.Memory);setter.SetAt4e7c5a(Fixture.P,4);Check(f.Memory.Read32(Fixture.P+0x92978)==4);Check(!f.Memory.Trace.Any(x=>x=="w4:7019d8"));
});
Test("19d8 setter unknown resolver preserves committed Player prefix",()=>{
 var f=new Fixture();f.Memory.Remove(Fixture.P+0x178,4);var setter=new Recovered_PlayerNpcFlag19d8(f.Memory);Throws<InvalidOperationException>(()=>setter.SetAt4e7c5a(Fixture.P,9));Check(f.Memory.Read32(Fixture.P+0x92978)==9);Check(!f.Memory.Trace.Any(x=>x=="w4:7019d8"));
});
Test("19d8 setter does not normalize raw values or coalesce equal writes",()=>{
 var f=new Fixture();var setter=new Recovered_PlayerNpcFlag19d8(f.Memory);foreach(uint value in new uint[]{0,1,2,0x80000000,uint.MaxValue}){setter.SetAt4e7c5a(Fixture.P,value);Check(f.Memory.Read32(Fixture.P+0x92978)==value&&f.Memory.Read32(Fixture.N+0x19d8)==value);}f.Memory.Trace.Clear();setter.SetAt4e7c5a(Fixture.P,uint.MaxValue);Check(f.Memory.Trace.Count(x=>x.StartsWith("w4:"))==2);
});
Test("19d8 setter freshly resolves changed pool pointer on each event",()=>{
 var f=new Fixture();var setter=new Recovered_PlayerNpcFlag19d8(f.Memory);setter.SetAt4e7c5a(Fixture.P,3);f.Memory.Put(Fixture.Table+8,0x800000,8);setter.SetAt4e7c5a(Fixture.P,5);Check(f.Memory.Read32(Fixture.N+0x19d8)==3&&f.Memory.Read32(0x8019d8)==5);
});
Console.WriteLine($"RESULT passed={passed} failed={failed}");return failed==0?0:1;

// Synthetic backing qualification is deliberately explicit. No Host Player or
// original constructor provenance is claimed by this fixture.
sealed class Fixture:IExternal_CheckerRoutingBoundaries
{
 public const ulong P=0x100000,C=P+0x5cf0,G=0x200000,Pool=0x300000,Table=0x400000,N=0x700000;
 public readonly object Owner=new();public readonly byte[] Bytes=new byte[448];public readonly StrictMemory Memory=new();
 public int Slot=>BinaryPrimitives.ReadInt32LittleEndian(Bytes.AsSpan(0xa0));
 public Fixture(){Recovered_CheckerDataReset.Recovered_InitializeDataState(Bytes);Memory.Put(P+0x2fc,7,4);Memory.Put(P+0x178,1,4);Memory.Put(P+0x8731c,uint.MaxValue,4);Memory.Put(0x1e8e4c8,G,8);Memory.Put(G+0x12a9e8,Pool,8);Memory.Put(Pool,Table,8);Memory.Put(Pool+8,2,4);Memory.Put(Table+8,N,8);}
 public New_PlayerCheckerBinding Bind(ulong player=P,byte[]? bytes=null,ulong generation=1,bool applyReset=true)=>Bind(Owner,player,bytes,generation,applyReset);
 public New_PlayerCheckerBinding Bind(object? owner,ulong player=P,byte[]? bytes=null,ulong generation=1,bool applyReset=true){var b=new New_PlayerCheckerBinding(owner!,player,bytes??Bytes,generation,Memory,new New_RelationArena(0,1,ReadOnlySpan<byte>.Empty),this,new Recovered_RecordStore(Array.Empty<(byte[],int)>(),0,Array.Empty<ulong?>(),new Dictionary<ulong,Recovered_RelationRecord>()),new Recovered_RelationState(),_=>throw new Exception("Unexpected diagnostic"));if(applyReset){b.ApplyReachedOwnerResetAt4dafa4();b.Write32(C+0xa0,8);}Memory.Trace.Clear();return b;}
 public int DirectSender130b20(ulong sender,int link,ReadOnlySpan<byte> packet,int length)=>throw new Exception("No send expected in storage-binding tests");
 public void Aoi64844a(ulong command,ulong npc,Span<byte> packet,int length,int budget)=>throw new Exception("No AOI expected in storage-binding tests");
}
sealed class StrictMemory:IExternal_PlayerSegmentStorage,IExternal_PlayerBindingMemory
{
 readonly Dictionary<ulong,byte> bytes=new();public readonly List<string> Trace=new();public Action? BeforeRead;
 public void Put(ulong a,ulong v,int width){for(int i=0;i<width;i++)bytes[a+(ulong)i]=unchecked((byte)(v>>(8*i)));}
 public void Remove(ulong a,int width){for(int i=0;i<width;i++)bytes.Remove(a+(ulong)i);}
 ulong Read(ulong a,int width){Trace.Add($"r{width}:{a:x}");BeforeRead?.Invoke();ulong value=0;for(int i=0;i<width;i++){if(!bytes.TryGetValue(a+(ulong)i,out byte b))throw new InvalidOperationException("Unknown authoritative outside byte");value|=(ulong)b<<(8*i);}return value;}
 public byte Read8(ulong a)=>checked((byte)Read(a,1));public ushort Read16(ulong a)=>checked((ushort)Read(a,2));public uint Read32(ulong a)=>checked((uint)Read(a,4));public ulong Read64(ulong a)=>Read(a,8);
 public void Write8(ulong a,byte v){Trace.Add($"w1:{a:x}");Put(a,v,1);}public void Write32(ulong a,uint v){Trace.Add($"w4:{a:x}");Put(a,v,4);}
 public void Write64(ulong a,ulong v){Trace.Add($"w8:{a:x}");Put(a,v,8);}
}
sealed class UnusedFactory:IExternal_PlayerTaskTableFactory {public IExternal_PlayerTaskTable? OpenF5a0d4(string p,int a,int b)=>throw new Exception("Configuration load was not requested");}
