using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private OriginalTargetSelection? _mobileCombatTargetMarker;
    internal void ClearMobileCombatTarget()
    {
        if (_mobileCombatTargetMarker is { } marker && GodotObject.IsInstanceValid(marker)) marker.Clear();
    }
    internal void SyncMobileCombatTarget(New_OrdinaryRenderScope scope, New_OrdinaryObject entry, object selection)
    {
        if (!HeroReady || ordinaryObjects is null || !ReferenceEquals(ordinaryObjects.Scope, scope) ||
            ordinaryObjects.CurrentCombatActor(entry, entry.CreationIdentity) is not { Dead: false } actor ||
            entry.Snapshot().Body.Unit.IsDead)
        { ClearMobileCombatTarget(); return; }
        if (_mobileCombatTargetMarker is null || !GodotObject.IsInstanceValid(_mobileCombatTargetMarker) ||
            _mobileCombatTargetMarker.IsQueuedForDeletion())
        {
            _mobileCombatTargetMarker = new OriginalTargetSelection { Name = "MobileCombatTarget_sfx_ty1003" };
            ordinaryObjects.AddChild(_mobileCombatTargetMarker);
        }
        _mobileCombatTargetMarker.BindLocal(selection, actor);
    }
}
