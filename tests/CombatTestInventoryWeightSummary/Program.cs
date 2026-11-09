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
Check(summary.Contains("袋内 297 · 已装备 70")&&summary.Contains("卸到背包不减总负重"),"verified_bag_equipment_contributions");
var moved=mixed with{Items=[item,worn with{BagCell=1,EquipmentSlot=0}],InventoryFreeCells=62};
Check(Describe(moved).Contains("367/1000")&&Describe(moved).Contains("袋内 367 · 已装备 0")&&!Describe(moved).Contains("卸到背包不减总负重"),"moving_equipment_to_bag_preserves_total");
foreach(var bad in new[]{mixed with{InventoryWeight=366},mixed with{InventoryWeight=368},mixed with{Items=[item with{Weight=-1},worn]},mixed with{Items=[item with{Weight=int.MaxValue,Quantity=int.MaxValue,MaximumStack=int.MaxValue},worn]}})
    Check(Describe(bad).Contains("负重分布：尚未核验")&&!Describe(bad).Contains("负重分布：袋内"),"inconsistent_or_extreme_contributions_not_invented");
Check(Describe(empty).Contains("袋内 0 · 已装备 0")&&!Describe(empty).Contains("卸到背包不减总负重"),"verified_zero_distribution");
for(int count=0;count<=64;count++)
{
    var bagItems=Enumerable.Range(0,count).Select(i=>item with{InstanceId=i+1,BagCell=i,Weight=i%8,Quantity=i%99+1}).ToArray();
    var equippedItems=Enumerable.Range(1,3).Select(slot=>worn with{InstanceId=100+slot,EquipmentSlot=slot,AllowedEquipmentSlot=slot,Weight=slot*10}).ToArray();
    long bagWeight=bagItems.Sum(i=>(long)i.Weight*i.Quantity),equipmentWeight=equippedItems.Sum(i=>(long)i.Weight*i.Quantity);
    var current=empty with{Items=bagItems.Concat(equippedItems).ToArray(),InventoryFreeCells=64-count,InventoryWeight=bagWeight+equipmentWeight,InventoryMaximumWeight=100000};
    string before=JsonSerializer.Serialize(current),text=Describe(current);
    Check(text.Contains($"袋内 {bagWeight} · 已装备 {equipmentWeight}"),"all_capacity_distribution_"+count);
    Check(text.Contains($"{bagWeight+equipmentWeight}/100000")&&JsonSerializer.Serialize(current)==before,"server_total_and_snapshot_unchanged_"+count);
}
string compact=CombatTestInventorySummary.Compact(mixed);
Check(compact.Contains("已占 1/64 格")&&compact.Contains("367/1000")&&!compact.Contains("扩展1页")&&!compact.Contains("负重分布"),"compact_retains_totals_without_details");
Check(CombatTestInventorySummary.Compact(null)==""&&CombatTestInventorySummary.Compact(empty with{InventoryFreeCells=63})=="","compact_invalid_hidden");
Check(CombatTestInventorySummary.Compact(empty with{InventoryMaximumWeight=0}).Contains("尚未核验"),"compact_unknown_weight");
var disclosure=new CombatTestInventorySummaryDisclosure();
Check(!disclosure.Expanded,"new_panel_starts_compact");
Check(!disclosure.TryToggle(false,false)&&!disclosure.Expanded,"retired_callback_cannot_expand");
Check(!disclosure.TryToggle(true,true)&&!disclosure.Expanded,"covered_panel_cannot_expand");
Check(disclosure.TryToggle(true,false)&&disclosure.Expanded,"live_click_expands");
Check(!disclosure.TryToggle(false,false)&&disclosure.Expanded,"retired_callback_cannot_collapse");
Check(!disclosure.TryToggle(true,true)&&disclosure.Expanded,"covered_panel_preserves_disclosure");
Check(disclosure.TryToggle(true,false)&&!disclosure.Expanded,"second_live_click_collapses");
for(int i=0;i<100;i++)Check(disclosure.TryToggle(true,false)&&disclosure.Expanded==(i%2==0),"repeated_toggle_"+i);
Check(!new CombatTestInventorySummaryDisclosure().Expanded,"reopened_panel_does_not_inherit_old_state");
Check(disclosure.TryToggle(true,false)&&disclosure.Expanded,"expand_before_viewport_fallback");
disclosure.Collapse();Check(!disclosure.Expanded,"overflow_fallback_compacts");
disclosure.Collapse();Check(!disclosure.Expanded,"repeated_compact_is_stable");
Check(disclosure.TryToggle(true,false)&&disclosure.Expanded,"can_expand_again_after_resize");
Console.WriteLine($"COMBAT_TEST_INVENTORY_WEIGHT_SUMMARY PASS {checks}");
