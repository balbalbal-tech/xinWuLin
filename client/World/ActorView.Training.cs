using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Opt-in for NEW explicit cosmetic replays (training and wanted encounters). Existing world/legacy Action timing
    // remains unchanged. Training's owner decides sequence, never gameplay HP.
    private bool _trainingPlayback;
    private string _trainingPlaybackOwner="";
    internal string TrainingPlaybackOwner=>_trainingPlayback?_trainingPlaybackOwner:"";
    internal double TrainingPlaybackPosition => _anim?.CurrentAnimationPosition ?? 0;
    internal int TrainingClipTrackCount(string clip)=>_anim!.GetAnimation(TrainingClip(clip)).GetTrackCount();
    internal double TrainingClipLength(string clip)
    {
        string actual = TrainingClip(clip);
        double length = _anim!.GetAnimation(actual).Length;
        if (!double.IsFinite(length) || length <= 0 || length > 30) throw new InvalidDataException("training_animation_duration_invalid");
        return length;
    }
    private string TrainingClip(string clip) => _anim?.GetAnimationList().FirstOrDefault(x => x == clip || x.EndsWith("/" + clip, StringComparison.Ordinal))
        ?? throw new InvalidDataException("training_animation_missing_" + clip);
    internal void PlayTrainingClip(string clip,string owner="")
    {
        string actual = TrainingClip(clip); _trainingPlayback = true; _trainingPlaybackOwner=owner; _actionTime = 0; _moving = false;
        Dead = clip == "death"; _playing = clip;
        WakeConfiguredIdleAnimation();
        _anim!.GetAnimation(actual).LoopMode = clip == "idle" ? Animation.LoopModeEnum.Linear : Animation.LoopModeEnum.None;
        _anim.Stop(); _anim.Play(actual, 0); _anim.Advance(0); // repeated identical clip restarts at frame zero
    }
    internal void EndTrainingPlayback(string? owner=null)
    {
        if(!_trainingPlayback || owner is not null && owner!=_trainingPlaybackOwner)return;
        _trainingPlayback=false;_trainingPlaybackOwner="";_actionTime=0;_playing="";
        Play(Dead?"death":_moving?"run":"idle");
    }
}
