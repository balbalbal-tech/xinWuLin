using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
    private RetainedBodyOwner? _configuredCatalogBody;
    internal void BindConfiguredCatalogBody(NewConfiguredEntityPresentation source, IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        var binding = NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(source);
        if (_configuredRetainedBodyWasBound || !NativePresentation || EntityId != source.EntityId || !ConfiguredOriginalScaleMatches(source) ||
            binding is null || binding.Contract != "body-only-five-role" || ModelPath != binding.ModelPath ||
            !RetainedLive(_model) || !RetainedLive(_anim) || !_model!.IsAncestorOf(_anim!) ||
            closure.Count != 1 || closure[0].Path != ModelPath || _nativeProps.Count != 0 ||
            !SourceModelLoader.HasExactLoadedSource(_model, closure[0].Path, closure[0].Files))
            throw new InvalidDataException("configured_catalog_body_owner");
        MobileBootstrapAssets.VerifyLoaded(this, closure); RequireConfiguredBodyStructure();
        RequireOriginalLoadedTopology(_model!, closure[0], binding.SourceSkinCount);
        _configuredCatalogBody = CaptureConfiguredRetainedBody(RetainedNodes(_model).OfType<MeshInstance3D>().ToArray());
        _configuredRetainedBodyWasBound = true;
        if (!HasConfiguredCatalogBody()) throw new InvalidDataException("configured_catalog_body_binding_changed");
        SetMeta("configured_retained_body", binding.ResourceName + ":owned-mobile-source-body");
        SetMeta("configured_retained_motion", "NEW-visual-only-no-GS-AI-or-stat-transfer");
    }
    private static void RequireOriginalLoadedTopology(Node3D body, MobileBootstrapAssets.ModelClosure closure, int expectedSkinCount)
    {
        if (closure.Topology is not { } topology || topology.SkinCount != expectedSkinCount || topology.SkinCount < 1)
            throw new InvalidDataException("original_loaded_topology_missing");
        var meshes = RetainedNodes(body).OfType<MeshInstance3D>().ToArray();
        if (meshes.Count(mesh => mesh.Skin is not null) != topology.SkinnedMeshNodes ||
            meshes.Count(mesh => mesh.Skin is null) != topology.RigidMeshNodes || topology.SkinnedMeshNodes < 1 ||
            RetainedNodes(body).OfType<AnimationPlayer>().Count() != 1 ||
            RetainedNodes(body).OfType<AnimationPlayer>().Single().GetAnimationList().Length != topology.AnimationCount)
            throw new InvalidDataException("original_loaded_mesh_or_player_topology");
    }
    private bool HasConfiguredCatalogBody() => _configuredCatalogBody is { } owner &&
        NewConfiguredPresentationPolicy.IsConfiguredCatalogBodyPath(ModelPath) && _nativeProps.Count == 0 && RetainedBodyCurrent(owner);
}
