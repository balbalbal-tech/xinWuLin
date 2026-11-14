using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    private void BuildBrowseHistory(Container parent,long generation,WorldMapCatalog catalog)
    {
        var row=new HFlowContainer{Name="WorldMapBrowseHistory"};parent.AddChild(row);
        uint currentMap=_state.CurrentMapId;long owner=_state.OwnerEpoch;
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
        void Add(int step,string text)
        {
            uint? expected=_state.BrowseHistoryTarget(step);
            var button=new Button{Name=step<0?"WorldMapBrowseBack":"WorldMapBrowseForward",Text=text,
                Disabled=expected is not uint id||!ExperimentalMapAllowed(id)};row.AddChild(button);
            button.TooltipText="NEW：仅浏览本窗口记录的地图；不恢复筛选、视野或操作权限，不移动或传送。";
            button.Pressed+=()=>
            {
                if(!Current(generation)||!ReferenceEquals(catalog,_state.Catalog)||_state.CurrentMapId!=currentMap||
                    _state.OwnerEpoch!=owner||expected is not uint target||_state.BrowseHistoryTarget(step)!=target||
                    !ExperimentalMapAllowed(target)||!Live(parent)||!Live(row)||!Live(button)||button.Disabled||
                    !ReferenceEquals(row.GetParent(),parent)||!ReferenceEquals(button.GetParent(),row))return;
                if(!_state.MoveBrowseHistory(step))return;
                // Do not invoke route/bookmark restorers or retain a previous viewport.
                RetireRouteFirstLocation();ResetNpcMarkerLayer();_portalDetailOrigin=null;_portalNearOrigin=null;
                _detail=true;_npcPage=0;_localZoomStep=0;_npcQuery="";_npcKind=WorldMapEntityKind.All;
                BuildWindow();
            };
        }
        Add(-1,"← 后退（浏览）");Add(1,"前进（浏览） →");
    }
}
