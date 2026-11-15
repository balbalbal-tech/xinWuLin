using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryHealth;
internal static partial class OrdinaryHealthHistory
{
 // Same stopped-activity historical fence for a damage or healing operation.
 // Faction admission remains with the operation, not with the HP timeline.
 internal static void RequireIdleCut(StoredAdventurePlayer p,LearningActor a,StoredActiveSkillOwner? owner,long actorCut,long playerCut,long time,OrdinaryRetaliation.RetaliationCut? ownRetaliationCut=null,OrdinaryLethalTraining.LethalTrainingCut? ownLethalCut=null)
 {
  Require(actorCut>0&&actorCut<a.Revision&&playerCut>0&&playerCut<p.Revision&&time>=p.CreatedUtc.ToUnixTimeMilliseconds()&&time<=DateTimeOffset.MaxValue.ToUnixTimeMilliseconds(),"operation_cut");
  if(owner?.Whole is{} w)
   foreach(var c in w.Casts)
    if(c.Intent.PositionRevision<=playerCut)Require(c.Status=="completed"&&c.CompletedMs<=time&&c.Events.All(x=>x.ServerTimeMs<=time),"prior_cast_terminal");
    else Require(c.AcceptedMs>=time,"later_cast_time");
  void Order(long otherActor,long otherPlayer,long otherTime)
  {Require(otherPlayer<playerCut?otherActor<actorCut&&otherTime<=time:otherPlayer>playerCut&&otherActor>actorCut&&otherTime>=time,"activity_cut_order");}
  if(ownRetaliationCut is not null)
   Require(ownRetaliationCut.PlayerBefore==playerCut&&ownRetaliationCut.ActorBefore==actorCut&&ownRetaliationCut.UnixMs==time&&
    OrdinaryRetaliation.OrdinaryRetaliationPrefix.Cuts(p.Retaliation).Any(x=>ReferenceEquals(x,ownRetaliationCut)),"retaliation_self_cut");
  foreach(var cut in OrdinaryRetaliation.OrdinaryRetaliationPrefix.Cuts(p.Retaliation))
   if(!ReferenceEquals(cut,ownRetaliationCut))Order(cut.ActorBefore,cut.PlayerBefore,cut.UnixMs);
  if(ownLethalCut is not null)
   Require(ownLethalCut.PlayerBefore==playerCut&&ownLethalCut.ActorBefore==actorCut&&ownLethalCut.UnixMs==time&&
    OrdinaryLethalTraining.OrdinaryLethalTrainingHistory.CutsOrEmpty(p.LethalTraining).Any(x=>ReferenceEquals(x,ownLethalCut)),"lethal_self_cut");
  foreach(var cut in OrdinaryLethalTraining.OrdinaryLethalTrainingHistory.CutsOrEmpty(p.LethalTraining))
   if(!ReferenceEquals(cut,ownLethalCut))Order(cut.ActorBefore,cut.PlayerBefore,cut.UnixMs);
  foreach(var g in p.OrdinaryGrowth?.Receipts??[])
  {Order(g.ExpectedActorRevision,g.ExpectedPlayerRevision,g.AcceptedUnixMs);if(g.Timer.Completed)Order(g.Timer.CompletedActorRevision-1,g.Timer.CompletedPlayerRevision-1,g.Timer.CompletedUnixMs);}
  foreach(var c in p.OrdinaryCrafting?.Receipts??[])
  {Order(c.ExpectedActorRevision,c.ExpectedPlayerRevision,c.StartedUnixMs);if(c.Status!="pending")Order(c.TerminalActorRevision-1,c.TerminalPlayerRevision-1,c.TerminalUnixMs);}
  foreach(var r in p.OrdinaryCrafting?.RestReceipts??[])
  {Order(r.Start.ActorRevision,r.Start.PlayerRevision,r.StartedUtcMs);if(r.Status!="pending")Order(r.TerminalActorRevision-1,r.TerminalPlayerRevision-1,r.TerminalUtcMs);}
  foreach(var lesson in new[]{owner?.OrdinaryTraining,owner?.SecondLesson?.Receipt}.OfType<StoredOrdinaryCombatLesson>())
   Order(lesson.ExpectedActorRevision,lesson.ExpectedPlayerRevision,lesson.LearnedUnixMs);
  foreach(var g in p.OrdinaryGrowth?.Receipts??[])
   if(g.ExpectedPlayerRevision<playerCut)Require(g.Timer.Completed&&g.Timer.CompletedPlayerRevision<=playerCut&&g.Timer.CompletedActorRevision<=actorCut&&g.Timer.CompletedUnixMs<=time,"growth_idle_cut");
  foreach(var c in p.OrdinaryCrafting?.Receipts??[])
   if(c.ExpectedPlayerRevision<playerCut)Require(c.Status!="pending"&&c.TerminalPlayerRevision<=playerCut&&c.TerminalActorRevision<=actorCut&&c.TerminalUnixMs<=time,"craft_idle_cut");
  foreach(var r in p.OrdinaryCrafting?.RestReceipts??[])
   if(r.Start.PlayerRevision<playerCut)Require(r.Status!="pending"&&r.TerminalPlayerRevision<=playerCut&&r.TerminalActorRevision<=actorCut&&r.TerminalUtcMs<=time,"rest_idle_cut");
 }
}
