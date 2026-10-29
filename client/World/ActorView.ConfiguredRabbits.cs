using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private RetainedBodyOwner? _configuredRabbit;
    internal void BindConfiguredRabbitBody(NewConfiguredEntityPresentation source,
        IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            !NewConfiguredPresentationPolicy.IsConfiguredRetainedRabbit(source) ||
            ModelPath != NewConfiguredPresentationPolicy.RabbitModelPath(source.PrototypeId) ||
            !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 1 || closure[0].Path != ModelPath || _nativeProps.Count != 0 ||
            !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files))
            throw new InvalidDataException("configured_rabbit_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        _configuredRabbit = CaptureConfiguredRetainedBody(RetainedNodes(_model).OfType<MeshInstance3D>().ToArray());
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredRabbitBody()) throw new InvalidDataException("configured_rabbit_binding_changed");
        SetMeta("configured_retained_body", source.ResourceName + ":owned-mobile-source-rabbit");
        SetMeta("configured_retained_motion", "NEW-visual-only-no-GS-AI-or-stat-transfer");
    }
    private bool HasConfiguredRabbitBody() => _configuredRabbit is { } owner &&
        ModelPath is "res://assets/characters/monster_10025.gltf" or "res://assets/characters/monster_10026.gltf" &&
        _nativeProps.Count == 0 && RetainedBodyCurrent(owner);
}
