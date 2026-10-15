using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=1)throw new ArgumentException("navigation-path");
var nav=MetricNavigation.Load(args[0]);int checks=0;
void Check(bool value,string reason){if(!value)throw new Exception(reason);checks++;}
void Reject(Action action,string reason){bool caught=false;try{action();}catch(Exception e)when(e is InvalidOperationException or ArgumentException){caught=true;}Check(caught,reason);}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry registry,uint character,long selection=1)
{
 var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);
 if(!MetricProjection.TryBusinessMirror(point,out var mirror))throw new Exception("mirror");
 return registry.PrepareMetric(new("account"+character,character.ToString(System.Globalization.CultureInfo.InvariantCulture),1,"peer"+character,selection,100,100,mirror.XQ16,mirror.YQ16),point,new MetricFacing(1,0),1,new(100,100,100,100,100,100));
}
using(var single=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1))
{var h=Prepare(single,1);single.Publish(h);Reject(()=>Prepare(single,2),"default remains one");Check(single.IsLive(h),"failed second does not retire first");}
Reject(()=>new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricV1,2),"two requires repeated");
Reject(()=>new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,3),"no unbounded capacity");
using var registry=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1,2);
var a=Prepare(registry,1);var aLink=new object();registry.BindPlayerConnection(a,aLink,0);registry.Publish(a);
var b=Prepare(registry,2);var bLink=new object();registry.BindPlayerConnection(b,bLink,1);registry.Publish(b);
Check(registry.IsLive(a)&&registry.IsLive(b),"second registration preserves first generation");
Check(registry.Inspect(a).RootSlot==1&&registry.Inspect(b).RootSlot==2,"actual root slots");
Check(registry.Inspect(a).PlayerSlot==1&&registry.Inspect(b).PlayerSlot==2,"actual player slots");
Check(registry.Inspect(a).RootPoolResolvesSame&&registry.Inspect(b).RootPoolResolvesSame&&registry.Inspect(b).PlayerPoolResolvesSame,"exact pools");
var backing=registry.InspectPlayerBacking(b);
foreach(var offset in new ulong[]{0xc,0x5f60,0x5fb8,0x178})Check(registry.ReadPlayer32(b,backing.PlayerAddress+offset)==2,"canonical second slot field");
Check(registry.IsPlayerConnectionCurrent(a,aLink,0)&&registry.IsPlayerConnectionCurrent(b,bLink,1),"independent registration");
Reject(()=>Prepare(registry,3),"third refused");
registry.Retire(a);
Check(!registry.IsLive(a)&&registry.IsLive(b)&&registry.IsPlayerConnectionCurrent(b,bLink,1),"retire first preserves second");
var c=Prepare(registry,3,2);registry.Publish(c);
Check(registry.Inspect(c).RootSlot==1&&c.SlotGeneration>a.SlotGeneration,"reuse increments only first slot");
Check(registry.IsLive(b)&&registry.Inspect(b).SlotGeneration==b.SlotGeneration,"reuse preserves second");
Reject(()=>registry.CaptureMetric(a),"old handle cannot resolve replacement");
Reject(()=>registry.Retire(a),"stale retire cannot remove replacement");
Check(registry.IsLive(c)&&registry.IsLive(b),"stale failure keeps both live");
registry.Dispose();Check(!registry.IsLive(c)&&!registry.IsLive(b),"dispose revokes both");
Console.WriteLine($"PASS {checks} two-slot exact-lifetime checks");
