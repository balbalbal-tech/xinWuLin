using System.Text.Json.Serialization;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.WantedQuest;

// Stopped-server trusted input only. No network request accepts any of these values.
public sealed class TrustedWantedTurnInImport
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public List<ImportedWantedTurnIn> Profiles { get; set; } = [];
}
public sealed class WantedVerificationBinding
{
    [JsonRequired] public string Kind { get; set; } = "";
    [JsonRequired] public int? TaskId { get; set; }
    [JsonRequired] public string Observation { get; set; } = "";
}
public sealed class WantedServerCalendar
{
    // Explicit observed fixed offset, not a guessed OS/user timezone or DST rule.
    [JsonRequired] public int OffsetMinutes { get; set; }
    [JsonRequired] public string TimeZoneObservation { get; set; } = "";
}
public sealed class ImportedWantedTurnIn
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public string AssignmentId { get; set; } = "";
    [JsonRequired] public long AssignmentRevision { get; set; }
    [JsonRequired] public bool OfficerAuthorized { get; set; }
    [JsonRequired] public long Reputation { get; set; }
    [JsonRequired] public Dictionary<int, long> InitialTasks { get; set; } = [];
    [JsonRequired] public WantedVerificationBinding VerificationBinding { get; set; } = new();
    [JsonRequired] public WantedServerCalendar Calendar { get; set; } = new();
    [JsonRequired] public List<int> MissionSlots { get; set; } = [];
    [JsonRequired] public Dictionary<int, int> TaskAccessCodes { get; set; } = [];
    [JsonRequired] public string TaskObserverMode { get; set; } = "";
    [JsonRequired] public StoredTurnInInventory Inventory { get; set; } = new();
}
internal sealed class StoredWantedTurnIn
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public string AssignmentId { get; set; } = "";
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public bool OfficerAuthorized { get; set; }
    [JsonRequired] public long Reputation { get; set; }
    [JsonRequired] public WantedVerificationBinding VerificationBinding { get; set; } = new();
    [JsonRequired] public WantedServerCalendar Calendar { get; set; } = new();
    [JsonRequired] public List<int> MissionSlots { get; set; } = [];
    [JsonRequired] public Dictionary<int, int> TaskAccessCodes { get; set; } = [];
    [JsonRequired] public string TaskObserverMode { get; set; } = "";
    [JsonRequired] public StoredTurnInInventory Inventory { get; set; } = new();
    // One accepted operation per assignment. Reservations survive every failure/restart.
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long AcceptedRevision { get; set; }
    [JsonRequired] public long AcceptedAssignmentRevision { get; set; }
    [JsonRequired] public string PendingEntry { get; set; } = "";
    [JsonRequired] public string PendingEffect { get; set; } = "";
    [JsonRequired] public bool ScriptSucceeded { get; set; }
    [JsonRequired] public string ResultCode { get; set; } = "";
    [JsonRequired] public int? RewardDraw { get; set; }
    [JsonRequired] public long NextEventSequence { get; set; } = 1;
    [JsonRequired] public List<WantedEventView> Events { get; set; } = [];
}
