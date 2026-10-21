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
    var h=registry.PrepareMetric(new("damo-mana-fixture",id.ToString(),1,"player",id,100,100,mirror.XQ16,mirror.YQ16),
        origin,new(1,0),1,new(100,100,mana,100,100,100));
    registry.BindPlayerConnection(h,new object(),1);registry.Publish(h);return h;
}
var debit=ConfiguredSkillManaDebit.Require(31,11038,1,14,true);
NewMobileRuntimeRegistry.MetricManaPreparation PrepareConfigured(NewMobileRuntimeHandle h,long revision,int mp,int max)=>registry.PrepareConfiguredSkillMana(h,revision,mp,max,debit);
var owner=Create(1,64);var initial=registry.CaptureMetric(owner);
var fourteen=PrepareConfigured(owner,initial.RootRevision,64,100);
Check(fourteen.Cost==14&&fourteen.MpBefore==64&&fourteen.MpAfter==50&&fourteen.MaxMp==100,"named GS31 preparation is exact cost14");
Check(registry.CaptureMetric(owner).Resources.Mp==64,"preparation cannot mutate authoritative MP");
registry.ValidateMetricMana(fourteen);registry.ApplyMetricMana(fourteen);
var paid=registry.CaptureMetric(owner);
Check(paid.Resources.Mp==50&&paid.Resources.MaxMp==100&&paid.RootRevision==initial.RootRevision+1,"actual CAS applies exact14 and one revision");
Check(paid.State==initial.State&&paid.Resources.Hp==initial.Resources.Hp&&paid.Resources.Third==initial.Resources.Third,"cost14 preserves movement HP AP");
Reject(()=>registry.ApplyMetricMana(fourteen),"same prepared cost14 cannot apply twice");
Reject(()=>PrepareConfigured(owner,initial.RootRevision,50,100),"old root revision is rejected");
Reject(()=>PrepareConfigured(owner,paid.RootRevision,64,100),"invented MP is rejected");
Reject(()=>PrepareConfigured(owner,paid.RootRevision,50,101),"invented maximum MP is rejected");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,50,100,14),"old GS46 entry rejects caller cost14");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,50,100,6),"old GS46 entry still rejects caller cost6");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,50,100,3),"old GS46 entry still rejects caller cost3");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,50,100,5),"old GS46 entry still rejects caller cost5");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,50,100,2),"old GS46 entry still rejects caller cost2");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,50,100,1),"old GS46 entry still rejects caller cost1");
var one=registry.PrepareTumoDemoMana(owner,paid.RootRevision,50,100);
Check(one.Cost==1&&one.MpAfter==49,"existing named cost1 unchanged");registry.ApplyMetricMana(one);
var afterOne=registry.CaptureMetric(owner);Check(afterOne.Resources.Mp==49,"existing exact1 still applies");
var two=registry.PrepareZhanmoMana(owner,afterOne.RootRevision,49,100);
Check(two.Cost==2&&two.MpAfter==47,"existing named GS24 cost2 unchanged");registry.ApplyMetricMana(two);
var afterTwo=registry.CaptureMetric(owner);Check(afterTwo.Resources.Mp==47,"existing exact2 still applies");
var three=registry.PrepareFengmoMana(owner,afterTwo.RootRevision,47,100);
Check(three.Cost==3&&three.MpAfter==44,"existing named GS25 cost3 unchanged");registry.ApplyMetricMana(three);
var afterThree=registry.CaptureMetric(owner);Check(afterThree.Resources.Mp==44,"existing exact3 still applies");
var five=registry.PrepareRanmuMana(owner,afterThree.RootRevision,44,100);
Check(five.Cost==5&&five.MpAfter==39,"existing named GS27 cost5 unchanged");registry.ApplyMetricMana(five);
var afterFive=registry.CaptureMetric(owner);Check(afterFive.Resources.Mp==39,"existing exact5 still applies");
var six=registry.PrepareWuchangMana(owner,afterFive.RootRevision,39,100);
Check(six.Cost==6&&six.MpAfter==33,"existing named GS28 cost6 unchanged");registry.ApplyMetricMana(six);
var afterSix=registry.CaptureMetric(owner);Check(afterSix.Resources.Mp==33,"existing exact6 still applies");
var eight=registry.PrepareMetricMana(owner,afterSix.RootRevision,33,100);
Check(eight.Cost==8&&eight.MpAfter==25,"old GS46 preparation remains cost8");registry.ApplyMetricMana(eight);
Check(registry.CaptureMetric(owner).Resources.Mp==25,"old exact8 still applies");
var queued=Create(2,14);var beforeQueue=registry.CaptureMetric(queued);
var stale=PrepareConfigured(queued,beforeQueue.RootRevision,14,100);
Check(registry.EnqueueMetricStop(queued,1).Accepted,"real queue mutation accepted");
Reject(()=>registry.ValidateMetricMana(stale),"queue mutation invalidates prepared cost14");
Check(registry.CaptureMetric(queued).Resources.Mp==14,"failed queue CAS preserves MP");registry.Retire(queued);
var low=Create(3,13);var lowBefore=registry.CaptureMetric(low);
Reject(()=>PrepareConfigured(low,lowBefore.RootRevision,13,100),"thirteen MP cannot prepare cost14");
Check(registry.CaptureMetric(low).Resources==lowBefore.Resources,"insufficient MP preparation is immutable");registry.Retire(low);
var exact=Create(4,14);var exactBefore=registry.CaptureMetric(exact);
registry.ApplyMetricMana(PrepareConfigured(exact,exactBefore.RootRevision,14,100));
var empty=registry.CaptureMetric(exact);Check(empty.Resources.Mp==0,"exact final14 debits to0");
Reject(()=>PrepareConfigured(exact,empty.RootRevision,0,100),"zero MP cannot prepare cost14");registry.Retire(exact);
var retired=Create(5,14);var beforeRetire=registry.CaptureMetric(retired);
var held=PrepareConfigured(retired,beforeRetire.RootRevision,14,100);registry.Retire(retired);
Reject(()=>registry.ApplyMetricMana(held),"retired root cannot apply held cost14");
Console.WriteLine($"FINALPASS {checks} configured MP14 plus legacy MP6/MP3/MP5/MP2/MP1/MP8 finite capability checks; no Host or durable transaction claim");

