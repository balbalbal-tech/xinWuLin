using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.CombatTestItems;

internal sealed class StoredCombatTestItems
{
    [JsonRequired] public string CooldownPolicySha256 { get; set; } = NewConsumableCooldownPolicy.Current.Identity;
    [JsonRequired] public string PolicyId { get; set; } = CombatTestItemPolicy.Id;
    [JsonRequired] public string CatalogSha256 { get; set; } = CombatTestItemPins.CatalogSha256;
    [JsonRequired] public int MaximumWeight { get; set; } = CombatTestItemPolicy.MaximumWeight;
    [JsonRequired] public bool DefaultLoadoutApplied { get; set; }
    [JsonRequired] public Dictionary<long,StoredCombatTestItemIssue> Issued { get; set; } = [];
    [JsonRequired] public List<StoredCombatTestItemGrant> Grants { get; set; } = [];
    [JsonRequired] public List<StoredCombatTestItemUse> Uses { get; set; } = [];
    [JsonRequired] public Dictionary<int,long> CooldownUntilUnixMs { get; set; } = [];
}
internal sealed class StoredCombatTestItemIssue
{
    [JsonRequired] public long InstanceId { get; set; }
    [JsonRequired] public string ItemKey { get; set; } = "";
    [JsonRequired] public int TotalGranted { get; set; }
    [JsonRequired] public int TotalConsumed { get; set; }
}
internal sealed record StoredCombatTestItemDelta([property:JsonRequired]long InstanceId,[property:JsonRequired]string ItemKey,[property:JsonRequired]int Quantity);
internal sealed class StoredCombatTestItemGrant
{
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public string Action { get; set; } = "";
    [JsonRequired] public long AcceptedUnixMs { get; set; }
    // Optional on legacy grants; mandatory and pinned for the additive appearance grant.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public string? CatalogSha256 { get; set; }
    [JsonRequired] public List<StoredCombatTestItemDelta> Deltas { get; set; } = [];
}
internal sealed class StoredCombatTestItemUse
{
    [JsonRequired] public string CooldownPolicySha256 { get; set; } = NewConsumableCooldownPolicy.Current.Identity;
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long AcceptedUnixMs { get; set; }
    [JsonRequired] public long InstanceId { get; set; }
    [JsonRequired] public int QuantityBefore { get; set; }
    [JsonRequired] public int HpBefore { get; set; }
    [JsonRequired] public int HpAfter { get; set; }
    [JsonRequired] public int MaxHp { get; set; }
    [JsonRequired] public int ManaBefore { get; set; }
    [JsonRequired] public int ManaAfter { get; set; }
    [JsonRequired] public int MaxMana { get; set; }
}
internal sealed record CombatTestEquipmentStats(int WeaponType,int PhysicalMin,int PhysicalMax,int MagicMin,int MagicMax,int OuterDefense,int InnerDefense);
