using System.Globalization;

namespace Jianxia2.Client.UI;

// NEW read-only configuration search, not the original curated NPC table or an
// action capability. Returned rows retain the exact supplied catalog identities.
public static class WorldMapEntitySearch
{
    public static IReadOnlyList<WorldMapCatalogNpc> Find(WorldMapCatalog catalog,uint mapId,string? text)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        string query=text?.Trim()??"";
        bool numericQuery=query.Length>0&&query.All(char.IsAsciiDigit);
        return Array.AsReadOnly(catalog.Npcs.Where(row=>row.MapId==mapId&&
            (query.Length==0||row.Name.Contains(query,StringComparison.OrdinalIgnoreCase)||
             (numericQuery&&row.SpawnId.ToString(CultureInfo.InvariantCulture).Contains(query,StringComparison.Ordinal)))).ToArray());
    }
}
