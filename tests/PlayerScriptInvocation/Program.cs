using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.RegionReceivers;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.MobileWorldRegions;

int checks=0;
void Check(bool condition) {if(!condition)throw new Exception($"check {checks+1}");checks++;}
void Reject(Action action) {try{action();}catch(Exception e) when(e is InvalidOperationException or InvalidDataException or NotSupportedException or ArgumentException){checks++;return;}throw new Exception("expected rejection");}
string root=args.Length==1?Path.GetFullPath(args[0]):Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../"));
var eastMap=MobileMapDefinition.Resolve(25,true);var westMap=MobileMapDefinition.Resolve(8,true);
var eastNav=MetricNavigation.Load(Path.Combine(root,eastMap.NavigationRelativePath),eastMap);
var westNav=MetricNavigation.Load(Path.Combine(root,westMap.NavigationRelativePath),westMap);
byte[] mapList=Convert.FromBase64String("W0xpc3RdDQoxMDA9va3Ez8f4XMiq1t0NCjEwNT29rcTPx/hcyKrW3biuzvcNCg==");
byte[] eastWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] westWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50PdW9trfXqrrNxr0NCnJlY3Q9ODUsODcsMTAxLDEwMQ0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAwMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] deployment="[WorldList]\nWorld_105=1\nWorld_100=1\n"u8.ToArray(); // NEW finite deployment, not historic server state.
using var set=New_MobileWorldRegionSet.Load(mapList,deployment,1,[1],[new(eastNav,eastWor),new(westNav,westWor)]);
var east=set.FindBySourceMapId(100)!;var west=set.FindBySourceMapId(105)!;

using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);
using var a=pool.CreateRegistry(eastNav,2);using var b=pool.CreateRegistry(westNav,2);
using var eastMembers=a.CreateTypedRegionMembership(east);using var westMembers=b.CreateTypedRegionMembership(west);
using var duplicateSet=New_MobileWorldRegionSet.Load(mapList,deployment,1,[1],[new(eastNav,eastWor),new(westNav,westWor)]);
Reject(()=>a.CreateTypedRegionMembership(duplicateSet.FindBySourceMapId(100)!));
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry registry,MetricNavigation nav)
{
 var p=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);MetricProjection.TryBusinessMirror(p,nav.Map,out var m);
 var h=registry.PrepareMetric(new("account","1",1,"player",1,100,100,m.XQ16,m.YQ16),p,new(1,0),1,new(100,100,100,100,100,100));
 registry.Publish(h);return h;
}
var h=Prepare(a,eastNav);
var held=(Recovered_NpcFreshConstruction)a.Inspect(h).RootLifetime;
Check(a.ReadPlayerSubWorldIndex(h)==east.WorldIndex);
uint CurrentScript()=>a.ReadPlayer32(h,checked(a.InspectPlayerBacking(h).PlayerAddress+0x875a8));
uint initialScript=CurrentScript();
var outer=a.BeginPlayerScriptInvocation(h,0x12345678);
Check(CurrentScript()==0x12345678);
var inner=a.BeginPlayerScriptInvocation(h,0x87654321);
Check(CurrentScript()==0x87654321);
Reject(()=>outer.RestoreAfterOrdinaryReturn());
Check(CurrentScript()==0x87654321);
inner.RestoreAfterOrdinaryReturn();
Check(CurrentScript()==0x12345678);
Reject(()=>inner.RestoreAfterOrdinaryReturn());
byte[] fixedPath=Convert.FromHexString("5c7363726970745cd6d0d4adb6fec7f85cb3c9b6bc5c6e70635ccad5b8fbd1a7cfb02e6c7561");
a.AssignPlayerFixedLearningScript(h,fixedPath,0x4d26ea8f);
Check(CurrentScript()==0x4d26ea8f&&held.ReadKnownDword(0x10f8)==0x4d26ea8f);
byte[] padded=new byte[80];fixedPath.CopyTo(padded,0);
for(int i=0;i<80;i+=4)Check(held.ReadKnownDword(0x1058+i)==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(padded.AsSpan(i,4)));
outer.RestoreAfterOrdinaryReturn();
Check(CurrentScript()==initialScript&&held.ReadKnownDword(0x10f8)==0x4d26ea8f);
var failedOrdinary=a.BeginPlayerScriptInvocation(h,0xaabbccdd);
// Simulate only the ordinary-return storage boundary, not a Lua invocation.
failedOrdinary.RestoreAfterOrdinaryReturn();
Check(CurrentScript()==initialScript);
Reject(()=>a.AssignPlayerFixedLearningScript(h,"wrong"u8,0x4d26ea8f));
Check(CurrentScript()==initialScript&&held.ReadKnownDword(0x10f8)==0x4d26ea8f);

