using Godot;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Snapshot reconciliation selects the terminal original pose synchronously.
    // It never presents the historical death transition again on reconnect.
    internal void ReconcileActiveSkillLife(bool dead)
    {
        if (!dead) { if (Dead) UpdateState(DesiredPosition, false, false); return; }
        string actual = TrainingClip("death");
        double length = TrainingClipLength("death");
        _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop(); _trainingPlayback = false;
        Dead = true; _moving = false; _actionTime = 999; _playing = "death";
        WakeConfiguredIdleAnimation();
        _anim!.GetAnimation(actual).LoopMode = Animation.LoopModeEnum.None;
        _anim.Stop(); _anim.Play(actual, 0); _anim.Advance(0); _anim.Seek(length, true); _anim.Pause();
    }
    /// <summary>NEW explicit reaction ownership for a validated Hurt/Death event.
    /// Uses the original imported clip and its real length; does not invent motion.</summary>
    internal void PlayActiveSkillReaction(string kind)
    {
        if (kind is not ("hurt" or "death")) throw new InvalidDataException("active_skill_reaction_kind");
        if (Dead && kind != "death") throw new InvalidDataException("active_skill_reaction_after_death");
        double duration = TrainingClipLength(kind);
        string actual = TrainingClip(kind);
        _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop();
        _trainingPlayback = false;
        Dead = kind == "death";
        _moving = false; _actionTime = Dead ? 999 : duration; _playing = kind;
        WakeConfiguredIdleAnimation();
        _anim!.GetAnimation(actual).LoopMode = Animation.LoopModeEnum.None;
        _anim.Stop(); _anim.Play(actual, 0); _anim.Advance(0);
    }
}
