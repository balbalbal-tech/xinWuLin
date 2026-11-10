using System.Globalization;
namespace Jianxia2.Client.UI;

// NEW convenience only. This prepares editable text, never a movement request.
public static class WorldMapCoordinateDraft
{
    public static bool TryCurrent(uint currentMapId,double? x,double? z,OriginalWorldMapLocalMap? map,out string xText,out string zText)
    {
        xText=zText="";
        if(map is null||currentMapId==0||map.MapId!=currentMapId||
            !double.IsFinite(map.MinX)||!double.IsFinite(map.MaxX)||map.MinX>=map.MaxX||
            !double.IsFinite(map.MinZ)||!double.IsFinite(map.MaxZ)||map.MinZ>=map.MaxZ||
            x is not double px||z is not double pz||!double.IsFinite(px)||!double.IsFinite(pz)||
            Math.Abs(px)>100000||Math.Abs(pz)>100000||
            px<map.MinX||px>map.MaxX||pz<map.MinZ||pz>map.MaxZ)return false;
        // Round-trip formatting keeps positions on an original-map edge inside its bounds.
        xText=px.ToString("R",CultureInfo.InvariantCulture);
        zText=pz.ToString("R",CultureInfo.InvariantCulture);
        return true;
    }
}
