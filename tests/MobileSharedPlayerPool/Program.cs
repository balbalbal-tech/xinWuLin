using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
using System.Reflection;
var east=MetricNavigation.Load(args[0]);
var west=MetricNavigation.Load(args[1],MobileMapDefinition.Resolve(8));
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException or TargetInvocationException){checks++;return;}throw new Exception(label);}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry registry,MetricNavigation nav,uint id)
{
    var point=new MetricPoint(nav.Map.BusinessAnchorX,nav.Map.BusinessAnchorZ);
    if(!MetricProjection.TryBusinessMirror(point,nav.Map,out var mirror))throw new Exception("mirror");
    var h=registry.PrepareMetric(new("a"+id,id.ToString(),1,"p"+id,id,77,100,mirror.XQ16,mirror.YQ16),point,new(1,0),1,new(77,100,31,100,12,100));
    registry.Publish(h);return h;
}
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);
var a=pool.CreateRegistry(east,1);var b=pool.CreateRegistry(west,1);
var ha=Prepare(a,east,1);var hb=Prepare(b,west,2);
var ia=a.Inspect(ha);var ib=b.Inspect(hb);
Check(ia.RootSlot==1&&ib.RootSlot==1,"map-local root slots");
var pa=a.InspectPlayerBacking(ha);var pb=b.InspectPlayerBacking(hb);
Check(pa.PlayerPoolIndex==1&&pb.PlayerPoolIndex==2,"shared unique Player indices");
Check(pa.PlayerAddress!=pb.PlayerAddress,"distinct actual Player data");
Check(a.FindOwnedPlayerBackingAddress(2)==pb.PlayerAddress,"shared backing identity");
Reject(()=>a.Retire(hb),"foreign registry retirement");
Reject(()=>Prepare(a,east,3),"shared capacity full");
Reject(()=>pool.Dispose(),"pool refuses live registry owners");
var stale=pa.PlayerLifetime;var read=stale.GetType().GetMethod("Read",BindingFlags.Instance|BindingFlags.NonPublic)!;
a.Dispose();
Check(b.IsLive(hb)&&b.ReadPlayer32(hb,pb.PlayerAddress+0xc)==(uint)pb.PlayerPoolIndex,"disposing map A preserves map B Player");
Reject(()=>read.Invoke(stale,new object[]{0xc,4}),"disposed wrapper revoked");
Check(b.CaptureMetric(hb).Resources.Hp==77,"surviving root authority");
Reject(()=>Prepare(b,west,4),"root exhaustion after successful P reservation");
var c=pool.CreateRegistry(east,1);var hc=Prepare(c,east,5);var pc=c.InspectPlayerBacking(hc);
Check(pc.PlayerPoolIndex==1&&pc.PlayerAddress==pa.PlayerAddress,"failed local root admission returned exact P reservation");
Check(!ReferenceEquals(pc.PlayerLifetime,stale),"reused P gets new authorized wrapper");
a.Dispose();Check(c.IsLive(hc)&&b.IsLive(hb),"old registry repeated dispose cannot clear replacement");
b.Dispose();Check(c.IsLive(hc),"second map disposal remains local");
c.Dispose();pool.Dispose();
Reject(()=>pool.CreateRegistry(east),"disposed shared pool rejects registry");
Console.WriteLine($"PASS {checks} shared Player pool checks (actual map25/map8, root1/root1, P1/P2)");
