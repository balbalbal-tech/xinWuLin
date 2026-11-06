using System.Globalization;

namespace Jianxia2.Client.UI;

// NEW read-only configuration search, not the original curated NPC table or an
// action capability. Returned rows retain the exact supplied catalog identities.
public enum WorldMapEntityKind { All=0, SourceNpc=1, Monster=2, Other=3 }

public static class WorldMapEntitySearch
{
    public static IReadOnlyList<WorldMapCatalogNpc> Find(WorldMapCatalog catalog,uint mapId,string? text)
        => Find(catalog,mapId,text,WorldMapEntityKind.All);

    // NEW role filter uses validated catalog flags, never names or service rights.
    public static IReadOnlyList<WorldMapCatalogNpc> Find(WorldMapCatalog catalog,uint mapId,string? text,WorldMapEntityKind kind)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if(kind is not (WorldMapEntityKind.All or WorldMapEntityKind.SourceNpc or WorldMapEntityKind.Monster or WorldMapEntityKind.Other))
            throw new ArgumentOutOfRangeException(nameof(kind));
        string query=text?.Trim()??"";
        bool numericQuery=query.Length>0&&query.All(char.IsAsciiDigit);
        return Array.AsReadOnly(catalog.Npcs.Where(row=>row.MapId==mapId&&
            (kind switch { WorldMapEntityKind.SourceNpc=>row.SourceNpc, WorldMapEntityKind.Monster=>row.Monster,
                WorldMapEntityKind.Other=>!row.SourceNpc&&!row.Monster, _=>true })&&
            (query.Length==0||row.Name.Contains(query,StringComparison.OrdinalIgnoreCase)||
             (numericQuery&&row.SpawnId.ToString(CultureInfo.InvariantCulture).Contains(query,StringComparison.Ordinal)))).ToArray());
    }
}