Check(held.ReadKnownDword(0x74)==(uint)east.WorldIndex);
Check(east.WorldIndex!=100&&east.WorldIndex!=25&&west.WorldIndex!=105&&west.WorldIndex!=8);
foreach(int offset in new[]{0x7c,0x80,0x84,0x8c,0x90})Reject(()=>held.ReadKnownDword(offset));
Check(!a.Capture(h).Root.Location.IsKnown&&!a.Capture(h).Root.Context.IsKnown);
var arrival=new MetricPoint(westMap.SpawnX,westMap.SpawnZ);MetricProjection.TryBusinessMirror(arrival,westMap,out var mirror);
var input=h.Input with {SelectionEpoch=h.Input.SelectionEpoch+1,XQ16=mirror.XQ16,YQ16=mirror.YQ16};
using(var unboundTarget=pool.CreateRegistry(westNav,2))
{
 Reject(()=>a.PrepareBoundedTransfer(h,unboundTarget,input,arrival,new(1,0),2));
 Check(a.ReadPlayerSubWorldIndex(h)==east.WorldIndex);
}
using(var aborted=a.PrepareBoundedTransfer(h,b,input,arrival,new(1,0),2))
{
 a.ValidateBoundedTransfer(aborted);
 Check(a.ReadPlayerSubWorldIndex(h)==east.WorldIndex&&held.ReadKnownDword(0x74)==(uint)east.WorldIndex);
}
Check(a.ReadPlayerSubWorldIndex(h)==east.WorldIndex);
NewMobileRuntimeHandle next;
using(var transfer=a.PrepareBoundedTransfer(h,b,input,arrival,new(1,0),2))
{
 a.ValidateBoundedTransfer(transfer);next=a.CommitBoundedTransfer(transfer);
 Check(ReferenceEquals(held,b.Inspect(next).RootLifetime));
 Check(held.ReadKnownDword(0x74)==(uint)west.WorldIndex);
 Reject(()=>a.ReadPlayerSubWorldIndex(h));
 Reject(()=>a.BeginPlayerScriptInvocation(h,1));
 Reject(()=>b.ReadPlayerSubWorldIndex(next)); // public Player lookup requires published selection
 b.Publish(next);
 Check(b.ReadPlayerSubWorldIndex(next)==west.WorldIndex);
}
foreach(int offset in new[]{0x7c,0x80,0x84,0x8c,0x90})Reject(()=>held.ReadKnownDword(offset));
Check(!b.Capture(next).Root.Location.IsKnown&&!b.Capture(next).Root.Context.IsKnown);
using(var legacyPool=new NewMobileRuntimeRegistry.SharedPlayerPool(1))
using(var legacy=legacyPool.CreateRegistry(eastNav,1))
{
 var old=Prepare(legacy,eastNav);
 Reject(()=>legacy.ReadPlayerSubWorldIndex(old));
 Reject(()=>legacy.CreateTypedRegionMembership(duplicateSet.FindBySourceMapId(100)!));
 legacy.Retire(old);
}
set.Dispose();
Reject(()=>b.ReadPlayerSubWorldIndex(next));
Reject(()=>held.ReadKnownDword(0x74));
b.Retire(next);
Console.WriteLine($"FINALPASS {checks} actual script-storage and paired-world lifecycle checks");
