using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Actual currently rendered source-mesh centers, without guessed height,
    // padded boxes, label targets or an additional collider.
    internal IEnumerable<Vector3> MobileTargetCycleMeshCenters()
    {
        if (!IsInsideTree() || !IsVisibleInTree() || IsQueuedForDeletion()) yield break;
        foreach (var mesh in _sourceMeshes.Values)
        {
            if (!GodotObject.IsInstanceValid(mesh) || mesh.IsQueuedForDeletion() ||
                !mesh.IsVisibleInTree() || mesh.Mesh is null) continue;
            if (!TryCurrentSourceBounds(mesh, out var transform, out var bounds)) continue;
            if (!transform.IsFinite() || Mathf.Abs(transform.Basis.Determinant()) < .000001f ||
                !bounds.Position.IsFinite() || !bounds.Size.IsFinite()) continue;
            Vector3 center = transform * bounds.GetCenter();
            if (center.IsFinite()) yield return center;
        }
    }
}
