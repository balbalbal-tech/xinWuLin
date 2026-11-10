using Jianxia2.Client.Business;
using Jianxia2.Shared;
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var sword=new CombatTestItemSnapshot{InstanceId=1,Generation=1,Genre=0,Detail=2,Particular=1,Name="source sword",Quantity=1,MaximumStack=1,RequiredLevel=60,BagCell=0,AllowedEquipmentSlot=2,CanEquip=true};
var potion=new CombatTestItemSnapshot{InstanceId=2,Generation=1,Genre=1,Detail=0,Particular=45,Name="source potion",Quantity=99,MaximumStack=99,BagCell=1,CanUse=true,ManaRestorePercent=60};
var state=new CombatTestState{Enabled=true,CharacterId=1,Generation=1,Level=60,Hp=3000,MaxHp=3000,Mana=69,MaxMana=70,InventoryFreeCells=62,Items=[sword,potion]};
Check(CombatTestItemGate.ValidInventory(state),"two_owned_items_real_bag_capacity");
Check(CombatTestItemGate.ValidInventory(state with{Items=[],InventoryFreeCells=64}),"fresh_empty_bag");
Check(CombatTestItemGate.TryIntent(state,1,1,"equip",1000,out var equip,out _),"server_allowed_equipment");
Check(equip.ItemInstanceId==1&&equip.ItemGeneration==1&&equip.EquipmentSlot==2&&equip.Action=="equip","exact_instance_generation_slot");
Check(equip.OperationId==""&&equip.RequestId==""&&equip.ExpectedActorRevision==0&&equip.CombatEpoch==""&&equip.TargetId==0&&equip.SkillId==0,"helper_does_not_invent_nonce_cas_or_combat_fields");
Check(!CombatTestItemGate.TryIntent(state,1,2,"equip",1000,out _,out _),"stale_item_generation");
Check(!CombatTestItemGate.TryIntent(state,3,1,"equip",1000,out _,out _),"unknown_item");
Check(!CombatTestItemGate.TryIntent(state,1,1,"use-potion",1000,out _,out _),"equipment_cannot_use");
Check(!CombatTestItemGate.TryIntent(state,1,1,"unequip",1000,out _,out _),"bag_item_cannot_unequip");
Check(!CombatTestItemGate.TryIntent(state with{Level=59},1,1,"equip",1000,out _,out _),"required_level");
Check(!CombatTestItemGate.TryIntent(state with{Hp=0},1,1,"equip",1000,out _,out _),"dead_actor_no_equipment");
Check(!CombatTestItemGate.TryIntent(state with{Items=[sword with{CanEquip=false},potion]},1,1,"equip",1000,out _,out _),"explicit_server_equipment_denial");
Check(CombatTestItemGate.TryIntent(state,2,1,"use-potion",1000,out var use,out _),"potion_allowed_with_missing_mana");
Check(use.EquipmentSlot==0&&use.ItemInstanceId==2&&use.ItemGeneration==1,"potion_has_no_equipment_slot");
Check(!CombatTestItemGate.TryIntent(state with{Mana=70},2,1,"use-potion",1000,out _,out _),"full_resources_do_not_use");
Check(!CombatTestItemGate.TryIntent(state with{Hp=0},2,1,"use-potion",1000,out _,out _),"dead_actor_uses_return_instead");
Check(!CombatTestItemGate.TryIntent(state with{Items=[sword,potion with{CanUse=false}]},2,1,"use-potion",1000,out _,out _),"explicit_server_potion_denial");
Check(!CombatTestItemGate.TryIntent(state with{Items=[sword,potion with{CooldownUntilUnixMs=1001}]},2,1,"use-potion",1000,out _,out _),"cooldown_before_deadline");
Check(CombatTestItemGate.TryIntent(state with{Items=[sword,potion with{CooldownUntilUnixMs=1000}]},2,1,"use-potion",1000,out _,out _),"cooldown_exact_boundary");
Check(!CombatTestItemGate.TryIntent(state,2,1,"use-potion",-1,out _,out _),"negative_clock");
var worn=sword with{BagCell=-1,EquipmentSlot=2,CanEquip=false,CanUnequip=true};
var equipped=state with{Items=[worn,potion],InventoryFreeCells=63};
Check(CombatTestItemGate.ValidInventory(equipped),"equipped_item_outside_bag");
Check(CombatTestItemGate.TryIntent(equipped,1,1,"unequip",1000,out var unequip,out _),"server_allowed_unequip");
Check(unequip.EquipmentSlot==2,"unequip_exact_existing_slot");
Check(!CombatTestItemGate.TryIntent(equipped with{Items=[worn with{CanUnequip=false},potion]},1,1,"unequip",1000,out _,out _),"server_unequip_denial");
foreach(var bad in new[]{state with{InventoryFreeCells=63},state with{Items=[sword,sword]},state with{Items=[sword,potion with{BagCell=0}]},
    state with{Items=[sword with{BagCell=-1},potion]},state with{Items=[sword with{EquipmentSlot=2},potion]},
    state with{Items=[sword with{BagCell=64},potion]},equipped with{Items=[worn with{AllowedEquipmentSlot=3},potion]},
    equipped with{Items=[worn,worn with{InstanceId=3}],InventoryFreeCells=64},state with{Enabled=false},state with{PolicyId="ordinary"}})
    Check(!CombatTestItemGate.ValidInventory(bad),"reject_inventory_shape_"+checks);
var full=state with{InventoryFreeCells=0,Items=Enumerable.Range(0,64).Select(i=>potion with{InstanceId=i+2,BagCell=i}).Append(worn).ToArray()};
Check(CombatTestItemGate.ValidInventory(full),"full_bag_with_equipped_item");
Check(!CombatTestItemGate.TryIntent(full,1,1,"unequip",1000,out _,out _),"full_bag_cannot_unequip");
Console.WriteLine("COMBAT_TEST_ITEM_GATE PASS "+checks);
int additional=InventoryBoundaryChecks.Run();
int shapes=EquipmentShapeChecks.Run();
int bagQuantities=BagEquipmentQuantityChecks.Run();
Console.WriteLine("COMBAT_TEST_ITEM_REVIEW PASS "+(checks+additional+shapes+bagQuantities));
