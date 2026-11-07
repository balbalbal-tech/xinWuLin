using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// A native bag-to-equipment gesture adapter. The existing equip transaction
// retains all eligibility, occupied-slot replacement and persistence authority.
internal static class CombatTestEquipmentDropGate
{
    internal static bool TryIntent(CombatTestState? state,long id,int generation,int sourceCell,int equipmentSlot,long now,
        out CombatTestActionRequest request)
    {
        request=new();
        if(sourceCell is <0 or >=64||equipmentSlot is <1 or >5||!CombatTestItemGate.ValidInventory(state))return false;
        var item=state!.Items.SingleOrDefault(i=>i.InstanceId==id&&i.Generation==generation);
        if(item is null||item.Genre!=0||item.BagCell!=sourceCell||item.EquipmentSlot!=0||item.AllowedEquipmentSlot!=equipmentSlot)return false;
        return CombatTestItemGate.TryIntent(state,id,generation,"equip",now,out request,out _);
    }
}
