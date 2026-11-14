using System.Collections.Immutable;
using System.Text.Json.Serialization;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
namespace XinWuLin.All31ManualLevel.Persistence;

public enum KillQuestPhase { NotAccepted, Active, Ready, Completed }
public sealed record ConsumedDeath(string DeathId,uint MapId,string CombatInstanceId,uint EntityId,uint SpawnId,long Generation,string BinarySpawnRowSha256,string CanonicalDecodedSpawnSha256,string MutationSha256,long CombatRevision,long RecordedAtStoreRevision,bool Credited,long AcceptedAtStoreRevision);
public sealed record KillQuestProgress(KillQuestPhase Phase,int Count,long? AcceptedAtStoreRevision,string? AcceptanceId,ImmutableArray<ConsumedDeath> Deaths,ImmutableArray<string> CombatTransactions,[property:JsonIgnore] CombatMutation? LastCombatMutation,Quest1202RewardReceipt? RewardReceipt)
{public static KillQuestProgress Fresh=>new(KillQuestPhase.NotAccepted,0,null,null,ImmutableArray<ConsumedDeath>.Empty,ImmutableArray<string>.Empty,null,null);}
public sealed record CombatQuestSnapshot(long StoreRevision,string AggregateSha256,string CharacterId,string Name,QuestWorldPosition Position,ImmutableSortedDictionary<string,int> Inventory,QuestState Quest,string InventorySha256,CombatSnapshot? Combat,KillQuestProgress KillQuest,GuideQuestProgress GuideQuest,ImmutableSortedDictionary<uint,CombatMutation> Maps,long ConnectionGeneration)
{[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public OrdinaryKillExperiencePartition? KillExperience{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public OrdinaryGroundPartition? Ground{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public GsFreshPartition? GsStarter{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public ReviewedGuides1267Partition? ReviewedGuides1267{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public MultiPartEquipmentPartition? MultiEquipment{get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public TrainingEquipmentState? Equipment{get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryPosePartition? OrdinaryPoses{get;init;}
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public GenericRootProgress? GenericRoot{get;init;}[JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryPlayerLife? PlayerLife{get;init;}
 public LevelProgress LevelProgress{get;init;}=LevelProgress.Fresh;public int CreationSeedLevel=>Quest.Genesis.Level;public int DerivedLevel=>LevelProgress.DerivedLevel;public long SpentExperience=>LevelProgress.Spent;public long AvailableExperience=>checked(TotalExperience-SpentExperience);public CombatMutation? LastCombatMutation=>KillQuest.LastCombatMutation;public long TotalExperience=>checked((KillExperience?.TotalEarned??0)+(ReviewedGuides1267?.TotalEarned??0)+(GenericRoot?.Transaction.After.TotalEarned??0)+Quest.Experience+(KillQuest.RewardReceipt?.ExperienceDelta??0)+(GuideQuest.RewardReceipt?.ExperienceDelta??0));}
public sealed record CombatCommitResult(CombatQuestSnapshot Snapshot,JournalAcknowledgement Acknowledgement);
/// <summary>Opaque per-open store owner lease, never deserialize from client data.</summary>
public sealed class AggregateLease{internal AggregateLease(){}}
/// <summary>Supplied by authenticated Host's existing source-NPC capability boundary, not an RPC DTO.</summary>
public sealed record TrustedQuest1202Activation(string OperationId,string SourceQuestSha256,NpcIdentity Npc,long NpcGeneration,long MapEpoch);
public interface ICombatQuestAggregate:IDisposable
{
 bool IsFaulted{get;} CombatQuestSnapshot Read(); AggregateLease BindAuthenticatedOwner(string characterId);
 CombatQuestSnapshot UpdateWorld(AggregateLease lease,CombatQuestSnapshot expected,QuestWorldPosition position);
 MapJournal PrepareMapEntry(AggregateLease lease,CombatQuestSnapshot expected,Func<TrustedCombatContext> context,IServerHitGeometry geometry);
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
