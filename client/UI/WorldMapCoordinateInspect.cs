using System.Globalization;
namespace Jianxia2.Client.UI;
// NEW text-to-display projection, never a world/entity/movement target.
public static class WorldMapCoordinateInspect
{
    public static bool TryLocate(OriginalWorldMapLocalMap map,string xText,string zText,double width,double height,
        double pageWidth,double pageHeight,out WorldMapLocalEntityTarget target,out string reason)
    {
        target=default;reason="X 请输入有限数字，小数点使用 .。";
        if(!double.TryParse(xText,NumberStyles.Float,CultureInfo.InvariantCulture,out double x)||!double.IsFinite(x))return false;
        reason="Z 请输入有限数字，小数点使用 .。";
        if(!double.TryParse(zText,NumberStyles.Float,CultureInfo.InvariantCulture,out double z)||!double.IsFinite(z))return false;
        if(x<map.MinX||x>map.MaxX)
        {reason=$"X 超出校准范围 {map.MinX.ToString("R",CultureInfo.InvariantCulture)} 至 {map.MaxX.ToString("R",CultureInfo.InvariantCulture)}；不会夹取到边界。";return false;}
        if(z<map.MinZ||z>map.MaxZ)
        {reason=$"Z 超出校准范围 {map.MinZ.ToString("R",CultureInfo.InvariantCulture)} 至 {map.MaxZ.ToString("R",CultureInfo.InvariantCulture)}；不会夹取到边界。";return false;}
        reason="底图校准或布局尚未确认，未定位。";
        if(!WorldMapLocalZoom.TryCenter(map,x,z,width,height,pageWidth,pageHeight,out var scroll))return false;
        double px=(x-map.MinX)/(map.MaxX-map.MinX)*width,py=(1-(z-map.MinZ)/(map.MaxZ-map.MinZ))*height;
        if(!double.IsFinite(px)||!double.IsFinite(py))return false;
        target=new(px,py,scroll.Horizontal,scroll.Vertical);
        reason=$"NEW只读地图 {map.MapId} 坐标：X {x.ToString("R",CultureInfo.InvariantCulture)} / Z {z.ToString("R",CultureInfo.InvariantCulture)}。仅定位底图；不是实体位置，不移动、传送或交互。";return true;
    }
}
