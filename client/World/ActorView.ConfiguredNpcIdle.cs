using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private sealed record ConfiguredNpcIdleOwner(NewConfiguredEntityPresentation Source, long Epoch, Func<bool> EpochCurrent,
        string ModelPath, Node3D Body, AnimationPlayer Player, Node AnimationRoot, string Clip, Animation Idle,
        Retained1184Mesh[] Meshes, int SkinnedCount, int RigidCount, float SourceScale, IReadOnlyDictionary<string, Animation> OriginalClips, ConfiguredNpcPropOwner[] Props);
    private ConfiguredNpcIdleOwner? _configuredNpcIdleOwner;
    private bool _configuredNpcIdleWasBound, _configuredNpcIdleRetired, _configuredNpcIdleBinding, _configuredNpcIdleReleasing;
    internal void BindConfiguredNpcIdleBody(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure, long epoch, Func<bool> epochCurrent)
    {
        ArgumentNullException.ThrowIfNull(epochCurrent);
        if (_configuredNpcIdleWasBound || _configuredNpcIdleRetired || _configuredNpcIdleBinding)
            throw new InvalidDataException("configured_npc_idle_rebind_or_reentry");
        _configuredNpcIdleBinding = true;
        try
        {
            var binding = NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(source);
            if (_configuredNpcIdleWasBound || _configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId ||
                source.Generation <= 0 || epoch <= 0 || !ObserveConfiguredNpcEpoch(epochCurrent) || _configuredNpcIdleRetired || _configuredNpcIdleWasBound || _configuredNpcIdleOwner is not null || binding is null || binding.Contract != "npc-body-idle" || ModelPath != binding.ModelPath ||
                SourceModelScale != binding.SourceScale || _facing.Scale != Vector3.One * binding.SourceScale ||
                !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
                closure.Count < 1 || closure[0].Path != ModelPath ||
                !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files))
                throw new InvalidDataException("configured_npc_idle_owner");
            MobileBootstrapAssets.VerifyLoaded(this, closure); RequireConfiguredBodyStructure();
            var props = CaptureConfiguredNpcProps(closure, binding.LeftPropPath, binding.RightPropPath);
            RequireConfiguredNpcBodyTopology(_model!, closure[0], binding.SourceSkinCount, props);
            var player = _anim!; var body = _model!; var root = player.GetNodeOrNull<Node>(player.RootNode);
            var clips = player.GetAnimationList().Where(x => x == "idle" || x.EndsWith("/idle", StringComparison.Ordinal)).ToArray();
            if (root is null || clips.Length != 1 || player.GetAnimationList().Length != binding.Roles.Count ||
                ConfiguredNpcBodyNodes(body, props).OfType<AnimationPlayer>().Count() != 1)
                throw new InvalidDataException("configured_npc_idle_unique_role");
            var idle = player.GetAnimation(clips[0]);
            var meshes = ConfiguredNpcBodyNodes(body, props).OfType<MeshInstance3D>().ToArray();
            if (!RetainedRoleValid(body, root, idle) || idle.LoopMode != Animation.LoopModeEnum.Linear ||
                meshes.Count(x => x.Skin is not null) < 1 ||
                binding.SkinnedMeshCount >= 0 && (meshes.Count(x => x.Skin is not null) != binding.SkinnedMeshCount ||
                meshes.Count(x => x.Skin is null) != binding.RigidMeshCount))
                throw new InvalidDataException("configured_npc_idle_source_structure");
            _configuredNpcIdleOwner = new(source, epoch, epochCurrent, binding.ModelPath, body, player, root, clips[0], idle,
                meshes.Select(CaptureRetainedMesh).ToArray(), meshes.Count(x => x.Skin is not null), meshes.Count(x => x.Skin is null), binding.SourceScale,
                player.GetAnimationList().ToDictionary(name => name, name => player.GetAnimation(name), StringComparer.Ordinal), props);
            _configuredNpcIdleWasBound = true;
            if (!HasConfiguredNpcIdleBody()) throw new InvalidDataException("configured_npc_idle_owner_changed");
            _playing = ""; Play("idle");
            if (!HasConfiguredNpcIdleBody()) throw new InvalidDataException("configured_npc_idle_released_during_play");
            SetMeta("configured_npc_body", binding.ResourceName + ":owned-original-idle-only");
            SetMeta("configured_npc_authority", "NEW-visual-only-no-combat-or-Talk-grant");
        }
        finally { _configuredNpcIdleBinding = false; }
    }

    internal bool HasConfiguredNpcIdleBody()
    {
        if (ConfiguredNpcIdleBodyCurrent()) return true;
        if (_configuredNpcIdleOwner is not null) ReleaseConfiguredNpcIdleBody();
        return false;
    }
    private bool ConfiguredNpcIdleRootCurrent(ConfiguredNpcIdleOwner owner) =>
        NativePresentation && IsInsideTree() && RetainedLive(this) && owner.Epoch > 0 && ObserveConfiguredNpcEpoch(owner.EpochCurrent) &&
        !_configuredNpcIdleRetired && ReferenceEquals(_configuredNpcIdleOwner, owner) &&
        EntityId == owner.Source.EntityId && ModelPath == owner.ModelPath && SourceModelScale == owner.SourceScale &&
        _facing.Scale == Vector3.One * owner.SourceScale && _nativeProps.Count == owner.Props.Length && owner.Props.All(p => ConfiguredNpcPropCurrent(p, false)) &&
        ReferenceEquals(_model, owner.Body) && ReferenceEquals(_anim, owner.Player) &&
        RetainedLive(owner.Body) && RetainedLive(owner.Player) && RetainedLive(owner.AnimationRoot) &&
        IsAncestorOf(owner.Body) && owner.Body.IsAncestorOf(owner.Player) &&
        owner.Player.GetNodeOrNull<Node>(owner.Player.RootNode) == owner.AnimationRoot &&
        (owner.AnimationRoot == owner.Body || owner.Body.IsAncestorOf(owner.AnimationRoot)) &&
        GodotObject.IsInstanceValid(owner.Idle) && owner.Player.HasAnimation(owner.Clip) &&
        ReferenceEquals(owner.Player.GetAnimation(owner.Clip), owner.Idle) && owner.Idle.LoopMode == Animation.LoopModeEnum.Linear &&
        !_configuredNpcIdleRetired && ReferenceEquals(_configuredNpcIdleOwner, owner);
    private bool ConfiguredNpcIdleBodyCurrent()
    {
        if (_configuredNpcIdleOwner is not { } owner || !NativePresentation || !IsInsideTree() || !RetainedLive(this) ||
            !ObserveConfiguredNpcEpoch(owner.EpochCurrent) || _configuredNpcIdleRetired || !ReferenceEquals(_configuredNpcIdleOwner, owner) || owner.Epoch <= 0 || EntityId != owner.Source.EntityId ||
            !NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(owner.Source) ||
            ModelPath != NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(owner.Source)!.ModelPath ||
            SourceModelScale != owner.SourceScale || _facing.Scale != Vector3.One * owner.SourceScale || (_nativeProps.Count != owner.Props.Length || owner.Props.Any(p => !ConfiguredNpcPropCurrent(p, true))) ||
            !ReferenceEquals(_model, owner.Body) || !ReferenceEquals(_anim, owner.Player) ||
            !RetainedLive(owner.Body) || !RetainedLive(owner.Player) || !RetainedLive(owner.AnimationRoot) ||
            !IsAncestorOf(owner.Body) || !owner.Body.IsAncestorOf(owner.Player) ||
            owner.Player.GetNodeOrNull<Node>(owner.Player.RootNode) != owner.AnimationRoot ||
            owner.AnimationRoot != owner.Body && !owner.Body.IsAncestorOf(owner.AnimationRoot) ||
            !GodotObject.IsInstanceValid(owner.Idle) || !owner.Player.HasAnimation(owner.Clip) ||
            !ReferenceEquals(owner.Player.GetAnimation(owner.Clip), owner.Idle) ||
            owner.Player.GetAnimationList().Length != owner.OriginalClips.Count || owner.Idle.LoopMode != Animation.LoopModeEnum.Linear) return false;
        foreach (var clip in owner.OriginalClips)
            if (!GodotObject.IsInstanceValid(clip.Value) || !owner.Player.HasAnimation(clip.Key) ||
                !ReferenceEquals(owner.Player.GetAnimation(clip.Key), clip.Value)) return false;
        var currentMeshes = ConfiguredNpcBodyNodes(owner.Body, owner.Props).OfType<MeshInstance3D>().ToArray();
        var currentPlayers = ConfiguredNpcBodyNodes(owner.Body, owner.Props).OfType<AnimationPlayer>().ToArray();
        if (currentMeshes.Length != owner.Meshes.Length ||
            currentMeshes.Any(mesh => !RetainedLive(mesh) || !owner.Meshes.Any(saved => ReferenceEquals(saved.Node, mesh))) ||
            currentPlayers.Length != 1 || !ReferenceEquals(currentPlayers[0], owner.Player)) return false;
        foreach (var mesh in owner.Meshes)
            if (!RetainedLive(mesh.Node) || !owner.Body.IsAncestorOf(mesh.Node) ||
                !ReferenceEquals(mesh.Node.Mesh, mesh.Mesh) || !ReferenceEquals(mesh.Node.Skin, mesh.Skin) ||
                mesh.Skin is not null && (!RetainedLive(mesh.Skeleton) || mesh.Node.GetNodeOrNull<Skeleton3D>(mesh.Node.Skeleton) != mesh.Skeleton)) return false;
        return !_configuredNpcIdleRetired && ReferenceEquals(_configuredNpcIdleOwner, owner) &&
            owner.Meshes.Count(x => x.Skin is not null) == owner.SkinnedCount && owner.Meshes.Count(x => x.Skin is null) == owner.RigidCount;
    }
    private bool TryPlayConfiguredNpcIdle(string role)
    {
        if (!_configuredNpcIdleWasBound && !_configuredNpcIdleRetired) return false;
        var owner = _configuredNpcIdleOwner;
        if (owner is null) return true;
        if (!ConfiguredNpcIdleRootCurrent(owner)) { ReleaseConfiguredNpcIdleBody(); return true; }
        if (role != "idle" || Dead)
        {
            if (owner.Player.IsPlaying()) owner.Player.Stop();
            _playing = ""; return true;
        }
        // Stable idle does not allocate a fresh whole-prefab mesh walk every frame.
        // Binding, replay and picking use the complete original-topology check.
        if (_playing == "idle" && owner.Player.IsPlaying() && owner.Player.CurrentAnimation == owner.Clip) return true;
        if (!HasConfiguredNpcIdleBody() || !ReferenceEquals(_configuredNpcIdleOwner, owner)) return true;
        owner.Player.Play(owner.Clip, 0, 1);
        if (_configuredNpcIdleRetired || !ReferenceEquals(_configuredNpcIdleOwner, owner)) return true;
        _playing = "idle"; _playingSpeed = 1; return true;
    }
    private bool ObserveConfiguredNpcEpoch(Func<bool> current)
    {
        try { return current(); }
        catch (Exception error)
        {
            ReleaseConfiguredNpcIdleBody();
            if (GodotObject.IsInstanceValid(this)) SetMeta("configured_npc_epoch_fault", error.GetType().Name);
            return false; // Unknown callback failure is never a current-owner witness.
        }
    }
    internal void ReleaseConfiguredNpcIdleBody()
    {
        _configuredNpcIdleRetired = true;
        if (_configuredNpcIdleReleasing) return;
        _configuredNpcIdleReleasing = true;
        var owner = _configuredNpcIdleOwner;
        _configuredNpcIdleOwner = null; _playing = ""; // Clear before native callbacks; never downgrade a retired Actor.
        try
        {
            var player = owner?.Player ?? _anim;
            if (RetainedLive(player) && player!.IsPlaying()) player.Stop(keepState: true); // Retire playback without resolving detached animation root/reset tracks.
        }
        finally { _configuredNpcIdleReleasing = false; }
    }
}
