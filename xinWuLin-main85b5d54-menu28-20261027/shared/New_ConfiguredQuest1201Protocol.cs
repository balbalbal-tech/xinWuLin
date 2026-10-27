namespace Jianxia2.Shared.ConfiguredWorld;

// NEW transport only. Neither GS quest opcodes nor NPC SourcePreview tokens grant this capability.
public static class NewConfiguredQuest1201Protocol
{
    public const string Mode="NEW-worlddb-quest1201-execution-v1";
    public const string ModeOption="--configured-world-quest-execution",PolicyOption="--configured-world-quest-policy";
    public const string PolicySha256="84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7";
    public const string QuestRowSha256="b3cb3d9424203b2e4c184c5cd356d90418405e48b0b52c09bde8fe9850f80929";
    public const ushort Inspect=63011,Execute=63012,BeginTalk=63013,Acknowledge=63014,Cancel=63015,Result=63016;
    public const int Version=1,LifetimeSeconds=30; public const uint QuestId=1201;
    public const double ContactRangeXZ=1.5;
    public static bool IsRequest(ushort code)=>code is >=Inspect and <=Cancel;
}
public sealed record NewConfiguredQuest1201Request(int Version,long RequestId,long MapEpoch,long WorldRevision,
    uint ClientMapId,uint EntityId,uint SourceSpawnId,uint PrototypeId,long Generation,
    string PolicySha256,uint QuestId,long ExpectedQuestRevision=-1,string ExpectedCheckpoint="",
    string Action="",string Capability="",string DeliveryId="",int PageIndex=0,string CompletionNonce="",long CancelThroughRequestId=0);
public sealed record NewConfiguredQuest1201Scope(string CharacterId,long ConnectionGeneration,uint ClientMapId,
    long MapEpoch,long WorldRevision,uint EntityId,uint SourceSpawnId,uint PrototypeId,long Generation,
    string SourceRecordSha256,long QuestRevision,string CheckpointSha256);
public sealed record NewConfiguredQuest1201Capability(string Action,string OpaqueToken,int ExpiresAfterSeconds);
public sealed record NewConfiguredQuest1201Receipt(string Action,long QuestRevision,string CheckpointSha256,
    string ReceiptSha256,long ExperienceDelta,long ExperienceAfter,bool PersistenceAcknowledged);
public sealed record NewConfiguredQuest1201Snapshot(string Phase,int ConditionProgress,long Experience,
    NewConfiguredQuest1201Capability? Capability,NewConfiguredQuest1201Receipt? Receipt);
public sealed record NewConfiguredQuest1201Page(string DeliveryId,uint SourceGroupId,uint SourceDialogueId,
    int PageIndex,int PageCount,string SourceText,string SourceTextSha256,string CompletionNonce,DateTimeOffset ExpiresAtUtc);
public sealed record NewConfiguredQuest1201Result(int Version,long RequestId,string Mode,string PolicySha256,
    uint QuestId,string Status,string Code,NewConfiguredQuest1201Scope? Scope,
    NewConfiguredQuest1201Snapshot? Snapshot=null,NewConfiguredQuest1201Page? Page=null);
