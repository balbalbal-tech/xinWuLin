using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class CombatTestEquipmentBagDropGate
{
    internal static bool TryIntent(CombatTestState? state,long id,int generation,int slot,int target,long now,out CombatTestActionRequest request)
    {
        request=new();
        if(!CombatTestEquipmentBagDrop.Cells(slot,target)||!CombatTestItemGate.ValidInventory(state))return false;
        var item=state!.Items.SingleOrDefault(i=>i.InstanceId==id&&i.Generation==generation);
        if(item is null||item.Genre!=0||item.EquipmentSlot!=slot||item.BagCell!=-1||state.Items.Any(i=>i.BagCell==target)||
            !CombatTestItemGate.TryIntent(state,id,generation,"unequip",now,out var ordinary,out _))return false;
        request=ordinary with{Action=CombatTestEquipmentBagDrop.Action,EquipmentBagDrop=new(){TargetCell=target}};return true;
    }
}
