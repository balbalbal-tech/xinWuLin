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
        var stateFilter=new OptionButton{Name="WorldMapPortalDirectoryState",FocusMode=FocusModeEnum.All};
        stateFilter.AddItem("全部目录状态",0);stateFilter.AddItem("目录标为可用",1);
        stateFilter.AddItem("目录标为受限",2);stateFilter.AddItem("目录尚未确认",3);
        stateFilter.TooltipText="NEW：只按本次目录快照标记筛选；不表示当前可以传送，不新增查询。重建列表后恢复全部状态。";
        controls.AddChild(stateFilter);
        long owner=_state.OwnerEpoch;uint currentMap=_state.CurrentMapId,selectedMap=_state.SelectedMapId;
        var count=Ui.Label("",14,Ui.Muted);count.Name="WorldMapPortalFilterCount";
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
        bool CurrentFilter()=>Current(generation)&&_detail&&ReferenceEquals(catalog,_state.Catalog)&&
            owner==_state.OwnerEpoch&&currentMap==_state.CurrentMapId&&selectedMap==_state.SelectedMapId&&
            Live(controls)&&Live(input)&&Live(stateFilter)&&Live(scroll);
        // Same presentation defaults as Ui.Button; assign before binding the Refresh closure.
        var reset=new Button{Text="清空",CustomMinimumSize=new(0,46),MouseDefaultCursorShape=Control.CursorShape.PointingHand};
        reset.Name="WorldMapPortalFilterReset";
        reset.Pressed+=()=>
        {
            if(!CurrentFilter()||!Live(reset)||reset.Disabled)return;
            bool restoreSearchFocus=reset.HasFocus();
            input.Text="";
            if(!CurrentFilter()||!Live(reset))return;
            stateFilter.Select(0);
            if(!CurrentFilter()||!Live(reset))return;
            Refresh();
            if(!restoreSearchFocus||!CurrentFilter()||!Live(reset)||!reset.Disabled||
                input.Text.Length!=0||stateFilter.GetSelectedId()!=0)return;
            // The focused clear button disables itself. Preserve focus claimed by another control.
            Control? focused=GetViewport().GuiGetFocusOwner();
            if(focused is null||ReferenceEquals(focused,reset))input.GrabFocus();
        };
        controls.AddChild(reset);controls.AddChild(count);
        void Refresh()
        {
            if(!CurrentFilter())return;
            int shown=0;
            foreach(var (row,portal) in rows)
            {
                bool match=WorldMapPortalFilter.Matches(catalog,portal,input.Text)&&WorldMapPortalDirectoryStateFilter.Matches(portal,(WorldMapPortalDirectoryState)stateFilter.GetSelectedId());
                row.Visible=match;if(match)shown++;
            }
            scroll.ScrollVertical=0;
            count.Text=shown==0?$"无匹配目录入口（共 {rows.Count} 条连接）":$"显示 {shown}/{rows.Count} 条连接";
            reset.Disabled=input.Text.Length==0&&stateFilter.GetSelectedId()==0;
        }
        input.TextChanged+=_=>Refresh();stateFilter.ItemSelected+=_=>Refresh();Refresh();
    }
}
