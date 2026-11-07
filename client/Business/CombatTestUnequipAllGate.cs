using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public static class CombatTestUnequipAllGate
{
    public static bool TryIntent(CombatTestState? state,out CombatTestActionRequest request)
    {
        request=new();
        if(!CombatTestItemGate.ValidInventory(state)||state!.Hp<=0)return false;
        int equipped=state.Items.Count(i=>i.EquipmentSlot>0);
        if(!CombatTestUnequipAll.CanFit(equipped,state.InventoryFreeCells))return false;
        request=new(){Action=CombatTestUnequipAll.Action};return true;
    }
}
