using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var equipment=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Name="synthetic equipment",Genre=0,
    Quantity=1,MaximumStack=1,BagCell=0,AllowedEquipmentSlot=2,RequiredLevel=60,CanEquip=true};
CombatTestState State(params CombatTestItemSnapshot[] items)=>new(){Enabled=true,CharacterId=7,Generation=1,
    Hp=100,MaxHp=100,Level=60,InventoryFreeCells=64-items.Count(i=>i.BagCell>=0),Items=items};
Check(!CombatTestFillEmptyGate.TryIntent(null,out _),"null_rejected");
Check(!CombatTestFillEmptyGate.TryIntent(State(),out _),"empty_bag_has_no_candidate");
foreach(int slot in Enumerable.Range(1,5))
{
    var item=equipment with{AllowedEquipmentSlot=slot};
    var state=State(item);
    string before=JsonSerializer.Serialize(state);
    Check(CombatTestFillEmptyGate.TryIntent(state,out var request)&&request.Action==CombatTestFillEmpty.Action,
        "valid_empty_slot_"+slot);
    Check(request.ItemInstanceId==0&&request.ItemGeneration==0&&request.EquipmentSlot==0&&
        request.OperationId==""&&request.RequestId==""&&request.ExpectedActorRevision==0,
        "request_leaves_authoritative_plan_and_fences_to_caller_"+slot);
    Check(JsonSerializer.Serialize(state)==before,"success_does_not_equip_locally_"+slot);
    foreach(var bad in new[]{state with{Level=59},state with{Hp=0},state with{Enabled=false},
        State(item with{CanEquip=false}),State(item with{Genre=1}),State(item with{Genre=-1}),
        State(item with{Genre=2}),State(item with{AllowedEquipmentSlot=0})})
    {
        string original=JsonSerializer.Serialize(bad);
        Check(!CombatTestFillEmptyGate.TryIntent(bad,out var denied)&&denied.Action!=CombatTestFillEmpty.Action,
            "invalid_candidate_never_enables_bulk_"+checks);
        Check(JsonSerializer.Serialize(bad)==original,"denial_does_not_mutate_"+checks);
    }
    var worn=item with{InstanceId=2,BagCell=-1,EquipmentSlot=slot,CanEquip=false,CanUnequip=true};
    Check(!CombatTestFillEmptyGate.TryIntent(State(item,worn),out _),"occupied_slot_is_not_replaced_"+slot);
    var tooHigh=item with{RequiredLevel=61};
    var later=item with{InstanceId=3,BagCell=1};
    Check(CombatTestFillEmptyGate.TryIntent(State(tooHigh,later),out _),"later_eligible_item_still_enables_"+slot);
    var wrongGenre=item with{Genre=1};
    Check(CombatTestFillEmptyGate.TryIntent(State(wrongGenre,later),out _),"unsupported_earlier_item_does_not_mask_later_"+slot);
    Check(!CombatTestFillEmptyGate.TryIntent(State(item,worn with{Quantity=2,MaximumStack=2}),out _),
        "malformed_worn_snapshot_rejected_"+slot);
}
var allWorn=Enumerable.Range(1,5).Select(slot=>equipment with{InstanceId=10+slot,BagCell=-1,
    EquipmentSlot=slot,AllowedEquipmentSlot=slot,CanEquip=false,CanUnequip=true}).ToArray();
Check(!CombatTestFillEmptyGate.TryIntent(State(allWorn.Append(equipment).ToArray()),out _),"all_five_slots_occupied");
Check(CombatTestFillEmptyGate.TryIntent(State(allWorn.Where(i=>i.EquipmentSlot!=2).Append(equipment).ToArray()),out _),
    "one_of_five_slots_empty");
Check(CombatTestFillEmptyGate.TryIntent(State(equipment) with{Level=int.MaxValue},out _),"high_level_no_overflow");
Check(!CombatTestFillEmptyGate.TryIntent(State(equipment with{RequiredLevel=int.MaxValue}) with{Level=int.MaxValue-1},out _),
    "one_below_maximum_requirement");
Console.WriteLine("COMBAT_TEST_FILL_EMPTY_GATE PASS "+checks);
