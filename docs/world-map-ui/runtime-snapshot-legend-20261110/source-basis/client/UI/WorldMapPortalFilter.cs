using System.Globalization;
namespace Jianxia2.Client.UI;

// NEW directory filter only; does not rank, authorize or request travel.
public static class WorldMapPortalFilter
{
    public static bool Matches(WorldMapCatalog catalog,WorldMapCatalogPortal portal,string? query)
    {
        string text=query?.Trim()??"";
        if(text.Length==0)return true;
        string name=catalog.Find(portal.TargetMapId)?.Name??"";
        return name.Contains(text,StringComparison.OrdinalIgnoreCase)||
            text.All(char.IsAsciiDigit)&&portal.TargetMapId.ToString(CultureInfo.InvariantCulture).Contains(text,StringComparison.Ordinal);
    }
}
