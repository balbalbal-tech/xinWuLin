using System.Collections.Immutable;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;
namespace XinWuLin.NewWorldGuide1203.Aggregate;

public enum KillQuestPhase { NotAccepted, Active, Ready, Completed }
public sealed record ConsumedDeath(string DeathId,string CombatInstanceId,uint EntityId,uint SpawnId,long Generation,string BinarySpawnRowSha256,string CanonicalDecodedSpawnSha256,string MutationSha256,long CombatRevision,long RecordedAtStoreRevision,bool Credited,long AcceptedAtStoreRevision);
public sealed record KillQuestProgress(KillQuestPhase Phase,int Count,long? AcceptedAtStoreRevision,string? AcceptanceId,ImmutableArray<ConsumedDeath> Deaths,ImmutableArray<string> CombatTransactions,CombatMutation? LastCombatMutation,Quest1202RewardReceipt? RewardReceipt)
{public static KillQuestProgress Fresh=>new(KillQuestPhase.NotAccepted,0,null,null,ImmutableArray<ConsumedDeath>.Empty,ImmutableArray<string>.Empty,null,null);}
public sealed record CombatQuestSnapshot(long StoreRevision,string AggregateSha256,string CharacterId,string Name,QuestWorldPosition Position,ImmutableSortedDictionary<string,int> Inventory,QuestState Quest,string InventorySha256,CombatSnapshot? Combat,KillQuestProgress KillQuest,GuideQuestProgress GuideQuest)
{public CombatMutation? LastCombatMutation=>KillQuest.LastCombatMutation;public long TotalExperience=>checked(Quest.Experience+(KillQuest.RewardReceipt?.ExperienceDelta??0)+(GuideQuest.RewardReceipt?.ExperienceDelta??0));}
public sealed record CombatCommitResult(CombatQuestSnapshot Snapshot,JournalAcknowledgement Acknowledgement);
/// <summary>Opaque per-open store owner lease, never deserialize from client data.</summary>
public sealed class AggregateLease{internal AggregateLease(){}}
/// <summary>Supplied by authenticated Host's existing source-NPC capability boundary, not an RPC DTO.</summary>
public sealed record TrustedQuest1202Activation(string OperationId,string SourceQuestSha256,NpcIdentity Npc,long NpcGeneration,long MapEpoch);
public interface ICombatQuestAggregate:IDisposable
{
 bool IsFaulted{get;} CombatQuestSnapshot Read(); AggregateLease BindAuthenticatedOwner(string characterId);
 CombatQuestSnapshot UpdateWorld(AggregateLease lease,CombatQuestSnapshot expected,QuestWorldPosition position);
 CombatCommitResult CommitResume(AggregateLease lease,CombatQuestSnapshot expected,QuestWorldPosition resumedWorld,CombatMutation proposal);
 CombatCommitResult CommitCombat(AggregateLease lease,CombatQuestSnapshot expected,CombatMutation proposal);
 Quest1202SubmitAuthorization PrepareQuest1202Submit(AggregateLease lease,CombatQuestSnapshot expected,TrustedQuest1202Activation contact);
 CombatQuestSnapshot SubmitQuest1202(AggregateLease lease,CombatQuestSnapshot expected,Quest1202SubmitAuthorization authorization);
 void CancelQuest1202Submit(AggregateLease lease);
 CombatQuestSnapshot ActivateQuest1202(AggregateLease lease,CombatQuestSnapshot expected,TrustedQuest1202Activation activation);
}

public sealed record Quest1202RewardReceipt(string OperationId,string SourceQuestSha256,string AcceptanceId,long CommittedAtStoreRevision,string BeforeAggregateSha256,string PredecessorCheckpointSha256,string DeathLedgerSha256,NpcIdentity Verifier,long NpcGeneration,QuestWorldPosition Position,int CompletedKillCount,long ExperienceDelta,string Sha256);
/// <summary>In-process one-use authorization; Host maps a separate random network capability to this object.</summary>
public sealed class Quest1202SubmitAuthorization
{
 internal Quest1202SubmitAuthorization(string operationId,string aggregate,long revision,TrustedQuest1202Activation contact,long timestamp)
 {OperationId=operationId;ExpectedAggregateSha256=aggregate;ExpectedStoreRevision=revision;Contact=contact;IssuedTimestamp=timestamp;}
 public string OperationId{get;}public string ExpectedAggregateSha256{get;}public long ExpectedStoreRevision{get;}
 internal TrustedQuest1202Activation Contact{get;}internal long IssuedTimestamp{get;}
}
