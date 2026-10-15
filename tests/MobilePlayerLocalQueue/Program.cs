using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
var nav=MetricNavigation.Load(args.Single());int checks=0;
void Check(bool x,string why){if(!x)throw new Exception(why);checks++;}
void Reject(Action f,string why){try{f();}catch(InvalidOperationException){checks++;return;}throw new Exception(why);}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry r,uint id)
{
 var p=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);
 if(!MetricProjection.TryBusinessMirror(p,out var mirror))throw new Exception("mirror");
 return r.PrepareMetric(new("account"+id,id.ToString(),1,"peer"+id,1,100,100,mirror.XQ16,mirror.YQ16),p,new MetricFacing(1,0),1,new(100,100,100,100,100,100));
}
using var registry=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,2);
var a=Prepare(registry,3);var b=Prepare(registry,5);
foreach(var h in new[]{a,b})
{
 var p=registry.InspectPlayerBacking(h).PlayerAddress;var q=registry.InspectPlayerLocalQueue(h);
 Check(q.PlayerAddress==p&&q.ListAddress==p+0x5f70&&q.NodeAddress==p+0x5fa0,"exact owner addresses");
 Check(q.Count==0&&!q.NodeLinked&&q.HeadPointsToTail&&q.TailPointsToHead,"source fresh topology");
 Check(registry.ReadPlayer64(h,p+0x5f70)==0x1c20bd0&&registry.ReadPlayer64(h,p+0x5f88)==0x1c20bd0,"sentinel symbolic types");
 Check(registry.ReadPlayer64(h,p+0x5f78)==p+0x5f88&&registry.ReadPlayer64(h,p+0x5f98)==p+0x5f70,"exact inward links");
 Check(registry.ReadPlayer64(h,p+0x5f80)==0&&registry.ReadPlayer64(h,p+0x5f90)==0,"null outward links");
 Check(registry.ReadPlayer64(h,p+0x5fa0)==0x1c20d30,"derived event node final symbolic type");
 Check(registry.ReadPlayer64(h,p+0x5fa8)==0&&registry.ReadPlayer64(h,p+0x5fb0)==0,"detached actual node");
 Check(registry.ReadPlayer32(h,p+0x5fb8)==registry.Inspect(h).PlayerSlot&&registry.ReadPlayer32(h,p+0x5fbc)==0,"NEW pool association after original ctor");
 foreach(ulong off in new ulong[]{0x5fc0,0x5fc4,0x5fc8})Reject(()=>registry.ReadPlayer32(h,p+off),"unproved event fields unknown");
 Check(q==registry.InspectPlayerLocalQueue(h),"stable owned topology");
}
var old=registry.InspectPlayerLocalQueue(a);var kept=registry.InspectPlayerLocalQueue(b);
Check(old.NodeAddress!=kept.NodeAddress&&old.ListAddress!=kept.ListAddress,"two independent allocations");
registry.Retire(a);Reject(()=>registry.InspectPlayerLocalQueue(a),"retired queue inaccessible");
Check(kept==registry.InspectPlayerLocalQueue(b),"retiring peer does not modify other's list");
var c=Prepare(registry,7);Check(registry.InspectPlayerLocalQueue(c).PlayerAddress!=old.PlayerAddress,"slot reuse creates fresh identity");
registry.Dispose();Reject(()=>registry.InspectPlayerLocalQueue(b),"dispose revokes observations");
Console.WriteLine($"PASS {checks} actual Player local-queue storage checks");
