using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Exact map93 sources only. Each model keeps its own five role identities;
    // 2006 owns its right4410 prop, while source2007 has no prop at all.
    private sealed record Retained2006Owner(RetainedBodyOwner BodyOwner, Skeleton3D Skeleton,
        int RightBone, int ParentBone, BoneAttachment3D Socket, Node3D Prop, Retained1184Mesh[] PropMeshes);
    private Retained2006Owner? _configuredRetained2006;
    private RetainedBodyOwner? _configuredRetained2007;

    internal void BindConfiguredRetained2006Body(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            !NewConfiguredPresentationPolicy.IsConfiguredRetained2006(source) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained2006ModelPath ||
            !RetainedLive(this) || !RetainedLive(_model) || !RetainedLive(_anim) ||
            !IsAncestorOf(_model!) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 2 || closure[0].Path != ModelPath ||
            closure[1].Path != NewConfiguredPresentationPolicy.Retained2006RightProp || _nativeProps.Count != 1)
            throw new InvalidDataException("configured_retained2006_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        if (!_nativeProps.TryGetValue("$youshou", out var prop) || prop.Path != closure[1].Path ||
            !RetainedLive(prop.Node) || !_sockets.TryGetValue("$youshou", out var socketNode) ||
            socketNode is not BoneAttachment3D socket || !RetainedLive(socket) ||
            prop.Node.GetParent() != socket || !prop.Node.Transform.IsEqualApprox(Transform3D.Identity) ||
            !_model.IsAncestorOf(socket) || !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files) ||
            !SourceModelLoader.HasExactLoadedSource(prop.Node, closure[1].Path, closure[1].Files))
            throw new InvalidDataException("configured_retained2006_owned_prop");
        var skeletons = DescendantSkeletons(_model).Where(s => s.FindBone("$youshou") >= 0).ToArray();
        if (skeletons.Length != 1) throw new InvalidDataException("configured_retained2006_socket_unique");
        var skeleton = skeletons[0]; int bone = skeleton.FindBone("$youshou"), parent = skeleton.FindBone("Bip001");
        if (parent < 0 || skeleton.GetBoneParent(bone) != parent ||
            Enumerable.Range(0, skeleton.GetBoneCount()).Count(i => skeleton.GetBoneName(i).ToString() == "$youshou") != 1 ||
            Enumerable.Range(0, skeleton.GetBoneCount()).Count(i => skeleton.GetBoneName(i).ToString() == "Bip001") != 1 ||
            !Retained2006SocketCurrent(socket, skeleton, bone))
            throw new InvalidDataException("configured_retained2006_source_bone");
        var bodyMeshes = RetainedNodes(_model).OfType<MeshInstance3D>().Where(m => !prop.Node.IsAncestorOf(m)).ToArray();
        var propMeshes = RetainedNodes(prop.Node).OfType<MeshInstance3D>().ToArray();
        if (!bodyMeshes.Any(m => m.Skin is { } skin && m.GetNodeOrNull<Skeleton3D>(m.Skeleton) == skeleton &&
                Enumerable.Range(0, skin.GetBindCount()).Any(i =>
                    (skin.GetBindName(i).ToString().Length > 0 ? skeleton.FindBone(skin.GetBindName(i)) : skin.GetBindBone(i)) == bone)) ||
            propMeshes.Length == 0 || propMeshes.Any(m => m.Skin is not null) ||
            RetainedNodes(prop.Node).OfType<AnimationPlayer>().Any(p => p.GetAnimationList().Length != 0))
            throw new InvalidDataException("configured_retained2006_skin_prop_structure");
        var body = CaptureConfiguredRetainedBody(bodyMeshes);
        _configuredRetained2006 = new(body, skeleton, bone, parent, socket, prop.Node, propMeshes.Select(CaptureRetainedMesh).ToArray());
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredRetained2006Body()) throw new InvalidDataException("configured_retained2006_binding_changed");
        SetMeta("configured_retained_body", "monster_10189+right4410:owned-converted-presentation");
        SetMeta("configured_retained_motion", "NEW-presentation-not-original-skill-or-damage");
    }

    private static bool Retained2006SocketCurrent(BoneAttachment3D socket, Skeleton3D skeleton, int bone) =>
        RetainedLive(socket) && RetainedLive(skeleton) && bone >= 0 && bone < skeleton.GetBoneCount() &&
        socket.GetParent() == skeleton && socket.GetSkeleton() == skeleton &&
        !socket.OverridePose && !socket.UseExternalSkeleton && socket.BoneIdx == bone &&
        socket.Name.ToString() == "$youshou" && socket.BoneName.ToString() == "$youshou" &&
        skeleton.GetBoneName(bone).ToString() == "$youshou";

    internal bool HasConfiguredRetained2006Body()
    {
        if (_configuredRetained2006 is not { } owner || !RetainedBodyCurrent(owner.BodyOwner) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained2006ModelPath || _nativeProps.Count != 1 ||
            !RetainedLive(owner.Skeleton) || !owner.BodyOwner.Body.IsAncestorOf(owner.Skeleton) ||
            !Retained2006SocketCurrent(owner.Socket, owner.Skeleton, owner.RightBone) ||
            owner.ParentBone < 0 || owner.ParentBone >= owner.Skeleton.GetBoneCount() ||
            owner.Skeleton.GetBoneName(owner.ParentBone).ToString() != "Bip001" ||
            owner.Skeleton.GetBoneParent(owner.RightBone) != owner.ParentBone ||
            !RetainedLive(owner.Prop) || owner.Prop.GetParent() != owner.Socket ||
            !owner.Prop.Transform.IsEqualApprox(Transform3D.Identity) ||
            !_nativeProps.TryGetValue("$youshou", out var prop) || !ReferenceEquals(prop.Node, owner.Prop) ||
            prop.Path != NewConfiguredPresentationPolicy.Retained2006RightProp ||
            !_sockets.TryGetValue("$youshou", out var socket) || !ReferenceEquals(socket, owner.Socket)) return false;
        foreach (var mesh in owner.PropMeshes)
            if (!RetainedLive(mesh.Node) || !owner.Prop.IsAncestorOf(mesh.Node) ||
                !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || mesh.Node.Skin is not null ||
                !mesh.Node.Transform.IsEqualApprox(mesh.Transform)) return false;
        return true;
    }

    internal void BindConfiguredRetained2007Body(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            !NewConfiguredPresentationPolicy.IsConfiguredRetained2007(source) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained2007ModelPath ||
            !RetainedLive(this) || !RetainedLive(_model) || !RetainedLive(_anim) ||
            !IsAncestorOf(_model!) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 1 || closure[0].Path != ModelPath || _nativeProps.Count != 0 ||
            !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files))
            throw new InvalidDataException("configured_retained2007_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        _configuredRetained2007 = CaptureConfiguredRetainedBody(RetainedNodes(_model).OfType<MeshInstance3D>().ToArray());
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredRetained2007Body()) throw new InvalidDataException("configured_retained2007_binding_changed");
        SetMeta("configured_retained_body", "monster_10190+no-source-prop:owned-converted-presentation");
        SetMeta("configured_retained_motion", "NEW-presentation-not-original-skill-or-damage");
    }

    internal bool HasConfiguredRetained2007Body() => _configuredRetained2007 is { } owner &&
        ModelPath == NewConfiguredPresentationPolicy.Retained2007ModelPath && _nativeProps.Count == 0 && RetainedBodyCurrent(owner);
}
