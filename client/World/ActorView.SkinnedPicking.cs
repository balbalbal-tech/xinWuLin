using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Mesh.GetAabb describes unskinned storage coordinates. A skinned instance is
    // rendered in its Skeleton's space, not the animated mesh-node transform.
    // Evaluate the current CPU pose only on an explicit pick; no GPU readback,
    // extra collider, screen padding, target permission or automatic action.
    internal static bool TryCurrentSourceBounds(MeshInstance3D mesh, out Transform3D transform, out Aabb bounds)
    {
        transform = mesh.GlobalTransform; bounds = mesh.GetAabb();
        if (mesh.Skin is not { } skin) return true;
        if (mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton) is not { } skeleton) return false;
        int count = skin.GetBindCount();
        if (count <= 0) return false;
        var poses = new Transform3D[count];
        for (int i = 0; i < count; i++)
        {
            int bone = skin.GetBindBone(i);
            if (bone < 0) bone = skeleton.FindBone(skin.GetBindName(i));
            if (bone < 0 || bone >= skeleton.GetBoneCount()) return false;
            poses[i] = skeleton.GetBoneGlobalPose(bone) * skin.GetBindPose(i);
            if (!poses[i].IsFinite()) return false;
        }
        bool found = false;
        for (int surface = 0; surface < mesh.Mesh.GetSurfaceCount(); surface++)
        {
            var arrays = mesh.Mesh.SurfaceGetArrays(surface);
            var vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var bones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();
            var weights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
            if (vertices.Length == 0 || bones.Length != weights.Length || bones.Length % vertices.Length != 0) return false;
            int influences = bones.Length / vertices.Length;
            if (influences is not (4 or 8)) return false;
            for (int vertex = 0; vertex < vertices.Length; vertex++)
            {
                Vector3 point = Vector3.Zero;
                for (int influence = 0; influence < influences; influence++)
                {
                    int at = vertex * influences + influence, bind = bones[at];
                    float weight = weights[at];
                    if (weight == 0) continue;
                    if (bind < 0 || bind >= poses.Length || !float.IsFinite(weight) || weight < 0) return false;
                    point += (poses[bind] * vertices[vertex]) * weight;
                }
                if (!point.IsFinite()) return false;
                bounds = found ? bounds.Expand(point) : new Aabb(point, Vector3.Zero); found = true;
            }
        }
        transform = skeleton.GlobalTransform;
        return found;
    }
}
