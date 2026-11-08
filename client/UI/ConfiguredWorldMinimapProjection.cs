using System.Globalization;

namespace Jianxia2.Client.UI;

// NEW configured-explorer-only coverage. Reuses the original local-map
// calibration/artwork, never a guessed map or a fallback image. The View must
// still find and decode this exact texture before binding its owner.
public sealed record ConfiguredWorldMinimapMap(uint MapId,string Name,double MinX,double MinZ,
    double MaxX,double MaxZ,int Width,int Height,string TexturePath)
{
    public static ConfiguredWorldMinimapMap? Resolve(uint mapId)
    {
        if(OriginalWorldMapLocalMap.Resolve(mapId) is not{} source||
            source.Width<=0||source.Height<=0||source.Width>int.MaxValue/2||source.Height>int.MaxValue/2)return null;
        // Source MiniMapForm doubles auto_map_setting logical dimensions;
        // these are deliberately not the PNG's physical pixel dimensions.
        return new(mapId,source.Name,source.MinX,source.MinZ,source.MaxX,source.MaxZ,
            source.Width*2,source.Height*2,source.TexturePath);
    }
}

public sealed record ConfiguredWorldMinimapProjection(ConfiguredWorldMinimapMap Map,double CropX,double CropY,
    double MarkerX,double MarkerY,string Caption)
{
    public const int ViewWidth=246,ViewHeight=206;
    public static ConfiguredWorldMinimapProjection? Project(uint mapId,double x,double z,bool current)
    {
        if(!current||ConfiguredWorldMinimapMap.Resolve(mapId) is not{} map||
            !double.IsFinite(x)||!double.IsFinite(z)||x<map.MinX||x>map.MaxX||z<map.MinZ||z>map.MaxZ||
            map.Width<ViewWidth||map.Height<ViewHeight)return null;
        double px=(x-map.MinX)/(map.MaxX-map.MinX)*map.Width;
        double py=(1-(z-map.MinZ)/(map.MaxZ-map.MinZ))*map.Height;
        double cx=Math.Clamp(px-ViewWidth/2d,0,map.Width-ViewWidth);
        double cy=Math.Clamp(py-ViewHeight/2d,0,map.Height-ViewHeight);
        string caption=map.Name+"\nX "+Math.Round(x).ToString(CultureInfo.InvariantCulture)+
            " / Z "+Math.Round(z).ToString(CultureInfo.InvariantCulture)+" · 本机呈现";
        return new(map,cx,cy,px-cx,py-cy,caption);
    }
}
