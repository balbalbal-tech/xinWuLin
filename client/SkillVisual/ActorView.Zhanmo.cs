using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Zhanmo;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    private ZhanmoSourceAnimation? _zhanmoSkillAnimation;
    private long _zhanmoOwnerHighWater, _zhanmoAllocatedOwnerHighWater, _zhanmoAttemptedOwnerHighWater;
    private bool ZhanmoHoldsAnimation => _zhanmoSkillAnimation is { Finished: false, Data: { } data } &&
        _playing == data.ClipName && !Dead;

    private bool ZhanmoNativeRigAvailable => _anim is not null && GodotObject.IsInstanceValid(_anim) &&
        !_anim.IsQueuedForDeletion() && _anim.IsInsideTree() && _model is not null && GodotObject.IsInstanceValid(_model) &&
        !_model.IsQueuedForDeletion() && _model.IsInsideTree();

    private bool ZhanmoModelAvailable
    {
        get
        {
            if (!GodotObject.IsInstanceValid(this) || IsQueuedForDeletion() || !IsInsideTree() || !NativePresentation || !ZhanmoNativeRigAvailable || _mounted || Dead)
                return false;
            return ModelPath switch
            {
                ZhanmoSourceData.MaleModelPath => AdventureAvatarAssets.IsExactLoadedAvatar(_model!, 1011, "male"),
                ZhanmoSourceData.FemaleModelPath => AdventureAvatarAssets.IsExactLoadedAvatar(_model!, 10212, "female"),
                _ => false
            };
        }
    }

    internal Node3D? ResolveZhanmoReadySocket()
    {
        if (!ZhanmoModelAvailable) return null;
        var socket = ResolveSourceSocket("$youshou");
        return socket is not null && GodotObject.IsInstanceValid(socket) && !socket.IsQueuedForDeletion() && socket.IsInsideTree() &&
            IsAncestorOf(socket) ? socket : null;
    }

    // Lease ordinals belong to the native actor instance and never reset when a
    // controller/view restarts. A failed or superseded reservation cannot revive.
    internal bool TryReserveZhanmoAnimationOwner(out long token)
    {
        token = 0;
        if (!ZhanmoModelAvailable) return false;
        long latest = Math.Max(_zhanmoOwnerHighWater, _zhanmoAllocatedOwnerHighWater);
        if (latest == long.MaxValue) return false;
        token = latest + 1; _zhanmoAllocatedOwnerHighWater = token;
        return true;
    }

    internal bool OwnsZhanmoAnimation(ZhanmoSourceAnimation owner, long token) =>
        token == _zhanmoOwnerHighWater && ReferenceEquals(_zhanmoSkillAnimation, owner) &&
        GodotObject.IsInstanceValid(owner) && !owner.IsQueuedForDeletion() && owner.IsInsideTree() && IsAncestorOf(owner) &&
        owner.Data is { } data && !owner.Finished && ZhanmoModelAvailable && ModelPath == data.ModelPath && _playing == data.ClipName;

    internal bool BeginZhanmoAnimation(ZhanmoSourceAnimation owner, ZhanmoSourceData data, long token)
    {
        if (token != _zhanmoAllocatedOwnerHighWater || token <= _zhanmoOwnerHighWater || token <= _zhanmoAttemptedOwnerHighWater) return false;
        _zhanmoAttemptedOwnerHighWater = token;
        if (!ZhanmoModelAvailable || ModelPath != data.ModelPath || !ReferenceEquals(owner.Data, data) || owner.Finished ||
            !GodotObject.IsInstanceValid(owner) || owner.IsQueuedForDeletion() || !owner.IsInsideTree() || !IsAncestorOf(owner)) return false;
        owner.Bind(_anim!, data); // All original123 channels validate before actor state changes.
        _zhanmoSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop(); _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop();
        _zhanmoOwnerHighWater = token; _zhanmoSkillAnimation = owner;
        _trainingPlayback = false; _actionTime = 0; _playing = data.ClipName;
        _anim!.Stop(); owner.Sample(0);
        return true;
    }

    internal void EndZhanmoAnimation(ZhanmoSourceAnimation owner, long token)
    {
        if (token != _zhanmoOwnerHighWater || !ReferenceEquals(_zhanmoSkillAnimation, owner)) return;
        _zhanmoSkillAnimation = null;
        if (!GodotObject.IsInstanceValid(this) || IsQueuedForDeletion() || !IsInsideTree() || !ZhanmoNativeRigAvailable ||
            owner.Data is not { } data || _playing != data.ClipName) return;
        // Never clear a newer cast, training replay, or death/hurt action's ownership.
        _playing = ""; Play(Dead ? "death" : _moving ? "run" : "idle");
    }
}
