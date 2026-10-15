using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkStep;

var nav=MetricNavigation.Load(args.Single());
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
void Reject(Action action,string label){try{action();}catch(Exception e)when(e is InvalidOperationException or ObjectDisposedException){checks++;return;}throw new Exception(label);}
NewMobileRuntimeHandle Prepare(NewMobileRuntimeRegistry registry,uint character)
{
    var point=new MetricPoint(MetricProjection.AnchorX,MetricProjection.AnchorZ);
    if(!MetricProjection.TryBusinessMirror(point,out var mirror))throw new Exception("mirror");
    var h=registry.PrepareMetric(new("a"+character,character.ToString(),1,"p"+character,1,77,100,mirror.XQ16,mirror.YQ16),point,new(1,0),1,new(77,100,31,100,12,100));
    registry.Publish(h);return h;
}
using var a=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1);
using var b=new NewMobileRuntimeRegistry(nav,NewMobileAdmissionMode.MetricRepeatedV1);
var ha=Prepare(a,3);var hb=Prepare(b,5);
var first=a.Inspect(ha);var other=b.Inspect(hb);
var root=(Recovered_NpcFreshConstruction)first.RootLifetime;
var child=root.CurrentEf8;var child1240=root.CurrentChild1240;
Check(first.RootSlot==other.RootSlot,"same local slot is admissible");
Check(first.ManagedTopologyToken!=other.ManagedTopologyToken&&!ReferenceEquals(first.RootLifetime,other.RootLifetime),"actual entities have distinct identity");
Reject(()=>a.CaptureMetric(hb),"foreign same-slot handle");
Reject(()=>b.Retire(ha),"foreign retirement");
var after=a.Inspect(ha);
Check(ReferenceEquals(first.RootLifetime,after.RootLifetime)&&ReferenceEquals(first.FifoLifetime,after.FifoLifetime),"same entity and actual FIFO");
Check(ReferenceEquals(child.OwnerAtB8,root)&&ReferenceEquals(child1240.OwnerAtA8,root),"children retain the actual root owner");
Check(after.AttributeOwnerIsSelf&&after.SameAttributeConstruction&&after.SameFifoConstruction,"same actual attribute and queue construction");
Check(a.CaptureMetric(ha).Resources.Hp==77&&a.CaptureMetric(ha).Resources.Mp==31,"real current authority resources");
a.Retire(ha);
Reject(()=>a.CaptureMetric(ha),"retired handle");
Reject(()=>child.CopyCurrentScalarFacts(),"retired child view");
Check(b.IsLive(hb),"other entity survives retirement");
var replacement=Prepare(a,7);var fresh=a.Inspect(replacement);
Check(fresh.RootSlot==first.RootSlot&&replacement.SlotGeneration>ha.SlotGeneration,"reuse has a new registration generation");
Check(!ReferenceEquals(fresh.RootLifetime,first.RootLifetime)&&fresh.ManagedTopologyToken!=first.ManagedTopologyToken,"current profiles still create a fresh entity on reselect");
Reject(()=>a.Retire(ha),"stale retirement cannot destroy replacement");
Check(a.IsLive(replacement)&&b.IsLive(hb),"both current registrations survive stale request");
Console.WriteLine($"PASS {checks} actual NPC entity ownership checks");
