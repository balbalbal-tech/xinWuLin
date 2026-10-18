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
    var h=registry.PrepareMetric(new("zhanmo-mana-fixture",id.ToString(),1,"player",id,100,100,mirror.XQ16,mirror.YQ16),
        origin,new(1,0),1,new(100,100,mana,100,100,100));
    registry.BindPlayerConnection(h,new object(),1);registry.Publish(h);return h;
}
var owner=Create(1,20);var initial=registry.CaptureMetric(owner);
var two=registry.PrepareZhanmoMana(owner,initial.RootRevision,20,100);
Check(two.Cost==2&&two.MpBefore==20&&two.MpAfter==18&&two.MaxMp==100,"named GS24 preparation is exact cost2");
Check(registry.CaptureMetric(owner).Resources.Mp==20,"preparation cannot mutate authoritative MP");
registry.ValidateMetricMana(two);registry.ApplyMetricMana(two);
var paid=registry.CaptureMetric(owner);
Check(paid.Resources.Mp==18&&paid.Resources.MaxMp==100&&paid.RootRevision==initial.RootRevision+1,"actual CAS applies exact2 and one revision");
Check(paid.State==initial.State&&paid.Resources.Hp==initial.Resources.Hp&&paid.Resources.Third==initial.Resources.Third,"cost2 preserves movement HP AP");
Reject(()=>registry.ApplyMetricMana(two),"same prepared cost2 cannot apply twice");
Reject(()=>registry.PrepareZhanmoMana(owner,initial.RootRevision,18,100),"old root revision is rejected");
Reject(()=>registry.PrepareZhanmoMana(owner,paid.RootRevision,20,100),"invented MP is rejected");
Reject(()=>registry.PrepareZhanmoMana(owner,paid.RootRevision,18,101),"invented maximum MP is rejected");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,18,100,2),"old GS46 entry rejects caller cost2");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,18,100,1),"old GS46 entry still rejects caller cost1");
var one=registry.PrepareTumoDemoMana(owner,paid.RootRevision,18,100);
Check(one.Cost==1&&one.MpAfter==17,"existing named cost1 unchanged");registry.ApplyMetricMana(one);
var afterOne=registry.CaptureMetric(owner);
Check(afterOne.Resources.Mp==17,"existing exact1 still applies");
var eight=registry.PrepareMetricMana(owner,afterOne.RootRevision,17,100);
Check(eight.Cost==8&&eight.MpAfter==9,"old GS46 preparation remains cost8");registry.ApplyMetricMana(eight);
Check(registry.CaptureMetric(owner).Resources.Mp==9,"old exact8 still applies");
var queued=Create(2,8);var beforeQueue=registry.CaptureMetric(queued);
var stale=registry.PrepareZhanmoMana(queued,beforeQueue.RootRevision,8,100);
Check(registry.EnqueueMetricStop(queued,1).Accepted,"real queue mutation accepted");
Reject(()=>registry.ValidateMetricMana(stale),"queue mutation invalidates prepared cost2");
Check(registry.CaptureMetric(queued).Resources.Mp==8,"failed queue CAS preserves MP");registry.Retire(queued);
var low=Create(3,1);var lowBefore=registry.CaptureMetric(low);
Reject(()=>registry.PrepareZhanmoMana(low,lowBefore.RootRevision,1,100),"one MP cannot prepare cost2");
Check(registry.CaptureMetric(low).Resources==lowBefore.Resources,"insufficient MP preparation is immutable");registry.Retire(low);
var exact=Create(4,2);var exactBefore=registry.CaptureMetric(exact);
registry.ApplyMetricMana(registry.PrepareZhanmoMana(exact,exactBefore.RootRevision,2,100));
var empty=registry.CaptureMetric(exact);Check(empty.Resources.Mp==0,"exact final2 debits to0");
Reject(()=>registry.PrepareZhanmoMana(exact,empty.RootRevision,0,100),"zero MP cannot prepare cost2");registry.Retire(exact);
var retired=Create(5,8);var beforeRetire=registry.CaptureMetric(retired);
var held=registry.PrepareZhanmoMana(retired,beforeRetire.RootRevision,8,100);registry.Retire(retired);
Reject(()=>registry.ApplyMetricMana(held),"retired root cannot apply held cost2");
Console.WriteLine($"FINALPASS {checks} exact MP2/MP1/MP8 finite capability checks; no Host or durable transaction claim");
