using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryPractice;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;
internal static class OrdinaryRetaliationEvidence
{
 // NEW canonical admission digests. These are not signatures or recovered script hashes.
 private static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json))).ToLowerInvariant();
 internal static string BirthHash(RetaliationBirth birth)=>Hash(new{Kind="retaliation-begin-v1",birth.SessionId,birth.RequestId,birth.Target,birth.Cut,birth.HpAtAdmission});
 internal static string CloseHash(RetaliationBirth birth,RetaliationClose close)=>Hash(new{Kind="retaliation-close-v1",birth.SessionId,close.RequestId,close.Cut});
 private static void Require(bool condition,string why){if(!condition)throw new InvalidDataException("ordinary_retaliation_evidence_"+why);}
 internal static bool InRange(AdventurePosition a,AdventurePosition t)
 {
  // Exact existing WholeInRange arithmetic, with an explicit NEW fixed range.
  const int range=OrdinaryRetaliationStructure.Range;
  if(a.Map!=t.Map)return false;
  try{checked{long x=(a.XQ16-t.XQ16)*32/AdventurePosition.Scale,y=(a.YQ16-t.YQ16)*32/AdventurePosition.Scale;
   if(Math.Abs(x)>range+1||Math.Abs(y)>range+1)return false;
   return (int)Math.Sqrt((double)(float)(x*x+y*y))<=range;}}
  catch(OverflowException){return false;}
 }
 internal static void RequireTargetRevision(StoredPracticeRound round,StoredActiveSkillOwner owner,RetaliationBirth birth,RetaliationHit hit)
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
