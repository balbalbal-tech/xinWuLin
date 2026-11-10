namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private string DescribeEntityPointPreview(WorldMapCatalogNpc point)
    {
        string text=$"NEW 配置点：{point.Name} [{point.SpawnId}] · X {Number(point.X)} / Z {Number(point.Z)}。仅滚图高亮，不表示活体位置或目标锁定。";
        if(WorldMapEntityDistance.TryMeasure(_state.CurrentMapId,_state.X,_state.Z,_detailImageMap,point,out double distance))
            text+=$"\n本次定位时直线参考 ≈ {Number(distance)} 坐标单位（本机呈现位置 → 静态配置点；非寻路距离或到达判定）。";
        return text;
    }
}
