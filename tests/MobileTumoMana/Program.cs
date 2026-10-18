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
    var h=registry.PrepareMetric(new("tumo-mana-fixture",id.ToString(),1,"player",id,100,100,mirror.XQ16,mirror.YQ16),
        origin,new(1,0),1,new(100,100,mana,100,100,100));
    registry.BindPlayerConnection(h,new object(),1);registry.Publish(h);return h;
}
var owner=Create(1,10);var initial=registry.CaptureMetric(owner);
var one=registry.PrepareTumoDemoMana(owner,initial.RootRevision,10,100);
Check(one.Cost==1&&one.MpBefore==10&&one.MpAfter==9&&one.MaxMp==100,"named demo preparation is exact cost1");
Check(registry.CaptureMetric(owner).Resources.Mp==10,"preparation cannot mutate authoritative MP");
registry.ValidateMetricMana(one);registry.ApplyMetricMana(one);
var paid=registry.CaptureMetric(owner);
Check(paid.Resources.Mp==9&&paid.Resources.MaxMp==100&&paid.RootRevision==initial.RootRevision+1,"actual CAS applies exact1 and one revision");
Check(paid.State==initial.State&&paid.Resources.Hp==initial.Resources.Hp&&paid.Resources.Third==initial.Resources.Third,"cost1 preserves movement HP AP");
Reject(()=>registry.ApplyMetricMana(one),"same prepared debit cannot apply twice");
Reject(()=>registry.PrepareTumoDemoMana(owner,initial.RootRevision,9,100),"old root revision is rejected");
Reject(()=>registry.PrepareTumoDemoMana(owner,paid.RootRevision,10,100),"invented MP is rejected");
Reject(()=>registry.PrepareMetricMana(owner,paid.RootRevision,9,100,1),"old GS46 entry still rejects caller cost1");
var eight=registry.PrepareMetricMana(owner,paid.RootRevision,9,100);
Check(eight.Cost==8&&eight.MpAfter==1,"old GS46 preparation remains cost8");
registry.ApplyMetricMana(eight);
var last=registry.CaptureMetric(owner);var final=registry.PrepareTumoDemoMana(owner,last.RootRevision,1,100);registry.ApplyMetricMana(final);
var empty=registry.CaptureMetric(owner);
Check(empty.Resources.Mp==0,"exact final1 can be debited to0");
Reject(()=>registry.PrepareTumoDemoMana(owner,empty.RootRevision,0,100),"zero MP cannot prepare a debit");
var queuedOwner=Create(2,8);var beforeQueue=registry.CaptureMetric(queuedOwner);
var stale=registry.PrepareTumoDemoMana(queuedOwner,beforeQueue.RootRevision,8,100);
Check(registry.EnqueueMetricStop(queuedOwner,1).Accepted,"real queue mutation accepted");
Reject(()=>registry.ValidateMetricMana(stale),"queue mutation invalidates a prepared debit");
Check(registry.CaptureMetric(queuedOwner).Resources.Mp==8,"failed CAS preserves MP");
registry.Retire(owner);
var retired=Create(3,8);var beforeRetire=registry.CaptureMetric(retired);
var retiredPreparation=registry.PrepareTumoDemoMana(retired,beforeRetire.RootRevision,8,100);registry.Retire(retired);
Reject(()=>registry.ApplyMetricMana(retiredPreparation),"retired root cannot apply a held debit");
Console.WriteLine($"FINALPASS {checks} exact MP1/MP8 finite capability checks; no Host or durable transaction claim");
