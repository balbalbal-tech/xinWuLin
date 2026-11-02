using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace XinWuLin.GenericNewQuest;
public static class Policy {
 public const string Version="NEW-generic-TalkKill-core-v1-20261026";
 public const string Guide1206Version="NEW-generic-TalkKillGuide1206-fresh-v1-20261030";
 public const string Guides1206And1209Version="NEW-generic-TalkKillGuides1206-1209-fresh-v2-20261102";
 public static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value))).ToLowerInvariant();
 public static string HashText(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
}
public sealed record WorldContext(string CharacterId,long Connection,uint MapId,long Epoch,long PoseRevision,int Level,int Career,int Sect,int Gender,int Camp,bool Alive);
public sealed record NpcIdentity(long EntityId,uint SpawnId,uint PrototypeId,uint MapId,string SourceSha256);
public sealed record MonsterIdentity(long EntityId,uint SpawnId,uint PrototypeId,uint MapId,string SourceSha256);
public sealed record ConfirmedDeath(string DeathId,string KillerCharacterId,uint MapId,long Epoch,long ServerSequence,MonsterIdentity Identity);
// Implement only on server: never deserialize these interfaces from a wire request.
public interface ITrustedWorld { WorldContext Read(); bool IsContact(NpcIdentity npc); }
public interface IConfirmedDeathReader { long LatestSequence {get;} bool TryRead(object opaqueServerDeath,out ConfirmedDeath? death); }
public interface IMonotonicClock { long Milliseconds {get;} }
public enum CommitStatus { Applied,Rejected,OutcomeUnknown }
public sealed record JournalAck(CommitStatus Status,string TransactionSha256,string AfterSha256);
public interface IQuestJournal { JournalAck Commit(QuestTransaction transaction); }
public enum QuestPhase { Active,Ready,Completed }
public sealed record QuestState(uint QuestId,string SourceSha256,QuestPhase Phase,int Progress,string InstanceId,long AcceptedDeathFloor);
public sealed record DeathConsumption(ConfirmedDeath Evidence,uint QuestId,string InstanceId) {public string DeathId=>Evidence.DeathId;}
public sealed record RewardReceipt(uint QuestId,string InstanceId,string SourceSha256,long Experience,string ReceiptId);
public sealed record Aggregate(string CharacterId,string DeploymentSha256,long Revision,WorldContext World,ImmutableArray<QuestState> Quests,ImmutableArray<DeathConsumption> Deaths,ImmutableArray<RewardReceipt> Rewards) {
 public ImmutableArray<GuideVisitCompletion> GuideVisits{get;init;}=ImmutableArray<GuideVisitCompletion>.Empty;
 public long TotalEarned=>Rewards.Aggregate(0L,(sum,r)=>checked(sum+r.Experience));
}
public sealed record QuestTransaction(string TransactionId,string Kind,long BeforeRevision,string BeforeSha256,Aggregate After,string AfterSha256,string TransactionSha256);
public sealed record OperationResult(string Status,Aggregate? Acknowledged,string? ReceiptId=null);
public enum ActionKind { Accept,Talk,Submit }
public sealed class ContactEvidence {
 internal readonly Guid Owner; internal readonly ActionKind Action; internal readonly uint QuestId; internal readonly WorldContext Context; internal readonly NpcIdentity Npc; internal readonly long Expires; internal readonly long Revision; internal bool Used;
 internal ContactEvidence(Guid owner,ActionKind action,uint questId,WorldContext context,NpcIdentity npc,long expires,long revision) {(Owner,Action,QuestId,Context,Npc,Expires,Revision)=(owner,action,questId,context,npc,expires,revision);}
}
public sealed class DeathEvidence {
 internal readonly Guid Owner; internal readonly ConfirmedDeath Death; internal readonly WorldContext Context; internal readonly long Revision; internal readonly long Expires; internal bool Used;
 internal DeathEvidence(Guid owner,ConfirmedDeath death,WorldContext context,long revision,long expires) {(Owner,Death,Context,Revision,Expires)=(owner,death,context,revision,expires);}
}
