using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.MovementOccupancy;

namespace Jianxia2.Server.GS.WalkStep;

public sealed record SourceStationaryRegionDefinition(int Index,int OriginX,int OriginY,uint?[] StaticCells,int?[] TriggerCells);

/// <summary>Explicit unpublished stationary region lifetime. This owns real embedded
/// region nodes and the only occupancy planes. It is not an original initial-spawn replay.
/// Only fresh, exclusively owned regions and non-kind4/action0 roots are supported.</summary>
public sealed class NewSourceStationaryRegionOwner : IDisposable
{
    private readonly object gate=new();
    private readonly NewMobileRuntimeRegistry registry;
    private readonly Dictionary<int,Region> regions;
    private readonly object generation=new();
    private bool disposed;
    internal Action<string>? RegistrationFault {get;set;}
    internal object Gate=>gate;
    internal object RegistryGate=>registry.NewStationaryRegistryGate;
    public int WorldSlot {get;}
    internal sealed class Region
    {
        internal readonly Recovered_DualSentinelList Chain;
        internal readonly New_OwnedOccupancyState Occupancy;
        internal readonly OwnedWalkWorld World;
        internal readonly Dictionary<Recovered_NpcFreshConstruction,PendingRegistration> Members=new(ReferenceEqualityComparer.Instance);
        internal readonly int X,Y,Index;
        internal Region(SourceStationaryRegionDefinition d,int world,int count,string identity,int capacity)
        {
            X=d.OriginX;Y=d.OriginY;Index=d.Index;
            Chain=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(capacity);
            var zero=new byte?[512];Array.Fill(zero,(byte)0);
            Occupancy=new(zero,zero,zero,"Fresh unpublished region constructor clear; exclusive stationary owner");
            World=new(new WalkWorldSnapshot(identity,0,world,Index,count,X,Y,d.StaticCells,d.TriggerCells,zero,zero,zero,
                "Explicit shared stationary owner; no untracked occupants admitted"),Occupancy);
        }
    }
    public NewSourceStationaryRegionOwner(NewMobileRuntimeRegistry registry,int worldSlot,IEnumerable<SourceStationaryRegionDefinition> definitions)
    {
        ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(definitions);
        var ds=definitions.Take(4097).ToArray();
        if(worldSlot<0||ds.Length is <1 or >4096||ds.Any(d=>d is null||d.Index<0||d.Index>=ds.Length||d.OriginX<0||d.OriginY<0||
            d.OriginX%512!=0||d.OriginY%1024!=0||d.StaticCells is not {Length:512}||d.TriggerCells is not {Length:512})||
            ds.Select(d=>d.Index).Distinct().Count()!=ds.Length||ds.Select(d=>(d.OriginX,d.OriginY)).Distinct().Count()!=ds.Length)
            throw new ArgumentException("Complete unique bounded region topology required.");
        this.registry=registry;WorldSlot=worldSlot;
        string id="shared-stationary/"+Guid.NewGuid().ToString("N");
        regions=ds.ToDictionary(d=>d.Index,d=>new Region(d,worldSlot,ds.Length,id+"/"+d.Index,registry.NewStationaryCapacity));
        registry.NewClaimStationaryWorld(worldSlot,this);
    }
    public WalkWorldSnapshot InspectRegion(int region)
    {lock(RegistryGate)lock(gate){Live();return regions[region].World.Capture();}}
    public int LiveMembers {get{lock(RegistryGate)lock(gate){Live();return regions.Values.Sum(r=>r.Members.Count);}}}
    internal (int Region,int OriginX,int OriginY) Resolve(int nativeX,int nativeY,NewMobileRuntimeRegistry actualRegistry)
    {
        RequireGates();Live();if(!ReferenceEquals(registry,actualRegistry))throw new InvalidOperationException("Foreign stationary registry.");
        int x=nativeX/512*512,y=nativeY/1024*1024;
        var r=regions.Values.SingleOrDefault(r=>r.X==x&&r.Y==y)??throw new InvalidOperationException("Native point outside registered regions.");
        return(r.Index,r.X,r.Y);
    }
    internal PendingRegistration Begin(Recovered_NpcFreshConstruction root,NewMobileRuntimeRegistry.OrdinaryNpcMembership membership,int region,int x,int y)
    {
        RequireGates();Live();var r=regions[region];
        if(x is <0 or >=16||y is <0 or >=32||!membership.Resolves(root)||regions.Values.Any(v=>v.Members.ContainsKey(root))||
            root.ReadKnownDword(0x74)!=(uint)WorldSlot||root.ReadKnownDword(0x7c)!=(uint)region||root.ReadKnownDword(0x80)!=(uint)x||root.ReadKnownDword(0x84)!=(uint)y||
            root.ReadKnownDword(0x140)!=0||root.ReadKnownDword(0x15c)!=0)
            throw new InvalidOperationException("Exact unpublished non-kind4 stationary root required.");
        if(r.Occupancy.CopyPlane(0x1170)[y*16+x] is not byte before||before==255)
            throw new InvalidOperationException("Unknown or saturated occupancy cannot be registered.");
        // Reserve this add plus one eventual remove for EVERY live/pending member.
        // A failure after add must still have its inverse, without spending another root's retirement capacity.
        if(r.World.Revision>long.MaxValue-((long)r.Members.Count+2))throw new OverflowException("Shared region revision retirement capacity exhausted.");
        var result=new PendingRegistration(this,r,root,membership,x,y,generation,before);
        r.Members.EnsureCapacity(r.Members.Count+1);r.Members.Add(root,result);return result;
    }
    private void Live()=>ObjectDisposedException.ThrowIf(disposed,this);
    private void RequireGates(){if(!Monitor.IsEntered(RegistryGate)||!Monitor.IsEntered(gate))throw new InvalidOperationException("Registry then shared-region gate required.");}
    public void Dispose()
    {lock(RegistryGate)lock(gate){if(disposed)return;if(regions.Values.Any(r=>r.Members.Count!=0||r.Chain.ManagedCount!=0))throw new InvalidOperationException("Cannot close shared owner with pending or live roots.");registry.NewReleaseStationaryWorld(WorldSlot,this);disposed=true;}}

