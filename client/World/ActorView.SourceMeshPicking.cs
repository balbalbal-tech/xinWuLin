using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // NEW bounded selection geometry: visible source mesh local AABBs transformed
    // into the rendered world. No screen padding, label/ring hitbox or Unity collider claim.
    internal bool TrySourceMeshHit(Vector3 origin, Vector3 direction, float maximum, out float distance)
    {
        distance = maximum; bool found = false;
        if (!IsInsideTree() || !IsVisibleInTree() || IsQueuedForDeletion()) return false;
        foreach (var mesh in _sourceMeshes.Values)
        {
            if (!GodotObject.IsInstanceValid(mesh) || mesh.IsQueuedForDeletion() || !mesh.IsVisibleInTree() || mesh.Mesh is null) continue;
            if (!TryCurrentSourceBounds(mesh, out var transform, out var bounds)) continue;
            if (!transform.IsFinite() || Mathf.Abs(transform.Basis.Determinant()) < .000001f) continue;
            var inverse = transform.AffineInverse();
            // Do not normalize local direction: t remains the world ray distance under scale.
            if (TryMeshBoxHit(bounds, inverse * origin, inverse.Basis * direction, distance, out float hit))
            { distance = hit; found = true; }
        }
        return found;
    }

    internal static bool TryMeshBoxHit(Aabb box, Vector3 origin, Vector3 direction, float maximum, out float distance)
    {
        distance = 0;
        if (!box.Position.IsFinite() || !box.Size.IsFinite() || !origin.IsFinite() || !direction.IsFinite() ||
            !float.IsFinite(maximum) || maximum <= 0 || direction.LengthSquared() == 0 ||
            box.Size.X < 0 || box.Size.Y < 0 || box.Size.Z < 0) return false;
        float near = 0, far = maximum;
        for (int axis = 0; axis < 3; axis++)
        {
            float lower = box.Position[axis], upper = box.End[axis], component = direction[axis];
            if (component == 0) { if (origin[axis] < lower || origin[axis] > upper) return false; continue; }
            float a = (lower - origin[axis]) / component, b = (upper - origin[axis]) / component;
            if (a > b) (a, b) = (b, a);
            near = Math.Max(near, a); far = Math.Min(far, b);
            if (near > far) return false;
        }
        distance = near; return float.IsFinite(near);
    }
}
