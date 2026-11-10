namespace Jianxia2.Client.UI;

// NEW default configuration search plus explicitly bounded source-curated presentation, never an
// action capability. Returned rows retain the exact supplied catalog identities.
public enum WorldMapEntityKind { All=0, SourceNpc=1, Monster=2, Other=3, Curated=4 }

public static class WorldMapEntitySearch
{
    public static IReadOnlyList<WorldMapCatalogNpc> Find(WorldMapCatalog catalog,uint mapId,string? text)
        => Find(catalog,mapId,text,WorldMapEntityKind.All);

    // NEW role filter uses validated catalog flags, never names or service rights.
    public static IReadOnlyList<WorldMapCatalogNpc> Find(WorldMapCatalog catalog,uint mapId,string? text,WorldMapEntityKind kind)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if(kind is not (WorldMapEntityKind.All or WorldMapEntityKind.SourceNpc or WorldMapEntityKind.Monster or WorldMapEntityKind.Other or WorldMapEntityKind.Curated))
            throw new ArgumentOutOfRangeException(nameof(kind));
        if(kind==WorldMapEntityKind.Curated)return WorldMapCuratedNpc.Find(catalog,mapId,text);
        string query=text?.Trim()??"";
        return Array.AsReadOnly(catalog.Npcs.Where(row=>row.MapId==mapId&&
            (kind switch { WorldMapEntityKind.SourceNpc=>row.SourceNpc, WorldMapEntityKind.Monster=>row.Monster,
                WorldMapEntityKind.Other=>!row.SourceNpc&&!row.Monster, _=>true })&&
            WorldMapEntityQuery.Matches(row,query)).ToArray());
    }
}
