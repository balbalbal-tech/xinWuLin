namespace Jianxia2.Client.UI;

// NEW display input only. This is neither a travel request nor an admission capability.
public readonly record struct WorldMapPortalIntentSnapshot(
    WorldMapCatalog Catalog, uint SourceMapId, long OwnerEpoch, string Key, bool Processing);

public static class WorldMapPortalIntentFeedback
{
    public static string Read(WorldMapWindowState view, WorldMapPortalIntentSnapshot? snapshot)
    {
        if (!view.IsOpen || snapshot is not { } intent || intent.OwnerEpoch <= 0 ||
            intent.SourceMapId == 0 || intent.SourceMapId != view.CurrentMapId ||
            intent.OwnerEpoch != view.OwnerEpoch || !ReferenceEquals(intent.Catalog, view.Catalog) ||
            string.IsNullOrWhiteSpace(intent.Key)) return "";
        var portal = intent.Catalog.Portals.FirstOrDefault(p =>
            p.SourceMapId == intent.SourceMapId && p.Key == intent.Key);
        if (portal is null || intent.Catalog.Find(portal.TargetMapId) is not { } target) return "";
        // Available is intentionally not an action gate here. Displaying a retained
        // intent neither changes its lifetime nor permits walking or travelling.
        return $"NEW 当前传送意图：{portal.Name} → {target.Name}；" +
            (intent.Processing ? "处理中，等待服务器切图" : "本地目标，尚未切图");
    }
}
