using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryBandageUse;
using Jianxia2.BusinessHost.OrdinaryLethalTraining;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryHealth;

// Phase2 isolated validation integration. Existing HpAt dispatches here only for
// a non-null new ledger. No live producer or dispatcher is installed.
internal static partial class OrdinaryHealthHistory
{
 private sealed record LethalReplayEvent(long Player,long Actor,long Time,Change? Legacy,OrdinaryLethalTrainingHistory.HealthChange? New);
 private static int ReplayWithLethal(StoredAdventurePlayer p,StoredLethalTraining history,long cut,long? actorRevision)
 {
  Require(cut>=1&&cut<=p.Revision,"lethal_cut_range");
  Require(p.OrdinarySparring is not null&&p.MaxHp==AdventureInitialPolicy.InitialHp,"lethal_existing_birth");
  if(p.Retaliation is not null)OrdinaryRetaliation.OrdinaryRetaliationStructure.ValidateStructure(p.Retaliation);
  var enrollment=p.OrdinarySparring!.Enrollment;
  Require(enrollment.Hp==100&&enrollment.MaxHp==100,"lethal_birth_anchor");
  var legacy=Events(p).Select(e=>new LethalReplayEvent(e.Player,e.Actor,e.Time,e,null));
  // Only this validated ledger projection can feed the new-family apply method.
  var lethal=OrdinaryLethalTrainingHistory.HealthChanges(history).Select(e=>new LethalReplayEvent(e.Cut.PlayerBefore,e.Cut.ActorBefore,e.Cut.UnixMs,null,e));
  int hp=100,at=100;long player=enrollment.PlayerRevisionBefore,actor=enrollment.ActorRevisionBefore,time=enrollment.AcceptedUnixMs;
  foreach(var e in legacy.Concat(lethal).OrderBy(e=>e.Player))
  {
   Require(e.Player>player&&e.Actor>actor&&e.Player<p.Revision&&(!actorRevision.HasValue||e.Actor<actorRevision.Value)&&e.Time>=time,"lethal_ordered_cut");
   if(e.New is{} next)hp=OrdinaryLethalTrainingHistory.ApplyHealthChange(next,hp);
   else
   {
    var old=e.Legacy!;
    // Preserve every old family's alive-only contract, even during the new era.
    Require(old.Before==hp&&old.Before is>=1 and<=100&&old.After is>=1 and<=100,"lethal_legacy_hp");
    if(old.Healing)
    {
     int amount=Math.Min(OrdinaryBandageUseContract.Healing,100-hp);
     Require(amount>0&&old.Amount==amount&&old.After==hp+amount,"lethal_legacy_use");
    }
    else Require(old.Amount>=0&&old.Amount<=5&&old.After==hp-old.Amount,"lethal_legacy_damage");
    hp=old.After;
   }
   if(e.Player<cut)at=hp;player=e.Player;actor=e.Actor;time=e.Time;
  }
  return at;
 }
 internal static int HpAtWithLethal(StoredAdventurePlayer p,StoredLethalTraining history,long cut)=>ReplayWithLethal(p,history,cut,null);
 internal static void ValidateLethalHealth(StoredAdventurePlayer p,LearningActor actor,StoredLethalTraining history)
 {
  OrdinaryLethalTrainingHistory.ValidateStructure(history);
  Require(p.OrdinarySparring is not null&&actor.Id==p.CharacterId&&actor.Generation==p.CharacterGeneration,"lethal_owner");
  var e=p.OrdinarySparring!.Enrollment;var birth=history.Birth;
  Require(birth.Target.CharacterId==p.CharacterId&&birth.Target.CharacterGeneration==p.CharacterGeneration&&
   birth.Cut.PlayerBefore>e.PlayerRevisionBefore&&birth.Cut.ActorBefore>e.ActorRevisionBefore&&birth.Cut.UnixMs>=e.AcceptedUnixMs&&
   birth.EnrollmentSha256==AdventureInitialPolicy.Digest(JsonSerializer.Serialize(e,BusinessStore.Json)),"lethal_enrollment_cut");
  Require(p.Hp==ReplayWithLethal(p,history,p.Revision,actor.Revision),"lethal_current_hp");
  // ReplayWithLethal calls only Structure/HealthChanges, never this method.
  OrdinaryLethalTrainingHistory.RequireHealthCuts(history,cut=>HpAtWithLethal(p,history,cut),p.Revision,actor.Revision);
 }
 // One wire projection of the authenticated merged HP chain. Revival remains
 // distinct from Use healing; LifeSequence is not CharacterGeneration.
 internal static OrdinaryLethalHealthProjection? LethalHealthProjection(StoredAdventurePlayer p)
 {
  if(p.LethalTraining is not{} h)return null;
  Require(p.Hp==Replay(p,p.Revision,null),"lethal_projection_hp");
  return new(checked((p.OrdinarySparring?.Hits??[]).Sum(x=>x.CounterDamage)),
   checked((p.Retaliation?.Sessions??[]).SelectMany(x=>x.Hits).Sum(x=>x.Damage)),
   checked((p.BandageUses?.Receipts??[]).Sum(x=>x.Restored)),
   checked(h.Hits.Sum(x=>x.Damage)),h.Revive is null?0:1,h.Revive is null?1:2);
 }
}
