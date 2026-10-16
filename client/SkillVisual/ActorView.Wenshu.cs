using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Wenshu;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    private WenshuSourceAnimation? _wenshuSkillAnimation;
    private long _wenshuOwnerHighWater, _wenshuAllocatedOwnerHighWater, _wenshuAttemptedOwnerHighWater;
    // C integration must add this one term to SourceSkillHoldsAnimation.
    // It must never borrow _trainingPlayback's unrelated ownership.
    private bool WenshuHoldsAnimation=>_wenshuSkillAnimation is {Finished:false}&&_playing==WenshuSourceData.ClipName&&!Dead;
    internal bool OwnsWenshuAnimation(WenshuSourceAnimation owner,long token)=>
        token==_wenshuOwnerHighWater&&ReferenceEquals(_wenshuSkillAnimation,owner)&&!Dead&&_playing==WenshuSourceData.ClipName&&
        GodotObject.IsInstanceValid(this)&&!IsQueuedForDeletion()&&IsInsideTree()&&WenshuNativeRigAvailable;
    private bool WenshuNativeRigAvailable=>_anim is not null&&GodotObject.IsInstanceValid(_anim)&&!_anim.IsQueuedForDeletion()&&_anim.IsInsideTree()&&
        _model is not null&&GodotObject.IsInstanceValid(_model)&&!_model.IsQueuedForDeletion()&&_model.IsInsideTree();
    // A controller's logical ordinal may restart after its view retires. Animation leases
    // belong to this actual actor instance and never reset while that instance survives.
    internal bool TryReserveWenshuAnimationOwner(out long token)
    {
        token=0;
        if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsInsideTree()||
            !WenshuNativeRigAvailable||_mounted||Dead||ModelPath!="res://assets/characters/player_unity_1011.gltf"||!TrainingAssets.IsExactLoadedAvatar(_model!))return false;
        long latest=Math.Max(_wenshuOwnerHighWater,_wenshuAllocatedOwnerHighWater);
        if(latest==long.MaxValue)return false;
        token=latest+1;_wenshuAllocatedOwnerHighWater=token;return true;
    }
    internal bool BeginWenshuAnimation(WenshuSourceAnimation owner,WenshuSourceData data,long token)
    {
        if(token!=_wenshuAllocatedOwnerHighWater||token<=_wenshuOwnerHighWater||token<=_wenshuAttemptedOwnerHighWater)return false;
        // Consume the reserved attempt before native admission/binding, including failure.
        // A failed old caller cannot revive this lease after actor state changes.
        _wenshuAttemptedOwnerHighWater=token;
        if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsInsideTree()||
            !WenshuNativeRigAvailable||_mounted||Dead||ModelPath!="res://assets/characters/player_unity_1011.gltf"||!TrainingAssets.IsExactLoadedAvatar(_model!))return false;
        owner.Bind(_anim!,data); // No actor state changes until all original123 tracks bind.
        _wenshuSkillAnimation?.Stop();_sourceSkillAnimation?.Stop();_jiayeSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop();
        _wenshuOwnerHighWater=token;_wenshuSkillAnimation=owner;
        _trainingPlayback=false;_actionTime=0;_playing=WenshuSourceData.ClipName;
        _anim!.Stop();owner.Sample(0);return true;
    }
    internal void EndWenshuAnimation(WenshuSourceAnimation owner,long token)
    {
        if(token!=_wenshuOwnerHighWater||!ReferenceEquals(_wenshuSkillAnimation,owner))return;
        _wenshuSkillAnimation=null;
        if(!GodotObject.IsInstanceValid(this)||IsQueuedForDeletion()||!IsInsideTree()||!WenshuNativeRigAvailable||_playing!=WenshuSourceData.ClipName)return;
        _playing="";Play(Dead?"death":_moving?"run":"idle");
    }
}
