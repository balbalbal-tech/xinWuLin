using Jianxia2.Shared;
using Jianxia2.Client.Business;
using System.Text.Json;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
var empty=new CombatTestState{Enabled=true,CharacterId=1,Generation=1,Hp=100,InventoryFreeCells=64,InventoryMaximumWeight=1000};
string Describe(CombatTestState? state)=>CombatTestInventorySummary.Describe(state);
Check(Describe(null)=="","null_inventory");
Check(Describe(empty with{Enabled=false})=="","disabled_inventory");
Check(Describe(empty with{InventoryFreeCells=63})=="","invalid_slot_count");
Check(Describe(empty).Contains("已占 0/64 格")&&Describe(empty).Contains("0/1000 · 剩余 1000"),"empty_with_verified_capacity");
foreach(var (current,max) in new (long,int)[]{(0,0),(-1,1000),(1001,1000),(0,-1),(long.MaxValue,int.MaxValue)})
{
    var text=Describe(empty with{InventoryWeight=current,InventoryMaximumWeight=max});
    Check(text.Contains("快照总负重：尚未核验")&&!text.Contains("已达负重上限")&&!text.Contains("剩余 "),"invalid_weight_not_invented");
}
foreach(var (current,max) in new (long,int)[]{(0,1),(1,1),(999,1000),(1000,1000),(int.MaxValue-1,int.MaxValue),(int.MaxValue,int.MaxValue)})
{
    var state=empty with{InventoryWeight=current,InventoryMaximumWeight=max};string before=JsonSerializer.Serialize(state),text=Describe(state);
    Check(text.Contains($"{current}/{max}"),"uses_authoritative_weight");
    Check(text.Contains(current==max?"已达负重上限":$"剩余 {max-current}"),"exact_headroom_without_overflow");
    Check(JsonSerializer.Serialize(state)==before,"no_snapshot_mutation");
}
var item=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Name="stack",Genre=1,Quantity=99,MaximumStack=99,Weight=3,BagCell=0};
var worn=item with{InstanceId=2,Name="equipment",Genre=0,Quantity=1,MaximumStack=1,Weight=70,BagCell=-1,EquipmentSlot=2,AllowedEquipmentSlot=2};
var mixed=empty with{Items=[item,worn],InventoryFreeCells=63,InventoryWeight=367};
string summary=Describe(mixed);
Check(summary.Contains("已占 1/64 格")&&summary.Contains("主包 1/30"),"stacks_and_equipment_not_extra_bag_cells");
Check(summary.Contains("367/1000 · 剩余 633")&&summary.Contains("含已装备"),"equipped_weight_not_counted_twice");
Check(Describe(mixed with{InventoryWeight=1000}).Contains("已达负重上限")&&Describe(mixed with{InventoryWeight=1000}).Contains("空余 63 格"),"weight_limit_distinct_from_cell_capacity");
foreach(int cell in new[]{0,29,30,59,60,63})
{
    string text=Describe(empty with{Items=[item with{BagCell=cell}],InventoryFreeCells=63,InventoryWeight=297});
    Check(text.Contains(cell<30?"主包 1/30":cell<60?"扩展1页 1/30":"扩展2页 1/4"),"page_boundaries_unchanged");
}
Check(!summary.Contains("公斤")&&!summary.Contains("kg")&&!summary.Contains("可领取"),"no_invented_units_or_authorization");
Console.WriteLine($"COMBAT_TEST_INVENTORY_WEIGHT_SUMMARY PASS {checks}");
