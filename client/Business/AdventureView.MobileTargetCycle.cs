using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    // Called only from the existing PhysicsProcess selection path. A candidate
    // must already be a current rendered actor and pass the same picking/ray
    // obstruction gate as a real pointer selection, at a point inside current source mesh bounds.
    internal bool MobileTargetCycleVisible(New_OrdinaryRenderScope scope, New_OrdinaryObject entry)
    {
        if (!HeroReady || _camera is null || ordinaryObjects is null ||
            !ReferenceEquals(ordinaryObjects.Scope, scope) ||
            ordinaryObjects.CurrentCombatActor(entry, entry.CreationIdentity) is not { Dead: false } actor)
            return false;
        foreach (var point in actor.MobileTargetCycleMeshPoints())
        {
            if (!_camera.IsPositionInFrustum(point)) continue;
            Vector2 screen = _camera.UnprojectPosition(point);
            if (!screen.IsFinite() || !GetViewport().GetVisibleRect().HasPoint(screen)) continue;
            if (ReferenceEquals(PickMobileNpc(screen, checkPhysics: true), entry)) return true;
        }
        return false;
    }
}
