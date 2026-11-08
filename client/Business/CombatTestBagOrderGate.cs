using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public static class CombatTestBagOrderGate
{
    // Presentation only. The original TryIntent remains the sole local send gate.
    public static string Hint(CombatTestState? state, bool busy)
    {
        const string policy = "NEW：服务端按物品类型和实例编号整理袋格；不合堆、不使用、不改变已装备物品。";
        if (busy) return "当前背包暂不可整理，请等待服务端状态确认。";
        if (!CombatTestItemGate.ValidInventory(state)) return "背包状态尚未同步，暂不可整理。";
        if (state!.Hp <= 0) return "角色已倒下，请先返城恢复再整理背包。";
        var bag = state.Items.Where(i => i.BagCell >= 0).ToArray();
        if (bag.Any(i => i.Genre < 0 || i.Detail < 0 || i.Particular < 0))
            return "物品类型尚未核验，暂不可整理。";
        if (bag.Length == 0) return "背包为空，无需整理。";
        return TryIntent(state, out _) ? policy : "背包已按当前规则排好，无需整理。\n" + policy;
    }

    public static bool TryIntent(CombatTestState? state, out CombatTestActionRequest request)
    {
        request = new();
        if (!CombatTestItemGate.ValidInventory(state) || state!.Hp <= 0) return false;
        var bag = state.Items.Where(i => i.BagCell >= 0).ToArray();
        if (bag.Any(i => i.Genre < 0 || i.Detail < 0 || i.Particular < 0)) return false;
        var ordered = CombatTestBagOrder.Cells(bag.Select(i => (i.InstanceId, i.Genre, i.Detail, i.Particular)));
        if (bag.All(i => ordered[i.BagCell] == i.InstanceId)) return false;
        request = new() { Action = CombatTestBagOrder.Action };
        return true;
    }
}
