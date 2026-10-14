using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.Server.GS.PlayerPreCheckerCallbacks;

/// Mandatory synchronous live storage. Unknown addresses throw, never synthesize zero.
public interface IExternal_PlayerCallbackMemory
{
    uint Read32(ulong address);
    ulong Read64(ulong address);
    void Write32(ulong address,uint value);
}
/// Exact source pool calls and diagnostic boundary; unavailable mappings throw.
/// ResolvePlayer uses the PLAYER pool and Player index, not an NPC identity.
/// Zero is an actual source null result only. Normal returns are required for later stores.
public interface IExternal_PlayerCallbackBoundaries
{
    ulong ResolvePlayer4d4f3c(ulong pool,int index);
    ulong ResolveNpc4bb42e(ulong pool,int index);
    void LogF6029c(int level,ulong format,ulong playerString,ulong npcString);
}
/// NEW fixed injective mapping of opaque source addresses onto actual persistent
/// recovered list objects. No implicit construction, default list or node copy.
public sealed class New_PlayerQueueObjects
{
    private readonly Dictionary<ulong,Recovered_KNode> nodes=new();
    private readonly Dictionary<ulong,Recovered_DualSentinelList> lists=new();
    public New_PlayerQueueObjects(IEnumerable<KeyValuePair<ulong,Recovered_KNode>> nodes,
        IEnumerable<KeyValuePair<ulong,Recovered_DualSentinelList>> lists)
    {
        ArgumentNullException.ThrowIfNull(nodes);ArgumentNullException.ThrowIfNull(lists);
        var nodeIdentities=new HashSet<Recovered_KNode>();var listIdentities=new HashSet<Recovered_DualSentinelList>();
        foreach(var p in nodes)
        {
            if(p.Key==0||p.Value is null||p.Value.ManagedIsSentinel||!nodeIdentities.Add(p.Value)||!this.nodes.TryAdd(p.Key,p.Value))
                throw new ArgumentException("NEW nonzero unique non-sentinel node mapping required.");
        }
        foreach(var p in lists)
        {
            if(p.Key==0||p.Value is null||!listIdentities.Add(p.Value)||!this.lists.TryAdd(p.Key,p.Value)||this.nodes.ContainsKey(p.Key))
                throw new ArgumentException("NEW nonzero unique list mapping required.");
        }
    }
    public Recovered_KNode Node(ulong address)=>nodes.TryGetValue(address,out var value)?value:throw new InvalidOperationException("Unavailable node mapping.");
    public Recovered_DualSentinelList List(ulong address)=>lists.TryGetValue(address,out var value)?value:throw new InvalidOperationException("Unavailable list mapping.");
}
/// Isolated source wrappers over explicit synchronous boundaries, reusing real list
/// primitives. Caller serialized, stable valid mappings, no reentry/alias mutation.
/// No Host scheduling, database persistence, retry, rollback, socket or HP publication.
/// Checked opaque address arithmetic and object-mapping guards are NEW safety limits.
public sealed class Recovered_PlayerPreCheckerCallbacks
{
    public const ulong GlobalVariableGot=0x1e8e4c8;
    private readonly IExternal_PlayerCallbackMemory memory;
    private readonly IExternal_PlayerCallbackBoundaries boundaries;
    private readonly New_PlayerQueueObjects objects;
    public Recovered_PlayerPreCheckerCallbacks(IExternal_PlayerCallbackMemory memory,
        IExternal_PlayerCallbackBoundaries boundaries,New_PlayerQueueObjects objects)
    {this.memory=memory??throw new ArgumentNullException(nameof(memory));this.boundaries=boundaries??throw new ArgumentNullException(nameof(boundaries));this.objects=objects??throw new ArgumentNullException(nameof(objects));}
    private ulong Global()=>memory.Read64(GlobalVariableGot);
    private uint Frame4d4a8a()=>memory.Read32(checked(Global()+0x1c));
    private ulong Owner(ulong member)=>memory.Read64(checked(member+0x40010));
    private int PlayerIndex4dcef4(ulong owner)=>unchecked((int)memory.Read32(checked(owner+0x0c)));
    private bool Flag4d49b8(ulong owner,uint mask)=>(memory.Read32(checked(owner+0x8720c))&mask)!=0;
    // member is P+47120 at both known Player callsites. Never substitute P for owner.
    public void Run51ec10(ulong member)
    {
        uint now=Frame4d4a8a();uint prior=memory.Read32(checked(member+0x40008));
        if(unchecked(now-prior)<=0x3f48u)return;
        if(Owner(member)==0)return;
        if(unchecked((int)memory.Read32(checked(Owner(member)+0x178)))<=0)return;
        if(PlayerIndex4dcef4(Owner(member))<=0)return;
        if(Flag4d49b8(Owner(member),0x10))return;
        if(Flag4d49b8(Owner(member),0x40))return;
        int index=PlayerIndex4dcef4(Owner(member));
        _=AttemptSaveQueue4cd16a(checked(Global()+0x28),index); // normal return value ignored
        uint fresh=Frame4d4a8a();
        memory.Write32(checked(member+0x40008),fresh);
    }
    // Original this argument is saved but unused. Preserve caller evaluation/order.
    public int AttemptSaveQueue4cd16a(ulong unusedThis,int playerIndex)
    {
        ulong pool=memory.Read64(checked(Global()+0x12a9e0));
        ulong player=boundaries.ResolvePlayer4d4f3c(pool,playerIndex);
        if(player==0)return 0;
        var node=objects.Node(checked(player+0x5fa0));
        if(node.Recovered_BothLinksAt4d47dc()==0)
        {
            objects.List(checked(Global()+0x130a38)).Recovered_AppendAt4d4810(node);return 1;
        }
        ulong npc=ResolvePlayerNpc4e3452(player);
        ulong npcName=npc==0?0x1361c30UL:checked(npc+0xac);
        boundaries.LogF6029c(4,0x1361c32,checked(player+0x380),npcName);return 0;
    }
    private ulong ResolvePlayerNpc4e3452(ulong player)
    {
        if(unchecked((int)memory.Read32(checked(player+0x178)))<=0)return 0;
        int index=unchecked((int)memory.Read32(checked(player+0x178)));
        ulong pool=memory.Read64(checked(Global()+0x12a9e8));
        return boundaries.ResolveNpc4bb42e(pool,index);
    }
    public void Run4e7024(ulong player)
    {
        var node=objects.Node(checked(player+0x5fa0));
        if(node.Recovered_BothLinksAt4d47dc()!=0)
        {
            if(memory.Read32(checked(player+0x5fc4))==0)return;
            node.Recovered_UnlinkAt4f2344();
        }
        memory.Write32(checked(player+0x5fc4),0);
        objects.List(checked(player+0x5f70)).Recovered_AppendAt4d4810(node);
    }
}
