using Godot;
namespace Jianxia2.Client.UI;
public partial class ConfiguredWorldMapView
{
    private object? _routeFirstLocationOwner;
    private void RetireRouteFirstLocation()=>_routeFirstLocationOwner=null;

    // Explicit read-only route-to-image bridge. Never carries a PortalSelection or request.
    private void ShowRouteFirstEntry(WorldMapCatalog catalog,uint destination,long generation,Label oldNotice)
    {
        if(!Current(generation)||!ReferenceEquals(catalog,_state.Catalog)||destination!=_state.SelectedMapId)return;
        RetireRouteFirstLocation();
        uint source=_state.CurrentMapId;long owner=_state.OwnerEpoch;
        string description="本次点击时的路线参考（不是通行许可）\n"+
            catalog.DescribePortalRoute(source,destination,_experimentalPortalWalk,_experimentalMapSet,_state.X,_state.Z);
        oldNotice.Text=description;
        if(!_experimentalPortalWalk||!ExperimentalMapAllowed(source)||!ExperimentalMapAllowed(destination))return;
        var route=catalog.PreviewPortalRoute(source,destination,_experimentalMapSet,_state.X,_state.Z);
        if(route is not{Count:>0})return;
        var first=route[0];
        if(first.SourceMapId!=source||!first.Available||!catalog.Portals.Any(p=>ReferenceEquals(p,first)))return;
        if(!WorldMapPortalPreview.TryLocate(catalog,source,first,OriginalWorldMapLocalMap.Resolve(source),
            1,1,1,1,_experimentalMapSet,out _))
        {oldNotice.Text+="\n首段入口底图校准或坐标不可定位；没有移动或传送。";return;}
        string returnQuery=_npcSearch?.Text??_npcQuery;
        var returnKind=_npcKind;int returnPage=returnQuery==_npcQuery?_npcPage:0;
        Select(source);
        long next=_state.ViewGeneration;
        if(!Current(next)||!_detail||_state.SelectedMapId!=source||_content is null)return;
        var notice=Ui.Wrap(description+"\n仅查看首段入口底图，不走近或传送。",14,Ui.Muted);
        notice.Name="WorldMapRouteFirstNotice";_content.AddChild(notice);_content.MoveChild(notice,0);
        AddRouteDestinationReturn(catalog,destination,source,owner,next,returnQuery,returnKind,returnPage);
        var scroll=_detailImageScroll;var marker=_detailEntityPreview;var projection=_detailImageMap;var size=_detailImageSize;
        if(scroll is null||marker is null||projection is null)
        {notice.Text+="\n当前资源缺少底图；未定位。";return;}
        var locationOwner=new object();_routeFirstLocationOwner=locationOwner;
        Callable.From(()=>
        {
            if(!ReferenceEquals(locationOwner,_routeFirstLocationOwner)||!Current(next)||!ReferenceEquals(catalog,_state.Catalog)||_state.CurrentMapId!=source||_state.OwnerEpoch!=owner||
                _state.SelectedMapId!=source||!_experimentalPortalWalk||!ExperimentalMapAllowed(source)||!ExperimentalMapAllowed(destination)||
                !ReferenceEquals(scroll,_detailImageScroll)||!ReferenceEquals(marker,_detailEntityPreview)||
                !GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree()||!GodotObject.IsInstanceValid(marker)||!marker.IsInsideTree())return;
            _routeFirstLocationOwner=null;
            if(!WorldMapPortalPreview.TryLocate(catalog,source,first,projection,size.X,size.Y,
                scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,_experimentalMapSet,out var target))
            {notice.Text+="\n布局或入口不可定位；没有移动或传送。";return;}
            scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;
            marker.Position=new Vector2((float)target.X,(float)target.Y)-marker.Size/2;marker.Visible=true;
            _detailEntityPointRatio=new((float)(target.X/size.X),(float)(target.Y/size.Y));
            notice.Text+=$"\n只读首段：{first.Name} [{first.SpawnId}] · X {Number(first.X)} / Z {Number(first.Z)}。不表示已到达或已获准。";
            for(Node? parent=scroll.GetParent();parent is not null;parent=parent.GetParent())
                if(parent is ScrollContainer outer)outer.EnsureControlVisible(scroll);
        }).CallDeferred();
    }
}
