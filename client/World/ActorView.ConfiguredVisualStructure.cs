using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    internal bool ConfiguredBodyMissing { get; private set; }
    // Explicit configured-world admission only. Do not alter hero, props or loader cache policy.
    // Called immediately after Initialize, BEFORE props are registered and before publishing _actors.
    internal void RequireConfiguredBodyStructure()
    {
        if (_model is null || _sourceMeshes.Count == 0) Fail("empty_body_mesh");
        foreach (var mesh in _sourceMeshes.Values)
        {
            if (mesh.Mesh is not { } geometry || geometry.GetSurfaceCount() == 0)
                Fail("empty_body_mesh");
            int? bindCount = null;
            if (mesh.Skin is { } skin)
            {
                var skeleton = mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton);
                if (skeleton is null || skin.GetBindCount() == 0) Fail("invalid_skin_skeleton");
                bindCount = skin.GetBindCount();
                for (int i = 0; i < bindCount; i++)
                {
                    var name = skin.GetBindName(i);
                    bool hasName = !string.IsNullOrEmpty(name.ToString());
                    int bone = NewActorVisualStructure.ResolveBind(hasName,
                        hasName ? skeleton!.FindBone(name) : -1, skin.GetBindBone(i));
                    if (bone < 0 || bone >= skeleton!.GetBoneCount() || !skin.GetBindPose(i).IsFinite())
                        Fail("invalid_skin_bind");
                }
            }
            for (int surface = 0; surface < mesh.Mesh!.GetSurfaceCount(); surface++)
            {
                var arrays = mesh.Mesh.SurfaceGetArrays(surface);
                if (arrays.Count < (int)Mesh.ArrayType.Max) Fail("invalid_surface_arrays");
                var vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                string? reason = NewActorVisualStructure.Surface(vertices.Length, vertices.All(v => v.IsFinite()),
                    arrays[(int)Mesh.ArrayType.Index].AsInt32Array(),
                    arrays[(int)Mesh.ArrayType.Bones].AsInt32Array(),
                    arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array(), bindCount);
                if (reason is not null) Fail(reason);
            }
        }
    }
    // Label-only terminal display when even the canonical asset cannot be used.
    // Keep source identity and requested display path; empty body cannot own source motion.
    internal void InitializeConfiguredMissingBody(uint id, string path)
    {
        if (_facing is not null) throw new InvalidOperationException("Actor cannot be initialized twice");
        ConfiguredBodyMissing = true;
        SetMeta("configured_visual_motion", "none_authoritative_life_only");
        EntityId = id; Name = "Actor_" + id; ModelPath = path; NativePresentation = true;
        var pose = new Node3D { Name = "SourceProjectionPose" }; AddChild(pose);
        _facing = new Node3D { Name = "Facing" }; pose.AddChild(_facing);
        pose.RotationDegrees = new Vector3(-60, 0, 0);
    }
    private static void Fail(string reason) => throw new InvalidDataException("configured_visual_structure:" + reason);
}
