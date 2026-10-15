namespace Jianxia2.Server.GS.RegionReceivers;

public enum RegionReceiverChain { OrdinaryAtC8, AuxiliaryAtF8 }

// Mandatory source-qualified topology. Region indexes are array slots, not map
// IDs, mobile X/Z, receiver IDs or arbitrary distance buckets. Providers own
// address/array validity and must throw on unknown state; no synthesized empty map.
public interface IRegionReceiverTopology
{
    object ReadRegionArray(object world);
    object ResolveRegion(object regionArray,int regionIndex);
    int ReadNeighborIndexAt128(object region,int ordinal);
}

// Node/Player/NPC/auxiliary identities are exact reference lifetimes. A provider
// must retain the underlying source order; no sorting, dedup or snapshot policy
// is imposed here. Unresolved pool indexes are mandatory failures, not skips.
public interface IRegionReceiverFields
{
    object? First(object region,RegionReceiverChain chain);
    object? Next(object node);
    int ReadIndexAt18(object node);
    object ResolvePlayer(int index);
    object? ResolvePlayerNpcAt178(object player);
    int ReadPlayerLinkAt2FC(object player);
    bool PlayerHasFlag4(object player);
    object ResolveAuxiliary(int index);
    int ReadAuxiliaryLinkAt150(object auxiliary);
    int ReadAuxiliaryEnabledAt198(object auxiliary);
}

// The budget is shared across all nine region calls. On an exception its exact
// committed prefix remains visible. The caller supplies the original budget.
public sealed class RegionReceiverBudget(int remaining)
{
    public int Remaining {get; internal set;}=remaining;
}

// Mandatory dispatch includes original modifier/sender work, not a delivery ACK.
// Ordinary: modifier first, then fresh sender pointer and fresh player+2fc.
// Auxiliary: no modifier, fresh sender pointer and fresh auxiliary+150.
public interface IRegionReceiverDispatch
{
    void ModifyAndSendOrdinary(object player,object? recipientNpc,object sourceNpc);
    void SendAuxiliary(object auxiliary);
}

public static class Recovered_RegionReceiverOrder
{
    // Qualified tail of64844a: world/current index already resolved and valid.
    // No claim to restore its earlier NPC/world lookups or complete AOI producer.
    public static void VisitNeighborhood(object world,int currentRegionIndex,object sourceNpc,
        RegionReceiverBudget budget,IRegionReceiverTopology topology,IRegionReceiverFields fields,IRegionReceiverDispatch dispatch)
    {
        ArgumentNullException.ThrowIfNull(world);ArgumentNullException.ThrowIfNull(sourceNpc);
        ArgumentNullException.ThrowIfNull(budget);ArgumentNullException.ThrowIfNull(topology);
        ArgumentNullException.ThrowIfNull(fields);ArgumentNullException.ThrowIfNull(dispatch);
        if(currentRegionIndex<0)throw new ArgumentOutOfRangeException(nameof(currentRegionIndex)); // NEW qualified-domain check
        VisitRegion(topology.ResolveRegion(topology.ReadRegionArray(world),currentRegionIndex),sourceNpc,budget,fields,dispatch);
        for(int ordinal=0;ordinal<8;ordinal++)
        {
            var region=topology.ResolveRegion(topology.ReadRegionArray(world),currentRegionIndex);
            if(topology.ReadNeighborIndexAt128(region,ordinal)<0)continue;
            //6485b9..5f0 captures target array before rereading neighbor via a
            //fresh array/current-region lookup. Never cache the first index.
            var targetArray=topology.ReadRegionArray(world);
            region=topology.ResolveRegion(topology.ReadRegionArray(world),currentRegionIndex);
            int neighbor=topology.ReadNeighborIndexAt128(region,ordinal);
            VisitRegion(topology.ResolveRegion(targetArray,neighbor),sourceNpc,budget,fields,dispatch);
        }
    }

    //6d1478: ordinary chain then auxiliary chain. Even exhausted budget still
    //reads each chain head; next is fetched AFTER callback and budget decrement.
    public static void VisitRegion(object region,object sourceNpc,RegionReceiverBudget budget,
        IRegionReceiverFields fields,IRegionReceiverDispatch dispatch)
    {
        ArgumentNullException.ThrowIfNull(region);ArgumentNullException.ThrowIfNull(sourceNpc);
        ArgumentNullException.ThrowIfNull(budget);ArgumentNullException.ThrowIfNull(fields);ArgumentNullException.ThrowIfNull(dispatch);
        var node=fields.First(region,RegionReceiverChain.OrdinaryAtC8);
        while(node is not null&&budget.Remaining>0)
        {
            var player=fields.ResolvePlayer(fields.ReadIndexAt18(node));
            var npc=fields.ResolvePlayerNpcAt178(player);
            if((fields.ReadPlayerLinkAt2FC(player)>=0&&!fields.PlayerHasFlag4(player))||ReferenceEquals(npc,sourceNpc))
                dispatch.ModifyAndSendOrdinary(player,npc,sourceNpc);
            budget.Remaining=unchecked(budget.Remaining-1);
            node=fields.Next(node);
        }
        node=fields.First(region,RegionReceiverChain.AuxiliaryAtF8);
        while(node is not null&&budget.Remaining>0)
        {
            var auxiliary=fields.ResolveAuxiliary(fields.ReadIndexAt18(node));
            if(fields.ReadAuxiliaryLinkAt150(auxiliary)>=0&&fields.ReadAuxiliaryEnabledAt198(auxiliary)!=0)
                dispatch.SendAuxiliary(auxiliary);
            budget.Remaining=unchecked(budget.Remaining-1);
            node=fields.Next(node);
        }
    }

    //6ced99..6cee0f Player stage ONLY. Caller must place this after the actual
    //NPC/object/missile stages, not once per NPC. time(NULL) is captured once,
    //even for an empty chain; each next node is captured before resolving/update.
    public static void VisitPlayerStage(object region,IRegionReceiverFields fields,
        Func<long> timeSeconds,Action<object,long> updateAt4DC0C2)
    {
        ArgumentNullException.ThrowIfNull(region);ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(timeSeconds);ArgumentNullException.ThrowIfNull(updateAt4DC0C2);
        long time=timeSeconds();
        var node=fields.First(region,RegionReceiverChain.OrdinaryAtC8);
        while(node is not null)
        {
            var next=fields.Next(node);
            var player=fields.ResolvePlayer(fields.ReadIndexAt18(node));
            updateAt4DC0C2(player,time);
            node=next;
        }
    }
}
