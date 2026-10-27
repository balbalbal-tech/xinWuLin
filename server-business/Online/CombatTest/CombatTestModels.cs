using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

internal sealed class StoredCombatTestWorld
{
    [JsonRequired] public string PolicyId { get; set; } = CombatTestContract.Policy;
    [JsonRequired] public string WorldId { get; set; } = "";
    [JsonRequired] public long CreatedUnixMs { get; set; }
    // Creation-only identity: never added to an existing world.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? ApproachRulesSha256 { get; set; }
    // Fresh isolated-world identity. A missing legacy field is never auto-filled.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? NavigationGeometryIdentity {get;set;}
    [JsonRequired] public Dictionary<uint, StoredCombatTestPlayer> Players { get; set; } = [];
}
internal sealed class StoredCombatTestPlayer
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public string CatalogSha256 { get; set; } = "";
    [JsonRequired] public Dictionary<int, int> Learned { get; set; } = [];
    [JsonRequired] public StoredCombatTestResources Resources { get; set; } = new();
    [JsonRequired] public List<StoredCombatTestReceipt> Receipts { get; set; } = [];
    public StoredCombatTestGrowth? Growth { get; set; }
    public Jianxia2.BusinessHost.CombatTestItems.StoredCombatTestItems? Items { get; set; }
    public StoredCombatTestCombat? Combat { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CombatTestSourcePrimaryProfile? SourcePrimary { get; set; }
}
internal sealed class StoredCombatTestResources
{
    [JsonRequired] public int Mana { get; set; }
    [JsonRequired] public int MaxMana { get; set; }
    [JsonRequired] public int Stamina { get; set; }
    [JsonRequired] public int MaxStamina { get; set; }
}
internal sealed class StoredCombatTestGrowth
{
    [JsonRequired] public string PolicyId { get; set; } = "new-source-level60-unallocated-potential-v1";
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public int FromLevel { get; set; }
    [JsonRequired] public long PotentialBefore { get; set; }
    [JsonRequired] public long PotentialGain { get; set; }
    [JsonRequired] public string UpLevelSha256 { get; set; } = "";
    [JsonRequired] public string LifeLevelSha256 { get; set; } = "";
    [JsonRequired] public int MaxHpBefore { get; set; }
    [JsonRequired] public int HpGain { get; set; }
}
internal sealed class StoredCombatTestReceipt
{
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public string IntentSha256 { get; set; } = "";
    [JsonRequired] public string Action { get; set; } = "";
    [JsonRequired] public long AcceptedUnixMs { get; set; }
    [JsonRequired] public long ActorRevision { get; set; }
    [JsonRequired] public long PlayerRevision { get; set; }
    [JsonRequired] public long TestRevision { get; set; }
}
internal sealed record CombatTestCaller(uint CharacterId, int Generation, string Account, long PeerId);
internal sealed record CombatTestResult(bool Accepted, bool Saved, string Code, bool WasReplay = false);
