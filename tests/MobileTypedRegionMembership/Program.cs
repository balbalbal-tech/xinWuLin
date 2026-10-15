using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.RegionReceivers;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.MobileWorldRegions;

int checks=0;
void Check(bool condition) {if(!condition)throw new Exception($"check {checks+1}");checks++;}
void Reject(Action action) {try{action();}catch(Exception e) when(e is InvalidOperationException or InvalidDataException or NotSupportedException or ArgumentException){checks++;return;}throw new Exception("expected rejection");}
string root=args.Length==1?Path.GetFullPath(args[0]):Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../../"));
var eastMap=MobileMapDefinition.Resolve(25,true);var westMap=MobileMapDefinition.Resolve(8,true);
var eastNav=MetricNavigation.Load(Path.Combine(root,eastMap.NavigationRelativePath),eastMap);
var westNav=MetricNavigation.Load(Path.Combine(root,westMap.NavigationRelativePath),westMap);
byte[] mapList=Convert.FromBase64String("W0xpc3RdDQoxMDA9va3Ez8f4XMiq1t0NCjEwNT29rcTPx/hcyKrW3biuzvcNCg==");
byte[] eastWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50Pciq1t0NCnJlY3Q9NzYsODUsMTA1LDEwMg0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAyMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] westWor=Convert.FromBase64String("W01BSU5dDQpjb2xvcj0yNTUsMjU1LDI1NSwyNTUNCmV2ZW50PdW9trfXqrrNxr0NCnJlY3Q9ODUsODcsMTAxLDEwMQ0KdmVyc29uPTANCndpbmRzcGVlZD0wLjEwMDAwMCwwLjAwMDAwMCwwLjAwMDAwMA0KDQo=");
byte[] deployment="[WorldList]\nWorld_105=1\nWorld_100=1\n"u8.ToArray(); // NEW finite deployment, not historic server state.
using var set=New_MobileWorldRegionSet.Load(mapList,deployment,1,[1],[new(eastNav,eastWor),new(westNav,westWor)]);
var east=set.FindBySourceMapId(100)!;var west=set.FindBySourceMapId(105)!;


using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);
using var a=pool.CreateRegistry(eastNav,2);using var b=pool.CreateRegistry(westNav,2);
Reject(()=>a.CreateTypedRegionMembership(east,NewRegionObserverDomain.ObserverProducerEnabled));
Reject(()=>a.CreateTypedRegionMembership(east,(NewRegionObserverDomain)77));
using(var unbound=a.CreateTypedRegionMembership(east))
    Reject(()=>unbound.First(east.Regions[0],RegionReceiverChain.AuxiliaryAtF8));
