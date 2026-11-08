namespace XinWuLin.GenericNewQuest;
// Closed two-record slice: Genesis then exactly one zero-reward1267 Accept.
// No Visit, Submit, Resume or imported completion is supported here.
public static class GuideOnly1267AcceptRecovery
{
 public static void Transaction(Deployment deployment,Aggregate before,QuestTransaction tx,WorldContext actualWorld,long sourceRevision)
 {
  GuideOnly1267GenesisRecovery.Snapshot(deployment,before);
  if(sourceRevision<0||tx is null||tx.After is null||tx.Kind!="Accept"||tx.TransactionId is not{Length:32}||!tx.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||tx.BeforeRevision!=0||tx.BeforeSha256!=Policy.Hash(before)||tx.AfterSha256!=Policy.Hash(tx.After)||tx.TransactionSha256!=Policy.Hash(tx with{TransactionSha256=""}))throw Bad("transaction_hash_chain");
  var after=tx.After;var q=deployment.Get(1267);
  if(actualWorld!=before.World||after.World!=actualWorld||after.Quests.IsDefault||after.Quests.Length!=1)throw Bad("actual_world_and_single_accept");
  try{KillRootRecoveryRules.Eligible(q,actualWorld,before);}catch(InvalidOperationException){throw Bad("source_eligibility");}
  var accepted=after.Quests[0];
  if(accepted.QuestId!=1267||accepted.SourceSha256!=q.SourceSha256||accepted.Phase!=QuestPhase.Active||accepted.Progress!=0||accepted.AcceptedDeathFloor!=sourceRevision||accepted.InstanceId is not{Length:32}||!accepted.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f'))throw Bad("exact_active_instance");
  var expected=before with{Revision=1,Quests=[accepted]};if(Policy.Hash(after)!=Policy.Hash(expected))throw Bad("accept_cannot_change_other_state");
 }
 static InvalidDataException Bad(string reason)=>new("guide1267_accept_recovery_"+reason);
}
