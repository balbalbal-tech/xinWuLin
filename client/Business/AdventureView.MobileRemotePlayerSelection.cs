using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    internal New_OrdinaryObject? PickMobileRemotePlayer(Vector2 screen, bool checkPhysics)
    {
        if (!HeroReady || _camera is null || remotePlayers is null || !screen.IsFinite()) return null;
        Vector3 origin = _camera.ProjectRayOrigin(screen), direction = _camera.ProjectRayNormal(screen);
        if (!origin.IsFinite() || !direction.IsFinite()) return null;
        float distance = _camera.Far;
        var target = remotePlayers.PickRenderedObject(origin, direction, ref distance);
        // Nearest rendered object wins. An ordinary NPC in front blocks this pick.
        if (target is null || ordinaryObjects?.PickRenderedObject(origin, direction, ref distance) is not null) return null;
        if (checkPhysics)
        {
            // Physics access is restricted to the release's physics tick, as for NPC selection.
            using var query = PhysicsRayQueryParameters3D.Create(origin, origin + direction * distance);
            query.CollideWithAreas = false; query.CollideWithBodies = true; query.HitFromInside = true;
            if (_camera.GetWorld3D().DirectSpaceState.IntersectRay(query).Count != 0) return null;
        }
        return target;
    }

    internal bool MobileRemotePlayerInSourceRange(New_OrdinaryRenderScope scope, New_OrdinaryObject entry)
    {
        if (!HeroReady || _player is null || !GodotObject.IsInstanceValid(_player) ||
            remotePlayers is null || !ReferenceEquals(remotePlayers.Scope, scope) ||
            remotePlayers.CurrentRenderedSelection(entry) is not { } actor) return false;
        // SecondHeadForm.Update uses actual controller distance squared > 70f.
        // Both are current rendered actors under the same map transform.
        float distance = _player.GlobalPosition.DistanceSquaredTo(actor.GlobalPosition);
        return float.IsFinite(distance) && distance <= 70f;
    }
}
