using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Independent retained model10051 contract: right is a skin joint, while left
    // is an authored Node3D below the Bip001 bone attachment. No gameplay authority.
    private sealed record Retained2008Prop(string Hand, string Path, Node3D Socket,
        Node3D Node, Retained1184Mesh[] Meshes);
    private sealed record Retained2008Owner(RetainedBodyOwner BodyOwner, Skeleton3D Skeleton,
        int RightBone, int ParentBone, BoneAttachment3D RightSocket, BoneAttachment3D LeftParent,
        Retained2008Prop Left, Retained2008Prop Right);
    private Retained2008Owner? _configuredRetained2008;

    internal void BindConfiguredRetained2008Body(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            !NewConfiguredPresentationPolicy.IsConfiguredRetained2008(source) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained2008ModelPath ||
            !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 3 || closure[0].Path != ModelPath ||
            closure[1].Path != NewConfiguredPresentationPolicy.Retained2008LeftProp ||
            closure[2].Path != NewConfiguredPresentationPolicy.Retained2008RightProp || _nativeProps.Count != 2)
            throw new InvalidDataException("configured_retained2008_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        if (!SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files) ||
            !_sockets.TryGetValue("$youshou", out var rightNode) || rightNode is not BoneAttachment3D right ||
            !_sockets.TryGetValue("$zuoshou", out var left) || !RetainedLive(left) ||
            left.GetClass() != "Node3D" || left.Name.ToString() != "$zuoshou" ||
            left.GetParent() is not BoneAttachment3D parent || parent.Name.ToString() != "Bip001" ||
            RetainedNodes(_model).Count(n => n.Name.ToString() == "$zuoshou") != 1)
            throw new InvalidDataException("configured_retained2008_mixed_sockets");
        var skeletons = DescendantSkeletons(_model).Where(s => s.FindBone("$youshou") >= 0).ToArray();
        if (skeletons.Length != 1) throw new InvalidDataException("configured_retained2008_socket_unique");
        var skeleton = skeletons[0]; int rightBone = skeleton.FindBone("$youshou"), parentBone = skeleton.FindBone("Bip001");
        if (skeleton.FindBone("$zuoshou") >= 0 || skeleton.GetBoneParent(rightBone) != parentBone ||
            Enumerable.Range(0, skeleton.GetBoneCount()).Count(i => skeleton.GetBoneName(i).ToString() == "$youshou") != 1 ||
            Enumerable.Range(0, skeleton.GetBoneCount()).Count(i => skeleton.GetBoneName(i).ToString() == "Bip001") != 1 ||
            !Retained2008BoneSocket(right, skeleton, rightBone, "$youshou") ||
            !Retained2008BoneSocket(parent, skeleton, parentBone, "Bip001"))
            throw new InvalidDataException("configured_retained2008_source_bones");
        var leftProp = CaptureRetained2008Prop("$zuoshou", left, closure[1]);
        var rightProp = CaptureRetained2008Prop("$youshou", right, closure[2]);
        var bodyMeshes = RetainedNodes(_model).OfType<MeshInstance3D>()
            .Where(m => !leftProp.Node.IsAncestorOf(m) && !rightProp.Node.IsAncestorOf(m)).ToArray();
        foreach (int bone in new[] { rightBone, parentBone })
            if (!bodyMeshes.Any(m => m.Skin is { } skin && m.GetNodeOrNull<Skeleton3D>(m.Skeleton) == skeleton &&
                Enumerable.Range(0, skin.GetBindCount()).Any(i =>
                    (skin.GetBindName(i).ToString().Length > 0 ? skeleton.FindBone(skin.GetBindName(i)) : skin.GetBindBone(i)) == bone)))
                throw new InvalidDataException("configured_retained2008_skin_socket_binding");
        var bodyOwner = CaptureConfiguredRetainedBody(bodyMeshes);
        var owner = new Retained2008Owner(bodyOwner, skeleton, rightBone, parentBone, right, parent, leftProp, rightProp);
        if (bodyOwner.Roles.Any(role => !Retained2008SocketTracks(owner, role)))
            throw new InvalidDataException("configured_retained2008_authored_socket_tracks");
        _configuredRetained2008 = owner;
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredRetained2008Body()) throw new InvalidDataException("configured_retained2008_binding_changed");
        SetMeta("configured_retained_body", "monster_10051+left3083+right3082:owned-converted-presentation");
        SetMeta("configured_retained_socket", "right-source-bone;left-source-Node3D-under-Bip001-bone");
        SetMeta("configured_retained_motion", "NEW-presentation-not-original-skill-or-damage");
    }

    private Retained2008Prop CaptureRetained2008Prop(string hand, Node3D socket, MobileBootstrapAssets.ModelClosure closure)
    {
        if (!_nativeProps.TryGetValue(hand, out var prop) || prop.Path != closure.Path ||
            !RetainedLive(prop.Node) || !RetainedLive(socket) || prop.Node.GetParent() != socket ||
            !_model!.IsAncestorOf(socket) || !prop.Node.Transform.IsEqualApprox(Transform3D.Identity) ||
            !SourceModelLoader.HasExactLoadedSource(prop.Node, closure.Path, closure.Files))
            throw new InvalidDataException("configured_retained2008_owned_prop");
        var meshes = RetainedNodes(prop.Node).OfType<MeshInstance3D>().ToArray();
        if (meshes.Length == 0 || meshes.Any(m => m.Skin is not null) ||
            RetainedNodes(prop.Node).OfType<AnimationPlayer>().Any(p => p.GetAnimationList().Length != 0))
            throw new InvalidDataException("configured_retained2008_static_prop");
        return new(hand, closure.Path, socket, prop.Node, meshes.Select(CaptureRetainedMesh).ToArray());
    }

    private static bool Retained2008BoneSocket(BoneAttachment3D socket, Skeleton3D skeleton, int bone, string name) =>
        RetainedLive(socket) && RetainedLive(skeleton) && bone >= 0 && bone < skeleton.GetBoneCount() &&
        socket.GetParent() == skeleton && socket.GetSkeleton() == skeleton &&
        !socket.UseExternalSkeleton && !socket.OverridePose && socket.BoneIdx == bone &&
        socket.Name.ToString() == name && socket.BoneName.ToString() == name && skeleton.GetBoneName(bone).ToString() == name;

    internal bool HasConfiguredRetained2008Body()
    {
        if (_configuredRetained2008 is not { } owner || !RetainedBodyCurrent(owner.BodyOwner) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained2008ModelPath || _nativeProps.Count != 2 ||
            !RetainedLive(owner.Skeleton) || !owner.BodyOwner.Body.IsAncestorOf(owner.Skeleton) ||
            !Retained2008BoneSocket(owner.RightSocket, owner.Skeleton, owner.RightBone, "$youshou") ||
            !Retained2008BoneSocket(owner.LeftParent, owner.Skeleton, owner.ParentBone, "Bip001") ||
            owner.Skeleton.GetBoneParent(owner.RightBone) != owner.ParentBone ||
            !RetainedLive(owner.Left.Socket) || owner.Left.Socket.GetParent() != owner.LeftParent ||
            owner.Left.Socket.Name.ToString() != "$zuoshou" || owner.LeftParent.Name.ToString() != "Bip001") return false;
        foreach (var original in new[] { owner.Left, owner.Right })
        {
            if (!RetainedLive(original.Node) || !RetainedLive(original.Socket) ||
                original.Node.GetParent() != original.Socket || !original.Node.Transform.IsEqualApprox(Transform3D.Identity) ||
                !_nativeProps.TryGetValue(original.Hand, out var current) || current.Path != original.Path ||
                !ReferenceEquals(current.Node, original.Node) || !_sockets.TryGetValue(original.Hand, out var socket) ||
                !ReferenceEquals(socket, original.Socket)) return false;
            foreach (var mesh in original.Meshes)
                if (!RetainedLive(mesh.Node) || !original.Node.IsAncestorOf(mesh.Node) ||
                    !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || mesh.Node.Skin is not null ||
                    !mesh.Node.Transform.IsEqualApprox(mesh.Transform)) return false;
        }
        return true;
    }

    private static bool Retained2008SocketTracks(Retained2008Owner owner, Retained1184Role role)
    {
        bool rightPosition = false, rightRotation = false, leftPosition = false, leftRotation = false;
        var animation = role.Animation;
        for (int i = 0; i < animation.GetTrackCount(); i++)
        {
            var path = animation.TrackGetPath(i);
            var target = owner.BodyOwner.Root.GetNodeOrNull<Node>(new NodePath(path.GetConcatenatedNames()));
            var kind = animation.TrackGetType(i);
            if (target == owner.Skeleton && path.GetSubNameCount() == 1 && path.GetSubName(0).ToString() == "$youshou")
            { rightPosition |= kind == Animation.TrackType.Position3D; rightRotation |= kind == Animation.TrackType.Rotation3D; }
            if (target == owner.Left.Socket && path.GetSubNameCount() == 0)
            { leftPosition |= kind == Animation.TrackType.Position3D; leftRotation |= kind == Animation.TrackType.Rotation3D; }
        }
        // The retained idle has no left rotation curve; do not synthesize or borrow one.
        return rightPosition && rightRotation && leftPosition && (role.Name == "idle" || leftRotation);
    }
}
