using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryHealth;
using Jianxia2.BusinessHost.OrdinaryPractice;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;

// Historical target/cut/HP consistency. Live authority and capacity admission
// remain separate; no service or dispatcher is installed.
internal static class OrdinaryRetaliationHistory
{
 private static void Require(bool ok,string why)
 {if(!ok)throw new InvalidDataException("ordinary_retaliation_history_"+why);}
 internal static void ValidateCutsAndHealth(StoredAdventurePlayer player,LearningActor actor,StoredActiveSkillOwner? owner)
 {
  if(player.Retaliation is not{} history)return;
  OrdinaryRetaliationStructure.ValidateStructure(history);
  Require(player.OrdinarySparring is not null&&player.MaxHp==AdventureInitialPolicy.InitialHp&&actor.Id==player.CharacterId&&actor.Generation==player.CharacterGeneration,"existing_birth_owner");
  foreach(var cut in OrdinaryRetaliationPrefix.Cuts(history))
  {
   OrdinaryHealthHistory.RequireIdleCut(player,actor,owner,cut.ActorBefore,cut.PlayerBefore,cut.UnixMs,cut);
   OrdinaryPracticeGrantClock.RequireRetaliationDistinct(player,actor,owner,cut.PlayerBefore,cut.ActorBefore);
   foreach(var travel in player.FactionTravel?.Receipts??[])
   {
    var q=travel.Data.Request;long at=travel.Data.UnixMs;
    Require(q.ExpectedPlayerRevision<cut.PlayerBefore?
     q.ExpectedActorRevision<cut.ActorBefore&&at<=cut.UnixMs:
     q.ExpectedPlayerRevision>cut.PlayerBefore&&q.ExpectedActorRevision>cut.ActorBefore&&at>=cut.UnixMs,"travel_cut_order");
   }
  }
  foreach(var session in history.Sessions)
  {
   var birth=session.Birth;
   Require(birth.RequestSha256==OrdinaryRetaliationEvidence.BirthHash(birth),"birth_digest");
   if(session.Close is{} close)Require(close.RequestSha256==OrdinaryRetaliationEvidence.CloseHash(birth,close),"close_digest");
   var enrollment=player.OrdinarySparring!.Enrollment;
   Require(enrollment.PlayerRevisionBefore<birth.Cut.PlayerBefore&&enrollment.ActorRevisionBefore<birth.Cut.ActorBefore&&enrollment.AcceptedUnixMs<=birth.Cut.UnixMs,"enrollment_before_birth");
   var round=OrdinaryPracticeSkillPolicy.Resolve(player,birth.Target);
   Require(round.ExpectedPlayerRevision<birth.Cut.PlayerBefore&&round.ExpectedActorRevision<birth.Cut.ActorBefore&&round.StartedUnixMs<=birth.Cut.UnixMs,"round_before_birth");
   Require(OrdinaryHealthHistory.HpAt(player,birth.Cut.PlayerBefore)==birth.HpAtAdmission,"birth_hp_cut");
   foreach(var cut in new[]{birth.Cut}.Concat(session.Hits.Select(h=>h.Cut)))
   {
    Require(OrdinaryPracticeSkillPolicy.HpBefore(player,birth.Target,cut.PlayerBefore)>0,"target_alive_at_cut");
    Require(round.CompletedUnixMs==0||cut.UnixMs<=round.CompletedUnixMs,"round_terminal_time");
    Require(!(player.OrdinaryPractice!.Rounds.Any(r=>r.Generation>round.Generation&&r.ExpectedPlayerRevision<cut.PlayerBefore)),"later_round_at_cut");
   }
   foreach(var hit in session.Hits)
   {
    Require(owner is not null,"combat_owner");
    OrdinaryRetaliationEvidence.RequireTargetRevision(round,owner!,birth,hit);
    Require(OrdinaryRetaliationEvidence.InRange(hit.PlayerPosition,hit.TargetPosition),"target_range");
    Require(hit.TargetPosition==NoviceHunting.NoviceContacts.RabbitPosition(birth.Target.LocalId),"target_position");
    Require(OrdinaryHealthHistory.HpAt(player,hit.Cut.PlayerBefore)==hit.HpBefore,"hit_hp_cut");
   }
   // Close deliberately has no old-target alive/current-round/map prerequisite.
  }
  OrdinaryHealthHistory.Validate(player,actor);
 }
}
