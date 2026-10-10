namespace Jianxia2.Shared;
public sealed record CombatTestItemSnapshot
{
    public long InstanceId { get; init; }
    public int Generation { get; init; }
    public int Genre { get; init; }
    public int Detail { get; init; }
    public int Particular { get; init; }
    public string Name { get; init; } = "";
    public int Quantity { get; init; }
    public int MaximumStack { get; init; }
    public int Weight { get; init; }
    public int RequiredLevel { get; init; }
    public int BagCell { get; init; } = -1;
    public int EquipmentSlot { get; init; }
    public int AllowedEquipmentSlot { get; init; }
    public int WeaponType { get; init; } = -1;
    public bool CanEquip { get; init; }
    public bool CanUnequip { get; init; }
    public bool CanUse { get; init; }
    public string UnavailableCode { get; init; } = "";
    public int HpRestorePercent { get; init; }
    public int ManaRestorePercent { get; init; }
    public long CooldownUntilUnixMs { get; init; }
    public string SourceCatalogSha256 { get; init; } = "";
}
