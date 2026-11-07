namespace Jianxia2.Shared;
// NEW atomic bulk unequip; not an original-game rule.
public static class CombatTestUnequipAll
{
    public const string Action="unequip-all";
    public static bool CanFit(int equipped,int freeCells)=>equipped>0&&freeCells>=equipped;
}
