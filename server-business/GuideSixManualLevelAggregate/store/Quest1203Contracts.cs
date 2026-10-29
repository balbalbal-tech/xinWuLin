using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
namespace XinWuLin.GuideSixManualLevel.Persistence;
public enum GuideQuestPhase { NotAccepted, Active, Ready, Completed }
public enum GuideAction { Accept, Explore, Submit }
public sealed record GuideWorldFence(QuestWorldPosition Position,long ConnectionGeneration,bool Alive);
public sealed record TrustedGuideNpc(uint EntityId,uint SpawnId,uint PrototypeId,string Role,string SourceTable,string BinarySpawnRowSha256,uint MapId,long MapEpoch,long Generation,bool Alive);
public sealed record GuideQuestProgress(GuideQuestPhase Phase,Guid QuestInstance,string? PrerequisiteReceiptSha256,long? AcceptedAtStoreRevision,Guid? ExplorationEvent,long? ExploredAtStoreRevision,Quest1203RewardReceipt? RewardReceipt)
{ public static GuideQuestProgress Fresh=>new(GuideQuestPhase.NotAccepted,Guid.Empty,null,null,null,null,null); }
public sealed record Quest1203RewardReceipt(Guid EventId,string SourceQuestSha256,Guid QuestInstance,string PrerequisiteReceiptSha256,Guid ExplorationEvent,long CommittedAtStoreRevision,string BeforeAggregateSha256,QuestWorldPosition Position,TrustedGuideNpc Verifier,long ExperienceDelta,string Sha256);
public sealed class Quest1203Authorization
{
 internal Quest1203Authorization(GuideAction action,string aggregate,long revision,GuideWorldFence world,TrustedGuideNpc? npc,long timestamp){Action=action;ExpectedAggregateSha256=aggregate;ExpectedStoreRevision=revision;World=world;Npc=npc;IssuedTimestamp=timestamp;}
 public GuideAction Action{get;} public string ExpectedAggregateSha256{get;} public long ExpectedStoreRevision{get;}
 internal GuideWorldFence World{get;} internal TrustedGuideNpc? Npc{get;} internal long IssuedTimestamp{get;}
}
public interface IGuideQuestAggregate:ICombatQuestAggregate
{
 Quest1203Authorization PrepareQuest1203Action(AggregateLease lease,CombatQuestSnapshot expected,GuideAction action,GuideWorldFence world,TrustedGuideNpc? npc=null);
 CombatQuestSnapshot ConfirmQuest1203(AggregateLease lease,CombatQuestSnapshot expected,Quest1203Authorization authorization,GuideWorldFence currentWorld,TrustedGuideNpc? currentNpc=null);
 void CancelQuest1203(AggregateLease lease);
}
