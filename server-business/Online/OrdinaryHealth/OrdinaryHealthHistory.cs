using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryBandageUse;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryHealth;

// NEW ordinary health history. Neither a second HP authority nor a healing producer.
// Each family separately authenticates its receipt; this merge fixes their shared
// birth anchor, before/after HP and actual player/actor/time ordering.
internal static partial class OrdinaryHealthHistory
{
 private sealed record Change(long Player,long Actor,long Time,int Before,int After,int Amount,bool Healing);
 private static void Require(bool condition,string code){if(!condition)throw new InvalidDataException("ordinary_health_"+code);}
 private static IEnumerable<Change> Events(StoredAdventurePlayer p)
 {
  foreach(var session in p.Retaliation?.Sessions??[])
   foreach(var hit in session.Hits)
    yield return new(hit.Cut.PlayerBefore,hit.Cut.ActorBefore,hit.Cut.UnixMs,hit.HpBefore,hit.HpAfter,hit.Damage,false);
  foreach(var hit in p.OrdinarySparring?.Hits??[])
   yield return new(hit.PlayerRevisionBefore,hit.ActorRevisionBefore,hit.AcceptedUnixMs,hit.PlayerHpBefore,hit.PlayerHpAfter,hit.CounterDamage,false);
  foreach(var use in p.BandageUses?.Receipts??[])
   yield return new(use.Command.ExpectedPlayerRevision,use.Command.ExpectedActorRevision,use.AcceptedUnixMs,use.Command.HpBefore,use.HpAfter,use.Restored,true);
 }
 private static int Replay(StoredAdventurePlayer p,long cut,long? actorRevision)
 {
  if(p.LethalTraining is{} lethal)return ReplayWithLethal(p,lethal,cut,actorRevision);
  Require(cut>=1&&cut<=p.Revision,"cut_range");
  if(p.Retaliation is not null)
  {OrdinaryRetaliation.OrdinaryRetaliationStructure.ValidateStructure(p.Retaliation);Require(p.OrdinarySparring is not null,"retaliation_existing_birth");}
  var events=Events(p).OrderBy(x=>x.Player).ToArray();
  if(events.Length==0){Require(p.BandageUses is null||p.BandageUses.Receipts.Count==0,"unanchored_use");return AdventureInitialPolicy.InitialHp;}
  Require(p.OrdinarySparring is not null&&p.MaxHp==AdventureInitialPolicy.InitialHp,"birth_domain");
  var enrollment=p.OrdinarySparring!.Enrollment;
  int hp=AdventureInitialPolicy.InitialHp,at=hp;long player=enrollment.PlayerRevisionBefore,actor=enrollment.ActorRevisionBefore,time=enrollment.AcceptedUnixMs;
  Require(enrollment.Hp==hp&&enrollment.MaxHp==hp,"birth_anchor");
  foreach(var e in events)
  {
   Require(e.Player>player&&e.Actor>actor&&e.Player<p.Revision&&(!actorRevision.HasValue||e.Actor<actorRevision.Value)&&e.Time>=time,"ordered_cut");
   Require(e.Before==hp&&e.Before is>=1 and<=100&&e.After is>=1 and<=100,"hp_before");
   if(e.Healing)
   {int amount=Math.Min(OrdinaryBandageUseContract.Healing,AdventureInitialPolicy.InitialHp-hp);Require(amount>0&&e.Amount==amount&&e.After==hp+amount,"beneficial_use");}
   else Require(e.Amount>=0&&e.Amount<=5&&e.After==hp-e.Amount,"damage_delta");
   hp=e.After;if(e.Player<cut)at=hp;player=e.Player;actor=e.Actor;time=e.Time;
  }
  return at;
 }
 internal static int HpAt(StoredAdventurePlayer p,long playerCut)=>Replay(p,playerCut,null);
 internal static void Validate(StoredAdventurePlayer p,LearningActor actor)
 {
  if(p.OrdinarySparring is null&&p.BandageUses is null&&p.Retaliation is null&&p.LethalTraining is null)return; // Old unrelated HP domains unchanged.
  Require(p.MaxHp==AdventureInitialPolicy.InitialHp&&p.Hp==Replay(p,p.Revision,actor.Revision),"current_hp");
 }
 internal static int RecoveredHpTotal(StoredAdventurePlayer p)
 {
  // Validate the same HP chain before emitting the derived wire witness.
  Require(p.Hp==Replay(p,p.Revision,null),"projection_hp");
  return checked((p.BandageUses?.Receipts??[]).Sum(x=>x.Restored));
 }
 internal static int SparringCounterDamageTotal(StoredAdventurePlayer p)
 {
  Require(p.Hp==Replay(p,p.Revision,null),"projection_hp");
  return checked((p.OrdinarySparring?.Hits??[]).Sum(x=>x.CounterDamage));
 }
 internal static int RetaliationDamageTotal(StoredAdventurePlayer p)
 {
  Require(p.Hp==Replay(p,p.Revision,null),"projection_hp");
  return checked((p.Retaliation?.Sessions??[]).SelectMany(x=>x.Hits).Sum(x=>x.Damage));
 }

}
