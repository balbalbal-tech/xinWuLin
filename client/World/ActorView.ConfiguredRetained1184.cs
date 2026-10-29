using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Local owned presentation only. Contracts remain per prototype; ownership is shared.
    private sealed record Retained1184Role(string Name, string Clip, Animation Animation);
    private sealed record Retained1184Mesh(MeshInstance3D Node, Mesh Mesh, Skin? Skin, Skeleton3D? Skeleton, Transform3D Transform);
    private sealed record RetainedBodyOwner(uint Entity, string ModelPath, Node3D Body,
        AnimationPlayer Player, Node Root, Retained1184Mesh[] BodyMeshes, Retained1184Role[] Roles, float SourceScale, Vector3 FacingScale);
    private sealed record Retained1184Owner(RetainedBodyOwner BodyOwner, Skeleton3D Skeleton,
        int RightBone, BoneAttachment3D Socket, Node3D Prop, Retained1184Mesh[] PropMeshes);
    private sealed record Retained2009Owner(RetainedBodyOwner BodyOwner, Node3D Socket,
        Node3D SocketParent, Node3D Prop, Retained1184Mesh[] PropMeshes);
    private Retained2009Owner? _configuredRetained2009;
    private Retained1184Owner? _configuredRetained1184;
    private RetainedBodyOwner? _configuredRetained1185;
    // Once bound, a stale/replaced native body can never downgrade into Wulai on this actor.
    private bool _configuredRetainedBodyWasBound;

    internal void BindConfiguredRetained1184Body(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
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
        var bodyOwner = CaptureConfiguredRetainedBody(bodyMeshes);
        _configuredRetained1184 = new(bodyOwner, skeleton, bone, socket, prop.Node, propMeshes.Select(CaptureRetainedMesh).ToArray());
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredRetained1184Body()) throw new InvalidDataException("configured_retained1184_binding_changed");
        SetMeta("configured_retained_body", "monster_10011+default3027:owned-converted-presentation");
        SetMeta("configured_retained_motion", "NEW-presentation-not-original-skill-or-damage");
    }

    internal void BindConfiguredRetained1185Body(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            !NewConfiguredPresentationPolicy.IsConfiguredRetained1185(source) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained1185ModelPath ||
            !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 1 || closure[0].Path != ModelPath || _nativeProps.Count != 0 ||
            !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files))
            throw new InvalidDataException("configured_retained1185_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        _configuredRetained1185 = CaptureConfiguredRetainedBody(RetainedNodes(_model).OfType<MeshInstance3D>().ToArray());
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredRetained1185Body()) throw new InvalidDataException("configured_retained1185_binding_changed");
        SetMeta("configured_retained_body", "monster_10021+no-source-prop:owned-converted-presentation");
        SetMeta("configured_retained_motion", "NEW-presentation-not-original-skill-or-damage");
    }

    internal void BindConfiguredRetained2009Body(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            !NewConfiguredPresentationPolicy.IsConfiguredRetained2009(source) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained2009ModelPath ||
            !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 2 || closure[0].Path != ModelPath ||
            closure[1].Path != NewConfiguredPresentationPolicy.Retained2009RightProp)
            throw new InvalidDataException("configured_retained2009_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        if (_nativeProps.Count != 1 || !_nativeProps.TryGetValue("$youshou", out var prop) ||
            prop.Path != NewConfiguredPresentationPolicy.Retained2009RightProp || !RetainedLive(prop.Node) ||
            !_sockets.TryGetValue("$youshou", out var socket) || !RetainedLive(socket) ||
            socket.GetClass() != "Node3D" || socket.Name.ToString() != "$youshou" ||
            socket.GetParent() is not Node3D parent || parent.GetClass() != "Node3D" || parent.Name.ToString() != "Bip001" ||
            !RetainedLive(parent) || !_model.IsAncestorOf(parent) ||
            RetainedNodes(_model).Count(n => n.Name.ToString() == "$youshou") != 1 ||
            DescendantSkeletons(_model).Any(s => s.FindBone("$youshou") >= 0) ||
            prop.Node.GetParent() != socket || !prop.Node.Transform.IsEqualApprox(Transform3D.Identity) ||
            !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files) ||
            !SourceModelLoader.HasExactLoadedSource(prop.Node, closure[1].Path, closure[1].Files))
            throw new InvalidDataException("configured_retained2009_owned_source_node_prop");
        var propMeshes = RetainedNodes(prop.Node).OfType<MeshInstance3D>().ToArray();
        if (propMeshes.Length == 0 || propMeshes.Any(m => m.Skin is not null) ||
            RetainedNodes(prop.Node).OfType<AnimationPlayer>().Any(p => p.GetAnimationList().Length != 0))
            throw new InvalidDataException("configured_retained2009_static_prop");
        var owner = CaptureConfiguredRetainedBody(RetainedNodes(_model).OfType<MeshInstance3D>().Where(m => !prop.Node.IsAncestorOf(m)).ToArray());
        if (owner.Roles.Any(role => !Retained2009SocketTracks(owner, role.Animation, socket)))
            throw new InvalidDataException("configured_retained2009_authored_socket_tracks");
        _configuredRetained2009 = new(owner, socket, parent, prop.Node, propMeshes.Select(CaptureRetainedMesh).ToArray());
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredRetained2009Body()) throw new InvalidDataException("configured_retained2009_binding_changed");
        SetMeta("configured_retained_body", "monster_10122+default4369:owned-converted-presentation");
        SetMeta("configured_retained_socket", "exact-source-Node3D-not-skin-joint");
        SetMeta("configured_retained_motion", "NEW-presentation-not-original-skill-or-damage");
    }

    private static bool Retained2009SocketTracks(RetainedBodyOwner owner, Animation animation, Node3D socket)
    {
        bool position = false, rotation = false;
        for (int i = 0; i < animation.GetTrackCount(); i++)
        {
            var path = animation.TrackGetPath(i);
            if (path.GetSubNameCount() != 0 || owner.Root.GetNodeOrNull<Node>(new NodePath(path.GetConcatenatedNames())) != socket) continue;
            position |= animation.TrackGetType(i) == Animation.TrackType.Position3D;
            rotation |= animation.TrackGetType(i) == Animation.TrackType.Rotation3D;
        }
        return position && rotation;
    }

    private static Retained1184Mesh CaptureRetainedMesh(MeshInstance3D mesh) => new(mesh,
        mesh.Mesh ?? throw new InvalidDataException("configured_retained_mesh_missing"), mesh.Skin,
        mesh.Skin is null ? null : mesh.GetNodeOrNull<Skeleton3D>(mesh.Skeleton), mesh.Transform);

    private bool ConfiguredOriginalScaleMatches(NewConfiguredEntityPresentation source) =>
        NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(source) is { } binding &&
        float.IsFinite(binding.SourceScale) && binding.SourceScale > 0 &&
        SourceModelScale == binding.SourceScale && _facing.Scale == Vector3.One * binding.SourceScale;

    private RetainedBodyOwner CaptureConfiguredRetainedBody(MeshInstance3D[] bodyMeshes, IEnumerable<string>? sourceRoles = null)
    {
        var body = _model!; var player = _anim!; var root = player.GetNodeOrNull<Node>(player.RootNode);
        if (root is null || root != body && !body.IsAncestorOf(root) ||
            bodyMeshes.Length == 0 || !bodyMeshes.Any(m => m.Skin is not null))
            throw new InvalidDataException("configured_retained_body_structure");
        var roles = (sourceRoles ?? new[] { "idle", "run", "attack", "hurt", "death" }).Select(role =>
        {
            if (NewConfiguredPresentationPolicy.RetainedRoleSource(ModelPath, role) is null)
                throw new InvalidDataException("configured_retained_role_contract");
            var names = player.GetAnimationList().Where(n => n == role || n.EndsWith("/" + role, StringComparison.Ordinal)).ToArray();
            if (names.Length != 1) throw new InvalidDataException("configured_retained_role_unique");
            var animation = player.GetAnimation(names[0]);
            if (!RetainedRoleValid(body, root, animation)) throw new InvalidDataException("configured_retained_role_structure");
            return new Retained1184Role(role, names[0], animation);
        }).ToArray();
        return new(EntityId, ModelPath, body, player, root, bodyMeshes.Select(CaptureRetainedMesh).ToArray(), roles, SourceModelScale, _facing.Scale);
    }

    private bool RetainedBodyCurrent(RetainedBodyOwner owner)
    {
        if (!NativePresentation || EntityId != owner.Entity || ModelPath != owner.ModelPath || !RetainedLive(this) ||
            SourceModelScale != owner.SourceScale || _facing.Scale != owner.FacingScale ||
            !ReferenceEquals(_model, owner.Body) || !ReferenceEquals(_anim, owner.Player) ||
            !RetainedLive(owner.Body) || !RetainedLive(owner.Player) || !RetainedLive(owner.Root) ||
            !IsAncestorOf(owner.Body) || !owner.Body.IsAncestorOf(owner.Player) ||
            owner.Player.GetNodeOrNull<Node>(owner.Player.RootNode) != owner.Root ||
            owner.Root != owner.Body && !owner.Body.IsAncestorOf(owner.Root)) return false;
        foreach (var mesh in owner.BodyMeshes)
            if (!RetainedLive(mesh.Node) || !owner.Body.IsAncestorOf(mesh.Node) ||
                !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || !ReferenceEquals(mesh.Node.Skin, mesh.Skin) ||
                mesh.Skin is not null && (!RetainedLive(mesh.Skeleton) || mesh.Node.GetNodeOrNull<Skeleton3D>(mesh.Node.Skeleton) != mesh.Skeleton)) return false;
        foreach (var role in owner.Roles)
            if (!GodotObject.IsInstanceValid(role.Animation) || !owner.Player.HasAnimation(role.Clip) ||
                !ReferenceEquals(owner.Player.GetAnimation(role.Clip), role.Animation)) return false;
        return true;
    }

    internal bool HasConfiguredRetained1184Body()
    {
        if (_configuredRetained1184 is not { } owner || !RetainedBodyCurrent(owner.BodyOwner) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained1184ModelPath ||
            !RetainedLive(owner.Skeleton) || !RetainedLive(owner.Socket) || !RetainedLive(owner.Prop) ||
            owner.Socket.GetParent() != owner.Skeleton || owner.Socket.GetSkeleton() != owner.Skeleton ||
            !owner.BodyOwner.Body.IsAncestorOf(owner.Socket) || owner.Socket.UseExternalSkeleton || owner.Socket.OverridePose ||
            owner.Socket.BoneIdx != owner.RightBone || owner.Socket.BoneName.ToString() != "$youshou" ||
            owner.RightBone >= owner.Skeleton.GetBoneCount() || owner.Skeleton.GetBoneName(owner.RightBone).ToString() != "$youshou" ||
            owner.Prop.GetParent() != owner.Socket || !owner.Prop.Transform.IsEqualApprox(Transform3D.Identity) ||
            !_nativeProps.TryGetValue("$youshou", out var prop) || !ReferenceEquals(prop.Node, owner.Prop) ||
            prop.Path != NewConfiguredPresentationPolicy.Retained1184RightProp ||
            !_sockets.TryGetValue("$youshou", out var socket) || !ReferenceEquals(socket, owner.Socket)) return false;
        foreach (var mesh in owner.PropMeshes)
            if (!RetainedLive(mesh.Node) || !owner.Prop.IsAncestorOf(mesh.Node) ||
                !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || mesh.Node.Skin is not null ||
                !mesh.Node.Transform.IsEqualApprox(mesh.Transform)) return false;
        return true;
    }
    internal bool HasConfiguredRetained1185Body() => _configuredRetained1185 is { } owner &&
        ModelPath == NewConfiguredPresentationPolicy.Retained1185ModelPath && _nativeProps.Count == 0 && RetainedBodyCurrent(owner);
    internal bool HasConfiguredRetained2009Body()
    {
        if (_configuredRetained2009 is not { } owner || !RetainedBodyCurrent(owner.BodyOwner) ||
            ModelPath != NewConfiguredPresentationPolicy.Retained2009ModelPath ||
            !RetainedLive(owner.Socket) || !RetainedLive(owner.SocketParent) || !RetainedLive(owner.Prop) ||
            owner.Socket.GetParent() != owner.SocketParent || !owner.BodyOwner.Body.IsAncestorOf(owner.SocketParent) ||
            owner.Socket.Name.ToString() != "$youshou" || owner.SocketParent.Name.ToString() != "Bip001" ||
            owner.Prop.GetParent() != owner.Socket || !owner.Prop.Transform.IsEqualApprox(Transform3D.Identity) ||
            _nativeProps.Count != 1 || !_nativeProps.TryGetValue("$youshou", out var prop) || !ReferenceEquals(prop.Node, owner.Prop) ||
            prop.Path != NewConfiguredPresentationPolicy.Retained2009RightProp ||
            !_sockets.TryGetValue("$youshou", out var socket) || !ReferenceEquals(socket, owner.Socket)) return false;
        foreach (var mesh in owner.PropMeshes)
            if (!RetainedLive(mesh.Node) || !owner.Prop.IsAncestorOf(mesh.Node) ||
                !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || mesh.Node.Skin is not null ||
                !mesh.Node.Transform.IsEqualApprox(mesh.Transform)) return false;
        return true;
    }
    internal bool HasConfiguredRetainedBody() => HasConfiguredCatalogBody() || HasConfiguredRabbitBody() || HasConfiguredRetained1184Body() || HasConfiguredRetained1185Body() || HasConfiguredRetained2009Body() || HasConfiguredRetained2008Body() || HasConfiguredRetained2006Body() || HasConfiguredRetained2007Body();
    private bool HasConfiguredRetainedBodyRole(string role)
    {
        var owner = HasConfiguredCatalogBody() ? _configuredCatalogBody : HasConfiguredRabbitBody() ? _configuredRabbit : HasConfiguredRetained1184Body() ? _configuredRetained1184!.BodyOwner :
            HasConfiguredRetained1185Body() ? _configuredRetained1185 :
            HasConfiguredRetained2009Body() ? _configuredRetained2009!.BodyOwner :
            HasConfiguredRetained2008Body() ? _configuredRetained2008!.BodyOwner :
            HasConfiguredRetained2006Body() ? _configuredRetained2006!.BodyOwner :
            HasConfiguredRetained2007Body() ? _configuredRetained2007 : null;
        if (owner is null) return false;
        foreach (var value in owner.Roles)
            if (value.Name == role) return
                // These receipt/cue consumers are one-shots; do not rewrite a source looping clip to fit them.
                (role is not ("attack" or "hurt" or "death") || value.Animation.LoopMode == Animation.LoopModeEnum.None) &&
                RetainedRoleValid(owner.Body, owner.Root, value.Animation) &&
                (_configuredRetained2009 is null || Retained2009SocketTracks(owner, value.Animation, _configuredRetained2009.Socket)) &&
                (_configuredRetained2008 is null || Retained2008SocketTracks(_configuredRetained2008, value));
        return false;
    }
    // Keep the established wrapper and generated method surface for existing consumers.
    private bool HasConfiguredRetained1184Role(string role) => HasConfiguredRetained1184Body() && HasConfiguredRetainedBodyRole(role);
    private bool AllowsConfiguredWulaiFallback() => !_configuredRetainedBodyWasBound &&
        _configuredRetained1184 is null && _configuredRetained1185 is null && _configuredRetained2009 is null && _configuredRetained2008 is null && _configuredRetained2006 is null && _configuredRetained2007 is null && NativePresentation &&
        ModelPath == NewWorldSourceMotionAssets.WulaiModel && RetainedLive(this) && RetainedLive(_model) && RetainedLive(_anim) &&
        IsAncestorOf(_model!) && _model!.IsAncestorOf(_anim!) && NewWorldSourceMotionAssets.ExactWulai(_model);
    private string ConfiguredRetainedRoleSource(string role) => HasConfiguredRetainedBody() ?
        NewConfiguredPresentationPolicy.RetainedRoleSource(ModelPath, role) ?? "unavailable" : "unavailable";

    private bool AllowsConfiguredFieldModel(NewConfiguredEntityPresentation source, NewConfiguredMeshChoice choice, string wireKind)
    {
        if (NewConfiguredPresentationPolicy.IsConfiguredRetainedBody(source) && wireKind == "NEW-Wulai-placeholder")
            return ModelPath == NewConfiguredPresentationPolicy.ConfiguredRetainedBodyPath(source) && HasConfiguredRetainedBody() ||
                AllowsConfiguredWulaiFallback();
        // This experimental wire tag names the presentation route, not the source identity.
        // Exact original Wulai remains non-fallback; all current native body/player ownership
        // checks (including never downgrading a previously retained owner) still apply.
        if (wireKind == "NEW-Wulai-placeholder" && source.Role == "Monster" &&
            source.PrototypeId == NewConfiguredPresentationPolicy.WulaiPrototypeId &&
            source.ModelId == NewConfiguredPresentationPolicy.WulaiModelId &&
            source.ModelBindingVerified && source.ResourceName == NewConfiguredPresentationPolicy.WulaiResource &&
            !choice.IsFallback && choice.ResourceName == NewConfiguredPresentationPolicy.WulaiResource &&
            choice.ModelPath == NewConfiguredPresentationPolicy.WulaiModelPath)
            return ModelPath == NewConfiguredPresentationPolicy.WulaiModelPath && AllowsConfiguredWulaiFallback();
        return AllowsConfiguredWulaiFallback() && ModelPath == choice.ModelPath &&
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
