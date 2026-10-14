using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.Server.GS.PlayerCallbackBinding;

public interface IExternal_PlayerBindingMemory:IExternal_PlayerCallbackMemory
{
    void Write64(ulong address,ulong value);
}
/// Exact small member operations; caller supplies actually reached lifecycle events.
/// Not full Player construction/reset, Unselect, cleanup, scheduling or permission.
/// Shared live storage; mandatory provider failure propagates with committed prefix.
public static class Recovered_PlayerCallbackBinding
{
    public static void InitializeAt51eba8(ulong member,IExternal_PlayerBindingMemory memory)
    {
        ArgumentNullException.ThrowIfNull(memory);
        memory.Write32(checked(member+0x40008),0);
        memory.Write64(checked(member+0x40010),0);
    }
    public static void StoreOwnerAt51ed0e(ulong member,ulong suppliedOwner,IExternal_PlayerBindingMemory memory)
    {
        ArgumentNullException.ThrowIfNull(memory);
        memory.Write64(checked(member+0x40010),suppliedOwner);
    }
    public static void BindAt51ebd0(ulong member,ulong suppliedOwner,IExternal_PlayerBindingMemory memory)
    {
        ArgumentNullException.ThrowIfNull(memory);
        StoreOwnerAt51ed0e(member,suppliedOwner,memory);
        ulong global=memory.Read64(Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot);
        uint frame=memory.Read32(checked(global+0x1c));
        memory.Write32(checked(member+0x40008),frame);
    }
}
/// NEW fixed-cohort projection of reached queue construction events. Caller serialized.
/// Uses recovered dual-sentinel list and KNode base topology, not full KIndexNode bytes
/// or Player construction. This owner never binds M or resets counter/checker storage.
/// Seal fixes address/object membership; live lists remain the same shared objects.
/// No detach-on-Unselect, disposal/drain, persistence completion or implicit reuse.
public sealed class New_PlayerCallbackQueueLifetime
{
    private readonly Dictionary<ulong,Recovered_KNode> nodes=new();
    private readonly Dictionary<ulong,Recovered_DualSentinelList> lists=new();
    private readonly HashSet<ulong> players=new();
    // NEW conservative projected extents, not native sizeof claims. Cover all
    // addresses used by this finite Player/callback profile through counter8731c.
    private const ulong PlayerProjectedExtent=0x87320,GlobalProjectedExtent=0x130a68;
    private readonly List<(ulong Start,ulong End)> ranges=new();
    private bool globalConstructed;
    private New_PlayerQueueObjects? mapping;
    public void ConstructGlobalQueueAt4bf2f8(ulong global,int maximumNodes)
    {
        Mutable();if(globalConstructed||global==0)throw new InvalidOperationException("NEW one nonzero global construction event required.");
        var range=RequireDisjoint(global,GlobalProjectedExtent);
        ulong address=checked(global+0x130a38);RequireUnused(address);
        var list=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(maximumNodes);
        lists.Add(address,list);ranges.Add(range);globalConstructed=true;
    }
    public void ConstructPlayerQueueProjection(ulong player,int maximumNodes)
    {
        Mutable();if(player==0||players.Contains(player))throw new InvalidOperationException("NEW unique nonzero Player construction projection required.");
        var range=RequireDisjoint(player,PlayerProjectedExtent);
        ulong listAddress=checked(player+0x5f70),nodeAddress=checked(player+0x5fa0);
        RequireUnused(listAddress);RequireUnused(nodeAddress);
        // 4d91a6 list construction precedes 4d91b8's node construction. Only
        // the shared base-node topology is projected; indexed payload is not used.
        var list=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(maximumNodes);
        var node=Recovered_KNode.Recovered_ConstructAt4b9cc6();
        lists.Add(listAddress,list);nodes.Add(nodeAddress,node);players.Add(player);ranges.Add(range);
    }
    public New_PlayerQueueObjects Seal()
    {
        if(mapping is not null)return mapping;
        if(!globalConstructed)throw new InvalidOperationException("NEW global queue construction unavailable.");
        return mapping=new New_PlayerQueueObjects(nodes,lists);
    }
    private (ulong Start,ulong End) RequireDisjoint(ulong start,ulong length)
    {
        ulong end=checked(start+length);
        if(ranges.Any(r=>start<r.End&&r.Start<end))throw new InvalidOperationException("NEW projected address ranges overlap.");
        return(start,end);
    }
    private void Mutable(){if(mapping is not null)throw new InvalidOperationException("NEW fixed cohort already sealed.");}
    private void RequireUnused(ulong address)
    {if(nodes.ContainsKey(address)||lists.ContainsKey(address))throw new InvalidOperationException("NEW opaque base address collision.");}
}
