using System.Buffers.Binary;
using System.Reflection;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerPreCheckerNotifications;
using Jianxia2.Server.GS.PlayerTaskSetter;
int checks=0;
void Check(bool ok){if(!ok)throw new Exception($"check {checks+1}");checks++;}
void Reject(Action action){try{action();}catch(Exception e)when(e is InvalidOperationException or TargetInvocationException){checks++;return;}throw new Exception("unknown/stale accepted");}
using var registry=new NewMobileRuntimeRegistry(MetricNavigation.Load(args[0]),NewMobileAdmissionMode.MetricRepeatedV1,1,()=>7);
NewMobileRuntimeHandle Prepare(uint id){var p=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);if(!MetricProjection.TryBusinessMirror(p,out var m))throw new Exception();return registry.PrepareMetric(new("a",id.ToString(),1,"p",id,100,100,m.XQ16,m.YQ16),p,new MetricFacing(1,0),id,new(100,100,100,100,100,100));}
var a=Prepare(1);var state=registry.InspectPlayerBacking(a);ulong p=state.PlayerAddress;
Check(registry.ReadPlayer32(a,p+0x6838)==0);
Check(registry.ReadPlayer32(a,p+0x683c)==0);
Check(registry.ReadPlayer32(a,p+0x6840)==0);
Check(registry.ReadPlayer64(a,p+0x6848)==p);
Reject(()=>registry.ReadPlayer32(a,p+0x6844));
Reject(()=>registry.ReadPlayer32(a,p+0x6830)); // independent WorkB gate remains unknown
var put=state.PlayerLifetime.GetType().GetMethod("Put32",BindingFlags.Instance|BindingFlags.NonPublic)!;
put.Invoke(state.PlayerLifetime,new object[]{0x683c,37u});
Check(registry.ReadPlayer32(a,p+0x683c)==37);
registry.BindPlayerConnection(a,new object(),0);registry.Publish(a);
var memory=new Memory(registry,a);var sender=new Sender();
new Recovered_PlayerPreCheckerNotifications(memory,sender).Status64926e(0,p);
Check(sender.Packet is {Length:13}&&sender.Packet[0]==0x8d&&sender.Link==0);
Check(BinaryPrimitives.ReadUInt32LittleEndian(sender.Packet!.AsSpan(5,4))==37);
registry.Retire(a);Reject(()=>registry.ReadPlayer32(a,p+0x683c));
Reject(()=>new Recovered_PlayerPreCheckerNotifications(memory,sender).Status64926e(0,p));
var b=Prepare(2);var next=registry.InspectPlayerBacking(b);
Check(next.PlayerAddress==p&&!ReferenceEquals(state.PlayerLifetime,next.PlayerLifetime));
Check(registry.ReadPlayer32(b,p+0x683c)==0&&registry.ReadPlayer64(b,p+0x6848)==p);
Reject(()=>registry.ReadPlayer32(b,p+0x6844));
Console.WriteLine($"PASS {checks} actual owned status-member checks; notification sender is fixture-only, no coordinator or transport enabled.");
sealed class Memory(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle):IExternal_PlayerCallbackMemory
{
 public uint Read32(ulong a)=>registry.ReadPlayer32(handle,a);
 public ulong Read64(ulong a)=>a==Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot?0x1000UL:a==0x131b20?1UL:registry.ReadPlayer64(handle,a);
 public void Write32(ulong a,uint v)=>throw new InvalidOperationException("read-only notification fixture");
}
sealed class Sender:IExternal_PlayerTaskNativeSender
{public byte[]? Packet;public int Link;public void Invoke(ulong sender,int link,ReadOnlySpan<byte> bytes){if(sender!=1)throw new Exception();Link=link;Packet=bytes.ToArray();}}
