using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Explicit NEW finite host protocol for the pinned original starter261..263.
// These are not original GS opcodes. Actor identity and every reward are server-owned.
public static class StarterStoryOp
{
    public const ushort StateRequest = 2100, Open = 2101, Accept = 2102, Finish = 2103,
        Equip = 2104, Unequip = 2105, Close = 2106, Reply = 2107, Changed = 2108, TeacherOther = 2109, TeamCreate = 2110, TeamDisband = 2111, UseHeadgear = 2112;
}
public sealed record StarterStoryOpenRequest : Versioned
{
    public string NpcKey { get; init; } = "";
    public long ExpectedRevision { get; init; }
}
public record StarterStoryCommand : Versioned
{
    public string Session { get; init; } = "";
    public long ExpectedRevision { get; init; }
}
public sealed record StarterStoryTaskRequest : StarterStoryCommand
{
    public int TaskId { get; init; }
}
public sealed record StarterTownTeamRequest : Versioned
{
    public long ExpectedRevision { get; init; }
    public string OperationId { get; init; } = "";
}
public sealed record StarterStoryEquipmentRequest : StarterStoryCommand
{
    public long InstanceId { get; init; }
    public int ItemGeneration { get; init; }
    public int EquipmentSlot { get; init; }
}
public sealed record StarterHeadgearRequest : StarterStoryCommand
{
    public string OperationId {get;init;}="";
    public long ExpectedActorRevision {get;init;}
    public long InstanceId {get;init;}
    public int ItemGeneration {get;init;}
}
public sealed record StarterStoryCloseRequest : Versioned
{
    public string Session { get; init; } = "";
}
public sealed record StarterStoryTaskState(int TaskId, string Name, string FromNpcKey, string ToNpcKey,
    bool Accepted, bool Completed, bool ObjectiveMet, bool CanAccept, bool CanFinish,
    string AcceptCode, string FinishCode, IReadOnlyList<string> AcceptDialogue, IReadOnlyList<string> FinishDialogue);
public sealed record StarterStoryItemState(long InstanceId, int Generation, int Genre, int Detail, int Particular,
    string Name, int Quantity, int BagCell, int EquipmentSlot, int Weight, int RequiredLevel, string SourceCatalogSha256);
public sealed record StarterStoryEffect(string Kind, int SourceId, long Before, long After, string Detail);
public sealed record StarterStoryState(uint CharacterId, int Generation, long Revision, int Level, long Experience,
    long Cash, int FreeCells, long CurrentWeight, int MaximumWeight, long Task3359, long Task3378,
    IReadOnlyList<StarterStoryTaskState> Tasks, IReadOnlyList<StarterStoryItemState> Items,
    int MainTaskNew1B, string SourceCatalogSha256, string PolicyId, int MainTaskNew6B = 0, int InventoryVersion = 1)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<SourceItemLocationReceipt>? TaskEquipmentReceipts {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<MobileTaskCashReceipt>? TaskCashReceipts {get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<SourceItemGrantReceiptView>? TaskItemReceipts {get;init;}

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Quest283StoryLink? Quest283 { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StarterTrainingStoryState? StarterTraining { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TaskJournalRewardSnapshot? JournalRewards { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryContinuationJournalSnapshot? ContinuationJournal { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StarterTownStoryState? StarterTown { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NoviceHuntingStoryState? NoviceHunting {get;init;}
}
public sealed record NoviceHuntingStoryState(string PolicyId,string SourceCatalogSha256,bool Adopted,bool Omitted7003)
{
    // Optional, read-only count from the same validated player root, not cumulative kills/pickups.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public int? HeldVerifiedTailCount {get;init;}
}
public sealed record StarterTownStoryState(string PolicyId, string SourceCatalogSha256, bool Adopted,
    IReadOnlyList<int> OmittedUnknownActionIds, bool TeacherVisited, int MainTaskNew16B, StarterSoloTeamState? Team);
public sealed record StarterSoloTeamState(string TeamId, string PolicyId, uint LeaderId, int LeaderGeneration,
    long CreatedAtRevision, IReadOnlyList<StarterSoloTeamMember> Members);
public sealed record StarterSoloTeamMember(uint CharacterId, int Generation);
public sealed record StarterTrainingStoryState(string PolicyId, string SourceCatalogSha256, bool Adopted,
    int KillCount, int RequiredKills, bool TriggerCompleted, int MainTaskNew11B);
public sealed record StarterStoryMenu(string Session, uint CharacterId, int Generation, long Revision,
    string NpcKey, string NpcName, uint SourceSpawnId, uint SourceEntryId, long ExpiresUnixMs,
    IReadOnlyList<StarterStoryTaskState> Tasks)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SourceFixedTaskTarget? Target {get;init;}
}
// A different opaque purpose-bound context. Only Equip/Unequip use this token;
// Accept/Finish require Menu.Session and cannot substitute InventoryContext.Session.
public sealed record StarterStoryInventoryContext(string Session, uint CharacterId, int Generation,
    long Revision, long ExpiresUnixMs)
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SourceFixedTaskTarget? Target {get;init;}
}
public sealed record StarterStoryReply : Versioned
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public SourceFixedTaskTarget? Target {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)] public int TaskFlowVersion {get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? TaskFlowCatalogIdentity {get;init;}
    public ushort RequestOpcode { get; init; }
    public bool Enabled { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    // The original IsNewTaskSystemOpen value is Unknown. Enabled is an explicit
    // NEW operator choice, never an inferred source global or saved-player default.
    public string SwitchPolicy { get; init; } = "original-switch-unknown";
    public StarterStoryState? State { get; init; }
    public StarterStoryMenu? Menu { get; init; }
    public StarterStoryInventoryContext? InventoryContext { get; init; }
    public IReadOnlyList<StarterStoryEffect> Effects { get; init; } = [];
}
