using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private LineEdit? _portalDestinationSearch;
    private void AddPortalDestinationFilter(WorldMapCatalog catalog,ScrollContainer scroll,
        IReadOnlyList<(Control Row,WorldMapCatalogPortal Portal)> rows,long generation,WorldMapPortalFilterDraft? portalFilterDraft=null)
    {
        if(_content is null||rows.Count==0)return;
        var controls=new HFlowContainer{Name="WorldMapPortalFilterRow"};_content.AddChild(controls);
        _content.MoveChild(controls,scroll.GetIndex());
        var input=Ui.Input("筛选传送目的地名称或编号");input.Name="WorldMapPortalDestinationFilter";input.MaxLength=64;
        // Restore before TextChanged is bound: only the final Refresh below updates rows.
        input.Text=portalFilterDraft?.Restore(_state)??"";
        input.CustomMinimumSize=new(240,0);controls.AddChild(input);
        _portalDestinationSearch=input;
        input.FocusExited+=()=>QueuePendingResize(generation);
        input.TooltipText="NEW：只筛下方传送入口列表；名称或裸编号包含匹配，#25、地图:25、map:25 精确匹配目的地图编号（不是入口/NPC编号）。不会移动、传送或取消已接受的请求；底图标记不变。";
        var count=Ui.Label("",14,Ui.Muted);count.Name="WorldMapPortalFilterCount";
        bool CurrentFilter()=>Current(generation)&&_detail&&GodotObject.IsInstanceValid(controls)&&controls.IsInsideTree();
        // Same presentation defaults as Ui.Button; assign before binding the Refresh closure.
        var reset=new Button{Text="清空",CustomMinimumSize=new(0,46),MouseDefaultCursorShape=Control.CursorShape.PointingHand};
        reset.Name="WorldMapPortalFilterReset";
        reset.Pressed+=()=>{if(CurrentFilter()){input.Text="";Refresh();}};
        controls.AddChild(reset);controls.AddChild(count);
        void Refresh()
        {
            if(!CurrentFilter())return;
            int shown=0;
            foreach(var (row,portal) in rows)
            {
                bool match=WorldMapPortalFilter.Matches(catalog,portal,input.Text);
                row.Visible=match;if(match)shown++;
            }
            scroll.ScrollVertical=0;
            count.Text=shown==0?$"无匹配目的地（共 {rows.Count} 条连接）":$"显示 {shown}/{rows.Count} 条连接";
            reset.Disabled=input.Text.Length==0;
        }
        input.TextChanged+=_=>Refresh();Refresh();
    }
}
