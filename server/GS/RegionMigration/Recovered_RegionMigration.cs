using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.RegionReceivers;
namespace Jianxia2.Server.GS.RegionMigration;

// Views bind real pool identity/backing. Count is the source node+1c field,
// not the managed list count. No RootSlot/link/ReceiverIndex conversion is implied.
public interface IRegionMigrationNode
{
    Recovered_KNode Node { get; }
    int ReadCount();
    void WriteCount(int count);
}
public interface IRegionMigrationNpc
{
    IRegionMigrationNode MembershipAtF0 { get; }
    int ReadKindAt15C();
    byte ReadActivationFlagAt1924();
    void WriteRegionAt7C(int index);
    void ResetAt5FFC3E(int one,int zero);
}
public interface IRegionMigrationFields
{
    int ReadNpcPoolLimit();
    IRegionMigrationNpc ResolveNpc(int index);
    IRegionMigrationNode ResolvePlayerNodeAt5F48(int originalPlayerPoolIndex);
    Recovered_DualSentinelList ReadList(object region,int offset);
    void IncreaseActiveAt5D6E20(object region);
    void ReduceActiveAt5D6E60(object region);
    int ReadWorldAtABC(object world);
    int ReadGlobalFrameAt24();
    void WriteWorldAtABC(object world,int frame);
    void ReportReceiverAttachFailure(int regionIndex,int originalPlayerPoolIndex);
}

public static class Recovered_RegionMigration
{
    // Qualified normal old/new>=0 slice of 6dd0de. Both region identities must
    // already be resolved against the correct old NPC world / target world.
    // -1/-2 paths are rejected BEFORE reset or unlink. No implicit rollback.
    public static void MoveNpc(object oldRegion,int oldIndex,object newRegion,int newIndex,
        int npcIndex,IRegionMigrationFields fields)
    {
        ValidateRegions(oldRegion,oldIndex,newRegion,newIndex);
        ArgumentNullException.ThrowIfNull(fields);
        if (npcIndex<=0 || npcIndex>=fields.ReadNpcPoolLimit()) return;
        var captured=fields.ResolveNpc(npcIndex);
        captured.ResetAt5FFC3E(1,0);
        RemoveNpc(oldRegion,npcIndex,fields);
        captured.WriteRegionAt7C(-1);
        AddNpc(newRegion,npcIndex,fields);
        captured.WriteRegionAt7C(newIndex);
    }
    private static void RemoveNpc(object region,int index,IRegionMigrationFields f)
    {
        if (index<=0 || index>=f.ReadNpcPoolLimit()) return;
        var npc=f.ResolveNpc(index); var node=npc.MembershipAtF0;
        if (node.ReadCount()>0)
        {
            node.Node.Recovered_UnlinkAt4f2344();
            node.WriteCount(unchecked(node.ReadCount()-1));
        }
        if (npc.ReadActivationFlagAt1924()!=0) f.ReduceActiveAt5D6E60(region);
    }
    private static void AddNpc(object region,int index,IRegionMigrationFields f)
    {
        if (index<=0 || index>=f.ReadNpcPoolLimit()) return;
        var npc=f.ResolveNpc(index); var node=npc.MembershipAtF0;
        if (node.ReadCount()==0)
        {
            f.ReadList(region,npc.ReadKindAt15C()==4 ? 0x38 : 0x08).Recovered_AppendAt4d4810(node.Node);
            node.WriteCount(unchecked(node.ReadCount()+1));
        }
        if (npc.ReadActivationFlagAt1924()!=0) f.IncreaseActiveAt5D6E20(region);
    }

    // Qualified normal 6dd502: old detach then new attach even if detach returns
    // false. Same-index moves are NOT optimized away. This method is separate
    // from MoveNpc: original 5ffd94 has intervening position/state writes.
    public static void MoveReceiver(object world,object oldRegion,int oldIndex,object newRegion,int newIndex,
        int originalPlayerPoolIndex,IRegionReceiverTopology topology,IRegionMigrationFields fields)
    {
        ValidateRegions(oldRegion,oldIndex,newRegion,newIndex);
        ArgumentNullException.ThrowIfNull(world); ArgumentNullException.ThrowIfNull(topology);
        ArgumentNullException.ThrowIfNull(fields);
        if (originalPlayerPoolIndex is <1 or >1799) return;
        var oldNode=fields.ResolvePlayerNodeAt5F48(originalPlayerPoolIndex);
        if (oldNode.ReadCount()>0)
        {
            oldNode.Node.Recovered_UnlinkAt4f2344();
            oldNode.WriteCount(unchecked(oldNode.ReadCount()-1));
            UpdateNeighborhood(world,oldRegion,oldIndex,false,topology,fields);
        }
        var newNode=fields.ResolvePlayerNodeAt5F48(originalPlayerPoolIndex);
        if (newNode.ReadCount()!=0)
        {
            fields.ReportReceiverAttachFailure(newIndex,originalPlayerPoolIndex);
            return;
        }
        fields.ReadList(newRegion,0xc8).Recovered_AppendAt4d4810(newNode.Node);
        newNode.WriteCount(unchecked(newNode.ReadCount()+1));
        UpdateNeighborhood(world,newRegion,newIndex,true,topology,fields);
    }
    private static void UpdateNeighborhood(object world,object region,int regionIndex,bool add,
        IRegionReceiverTopology t,IRegionMigrationFields f)
    {
        // Fresh source reads, including neighbor-source region each iteration.
        void Change(object r) { if (add) f.IncreaseActiveAt5D6E20(r); else f.ReduceActiveAt5D6E60(r); }
        Change(t.ResolveRegion(t.ReadRegionArray(world),regionIndex));
        for (int ordinal=0;ordinal<8;ordinal++)
        {
            object fresh=t.ResolveRegion(t.ReadRegionArray(world),regionIndex);
            int index=t.ReadNeighborIndexAt128(fresh,ordinal);
            if (index!=-1) Change(t.ResolveRegion(t.ReadRegionArray(world),index));
        }
        if (f.ReadWorldAtABC(world)>0) f.WriteWorldAtABC(world,f.ReadGlobalFrameAt24());
    }
    private static void ValidateRegions(object oldRegion,int oldIndex,object newRegion,int newIndex)
    {
        ArgumentNullException.ThrowIfNull(oldRegion); ArgumentNullException.ThrowIfNull(newRegion);
        if (oldIndex<0 || newIndex<0) throw new ArgumentOutOfRangeException(nameof(newIndex),"only nonnegative region migration is qualified");
    }
}
