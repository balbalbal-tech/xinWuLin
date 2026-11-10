using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // NEW, window-local read-only bookmark. Never carries a gameplay request or entity reference.
    private sealed record CurrentMapContext(WorldMapCatalog Catalog,uint Map,long Owner,
        string Query,WorldMapEntityKind Kind,int Page,int Zoom,WorldMapLocalScrollTarget? Center);
    private CurrentMapContext? _currentMapContext;
    private void CaptureCurrentMapContext()
    {
        if(!IsOpen||!_detail||_state.SelectedMapId!=_state.CurrentMapId||_state.Catalog is not{} catalog)return;
        WorldMapLocalScrollTarget? center=null;
        if(_detailImageScroll is{} scroll&&GodotObject.IsInstanceValid(scroll)&&scroll.IsInsideTree()&&
            WorldMapLocalZoom.TryViewportCenter(_detailImageSize.X,_detailImageSize.Y,
                scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,scroll.ScrollHorizontal,scroll.ScrollVertical,out var ratio))center=ratio;
        _currentMapContext=new(catalog,_state.CurrentMapId,_state.OwnerEpoch,
            _npcSearch?.Text??_npcQuery,_npcKind,_npcPage,_localZoomStep,center);
    }
    private void ReturnCurrentMapContext()
    {
        if(!IsOpen||!ExperimentalMapAllowed(_state.CurrentMapId))return;
        // Already viewing this map: keep the user's live text and pan, rather than resetting them.
        if(_detail&&_state.SelectedMapId==_state.CurrentMapId)return;
        var saved=_currentMapContext;
        if(saved is null||saved.Map!=_state.CurrentMapId||saved.Owner!=_state.OwnerEpoch||
            !ReferenceEquals(saved.Catalog,_state.Catalog))
        { _currentMapContext=null;Select(_state.CurrentMapId);return; }
        if(!_state.Select(saved.Map))return;
        // Re-evaluate current immutable catalog members; no retained row objects or callbacks.
        var rows=WorldMapEntitySearch.Find(saved.Catalog,saved.Map,saved.Query,saved.Kind);
        int pages=Math.Max(1,(rows.Count+NpcPageSize-1)/NpcPageSize);
        _detail=true;_npcQuery=saved.Query;_npcKind=saved.Kind;_npcPage=Math.Clamp(saved.Page,0,pages-1);_localZoomStep=saved.Zoom;
        BuildWindow();
        if(saved.Center is not{} center||_detailImageScroll is not{} scroll)return;
        long generation=_state.ViewGeneration;var size=_detailImageSize;
        Callable.From(()=>
        {
            if(!Current(generation)||!_detail||_state.SelectedMapId!=saved.Map||
                !ReferenceEquals(saved.Catalog,_state.Catalog)||saved.Owner!=_state.OwnerEpoch||
                !ReferenceEquals(_detailImageScroll,scroll)||!GodotObject.IsInstanceValid(scroll)||!scroll.IsInsideTree())return;
            if(WorldMapLocalZoom.TryRestoreViewportCenter(center,size.X,size.Y,
                scroll.GetHScrollBar().Page,scroll.GetVScrollBar().Page,out var target))
            {scroll.ScrollHorizontal=(int)target.Horizontal;scroll.ScrollVertical=(int)target.Vertical;}
        }).CallDeferred();
    }
}
