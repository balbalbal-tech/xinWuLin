using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

// NEW client fail-closed validation of the Host's existing worn-item shape.
// Synthetic DTOs, not grants, transport responses or restored original rules.
internal static class EquipmentShapeChecks
{
    internal static int Run()
    {
        int checks=0;
        void Check(bool value,string label)
        {if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS equipment_shape_"+label);}
        var bag=new CombatTestItemSnapshot{InstanceId=2,Generation=1,Name="bag weapon",Genre=0,
            Quantity=1,MaximumStack=1,BagCell=0,AllowedEquipmentSlot=2,CanEquip=true};
        var potion=new CombatTestItemSnapshot{InstanceId=3,Generation=1,Name="bag potion",Genre=1,
            Quantity=99,MaximumStack=99,BagCell=1,CanUse=true,HpRestorePercent=50};
        for(int slot=1;slot<=5;slot++)
        {
            var worn=bag with{InstanceId=1,Name="worn equipment",BagCell=-1,EquipmentSlot=slot,
                AllowedEquipmentSlot=slot,CanEquip=false,CanUnequip=true};
            var valid=new CombatTestState{Enabled=true,CharacterId=7,Generation=1,Level=60,
                Hp=50,MaxHp=100,InventoryFreeCells=62,Items=[worn,bag,potion]};
            Check(CombatTestItemGate.ValidInventory(valid),"single_equipment_slot_"+slot);
            Check(CombatTestItemGate.TryIntent(valid,1,1,"unequip",1000,out var request,out _)&&request.EquipmentSlot==slot,
                "single_equipment_can_unequip_"+slot);
            foreach(var malformed in new[]{worn with{Genre=-1},worn with{Genre=1},worn with{Genre=2},
                worn with{Genre=int.MaxValue},worn with{Quantity=2,MaximumStack=2},
                worn with{Quantity=int.MaxValue,MaximumStack=int.MaxValue}})
            {
                var state=valid with{Items=[malformed,bag,potion]};
                string before=JsonSerializer.Serialize(state);
                Check(!CombatTestItemGate.ValidInventory(state),"reject_worn_genre_or_quantity_"+checks);
                foreach(var (id,action) in new[]{(1L,"unequip"),(2L,"equip"),(3L,"use-potion")})
                    Check(!CombatTestItemGate.TryIntent(state,id,1,action,1000,out var denied,out _)&&denied is null,
                        "malformed_snapshot_cannot_issue_"+action+"_"+checks);
                Check(JsonSerializer.Serialize(state)==before,"rejection_preserves_snapshot_"+checks);
            }
        }
        Console.WriteLine("COMBAT_TEST_EQUIPMENT_SHAPES PASS "+checks);
        return checks;
    }
}