using var eastMembers=a.CreateTypedRegionMembership(east,NewRegionObserverDomain.DisabledForFiniteAvatarDeployment);
using var westMembers=b.CreateTypedRegionMembership(west,NewRegionObserverDomain.DisabledForFiniteAvatarDeployment);
Check(eastMembers.ObserverDomain==NewRegionObserverDomain.DisabledForFiniteAvatarDeployment);
foreach(var r in east.Regions)Check(eastMembers.First(r,RegionReceiverChain.AuxiliaryAtF8)==null);
foreach(var r in west.Regions)Check(westMembers.First(r,RegionReceiverChain.AuxiliaryAtF8)==null);
Reject(()=>westMembers.First(east.Regions[0],RegionReceiverChain.AuxiliaryAtF8));
Reject(()=>eastMembers.First(east.Regions[0],(RegionReceiverChain)77));
Check(ReferenceEquals(east.ReceiverFields,eastMembers)&&ReferenceEquals(west.ReceiverFields,westMembers));
Reject(()=>a.CreateTypedRegionMembership(east));Reject(()=>a.CreateTypedRegionMembership(west));
(NewMobileRuntimeHandle,object) Prepare(NewMobileRuntimeRegistry registry,MetricNavigation nav,uint id)
{
 var p=new MetricPoint(nav.Map.SpawnX,nav.Map.SpawnZ);MetricProjection.TryBusinessMirror(p,nav.Map,out var m);
 var h=registry.PrepareMetric(new("a"+id,id.ToString(),1,"p"+id,1,100,100,m.XQ16,m.YQ16),p,new(1,0),1,new(100,100,100,100,100,100));
 var connection=new object();registry.BindPlayerConnection(h,connection,(int)id);registry.Publish(h);return(h,connection);
}
var(h1,c1)=Prepare(a,eastNav,1);var(h2,c2)=Prepare(a,eastNav,2);
var l1=eastMembers.Attach(h1);var l2=eastMembers.Attach(h2);
var i1=l1.Inspect();var i2=l2.Inspect();var region=east.Regions[i1.RegionArrayIndex];
Check(i1.RegionArrayIndex==i2.RegionArrayIndex&&i1.NpcPoolIndex!=i2.NpcPoolIndex&&i1.PlayerPoolIndex!=i2.PlayerPoolIndex);
Check(eastMembers.CaptureNpcChain(region).Count==2&&eastMembers.CaptureNpcChain(region,true).Count==0);
var n1=eastMembers.First(region,RegionReceiverChain.OrdinaryAtC8)!;var n2=eastMembers.Next(n1)!;
Check(ReferenceEquals(n1,i1.PlayerNodeLifetime)&&ReferenceEquals(n2,i2.PlayerNodeLifetime)&&eastMembers.Next(n2)==null);
var player=eastMembers.ResolvePlayer(eastMembers.ReadIndexAt18(n1));
Check(ReferenceEquals(eastMembers.ResolvePlayerNpcAt178(player),i1.RootLifetime)&&eastMembers.ReadPlayerLinkAt2FC(player)==1&&!eastMembers.PlayerHasFlag4(player));
Reject(()=>eastMembers.Attach(h1));Check(eastMembers.First(region,RegionReceiverChain.AuxiliaryAtF8)==null);Reject(()=>eastMembers.ResolveAuxiliary(1));Reject(()=>westMembers.First(region,RegionReceiverChain.OrdinaryAtC8));
var dispatch=new CaptureDispatch();var budget=new RegionReceiverBudget(100);
Recovered_RegionReceiverOrder.VisitRegion(region,i1.RootLifetime,budget,eastMembers,dispatch);
Check(dispatch.Ordinary==2&&dispatch.Auxiliary==0&&budget.Remaining==98);
Check(!a.Capture(h1).Root.Location.IsKnown&&!a.Capture(h1).Root.Context.IsKnown);
var arrival=new MetricPoint(MobileWalkPortal.ForMap(25).TargetX,MobileWalkPortal.ForMap(25).TargetZ);
NewMobileAdmissionInput Input(NewMobileRuntimeHandle h,MetricNavigation nav,MetricPoint p)
{MetricProjection.TryBusinessMirror(p,nav.Map,out var m);return h.Input with {SelectionEpoch=h.Input.SelectionEpoch+1,XQ16=m.XQ16,YQ16=m.YQ16};}
// Aborted runtime preparation: source remains live; ticket can re-append exactly
// the same nodes. Source order intentionally changes, no original rollback claim.
using(var preparation=a.PrepareBoundedTransfer(h1,b,Input(h1,westNav,arrival),arrival,new(1,0),2))
{
 using var ticket=l1.DetachForTransfer();Check(eastMembers.CaptureNpcChain(region).Count==1);
 preparation.Dispose();l1=eastMembers.Attach(h1,ticket);
 Check(ReferenceEquals(l1.Inspect().NpcNodeLifetime,i1.NpcNodeLifetime)&&ReferenceEquals(l1.Inspect().PlayerNodeLifetime,i1.PlayerNodeLifetime));
 Check(ReferenceEquals(eastMembers.First(region,RegionReceiverChain.OrdinaryAtC8),i2.PlayerNodeLifetime));
}
var sourceLease=l1;
using(var prepared=a.PrepareBoundedTransfer(h1,b,Input(h1,westNav,arrival),arrival,new(1,0),2))
{
 using var ticket=l1.DetachForTransfer();Reject(()=>l1.Inspect());
 a.UnbindPlayerConnection(h1,c1);var moved=a.CommitBoundedTransfer(prepared);
 Reject(()=>westMembers.Attach(moved,ticket)); // unpublished target cannot attach
 c1=new object();b.BindPlayerConnection(moved,c1,1);b.Publish(moved);
 l1=westMembers.Attach(moved,ticket);h1=moved;
 var current=l1.Inspect();
 Check(ReferenceEquals(current.RootLifetime,i1.RootLifetime)&&ReferenceEquals(current.PlayerDataLifetime,i1.PlayerDataLifetime));
 Check(ReferenceEquals(current.NpcNodeLifetime,i1.NpcNodeLifetime)&&ReferenceEquals(current.PlayerNodeLifetime,i1.PlayerNodeLifetime));
 Check(current.PlayerPoolIndex==i1.PlayerPoolIndex&&current.NpcPoolIndex==i1.NpcPoolIndex&&current.WorldIndex==west.WorldIndex);
 Check(current.RegionArrayIndex==218&&westMembers.CaptureNpcChain(west.Regions[218]).Count==1);
 sourceLease.Dispose();Check(l1.Inspect().SourceId==i1.SourceId); // stale lease cannot unlink destination
 Reject(()=>westMembers.Attach(moved,ticket));
 Check(eastMembers.CaptureNpcChain(region).Count==1&&a.IsLive(h2));
}
// Ticket is entity-specific. Detach both, reject another actor, restore both.
using(var t1=l1.DetachForTransfer())using(var t2=l2.DetachForTransfer())
{
 Reject(()=>eastMembers.Attach(h2,t1));
 l1=westMembers.Attach(h1,t1);l2=eastMembers.Attach(h2,t2);
}
// An actual accepted heartbeat moves the current metric point across a region.
var original=l1.Inspect();var currentPoint=b.CaptureMetric(h1).State.Position;
MetricPoint? target=null;var projection=New_MobileSourcePointProjection.CreateFiniteNewPolicy(west);
foreach(var d in new[]{new MetricPoint(-8,0),new(8,0),new(0,8),new(0,-8)})
{
 var p=new MetricPoint(currentPoint.X+d.X,currentPoint.Z+d.Z);
 if(westNav.ContainsSegment(currentPoint,p)&&projection.Classify(westNav,p) is {} q&&q.Location.RegionArrayIndex!=original.RegionArrayIndex){target=p;break;}
}
Check(target.HasValue);Check(b.EnqueueMetricWalk(h1,2,target!.Value).Accepted);
var clock=new Clock();var core=new KCoreServerShell(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();bool crossed=false;
for(int k=0;k<80;k++)
{
 clock.ElapsedMilliseconds+=100;var accepted=core.Breathe();Check(accepted.Advanced);
 var step=b.ContinueMetric(h1,AcceptedCoreFrame.From(accepted,clock.ElapsedMilliseconds));Check(step.Heartbeat.FullHeartbeatCompleted);
 var actual=b.CreateSourcePointReader(h1,west).Capture().ComputedPoint.Location.RegionArrayIndex;
 if(actual!=original.RegionArrayIndex&&!crossed){Reject(()=>l1.Inspect());crossed=true;}
 l1.Refresh();
 if(!step.Snapshot.State.Moving)break;
}
Check(crossed&&!b.CaptureMetric(h1).State.Moving);
Check(ReferenceEquals(l1.Inspect().NpcNodeLifetime,i1.NpcNodeLifetime));
Check(!b.Capture(h1).Root.Location.IsKnown&&!b.Capture(h1).Root.Context.IsKnown);
// Reverse transfer reuses the same persistent sidecar nodes a second time.
var backPortal=MobileWalkPortal.ForMap(8);var backPoint=new MetricPoint(backPortal.TargetX,backPortal.TargetZ);
using(var prepared=b.PrepareBoundedTransfer(h1,a,Input(h1,eastNav,backPoint),backPoint,new(1,0),3))
{
 using var ticket=l1.DetachForTransfer();var oldLease=l1;
 b.UnbindPlayerConnection(h1,c1);var returned=b.CommitBoundedTransfer(prepared);
 c1=new object();a.BindPlayerConnection(returned,c1,1);a.Publish(returned);
 l1=eastMembers.Attach(returned,ticket);h1=returned;
 Check(ReferenceEquals(l1.Inspect().RootLifetime,i1.RootLifetime)&&ReferenceEquals(l1.Inspect().PlayerDataLifetime,i1.PlayerDataLifetime));
 Check(ReferenceEquals(l1.Inspect().NpcNodeLifetime,i1.NpcNodeLifetime)&&ReferenceEquals(l1.Inspect().PlayerNodeLifetime,i1.PlayerNodeLifetime));
 Check(l1.Inspect().WorldIndex==east.WorldIndex&&a.CaptureMetric(h1).State.Position==backPoint);
 oldLease.Dispose();Check(l1.Inspect().SourceId==i1.SourceId);
}
// Clean exact nodes after runtime retirement; stale reads reject before cleanup.
a.Retire(h1);Reject(()=>l1.Inspect());l1.Dispose();
a.Retire(h2);Reject(()=>l2.Inspect());l2.Dispose();
Check(eastMembers.CaptureNpcChain(region).Count==0);
eastMembers.Dispose();Reject(()=>{_=east.ReceiverFields;});
Console.WriteLine($"PASS {checks} actual typed-region sidecar, ticket, current-reader and two-map transfer checks; no Host/AOI/native field binding.");
sealed class Clock:IFrameClock{public long ElapsedMilliseconds{get;set;}public long WallClockSeconds=>0;}

sealed class CaptureDispatch:IRegionReceiverDispatch
{
 public int Ordinary,Auxiliary;
 public void ModifyAndSendOrdinary(object player,object? npc,object source){Ordinary++;}
 public void SendAuxiliary(object auxiliary){Auxiliary++;throw new Exception("unexpected observer");}
}
