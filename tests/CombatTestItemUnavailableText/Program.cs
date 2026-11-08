using Jianxia2.Shared;
using Jianxia2.Client.Business;
using System.Text.Json;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
var potion=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Genre=1,Name="potion",Quantity=1,MaximumStack=99,BagCell=0,HpRestorePercent=60,UnavailableCode="combat_test_potion_cooldown",CooldownUntilUnixMs=1001};
var state=new CombatTestState{Enabled=true,CharacterId=1,Generation=1,Hp=50,MaxHp=100,Mana=50,MaxMana=100,Level=1,InventoryFreeCells=63,Items=[potion]};
string Refusal(CombatTestItemSnapshot item,long now=0,CombatTestState? basis=null)
{
    var s=(basis??state) with{Items=[item]};string before=JsonSerializer.Serialize(s);
    Check(!CombatTestItemGate.TryIntent(s,item.InstanceId,item.Generation,CombatTestItemGate.Action(item),now,out var request,out var reason),"remains_denied");
    Check(request is null,"no_request_on_denial");Check(JsonSerializer.Serialize(s)==before,"snapshot_unchanged");return reason;
}
foreach(var (deadline,now,seconds) in new (long,long,long)[]{(1,0,1),(999,0,1),(1000,0,1),(1001,0,2),(2000,1000,1),(long.MaxValue,0,9223372036854776),(long.MaxValue,long.MaxValue-1,1)})
    Check(Refusal(potion with{CooldownUntilUnixMs=deadline},now).Contains($"本次核验还需约 {seconds} 秒"),"rounded_up_snapshot_duration");
