namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Current controller consumption is the only capability. No standalone selection grants execution.
internal sealed class NewMapScopedFieldSkillDispatch
{
 readonly NewMapScopedFieldAiController controller;readonly NewMapScopedFieldPolicySet policy;
 internal NewMapScopedFieldSkillDispatch(NewMapScopedFieldAiController controller,NewMapScopedFieldPolicySet policy)
 {ArgumentNullException.ThrowIfNull(controller);ArgumentNullException.ThrowIfNull(policy);this.controller=controller;this.policy=policy;controller.BindPolicy(policy);}
 internal bool TryCreateCue(NewMapScopedFieldAiController.StrikePermit permit,out NewFieldMonsterSkillCue? cue)
 {
  NewFieldMonsterSkillCue? result=null;
  bool consumed=controller.TryConsume(permit,(context,selected)=>{
   if(context.ConsumedAtMilliseconds is null||context.PolicyId!=policy.Identity||!ReferenceEquals(context.SourceIdentity,selected.Identity)||context.EntityId!=selected.Identity.EntityId)throw new InvalidOperationException("field_map_scoped_consumed_slot_required");
   var r=selected.Rule.Attack??throw new InvalidOperationException("field_map_scoped_static_strike_forbidden");var s=selected.Source.Attack??throw new InvalidOperationException("field_map_scoped_source_without_attack");result=new(NewMapScopedFieldPolicySet.Profile,context,s.DisplaySpellId,s.SourceLevelRecordId,s.AnimationKey,r.WindupMilliseconds,r.RecoveryMilliseconds,context.ConsumedCooldownMilliseconds??r.CooldownMilliseconds);
  });cue=result;return consumed&&result is not null;
 }
}
