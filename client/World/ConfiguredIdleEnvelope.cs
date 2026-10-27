using Godot;
namespace Jianxia2.Client.World;

// A full idle-clip skin envelope, not a mesh rest AABB or an actor root test.
// Computed from the actual imported resource. Unsupported rigs/tracks fail open
// (keep animation active); changing local art does not inherit historical bounds.
internal sealed class ConfiguredIdleEnvelope
{
    internal readonly Skeleton3D Skeleton;
    internal readonly Node3D Anchor;
    internal readonly Animation Clip;
    internal readonly float Radius;
    private ConfiguredIdleEnvelope(Skeleton3D skeleton, Node3D anchor, Animation clip, float radius)
    { Skeleton = skeleton; Anchor = anchor; Clip = clip; Radius = radius; }
    internal static ConfiguredIdleEnvelope? Create(AnimationPlayer player, IReadOnlyCollection<MeshInstance3D> meshes)
    {
        if (meshes.Count != 1 || !player.HasAnimation("idle")) return null;
        var mesh = meshes.First(); var skin = mesh.Skin;
        var skeleton = mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton);
        if (skin is null || skeleton is null || mesh.Mesh is null || mesh.GetBlendShapeCount() != 0 || mesh.Mesh.GetSurfaceCount() > 16) return null;
        int count = skeleton.GetBoneCount();
        if (count is < 1 or > 256 || skin.GetBindCount() is < 1 or > 256) return null;
        var clip = player.GetAnimation("idle");
        if (clip.LoopMode != Animation.LoopModeEnum.Linear || clip.Length <= 0 || clip.Length > 30 ||
            clip.GetTrackCount() is < 1 or > 1024) return null;
        if (player.GetNodeOrNull(player.RootNode) is not Node3D root || root == skeleton || !root.IsAncestorOf(skeleton)) return null;
        // Godot keeps the source Bip001 transform as a Node3D ABOVE the skin.
        // Its animated translation must not be ignored or bounded at only the
        // current frozen pose. Accumulate the full clip through this actual chain
        // and anchor the resulting sphere at the unanimated animation root.
        var chain = new List<Node3D>();
        for (Node? node = skeleton; node != root; node = node.GetParent())
        {
            if (node is not Node3D spatial || chain.Count >= 256 || spatial.TopLevel ||
                spatial != skeleton && spatial.GetClass() != "Node3D") return null;
            chain.Add(spatial);
        }
        var chainSlots = chain.Select((node, index) => (node, slot: count + index)).ToDictionary(x => x.node, x => x.slot);
        int slots = count + chain.Count;
        var translation = new float[slots]; var scale = new float[slots]; var rotationInflation = new float[slots];
        for (int i = 0; i < count; i++)
        {
            var rest = skeleton.GetBoneRest(i); var pose = skeleton.GetBonePosePosition(i); var s = skeleton.GetBonePoseScale(i);
            if (!rest.IsFinite() || !pose.IsFinite() || !s.IsFinite() || !TryTrsScale(rest.Basis, out float restScale)) return null;
            translation[i] = Math.Max(rest.Origin.Length(), pose.Length());
            var rotation = skeleton.GetBonePoseRotation(i);
            if (!rotation.IsFinite()) return null;
            rotationInflation[i] = 1 + 2 * Math.Abs(rotation.LengthSquared() - 1);
            scale[i] = Math.Max(restScale, MaxAbs(s));
        }
        for (int i = 0; i < chain.Count; i++)
        {
            var transform = chain[i].Transform;
            if (!transform.IsFinite() || !TryTrsScale(transform.Basis, out float upperScale)) return null;
            translation[count + i] = transform.Origin.Length(); scale[count + i] = upperScale;
            rotationInflation[count + i] = 1;
        }
        var seen = new HashSet<(ulong, int, Animation.TrackType)>(); int totalKeys = 0;
        for (int track = 0; track < clip.GetTrackCount(); track++)
        {
            if (!clip.TrackIsEnabled(track)) continue;
            var type = clip.TrackGetType(track); var path = clip.TrackGetPath(track);
            var interpolation = clip.TrackGetInterpolationType(track);
            if (type is not (Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D) ||
                interpolation is not (Animation.InterpolationType.Linear or Animation.InterpolationType.Nearest)) return null;
            var target = root.GetNodeOrNull(path.GetConcatenatedNames()); int slot, bone = -1;
            if (path.GetSubNameCount() == 1 && target == skeleton)
            {
                bone = skeleton.FindBone(path.GetSubName(0)); if (bone < 0) return null;
                slot = bone;
            }
            else if (path.GetSubNameCount() == 0 && target is Node3D spatial && target != root)
            {
                if (!chainSlots.TryGetValue(spatial, out slot))
                {
                    // Only a plain, empty side leaf (source Footsteps) cannot
                    // affect any body/skeleton transform. Never ignore an
                    // ancestor, geometry, attachment, script or unknown target.
                    if (spatial.GetClass() != "Node3D" || spatial.GetChildCount() != 0 ||
                        !root.IsAncestorOf(spatial) || spatial.GetScript().VariantType != Variant.Type.Nil) return null;
                    slot = -1;
                }
            }
            else return null;
            if (target is null || !seen.Add((target.GetInstanceId(), bone, type))) return null;
            if (slot >= count && type is Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)
            {
                // A Node3D rotation/scale setter may rebuild an imported basis.
                // The Frobenius bound sqrt(3)*max column scale remains safe
                // without assuming preserved orthogonality or zero shear.
                var nodeScale = chain[slot - count].Scale;
                if (!nodeScale.IsFinite()) return null;
                scale[slot] = Math.Max(scale[slot], Mathf.Sqrt(3) * MaxAbs(nodeScale));
            }
            int keys = clip.TrackGetKeyCount(track); totalKeys += keys;
            if (keys is < 1 or > 16384 || totalKeys > 262144) return null;
            for (int key = 0; key < keys; key++)
            {
                if (Math.Abs(clip.TrackGetKeyTransition(track, key) - 1) > .00001) return null;
                var value = clip.TrackGetKeyValue(track, key);
                if (type == Animation.TrackType.Rotation3D)
                {
                    if (value.VariantType != Variant.Type.Quaternion) return null;
                    var q = value.AsQuaternion();
                    if (!q.IsFinite() || Math.Abs(q.LengthSquared() - 1) > .001) return null;
                    if (slot >= 0) rotationInflation[slot] = Math.Max(rotationInflation[slot], 1 + 2 * Math.Abs(q.LengthSquared() - 1));
                }
                else
                {
                    if (value.VariantType != Variant.Type.Vector3) return null;
                    var v = value.AsVector3(); if (!v.IsFinite()) return null;
                    if (slot >= 0)
                    {
                        if (type == Animation.TrackType.Position3D) translation[slot] = Math.Max(translation[slot], v.Length());
                        else scale[slot] = Math.Max(scale[slot], MaxAbs(v) * (slot >= count ? Mathf.Sqrt(3) : 1));
                    }
                }
            }
        }
        // Triangle inequality down each bone chain; arbitrary rotations do not
        // increase Euclidean length. Linear/nearest translation and scale stay
        // within key endpoint norms. No cubic overshoot is assumed away.
        for (int i = 0; i < slots; i++) scale[i] *= rotationInflation[i];
        var origins = new float[count]; var scales = new float[count]; var visited = new byte[count];
        bool Bound(int i)
        {
            if (visited[i] == 1) return false; if (visited[i] == 2) return true;
            visited[i] = 1; int p = skeleton.GetBoneParent(i);
            if (p < -1 || p >= count || p >= 0 && !Bound(p)) return false;
            origins[i] = p < 0 ? translation[i] : origins[p] + scales[p] * translation[i];
            scales[i] = (p < 0 ? 1 : scales[p]) * scale[i]; visited[i] = 2;
            return float.IsFinite(origins[i]) && float.IsFinite(scales[i]);
        }
        for (int i = 0; i < count; i++) if (!Bound(i)) return null;
        var bindBones = new int[skin.GetBindCount()]; var binds = new Transform3D[bindBones.Length];
        for (int i = 0; i < bindBones.Length; i++)
        {
            var name = skin.GetBindName(i);
            bindBones[i] = string.IsNullOrEmpty(name.ToString()) ? skin.GetBindBone(i) : skeleton.FindBone(name);
            binds[i] = skin.GetBindPose(i);
            if (bindBones[i] < 0 || bindBones[i] >= count || !binds[i].IsFinite()) return null;
        }
        float radius = 0; int total = 0;
        for (int surface = 0; surface < mesh.Mesh.GetSurfaceCount(); surface++)
        {
            var arrays = mesh.Mesh.SurfaceGetArrays(surface);
            var vertices = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var bones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();
            var weights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
            total += vertices.Length;
            if (vertices.Length == 0 || total > 100000 || bones.Length != weights.Length || bones.Length % vertices.Length != 0) return null;
            int influences = bones.Length / vertices.Length; if (influences is not (4 or 8)) return null;
            for (int vertex = 0; vertex < vertices.Length; vertex++)
            {
                if (!vertices[vertex].IsFinite()) return null;
                float bound = 0, sum = 0;
                for (int j = 0; j < influences; j++)
                {
                    int at = vertex * influences + j, bind = bones[at]; float weight = weights[at];
                    if (!float.IsFinite(weight) || weight < 0) return null;
                    if (weight == 0) continue;
                    if (bind < 0 || bind >= bindBones.Length) return null;
                    int bone = bindBones[bind];
                    bound += weight * (origins[bone] + scales[bone] * (binds[bind] * vertices[vertex]).Length()); sum += weight;
                }
                // Reject non-normalized skinning rather than assuming how an
                // importer/GPU would repair it. Still include actual weight sum.
                if (Math.Abs(sum - 1) > .001f || !float.IsFinite(bound)) return null;
                radius = Math.Max(radius, bound / Math.Min(sum, 1));
            }
        }
        if (total == 0 || !float.IsFinite(radius) || radius <= 0 || radius > 1000) return null;
        // Compose local skin radius outwards through every actual Node3D
        // ancestor, INCLUDING animated Bip001, but excluding the sphere anchor.
        for (int i = 0; i < chain.Count; i++)
            radius = translation[count + i] + scale[count + i] * radius;
        if (!float.IsFinite(radius) || radius <= 0 || radius > 1000) return null;
        return new(skeleton, root, clip, radius * 1.01f + .01f); // floating-point safety slack
    }
    private static float MaxAbs(Vector3 v) => Math.Max(Math.Abs(v.X), Math.Max(Math.Abs(v.Y), Math.Abs(v.Z)));
    private static bool TryTrsScale(Basis b, out float scale)
    {
        // Gershgorin row sum of B^T B bounds its largest eigenvalue,
        // including tiny shear/roundoff rather than treating it as orthogonal.
        float xy = Math.Abs(b.X.Dot(b.Y)), xz = Math.Abs(b.X.Dot(b.Z)), yz = Math.Abs(b.Y.Dot(b.Z));
        scale = Mathf.Sqrt(Math.Max(b.X.LengthSquared() + xy + xz,
            Math.Max(b.Y.LengthSquared() + xy + yz, b.Z.LengthSquared() + xz + yz)));
        return float.IsFinite(scale) && scale > 0;
    }

    internal bool WorldSphere(out Vector3 center, out float radius)
    {
        center = default; radius = 0;
        if (!GodotObject.IsInstanceValid(Skeleton) || !Skeleton.IsInsideTree() ||
            !GodotObject.IsInstanceValid(Anchor) || !Anchor.IsInsideTree() || !Anchor.IsAncestorOf(Skeleton)) return false;
        var transform = Anchor.GlobalTransform; if (!transform.IsFinite()) return false;
        // Frobenius norm bounds any affine scale/shear, including parent scale.
        radius = Radius * Mathf.Sqrt(transform.Basis.X.LengthSquared() + transform.Basis.Y.LengthSquared() + transform.Basis.Z.LengthSquared());
        center = transform.Origin; return center.IsFinite() && float.IsFinite(radius) && radius > 0;
    }
}
