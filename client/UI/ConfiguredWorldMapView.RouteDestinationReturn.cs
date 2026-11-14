using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // NEW one-view read-only round trip. No retained NPC, portal intent, or permission.
    private void AddRouteDestinationReturn(WorldMapCatalog catalog,uint destination,uint source,long owner,
        long generation,string query,WorldMapEntityKind kind,int page)
    {
        if(_content is not{} content)return;
        var button=new Button{Name="WorldMapRouteReturnDestination",Text="返回路线目标与实体筛选",FocusMode=FocusModeEnum.All};
        button.TooltipText="NEW：返回刚才查看的目标地图，恢复实体查询、类型及页码；不走路或传送。关闭、换图、换角色或重建后旧入口失效。";
        bool used=false;
        button.Pressed+=()=>
        {
            if(used||!Current(generation)||!_detail||!ReferenceEquals(catalog,_state.Catalog)||
                source!=_state.CurrentMapId||source!=_state.SelectedMapId||owner!=_state.OwnerEpoch||
                !ReferenceEquals(content,_content)||!ExperimentalMapAllowed(source)||!ExperimentalMapAllowed(destination)||
                catalog.Find(destination) is null||!GodotObject.IsInstanceValid(content)||content.IsQueuedForDeletion()||
                !content.IsInsideTree()||!content.IsVisibleInTree()||!IsAncestorOf(content)||
                !GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||button.Disabled||
                !button.IsInsideTree()||!button.IsVisibleInTree()||!ReferenceEquals(button.GetParent(),content))return;
            used=true;
            if(!_state.Select(destination))return;
            // BuildDetail re-evaluates the immutable catalog and clamps the page.
            RetireRouteFirstLocation();ResetNpcMarkerLayer();_portalDetailOrigin=null;_portalNearOrigin=null;
            _detail=true;_npcQuery=query;_npcKind=kind;_npcPage=Math.Max(0,page);_localZoomStep=0;
            BuildWindow();
        };
        content.AddChild(button);content.MoveChild(button,1);
    }
}
