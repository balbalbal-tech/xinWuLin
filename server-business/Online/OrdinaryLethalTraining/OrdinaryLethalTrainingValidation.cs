using System.Diagnostics.CodeAnalysis;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.OrdinaryHealth;
using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessHost.OrdinaryRetaliation;
namespace Jianxia2.BusinessHost.OrdinaryLethalTraining;

// Cold validation only. No producer, admission switch, recovery or resurrection entry.
internal static class OrdinaryLethalTrainingValidation
{
 private static void Require([DoesNotReturnIf(false)] bool ok,string code)
 {if(!ok)throw new InvalidDataException("ordinary_lethal_root_"+code);}
 internal static int ReservedCommands(StoredLethalTraining? h)
 {
  if(h is null)return 0;
  OrdinaryLethalTrainingHistory.ValidateStructure(h);
  return OrdinaryLethalTrainingPlan.ReservedCommands(h.Hits.Count,h.End is not null||h.Revive is not null,h.Hits.LastOrDefault()?.HpAfter==0);
 }
 internal static void RequireRetained(StoredAdventurePlayer p,StoredAdventurePlayer old,long actorCut,long time)
 {
  Require(p.CharacterId==old.CharacterId&&p.CharacterGeneration==old.CharacterGeneration&&p.PolicySha256==old.PolicySha256,"prefix_owner");
  if(p.LethalTraining is not{} h){Require(old.LethalTraining is null,"prefix_removed");return;}
  OrdinaryLethalTrainingHistory.RequireRetained(h,old.LethalTraining,old.Revision,actorCut,time);
 }
 internal static void Validate(OnlineState state)
 {
  if(!state.AdventurePlayers.Values.Any(p=>p.LethalTraining is not null))return;
  // This is the actual creation/enrollment receipt validator, not merely the
  // enrollment digest check in the HP merge. No synthetic birth is introduced.
  OrdinarySparring.OrdinarySparringPolicy.Validate(state);
  foreach(var (id,p) in state.AdventurePlayers)
  {
   if(p.LethalTraining is not{} h)continue;
   OrdinaryLethalTrainingHistory.ValidateStructure(h);
   Require(Ordinary36UpgradePolicy.OwnerDomain(state,id)&&state.CombatTestWorld?.Players.ContainsKey(id)!=true&&
    AdventureInitialPolicy.ProfileValid(p)&&state.Gameplay.Actors.ContainsKey(id)&&state.ActiveSkills.ContainsKey(id),"owner_domain");
   var a=state.Gameplay.Actors[id];var owner=state.ActiveSkills[id];var birth=h.Birth;
   OrdinaryHealthHistory.ValidateLethalHealth(p,a,h);
   // Phase 1 is immutable and fully terminated before this encounter. It may not
   // resume or create a new session after phase 2's birth, even after revival.
   foreach(var prior in p.Retaliation?.Sessions??[])
    Require(prior.Close is{} close&&close.Cut.PlayerBefore<birth.Cut.PlayerBefore&&close.Cut.ActorBefore<birth.Cut.ActorBefore&&close.Cut.UnixMs<=birth.Cut.UnixMs,"phase1_closed_before_birth");
   var round=OrdinaryPracticeSkillPolicy.Resolve(p,birth.Target);
   Require(round.ExpectedPlayerRevision<birth.Cut.PlayerBefore&&round.ExpectedActorRevision<birth.Cut.ActorBefore&&round.StartedUnixMs<=birth.Cut.UnixMs,"round_before_birth");
   foreach(var cut in OrdinaryLethalTrainingHistory.Cuts(h))
   {
    OrdinaryHealthHistory.RequireIdleCut(p,a,owner,cut.ActorBefore,cut.PlayerBefore,cut.UnixMs,ownLethalCut:cut);
    OrdinaryPracticeGrantClock.RequireLethalDistinct(p,a,owner,cut.PlayerBefore,cut.ActorBefore);
    void Order(long otherPlayer,long otherActor,long time)
    {Require(otherPlayer<cut.PlayerBefore?otherActor<cut.ActorBefore&&time<=cut.UnixMs:
      otherPlayer>cut.PlayerBefore&&otherActor>cut.ActorBefore&&time>=cut.UnixMs,"foreign_cut_order");}
    foreach(var discard in p.LoafDiscards?.Receipts??[])Order(discard.Command.ExpectedPlayerRevision,discard.Command.ExpectedActorRevision,discard.AcceptedUnixMs);
    // Explicitly fence the upgrade transaction itself, not just its frozen prefix.
    if(p.Ordinary35Upgrade is{} upgrade35)Order(upgrade35.ExpectedPlayerRevision,upgrade35.ExpectedActorRevision,upgrade35.AcceptedUnixMs);
    if(p.Ordinary36Upgrade is{} upgrade36)Order(upgrade36.ExpectedPlayerRevision,upgrade36.ExpectedActorRevision,upgrade36.AcceptedUnixMs);
    foreach(var travel in p.FactionTravel?.Receipts??[])
    {
     var q=travel.Data.Request;long time=travel.Data.UnixMs;
     Require(q.ExpectedPlayerRevision<cut.PlayerBefore?q.ExpectedActorRevision<cut.ActorBefore&&time<=cut.UnixMs:
      q.ExpectedPlayerRevision>cut.PlayerBefore&&q.ExpectedActorRevision>cut.ActorBefore&&time>=cut.UnixMs,"travel_order");
    }
   }
   foreach(var cut in new[]{birth.Cut}.Concat(h.Hits.Select(x=>x.Cut)))
   {
    Require(OrdinaryPracticeSkillPolicy.HpBefore(p,birth.Target,cut.PlayerBefore)>0,"target_alive_at_cut");
    Require(round.CompletedUnixMs==0||cut.UnixMs<=round.CompletedUnixMs,"round_time");
    Require(!p.OrdinaryPractice!.Rounds.Any(r=>r.Generation>round.Generation&&r.ExpectedPlayerRevision<cut.PlayerBefore),"later_round");
   }
   foreach(var hit in h.Hits)
   {
    OrdinaryLethalTrainingEvidence.RequireTargetRevision(round,owner,birth,hit);
    Require(hit.TargetPosition==NoviceHunting.NoviceContacts.RabbitPosition(birth.Target.LocalId)&&
     OrdinaryRetaliationEvidence.InRange(hit.PlayerPosition,hit.TargetPosition),"range_position");
   }
   // Companion Storage aggregation includes the new family exactly once.
   // Candidate graph must include that source; capacity is independently checked.
   int reserve=checked(OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p));
   Require(p.Revision<=AdventureInitialPolicy.MaximumRevision-reserve&&a.Revision<=long.MaxValue-reserve,"terminal_revision_reserve");
  }
 }
}
