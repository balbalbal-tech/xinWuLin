using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.WantedRecovery;

// NEW, independent bounded journal. Missing in old saves means Unknown, never a guessed checkpoint.
internal sealed class StoredWantedRecovery
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long ProfileGeneration { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public StoredWantedReturnPoint? ReturnPoint { get; set; }
    [JsonRequired] public StoredWantedRecoveryReceipt? Receipt { get; set; }
}
internal sealed class StoredWantedReturnPoint
{
    [JsonRequired] public int Map { get; set; }
    [JsonRequired] public int X { get; set; }
    [JsonRequired] public int Y { get; set; }
    [JsonRequired] public string AcceptanceOperationId { get; set; } = "";
    [JsonRequired] public string RegionRegistrationId { get; set; } = "";
    [JsonRequired] public long AcceptanceRevision { get; set; }
    [JsonRequired] public long ActorRevision { get; set; }
}
internal sealed class StoredWantedRecoveryReceipt
{
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long AcceptedRevision { get; set; }
    [JsonRequired] public long LifecycleRevision { get; set; }
    [JsonRequired] public long CombatRevision { get; set; }
    [JsonRequired] public long ActorRevision { get; set; }
    [JsonRequired] public string Phase { get; set; } = "Reserved";
    [JsonRequired] public string CancelOperationId { get; set; } = "";
    [JsonRequired] public bool CancelRequired { get; set; }
    [JsonRequired] public bool CancelApplied { get; set; }
    [JsonRequired] public bool CleanupApplied { get; set; }
    [JsonRequired] public bool ReturnApplied { get; set; }
    [JsonRequired] public bool HpRestored { get; set; }
    [JsonRequired] public string Code { get; set; } = "";
}
