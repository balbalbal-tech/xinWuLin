using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard;
internal static partial class OrdinaryLoafDiscardPolicy
{
 private static void RequireForeignHistory(StoredAdventurePlayer p,StoredActiveSkillOwner? owner,LoafDiscardReceipt r)
 {
  var q=r.Command;long time=r.AcceptedUnixMs;
  Require(time>=p.CreatedUtc.ToUnixTimeMilliseconds()&&time<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),"time_bounds");
  void At(long player,long actor,long stamp)=>Order(q.ExpectedPlayerRevision,q.ExpectedActorRevision,time,player,actor,stamp);
  foreach(var g in p.OrdinaryGrowth?.Receipts??[])
  {At(g.ExpectedPlayerRevision,g.ExpectedActorRevision,g.AcceptedUnixMs);if(g.Timer.Completed)At(g.Timer.CompletedPlayerRevision-1,g.Timer.CompletedActorRevision-1,g.Timer.CompletedUnixMs);}
  foreach(var rest in p.OrdinaryCrafting?.RestReceipts??[])
  {At(rest.Start.PlayerRevision,rest.Start.ActorRevision,rest.StartedUtcMs);if(rest.Status!="pending")At(rest.TerminalPlayerRevision-1,rest.TerminalActorRevision-1,rest.TerminalUtcMs);}
  foreach(var lesson in new[]{owner?.OrdinaryTraining,owner?.SecondLesson?.Receipt}.OfType<StoredOrdinaryCombatLesson>())
   At(lesson.ExpectedPlayerRevision,lesson.ExpectedActorRevision,lesson.LearnedUnixMs);
  if(p.Ordinary35Upgrade is{} u35)At(u35.ExpectedPlayerRevision,u35.ExpectedActorRevision,u35.AcceptedUnixMs);
  if(p.Ordinary36Upgrade is{} u36)At(u36.ExpectedPlayerRevision,u36.ExpectedActorRevision,u36.AcceptedUnixMs);
  if(p.OrdinarySparring is{} sparring)
  {
   var enrollment=sparring.Enrollment;
   At(enrollment.PlayerRevisionBefore,enrollment.ActorRevisionBefore,enrollment.AcceptedUnixMs);
   foreach(var hit in sparring.Hits)At(hit.PlayerRevisionBefore,hit.ActorRevisionBefore,hit.AcceptedUnixMs);
  }
  foreach(var use in p.BandageUses?.Receipts??[])At(use.Command.ExpectedPlayerRevision,use.Command.ExpectedActorRevision,use.AcceptedUnixMs);
  foreach(var round in p.OrdinaryPractice?.Rounds??[])
  {
   At(round.ExpectedPlayerRevision,round.ExpectedActorRevision,round.StartedUnixMs);
   foreach(var hit in round.Hits)At(hit.ExpectedPlayerRevision,hit.ExpectedActorRevision,hit.UnixMs);
   foreach(var impact in round.SkillTimeline?.Impacts??[])At(impact.ExpectedPlayerRevision,impact.ExpectedActorRevision,impact.UnixMs);
  }
  if(p.OrdinaryPractice?.Grant is{} grant)At(grant.ExpectedPlayerRevision,grant.ExpectedActorRevision,grant.AcceptedUnixMs);
  foreach(var cut in OrdinaryRetaliation.OrdinaryRetaliationPrefix.Cuts(p.Retaliation))At(cut.PlayerBefore,cut.ActorBefore,cut.UnixMs);
  foreach(var cut in OrdinaryLethalTraining.OrdinaryLethalTrainingHistory.CutsOrEmpty(p.LethalTraining))At(cut.PlayerBefore,cut.ActorBefore,cut.UnixMs);
  if(owner is not null)
   foreach(var renewal in OrdinaryDummyRenewalPolicy.Receipts(owner))At(renewal.Intent.ExpectedPlayerRevision,renewal.Intent.ExpectedActorRevision,renewal.AcceptedUnixMs);
  foreach(var gas in OrdinaryGasRecoveryPolicy.Receipts(owner?.GasRecoveries))At(gas.Intent.ExpectedPlayerRevision,gas.Intent.ExpectedActorRevision,gas.AcceptedUnixMs);
  if(owner?.EarlyGasRecovery is{} early)At(early.Intent.ExpectedPlayerRevision,early.Intent.ExpectedActorRevision,early.AcceptedUnixMs);
  if(owner?.Whole is{} whole)
   foreach(var cast in whole.Casts)
    if(cast.Intent.PositionRevision<=q.ExpectedPlayerRevision)
     Require(cast.Status=="completed"&&cast.CompletedMs<=time&&cast.Events.All(e=>e.ServerTimeMs<=time),"prior_cast_terminal");
    else Require(cast.AcceptedMs>=time,"later_cast_time");
 }
}