var cases=new[]{(2367,11049,10),(2337,11803,1),(110,11798,5),(107,11793,4),(2336,11802,1),(2374,11063,1),(116,11806,3),(722,11026,3),(2458,11926,1),(51,11058,65),(46,11046,8),(31,11038,14),(28,11041,6),(25,11040,3),(27,11037,5),(24,11036,2),(2359,1038,1),(2360,11027,1)};
uint nextId=20;
foreach(var(source,display,cost) in cases)
{
 var h=Create(nextId++,100);var before=registry.CaptureMetric(h);
 var configured=ConfiguredSkillManaDebit.Require(source,display,1,cost,true);
 var preparation=registry.PrepareConfiguredSkillMana(h,before.RootRevision,100,100,configured);
 Check(preparation.Cost==cost&&preparation.MpAfter==100-cost,"configured preparation "+source);
 Check(registry.CaptureMetric(h).Resources==before.Resources,"configured prepare immutable "+source);
 registry.ValidateMetricMana(preparation);registry.ApplyMetricMana(preparation);
 var after=registry.CaptureMetric(h);
 Check(after.Resources.Mp==100-cost&&after.RootRevision==before.RootRevision+1,"configured exact apply "+source);
 Check(after.State==before.State&&after.Resources.Hp==before.Resources.Hp&&after.Resources.Third==before.Resources.Third,"configured other state preserved "+source);
 Reject(()=>registry.ApplyMetricMana(preparation),"configured replay rejected "+source);registry.Retire(h);
}
Console.WriteLine($"FINALPASS {checks} checks including all 18 configured capabilities; no durable Host/world-run claim");
