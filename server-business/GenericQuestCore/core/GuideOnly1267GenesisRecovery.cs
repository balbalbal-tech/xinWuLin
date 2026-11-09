namespace XinWuLin.GenericNewQuest;
// First closed slice of independent Guide-only recovery. It deliberately cannot
// validate task progress or a reward until a full authoritative root journal exists.
public static class GuideOnly1267GenesisRecovery
{
 public static void Snapshot(Deployment deployment,Aggregate state)
 {
  ReviewedGuide1267Admission.Require(deployment);
  if(state is null||state.World is null||state.CharacterId!=state.World.CharacterId||state.DeploymentSha256!=deployment.Sha256||state.Revision!=0||state.Quests.IsDefault||!state.Quests.IsEmpty||state.Deaths.IsDefault||!state.Deaths.IsEmpty||state.Rewards.IsDefault||!state.Rewards.IsEmpty||state.GuideVisits.IsDefault||!state.GuideVisits.IsEmpty)throw Bad("empty_genesis_only");
  KillRootRecoveryRules.World(state.World);
 }
 public static void Transaction(Deployment deployment,QuestTransaction transaction,WorldContext authoritativeWorld)
 {
  ArgumentNullException.ThrowIfNull(authoritativeWorld);
  if(transaction is null||transaction.After is null||transaction.TransactionId is not{Length:32}||!transaction.TransactionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||transaction.Kind!="Genesis"||transaction.BeforeRevision!=-1||transaction.After.World!=authoritativeWorld||transaction.AfterSha256!=Policy.Hash(transaction.After)||transaction.BeforeSha256!=Policy.Hash(transaction.After with{Revision=-1})||transaction.TransactionSha256!=Policy.Hash(transaction with{TransactionSha256=""}))throw Bad("genesis_transaction_scope");
  Snapshot(deployment,transaction.After);
 }
 static InvalidDataException Bad(string reason)=>new("guide1267_genesis_recovery_"+reason);
}
