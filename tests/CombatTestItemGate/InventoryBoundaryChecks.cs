using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

// Additional pure presentation/send-gate tests. Items use actual source-catalog
// scalar fields, but owner/location/resource fixtures are explicitly synthetic.
// This does not instantiate a Host, call Grant, or assert a generated inventory.
internal static class InventoryBoundaryChecks
{
    internal static int Run()
    {
        int checks=0;
        void Check(bool value,string label)
        {if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS boundary_"+label);}
        byte[] bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"catalog.json"));
        // 6915b8f2e added NEW default-loadout metadata without changing source item rows.
        // Pin the current complete catalog, matching CombatTestItemPins.CatalogSha256.
        Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()=="63492b902dad38ff09a3b216af76b70b7a5c08e60554e15bdebf2469276f355d","actual_pinned_gs_catalog_bytes");
        using var doc=JsonDocument.Parse(bytes);
        var definitions=doc.RootElement.GetProperty("items").EnumerateArray().ToArray();
        CombatTestItemSnapshot Source(JsonElement d,long id,int cell)
        {
            int N(string key)=>d.GetProperty(key).GetInt32();
            int Optional(string key)=>d.TryGetProperty(key,out var v)?v.GetInt32():0;
            bool weapon=N("genre")==0&&N("detail") is >=0 and <=14;
            return new(){InstanceId=id,Generation=1,Genre=N("genre"),Detail=N("detail"),Particular=N("particular"),
                Name=d.GetProperty("name").GetString()!,Weight=N("weight"),RequiredLevel=N("requiredLevel"),
                MaximumStack=N("maxStack"),Quantity=1,BagCell=cell,AllowedEquipmentSlot=N("equipmentSlot"),
                WeaponType=weapon?N("detail"):-1,HpRestorePercent=Optional("hpPercent"),ManaRestorePercent=Optional("manaPercent"),
                SourceCatalogSha256=d.GetProperty("sourceSha256").GetString()!,CanEquip=N("genre")==0,CanUse=N("genre")==1};
        }
        CombatTestState State(params CombatTestItemSnapshot[] items)=>new(){Enabled=true,CharacterId=7,Generation=2,
            Level=60,Hp=2900,MaxHp=3000,Mana=60,MaxMana=70,InventoryFreeCells=64-items.Count(i=>i.BagCell>=0),Items=items};
        var catalog=definitions.Select((d,index)=>Source(d,index+1,0)).ToArray();
        Check(catalog.Where(i=>i.Genre==0&&i.Detail<15).Select(i=>i.WeaponType).SequenceEqual(Enumerable.Range(0,15)),"all_15_real_weapon_types");
        Check(catalog.Where(i=>i.Genre==0&&i.Detail>=15).Select(i=>i.AllowedEquipmentSlot).Order().SequenceEqual(new[]{1,3,4,5}),"four_real_armor_slots");
        Check(catalog.Count(i=>i.Genre==1)==3,"three_actual_potion_definitions");
        foreach(var item in catalog.Where(i=>i.Genre==0))
        {
            var state=State(item);string key=$"{item.Genre}_{item.Detail}_{item.Particular}";
            Check(CombatTestItemGate.ValidInventory(state),"real_source_equipment_shape_"+key);
            Check(CombatTestItemGate.TryIntent(state,item.InstanceId,1,"equip",1000,out var request,out _),"real_source_equipment_gate_"+key);
            Check(request.ItemInstanceId==item.InstanceId&&request.ItemGeneration==1&&request.EquipmentSlot==item.AllowedEquipmentSlot,
                "real_source_exact_identity_slot_"+key);
            Check(state.Items[0]==item&&state.Items[0].BagCell==0&&request.Generation==0&&request.OperationId==""&&
                request.ExpectedActorRevision==0&&request.ExpectedPlayerRevision==0&&request.ExpectedTestRevision==0,
                "helper_no_local_equipment_or_nonce_cas_"+key);
        }
        foreach(var item in catalog.Where(i=>i.Genre==1))
        {
            string key=item.Particular.ToString();var state=State(item);
            Check(CombatTestItemGate.TryIntent(state,item.InstanceId,1,"use-potion",1000,out var request,out _),"source_potion_eligible_"+key);
            Check(request.EquipmentSlot==0&&request.ItemInstanceId==item.InstanceId,"source_potion_exact_identity_no_slot_"+key);
            Check(!CombatTestItemGate.TryIntent(state with{Hp=3000,Mana=70},item.InstanceId,1,"use-potion",1000,out _,out _),"both_resources_full_"+key);
            Check(CombatTestItemGate.TryIntent(state with{Hp=3000},item.InstanceId,1,"use-potion",1000,out _,out _)==(item.ManaRestorePercent>0),"hp_full_mana_missing_"+key);
            Check(CombatTestItemGate.TryIntent(state with{Mana=70},item.InstanceId,1,"use-potion",1000,out _,out _)==(item.HpRestorePercent>0),"mana_full_hp_missing_"+key);
            Check(!CombatTestItemGate.TryIntent(State(item with{CanUse=false,CooldownUntilUnixMs=999}),item.InstanceId,1,"use-potion",1000,out _,out _),"server_deny_wins_after_local_deadline_"+key);
            Check(!CombatTestItemGate.TryIntent(State(item with{CooldownUntilUnixMs=1001}),item.InstanceId,1,"use-potion",1000,out _,out _),"one_ms_before_deadline_"+key);
            Check(CombatTestItemGate.TryIntent(State(item with{CooldownUntilUnixMs=1000}),item.InstanceId,1,"use-potion",1000,out _,out _),"exact_deadline_"+key);
            Check(CombatTestItemGate.TryIntent(state,item.InstanceId,1,"use-potion",1000,out _,out _)&&state.Items[0].Quantity==1&&state.Hp==2900&&state.Mana==60,"last_dose_not_locally_consumed_"+key);
            Check(!CombatTestItemGate.TryIntent(State(),item.InstanceId,1,"use-potion",1000,out _,out _),"consumed_instance_absent_"+key);
            Check(!CombatTestItemGate.TryIntent(State(item with{Generation=2}),item.InstanceId,1,"use-potion",1000,out _,out _),"replaced_instance_generation_"+key);
        }
        var sword=catalog.Single(i=>i.WeaponType==2);
        var incoming=catalog.Single(i=>i.WeaponType==3) with{InstanceId=100,BagCell=0};
        var worn=sword with{InstanceId=101,BagCell=-1,EquipmentSlot=2,CanEquip=false,CanUnequip=true};
        var potion=catalog.First(i=>i.Genre==1);
        // A synthetic protocol-capacity boundary, not a claim the closed fresh
        // test kit can organically fill 64 cells (its normal total is smaller).
        var full=State(Enumerable.Range(1,63).Select(i=>potion with{InstanceId=i+200,BagCell=i}).Append(incoming).Append(worn).ToArray());
        Check(CombatTestItemGate.ValidInventory(full)&&full.InventoryFreeCells==0,"synthetic_full_bag_shape");
        Check(CombatTestItemGate.TryIntent(full,100,1,"equip",1000,out var swap,out _)&&swap.EquipmentSlot==2,"full_bag_replacement_equip_not_blocked");
        Check(!CombatTestItemGate.TryIntent(full,101,1,"unequip",1000,out _,out _),"same_full_bag_unequip_blocked");
        Check(full.Items.Single(i=>i.InstanceId==100).BagCell==0&&full.Items.Single(i=>i.InstanceId==101).EquipmentSlot==2,"swap_intent_does_not_apply_inventory");
        var oneFree=full with{Items=full.Items.Where(i=>i.BagCell!=63).ToArray(),InventoryFreeCells=1};
        Check(CombatTestItemGate.TryIntent(oneFree,101,1,"unequip",1000,out var remove,out _)&&remove.EquipmentSlot==2,"one_free_cell_unequip_allowed");
        Check(!CombatTestItemGate.TryIntent(oneFree with{Hp=0},101,1,"unequip",1000,out _,out _),"dead_actor_unequip_blocked");
        Check(!CombatTestItemGate.TryIntent(State(incoming),100,1,"Equip",1000,out _,out _),"action_case_not_relaxed");
        Check(!CombatTestItemGate.TryIntent(State(incoming),100,1,"equip",-1,out _,out _),"equipment_negative_clock_blocked");
        Console.WriteLine("COMBAT_TEST_ITEM_BOUNDARIES PASS "+checks);
        return checks;
    }
}
