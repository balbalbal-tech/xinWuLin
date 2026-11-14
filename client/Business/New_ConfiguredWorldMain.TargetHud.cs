namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Read the same selected life and complete published health already admitted by
 // the existing transport/roster client. No new receiver or local HP mutation.
 private NewTargetHudPresentation? CurrentTargetHud(bool visible)
 {
  if(!visible||options?.All31CombatEnabled!=true||!connection.Connected||!ready||presentation is null||all31MapRegistry is null||BasicAttackOwner is not{} scope||ClickAttackOwner is not{} current||!all31Client.HasPublished)return null;
  var owner=new NewTargetHudOwner(current.Transport,current.LocalGeneration,current.ReceiveGeneration,scope.MapId,scope.RuntimeMapId,scope.MapEpoch,all31Client.InstanceId);
  uint entity;long life;NewTargetHudOwner selectedOwner;
  if(clickAttack.Active&&clickAttack.Owner is{} selected)
  {
   entity=clickAttack.EntityId;life=clickAttack.LifeGeneration;
   selectedOwner=new(selected.Transport,selected.LocalGeneration,selected.ReceiveGeneration,selected.MapId,scope.RuntimeMapId,selected.MapEpoch,selected.InstanceId);
  }
  else
  {
   // Existing resolver checks its captured connection/map/instance/life and
   // retires obsolete selection; it does not issue or queue any command.
   if(!TryResolveBasicAttackTarget(out entity)||!all31Client.Published.TryGetValue(entity,out var chosen))return null;
   life=chosen.Generation;selectedOwner=owner;
  }
  if(!all31MapRegistry.Candidates.ContainsKey(entity)||!all31Client.Published.TryGetValue(entity,out var hp))return null;
  var source=roster.SingleOrDefault(r=>r.Entity.EntityId==entity)?.Entity;
  var result=NewConfiguredTargetHudProjection.FromConfirmed(owner,new(selectedOwner,entity,life),source,hp,true,all31Client.HasPublished,all31Client.AttackPending||all31Client.WaitingForHealth);
  if(result is not null&&PlayerHealthAllowsAction&&CurrentFieldAiV4Scope is{} fieldScope&&fieldAiV4Scope==fieldScope&&
   fieldAiV4.TryMotion(generation,fieldScope,entity,life,hp.TargetRevision,FieldAiNow,out var kind,out bool moving))
   result=result with{ConfirmedMotion=NewConfiguredTargetHudProjection.DescribeConfirmedMotion(kind,moving)};
  return result;
 }
}
