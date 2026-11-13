using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private void AddPortalPreview(Container row,WorldMapCatalogPortal portal,long generation,Label notice)
    {
        var button=Ui.Button("定位入口",()=>
        {
            if(!Current(generation)||!_detail||!GodotObject.IsInstanceValid(row)||!row.IsInsideTree()||!row.IsVisibleInTree())return;
            RetireRouteFirstLocation();
            ClearRuntimeMonsterSelection();
            _detailEntityPointRatio=null;
            if(_detailEntityPreview is{} previous&&GodotObject.IsInstanceValid(previous))previous.Visible=false;
            bool located=false;
            if(_detailImageScroll is{} scroll&&_detailEntityPreview is{} marker&&
                GodotObject.IsInstanceValid(scroll)&&scroll.IsInsideTree()&&
                GodotObject.IsInstanceValid(marker)&&marker.IsInsideTree()&&
                WorldMapPortalPreview.TryLocate(_state.Catalog,_state.SelectedMapId,portal,_detailImageMap,
                    _detailImageSize.X,_detailImageSize.Y,scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,_experimentalMapSet,out var target))
            {
                scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
                marker.Position=new Vector2((float)target.X,(float)target.Y)-marker.Size/2;marker.Visible=true;
                _detailEntityPointRatio=new((float)(target.X/_detailImageSize.X),(float)(target.Y/_detailImageSize.Y));located=true;
            }
            notice.Text=located?$"NEW 静态入口：{portal.Name} [出生点 {portal.SpawnId}] · X {Number(portal.X)} / Z {Number(portal.Z)}。只滚图高亮，不表示实时 NPC 位置、入口可用或已到达。":
                "当前底图、入口配置或布局不可定位；没有移动或传送。";
        });
        button.Name="WorldMapPortalPreview_"+portal.SpawnId;
        button.SizeFlagsVertical=SizeFlags.ShrinkBegin;
        button.Disabled=_detailImageMap is null||_detailImageScroll is null||!ExperimentalMapAllowed(portal.SourceMapId);
        button.TooltipText="NEW：在此图底图定位静态传送入口；未验证或不可用入口也仅供查看。不会走近 NPC、发起传送或改变入口权限。";
        row.AddChild(button);
    }
}
