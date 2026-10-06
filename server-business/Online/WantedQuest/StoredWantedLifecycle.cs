using System.Text.Json.Serialization;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.WantedQuest;

// Trusted, stopped-server player-state input. No network DTO accepts this data.
// Assignment, random outcomes, timer resources and target identities cannot be imported.
public sealed class TrustedWantedLifecycleImport
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public List<ImportedWantedLifecycle> Profiles { get; set; } = [];
}
public sealed class ImportedWantedLifecycle
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public bool OfficerAuthorized { get; set; }
    [JsonRequired] public long Reputation { get; set; }
    [JsonRequired] public string PlayerSex { get; set; } = "";
    [JsonRequired] public Dictionary<int, long> Tasks { get; set; } = [];
    [JsonRequired] public WantedVerificationBinding VerificationBinding { get; set; } = new();
    [JsonRequired] public WantedServerCalendar Calendar { get; set; } = new();
    [JsonRequired] public List<int> MissionSlots { get; set; } = [];
    [JsonRequired] public Dictionary<int, int> TaskAccessCodes { get; set; } = [];
    [JsonRequired] public string TaskObserverMode { get; set; } = "";
    [JsonRequired] public StoredTurnInInventory Inventory { get; set; } = new();
}
internal sealed class StoredWantedLifecycle
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long ProfileGeneration { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public bool OfficerAuthorized { get; set; }
    [JsonRequired] public long Reputation { get; set; }
    [JsonRequired] public string PlayerSex { get; set; } = "";
    [JsonRequired] public Dictionary<int, long> Tasks { get; set; } = [];
    [JsonRequired] public WantedVerificationBinding VerificationBinding { get; set; } = new();
    [JsonRequired] public WantedServerCalendar Calendar { get; set; } = new();
    [JsonRequired] public List<int> MissionSlots { get; set; } = [];
    [JsonRequired] public Dictionary<int, int> TaskAccessCodes { get; set; } = [];
    [JsonRequired] public string TaskObserverMode { get; set; } = "";
    [JsonRequired] public StoredTurnInInventory Inventory { get; set; } = new();
    [JsonRequired] public string Stage { get; set; } = "idle";
    [JsonRequired] public WantedLifecycleSelectionView? Selection { get; set; }
    [JsonRequired] public StoredWantedTrigger? Timer500 { get; set; }
    [JsonRequired] public StoredWantedTrigger? Region600 { get; set; }
    [JsonRequired] public long NextTriggerHandle { get; set; } = 1;
    // Bounded last-operation receipt. Prior request revisions remain stale forever;
    // rotating the journal never makes an old choice or random draw executable again.
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public ushort AcceptedOpcode { get; set; }
    [JsonRequired] public long AcceptedRevision { get; set; }
    [JsonRequired] public string AcceptedSession { get; set; } = "";
    [JsonRequired] public string AcceptedOption { get; set; } = "";
    [JsonRequired] public int AcceptedDialogueRevision { get; set; }
    // Additive optional receipt; old lifecycle-only snapshots retain their exact scope.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredWantedWorldOperation? WorldOperation { get; set; }
    [JsonRequired] public string PendingEntry { get; set; } = "";
    [JsonRequired] public string PendingEffect { get; set; } = "";
    [JsonRequired] public StoredWantedAcceptanceRecovery? PreActiveFailure { get; set; }
    [JsonRequired] public bool RecoveryRequired { get; set; }
    [JsonRequired] public bool RecoveryBlocked { get; set; }
    [JsonRequired] public bool ScriptSucceeded { get; set; }
    [JsonRequired] public string ResultCode { get; set; } = "";
    [JsonRequired] public List<StoredWantedDraw> Draws { get; set; } = [];
    [JsonRequired] public long NextEventSequence { get; set; } = 1;
    [JsonRequired] public List<WantedEventView> Events { get; set; } = [];
}
internal sealed class StoredWantedTrigger
{
    [JsonRequired] public long Handle { get; set; }
    [JsonRequired] public int CustomId { get; set; }
    [JsonRequired] public int TriggerId { get; set; }
    [JsonRequired] public int TargetMap { get; set; }
    [JsonRequired] public string State { get; set; } = "registered";
    [JsonRequired] public DateTimeOffset? StartedAtUtc { get; set; }
    [JsonRequired] public DateTimeOffset? DeadlineUtc { get; set; }
    [JsonRequired] public string Callback { get; set; } = "";
    [JsonRequired] public string RegistrationId { get; set; } = "";
    [JsonRequired] public string DispatchOperationId { get; set; } = "";
}
internal sealed record StoredWantedDraw(int Minimum, int Maximum, int Value);

// Bounded evidence of a failed idle source invocation before activation. It survives
// subsequent officer menus and authorizes only a fresh, explicit acceptance, never replay.
internal sealed class StoredWantedAcceptanceRecovery
{
    // Prior proof records admitted only Task_Confirm. The additive default preserves
    // that exact old contract; new menu/help proofs always serialize their explicit entry.
    public string Entry { get; set; } = "Task_Confirm";
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long AcceptedRevision { get; set; }
    [JsonRequired] public string PendingEffect { get; set; } = "";
    [JsonRequired] public List<StoredWantedDraw> Draws { get; set; } = [];
    [JsonRequired] public List<WantedEventView> Events { get; set; } = [];
}

internal sealed class StoredWantedWorldOperation
{
    [JsonRequired] public string Kind { get; set; } = "";
    [JsonRequired] public int EntityId { get; set; }
    [JsonRequired] public long EntityGeneration { get; set; }
    [JsonRequired] public string EncounterId { get; set; } = "";
    [JsonRequired] public long AcceptedCombatRevision { get; set; }
    [JsonRequired] public string DeathReceiptId { get; set; } = "";
}
