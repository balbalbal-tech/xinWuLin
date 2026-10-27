using Godot;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    // NEW admitted-176 feedback adapter, not a replacement for general Action.
    // Distinct accepted hits must restart the imported hurt track even while the
    // previous hurt is playing. Play intentionally deduplicates locomotion clips.
    internal void ReplayMobileBladeRootHurt()
    {
        if (Dead) return;
        string actual = TrainingClip("hurt");
        double duration = TrainingClipLength("hurt");
        var animation = _anim!.GetAnimation(actual);
        if (animation.GetTrackCount() == 0)
            throw new InvalidDataException("blade_root_original_hurt_tracks_missing");
        _trainingPlayback = false; _trainingPlaybackOwner = "";
        _actionTime = duration; _playing = "hurt"; _playingSpeed = 1;
        animation.LoopMode = Animation.LoopModeEnum.None;
        WakeConfiguredIdleAnimation();
        _anim.Stop(); _anim.Play(actual, 0, 1); _anim.Advance(0);
        // Position, heading and life remain with their authoritative consumers.
    }

    // NEW local presentation ownership, admitted only by the blade193 adapter.
    // A route's cached idle tangent cannot undo the already confirmed cast turn.
    private object? _mobileBladeIdleHeadingOwner;
    internal void SetMobileBladeIdleHeading(object owner, float degrees)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (Dead) return;
        SetSourceHeading(degrees);
        _mobileBladeIdleHeadingOwner = owner;
    }
    internal void ClearMobileBladeIdleHeading(object owner)
    {
        if (ReferenceEquals(_mobileBladeIdleHeadingOwner, owner)) _mobileBladeIdleHeadingOwner = null;
    }

    // Called only by the mobile movement consumer. A server-confirmed original
    // skill sampler owns facing until it ends; real movement retires that hold.
    // This never moves the actor or changes any server combat resource.
    internal void SetMobileMotionHeading(float degrees, bool moving)
    {
        if (moving) { _mobileBladeIdleHeadingOwner = null; _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop(); }
        if (!Dead && (SourceSkillHoldsAnimation || _mobileBladeIdleHeadingOwner is not null)) return;
        SetSourceHeading(degrees);
    }
}
