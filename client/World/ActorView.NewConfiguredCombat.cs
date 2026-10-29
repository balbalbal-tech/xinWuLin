using Godot;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    private long _newConfiguredCombatLife;
    private uint _configuredStaticWoodstakeEntity;
    private Node3D? _configuredStaticWoodstakeBody;
    // Only the configured renderer calls this after actual closure + native mesh
    // validation. This is local display eligibility, never server combat authority.
    internal void BindConfiguredStaticWoodstakeBody(NewConfiguredEntityPresentation source, IReadOnlyList<MobileBootstrapAssets.ModelClosure> closure)
    {
        if (!NativePresentation || EntityId != source.EntityId ||
            !NewConfiguredPresentationPolicy.IsConfiguredStaticWoodstake(source) ||
            ModelPath != NewConfiguredPresentationPolicy.StaticWoodstakeModelPath || SourceMeshCount <= 0 ||
            _model is null || _anim is not null && _anim.GetAnimationList().Length != 0 ||
            _sourceMeshes.Values.Any(mesh => mesh.Skin is not null))
            throw new InvalidDataException("configured_static_health_body_binding");
        MobileBootstrapAssets.VerifyLoaded(this, closure);
        RequireConfiguredBodyStructure();
        _configuredStaticWoodstakeBody = _model;
        _configuredStaticWoodstakeEntity = source.EntityId;
        CaptureStaticFieldOwner(source);
    }
    // Authoritative configured-health display only; no local damage or life grant.
    internal bool ApplyNewConfiguredCombatHealth(long generation, long targetRevision, int hp, int maxHp)
    {
        if (!NativePresentation || (!AllowsConfiguredWulaiFallback() &&
            !HasConfiguredRetainedBody() && !(_configuredStaticWoodstakeEntity == EntityId && _configuredStaticWoodstakeEntity != 0 &&
              _configuredStaticWoodstakeBody is not null && ReferenceEquals(_model, _configuredStaticWoodstakeBody) &&
              GodotObject.IsInstanceValid(_configuredStaticWoodstakeBody) && !_configuredStaticWoodstakeBody.IsQueuedForDeletion() &&
              ModelPath == NewConfiguredPresentationPolicy.StaticWoodstakeModelPath)) || generation is <= 0 or > int.MaxValue || generation < _newConfiguredCombatLife || targetRevision < 1 || hp is < 0 or > 100 || maxHp != 100) return false;
        if (generation != _newConfiguredCombatLife)
        {
            // A bar binds one life permanently. Retire it before the server's new life is displayed.
            if (_overheadHealth is not null)
            {
                _overheadHealth.Hide(); RemoveChild(_overheadHealth); _overheadHealth.QueueFree(); _overheadHealth = null;
            }
            _newConfiguredCombatLife = generation;
        }
        if (!SetOverheadHealth((int)generation, targetRevision, hp, maxHp)) return false;
        if (ActorOverheadHealthBar.ResourceDiagnostic != "original_bg_0033_bg_0038_ready") throw new InvalidDataException("combat_original_health_atlas_unavailable");
        if (hp == 0) SetSelected(false);
        UpdateState(Position, moving: false, dead: hp == 0, snap: true);
        Visible = hp > 0; // Explicit NEW disappearance, not recovered monster death animation/effect.
        return true;
    }
}
