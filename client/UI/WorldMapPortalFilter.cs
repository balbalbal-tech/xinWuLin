using System.Globalization;
namespace Jianxia2.Client.UI;

// NEW directory filter only; does not rank, authorize or request travel.
public static class WorldMapPortalFilter
{
    public static bool Matches(WorldMapCatalog catalog,WorldMapCatalogPortal portal,string? query)
    {
        string text=query?.Trim()??"";
        if(text.Length==0)return true;
        // Share the directory's exact map-ID syntax, including fail-closed invalid prefixes.
        // This matches the destination map, never the entrance/NPC identity.
        if(text.StartsWith('#')||text.StartsWith("地图:",StringComparison.Ordinal)||
            text.StartsWith("地图：",StringComparison.Ordinal)||text.StartsWith("map:",StringComparison.OrdinalIgnoreCase))
            return catalog.Search(text).Any(map=>map.Id==portal.TargetMapId);
        string name=catalog.Find(portal.TargetMapId)?.Name??"";
        return name.Contains(text,StringComparison.OrdinalIgnoreCase)||
            text.All(char.IsAsciiDigit)&&portal.TargetMapId.ToString(CultureInfo.InvariantCulture).Contains(text,StringComparison.Ordinal);
    }
}
