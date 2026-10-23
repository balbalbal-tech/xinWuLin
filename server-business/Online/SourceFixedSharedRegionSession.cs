using Jianxia2.Shared;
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
    private readonly Dictionary<uint,SourceFixedRootLease> leases=[];
    private bool disposed;
    internal SourceFixedSharedRegionSession(NewMobileRuntimeRegistry registry,int runtimeWorldSlot,IEnumerable<SourceStationaryRegionDefinition> regions)
    {this.registry=registry;owner=new(registry,runtimeWorldSlot,regions);}
    internal SourceFixedRootLease Register(SourceFixedAdmission admission,uint reservedUid,Func<NewSourceDisplayPoint,bool> currentNavigationContains)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(leases.ContainsKey(reservedUid))throw new InvalidOperationException("Duplicate shared fixed runtime UID.");
            leases.EnsureCapacity(leases.Count+1);
            var lease=SourceFixedRootLease.CreateShared(admission,reservedUid,owner,registry,currentNavigationContains);
            try{leases.Add(reservedUid,lease);return lease;}catch{lease.Dispose();throw;}
        }
    }
    internal void Retire(uint uid,SourceFixedRootLease exactLease)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(!leases.TryGetValue(uid,out var actual)||!ReferenceEquals(actual,exactLease))throw new InvalidOperationException("Stale shared fixed lease.");
            actual.Dispose();leases.Remove(uid);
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
