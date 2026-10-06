namespace Jianxia2.BusinessHost.WantedQuest;

// Exact distinct MapID values of the pinned 329-row killer_pos.txt (blob9209288c...).
// Membership here is a persistence domain, not movement permission or resource readiness.
internal static class WantedLifecycleWorlds
{
    internal static readonly IReadOnlySet<int> Default = new HashSet<int> { 100, 713, 718, 723 };
    internal static readonly IReadOnlySet<int> Source = new HashSet<int>
    { 103,104,106,107,151,204,207,208,209,217,218,302,303,305,309,310,311,312,600,601,602,604 };
    internal static readonly IReadOnlySet<int> All = Default.Concat(Source).ToHashSet();
    internal static int[] Resolve(string lifecycleDataRoot)
    {
        int[] ids = WantedLifecycleSource.LoadCatalog(Path.Combine(lifecycleDataRoot,"LifecycleSources"))
            .Positions.Select(p=>p.MapId).Distinct().Order().ToArray();
        if(!ids.ToHashSet().SetEquals(Source))throw new InvalidDataException("wanted_world_source_domain_mismatch");
        return ids;
    }
}
