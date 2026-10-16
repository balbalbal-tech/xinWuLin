using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private OriginalTargetSelection? _mobileNpcSelectionMarker;
    internal void ClearMobileNpcVisualSelection()
    {
        if (_mobileNpcSelectionMarker is { } marker && GodotObject.IsInstanceValid(marker)) marker.Clear();
    }
    internal void SyncMobileNpcVisualSelection(New_OrdinaryRenderScope scope, New_OrdinaryObject entry, object identity)
    {
        if (ordinaryObjects is null || !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(entry) ||
            ordinaryObjects.Actor(entry.Guid) is not { } actor || !GodotObject.IsInstanceValid(actor) || actor.Dead)
        { ClearMobileNpcVisualSelection(); return; }
        if (_mobileNpcSelectionMarker is null || !GodotObject.IsInstanceValid(_mobileNpcSelectionMarker) || _mobileNpcSelectionMarker.IsQueuedForDeletion())
        {
            _mobileNpcSelectionMarker = new OriginalTargetSelection { Name = "MobileChosenTarget_sfx_ty1003" };
            ordinaryObjects.AddChild(_mobileNpcSelectionMarker);
        }
        _mobileNpcSelectionMarker.BindLocal(identity, actor);
    }
}
