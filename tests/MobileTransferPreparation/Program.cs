using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
var east=MetricNavigation.Load(args[0]);var west=MetricNavigation.Load(args[1],MobileMapDefinition.Resolve(8));int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException){checks++;return;}throw new Exception(label);}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry registry,MetricNavigation nav,uint id)
{
 var point=new MetricPoint(nav.Map.BusinessAnchorX,nav.Map.BusinessAnchorZ);if(!MetricProjection.TryBusinessMirror(point,nav.Map,out var m))throw new Exception();
 var h=registry.PrepareMetric(new("a"+id,id.ToString(),1,"p"+id,id,77,100,m.XQ16,m.YQ16),point,new(1,0),1,new(77,100,31,100,12,100));registry.Publish(h);return h;
}
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);
using var a=pool.CreateRegistry(east,2);using var b=pool.CreateRegistry(west,2);
var ha=Prepare(a,east,1);var hb=Prepare(b,west,2);
var before=a.Inspect(ha);var player=a.InspectPlayerBacking(ha);var mission=a.BindPlayerTaskMissionMapping(ha);var mi=a.InspectPlayerMissionMapping(ha);
var npcIndex=a.ReadPlayer32(ha,player.PlayerAddress+0x178);var npcAddress=a.ReadPlayer64(ha,player.PlayerAddress+0x180);
var first=a.PrepareTransfer(ha,b);
Check(first.TargetRootSlot==2,"full P pool still reserves target root2");
Check(player.NpcPoolIndex==1&&first.TargetRootSlot!=player.NpcPoolIndex,"target root slot is not source NPC pool index");
Check(a.IsLive(ha)&&b.IsLive(hb),"both leases remain live");
Check(a.Inspect(ha)==before,"source exact identities and fields unchanged");
Check(a.ReadPlayer32(ha,player.PlayerAddress+0x178)==npcIndex&&a.ReadPlayer64(ha,player.PlayerAddress+0x180)==npcAddress,"P NPC fields unchanged");
Check(a.InspectPlayerBacking(ha)==player,"same actual Player backing");
mission.Map74401a(mi.MappingAddress,0,0);Check(true,"retained child capability remains authorized");
Reject(()=>a.PrepareTransfer(ha,b),"duplicate source reservation");
Reject(()=>b.AbortTransfer(first),"foreign source cannot abort");
first.Dispose();Check(a.Inspect(ha)==before,"abort preserves source");
var second=a.PrepareTransfer(ha,b);first.Dispose();Reject(()=>a.PrepareTransfer(ha,b),"stale abort cannot release second source reservation");
a.Retire(ha);var replacement=Prepare(a,east,3);var third=a.PrepareTransfer(replacement,b);
second.Dispose();Reject(()=>a.PrepareTransfer(replacement,b),"retired source token cannot release replacement");
third.Dispose();var fourth=a.PrepareTransfer(replacement,b);b.Dispose();Check(a.IsLive(replacement),"target disposal preserves source lease");
using var c=pool.CreateRegistry(west,1);var fifth=a.PrepareTransfer(replacement,c);fourth.Dispose();
Reject(()=>Prepare(c,west,4),"ordinary admission cannot steal target reservation");
using var d=pool.CreateRegistry(west,1);var hd=Prepare(d,west,5);
Check(d.InspectPlayerBacking(hd).PlayerPoolIndex==2,"failed reserved-root admission returned spare P");
Reject(()=>a.PrepareTransfer(replacement,d),"duplicate source remains reserved after stale target abort");
a.Dispose();fifth.Dispose();Check(d.IsLive(hd),"source dispose leaves unrelated P alive");
d.Retire(hd);var hc=Prepare(c,west,6);Check(c.Inspect(hc).RootSlot==1,"source disposal released exact target root");
using var independent=new NewMobileRuntimeRegistry(east,NewMobileAdmissionMode.MetricRepeatedV1,1);
Reject(()=>c.PrepareTransfer(hc,independent),"different Player pools cannot prepare transfer");
Reject(()=>c.PrepareTransfer(hc,c),"same registry is not cross map");
Console.WriteLine($"PASS {checks} exact cross-registry prepare/abort checks; no commit enabled");
