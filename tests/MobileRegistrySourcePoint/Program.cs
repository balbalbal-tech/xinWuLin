using System.Reflection;
using Jianxia2.Server.GS.WalkStep;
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


foreach(var world in new[]{east,west})
{
 var nav=world.Navigation;var map=world.Map;
 var point=new MetricPoint(map.SpawnX,map.SpawnZ);
 using var registry=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1);
 NewMobileRuntimeHandle Prepare(long epoch)
 {
  Check(MetricProjection.TryBusinessMirror(point,map,out var mirror));
  var h=registry.PrepareMetric(new("account","7",1,"peer",epoch,100,100,mirror.XQ16,mirror.YQ16),point,new(0,1),3,new(100,100,100,100,100,100));registry.Publish(h);return h;
 }
 var handle=Prepare(1);var reader=registry.CreateSourcePointReader(handle,world);var first=reader.Capture();
 Check(first.Metric.State.Position==point&&first.ComputedPoint.Metric==point);
 Check(first.MetricLifetime==new MetricLifetime(7,1,1)&&first.SpeedEpoch==3&&first.SourceId==handle.SourceId&&first.SlotGeneration==handle.SlotGeneration);
 Check(ReferenceEquals(first.RootLifetime,registry.Inspect(handle).RootLifetime));
 Check(ReferenceEquals(first.ComputedPoint.Location.World,world)&&ReferenceEquals(first.ComputedPoint.Location.Region,world.Regions[first.ComputedPoint.Location.RegionArrayIndex]));
 Check(first.Provenance.StartsWith("NEW-")&&first.ComputedPoint.Projection.PolicyId.StartsWith("NEW-"));
 Check(registry.CaptureMetric(handle).State==first.Metric.State);
 Reject(()=>registry.CreateSourcePointReader(handle,ReferenceEquals(world,east)?west:east));
 MetricPoint? target=null;
 foreach(var delta in new[]{new MetricPoint(1,0),new(-1,0),new(0,1),new(0,-1)})
 {var q=new MetricPoint(point.X+delta.X,point.Z+delta.Z);if(nav.ContainsSegment(point,q)){target=q;break;}}
 Check(target.HasValue);Check(registry.EnqueueMetricWalk(handle,3,target!.Value).Accepted);
 var clock=new Clock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();
 clock.ElapsedMilliseconds=100;var accepted=core.Breathe();Check(accepted.Advanced);
 var stepped=registry.ContinueMetric(handle,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds));
 Check(stepped.Heartbeat.FullHeartbeatCompleted);
 var current=reader.Capture();Check(current.Metric.State.Position==stepped.Snapshot.State.Position&&current.ComputedPoint.Metric==stepped.Snapshot.State.Position);
 Check(current.Metric.State.Position!=first.Metric.State.Position&&first.Metric.State.Position==point);
 Check(current.ComputedPoint.ClassifiedNativeX!=first.ComputedPoint.ClassifiedNativeX||current.ComputedPoint.ClassifiedNativeY!=first.ComputedPoint.ClassifiedNativeY);
 // Negative controls replace private state only in this test; no production rebind API.
 object Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o)!;
 var entry=((Array)Field(registry,"roots")).GetValue(registry.Inspect(handle).RootSlot)!;
 var authority=Field(Field(entry,"Entity"),"Authority");
 var bindingField=authority.GetType().GetField("metricSpatial",BindingFlags.Instance|BindingFlags.NonPublic)!;
 var binding=bindingField.GetValue(authority)!;
 var replacement=Activator.CreateInstance(binding.GetType(),BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{authority,nav,3u,first.RootLifetime,stepped.Snapshot.State.Position},null)!;
 bindingField.SetValue(authority,replacement);Reject(()=>reader.Capture());bindingField.SetValue(authority,binding);
 Check(reader.Capture().Metric.State.Position==current.Metric.State.Position);
 registry.Retire(handle);Reject(()=>reader.Capture());Reject(()=>registry.CreateSourcePointReader(handle,world));
 var next=Prepare(2);var nextReader=registry.CreateSourcePointReader(next,world);Check(nextReader.Capture().MetricLifetime.SelectionEpoch==2);
 Reject(()=>reader.Capture());Check(nextReader.Capture().SourceId!=first.SourceId);
}
using var staleRegistry=new NewMobileRuntimeRegistry(eastNav,NewMobileAdmissionMode.MetricRepeatedV1);
var ep=new MetricPoint(eastMap.SpawnX,eastMap.SpawnZ);MetricProjection.TryBusinessMirror(ep,eastMap,out var em);
var eh=staleRegistry.PrepareMetric(new("a","8",1,"p",1,100,100,em.XQ16,em.YQ16),ep,new(0,1),1,new(100,100,100,100,100,100));staleRegistry.Publish(eh);
var staleReader=staleRegistry.CreateSourcePointReader(eh,east);set.Dispose();Reject(()=>staleReader.Capture());Reject(()=>staleRegistry.CreateSourcePointReader(eh,east));
Console.WriteLine($"PASS {checks} actual two-map Registry source-point/read-only lifetime checks; no native membership or AOI.");
sealed class Clock:IFrameClock {public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>0;}
