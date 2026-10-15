using System.Reflection;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.IntrusiveLists;
int checks=0;
void Check(bool value){if(!value)throw new Exception($"check{checks+1}");checks++;}
void Reject(Action action){try{action();}catch(Exception e)when(e is NotSupportedException or InvalidOperationException){checks++;return;}throw new Exception("unsupported branch accepted");}
using var registry=new NewMobileRuntimeRegistry(MetricNavigation.Load(args[0]),NewMobileAdmissionMode.MetricRepeatedV1,1,()=>7);
NewMobileRuntimeHandle Prepare(uint id){var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);if(!MetricProjection.TryBusinessMirror(point,out var m))throw new Exception();return registry.PrepareMetric(new("a",id.ToString(),1,"p",id,100,100,m.XQ16,m.YQ16),point,new MetricFacing(1,0),id,new(100,100,100,100,100,100));}
var a=Prepare(1);var p=registry.InspectPlayerBacking(a);var initial=registry.InspectPlayerLocalQueue(a);
Reject(()=>registry.ReadPlayer32(a,p.PlayerAddress+0x5fc4));
var first=registry.RunPlayerLocalEventProducer4e7024(a);
Check(first.Count==1&&first.NodeLinked&&first.PlayerAddress==p.PlayerAddress);
Check(registry.ReadPlayer32(a,p.PlayerAddress+0x5fc4)==0);
Reject(()=>registry.ReadPlayer32(a,p.PlayerAddress+0x5fc0));
Reject(()=>registry.ReadPlayer32(a,p.PlayerAddress+0x5fc8));
Check(registry.RunPlayerLocalEventProducer4e7024(a)==first);
var type=p.PlayerLifetime.GetType();
var put=type.GetMethod("Put32",BindingFlags.Instance|BindingFlags.NonPublic)!;
put.Invoke(p.PlayerLifetime,new object[]{0x5fc4,3u}); // test-only existing-node payload
Check(registry.RunPlayerLocalEventProducer4e7024(a)==first);
Check(registry.ReadPlayer32(a,p.PlayerAddress+0x5fc4)==0);
var node=(Recovered_KNode)type.GetField("saveEventNode",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(p.PlayerLifetime)!;
registry.Retire(a);
Check(node.Recovered_BothLinksAt4d47dc()==0);
Reject(()=>registry.RunPlayerLocalEventProducer4e7024(a));
var b=Prepare(2);var next=registry.InspectPlayerBacking(b);
Check(next.PlayerAddress==p.PlayerAddress&&!ReferenceEquals(next.PlayerLifetime,p.PlayerLifetime));
Check(registry.InspectPlayerLocalQueue(b).Count==0);
Reject(()=>registry.ReadPlayer32(b,next.PlayerAddress+0x5fc4));
Check(registry.RunPlayerLocalEventProducer4e7024(b).Count==1);
Reject(()=>registry.RunPlayerLocalEventProducer4e7024(a));
Console.WriteLine($"PASS {checks} actual owned local-event producer checks; no exit or removal callback executed.");
