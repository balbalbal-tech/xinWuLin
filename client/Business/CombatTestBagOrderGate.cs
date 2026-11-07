using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public static class CombatTestBagOrderGate
{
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
