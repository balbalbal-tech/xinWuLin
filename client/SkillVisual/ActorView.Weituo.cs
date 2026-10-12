using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Weituo;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    private WeituoSourceAnimation? _weituoSkillAnimation;
    private long _weituoOwnerHighWater, _weituoAllocatedOwnerHighWater, _weituoAttemptedOwnerHighWater;
    private bool WeituoHoldsAnimation => _weituoSkillAnimation is { Finished: false } &&
        _playing == WeituoSourceData.ClipName && !Dead;
    private bool WeituoNativeRigAvailable => _anim is not null && GodotObject.IsInstanceValid(_anim) &&
        !_anim.IsQueuedForDeletion() && _anim.IsInsideTree() && _model is not null && GodotObject.IsInstanceValid(_model) &&
        !_model.IsQueuedForDeletion() && _model.IsInsideTree() && _model.GetParent() == _facing &&
        IsAncestorOf(_model) && _model.IsAncestorOf(_anim);
    private bool WeituoModelAvailable => GodotObject.IsInstanceValid(this) && !IsQueuedForDeletion() && IsInsideTree() &&
        NativePresentation && WeituoNativeRigAvailable && !_mounted && !Dead && ModelPath == TrainingAssets.Model &&
        TrainingAssets.IsExactLoadedAvatar(_model!);

    internal Node3D? ResolveWeituoReadyRoot() => WeituoModelAvailable ? _model : null;
    // Lease ordinals belong to the actual native actor, never a restarted receipt/controller.
    // A failed attempt is consumed; neither an older caller nor a detached sampler can revive it.
    internal bool TryReserveWeituoAnimationOwner(out long token)
    {
        token = 0;
        if (!WeituoModelAvailable) return false;
        long latest = Math.Max(_weituoOwnerHighWater, _weituoAllocatedOwnerHighWater);
        if (latest == long.MaxValue) return false;
        token = latest + 1; _weituoAllocatedOwnerHighWater = token; return true;
    }
    internal bool OwnsWeituoAnimation(WeituoSourceAnimation owner, long token) =>
        token == _weituoOwnerHighWater && ReferenceEquals(_weituoSkillAnimation, owner) &&
        GodotObject.IsInstanceValid(owner) && !owner.IsQueuedForDeletion() && owner.IsInsideTree() && IsAncestorOf(owner) &&
        !owner.Finished && WeituoModelAvailable && _playing == WeituoSourceData.ClipName;
    internal bool BeginWeituoAnimation(WeituoSourceAnimation owner, WeituoSourceData data, long token)
    {
        if (token != _weituoAllocatedOwnerHighWater || token <= _weituoOwnerHighWater || token <= _weituoAttemptedOwnerHighWater) return false;
        _weituoAttemptedOwnerHighWater = token;
        if (!WeituoModelAvailable || !ReferenceEquals(owner.Data, data) || owner.Finished ||
            !GodotObject.IsInstanceValid(owner) || owner.IsQueuedForDeletion() || !owner.IsInsideTree() || !IsAncestorOf(owner)) return false;
        owner.Bind(_anim!, data); // All original123 channels validate before touching actor playback.
        _weituoSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop();
        _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop();
        _weituoOwnerHighWater = token; _weituoSkillAnimation = owner;
        _trainingPlayback = false; _actionTime = 0; _playing = WeituoSourceData.ClipName;
        _anim!.Stop(); owner.Sample(0); return true;
    }
    internal void EndWeituoAnimation(WeituoSourceAnimation owner, long token)
    {
        if (token != _weituoOwnerHighWater || !ReferenceEquals(_weituoSkillAnimation, owner)) return;
        _weituoSkillAnimation = null;
        if (!GodotObject.IsInstanceValid(this) || IsQueuedForDeletion() || !IsInsideTree() || !WeituoNativeRigAvailable ||
            _playing != WeituoSourceData.ClipName) return;
        _playing = ""; Play(Dead ? "death" : _moving ? "run" : "idle");
    }
}
