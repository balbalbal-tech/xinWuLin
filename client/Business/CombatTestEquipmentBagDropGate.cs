using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class CombatTestEquipmentBagDropGate
{
    // A full bag blocks simple removal, but not an authoritative equip swap.
    // Do not reinterpret any other server unavailability as permission.
    private static bool Source(CombatTestState? state,long id,int generation,int slot,out CombatTestItemSnapshot? item)
    {
        item=null;
        if(!CombatTestItemGate.ValidInventory(state)||state!.Hp<=0||slot is <1 or >5)return false;
        item=state.Items.SingleOrDefault(i=>i.InstanceId==id&&i.Generation==generation);
        return item is{Genre:0,BagCell:-1}&&item.EquipmentSlot==slot&&
            (item.CanUnequip||state.InventoryFreeCells==0&&item.UnavailableCode=="combat_test_item_bag_full");
    }
    internal static bool CanStart(CombatTestState? state,long id,int generation,int slot,long now)
    {
        if(!Source(state,id,generation,slot,out _))return false;
        for(int cell=0;cell<64;cell++)if(TryIntent(state,id,generation,slot,cell,now,out _))return true;
        return false;
    }
    internal static bool TryIntent(CombatTestState? state,long id,int generation,int slot,int target,long now,out CombatTestActionRequest request)
    {
        request=new();
        if(!CombatTestEquipmentBagDrop.Cells(slot,target)||!Source(state,id,generation,slot,out _))return false;
        var occupant=state!.Items.SingleOrDefault(i=>i.BagCell==target);
        if(occupant is not null)
        {
            // Equip the actual target instance using the existing transaction.
            // Its source cell receives the previous worn item atomically; no
            // spare cell, new protocol or alternate ownership rule is introduced.
            return occupant.Genre==0&&occupant.EquipmentSlot==0&&occupant.AllowedEquipmentSlot==slot&&
                CombatTestItemGate.TryIntent(state,occupant.InstanceId,occupant.Generation,"equip",now,out request,out _);
        }
        if(!CombatTestItemGate.TryIntent(state,id,generation,"unequip",now,out var ordinary,out _))return false;
        request=ordinary with{Action=CombatTestEquipmentBagDrop.Action,EquipmentBagDrop=new(){TargetCell=target}};return true;
    }
}
