using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // The activating row was rebuilt. Continue keyboard navigation at the return link.
    // Focus alone never invokes the button or issues a gameplay request.
    private void FocusPortalReturnAfterBrowse(uint originMap,uint destinationMap)
    {
        if(!_detail||_portalDetailOrigin is not{} origin||origin.Origin!=originMap||
            origin.Destination!=destinationMap||_state.SelectedMapId!=destinationMap||
            _content is not{} content||content.GetNodeOrNull<Button>("WorldMapReturnPortalOrigin") is not{} button)return;
        long generation=_state.ViewGeneration;
        Callable.From(()=>
        {
            if(!Current(generation)||!_detail||_portalDetailOrigin!=origin||
                !ReferenceEquals(_content,content)||_state.SelectedMapId!=destinationMap||
                !ReferenceEquals(_state.Catalog,origin.Catalog)||_state.CurrentMapId!=origin.CurrentMap||_state.OwnerEpoch!=origin.Epoch||
                !GodotObject.IsInstanceValid(content)||content.IsQueuedForDeletion()||!content.IsInsideTree()||!content.IsVisibleInTree()||!IsAncestorOf(content)||
                !GodotObject.IsInstanceValid(button)||button.IsQueuedForDeletion()||button.Disabled||
                !button.IsInsideTree()||!button.IsVisibleInTree()||!ReferenceEquals(button.GetParent(),content))return;
            // A newer keyboard/mouse choice wins over this deferred restoration.
            var focused=GetViewport().GuiGetFocusOwner();
            if(focused is not null&&!ReferenceEquals(focused,button))return;
            button.GrabFocus();
        }).CallDeferred();
    }
}
