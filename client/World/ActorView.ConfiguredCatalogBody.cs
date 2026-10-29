using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private RetainedBodyOwner? _configuredCatalogBody;
    private IReadOnlyDictionary<string, bool>? _configuredCatalogRoleLoops;
    private ConfiguredNpcPropOwner[] _configuredCatalogProps = Array.Empty<ConfiguredNpcPropOwner>();
    private bool _configuredCatalogPropsRetired;
    internal void BindConfiguredCatalogBody(NewConfiguredEntityPresentation source, IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        var binding = NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(source);
        if (_configuredRetainedBodyWasBound || _configuredCatalogPropsRetired || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            binding is null || binding.Contract is not ("body-only-five-role" or "body-available-roles" or "body-source-props") || ModelPath != binding.ModelPath ||
            !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count < 1 || closure[0].Path != ModelPath ||
            !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files))
            throw new InvalidDataException("configured_catalog_body_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure); RequireConfiguredBodyStructure();
        // The same exact source-prop helper has no role/gameplay grant by itself.
        // Generic owner authority is still this Monster catalog binding, not the NPC owner.
        var props = CaptureConfiguredNpcProps(closure, binding.LeftPropPath, binding.RightPropPath);
        RequireConfiguredNpcBodyTopology(_model!, closure[0], binding.SourceSkinCount, props);
        // Apply the original per-clip loop flag, not a blanket five-role preset.
        // Playback capabilities may reject a looping combat role without replacing its body.
        if (binding.SourceRoleLoops is null || binding.SourceRoleLoops.Count != binding.Roles.Count)
            throw new InvalidDataException("configured_catalog_source_loops_missing");
        foreach (var role in binding.SourceRoleLoops)
        {
            var names = _anim!.GetAnimationList().Where(name => name == role.Key || name.EndsWith("/" + role.Key, StringComparison.Ordinal)).ToArray();
            if (names.Length != 1) throw new InvalidDataException("configured_catalog_source_loop_role");
            _anim.GetAnimation(names[0]).LoopMode = role.Value ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
        }
        _configuredCatalogBody = CaptureConfiguredRetainedBody(ConfiguredNpcBodyNodes(_model!, props).OfType<MeshInstance3D>().ToArray(), binding.Roles.Keys);
        _configuredCatalogProps = props;
        _configuredCatalogRoleLoops = binding.SourceRoleLoops;
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredCatalogBody()) throw new InvalidDataException("configured_catalog_body_binding_changed");
        SetMeta("configured_retained_body", binding.ResourceName + ":owned-mobile-source-body");
        SetMeta("configured_retained_motion", "NEW-visual-only-no-GS-AI-or-stat-transfer");
    }
    private bool HasConfiguredCatalogBody()
    {
        if (_configuredCatalogPropsRetired || _configuredCatalogBody is not { } owner) return false;
        bool current = NewConfiguredPresentationPolicy.IsConfiguredCatalogBodyPath(ModelPath) &&
            _nativeProps.Count == _configuredCatalogProps.Length &&
            _configuredCatalogProps.All(prop => ConfiguredNpcPropCurrent(prop, true)) &&
            RetainedBodyCurrent(owner) && _configuredCatalogRoleLoops is { } loops && loops.Count == owner.Roles.Length &&
            owner.Roles.All(role => loops.TryGetValue(role.Name, out var loop) &&
                role.Animation.LoopMode == (loop ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None));
        if (current && _configuredCatalogProps.Length > 0)
        {
            var meshes = ConfiguredNpcBodyNodes(owner.Body, _configuredCatalogProps).OfType<MeshInstance3D>().ToArray();
            var players = ConfiguredNpcBodyNodes(owner.Body, _configuredCatalogProps).OfType<AnimationPlayer>().ToArray();
            current = meshes.Length == owner.BodyMeshes.Length &&
                meshes.All(mesh => owner.BodyMeshes.Any(saved => ReferenceEquals(saved.Node, mesh))) &&
                players.Length == 1 && ReferenceEquals(players[0], owner.Player);
        }
        if (current) return true;
        if (_configuredCatalogProps.Length > 0)
        {
            // A corrupted source-prop graph cannot recover by restoring a node later.
            // Clear the grant before native Stop so no callback can re-use the old owner.
            _configuredCatalogPropsRetired = true; _configuredCatalogBody = null;
            if (GodotObject.IsInstanceValid(owner.Player)) owner.Player.Stop(keepState: true);
        }
        return false;
    }
}
