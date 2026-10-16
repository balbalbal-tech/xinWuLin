using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Fuhu;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    private FuhuSourceAnimation? _fuhuSkillAnimation;
    private long _fuhuOwnerHighWater, _fuhuAllocatedOwnerHighWater, _fuhuAttemptedOwnerHighWater;
    // This lease belongs only to an actual server-confirmed Fuhu cast.
    private bool FuhuHoldsAnimation=>_fuhuSkillAnimation is {Finished:false}&&_playing==FuhuSourceData.ClipName&&!Dead;
    internal bool OwnsFuhuAnimation(FuhuSourceAnimation owner,long token)=>
        token==_fuhuOwnerHighWater&&ReferenceEquals(_fuhuSkillAnimation,owner)&&!Dead&&_playing==FuhuSourceData.ClipName&&
        GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&IsInsideTree()&&FuhuNativeRigAvailable;
    private bool FuhuNativeRigAvailable=>_anim is not null&&GodotObject.IsInstanceValid(_anim)&&!_anim.IsQueuedForDeletion()&&_anim.IsInsideTree()&&
        _model is not null&&GodotObject.IsInstanceValid(_model)&&!_model.IsQueuedForDeletion()&&_model.IsInsideTree();
    // A controller's logical ordinal may restart after its view retires. Animation leases
    // belong to this actual actor instance and never reset while that instance survives.
    internal bool TryReserveFuhuAnimationOwner(out long token)
    {
        token=0;
        if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsInsideTree()||
            !FuhuNativeRigAvailable||_mounted||Dead||ModelPath!="res://assets/characters/player_unity_1011.gltf"||!TrainingAssets.IsExactLoadedAvatar(_model!))return false;
        long latest=Math.Max(_fuhuOwnerHighWater,_fuhuAllocatedOwnerHighWater);
        if(latest==long.MaxValue)return false;
        token=latest+1;_fuhuAllocatedOwnerHighWater=token;return true;
    }
    internal bool BeginFuhuAnimation(FuhuSourceAnimation owner,FuhuSourceData data,long token)
    {
        if(token!=_fuhuAllocatedOwnerHighWater||token<=_fuhuOwnerHighWater||token<=_fuhuAttemptedOwnerHighWater)return false;
        // Consume the reserved attempt before native admission/binding, including failure.
        // A failed old caller cannot revive this lease after actor state changes.
        _fuhuAttemptedOwnerHighWater=token;
        if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsInsideTree()||
            !FuhuNativeRigAvailable||_mounted||Dead||ModelPath!="res://assets/characters/player_unity_1011.gltf"||!TrainingAssets.IsExactLoadedAvatar(_model!))return false;
        owner.Bind(_anim!,data); // No actor state changes until all original123 tracks bind.
        _fuhuSkillAnimation?.Stop(); _sourceSkillAnimation?.Stop(); _jiayeSkillAnimation?.Stop();
        _weituoSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop();
        _fuhuOwnerHighWater=token;_fuhuSkillAnimation=owner;
        _trainingPlayback=false;_actionTime=0;_playing=FuhuSourceData.ClipName;
        _anim!.Stop();owner.Sample(0);return true;
    }
    internal void EndFuhuAnimation(FuhuSourceAnimation owner,long token)
    {
        if(token!=_fuhuOwnerHighWater||!ReferenceEquals(_fuhuSkillAnimation,owner))return;
        _fuhuSkillAnimation=null;
        if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsInsideTree()||!FuhuNativeRigAvailable||_playing!=FuhuSourceData.ClipName)return;
        _playing="";Play(Dead?"death":_moving?"run":"idle");
    }
}
