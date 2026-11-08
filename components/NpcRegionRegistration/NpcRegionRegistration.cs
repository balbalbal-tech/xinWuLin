using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.SourceComponents;
// NEW finite, single-threaded observed owner. No native allocation, construction or pool adapter.
public sealed partial class NpcRegionRegistration
{
    private sealed class Region(int capacity,int activity)
    {
        internal readonly Recovered_DualSentinelList Primary=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(capacity);
        internal readonly Recovered_DualSentinelList Secondary=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(capacity);
        internal readonly RegionActivityCounter Activity=new(activity);
    }
    private sealed class Slot(int kind,byte activity)
    {
        internal readonly Recovered_KNode Node=Recovered_KNode.Recovered_ConstructAt4b9cc6();
        internal int Kind=kind,Count;
        internal byte Activity=activity;
    }
    private readonly Dictionary<int,Region> regions=new();
    private readonly Dictionary<int,Slot> slots=new();
    private readonly int limit;
    public NpcRegionRegistration(int observedExclusiveCapacity08)
    {
        if(observedExclusiveCapacity08<1||observedExclusiveCapacity08>65536)throw new ArgumentOutOfRangeException(nameof(observedExclusiveCapacity08));
        limit=observedExclusiveCapacity08;
    }
    public void ObserveRegion(int id,int activity1f80)=>regions.Add(id,new(limit-1,activity1f80));
    public void ObserveDetachedNpc(int index,int kind15c,byte activity1924)
    {
        if(index<=0||index>=limit)throw new ArgumentOutOfRangeException(nameof(index));
        slots.Add(index,new(kind15c,activity1924));
    }
    // Observation update only, NOT the native setter5ce862 and its side effects.
    public void UpdateObservedFields(int index,int kind15c,byte activity1924)
    {slots[index].Kind=kind15c;slots[index].Activity=activity1924;}
    public void RegisterReached6ceffc(int region,int index)
    {
        if(index<=0||index>=limit)return;
        if(!slots.TryGetValue(index,out var npc))throw new NotSupportedException("NEW safe domain excludes native null pool dereference.");
        Region target=regions[region]; // Explicit existing region object is required.
        if(npc.Count==0)
        {
            var list=npc.Kind==4?target.Secondary:target.Primary;
            list.Recovered_AppendAt4d4810(npc.Node);
            npc.Count=unchecked(npc.Count+1); // nodeF0+1C == NPC10C, AFTER append.
        }
        // No Contains/early-return: repeated calls can increment activity without adding a node.
        if(npc.Activity!=0)target.Activity.ApplyAddAt5d6e20();
    }
    public int MembershipCount10c(int index)=>slots[index].Count;
    public int Activity1f80(int region)=>regions[region].Activity.Field1f80;
    public int[] Members(int region,bool secondary)
    {
        var r=regions[region];var nodes=(secondary?r.Secondary:r.Primary).ManagedCopyMembers();
        return nodes.Select(node=>slots.Single(pair=>ReferenceEquals(pair.Value.Node,node)).Key).ToArray();
    }
}
