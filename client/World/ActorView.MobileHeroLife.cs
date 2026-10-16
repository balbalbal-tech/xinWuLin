using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    internal void ApplyMobileHeroLifePose(bool dead)
    {
        if (!NativePresentation || ModelPath != TrainingAssets.Model || _mounted ||
            !IsInsideTree() || IsQueuedForDeletion() || _model is null || !GodotObject.IsInstanceValid(_model) ||
            !TrainingAssets.IsExactLoadedAvatar(_model) || _anim is null || !GodotObject.IsInstanceValid(_anim))
            throw new InvalidDataException("hero_life_original_actor_unavailable");
        if (Dead == dead) return;
        string clip = dead ? "death" : "idle";
        string actual = TrainingClip(clip);
        if (_anim.GetAnimation(actual).GetTrackCount() == 0)
            throw new InvalidDataException("hero_life_original_tracks_missing");
        _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop();
        _wenshuSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop();
        _trainingPlayback = false; _trainingPlaybackOwner = "";
        // No health, world position or packet is synthesized by this pose change.
        UpdateState(Position, moving: false, dead: dead, snap: true);
    }
}
