using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

// Current-source candidate; synthetic snapshots are not Host-origin evidence.
// Compiles the actual ItemGate and FillEmptyGate, never a substitute gate.
internal static class BagEquipmentQuantityChecks
{
    internal static int Run()
    {
        int checks=0;
        void Check(bool value,string label)
        {if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS bag_equipment_quantity_"+label);}
        var equipment=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Name="synthetic equipment",Genre=0,
            Quantity=1,MaximumStack=99,BagCell=0,AllowedEquipmentSlot=2,RequiredLevel=1,CanEquip=true};
        var potion=new CombatTestItemSnapshot{InstanceId=2,Generation=1,Name="synthetic potion",Genre=1,
            Quantity=99,MaximumStack=99,BagCell=1,CanUse=true,HpRestorePercent=50};
        CombatTestState State(params CombatTestItemSnapshot[] items)=>new(){Enabled=true,CharacterId=7,Generation=1,
            Hp=50,MaxHp=100,Level=60,InventoryFreeCells=64-items.Count(i=>i.BagCell>=0),Items=items};
        foreach(int slot in Enumerable.Range(1,5))
        foreach(int cell in Enumerable.Range(0,64))
        foreach(int quantity in new[]{2,int.MaxValue})
        {
            var bad=equipment with{BagCell=cell,AllowedEquipmentSlot=slot,Quantity=quantity,MaximumStack=quantity};
            var state=State(bad,potion with{BagCell=(cell+1)%64});
            string before=JsonSerializer.Serialize(state);
            Check(!CombatTestItemGate.ValidInventory(state),"all_cells_slots_and_stack_sizes_"+checks);
            Check(!CombatTestItemGate.TryIntent(state,1,1,"equip",1000,out var denied,out var reason)&&
                denied is null&&reason=="背包状态尚未同步","no_single_equip_and_requires_new_snapshot_"+checks);
            Check(!CombatTestFillEmptyGate.TryIntent(state,out var bulk)&&bulk.Action!=CombatTestFillEmpty.Action,
                "bulk_does_not_bypass_shape_check_"+checks);
            Check(!CombatTestItemGate.TryIntent(state,2,1,"use-potion",1000,out denied,out reason)&&
                denied is null&&reason=="背包状态尚未同步","unrelated_potion_cannot_use_invalid_snapshot_"+checks);
            Check(JsonSerializer.Serialize(state)==before,"rejection_does_not_mutate_"+checks);
        }
        foreach(int slot in Enumerable.Range(1,5))
        {
            var single=equipment with{AllowedEquipmentSlot=slot};
            var state=State(single);
            Check(CombatTestItemGate.ValidInventory(state),"single_quantity_large_declared_maximum_"+slot);
            Check(CombatTestItemGate.TryIntent(state,1,1,"equip",1000,out var q,out _)&&q.EquipmentSlot==slot,
                "single_equip_unchanged_"+slot);
            Check(CombatTestFillEmptyGate.TryIntent(state,out _),"bulk_single_equipment_unchanged_"+slot);
            Check(!CombatTestFillEmptyGate.TryIntent(State(single with{CanEquip=false}),out _),
                "bulk_server_permission_not_relaxed_"+slot);
            Check(!CombatTestFillEmptyGate.TryIntent(State(single with{RequiredLevel=61}),out _),
                "bulk_required_level_not_relaxed_"+slot);
        }
        foreach(int quantity in new[]{1,2,99})
        {
            var state=State(potion with{Quantity=quantity});
            Check(CombatTestItemGate.ValidInventory(state),"potion_stack_shape_unchanged_"+quantity);
            Check(CombatTestItemGate.TryIntent(state,2,1,"use-potion",1000,out var q,out _)&&q.ItemInstanceId==2,
                "potion_stack_use_unchanged_"+quantity);
            Check(!CombatTestFillEmptyGate.TryIntent(state,out _),"potion_stack_not_equipment_"+quantity);
        }
        Console.WriteLine("BAG_EQUIPMENT_QUANTITY_CANDIDATE PASS "+checks);
        return checks;
    }
}
