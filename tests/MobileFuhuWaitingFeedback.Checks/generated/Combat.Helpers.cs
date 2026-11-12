namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    private New_OrdinaryObject RequireCombatTarget(ObjGuid target)
    {
        if(!CanUseCombatPractice||OrdinaryScope is not {} scope||_combatTarget is not {} current||current.Guid!=target||!scope.Current(current))throw new InvalidDataException("mobile_combat_target_owner");return current;
    }
    private void AddCombatEvent(MobileCombatPracticeEventKind kind,New_OrdinaryObject target,long damage,long hp,Vector3f? direction=null,Vector3f? position=null,long impactOrdinal=0,int attackResult=0)
    {
        if(_combatEvents.Count==128)_combatEvents.RemoveAt(0);
        _combatEvents.Add(new(checked(++_combatEventSequence),kind,ScopeEpoch,HeroGuid,target,target.CreationIdentity,_combatPendingDisplay,damage,hp,direction,position,_combatPendingSerial,_combatInstance,impactOrdinal){AttackResult=attackResult,TargetRefreshCount=target.RefreshCount});
    }
}
