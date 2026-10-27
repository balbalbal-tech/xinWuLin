using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Called only after a current actual176 was consumed by the mobile owner.
    // Replay an existing native track once; no fallback clip or gameplay state.
    internal void PlayMobileRetaliationAction(bool attacker)
    {
        string model = attacker ? MobileBootstrapAssets.CombatHumanoidModel : TrainingAssets.Model;
        if (!NativePresentation || ModelPath != model || Dead || _mounted || !IsInsideTree() || IsQueuedForDeletion() ||
            _model is null || !GodotObject.IsInstanceValid(_model) || !_model.IsInsideTree() || _model.IsQueuedForDeletion() ||
            _model.GetParent() != _facing || _anim is null || !GodotObject.IsInstanceValid(_anim) ||
            !_anim.IsInsideTree() || _anim.IsQueuedForDeletion() || !_model.IsAncestorOf(_anim))
            throw new InvalidDataException("retaliation_original_actor_unavailable");
        if (!attacker && !TrainingAssets.IsExactLoadedAvatar(_model))
            throw new InvalidDataException("retaliation_original_hero_unbound");
        // Original HealthComponent.OnNetDamage does not interrupt spell animation.
        // This NEW positive-damage feedback must not retire a still-owned Chant.
        if (!attacker && SourceSkillHoldsAnimation) return;
        string clip = attacker ? "attack" : "hurt";
        string actual = TrainingClip(clip);
        double duration = TrainingClipLength(clip); // actual imported length, never a guessed timer
        var animation = _anim.GetAnimation(actual);
        if (animation.GetTrackCount() == 0) throw new InvalidDataException("retaliation_original_tracks_missing");
        // An actual flinch takes the visual pose from a currently running source
        // sampler. It sends no cancel and does not change the server's cast owner.
        _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop();
        _wenshuSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop();
        _trainingPlayback = false; _trainingPlaybackOwner = "";
        _actionTime = duration; _playing = clip; _playingSpeed = 1;
        animation.LoopMode = Animation.LoopModeEnum.None;
        WakeConfiguredIdleAnimation();
        _anim.Stop(); _anim.Play(actual, 0, 1); _anim.Advance(0);
        // Existing ActorView action expiry returns to actual locomotion; position,
        // heading, health and Dead retain their existing network-owned paths.
    }
}
