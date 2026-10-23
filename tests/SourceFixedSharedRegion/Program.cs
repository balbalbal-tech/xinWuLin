using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
if(args.Length!=3)throw new ArgumentException("launch maps navigation");
int checks=0;
void Check(bool ok,string code){if(!ok)throw new Exception(code);checks++;}
void Reject(Action action,string code){try{action();}catch(InvalidOperationException){checks++;return;}throw new Exception("accepted "+code);}
var startup=SourceWorldStartup.Load(args[0],args[1],args[2]);
var part=startup.FixedPopulation!;
var nav=MetricNavigation.Load(args[2],startup.RuntimeMapBinding.MobileMap);
var cells=part.Entries.Select(e=>(X:e.Preallocation!.Plan.Native.X/512*512,Y:e.Preallocation.Plan.Native.Y/1024*1024)).Distinct().ToArray();
var definitions=cells.Select((p,i)=>new SourceStationaryRegionDefinition(i,p.X,p.Y,new uint?[512],new int?[512])).ToArray();
using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(startup.Budget());
using var registry=pool.CreateRegistry(nav);
using var session=new SourceFixedSharedRegionSession(registry,19,definitions);
var leases=new List<(uint Uid,SourceFixedRootLease Lease)>();
foreach(var e in part.Entries)
{
 var admission=e.Preallocation!;uint uid=checked((uint)(400000+leases.Count));
 var lease=session.Register(admission,uid,p=>nav.Contains(new(p.X,p.Z)));leases.Add((uid,lease));
 var i=lease.InspectEngine();var l=i.PrivateShimLocation;
 Check(i.PoolResolvesSame&&i.SameFifo&&i.Kind==0,"actual root and FIFO");
 Check(l.Map==19&&l.Region==Array.IndexOf(cells,(admission.Plan.Native.X/512*512,admission.Plan.Native.Y/1024*1024)),"actual shared region fields");
 Check(lease.SourceKind==admission.Plan.Template.SourceKind&&lease.SourceKind!=4,"source kind remains independent");
 Check(((Recovered_NpcFreshConstruction)i.RootLifetime).ReadKnownDword(0x10c)==1,"actual embedded node member count");
 Check(l.BaseX+(l.OffsetX>>10)==admission.Plan.Native.X&&l.BaseY+(l.OffsetY>>10)==admission.Plan.Native.Y,"actual native coordinates");
}
Check(leases.Count==38,"38 actual source roots");
Reject(()=>session.Dispose(),"owner close with live roots");
Reject(()=>session.Register(part.Entries[0].Preallocation!,leases[0].Uid,_=>true),"duplicate UID");
var first=leases[0];var firstState=first.Lease.InspectEngine();var loc=firstState.PrivateShimLocation;
int at=loc.CellY*16+loc.CellX;byte old=session.InspectRegion(loc.Region).CopyOverlay(0x1170)[at]!.Value;
var extra=session.Register(part.Entries[0].Preallocation!,499999,_=>true);
Check(session.InspectRegion(loc.Region).CopyOverlay(0x1170)[at]==old+1,"same cell shares actual plane");
session.Retire(499999,extra);extra.Dispose();
Check(session.InspectRegion(loc.Region).CopyOverlay(0x1170)[at]==old,"same cell survivor count retained");
Check(first.Lease.InspectEngine().PoolResolvesSame,"same cell survivor actual pool");
Reject(()=>session.Retire(first.Uid,extra),"wrong generation lease");
// Reflection is only a test fault injector. No ordinary authority or owner mutation API is exported.
var owner=(NewSourceStationaryRegionOwner)typeof(SourceFixedSharedRegionSession).GetField("owner",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(session)!;
var hook=typeof(NewSourceStationaryRegionOwner).GetProperty("RegistrationFault",BindingFlags.Instance|BindingFlags.NonPublic)!;
Reject(()=>new NewSourceStationaryRegionOwner(registry,19,definitions),"duplicate world owner");
Reject(()=>registry.Dispose(),"registry before live owner");
Reject(()=>pool.Dispose(),"pool before registry");
string Nodes()=>string.Join(";",leases.Select(e=>string.Join(",",((Recovered_NpcFreshConstruction)e.Lease.InspectEngine().RootLifetime).CopyCurrentRange(0xf0,32).Select(b=>b.IsKnown?b.Value?.ToString():"unknown"))));
string Planes()=>string.Join(";",definitions.Select(d=>string.Join(",",new[]{0x1170,0x1370,0x1570}.SelectMany(o=>session.InspectRegion(d.Index).CopyOverlay(o)))));
foreach(string stage in new[]{"before-claim","after-claim","after-append","after-count","after-add","before-live"})
{
 string nodes=Nodes(),planes=Planes();
 hook.SetValue(owner,(Action<string>)(at=>{if(at==stage){
  Reject(()=>owner.Dispose(),"close while pending "+stage);
  if(stage!="before-claim")
  {
   var rs=(System.Collections.IDictionary)typeof(NewSourceStationaryRegionOwner).GetField("regions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(owner)!;
   foreach(var rr in rs.Values)
   {
    var members=(System.Collections.IDictionary)rr!.GetType().GetField("Members",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(rr)!;
    foreach(var member in members.Values)
    {
     bool live=(bool)member!.GetType().GetField("committed",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(member)!;
     if(live)continue;
     var cap=member.GetType().GetField("pending",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(member)!;
     var hidden=(FiniteWalkAuthority)cap.GetType().GetField("authority",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(cap)!;
     Reject(()=>hidden.Snapshot(),"pending snapshot unavailable");
     Reject(()=>hidden.Enqueue(new(0,0,0,0,0,0)),"pending command unavailable");
    }
   }
  }
  throw new InvalidOperationException("injected "+stage);
 }}));
 try{Reject(()=>session.Register(part.Entries[0].Preallocation!,499998,_=>true),stage);}finally{hook.SetValue(owner,null);}
 Check(Nodes()==nodes,"survivor actual node links unchanged "+stage);
 Check(Planes()==planes,"all regions all planes unchanged "+stage);
 Check(owner.LiveMembers==38,"pending removed "+stage);
 var probe=session.Register(part.Entries[0].Preallocation!,499998,_=>true);
 session.Retire(499998,probe);
 Check(Planes()==planes,"reservation reusable "+stage);
}
var recycled=session.Register(part.Entries[0].Preallocation!,499999,_=>true);
extra.Dispose();
Check(recycled.InspectEngine().PoolResolvesSame,"old disposed lease cannot retire same UID new root");
Reject(()=>session.Retire(499999,extra),"old lease generation for reused UID");
session.Retire(499999,recycled);
var slots=leases.Select(x=>x.Lease.InspectEngine().PoolIndex).ToArray();
foreach(var item in leases){session.Retire(item.Uid,item.Lease);item.Lease.Dispose();}
foreach(var d in definitions){var w=session.InspectRegion(d.Index);Check(w.CopyOverlay(0x1170).All(x=>x==0)&&w.CopyOverlay(0x1570).All(x=>x==0),"all shared writes retired");}
Check(slots.All(i=>registry.InspectActualNpcPoolRoot(i) is null),"all pool slots released");
session.Dispose();session.Dispose();
// Empty owner and independent world-slot lifetime fencing.
using(var emptyA=new SourceFixedSharedRegionSession(registry,20,definitions))
{
 using var emptyB=new SourceFixedSharedRegionSession(registry,21,definitions);
 Reject(()=>registry.Dispose(),"empty owner lifetime");
 emptyA.Dispose();emptyA.Dispose();
 Reject(()=>registry.Dispose(),"other world owner lifetime");
 emptyB.Dispose();emptyB.Dispose();
}
// Saturation is the source byte plane limit, not an artificial pool limit.
using(var bigPool=new NewMobileRuntimeRegistry.SharedPlayerPool(NewMobilePopulationBudget.CreateExplicit(0,300,2,NewMobilePopulationBudget.MaximumMemoryBudgetBytes)))
using(var bigRegistry=bigPool.CreateRegistry(nav))
using(var full=new SourceFixedSharedRegionSession(bigRegistry,22,definitions))
{
 var all=new List<SourceFixedRootLease>();
 for(int n=0;n<255;n++)all.Add(full.Register(part.Entries[0].Preallocation!,checked((uint)(500000+n)),_=>true));
 var where=all[0].InspectEngine().PrivateShimLocation;
 Check(full.InspectRegion(where.Region).CopyOverlay(0x1170)[where.CellY*16+where.CellX]==255,"255 actual roots share saturated plane");
 Reject(()=>full.Register(part.Entries[0].Preallocation!,600000,_=>true),"256th occupancy rejects before mutation");
 Check(all.All(x=>x.InspectEngine().PoolResolvesSame),"all saturation survivors retain pool roots");
 for(int n=0;n<all.Count;n++)full.Retire(checked((uint)(500000+n)),all[n]);
 Check(full.InspectRegion(where.Region).CopyOverlay(0x1170).All(x=>x==0),"all 255 counts removed");
 full.Dispose();
}
// Test-only revision fault injection validates retirement capacity, no production setter exists.
using(var edge=new SourceFixedSharedRegionSession(registry,23,definitions))
{
 var eo=(NewSourceStationaryRegionOwner)typeof(SourceFixedSharedRegionSession).GetField("owner",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(edge)!;
 var dict=(System.Collections.IDictionary)typeof(NewSourceStationaryRegionOwner).GetField("regions",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(eo)!;
 var region=dict[loc.Region]!;
 var world=region.GetType().GetField("World",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(region)!;
 var match=world.GetType().GetMethod("Matches",BindingFlags.Instance|BindingFlags.NonPublic)!;
 var honest=edge.InspectRegion(loc.Region);
 Check((bool)match.Invoke(world,new object[]{honest})!,"exact shared world matches");
 for(int tamper=0;tamper<13;tamper++)
 {
  var st=honest.CopyStaticCells();var tr=honest.CopyTriggerCells();var a=honest.CopyOverlay(0x1170);var b=honest.CopyOverlay(0x1370);var c=honest.CopyOverlay(0x1570);
  if(tamper==8)st[0]=1;if(tamper==9)tr[0]=1;if(tamper==10)a[0]=1;if(tamper==11)b[0]=1;if(tamper==12)c[0]=1;
  var fake=new WalkWorldSnapshot(tamper==0?honest.Identity+"/fake":honest.Identity,honest.Revision+(tamper==1?1:0),honest.Map+(tamper==2?1:0),honest.Region+(tamper==3?1:0),honest.RegionCount+(tamper==4?1:0),honest.OriginX+(tamper==5?512:0),honest.OriginY+(tamper==6?1024:0),st,tr,a,b,c,tamper==7?honest.Provenance+"/fake":honest.Provenance);
  Check(!(bool)match.Invoke(world,new object[]{fake})!,"world source/topology/plane tamper "+tamper);
 }
 var rev=world.GetType().GetField("revision",BindingFlags.Instance|BindingFlags.NonPublic)!;
 rev.SetValue(world,long.MaxValue-1);
 try{edge.Register(part.Entries[0].Preallocation!,700000,_=>true);throw new Exception("accepted insufficient retirement capacity");}catch(OverflowException){checks++;}
 Check(eo.LiveMembers==0&&edge.InspectRegion(loc.Region).CopyOverlay(0x1170).All(x=>x==0),"revision rejection fully unpublished");
 rev.SetValue(world,long.MaxValue-2);
 hook.SetValue(eo,(Action<string>)(at=>{if(at=="after-add")throw new InvalidOperationException("revision-edge rollback");}));
 try{Reject(()=>edge.Register(part.Entries[0].Preallocation!,700000,_=>true),"last two revisions rollback");}finally{hook.SetValue(eo,null);}
 Check(edge.InspectRegion(loc.Region).Revision==long.MaxValue&&eo.LiveMembers==0,"last reserved revision remains usable for inverse");
}
using(var bp=new NewMobileRuntimeRegistry.SharedPlayerPool(2,4))
using(var br=bp.CreateRegistry(nav))
using(var boundary=new NewSourceStationaryRegionOwner(br,24,new[]{new SourceStationaryRegionDefinition(0,0,0,new uint?[512],new int?[512]),new SourceStationaryRegionDefinition(1,512,0,new uint?[512],new int?[512])}))
{
 var seed=new SourceStationaryNativeSeed(1,1,1,0,0);
 try{_ =new SourceStationaryNativeSeed(1,1,1,4,0);throw new Exception("kind4 seed admitted");}catch(NotSupportedException){checks++;}
 Reject(()=>NewSourceStationaryNpcRuntime.CreateShared(800000,seed,boundary,0,0,0,registry),"cross registry owner rejects");
 using var a=NewSourceStationaryNpcRuntime.CreateShared(800001,seed,boundary,511,1023,0,br);
 using var b=NewSourceStationaryNpcRuntime.CreateShared(800002,seed,boundary,512,0,0,br);
 Check(a.Inspect().PrivateShimLocation.Region==0&&a.Inspect().PrivateShimLocation.CellX==15&&a.Inspect().PrivateShimLocation.CellY==31,"last cell original region");
 Check(b.Inspect().PrivateShimLocation.Region==1&&b.Inspect().PrivateShimLocation.CellX==0&&b.Inspect().PrivateShimLocation.CellY==0,"first cell next region");
 Reject(()=>NewSourceStationaryNpcRuntime.CreateShared(800003,seed,boundary,1024,0,0,br),"unknown region no fallback");
 var bBefore=b.Inspect();a.Dispose();
 Check(b.Inspect().PoolResolvesSame&&boundary.InspectRegion(1).CopyOverlay(0x1170)[0]==1,"region A retirement preserves B");
 b.Dispose();boundary.Dispose();
}
registry.Dispose();registry.Dispose();pool.Dispose();pool.Dispose();
Console.WriteLine($"PASS {checks} shared stationary actual root checks; no selector, game or listener");
