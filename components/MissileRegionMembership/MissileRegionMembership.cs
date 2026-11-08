using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.SourceComponents;

public enum MissileMigrationOutcome { InvalidIndexNoOp, MissingOwnedSlot, RegionUnavailable,
    MessageFa1Boundary, Migrated }
public readonly record struct MissileMembershipSnapshot(int Index,int MembershipCount,int? Region);

/// <summary>NEW finite managed owner executing the normal 6dd394 remove/add slice
/// on existing recovered intrusive nodes. Not a native pool or runtime registration.
/// Single-threaded; only stable positive slots and canonical counts0/1 are owned.</summary>
public sealed class MissileRegionMembership
{
    private sealed class Region(bool ready,int capacity)
    {
        internal bool Ready=ready;
        internal readonly Recovered_DualSentinelList List=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(capacity);
    }
    private sealed class Slot(int index)
    {
        internal readonly int Index=index;
        internal readonly Recovered_KNode Node=Recovered_KNode.Recovered_ConstructAt4b9cc6();
        internal int Count;
        internal int? Region;
    }
    private readonly Dictionary<int,Region> regions=[];
    private readonly Dictionary<int,Slot> slots=[];
    private readonly int limit;
    public MissileRegionMembership(int exclusivePoolLimit)
    {
        if(exclusivePoolLimit<1||exclusivePoolLimit>65536)throw new ArgumentOutOfRangeException(nameof(exclusivePoolLimit));
        limit=exclusivePoolLimit;
    }
    public void AddRegion(int index,bool observedField1f80Nonzero)
    {
        if(index<0)throw new ArgumentOutOfRangeException(nameof(index));
        regions.Add(index,new(observedField1f80Nonzero,limit-1));
    }
    // NEW explicit observation refresh; does not activate a native region.
    public void RefreshRegionObservation(int index,bool observedField1f80Nonzero)
        =>regions[index].Ready=observedField1f80Nonzero;
    public void AddDetachedSlot(int index)
    {
        if(index<=0||index>=limit)throw new ArgumentOutOfRangeException(nameof(index));
        slots.Add(index,new(index));
    }
    // NEW setup operation, not original allocation6954a6. Binds a known owned slot.
    public void AttachForSetup(int index,int region)
    {
        Slot s=slots[index];Region r=regions[region];
        if(s.Count!=0||s.Region is not null||s.Node.ManagedOwner is not null)throw new InvalidOperationException("Detached slot required");
        r.List.Recovered_AppendAt4d4810(s.Node);s.Count++;s.Region=region;
    }
    public MissileMigrationOutcome Move(int index,int oldRegion,int newRegion)
    {
        if(index<=0||index>=limit)return MissileMigrationOutcome.InvalidIndexNoOp;
        if(!slots.TryGetValue(index,out var slot))return MissileMigrationOutcome.MissingOwnedSlot;
        if(slot.Index!=index)throw new InvalidOperationException("Owned slot identity changed");
        if(oldRegion<0||newRegion<0)return MissileMigrationOutcome.MessageFa1Boundary;
        if(!regions.TryGetValue(newRegion,out var next))return MissileMigrationOutcome.RegionUnavailable;
        if(!next.Ready)return MissileMigrationOutcome.MessageFa1Boundary;
        if(!regions.TryGetValue(oldRegion,out var prior))return MissileMigrationOutcome.RegionUnavailable;
        // NEW safety domain; original remove unlinks the node without checking the old region.
        if(slot.Count!=1||slot.Region!=oldRegion||!ReferenceEquals(slot.Node.ManagedOwner,prior.List))
            throw new InvalidOperationException("Canonical same-owner membership required");
        //6cf252: unlink first, then decrement node+1c (missile+114), not region total.
        slot.Node.Recovered_UnlinkAt4f2344();slot.Count=unchecked(slot.Count-1);slot.Region=null;
        //6cf16c: count==0, append actual same node, then increment source count.
        if(slot.Count==0)
        {
            next.List.Recovered_AppendAt4d4810(slot.Node);slot.Count=unchecked(slot.Count+1);slot.Region=newRegion;
        }
        return MissileMigrationOutcome.Migrated;
    }
    // Finite canonical domain of 6cf252; preflight precedes actual node mutation.
    public void DetachOwned(int index,int region)
    {
        Slot s=slots[index];Region r=regions[region];
        if(s.Count!=1||s.Region!=region||!ReferenceEquals(s.Node.ManagedOwner,r.List))
            throw new InvalidOperationException("Canonical attached owner required");
        s.Node.Recovered_UnlinkAt4f2344();s.Count=unchecked(s.Count-1);s.Region=null;
    }
    public MissileMembershipSnapshot Inspect(int index)
    {var s=slots[index];return new(s.Index,s.Count,s.Region);}
    public int[] Members(int region)=>regions[region].List.ManagedCopyMembers()
        .Select(n=>slots.Values.Single(s=>ReferenceEquals(s.Node,n)).Index).ToArray();
}
