using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    private ConfiguredIdleAnimationBudget? _configuredIdleBudget;
    private ConfiguredIdleEnvelope? _configuredIdleEnvelope;
    private bool _configuredIdleOwnsPause;
    private double _configuredIdleOutsideSeconds;
    // Called only after configured-world body/loaded-resource validation. Never
    // opt heroes, unknown models, missing bodies or other game modes into this.
    internal void ConfigureConfiguredIdleAnimation(ConfiguredIdleAnimationBudget budget)
    {
        WakeConfiguredIdleAnimation(); _configuredIdleBudget = null; _configuredIdleEnvelope = null;
        if (_model is null || !IdleTreeSupported(_model, out int players) || players != 1) return;
        if (!NativePresentation || ConfiguredBodyMissing || ModelPath != "res://assets/characters/monster_10019.gltf" || _anim is null) return;
        var envelope = ConfiguredIdleEnvelope.Create(_anim, _sourceMeshes.Values);
        if (envelope is null) return;
        _configuredIdleEnvelope = envelope; _configuredIdleBudget = budget;
    }
    private static bool IdleTreeSupported(Node node, out int players)
    {
        players = node is AnimationPlayer ? 1 : 0;
        if (node is SkeletonModifier3D or AnimationTree || node.GetScript().VariantType != Variant.Type.Nil) return false;
        foreach (Node child in node.GetChildren())
        {
            if (!IdleTreeSupported(child, out int count)) return false;
            players += count;
        }
        return true;
    }
    private void WakeConfiguredIdleAnimation()
    {
        _configuredIdleOutsideSeconds = 0;
        if (!_configuredIdleOwnsPause) return;
        _configuredIdleOwnsPause = false;
        if (_anim is not null && GodotObject.IsInstanceValid(_anim)) _anim.Active = true;
    }
    private void TickConfiguredIdleAnimation(double delta)
    {
        var envelope = _configuredIdleEnvelope;
        if (_configuredIdleBudget is null || envelope is null) return;
        // Receipt/lease/one-shot owners must retain real AnimationFinished. A
        // completed receipt remains excluded until its normal owner releases it.
        bool idle = !Dead && !_moving && !_mounted && !_trainingPlayback && _actionTime <= 0 &&
            _snapshotMotion is null && _predictedMotion is null && !SourceSkillHoldsAnimation &&
            _sourceSkillAnimation is null && _jiayeSkillAnimation is null && _fuhuSkillAnimation is null &&
            _wenshuSkillAnimation is null && _weituoSkillAnimation is null && _zhanmoSkillAnimation is null &&
            _newWorldUnarmed is null && !_newWorldCorpse.Active && _newWorldTargetClip.Length == 0 &&
            _all31Clip.Length == 0 && _all31Death.Owner is null && _all31Finished is null &&
            _playing == "idle" && _sourceMeshes.Count == 1 && _nativeProps.Count == 0 && _weaponAttachment is null &&
            IsInsideTree() && !IsQueuedForDeletion() && IsVisibleInTree() && _anim is not null &&
            GodotObject.IsInstanceValid(_anim) && _anim.CurrentAnimation == "idle" && _anim.IsPlaying() &&
            envelope.Clip.LoopMode == Animation.LoopModeEnum.Linear && _anim.GetAnimation("idle") == envelope.Clip;
        if (!idle || !double.IsFinite(delta) || delta < 0 || delta > .5 ||
            !envelope.WorldSphere(out var center, out float radius) ||
            !_configuredIdleBudget.Outside(center, radius, _configuredIdleOwnsPause))
        { WakeConfiguredIdleAnimation(); return; }
        if (_configuredIdleOwnsPause)
        {
            // Another owner explicitly resumed it; relinquish and dwell anew.
            if (_anim!.Active) { _configuredIdleOwnsPause = false; _configuredIdleOutsideSeconds = 0; }
            return;
        }
        if (!_anim!.Active) { _configuredIdleOutsideSeconds = 0; return; } // never own an external pause
        _configuredIdleOutsideSeconds += delta;
        if (_configuredIdleOutsideSeconds < .5) return;
        _anim.Active = false; _configuredIdleOwnsPause = true;
    }
}
