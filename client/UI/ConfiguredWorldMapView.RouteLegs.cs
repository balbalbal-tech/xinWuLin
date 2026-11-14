using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    // NEW bounded route browsing, not a queue of travel commands.
    private void AddRouteLegBrowser(Container parent,WorldMapCatalog catalog,uint destination,long generation)
    {
        uint source=_state.CurrentMapId;long owner=_state.OwnerEpoch;long revision=0;
        var rows=new VBoxContainer{Name="WorldMapRouteLegs"};
        bool Live(Control c)=>GodotObject.IsInstanceValid(c)&&!c.IsQueuedForDeletion()&&c.IsInsideTree()&&c.IsVisibleInTree()&&IsAncestorOf(c);
        bool CurrentList()=>Current(generation)&&_detail&&ReferenceEquals(catalog,_state.Catalog)&&
            _state.SelectedMapId==destination&&_state.CurrentMapId==source&&_state.OwnerEpoch==owner&&
            ReferenceEquals(parent,_content)&&Live(parent)&&Live(rows)&&ExperimentalMapAllowed(destination);
        var show=Ui.Button("分段查看路线（只读）",()=>
        {
            if(!CurrentList())return;
            long version=++revision;Ui.Clear(rows);
            var route=_experimentalPortalWalk?catalog.PreviewPortalRoute(source,destination,_experimentalMapSet,_state.X,_state.Z):null;
            if(route is not{Count:>0}){rows.AddChild(Ui.Wrap("没有首段已可用的路线参考；仍可浏览当前地图与实体目录。",14,Ui.Muted));return;}
            int count=Math.Min(16,route.Count);
            rows.AddChild(Ui.Wrap($"NEW只读路线共{route.Count}段，显示前{count}段。"+(route.Count>count?"后续段未显示；此列表不是可执行行程。":"此列表不执行行走或传送。"),14,Ui.Muted));
            for(int i=0;i<count;i++)
            {
                var leg=route[i];int index=i+1;
                string state=leg.AvailabilityKnown?"目录已观察；仍须届时服务器校验":"未来入口尚未验证";
                var button=Ui.Button($"{index}. {catalog.Find(leg.SourceMapId)?.Name} [{leg.SourceMapId}] → {catalog.Find(leg.TargetMapId)?.Name} [{leg.TargetMapId}]\n{leg.Name} [出生点 {leg.SpawnId}] · {state}",()=>
                {
                    if(!CurrentList()||version!=revision||!catalog.Portals.Any(p=>ReferenceEquals(p,leg))||
                        !ExperimentalMapAllowed(leg.SourceMapId)||!ExperimentalMapAllowed(leg.TargetMapId))return;
                    BrowseRouteLeg(catalog,leg,source,owner,destination);
                });
                button.Name="WorldMapRouteLeg_"+index;
                button.TooltipText="仅查看这段入口的来源地图与静态坐标，不表示到达或具备传送资格。";
                rows.AddChild(button);
            }
        });
        show.Name="WorldMapShowRouteLegs";parent.AddChild(show);parent.AddChild(rows);
    }
    private void BrowseRouteLeg(WorldMapCatalog catalog,WorldMapCatalogPortal leg,uint source,long owner,uint destination)
    {
        Select(leg.SourceMapId);
        long generation=_state.ViewGeneration;
        if(!Current(generation)||!_detail||_state.SelectedMapId!=leg.SourceMapId||!ReferenceEquals(catalog,_state.Catalog)||
            _state.CurrentMapId!=source||_state.OwnerEpoch!=owner||_content is not{} content)return;
        var notice=Ui.Wrap($"NEW只读路线入口：{leg.Name} [{leg.SpawnId}] · 地图{leg.SourceMapId} → {leg.TargetMapId}。仅查看静态目录，不移动或传送。",14,Ui.Muted);
        content.AddChild(notice);content.MoveChild(notice,0);
        // One-view ID-only return; no old route, filtering, viewport or permission is restored.
        var back=new Button{Name="WorldMapRouteLegReturnDestination",Text=$"返回本次路线目的地：{catalog.Find(destination)?.Name} [{destination}]"};
        bool used=false;
        back.Pressed+=()=>
        {
            if(used||!Current(generation)||!_detail||!ReferenceEquals(catalog,_state.Catalog)||
                _state.CurrentMapId!=source||_state.OwnerEpoch!=owner||_state.SelectedMapId!=leg.SourceMapId||
                !ReferenceEquals(content,_content)||!ExperimentalMapAllowed(destination)||catalog.Find(destination) is null||
                !GodotObject.IsInstanceValid(content)||content.IsQueuedForDeletion()||!content.IsInsideTree()||!content.IsVisibleInTree()||!IsAncestorOf(content)||
                !GodotObject.IsInstanceValid(notice)||notice.IsQueuedForDeletion()||!notice.IsInsideTree()||!notice.IsVisibleInTree()||!ReferenceEquals(notice.GetParent(),content)||
                !GodotObject.IsInstanceValid(back)||back.IsQueuedForDeletion()||back.Disabled||!back.IsInsideTree()||!back.IsVisibleInTree()||
                !ReferenceEquals(back.GetParent(),content))return;
            used=true;Select(destination);
        };
        back.TooltipText="NEW：仅按地图ID重新打开原路线目的地；不恢复旧筛选、路线或视野，不移动或传送。关闭或重建后失效。";
        content.AddChild(back);content.MoveChild(back,1);
        var scroll=_detailImageScroll;var marker=_detailEntityPreview;var projection=_detailImageMap;var size=_detailImageSize;
        if(scroll is null||marker is null||projection is null){notice.Text+="\n没有匹配底图；仍可浏览来源地图的连接与实体目录。";return;}
        var token=new object();_routeFirstLocationOwner=token;
        Callable.From(()=>
        {
            if(!ReferenceEquals(token,_routeFirstLocationOwner)||!Current(generation)||!_detail||!ReferenceEquals(catalog,_state.Catalog)||
                _state.CurrentMapId!=source||_state.OwnerEpoch!=owner||_state.SelectedMapId!=leg.SourceMapId||
                !ExperimentalMapAllowed(leg.SourceMapId)||!ExperimentalMapAllowed(leg.TargetMapId)||
                !ReferenceEquals(content,_content)||!ReferenceEquals(scroll,_detailImageScroll)||!ReferenceEquals(marker,_detailEntityPreview)||
                !GodotObject.IsInstanceValid(scroll)||scroll.IsQueuedForDeletion()||!scroll.IsInsideTree()||
                !GodotObject.IsInstanceValid(marker)||marker.IsQueuedForDeletion()||!marker.IsInsideTree())return;
            _routeFirstLocationOwner=null;
            if(!WorldMapPortalPreview.TryLocate(catalog,leg.SourceMapId,leg,projection,size.X,size.Y,
                scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,_experimentalMapSet,out var target))
            {notice.Text+="\n入口坐标或底图布局不可定位；目录浏览仍可用。";return;}
            scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
            marker.Position=new Vector2((float)target.X,(float)target.Y)-marker.Size/2;marker.Visible=true;
            _detailEntityPointRatio=new((float)(target.X/size.X),(float)(target.Y/size.Y));
            notice.Text+=$"\n只读坐标 X {Number(leg.X)} / Z {Number(leg.Z)}；不代表运行时状态。";
            for(Node? ancestor=scroll.GetParent();ancestor is not null;ancestor=ancestor.GetParent())
                if(ancestor is ScrollContainer outer)outer.EnsureControlVisible(scroll);
        }).CallDeferred();
    }
}
