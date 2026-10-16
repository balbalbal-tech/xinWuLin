using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    internal New_OrdinaryObject? PickMobileNpc(Vector2 screen, bool checkPhysics)
    {
        if (!HeroReady || _camera is null || ordinaryObjects is null || !screen.IsFinite()) return null;
        Vector3 origin = _camera.ProjectRayOrigin(screen), direction = _camera.ProjectRayNormal(screen);
        if (!origin.IsFinite() || !direction.IsFinite()) return null;
        float distance = _camera.Far;
        var target = ordinaryObjects.PickRenderedObject(origin, direction, ref distance);
        // Another current ordinary object or remote player in front blocks selection.
        if (target is null || remotePlayers?.PickRenderedObject(origin, direction, ref distance) is not null) return null;
        if (checkPhysics)
        {
            // Called only in _PhysicsProcess. Respect all existing solid scene bodies.
            // Current source scene has navigation collision, not a recovered complete wall world.
            using var query = PhysicsRayQueryParameters3D.Create(origin, origin + direction * distance);
            query.CollideWithAreas = false; query.CollideWithBodies = true; query.HitFromInside = true;
            if (_camera.GetWorld3D().DirectSpaceState.IntersectRay(query).Count != 0) return null;
        }
        return target;
    }
}
