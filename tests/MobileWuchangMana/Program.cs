using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;

if(args.Length!=1)throw new ArgumentException("original-map25-navigation");
var nav=MetricNavigation.Load(Path.GetFullPath(args[0]));int checks=0;
void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
void Reject(Action action,string why){bool rejected=false;try{action();}catch(InvalidOperationException){rejected=true;}Check(rejected,why);}
var origin=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);
Check(MetricProjection.TryBusinessMirror(origin,nav.Map,out var mirror),"actual original map25 spawn mirror");
// Reuse the already-verified exact original map25 .wor and original stem projection.
// Deployment is an explicit NEW one-world fixture, not historical server configuration.
byte[] mapList=Convert.FromBase64String("W0xpc3RdDQoxMDA9va3Ez8f4XMiq1t0NCjEwNT29rcTPx/hcyKrW3biuzvcNCg==");
byte[] eastWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
using var worlds=New_MobileWorldRegionSet.Load(mapList,"[WorldList]\nWorld_100=1\n"u8.ToArray(),1,[1],[new(nav,eastWor)]);
var world=worlds.FindBySourceMapId(100)??throw new InvalidOperationException("original map25 world missing");
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);
using var registry=pool.CreateRegistry(nav,2);
using var membership=registry.CreateTypedRegionMembership(world,NewRegionObserverDomain.DisabledForFiniteAvatarDeployment);
NewMobileRuntimeHandle Create(uint id,int mana)
{
    var h=registry.PrepareMetric(new("wuchang-mana-fixture",id.ToString(),1,"player",id,100,100,mirror.XQ16,mirror.YQ16),
        origin,new(1,0),1,new(100,100,mana,100,100,100));
    registry.BindPlayerConnection(h,new object(),1);registry.Publish(h);return h;
}
var owner=Create(1,36);var initial=registry.CaptureMetric(owner);
var six=registry.PrepareWuchangMana(owner,initial.RootRevision,36,100);
Check(six.Cost==6&&six.MpBefore==36&&six.MpAfter==30&&six.MaxMp==100,"named GS28 preparation is exact cost6");
Check(registry.CaptureMetric(owner).Resources.Mp==36,"preparation cannot mutate authoritative MP");
registry.ValidateMetricMana(six);registry.ApplyMetricMana(six);
var paid=registry.CaptureMetric(owner);
Check(paid.Resources.Mp==30&&paid.Resources.MaxMp==100&&paid.RootRevision==initial.RootRevision+1,"actual CAS applies exact6 and one revision");
Check(paid.State==initial.State&&paid.Resources.Hp==initial.Resources.Hp&&paid.Resources.Third==initial.Resources.Third,"cost6 preserves movement HP AP");
Reject(()=>registry.ApplyMetricMana(six),"same prepared cost6 cannot apply twice");
Reject(()=>registry.PrepareWuchangMana(owner,initial.RootRevision,30,100),"old root revision is rejected");
Reject(()=>registry.PrepareWuchangMana(owner,paid.RootRevision,36,100),"invented MP is rejected");
Reject(()=>registry.PrepareWuchangMana(owner,paid.RootRevision,30,101),"invented maximum MP is rejected");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,30,100,6),"old GS46 entry rejects caller cost6");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,30,100,3),"old GS46 entry still rejects caller cost3");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,30,100,5),"old GS46 entry still rejects caller cost5");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,30,100,2),"old GS46 entry still rejects caller cost2");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,30,100,1),"old GS46 entry still rejects caller cost1");
var one=registry.PrepareTumoDemoMana(owner,paid.RootRevision,30,100);
Check(one.Cost==1&&one.MpAfter==29,"existing named cost1 unchanged");registry.ApplyMetricMana(one);
var afterOne=registry.CaptureMetric(owner);Check(afterOne.Resources.Mp==29,"existing exact1 still applies");
var two=registry.PrepareZhanmoMana(owner,afterOne.RootRevision,29,100);
Check(two.Cost==2&&two.MpAfter==27,"existing named GS24 cost2 unchanged");registry.ApplyMetricMana(two);
var afterTwo=registry.CaptureMetric(owner);Check(afterTwo.Resources.Mp==27,"existing exact2 still applies");
var three=registry.PrepareFengmoMana(owner,afterTwo.RootRevision,27,100);
Check(three.Cost==3&&three.MpAfter==24,"existing named GS25 cost3 unchanged");registry.ApplyMetricMana(three);
var afterThree=registry.CaptureMetric(owner);Check(afterThree.Resources.Mp==24,"existing exact3 still applies");
var five=registry.PrepareRanmuMana(owner,afterThree.RootRevision,24,100);
Check(five.Cost==5&&five.MpAfter==19,"existing named GS27 cost5 unchanged");registry.ApplyMetricMana(five);
var afterFive=registry.CaptureMetric(owner);Check(afterFive.Resources.Mp==19,"existing exact5 still applies");
var eight=registry.PrepareMetricMana(owner,afterFive.RootRevision,19,100);
Check(eight.Cost==8&&eight.MpAfter==11,"old GS46 preparation remains cost8");registry.ApplyMetricMana(eight);
Check(registry.CaptureMetric(owner).Resources.Mp==11,"old exact8 still applies");
var queued=Create(2,8);var beforeQueue=registry.CaptureMetric(queued);
var stale=registry.PrepareWuchangMana(queued,beforeQueue.RootRevision,8,100);
Check(registry.EnqueueMetricStop(queued,1).Accepted,"real queue mutation accepted");
Reject(()=>registry.ValidateMetricMana(stale),"queue mutation invalidates prepared cost6");
Check(registry.CaptureMetric(queued).Resources.Mp==8,"failed queue CAS preserves MP");registry.Retire(queued);
var low=Create(3,5);var lowBefore=registry.CaptureMetric(low);
Reject(()=>registry.PrepareWuchangMana(low,lowBefore.RootRevision,5,100),"five MP cannot prepare cost6");
Check(registry.CaptureMetric(low).Resources==lowBefore.Resources,"insufficient MP preparation is immutable");registry.Retire(low);
var exact=Create(4,6);var exactBefore=registry.CaptureMetric(exact);
registry.ApplyMetricMana(registry.PrepareWuchangMana(exact,exactBefore.RootRevision,6,100));
var empty=registry.CaptureMetric(exact);Check(empty.Resources.Mp==0,"exact final6 debits to0");
Reject(()=>registry.PrepareWuchangMana(exact,empty.RootRevision,0,100),"zero MP cannot prepare cost6");registry.Retire(exact);
var retired=Create(5,8);var beforeRetire=registry.CaptureMetric(retired);
var held=registry.PrepareWuchangMana(retired,beforeRetire.RootRevision,8,100);registry.Retire(retired);
Reject(()=>registry.ApplyMetricMana(held),"retired root cannot apply held cost6");
Console.WriteLine($"FINALPASS {checks} exact MP6/MP3/MP5/MP2/MP1/MP8 finite capability checks; no Host or durable transaction claim");
