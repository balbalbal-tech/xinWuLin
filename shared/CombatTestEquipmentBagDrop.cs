namespace Jianxia2.Shared;
// NEW wire adapter for original equipment-to-empty-bag-cell dragging.
// Missing target is invalid, never an implicit request for cell zero.
public sealed record CombatTestEquipmentBagDropRequest
{
    public int TargetCell { get; init; } = -1;
}
public static class CombatTestEquipmentBagDrop
{
    public const string Action="unequip-to-bag";
    public static bool Cells(int slot,int target)=>slot is >=1 and <=5&&target is >=0 and <64;
}
