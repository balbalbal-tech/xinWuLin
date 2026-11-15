using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryPractice;
namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;
// Same published impact/status revision decomposition, against this family's own cuts.
internal static class OrdinaryLethalTrainingEvidence
{
 private static void Require(bool ok,string code){if(!ok)throw new InvalidDataException("ordinary_lethal_evidence_"+code);}
 internal static void RequireTargetRevision(StoredPracticeRound round,StoredActiveSkillOwner owner,LethalTrainingBirth birth,LethalTrainingHit hit)
 {
  Require(owner.Whole is not null&&hit.CombatRevisionBefore<=owner.Revision,"combat_cut");
  var events=owner.Whole!.Casts.SelectMany(c=>c.Events).ToArray();
  foreach(var e in events)
  {
   if(e.Revision<=hit.CombatRevisionBefore)
    Require(e.ServerTimeMs<=hit.Cut.UnixMs&&(e.PlayerRevision==0||e.PlayerRevision<=hit.Cut.PlayerBefore),"prior_event_cut");
   else Require(e.ServerTimeMs>=hit.Cut.UnixMs&&(e.PlayerRevision==0||e.PlayerRevision>hit.Cut.PlayerBefore),"later_event_cut");
  }
  // Same decomposition as LuohanValidation.practice_target_revision: impacts
  // increment once; status expiry and rejected child stages increment without HP.
  long count=0;
  foreach(var impact in round.SkillTimeline!.Impacts)
  {
   long combatBefore=impact.BasicSource?.CombatRevisionBefore??impact.SkillSource?.CombatRevisionBefore??0;
   Require(combatBefore>0,"impact_combat_cut");
   bool before=impact.ExpectedPlayerRevision<hit.Cut.PlayerBefore;
   Require(before?combatBefore<hit.CombatRevisionBefore:combatBefore>=hit.CombatRevisionBefore,"impact_cut_order");
   if(before&&impact.Target==birth.Target)count++;
  }
  count+=events.Where(e=>e.Revision<=hit.CombatRevisionBefore&&e.PracticeTarget==birth.Target&&e.Kind is "FetterExpired" or "StageRejected").Select(e=>e.Revision).Distinct().Count();
  Require(hit.TargetRevision==checked(1+count),"target_revision");
 }
}
