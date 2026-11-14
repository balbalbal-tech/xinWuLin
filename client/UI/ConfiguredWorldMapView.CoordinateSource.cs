using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    private bool CoordinateSourceControlLive(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&
        c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
    private void AddPortalCoordinateFill(Container row,WorldMapCatalog catalog,WorldMapCatalogPortal portal,long generation)
    {
        uint currentMap=_state.CurrentMapId;long owner=_state.OwnerEpoch;
        var fill=new Button{Name="WorldMapFillPortalCoordinate_"+portal.SpawnId,Text="填入只读坐标",Disabled=_coordinateInspectFill is null};
        fill.TooltipText="仅填入所查看地图的静态入口坐标草稿；不定位、不移动或传送。";
        fill.Pressed+=()=>
        {
            if(!Current(generation)||!_detail||!ReferenceEquals(catalog,_state.Catalog)||_state.SelectedMapId!=portal.SourceMapId||
                _state.CurrentMapId!=currentMap||_state.OwnerEpoch!=owner||!CoordinateSourceControlLive(row)||
                !CoordinateSourceControlLive(fill)||fill.Disabled||!ReferenceEquals(fill.GetParent(),row))return;
            fill.Text=_coordinateInspectFill?.Invoke(null,portal)==true?"已填只读草稿":"此静态坐标无法填入";
        };row.AddChild(fill);
    }
    private void AddEntityCoordinateFill(Container rows,WorldMapCatalog catalog,WorldMapCatalogNpc[] entries,long generation,Func<bool> currentRows)
    {
        uint selected=_state.SelectedMapId,currentMap=_state.CurrentMapId;long owner=_state.OwnerEpoch;
        var bar=new HFlowContainer();rows.AddChild(bar);
        var choose=new OptionButton{Name="WorldMapChooseCoordinateSource",FitToLongestItem=false,ClipText=true,SizeFlagsHorizontal=SizeFlags.ExpandFill};
        choose.AddItem("选择本页静态坐标（不定位）");choose.SetItemDisabled(0,true);
        foreach(var entry in entries)choose.AddItem($"{entry.Name} [{entry.SpawnId}] · 静态目录");
        choose.Select(0);bar.AddChild(choose);
        var fill=new Button{Name="WorldMapFillEntityCoordinate",Text="填入只读坐标",Disabled=entries.Length==0||_coordinateInspectFill is null};bar.AddChild(fill);
        fill.TooltipText="独立只读选择器；仅填入查看地图的目录坐标草稿，不触发NPC靠近或定位。";
        fill.Pressed+=()=>
        {
            if(!Current(generation)||!currentRows()||!_detail||!ReferenceEquals(catalog,_state.Catalog)||
                _state.SelectedMapId!=selected||_state.CurrentMapId!=currentMap||_state.OwnerEpoch!=owner||
                !CoordinateSourceControlLive(rows)||!CoordinateSourceControlLive(bar)||!CoordinateSourceControlLive(choose)||
                !CoordinateSourceControlLive(fill)||fill.Disabled||!ReferenceEquals(choose.GetParent(),bar)||!ReferenceEquals(fill.GetParent(),bar))return;
            int index=choose.Selected-1;if(index<0||index>=entries.Length){fill.Text="请先选本页静态配置";return;}
            var entry=entries[index];if(entry.MapId!=selected)return;
            fill.Text=_coordinateInspectFill?.Invoke(entry,null)==true?"已填只读草稿":"此静态坐标无法填入";
        };
    }
}
