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
        string weight=WeightLine(s);
        if(s.InventoryMaximumWeight>0&&s.InventoryWeight>=0&&s.InventoryWeight<=s.InventoryMaximumWeight)
            weight+="\n"+WeightBreakdown(s);
        return $"快照背包：已占 {64-s.InventoryFreeCells}/64 格 · 空余 {s.InventoryFreeCells} 格\n主包 {main}/30 · 扩展1页 {first}/30 · 扩展2页 {last}/4\n"+weight;
    }
    internal static string Compact(CombatTestState? state)
    {
        if(!CombatTestItemGate.ValidInventory(state))return "";
        return $"快照背包：已占 {64-state!.InventoryFreeCells}/64 格 · 空余 {state.InventoryFreeCells} 格\n"+WeightLine(state);
    }
    private static string WeightLine(CombatTestState s)=>
        s.InventoryMaximumWeight<=0||s.InventoryWeight<0||s.InventoryWeight>s.InventoryMaximumWeight
            ?"快照总负重：尚未核验"
            :$"快照总负重（含已装备）：{s.InventoryWeight}/{s.InventoryMaximumWeight} · "+
                (s.InventoryWeight==s.InventoryMaximumWeight?"已达负重上限":$"剩余 {s.InventoryMaximumWeight-s.InventoryWeight}");
    private static string WeightBreakdown(CombatTestState state)
    {
        long bag=0,equipped=0;
        foreach(var item in state.Items)
        {
            if(item.Weight<0)return "负重分布：尚未核验";
            long contribution=(long)item.Weight*item.Quantity;
            // ValidInventory already bounds quantity to a positive int. Each
            // product fits long; the server-total budget prevents sum overflow.
            if(contribution>state.InventoryWeight-bag-equipped)return "负重分布：尚未核验";
            if(item.BagCell>=0)bag+=contribution;else equipped+=contribution;
        }
        if(bag+equipped!=state.InventoryWeight)return "负重分布：尚未核验";
        return $"负重分布：袋内 {bag} · 已装备 {equipped}"+
            (equipped>0?"（卸到背包不减总负重）":"");
    }

}

// One local view's disclosure state; no inventory mutation, deferred work or
// persistence. A retired/covered view cannot toggle through an old callback.
internal sealed class CombatTestInventorySummaryDisclosure
{
    internal bool Expanded {get;private set;}
    internal void Collapse()=>Expanded=false;
    internal bool TryToggle(bool current,bool blocked)
    {
        if(!current||blocked)return false;
        Expanded=!Expanded;return true;
    }
}
