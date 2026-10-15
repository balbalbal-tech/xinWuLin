using System.Reflection;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.IntrusiveLists;
int checks=0;
void Check(bool value){if(!value)throw new Exception($"check{checks+1}");checks++;}
void Reject(Action action){try{action();}catch(Exception e)when(e is NotSupportedException or InvalidOperationException){checks++;return;}throw new Exception("unsupported branch accepted");}
using var registry=new NewMobileRuntimeRegistry(MetricNavigation.Load(args[0]),NewMobileAdmissionMode.MetricRepeatedV1,1,()=>7);
NewMobileRuntimeHandle Prepare(uint id){var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);if(!MetricProjection.TryBusinessMirror(point,out var m))throw new Exception();return registry.PrepareMetric(new("a",id.ToString(),1,"p",id,100,100,m.XQ16,m.YQ16),point,new MetricFacing(1,0),id,new(100,100,100,100,100,100));}
var a=Prepare(1);var before=registry.InspectPlayerLocalQueue(a);var p=registry.InspectPlayerBacking(a);
Check(before.Count==0&&before.HeadPointsToTail&&before.TailPointsToHead);
Check(registry.RunConstructedEmptyPlayerLocalQueue(a)==before);
Reject(()=>registry.ReadPlayer32(a,p.PlayerAddress+0x5fc8)); // no fake completion stamp
var type=p.PlayerLifetime.GetType();
var put=type.GetMethod("Put32",BindingFlags.Instance|BindingFlags.NonPublic)!;
foreach(uint flag in new uint[]{0x10,0x40})
{
 put.Invoke(p.PlayerLifetime,new object[]{0x8720c,flag});
 Reject(()=>registry.RunConstructedEmptyPlayerLocalQueue(a));
 Check(registry.ReadPlayer32(a,p.PlayerAddress+0x8720c)==flag);
}
put.Invoke(p.PlayerLifetime,new object[]{0x8720c,0u});
var list=(Recovered_DualSentinelList)type.GetField("localEvents",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(p.PlayerLifetime)!;
var node=(Recovered_KNode)type.GetField("saveEventNode",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(p.PlayerLifetime)!;
list.Recovered_AppendAt4d4810(node); // test-only actual node, no fabricated queue view
Reject(()=>registry.RunConstructedEmptyPlayerLocalQueue(a));
Check(registry.InspectPlayerLocalQueue(a).Count==1&&registry.InspectPlayerLocalQueue(a).NodeLinked);
node.Recovered_UnlinkAt4f2344();
Check(registry.RunConstructedEmptyPlayerLocalQueue(a)==before);
registry.Retire(a);Reject(()=>registry.RunConstructedEmptyPlayerLocalQueue(a));
var b=Prepare(2);Check(registry.InspectPlayerBacking(b).PlayerAddress==p.PlayerAddress);
Check(registry.RunConstructedEmptyPlayerLocalQueue(b).Count==0);
Reject(()=>registry.RunConstructedEmptyPlayerLocalQueue(a));
Console.WriteLine($"PASS {checks} actual owned empty-queue source-consumer checks; no WorkA scheduling enabled.");
