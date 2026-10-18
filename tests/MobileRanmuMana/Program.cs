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
    var h=registry.PrepareMetric(new("ranmu-mana-fixture",id.ToString(),1,"player",id,100,100,mirror.XQ16,mirror.YQ16),
        origin,new(1,0),1,new(100,100,mana,100,100,100));
    registry.BindPlayerConnection(h,new object(),1);registry.Publish(h);return h;
}
var owner=Create(1,30);var initial=registry.CaptureMetric(owner);
var five=registry.PrepareRanmuMana(owner,initial.RootRevision,30,100);
Check(five.Cost==5&&five.MpBefore==30&&five.MpAfter==25&&five.MaxMp==100,"named GS27 preparation is exact cost5");
Check(registry.CaptureMetric(owner).Resources.Mp==30,"preparation cannot mutate authoritative MP");
registry.ValidateMetricMana(five);registry.ApplyMetricMana(five);
var paid=registry.CaptureMetric(owner);
Check(paid.Resources.Mp==25&&paid.Resources.MaxMp==100&&paid.RootRevision==initial.RootRevision+1,"actual CAS applies exact5 and one revision");
Check(paid.State==initial.State&&paid.Resources.Hp==initial.Resources.Hp&&paid.Resources.Third==initial.Resources.Third,"cost5 preserves movement HP AP");
Reject(()=>registry.ApplyMetricMana(five),"same prepared cost5 cannot apply twice");
Reject(()=>registry.PrepareRanmuMana(owner,initial.RootRevision,25,100),"old root revision is rejected");
Reject(()=>registry.PrepareRanmuMana(owner,paid.RootRevision,30,100),"invented MP is rejected");
Reject(()=>registry.PrepareRanmuMana(owner,paid.RootRevision,25,101),"invented maximum MP is rejected");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,25,100,5),"old GS46 entry rejects caller cost5");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,25,100,2),"old GS46 entry still rejects caller cost2");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,25,100,1),"old GS46 entry still rejects caller cost1");
var one=registry.PrepareTumoDemoMana(owner,paid.RootRevision,25,100);
Check(one.Cost==1&&one.MpAfter==24,"existing named cost1 unchanged");registry.ApplyMetricMana(one);
var afterOne=registry.CaptureMetric(owner);
Check(afterOne.Resources.Mp==24,"existing exact1 still applies");
var two=registry.PrepareZhanmoMana(owner,afterOne.RootRevision,24,100);
Check(two.Cost==2&&two.MpAfter==22,"existing named GS24 cost2 unchanged");registry.ApplyMetricMana(two);
var afterTwo=registry.CaptureMetric(owner);
Check(afterTwo.Resources.Mp==22,"existing exact2 still applies");
var eight=registry.PrepareMetricMana(owner,afterTwo.RootRevision,22,100);
Check(eight.Cost==8&&eight.MpAfter==14,"old GS46 preparation remains cost8");registry.ApplyMetricMana(eight);
Check(registry.CaptureMetric(owner).Resources.Mp==14,"old exact8 still applies");
var queued=Create(2,8);var beforeQueue=registry.CaptureMetric(queued);
var stale=registry.PrepareRanmuMana(queued,beforeQueue.RootRevision,8,100);
Check(registry.EnqueueMetricStop(queued,1).Accepted,"real queue mutation accepted");
Reject(()=>registry.ValidateMetricMana(stale),"queue mutation invalidates prepared cost5");
Check(registry.CaptureMetric(queued).Resources.Mp==8,"failed queue CAS preserves MP");registry.Retire(queued);
var low=Create(3,4);var lowBefore=registry.CaptureMetric(low);
Reject(()=>registry.PrepareRanmuMana(low,lowBefore.RootRevision,4,100),"four MP cannot prepare cost5");
Check(registry.CaptureMetric(low).Resources==lowBefore.Resources,"insufficient MP preparation is immutable");registry.Retire(low);
var exact=Create(4,5);var exactBefore=registry.CaptureMetric(exact);
registry.ApplyMetricMana(registry.PrepareRanmuMana(exact,exactBefore.RootRevision,5,100));
var empty=registry.CaptureMetric(exact);Check(empty.Resources.Mp==0,"exact final5 debits to0");
Reject(()=>registry.PrepareRanmuMana(exact,empty.RootRevision,0,100),"zero MP cannot prepare cost5");registry.Retire(exact);
var retired=Create(5,8);var beforeRetire=registry.CaptureMetric(retired);
var held=registry.PrepareRanmuMana(retired,beforeRetire.RootRevision,8,100);registry.Retire(retired);
Reject(()=>registry.ApplyMetricMana(held),"retired root cannot apply held cost5");
Console.WriteLine($"FINALPASS {checks} exact MP5/MP2/MP1/MP8 finite capability checks; no Host or durable transaction claim");
