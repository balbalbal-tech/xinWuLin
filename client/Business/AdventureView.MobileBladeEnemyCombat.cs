using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _bladeEnemyVisualOwner;
    private long _bladeEnemyVisualCursor;
    private MobileCombatNumbers? _bladeEnemyNumbers;
    internal string BladeEnemyVisualDiagnostic { get; private set; }="inactive";
    private void ClearMobileBladeEnemyCombat()
    {
        if(_bladeEnemyNumbers is {} numbers&&GodotObject.IsInstanceValid(numbers))
        {numbers.GetParent()?.RemoveChild(numbers);numbers.QueueFree();}
        _bladeEnemyNumbers=null;BladeEnemyVisualDiagnostic="retired";
    }
    // Source attack/hurt are completion feedback from an admitted actual176.
    // No local attack timer, direction, effect, life or resource is invented.
    internal static bool PresentBladeEnemyReceipt(ActorView attacker,ActorView target,long damage,long finalHp,Func<bool> current)
    {
        if(!current()||!GodotObject.IsInstanceValid(attacker)||!GodotObject.IsInstanceValid(target)||
            !attacker.IsInsideTree()||!target.IsInsideTree()||attacker.IsQueuedForDeletion()||target.IsQueuedForDeletion())return false;
        if(!attacker.Dead)attacker.PlayMobileRetaliationAction(attacker:true);
        if(damage>0&&finalHp>0&&!target.Dead)target.PlayMobileRetaliationAction(attacker:false);
        return true;
    }
    private void ProcessMobileBladeEnemyCombat(MobileBootstrapClient owner)
    {
        if(!ReferenceEquals(owner,_bladeEnemyVisualOwner))
        {ClearMobileBladeEnemyCombat();_bladeEnemyVisualOwner=owner;_bladeEnemyVisualCursor=0;}
        if(!owner.CanUseBladeRootEnemyCombat||_held is null||_mobileBinding is not {} binding||!MobileCurrent(binding)||
            ordinaryObjects is null||!ReferenceEquals(ordinaryObjects.Scope,owner.OrdinaryScope))
        {ClearMobileBladeEnemyCombat();return;}
        foreach(var receipt in owner.BladeEnemyCombatEvents)
        {
            if(receipt.Sequence<=_bladeEnemyVisualCursor)continue;
            _bladeEnemyVisualCursor=receipt.Sequence;
            if(!owner.CurrentBladeEnemyCombatEvent(receipt)||ordinaryObjects.CurrentCombatActor(receipt.Attacker,receipt.AttackerCreation) is not {} attacker)continue;
            ActorView? target=receipt.RemoteTarget is {} remote?remotePlayers?.CurrentRemoteCombatActor(remote,receipt.TargetCreation):
                ReferenceEquals(owner.Presentation.Hero,receipt.TargetCreation)&&_player?.EntityId==receipt.TargetGuid.Uid?_player:null;
            if(target is null)continue;
            bool Current()=>MobileCurrent(binding)&&owner.CurrentBladeEnemyCombatEvent(receipt)&&
                ReferenceEquals(ordinaryObjects?.CurrentCombatActor(receipt.Attacker,receipt.AttackerCreation),attacker)&&
                (receipt.RemoteTarget is {} rt?ReferenceEquals(remotePlayers?.CurrentRemoteCombatActor(rt,receipt.TargetCreation),target):
                    ReferenceEquals(_player,target)&&ReferenceEquals(owner.Presentation.Hero,receipt.TargetCreation));
            if(_bladeEnemyNumbers is null||!GodotObject.IsInstanceValid(_bladeEnemyNumbers)||_bladeEnemyNumbers.IsQueuedForDeletion())
            {_bladeEnemyNumbers=new();_held.AddChild(_bladeEnemyNumbers);}
            // Source HealthComponent chooses BeAttack/PlayerDodge only for the local Hero.
            if(receipt.Witness.OwnerExactHealth&&receipt.RemoteTarget is null&&receipt.TargetGuid==owner.HeroGuid&&ReferenceEquals(target,_player))
                _bladeEnemyNumbers.ObserveIncoming(0,owner,binding,receipt.Sequence,target,receipt.Witness.AttackResult,receipt.Witness.Damage,Current);
            else
                _bladeEnemyNumbers.Observe(0,owner,binding,receipt.Sequence,target,receipt.Witness.AttackResult,receipt.Witness.Damage,Current);
            try
            {
                if(PresentBladeEnemyReceipt(attacker,target,receipt.Witness.Damage,receipt.Witness.FinalHp,Current))
                    BladeEnemyVisualDiagnostic=receipt.Witness.FinalHp==0?"actual176_enemy_attack_target_death_preserved":"actual176_enemy_attack_positive_living_hurt";
            }
            catch(Exception error)
            {BladeEnemyVisualDiagnostic="original_enemy_feedback_unavailable:"+error.GetType().Name+":"+error.Message;GD.PushWarning(BladeEnemyVisualDiagnostic);}
        }
    }
}
