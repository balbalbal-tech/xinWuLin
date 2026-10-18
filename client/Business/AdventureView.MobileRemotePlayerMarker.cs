using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private OriginalTargetSelection? _mobileRemotePlayerSelectionMarker;
    internal void ClearMobileRemotePlayerVisualSelection()
    {
        if (_mobileRemotePlayerSelectionMarker is { } marker && GodotObject.IsInstanceValid(marker)) marker.Clear();
    }
    internal void SyncMobileRemotePlayerVisualSelection(New_OrdinaryRenderScope scope, New_OrdinaryObject entry, object selection)
    {
        if (!HeroReady || remotePlayers is null || !ReferenceEquals(remotePlayers.Scope, scope) ||
            !scope.Current(entry) || entry.Guid.TypeId != 11 || entry.Guid == scope.Hero ||
            remotePlayers.CurrentRenderedSelection(entry) is not { Dead: false } actor || entry.Snapshot().Body.Unit.IsDead)
        { ClearMobileRemotePlayerVisualSelection(); return; }
        if (_mobileRemotePlayerSelectionMarker is null || !GodotObject.IsInstanceValid(_mobileRemotePlayerSelectionMarker) ||
            _mobileRemotePlayerSelectionMarker.IsQueuedForDeletion())
        {
            _mobileRemotePlayerSelectionMarker = new OriginalTargetSelection { Name = "MobileRemoteTarget_sfx_ty1003" };
            remotePlayers.AddChild(_mobileRemotePlayerSelectionMarker);
        }
        // Same original root transform/materials as NPC selection. The local
        // selection token retains the exact admitted owner and creation.
        _mobileRemotePlayerSelectionMarker.BindLocal(selection, actor);
    }
}