foreach(long deadline in new long[]{0,999,1000})Check(Refusal(potion with{CooldownUntilUnixMs=deadline},1000).Contains("冷却仍待服务端确认"),"deadline_does_not_override_server_denial");
Check(Refusal(potion,-1)=="物品操作不匹配","negative_clock_not_formatted");
Check(Refusal(potion with{UnavailableCode="new_server_code"})=="new_server_code","unknown_code_exact");
Check(Refusal(potion with{UnavailableCode="combat_test_item_actor_dead"}).Contains("生命状态仍待服务端确认"),"server_dead_snapshot_alive");
Check(Refusal(potion with{UnavailableCode="combat_test_potion_resources_full"},basis:state with{Hp=100}).StartsWith("气血已满"),"hp_full");
Check(Refusal(potion with{UnavailableCode="combat_test_potion_resources_full",HpRestorePercent=0,ManaRestorePercent=60},basis:state with{Mana=100}).StartsWith("内力已满"),"mana_full");
Check(Refusal(potion with{UnavailableCode="combat_test_potion_resources_full",ManaRestorePercent=60},basis:state with{Hp=100,Mana=100}).StartsWith("气血与内力已满"),"both_full");
Check(Refusal(potion with{UnavailableCode="combat_test_potion_resources_full"}).Contains("恢复状态仍待服务端确认"),"stale_full_not_claimed_current");
var equipment=potion with{Genre=0,RequiredLevel=60,AllowedEquipmentSlot=2,UnavailableCode="combat_test_item_level_required"};
Check(Refusal(equipment).Contains("需要等级 60，当前等级 1"),"level_requirement");
Check(Refusal(equipment,basis:state with{Level=60}).Contains("等级条件仍待服务端确认"),"stale_level_rejection_preserved");
Check(Refusal(equipment with{UnavailableCode="combat_test_item_bag_full"}).Contains("空间仍待服务端确认"),"stale_capacity_rejection_preserved");
var worn=equipment with{BagCell=-1,EquipmentSlot=2,UnavailableCode="combat_test_item_bag_full"};
var full=state with{InventoryFreeCells=0,Items=Enumerable.Range(0,64).Select(i=>potion with{InstanceId=10+i,BagCell=i}).Append(worn).ToArray()};
Check(!CombatTestItemGate.TryIntent(full,1,1,"unequip",0,out _,out var fullReason)&&fullReason.Contains("腾出一格"),"full_bag_exact_instruction");
var ready=potion with{CanUse=true,UnavailableCode="",CooldownUntilUnixMs=0};
Check(CombatTestItemGate.TryIntent(state with{Items=[ready]},1,1,"use-potion",0,out var allowed,out var emptyReason)&&allowed.Action=="use-potion"&&emptyReason=="","allowed_path_unchanged");
var aliasRejected=equipment with{UnavailableCode="combat_test_item_alias_body_unsupported"};
string aliasText=Refusal(aliasRejected);
Check(aliasText.Contains("NEW 外观适配")&&aliasText.Contains("尚不支持当前角色")&&aliasText.Contains("不代表原版性别或门派限制"),"alias_refusal_not_invented_original_rule");
Check(Refusal(aliasRejected,basis:state with{Level=60})==aliasText,"passing_level_does_not_bypass_body_refusal");
Check(Refusal(aliasRejected with{Name="unknown configured item",Particular=99999})==aliasText,"does_not_guess_gender_from_item_name");
var aliasWorn=worn with{UnavailableCode=aliasRejected.UnavailableCode};
Check(!CombatTestItemGate.TryIntent(full with{Items=full.Items.Where(i=>i.InstanceId!=1).Append(aliasWorn).ToArray()},1,1,"unequip",0,out var deniedBody,out var bodyReason)&&deniedBody is null&&bodyReason==aliasText,"server_body_reason_keeps_priority_over_local_bag_full");
Check(Refusal(equipment with{UnavailableCode="combat_test_item_alias_body_unsupported_future"})=="combat_test_item_alias_body_unsupported_future","only_exact_known_alias_code_translated");
// A valid location/count envelope must not turn a stack into one worn instance,
// or allow a potion/unknown genre to impersonate equipment through server flags.
void InvalidEquipment(CombatTestItemSnapshot item,string label)
{
    var snapshot=state with{Items=[item],InventoryFreeCells=item.BagCell>=0?63:64};
    string before=JsonSerializer.Serialize(snapshot);
    Check(!CombatTestItemGate.ValidInventory(snapshot),label+"_shape_rejected");
    Check(!CombatTestItemGate.TryIntent(snapshot,item.InstanceId,item.Generation,CombatTestItemGate.Action(item),0,out var request,out var reason),label+"_no_intent");
    Check(request is null&&reason=="背包状态尚未同步",label+"_requires_fresh_snapshot");
    Check(JsonSerializer.Serialize(snapshot)==before,label+"_snapshot_unchanged");
}
var equipReady=equipment with{RequiredLevel=1,Quantity=1,MaximumStack=99,CanEquip=true,UnavailableCode=""};
InvalidEquipment(equipReady with{Quantity=2},"stacked_bag_equipment");
foreach(int slot in Enumerable.Range(1,5))
{
    var wornReady=equipReady with{BagCell=-1,EquipmentSlot=slot,AllowedEquipmentSlot=slot,CanEquip=false,CanUnequip=true};
    InvalidEquipment(wornReady with{Quantity=2},"stacked_worn_equipment_"+slot);
    InvalidEquipment(wornReady with{Genre=1},"worn_potion_"+slot);
    InvalidEquipment(wornReady with{Genre=2},"worn_unknown_genre_"+slot);
    Check(CombatTestItemGate.TryIntent(state with{Items=[wornReady],InventoryFreeCells=64},1,1,"unequip",0,out var q,out _)&&q.EquipmentSlot==slot,"valid_single_equipment_"+slot);
}
foreach(int quantity in new[]{1,2,99})
{
    var stack=ready with{Quantity=quantity};
    Check(CombatTestItemGate.TryIntent(state with{Items=[stack]},1,1,"use-potion",0,out var q,out _)&&q.ItemInstanceId==1,"valid_bag_potion_stack_"+quantity);
}
Check(CombatTestItemGate.TryIntent(state with{Items=[equipReady]},1,1,"equip",0,out var equipIntent,out _)&&equipIntent.EquipmentSlot==2,"valid_bag_equipment_preserved");
Console.WriteLine($"COMBAT_TEST_ITEM_UNAVAILABLE_TEXT PASS {checks}");