    internal sealed class PendingRegistration
    {
        private readonly NewSourceStationaryRegionOwner owner;
        private readonly Region region;
        private readonly Recovered_NpcFreshConstruction root;
        private readonly NewMobileRuntimeRegistry.OrdinaryNpcMembership membership;
        private readonly object generation;
        private readonly int x,y;
        private readonly byte before;
        private readonly object fifoGate;
        private Recovered_KNode? node;
        private FiniteWalkAuthority.PendingStationaryAuthority? pending;
        private bool linked,counted,occupied,committed,retired;
        internal PendingRegistration(NewSourceStationaryRegionOwner owner,Region region,Recovered_NpcFreshConstruction root,
            NewMobileRuntimeRegistry.OrdinaryNpcMembership membership,int x,int y,object generation,byte before)
        {this.owner=owner;this.region=region;this.root=root;this.membership=membership;this.x=x;this.y=y;this.generation=generation;this.before=before;fifoGate=root.NewHeldQueue.SyncRoot;}
        internal void RequireExactRoot(Recovered_NpcFreshConstruction actual)
        {
            owner.RequireGates();owner.Live();
            if(retired||!ReferenceEquals(generation,owner.generation)||!ReferenceEquals(actual,root)||!membership.Resolves(root)||
                !region.Members.TryGetValue(root,out var member)||!ReferenceEquals(member,this))throw new InvalidOperationException("Stale or foreign stationary registration.");
        }
        internal bool PoolResolves(){RequireExactRoot(root);return membership.Resolves(root);}
        internal OwnedWalkWorld BorrowWorld(){RequireExactRoot(root);return new(region.World,owner.gate,()=>RequireExactRoot(root));}
        internal FiniteWalkAuthority Register(WalkInitialState observed,WalkRootSeed seed)
        {
          lock(fifoGate)
          {
            RequireExactRoot(root);if(pending is not null||committed)throw new InvalidOperationException("Duplicate registration.");
            owner.RegistrationFault?.Invoke("before-claim");
            pending=new(root,observed,seed,this);owner.RegistrationFault?.Invoke("after-claim");node=pending.Materialize();
            region.Chain.Recovered_AppendAt4d4810(node);linked=true;owner.RegistrationFault?.Invoke("after-append");
            pending.ChangeCount(true);counted=true;Sync();owner.RegistrationFault?.Invoke("after-count");
            region.World.ReserveRevision(true);
            var result=Recovered_MovementOccupancy.AddAt6cfab6(region.Occupancy,x,y,0,0);
            occupied=result.Status==Recovered_OccupancyStatus.SourceReturned&&result.SourceReturn==1;
            if(!occupied)throw new InvalidOperationException("Original mode0 add did not succeed.");
            region.World.CommitRevision(true);owner.RegistrationFault?.Invoke("after-add");RequireCommittedFacts();
            owner.RegistrationFault?.Invoke("before-live");
            var authority=pending.Commit();committed=true;return authority;
          }
        }
        internal void RequireCommittedFacts()
        {
            RequireExactRoot(root);
            if(!linked||!counted||!occupied||node is null||!ReferenceEquals(node.ManagedOwner,region.Chain)||root.ReadKnownDword(0x10c)!=1||
                root.ReadKnownDword(0x108)!=(uint)membership.Index||!pending!.Matches(node)||region.Occupancy.CopyPlane(0x1170)[y*16+x] is not byte n||n==0||
                root.ReadKnownDword(0x74)!=(uint)owner.WorldSlot||root.ReadKnownDword(0x7c)!=(uint)region.Index||
                root.ReadKnownDword(0x80)!=(uint)x||root.ReadKnownDword(0x84)!=(uint)y||
                root.ReadKnownDword(0x140)!=0||root.ReadKnownDword(0x15c)!=0)
                throw new InvalidOperationException("Actual node, count and occupancy registration incomplete.");
        }
        private void Sync(){foreach(var r in region.Members.Values)if(r.pending is not null&&r.node is not null)lock(r.fifoGate)r.pending.Sync();}
        internal void RetireOrAbort()
        {
          lock(fifoGate)
          {
            if(retired)return;RequireExactRoot(root);
            if(committed)RequireCommittedFacts();
            if(occupied)region.World.ReserveRevision(true);
            if(linked){node!.Recovered_UnlinkAt4f2344();linked=false;}
            if(counted){pending!.ChangeCount(false);counted=false;}
            Sync();
            if(occupied)
            {
                var result=Recovered_MovementOccupancy.RemoveAt6d048c(region.Occupancy,x,y,0);
                if(result.Status!=Recovered_OccupancyStatus.SourceReturned||result.SourceReturn!=1)throw new InvalidOperationException("Original mode0 retirement failed.");
                occupied=false;region.World.CommitRevision(true);
            }
            if(committed)pending!.Retire();else if(pending is not null)pending.Abort();else root.Dispose();
            region.Members.Remove(root);retired=true;
          }
        }
    }
}
public sealed partial class NewMobileRuntimeRegistry
{
    internal object NewStationaryRegistryGate=>gate;
    internal int NewStationaryCapacity {get{lock(gate){ObjectDisposedException.ThrowIf(disposed,this);return playerPoolState?.OrdinaryNpcCapacity??throw new InvalidOperationException("Actual ordinary pool budget required.");}}}
    private readonly Dictionary<int,NewSourceStationaryRegionOwner> stationaryWorldOwners=[];
    internal void NewClaimStationaryWorld(int slot,NewSourceStationaryRegionOwner owner)
    {
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(stationaryWorldOwners.ContainsKey(slot))throw new InvalidOperationException("Shared stationary world slot already has an owner.");
            stationaryWorldOwners.Add(slot,owner);
        }
    }
    internal void NewReleaseStationaryWorld(int slot,NewSourceStationaryRegionOwner owner)
    {
        lock(gate)
        {
            if(!stationaryWorldOwners.TryGetValue(slot,out var actual)||!ReferenceEquals(actual,owner))throw new InvalidOperationException("Foreign shared world lifetime.");
            stationaryWorldOwners.Remove(slot);
        }
    }
}
