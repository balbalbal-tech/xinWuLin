namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Current controller consumption is the only capability. No standalone selection grants execution.
internal sealed class NewFieldPrototypeSkillDispatch
{
 readonly NewFieldPrototypeAiController controller;readonly NewFieldPrototypePolicySet policy;
 internal NewFieldPrototypeSkillDispatch(NewFieldPrototypeAiController controller,NewFieldPrototypePolicySet policy)
 {ArgumentNullException.ThrowIfNull(controller);ArgumentNullException.ThrowIfNull(policy);this.controller=controller;this.policy=policy;controller.BindPolicy(policy);}
 internal bool TryCreateCue(NewFieldPrototypeAiController.StrikePermit permit,out NewFieldMonsterSkillCue? cue)
 {
  NewFieldMonsterSkillCue? result=null;
  bool consumed=controller.TryConsume(permit,(context,selected)=>{
   if(context.ConsumedAtMilliseconds is null||context.PolicyId!=policy.Identity||!ReferenceEquals(context.SourceIdentity,selected.Identity)||context.EntityId!=selected.Identity.EntityId)throw new InvalidOperationException("field_v2_consumed_slot_required");
   var r=selected.Rule;var s=selected.Source;result=new(NewFieldPrototypePolicySet.Profile,context,s.DisplaySpellId,s.SourceLevelRecordId,s.SourceAnimation,r.WindupMilliseconds,r.RecoveryMilliseconds,r.CooldownMilliseconds);
  });cue=result;return consumed&&result is not null;
 }
}
