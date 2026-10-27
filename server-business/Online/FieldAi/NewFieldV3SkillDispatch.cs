namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Current controller consumption is the only capability. No standalone selection grants execution.
internal sealed class NewFieldV3SkillDispatch
{
 readonly NewFieldV3AiController controller;readonly NewFieldV3PolicySet policy;
 internal NewFieldV3SkillDispatch(NewFieldV3AiController controller,NewFieldV3PolicySet policy)
 {ArgumentNullException.ThrowIfNull(controller);ArgumentNullException.ThrowIfNull(policy);this.controller=controller;this.policy=policy;controller.BindPolicy(policy);}
 internal bool TryCreateCue(NewFieldV3AiController.StrikePermit permit,out NewFieldMonsterSkillCue? cue)
 {
  NewFieldMonsterSkillCue? result=null;
  bool consumed=controller.TryConsume(permit,(context,selected)=>{
   if(context.ConsumedAtMilliseconds is null||context.PolicyId!=policy.Identity||!ReferenceEquals(context.SourceIdentity,selected.Identity)||context.EntityId!=selected.Identity.EntityId)throw new InvalidOperationException("field_v3_consumed_slot_required");
   var r=selected.Rule.Attack??throw new InvalidOperationException("field_v3_static_strike_forbidden");var s=selected.Source.Attack??throw new InvalidOperationException("field_v3_source_without_attack");result=new(NewFieldV3PolicySet.Profile,context,s.DisplaySpellId,s.SourceLevelRecordId,s.SourceAnimation,r.WindupMilliseconds,r.RecoveryMilliseconds,r.CooldownMilliseconds);
  });cue=result;return consumed&&result is not null;
 }
}
