using System.Collections.Immutable;
using XinWuLin.GenericNewQuest;
namespace XinWuLin.NewManualLevel;
public sealed record SessionScope(string CharacterId,long Connection,uint MapId,long Epoch,long PoseRevision,bool Alive);
public interface ITrustedSession { SessionScope Read(); }
public sealed record LevelSpend(string SpendId,string CharacterId,int FromLevel,int ToLevel,long Amount,string SourceTableSha256,string PolicyVersion,long BeforeRevision,string ReceiptSha256);
// A NEW complete aggregate contract, not an import/migration of any old save.
public sealed record ProgressionAggregate(string Schema,string PolicyVersion,string LevelTableSha256,string QuestDeploymentSha256,long Revision,SessionScope Scope,int Level,ImmutableArray<QuestState> Quests,ImmutableArray<DeathConsumption> Deaths,ImmutableArray<RewardReceipt> Rewards,ImmutableArray<LevelSpend> Spends,string OtherGameplayStateSha256) {
 public long Earned=>Rewards.Aggregate(0L,(n,x)=>checked(n+x.Experience));
 public long Spent=>Spends.Aggregate(0L,(n,x)=>checked(n+x.Amount));
 public long Available=>checked(Earned-Spent);
}
public sealed record LevelTransaction(string TransactionId,long BeforeRevision,string BeforeSha256,ProgressionAggregate After,string AfterSha256,string TransactionSha256);
public interface IProgressionJournal {
 // Authenticated, source-validated, committed read; no client snapshot import.
 ProgressionAggregate ReadCommitted();
 JournalAck Commit(LevelTransaction transaction);
}
public sealed record LevelResult(string Status,ProgressionAggregate? Acknowledged,string? SpendReceiptSha256=null);
public sealed class LevelCapability {
 internal readonly Guid Owner;internal readonly SessionScope Scope;internal readonly long Revision;internal readonly int Level;internal readonly long Cost;internal readonly long Expires;internal bool Used;
 internal LevelCapability(Guid owner,SessionScope scope,long revision,int level,long cost,long expires){(Owner,Scope,Revision,Level,Cost,Expires)=(owner,scope,revision,level,cost,expires);}
}
