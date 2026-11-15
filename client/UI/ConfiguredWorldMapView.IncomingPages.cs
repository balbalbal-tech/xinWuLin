using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // NEW presentation only. Page buttons never select a map or emit a request.
    private void AddIncomingPortalPages(WorldMapCatalog catalog,uint selectedMapId,long generation)
    {
        if(_content is not{} content)return;
        var initial=WorldMapIncomingPortals.ReadPage(catalog,selectedMapId,_experimentalPortalWalk,_experimentalMapSet);
        if(initial.Text.Length==0)return;
        long ownerEpoch=_state.OwnerEpoch;
        var panel=new VBoxContainer{Name="WorldMapIncomingPortalsPanel"};content.AddChild(panel);
        var label=Ui.Wrap(initial.Text,14,Ui.Muted);label.Name="WorldMapIncomingPortals";panel.AddChild(label);
        if(initial.PageCount<=1)return;
        var controls=new HFlowContainer{Name="WorldMapIncomingPortalPages"};panel.AddChild(controls);
        var previous=new Button{Name="WorldMapIncomingPrevious",Text="上一页",Disabled=true};
        var next=new Button{Name="WorldMapIncomingNext",Text="下一页",Disabled=false};
        previous.TooltipText=next.TooltipText="NEW：只翻阅进入此图的目录入口参考，不切换地图、不步行、不传送。";
        Button? first=null,last=null;
        if(initial.PageCount>2)
        {
            first=new Button{Name="WorldMapIncomingFirst",Text="首页",Disabled=true};
            last=new Button{Name="WorldMapIncomingLast",Text="末页",Disabled=false};
            first.TooltipText=last.TooltipText=previous.TooltipText;
            controls.AddChild(first);
        }
        controls.AddChild(previous);controls.AddChild(next);
        if(last is not null)controls.AddChild(last);
        int page=initial.PageIndex;
        bool PageButtonLive(Button? button)=>button is null||GodotObject.IsInstanceValid(button)&&
            !button.IsQueuedForDeletion()&&button.IsInsideTree()&&button.IsVisibleInTree()&&
            ReferenceEquals(button.GetParent(),controls);
        bool CurrentPage()=>Current(generation)&&_detail&&ReferenceEquals(catalog,_state.Catalog)&&
            selectedMapId==_state.SelectedMapId&&ownerEpoch==_state.OwnerEpoch&&
            _experimentalPortalWalk&&ExperimentalMapAllowed(selectedMapId)&&ReferenceEquals(content,_content)&&
            GodotObject.IsInstanceValid(content)&&!content.IsQueuedForDeletion()&&content.IsInsideTree()&&IsAncestorOf(content)&&
            GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&panel.IsInsideTree()&&panel.IsVisibleInTree()&&content.IsAncestorOf(panel)&&
            GodotObject.IsInstanceValid(label)&&!label.IsQueuedForDeletion()&&label.IsInsideTree()&&label.IsVisibleInTree()&&panel.IsAncestorOf(label)&&
            GodotObject.IsInstanceValid(controls)&&!controls.IsQueuedForDeletion()&&controls.IsInsideTree()&&panel.IsAncestorOf(controls)&&
            GodotObject.IsInstanceValid(previous)&&!previous.IsQueuedForDeletion()&&previous.IsInsideTree()&&controls.IsAncestorOf(previous)&&
            GodotObject.IsInstanceValid(next)&&!next.IsQueuedForDeletion()&&next.IsInsideTree()&&controls.IsAncestorOf(next)&&
            PageButtonLive(first)&&PageButtonLive(last);
        void Shift(int delta,Button sender)
        {
            if(!CurrentPage()||!GodotObject.IsInstanceValid(sender)||sender.IsQueuedForDeletion()||sender.Disabled||
                !sender.IsInsideTree()||!sender.IsVisibleInTree()||!controls.IsAncestorOf(sender))return;
            var result=WorldMapIncomingPortals.ReadPage(catalog,selectedMapId,_experimentalPortalWalk,_experimentalMapSet,page+delta);
            if(result.Text.Length==0)return;
            bool keepPagingFocus=sender.HasFocus();
            page=result.PageIndex;label.Text=result.Text;
            if(!CurrentPage())return;
            previous.Disabled=page==0;
            if(!CurrentPage())return;
            next.Disabled=page+1>=result.PageCount;
            if(!CurrentPage())return;
            if(first is not null)
            {
                first.Disabled=previous.Disabled;
                if(!CurrentPage())return;
            }
            if(last is not null)
            {
                last.Disabled=next.Disabled;
                if(!CurrentPage())return;
            }
            // Keep keyboard paging reachable at an edge without stealing another control's focus.
            if(keepPagingFocus&&CurrentPage()&&GodotObject.IsInstanceValid(sender)&&
                !sender.IsQueuedForDeletion()&&sender.IsInsideTree()&&sender.Disabled)
            {
                Button reverse=page==0?next:previous;
                Control? focused=GetViewport().GuiGetFocusOwner();
                if((focused is null||ReferenceEquals(focused,sender))&&
                    !reverse.Disabled&&reverse.IsVisibleInTree())reverse.GrabFocus();
            }
        }
        previous.Pressed+=()=>Shift(-1,previous);
        next.Pressed+=()=>Shift(1,next);
        if(first is not null)first.Pressed+=()=>Shift(-page,first);
        if(last is not null)last.Pressed+=()=>Shift(initial.PageCount-1-page,last);
    }
}
