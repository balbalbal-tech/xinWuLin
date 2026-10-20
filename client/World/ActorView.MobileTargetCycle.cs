using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Actual currently rendered source-mesh bounds, without guessed height,
    // padded boxes, label targets or an additional collider. Center-first probes
    // also cover exposed edges when a crowd or corpse hides only the center.
    internal IEnumerable<Vector3> MobileTargetCycleMeshPoints()
    {
        if (!IsInsideTree() || !IsVisibleInTree() || IsQueuedForDeletion()) yield break;
        foreach (var mesh in _sourceMeshes.Values)
        {
            if (!GodotObject.IsInstanceValid(mesh) || mesh.IsQueuedForDeletion() ||
                !mesh.IsVisibleInTree() || mesh.Mesh is null) continue;
            if (!TryCurrentSourceBounds(mesh, out var transform, out var bounds)) continue;
            if (!transform.IsFinite() || Mathf.Abs(transform.Basis.Determinant()) < .000001f ||
                !bounds.Position.IsFinite() || !bounds.Size.IsFinite()) continue;
            foreach (var local in MobileTargetCycleLocalPoints(bounds))
            {
                Vector3 point = transform * local;
                if (point.IsFinite()) yield return point;
            }
        }
    }

    // A bounded 3x3x3 grid inset from the box boundary. The first point preserves
    // the old center path; every other point still needs the normal exact pick
    // and physics obstruction checks. This does not enlarge selection geometry.
    internal static IEnumerable<Vector3> MobileTargetCycleLocalPoints(Aabb bounds)
    {
        if (!bounds.Position.IsFinite() || !bounds.Size.IsFinite() ||
            bounds.Size.X < 0 || bounds.Size.Y < 0 || bounds.Size.Z < 0) yield break;
        Vector3 center = bounds.GetCenter();
        if (!center.IsFinite()) yield break;
        yield return center;
        for (int x = -1; x <= 1; x++)
        for (int y = -1; y <= 1; y++)
        for (int z = -1; z <= 1; z++)
        {
            if (x == 0 && y == 0 && z == 0) continue;
            // Degenerate axes have one sample, not three identical positions.
            if ((bounds.Size.X == 0 && x != 0) || (bounds.Size.Y == 0 && y != 0) ||
                (bounds.Size.Z == 0 && z != 0)) continue;
            Vector3 point = center + new Vector3(bounds.Size.X * (.4f * x),
                bounds.Size.Y * (.4f * y), bounds.Size.Z * (.4f * z));
            if (point.IsFinite()) yield return point;
        }
    }
}
