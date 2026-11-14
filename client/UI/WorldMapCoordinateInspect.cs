using System.Globalization;
namespace Jianxia2.Client.UI;
// NEW text-to-display projection, never a world/entity/movement target.
public static class WorldMapCoordinateInspect
{
    public static bool TryLocate(OriginalWorldMapLocalMap map,string xText,string zText,double width,double height,
        double pageWidth,double pageHeight,out WorldMapLocalEntityTarget target,out string reason)
    {
        target=default;reason="请输入有限的X/Z数字，小数点使用 .。";
        if(!double.TryParse(xText,NumberStyles.Float,CultureInfo.InvariantCulture,out double x)||
            !double.TryParse(zText,NumberStyles.Float,CultureInfo.InvariantCulture,out double z)||!double.IsFinite(x)||!double.IsFinite(z))return false;
        reason="坐标超出这张底图的校准范围；不会夹取到边界。";
        if(x<map.MinX||x>map.MaxX||z<map.MinZ||z>map.MaxZ)return false;
        reason="底图校准或布局尚未确认，未定位。";
        if(!WorldMapLocalZoom.TryCenter(map,x,z,width,height,pageWidth,pageHeight,out var scroll))return false;
        double px=(x-map.MinX)/(map.MaxX-map.MinX)*width,py=(1-(z-map.MinZ)/(map.MaxZ-map.MinZ))*height;
        if(!double.IsFinite(px)||!double.IsFinite(py))return false;
        target=new(px,py,scroll.Horizontal,scroll.Vertical);
        reason=$"NEW只读坐标：X {x.ToString("R",CultureInfo.InvariantCulture)} / Z {z.ToString("R",CultureInfo.InvariantCulture)}。仅定位底图；不是实体位置，不移动、传送或交互。";return true;
    }
}
