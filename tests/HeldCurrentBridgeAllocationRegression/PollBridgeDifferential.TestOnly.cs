using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
 public static string RunPollBridgeDifferential()
 {
  var queue=new Recovered_RawNpcCommandQueue();var state=new WalkState(queue,Seed(1));object owner=new();
  var calls=new List<string>();int behavior=0;
  Known<int> Trigger(){calls.Add("trigger");if(behavior==1)throw new InvalidOperationException("trigger-probe");return Known<int>.Of(197);}
  Known<int>? Metric(){calls.Add("metric");if(behavior==2)throw new InvalidOperationException("metric-probe");return behavior==3?null:Known<int>.Of(-987);}
  var old=new HeldCurrentBridgeOracle(state,owner,Trigger,Metric);var current=new HeldCurrentBridge(state,owner,Trigger,Metric);
  long checks=0;var cases=new List<string>();
  (bool Success,Recovered_NpcCurrentByte Value,string? Error,string Calls) Read(INewHeldCurrentAuthority bridge,int offset)
  {calls.Clear();try {bool ok=bridge.TryRead(offset,out var value);return(ok,value,null,string.Join(',',calls));}catch(Exception ex){return(false,default,ex.GetType().FullName+":"+ex.Message,string.Join(',',calls));}}
  void Sweep(string name)
  {
   foreach(int offset in Enumerable.Range(-2,Recovered_NpcFreshConstruction.RepresentedExtent+5).Concat(new[]{int.MinValue,int.MaxValue}))
   {var a=Read(old,offset);var b=Read(current,offset);if(a!=b)throw new InvalidOperationException($"diff:{name}:{offset:x}:{a}:{b}");checks++;}
   cases.Add(name);
  }
  Sweep("known-full-attributes-empty-unknown-queue");
  for(int i=0;i<5;i++)queue.Recovered_StoreRaw(new(i,int.MinValue+i,int.MaxValue-i,-13*i,0,1234567));
  Sweep("full-source-known-queue");queue.Recovered_TryPopRaw(out _);Sweep("popped-preserved-operands");
  queue.Recovered_StoreRaw(new(-998,1,2,3,4,5));Sweep("wrapped-queue");
  for(int i=2;i<=5;i++){state.Data=Seed(i);Sweep("dynamic-state-"+i);}
  state.Data=Seed(8) with {Attributes=new Dictionary<int,int>(),SourceId=default,Flags138=default,Location=new(false,new(-1,-2,-3,-4,-5,-6,-7,-8,-9)),Context=new(false,new(-10,-11,-12,-13)),C=default,D=default,S=default};Sweep("unknown-with-values");
  state.Data=new WalkInitialState();Sweep("default-unknown-state");
  state.Data=Seed(10);behavior=1;Sweep("trigger-throws-order");behavior=2;Sweep("metric-throws-order");behavior=3;Sweep("metric-null-fallback");behavior=0;
  // Measure identical unsupported backing offsets where old bridge constructs all three arrays.
  for(int i=0;i<100;i++){old.TryRead(0xa50,out _);current.TryRead(0xa50,out _);}
  long before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<10000;i++){calls.Clear();old.TryRead(0xa50,out _);}long oldBytes=GC.GetAllocatedBytesForCurrentThread()-before;
  before=GC.GetAllocatedBytesForCurrentThread();for(int i=0;i<10000;i++){calls.Clear();current.TryRead(0xa50,out _);}long newBytes=GC.GetAllocatedBytesForCurrentThread()-before;
  return JsonSerializer.Serialize(new{status="passed",checks,cases,probeReads=10000,oldBytes,newBytes,notes="Bridge itself has no lifetime gate; actual released/stale runtime is exercised by unchanged E1 host tests. Callback call order and exception type/message compared on every offset."});
 }
 private static WalkInitialState Seed(int i)=>new(){SourceId=Known<uint>.Of((uint)i),OwnerIndex=Known<int>.Of(-i),Flags138=Known<int>.Of(0x12345678),Kind15C=Known<int>.Of(i),Action140=Known<int>.Of(-i),Callback148=Known<ulong>.Of(0xfedcba9876543210UL),Callback150=Known<long>.Of(long.MinValue+i),DispatchFlag158=Known<byte>.Of(255),Flags1448=Known<int>.Of(-1),Field14CC=Known<short>.Of(-123),Counter18B0=Known<int>.Of(111),Idle18C4=Known<int>.Of(222),Counter18CC=Known<int>.Of(333),FieldEFC=Known<int>.Of(444),Location=Known<SourceLocation>.Of(new(i,-i,17,32,int.MinValue,int.MaxValue,-1,900,1000)),Context=Known<MovementContext>.Of(new(i,-i,int.MinValue,int.MaxValue)),C=Known<Recovered_RawNpcCommand>.Of(new(1,i,3,4,5,6)),D=Known<Recovered_RawNpcCommand>.Of(new(7,8,-i,10,11,12)),S=Known<Recovered_RawNpcCommand>.Of(new(13,14,15,i,17,18)),Attributes=Enumerable.Range(0,0x7cc/4).ToDictionary(x=>x,x=>unchecked(x*12345*i))};
}
