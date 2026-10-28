namespace XinWuLin.GenericNewQuest;
public sealed partial class QuestEngine
{
 // Internal server reconciliation only. The journal must prove the exact persisted death;
 // reconnect may change epoch, but cannot create a death or alter its historical identity.
 public OperationResult CreditCommittedRootDeath(uint questId,ConfirmedDeath death)
 {
  lock(gate){using var operation=Enter();Check();var c=Current();var history=journal as IRootDeathHistory??throw new InvalidOperationException("root_death_history_required");history.RequireCommitted(death);
   var q=deployment.Get(questId);Eligible(q,c);var old=state.Quests.SingleOrDefault(x=>x.QuestId==questId);
   if(q.Primitive!="Kill"||old is null||old.Phase!=QuestPhase.Active||death.KillerCharacterId!=c.CharacterId||death.ServerSequence<=old.AcceptedDeathFloor||death.ServerSequence>Sequence()||!q.KillTargets.Contains(death.Identity)||state.Deaths.Any(x=>x.DeathId==death.DeathId))throw new InvalidOperationException("root_death_source_phase_or_replay");
   int progress=checked(old.Progress+1);var updated=old with{Progress=progress,Phase=progress==q.TargetCount?QuestPhase.Ready:QuestPhase.Active};
   return Commit("RootDeath",state with{Revision=checked(state.Revision+1),World=c,Quests=state.Quests.SetItem(state.Quests.IndexOf(old),updated),Deaths=state.Deaths.Add(new(death,q.Id,old.InstanceId))},c);
  }
 }
}
