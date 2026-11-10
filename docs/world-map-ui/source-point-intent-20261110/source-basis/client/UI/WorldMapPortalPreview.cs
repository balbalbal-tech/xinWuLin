namespace Jianxia2.Client.UI;

// NEW read-only static entrance location. Never grants travel or walk admission.
public static class WorldMapPortalPreview
{
    public static bool TryLocate(WorldMapCatalog? catalog,uint selectedMapId,WorldMapCatalogPortal? row,
        OriginalWorldMapLocalMap? map,double canvasWidth,double canvasHeight,double pageWidth,double pageHeight,
        IReadOnlyCollection<uint>? allowedMaps,out WorldMapLocalEntityTarget target)
    {
        target=default;
        if(catalog is null||row is null||map is null||row.SourceMapId!=selectedMapId||map.MapId!=selectedMapId||
            allowedMaps is not null&&!allowedMaps.Contains(selectedMapId)||
            !catalog.Portals.Any(value=>ReferenceEquals(value,row))||
            !WorldMapLocalZoom.TryCenter(map,row.X,row.Z,canvasWidth,canvasHeight,pageWidth,pageHeight,out var scroll))return false;
        double x=(row.X-map.MinX)/(map.MaxX-map.MinX)*canvasWidth;
        double y=(1-(row.Z-map.MinZ)/(map.MaxZ-map.MinZ))*canvasHeight;
        target=new(x,y,scroll.Horizontal,scroll.Vertical);return true;
    }
}
