using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    // A local owned presentation witness, not a wire permission, skill or saved identity.
    // Never grant eligibility from a filename, metadata flag, or another actor's body.
    private sealed record Retained1184Role(string Name, string Clip, Animation Animation);
    private sealed record Retained1184Mesh(MeshInstance3D Node, Mesh Mesh, Skin? Skin, Skeleton3D? Skeleton, Transform3D Transform);
    private sealed record Retained1184Owner(uint Entity, Node3D Body, AnimationPlayer Player,
        Node Root, Skeleton3D Skeleton, int RightBone, BoneAttachment3D Socket, Node3D Prop,
        Retained1184Mesh[] BodyMeshes, Retained1184Mesh[] PropMeshes, Retained1184Role[] Roles);
    private Retained1184Owner? _configuredRetained1184;

    internal void BindConfiguredRetained1184Body(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        _configuredRetained1184 = null;
        if (!NativePresentation || EntityId != source.EntityId ||
            !NewConfiguredPresentationPolicy.IsConfiguredRetained1184(source) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained1184ModelPath ||
            !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 2 || closure[0].Path != ModelPath ||
            closure[1].Path != NewConfiguredPresentationPolicy.Retained1184RightProp)
            throw new InvalidDataException("configured_retained1184_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        if (!_nativeProps.TryGetValue("$youshou", out var prop) ||
            prop.Path != NewConfiguredPresentationPolicy.Retained1184RightProp || !RetainedLive(prop.Node) ||
            !_sockets.TryGetValue("$youshou", out var socketNode) || socketNode is not BoneAttachment3D socket ||
            !RetainedLive(socket) || socket.UseExternalSkeleton || socket.OverridePose ||
            prop.Node.GetParent() != socket || !prop.Node.Transform.IsEqualApprox(Transform3D.Identity) ||
            !_model.IsAncestorOf(socket) || !_model.IsAncestorOf(prop.Node) ||
            !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files) ||
            !SourceModelLoader.HasExactLoadedSource(prop.Node, closure[1].Path, closure[1].Files))
            throw new InvalidDataException("configured_retained1184_owned_prop");
        var skeletons = DescendantSkeletons(_model).Where(s => s.FindBone("$youshou") >= 0).ToArray();
        if (skeletons.Length != 1) throw new InvalidDataException("configured_retained1184_socket_unique");
        var skeleton = skeletons[0]; int bone = skeleton.FindBone("$youshou");
        if (Enumerable.Range(0, skeleton.GetBoneCount()).Count(i => skeleton.GetBoneName(i).ToString() == "$youshou") != 1 ||
            socket.GetSkeleton() != skeleton || socket.GetParent() != skeleton ||
            socket.BoneIdx != bone || socket.BoneName.ToString() != "$youshou")
            throw new InvalidDataException("configured_retained1184_socket_source_bone");
        var bodyMeshes = RetainedNodes(_model).OfType<MeshInstance3D>().Where(m => !prop.Node.IsAncestorOf(m)).ToArray();
        var propMeshes = RetainedNodes(prop.Node).OfType<MeshInstance3D>().ToArray();
        if (bodyMeshes.Length == 0 || !bodyMeshes.Any(m => m.Skin is { } skin &&
                m.GetNodeOrNull<Skeleton3D>(m.Skeleton) == skeleton &&
                Enumerable.Range(0, skin.GetBindCount()).Any(i =>
                    (skin.GetBindName(i).ToString().Length > 0 ? skeleton.FindBone(skin.GetBindName(i)) : skin.GetBindBone(i)) == bone)) ||
            propMeshes.Length == 0 || propMeshes.Any(m => m.Skin is not null) ||
            RetainedNodes(prop.Node).OfType<AnimationPlayer>().Any(p => p.GetAnimationList().Length != 0))
            throw new InvalidDataException("configured_retained1184_skin_prop_structure");
        var player = _anim!; var root = player.GetNodeOrNull<Node>(player.RootNode);
        if (root is null || root != _model && !_model.IsAncestorOf(root))
            throw new InvalidDataException("configured_retained1184_animation_root");
        var roles = new[] { "idle", "run", "attack", "hurt", "death" }.Select(role =>
        {
            var names = player.GetAnimationList().Where(n => n == role || n.EndsWith("/" + role, StringComparison.Ordinal)).ToArray();
            if (names.Length != 1) throw new InvalidDataException("configured_retained1184_role_unique");
            var animation = player.GetAnimation(names[0]);
            if (!RetainedRoleValid(_model, root, animation)) throw new InvalidDataException("configured_retained1184_role_structure");
            return new Retained1184Role(role, names[0], animation);
        }).ToArray();
        Retained1184Mesh Capture(MeshInstance3D mesh) => new(mesh,
            mesh.Mesh ?? throw new InvalidDataException("configured_retained1184_mesh_missing"), mesh.Skin, mesh.Skin is null ? null : mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton), mesh.Transform);
        _configuredRetained1184 = new(EntityId, _model, player, root, skeleton, bone, socket,
            prop.Node, bodyMeshes.Select(Capture).ToArray(), propMeshes.Select(Capture).ToArray(), roles);
        if (!HasConfiguredRetained1184Body()) throw new InvalidDataException("configured_retained1184_binding_changed");
        SetMeta("configured_retained_body", "monster_10011+default3027:owned-converted-presentation");
        SetMeta("configured_retained_motion", "NEW-presentation-not-original-skill-or-damage");
    }

    internal bool HasConfiguredRetained1184Body()
    {
        if (_configuredRetained1184 is not { } owner || !NativePresentation || EntityId != owner.Entity ||
            ModelPath != NewConfiguredPresentationPolicy.Retained1184ModelPath || !RetainedLive(this) ||
            !ReferenceEquals(_model, owner.Body) || !ReferenceEquals(_anim, owner.Player) ||
            !RetainedLive(owner.Body) || !RetainedLive(owner.Player) || !RetainedLive(owner.Root) ||
            !RetainedLive(owner.Skeleton) || !RetainedLive(owner.Socket) || !RetainedLive(owner.Prop) ||
            !IsAncestorOf(owner.Body) || !owner.Body.IsAncestorOf(owner.Player) ||
            owner.Player.GetNodeOrNull<Node>(owner.Player.RootNode) != owner.Root ||
            owner.Root != owner.Body && !owner.Body.IsAncestorOf(owner.Root) ||
            owner.Socket.GetParent() != owner.Skeleton || owner.Socket.GetSkeleton() != owner.Skeleton ||
            !owner.Body.IsAncestorOf(owner.Socket) || owner.Socket.UseExternalSkeleton || owner.Socket.OverridePose ||
            owner.Socket.BoneIdx != owner.RightBone || owner.Socket.BoneName.ToString() != "$youshou" ||
            owner.RightBone >= owner.Skeleton.GetBoneCount() || owner.Skeleton.GetBoneName(owner.RightBone).ToString() != "$youshou" ||
            owner.Prop.GetParent() != owner.Socket || !owner.Prop.Transform.IsEqualApprox(Transform3D.Identity) ||
            !_nativeProps.TryGetValue("$youshou", out var prop) || !ReferenceEquals(prop.Node, owner.Prop) ||
            prop.Path != NewConfiguredPresentationPolicy.Retained1184RightProp ||
            !_sockets.TryGetValue("$youshou", out var socket) || !ReferenceEquals(socket, owner.Socket)) return false;
        foreach (var mesh in owner.BodyMeshes)
            if (!RetainedLive(mesh.Node) || !owner.Body.IsAncestorOf(mesh.Node) ||
                !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || !ReferenceEquals(mesh.Node.Skin, mesh.Skin) ||
                mesh.Skin is not null && (!RetainedLive(mesh.Skeleton) || mesh.Node.GetNodeOrNull<Skeleton3D>(mesh.Node.Skeleton) != mesh.Skeleton)) return false;
        foreach (var mesh in owner.PropMeshes)
            if (!RetainedLive(mesh.Node) || !owner.Prop.IsAncestorOf(mesh.Node) ||
                !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || mesh.Node.Skin is not null ||
                !mesh.Node.Transform.IsEqualApprox(mesh.Transform)) return false;
        foreach (var role in owner.Roles)
            if (!GodotObject.IsInstanceValid(role.Animation) || !owner.Player.HasAnimation(role.Clip) ||
                !ReferenceEquals(owner.Player.GetAnimation(role.Clip), role.Animation)) return false;
        return true;
    }

    private bool HasConfiguredRetained1184Role(string role)
    {
        if (!HasConfiguredRetained1184Body()) return false;
        var owner = _configuredRetained1184!;
        foreach (var value in owner.Roles)
            if (value.Name == role) return RetainedRoleValid(owner.Body, owner.Root, value.Animation);
        return false;
    }

    private bool AllowsConfiguredFieldModel(NewConfiguredEntityPresentation source, NewConfiguredMeshChoice choice, string wireKind)
    {
        if (NewConfiguredPresentationPolicy.IsConfiguredRetained1184(source) && wireKind == "NEW-Wulai-placeholder")
        {
            // Wire classification/authority stays unchanged. A failed resource mount
            // may still use the established Wulai substitute for this same source row.
            return HasConfiguredRetained1184Body() ||
                ModelPath == NewWorldSourceMotionAssets.WulaiModel && _model is not null && NewWorldSourceMotionAssets.ExactWulai(_model);
        }
        return ModelPath == choice.ModelPath && ModelPath == NewWorldSourceMotionAssets.WulaiModel &&
            !(wireKind == "SourceBoundOriginal" && choice.IsFallback) &&
            !(wireKind == "NEW-Wulai-placeholder" && !choice.IsFallback);
    }

    private static bool RetainedLive(Node? node) => node is not null && GodotObject.IsInstanceValid(node) && !node.IsQueuedForDeletion();
    private static IEnumerable<Node> RetainedNodes(Node node)
    { yield return node; foreach (Node child in node.GetChildren()) foreach (var descendant in RetainedNodes(child)) yield return descendant; }
    private static bool RetainedRoleValid(Node3D body, Node root, Animation animation)
    {
        if (!GodotObject.IsInstanceValid(animation) || !double.IsFinite(animation.Length) || animation.Length is <= 0 or > 30 ||
            animation.GetTrackCount() is < 1 or > 512) return false;
        for (int i = 0; i < animation.GetTrackCount(); i++)
        {
            var kind = animation.TrackGetType(i);
            if (kind is not (Animation.TrackType.Position3D or Animation.TrackType.Rotation3D or Animation.TrackType.Scale3D)) return false;
            var path = animation.TrackGetPath(i); var target = root.GetNodeOrNull<Node>(new NodePath(path.GetConcatenatedNames()));
            if (!RetainedLive(target) || target != body && !body.IsAncestorOf(target!)) return false;
            if (path.GetSubNameCount() > 0 && (path.GetSubNameCount() != 1 || target is not Skeleton3D skeleton || skeleton.FindBone(path.GetSubName(0)) < 0)) return false;
            int keys = animation.TrackGetKeyCount(i); if (keys is < 1 or > 10000) return false;
            double prior = -1;
            for (int k = 0; k < keys; k++)
            {
                double time = animation.TrackGetKeyTime(i, k); if (!double.IsFinite(time) || time < 0 || time < prior || time > animation.Length + 0.0001) return false;
                prior = time; var value = animation.TrackGetKeyValue(i, k);
                if (kind == Animation.TrackType.Rotation3D)
                { if (value.VariantType != Variant.Type.Quaternion || !value.AsQuaternion().IsFinite()) return false; }
                else if (value.VariantType != Variant.Type.Vector3 || !value.AsVector3().IsFinite()) return false;
            }
        }
        return true;
    }
}
