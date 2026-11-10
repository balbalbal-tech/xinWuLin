namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private const string EntitySourceLegend="来源点图例：怪物＝来源出生点；NPC/其他＝来源配置点。来源点不表示实体运行时位置或生死状态；追击、死亡或重生不会更新这些来源点。选中本图普通怪物时，已核验快照如有将另列。玩家标记另为本机移动呈现。";
    private static string EntitySourcePointLabel(WorldMapCatalogNpc point)=>point.Monster?"来源出生点":"来源配置点";
    private string DescribeEntityPointPreview(WorldMapCatalogNpc point)
    {
        string text=$"NEW {EntitySourcePointLabel(point)}：{point.Name} [{point.SpawnId}] · X {Number(point.X)} / Z {Number(point.Z)}。仅滚图高亮，来源点不表示实体运行时位置或生死状态，不表示活体位置或目标锁定。";
        if(WorldMapEntityDistance.TryMeasure(_state.CurrentMapId,_state.X,_state.Z,_detailImageMap,point,out double distance))
            text+=$"\n本次定位时直线参考 ≈ {Number(distance)} 坐标单位（本机呈现位置 → 静态配置点；非寻路距离或到达判定）。";
        return text;
    }
}
