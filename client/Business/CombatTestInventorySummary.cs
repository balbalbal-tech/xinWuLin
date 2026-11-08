using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Read-only accepted inventory snapshot. The server already includes equipped
// items in InventoryWeight; never sum it again or infer kilogram units.
internal static class CombatTestInventorySummary
{
    internal static string Describe(CombatTestState? state)
    {
        if(!CombatTestItemGate.ValidInventory(state))return "";
        var s=state!;
        int main=s.Items.Count(i=>i.BagCell is >=0 and <30),first=s.Items.Count(i=>i.BagCell is >=30 and <60),last=s.Items.Count(i=>i.BagCell is >=60 and <64);
        string weight=s.InventoryMaximumWeight<=0||s.InventoryWeight<0||s.InventoryWeight>s.InventoryMaximumWeight
            ?"快照总负重：尚未核验"
            :$"快照总负重（含已装备）：{s.InventoryWeight}/{s.InventoryMaximumWeight} · "+
                (s.InventoryWeight==s.InventoryMaximumWeight?"已达负重上限":$"剩余 {s.InventoryMaximumWeight-s.InventoryWeight}");
        return $"快照背包：已占 {64-s.InventoryFreeCells}/64 格 · 空余 {s.InventoryFreeCells} 格\n主包 {main}/30 · 扩展1页 {first}/30 · 扩展2页 {last}/4\n"+weight;
    }
}
