using Jianxia2.Shared;
using Jianxia2.MobileWorldRegions;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.BusinessHost;

/// <summary>Explicit unpublished Host factory consumer. Not installed into default Population.
/// It keeps source kind metadata distinct from NEW kind0 display initialization, and
/// never claims the original dynamic selector/global RNG has been replayed.</summary>
internal sealed class SourceFixedSharedRegionSession : IDisposable
{
    private readonly object gate=new();
    private readonly NewMobileRuntimeRegistry registry;
    private readonly NewSourceStationaryRegionOwner owner;
    private sealed class Registration(SourceFixedRootLease lease,Action? cleanup) {internal readonly SourceFixedRootLease Lease=lease;internal readonly Action? Cleanup=cleanup;}
    private readonly Dictionary<uint,Registration> leases=[];
    private bool disposed;
    internal Action<uint>? BeforeRetireForTest {get;set;}
    internal Action? BeforeEntryConstructionForTest {get;set;}
    private readonly New_MobileWorldRegionOwner? world;
    private readonly string? epoch;
    internal bool IsClosed {get {lock(gate)return disposed;}}
    internal SourceFixedSharedRegionSession(NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,string epoch)
        :this(registry,world.WorldIndex,world.Regions.Select(r=>new SourceStationaryRegionDefinition(r.RegionArrayIndex,checked((int)r.OriginX),checked((int)r.OriginY),new uint?[512],new int?[512])))
    {this.world=world;this.epoch=epoch;}
    internal void RequireMembership(uint uid,SourceFixedRootLease exact,New_MobileWorldRegionOwner expectedWorld,string expectedEpoch)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(world is null||world.IsRetired||!ReferenceEquals(world,expectedWorld)||epoch!=expectedEpoch||
                !leases.TryGetValue(uid,out var found)||!ReferenceEquals(found.Lease,exact))
                throw new InvalidOperationException("fixed_shared_exact_membership");
            var root=exact.InspectEngine();var snapshot=root.PrivateShimWorld;
            var point=exact.Admission.Plan.Native;var region=world.LocateNativePoint(point.X,point.Y);
            if(region is null||!ReferenceEquals(root.PrivateShimOwner,owner)||snapshot.Map!=world.WorldIndex||
                snapshot.Region!=region.RegionArrayIndex||!root.PoolResolvesSame||!root.SameFifo||!root.AttributeOwnerIsSelf)
                throw new InvalidOperationException("fixed_shared_native_membership");
        }
    }
    internal SourceFixedSharedRegionSession(NewMobileRuntimeRegistry registry,int runtimeWorldSlot,IEnumerable<SourceStationaryRegionDefinition> regions)
    {this.registry=registry;owner=new(registry,runtimeWorldSlot,regions);}
    internal SourceFixedRootLease Register(SourceFixedAdmission admission,uint reservedUid,Func<NewSourceDisplayPoint,bool> currentNavigationContains,Action? canonicalCleanup=null)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(world?.IsRetired==true)throw new InvalidOperationException("fixed_shared_world_retired");
            if(leases.ContainsKey(reservedUid))throw new InvalidOperationException("Duplicate shared fixed runtime UID.");
            leases.EnsureCapacity(leases.Count+1);
            var lease=SourceFixedRootLease.CreateShared(admission,reservedUid,owner,registry,currentNavigationContains);
            try{leases.Add(reservedUid,new Registration(lease,canonicalCleanup));return lease;}catch{lease.Dispose();throw;}
        }
    }
    internal void Retire(uint uid,SourceFixedRootLease exactLease)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(!leases.TryGetValue(uid,out var actual)||!ReferenceEquals(actual.Lease,exactLease))throw new InvalidOperationException("Stale shared fixed lease.");
            BeforeRetireForTest?.Invoke(uid);
            actual.Lease.Dispose();leases.Remove(uid);
        }
    }
    // Cleanup owns registered-but-not-returned canonical objects too. A failed
    // MapEntry constructor cannot strand a lease outside Population.Entries.
    internal void RetireRemaining()
    {
        lock(gate)
        {
            if(disposed)return;
            List<Exception> failures=[];
            foreach(var item in leases.ToArray())
            {
                try{if(item.Value.Cleanup is {} cleanup)cleanup();else Retire(item.Key,item.Value.Lease);}
                catch(Exception ex){failures.Add(ex);}
            }
            if(failures.Count>0)throw new AggregateException("fixed_shared_remaining_cleanup",failures);
        }
    }
    internal WalkWorldSnapshot InspectRegion(int region){lock(gate){ObjectDisposedException.ThrowIf(disposed,this);return owner.InspectRegion(region);}}
    public void Dispose()
    {
        lock(gate)
        {
            if(disposed)return;
            if(leases.Count!=0)throw new InvalidOperationException("Retire exact shared fixed leases before closing session.");
            owner.Dispose();disposed=true;
        }
    }
}
