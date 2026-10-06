using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.WantedQuest;

// Stop-only observations. There is deliberately no item, quest, clock or travel import.
public sealed class TrustedWantedWarrantVipImport
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public List<ImportedWantedWarrantVip> Observations { get; set; } = [];
}
public sealed class ImportedWantedWarrantVip
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long ProfileGeneration { get; set; }
    [JsonRequired] public int ObservationVersion { get; set; }
    [JsonRequired] public long ObservationRevision { get; set; }
    [JsonRequired] public int Task1300 { get; set; }
    [JsonRequired] public int Task1301 { get; set; }
    [JsonRequired] public string ClockPolicyId { get; set; } = "";
    [JsonRequired] public DateTimeOffset ObservedAtUtc { get; set; }
}
internal sealed class StoredWantedWarrantVip
{
    [JsonRequired] public int ObservationVersion { get; set; }
    [JsonRequired] public long ObservationRevision { get; set; }
    [JsonRequired] public int Task1300 { get; set; }
    [JsonRequired] public int Task1301 { get; set; }
    [JsonRequired] public string ClockPolicyId { get; set; } = "";
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public DateTimeOffset ObservedAtUtc { get; set; }
}
internal sealed class StoredWantedWarrantState
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long ProfileGeneration { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public StoredWantedWarrantVip? Vip { get; set; }
    [JsonRequired] public StoredWantedWarrantReceipt? Receipt { get; set; }
}
internal sealed class StoredWantedWarrantReceipt
{
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public ushort AcceptedOpcode { get; set; }
    [JsonRequired] public long AcceptedRevision { get; set; }
    [JsonRequired] public long ResultRevision { get; set; }
    [JsonRequired] public long LifecycleRevision { get; set; }
    [JsonRequired] public long ActorRevision { get; set; }
    [JsonRequired] public long ObservationRevision { get; set; }
    [JsonRequired] public string Session { get; set; } = "";
    [JsonRequired] public int DialogueRevision { get; set; }
    [JsonRequired] public string Option { get; set; } = "";
    [JsonRequired] public int ItemIndex { get; set; }
    [JsonRequired] public string SourceIdentity { get; set; } = "";
    [JsonRequired] public string RegionRegistrationId { get; set; } = "";
    [JsonRequired] public long RegionHandle { get; set; }
    [JsonRequired] public int Map { get; set; }
    [JsonRequired] public int BaseX { get; set; }
    [JsonRequired] public int BaseY { get; set; }
    [JsonRequired] public int DestinationX { get; set; }
    [JsonRequired] public int DestinationY { get; set; }
    [JsonRequired] public string Phase { get; set; } = "Reserved";
    [JsonRequired] public bool NewWorldApplied { get; set; }
    [JsonRequired] public bool FightApplied { get; set; }
    [JsonRequired] public bool ScriptSucceeded { get; set; }
    [JsonRequired] public string Code { get; set; } = "";
    [JsonRequired] public List<WantedEventView> Events { get; set; } = [];
}
