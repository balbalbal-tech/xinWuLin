namespace Jianxia2.SourceComponents;
// NEW boundary reporting, not a native return value (6cf0d2 returns void).
public enum NpcRegionRemovalBoundary { Completed, ActivityDiagnosticRequired }
public sealed partial class NpcRegionRegistration
{
    public NpcRegionRemovalBoundary RemoveReached6cf0d2(int region,int index)
    {
        if(index<=0||index>=limit)return NpcRegionRemovalBoundary.Completed;
        if(!slots.TryGetValue(index,out var npc))throw new NotSupportedException("NEW safe domain excludes native null pool dereference.");
        Region target=regions[region];
        if(npc.Count>0)
        {
            npc.Node.Recovered_UnlinkAt4f2344();
            npc.Count=unchecked(npc.Count-1); // AFTER unlink, not an atomic prevalidated whole teardown.
        }
        if(npc.Activity!=0&&!target.Activity.ApplyRemoveAt5d6e60())
            return NpcRegionRemovalBoundary.ActivityDiagnosticRequired;
        return NpcRegionRemovalBoundary.Completed;
    }
}
