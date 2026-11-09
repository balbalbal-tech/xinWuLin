using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTestItems;

// Pure private-proposal mutation. It never saves, schedules, publishes, selects
// actors or accepts client-supplied item identities, quantities or stat values.
internal sealed class CombatTestItemPolicy
{
    internal const string Id = "new-source-items-isolated-combat-test-v1";
    internal static int MaximumWeight => CombatTestInventoryLimits.Current.MaximumWeight;
    internal static int PotionStock => CombatTestInventoryLimits.Current.PotionStock;
    internal static int MaximumLedgerEntries => CombatTestInventoryLimits.Current.MaximumLedgerEntries;
    internal static int PotionCooldownMs => NewConsumableCooldownPolicy.Current.DurationMilliseconds;
    internal const string CatalogSha256 = CombatTestItemPins.CatalogSha256;
    internal CombatTestItemPolicy(string sourceRoot)
    {
        NewConsumableCooldownPolicy.VerifyDeployment(sourceRoot);
        _ = new CombatTestItemCatalog(sourceRoot);
        _ = new CombatTestAppearanceWeaponCatalog(sourceRoot);
        _ = new CombatTestBasicWeaponCatalog(sourceRoot);
        _ = new ConfiguredCombatTestItemCatalog(sourceRoot);
        _ = new ConfiguredConsumableCatalog(sourceRoot); // Verify separate deployment/source identity before any item mutation.
    }
    // The independent catalogs share source item structure, never a persistence hash or grant group.
    private static IEnumerable<CombatTestItemDefinition> AllDefinitions => CombatTestItemPins.Items.Concat(CombatTestAppearanceWeaponCatalog.Pins).Concat(CombatTestBasicWeaponCatalog.Pins).Concat(ConfiguredEquipmentDirectory.Current.Definitions).Concat(ConfiguredConsumableCatalog.Registry.Definitions);
    private sealed record GrantPlan(IReadOnlyList<CombatTestItemDefinition> Definitions,int TargetQuantity,bool OnceOnly,string? Identity);
    private static GrantPlan Plan(string action)
    {
        if(TryConfiguredConsumable(action,out var consumable))return new(new[]{consumable!},1,true,ConfiguredConsumableCatalog.Registry.Identity);
        if(TryConfiguredSingle(action,out var selected))return new(new[]{selected!},1,true,ConfiguredCombatTestItemCatalog.Registry.Identity);
        if(action==ConfiguredCombatTestItemCatalog.Action)return new(ConfiguredCombatTestItemCatalog.Registry.Definitions,1,true,ConfiguredCombatTestItemCatalog.Registry.Identity);
        if(action==CombatTestBasicWeaponCatalog.Action)return new(CombatTestBasicWeaponCatalog.Pins,1,true,CombatTestBasicWeaponCatalog.CatalogSha256);
        if(action==CombatTestAppearanceWeaponCatalog.Action)return new(CombatTestAppearanceWeaponCatalog.Pins,1,true,CombatTestAppearanceWeaponCatalog.CatalogSha256);
        if(action=="grant-equipment")return new(CombatTestItemPins.Items.Where(d=>!d.IsPotion).ToArray(),1,true,null);
        if(action=="grant-potions")return new(CombatTestItemPins.Items.Where(d=>d.IsPotion).ToArray(),PotionStock,false,null);
        throw new InvalidDataException("combat_test_item_action_unknown");
    }
    private static IEnumerable<CombatTestItemDefinition> GrantDefinitions(string action)=>Plan(action).Definitions;
    private static string? GrantIdentity(string action)=>Plan(action).Identity;
    internal static string ConfiguredConsumableAction(string key)
    {
        var d=ConfiguredConsumableCatalog.Registry.Definitions.Single(x=>x.Key==key);
        return ConfiguredConsumableGrantAction.ForSource(d.Genre,d.Detail,d.Particular);
    }
    internal static bool TryConfiguredConsumable(string? action,out CombatTestItemDefinition? selected)
    {
        selected=null;
        if(!ConfiguredConsumableGrantAction.TryParse(action,out int genre,out int detail,out int particular))return false;
        selected=ConfiguredConsumableCatalog.Registry.Definitions.SingleOrDefault(d=>d.Genre==genre&&d.Detail==detail&&d.Particular==particular);
        return selected is not null;
    }
    internal static string? ConsumableGrantUnavailable(StoredCombatTestItems? items,string action)=>
        items?.Grants.Any(g=>g.Action==action)==true?"combat_test_configured_consumable_already_owned":null;
    internal static string ConfiguredSingleAction(string key)
    {
        var d=ConfiguredCombatTestItemCatalog.Registry.Require(key);
        return ConfiguredEquipmentGrantAction.ForSource(d.Genre,d.Detail,d.Particular);
    }
    internal static bool TryConfiguredSingle(string? action,out CombatTestItemDefinition? selected)
    {
        selected=null;
        if(!ConfiguredEquipmentGrantAction.TryParse(action,out int genre,out int detail,out int particular))return false;
        selected=ConfiguredCombatTestItemCatalog.Registry.Definitions.SingleOrDefault(d=>d.Genre==genre&&d.Detail==detail&&d.Particular==particular);
        return selected is not null;
    }
    internal static bool IsConfiguredGrant(string action)=>action==ConfiguredCombatTestItemCatalog.Action||TryConfiguredSingle(action,out _);
    internal static string? ConfiguredGrantUnavailable(StoredAdventurePlayer player,StoredCombatTestItems? items,string action)
    {
        bool batch=items?.Grants.Any(g=>g.Action==ConfiguredCombatTestItemCatalog.Action)==true;
        if(action==ConfiguredCombatTestItemCatalog.Action)
        {
            if(batch)return "combat_test_configured_equipment_already_owned";
            if(items?.Grants.Any(g=>TryConfiguredSingle(g.Action,out _))==true)return "combat_test_configured_equipment_partial_issuance";
        }
        else if(TryConfiguredSingle(action,out _)&&(batch||items?.Grants.Any(g=>g.Action==action)==true))return "combat_test_configured_item_already_owned";
        return GrantDefinitions(action).Select(d=>ConfiguredEquipmentBodyPolicy.Unavailable(player,d)).FirstOrDefault(code=>code is not null);
    }
    internal static bool IsGrantAction(string action)=>action is "grant-equipment" or "grant-potions" or "grant-appearance-weapons" or ConfiguredCombatTestItemCatalog.Action or CombatTestBasicWeaponCatalog.Action||TryConfiguredSingle(action,out _)||TryConfiguredConsumable(action,out _);
    internal static bool Handles(string action) => IsGrantAction(action)||action is "equip" or "unequip" or "use-potion" or CombatTestBagOrder.Action or CombatTestUnequipAll.Action or CombatTestFillEmpty.Action or CombatTestBagMove.Action or CombatTestEquipmentBagDrop.Action;
    internal static CombatTestItemDefinition? Definition(int genre,int detail,int particular) => AllDefinitions.SingleOrDefault(d=>d.Genre==genre&&d.Detail==detail&&d.Particular==particular);
    private static CombatTestItemDefinition? Definition(StoredAdventureItem item) => Definition(item.Genre,item.Detail,item.Particular);
    internal static CombatTestItemDefinition? Definition(string key) => AllDefinitions.SingleOrDefault(d=>d.Key==key);
    internal static bool DefinitionAdmitted(CombatTestItemDefinition d)=>!ConfiguredEquipmentDirectory.Current.Definitions.Any(x=>x.Key==d.Key)||(ConfiguredEquipmentDirectory.Current.GrantEligible(d.Key)&&ConfiguredEquipmentDirectory.Current.Presentation(d.Key)!="unproven");
    internal static bool Matches(StoredAdventureItem i,CombatTestItemDefinition d) => DefinitionAdmitted(d)&&i.InstanceId>0&&i.Generation==1&&i.Genre==d.Genre&&i.Detail==d.Detail&&i.Particular==d.Particular&&i.Name==d.Name&&i.Weight==d.Weight&&i.RequiredLevel==d.RequiredLevel&&i.EquipmentSlot==d.EquipmentSlot&&i.SourceCatalogSha256==d.SourceSha256&&i.Quantity>=1&&i.Quantity<=d.MaximumStack;
    private static T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value,BusinessStore.Json),BusinessStore.Json)!;
    private static bool ValidOperation(string value) => value is {Length:32} && value.All(char.IsAsciiHexDigit);

    internal string? Apply(OnlineState proposal,uint characterId,string action,long instanceId,int generation,int slot,string operationId,long nowUnixMs,CombatTestBagMoveRequest? move=null,CombatTestEquipmentBagDropRequest? equipmentDrop=null)
    {
        if(action!=CombatTestEquipmentBagDrop.Action&&equipmentDrop is not null)return "combat_test_extraneous_fields";
        if(!Handles(action)) return "combat_test_item_action_unknown";
        if(action!=CombatTestBagMove.Action&&move is not null)return "combat_test_extraneous_fields";
        if(proposal.CombatTestWorld?.Players.TryGetValue(characterId,out var test)!=true || test is null || !proposal.AdventurePlayers.TryGetValue(characterId,out var p) || !proposal.Gameplay.Actors.TryGetValue(characterId,out var a)) return "combat_test_item_owner_required";
        if(!ValidOperation(operationId)||nowUnixMs<0||nowUnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-PotionCooldownMs) return "combat_test_item_request_invalid";
        try { ValidatePlayer(p,test,a.Level); } catch(Exception e) when(e is InvalidDataException or OverflowException) { return "combat_test_item_state_invalid"; }
        if(nowUnixMs<p.CreatedUtc.ToUnixTimeMilliseconds()||test.Receipts.Any(r=>r.AcceptedUnixMs>nowUnixMs))return "combat_test_item_clock_reversed";
        if(p.Hp<=0)return "combat_test_item_actor_dead";
        if(action==CombatTestBasicWeaponCatalog.Action&&a.Level<CombatTestBasicWeaponCatalog.MinimumLevel)return "combat_test_basic_weapon_level60_required";
        if(test.Items?.Grants.Any(x=>x.OperationId==operationId)==true || test.Items?.Uses.Any(x=>x.OperationId==operationId)==true) return "combat_test_item_operation_already_recorded";
        if(IsGrantAction(action)||action==CombatTestBagOrder.Action||action==CombatTestUnequipAll.Action||action==CombatTestFillEmpty.Action ? instanceId!=0||generation!=0||slot!=0 : instanceId<=0||generation<=0) return "combat_test_item_target_invalid";
        if(action=="use-potion"&&slot!=0) return "combat_test_item_target_invalid";
        var inventory=Clone(p.Inventory); var ledger=test.Items is null?new StoredCombatTestItems():Clone(test.Items);
        if(ledger.Grants.Count+ledger.Uses.Count>=MaximumLedgerEntries) return "combat_test_item_history_full";
        int hp=p.Hp,mana=test.Resources.Mana; string? code;
        switch(action)
        {
            case var _ when IsGrantAction(action): code=Grant(inventory,ledger,p,action,operationId,nowUnixMs);break;
            case "equip": code=Equip(inventory,p,a.Level,p.Hp,instanceId,generation,slot);break;
            case "unequip": code=Unequip(inventory,p.Hp,instanceId,generation,slot);break;
            case CombatTestEquipmentBagDrop.Action: code=UnequipToBag(inventory,instanceId,generation,slot,equipmentDrop);break;
            case CombatTestBagOrder.Action: code=SortBag(inventory);break;
            case CombatTestUnequipAll.Action: code=UnequipAll(inventory);break;
            case CombatTestFillEmpty.Action: code=FillEmpty(inventory,p,a.Level,p.Hp);break;
            case CombatTestBagMove.Action: code=MoveBag(inventory,instanceId,generation,slot,move);break;
            default: code=Use(inventory,ledger,instanceId,generation,operationId,nowUnixMs,p.MaxHp,test.Resources.MaxMana,ref hp,ref mana);break;
        }
        if(code is not null) return code;
        // Only successful operations can adopt stack/capacity policy. None of
        // the original character, story or skill authorities is initialized here.
        inventory.Version=2;inventory.MaximumWeight=MaximumWeight;
        p.Inventory=inventory;test.Items=ledger;p.Hp=hp;test.Resources.Mana=mana;
        if(action=="grant-equipment")CompleteDefaultLoadoutIfReady(proposal,characterId);
        return null;
    }

    // Called after grant-equipment, and by the shared level60 proposal after its
    // level assignment. A later level-up only fills empty slots; a user's chosen
    // weapon or armor is never replaced. This is a one-time NEW test convenience.
    internal static void CompleteDefaultLoadoutIfReady(OnlineState proposal,uint characterId)
    {
        if(proposal.CombatTestWorld?.Players.TryGetValue(characterId,out var test)!=true||test?.Items is not{} ledger||ledger.DefaultLoadoutApplied||
            !proposal.AdventurePlayers.TryGetValue(characterId,out var p)||proposal.Gameplay.Actors[characterId].Level<60||p.Hp<=0||!ledger.Grants.Any(g=>g.Action=="grant-equipment"))return;
        foreach(var d in CombatTestItemPins.DefaultLoadout)
        {
            if(p.Inventory.Equipment.ContainsKey(d.EquipmentSlot))continue;
            var item=p.Inventory.Items.Values.SingleOrDefault(i=>Definition(i)?.Key==d.Key);
            if(item is null||!Matches(item,d))throw new InvalidDataException("combat_test_default_loadout_source_missing");
            int cell=p.Inventory.BagSlots.IndexOf(item.InstanceId);if(cell<0)throw new InvalidDataException("combat_test_default_loadout_not_owned");
            p.Inventory.BagSlots[cell]=0;p.Inventory.Equipment.Add(d.EquipmentSlot,item.InstanceId);
        }
        ledger.DefaultLoadoutApplied=true;
    }

    private string? Grant(StoredAdventureInventory i,StoredCombatTestItems t,StoredAdventurePlayer player,string action,string op,long now)
    {
        bool appearance=action==CombatTestAppearanceWeaponCatalog.Action;
        bool configured=IsConfiguredGrant(action);
        var plan=Plan(action);bool onceOnly=plan.OnceOnly;
        if(configured&&ConfiguredGrantUnavailable(player,t,action) is{} denied)return denied;
        if(TryConfiguredConsumable(action,out _)&&ConsumableGrantUnavailable(t,action) is{} consumedGrant)return consumedGrant;
        if(appearance&&t.Grants.Any(g=>g.Action==action))return "combat_test_appearance_weapons_already_owned";
        var definitions=plan.Definitions;
        if(definitions.Any(d=>!DefinitionAdmitted(d)))return "combat_test_configured_definition_not_grantable";
        Dictionary<string,int> missing=[];
        foreach(var d in definitions)
        {
            int owned=i.Items.Values.Where(x=>Definition(x)?.Key==d.Key).Sum(x=>x.Quantity);
            int target=plan.TargetQuantity;if(owned>target)return "combat_test_item_stock_invalid";
            missing.Add(d.Key,target-owned);
        }
        if(missing.Values.All(x=>x==0)) return appearance?"combat_test_appearance_weapons_already_owned":onceOnly?"combat_test_equipment_already_owned":"combat_test_potions_already_stocked";
        if(onceOnly&&missing.Values.Any(x=>x==0))return appearance?"combat_test_appearance_weapons_partial_issuance":"combat_test_equipment_partial_issuance";
        int cells=0;
        foreach(var d in definitions)
        {
            int count=missing[d.Key];
            foreach(var stack in i.Items.Values.Where(x=>Definition(x)?.Key==d.Key&&i.BagSlots.Contains(x.InstanceId))) count=Math.Max(0,count-(d.MaximumStack-stack.Quantity));
            cells=checked(cells+(count+d.MaximumStack-1)/d.MaximumStack);
        }
        if(cells>i.FreeCells)return "combat_test_item_bag_full";
        long addedWeight=definitions.Sum(d=>checked((long)d.Weight*missing[d.Key]));
        if(i.CurrentWeight+addedWeight>MaximumWeight)return "combat_test_item_weight_full";
        if(i.NextInstanceId+cells>(long)int.MaxValue+1||t.Issued.Count+cells>MaximumLedgerEntries)return "combat_test_item_instance_capacity";
        var grant=new StoredCombatTestItemGrant{OperationId=op,Action=action,AcceptedUnixMs=now,CatalogSha256=GrantIdentity(action)};
        foreach(var d in definitions)
        {
            int count=missing[d.Key];
            foreach(var stack in i.Items.Values.Where(x=>Definition(x)?.Key==d.Key&&i.BagSlots.Contains(x.InstanceId)).OrderBy(x=>x.InstanceId).ToArray())
            {
                int add=Math.Min(count,d.MaximumStack-stack.Quantity);if(add==0)continue;
                stack.Quantity=checked(stack.Quantity+add);t.Issued[stack.InstanceId].TotalGranted=checked(t.Issued[stack.InstanceId].TotalGranted+add);
                grant.Deltas.Add(new(stack.InstanceId,d.Key,add));count-=add;
            }
            while(count>0)
            {
                int quantity=Math.Min(count,d.MaximumStack);long id=i.NextInstanceId++;
                i.Items.Add(id,new(){InstanceId=id,Generation=1,Genre=d.Genre,Detail=d.Detail,Particular=d.Particular,Name=d.Name,Quantity=quantity,Weight=d.Weight,RequiredLevel=d.RequiredLevel,EquipmentSlot=d.EquipmentSlot,SourceCatalogSha256=d.SourceSha256});
                i.BagSlots[i.BagSlots.IndexOf(0)]=id;t.Issued.Add(id,new(){InstanceId=id,ItemKey=d.Key,TotalGranted=quantity});
                grant.Deltas.Add(new(id,d.Key,quantity));count-=quantity;
            }
        }
        t.Grants.Add(grant);return null;
    }
    private static string? Equip(StoredAdventureInventory i,StoredAdventurePlayer player,int level,int hp,long id,int generation,int slot)
    {
        if(hp<=0)return "combat_test_item_actor_dead";
        if(!i.Items.TryGetValue(id,out var item)||item.Generation!=generation||!i.BagSlots.Contains(id))return "combat_test_item_not_in_bag";
        var d=Definition(item);if(d is null||d.IsPotion||d.EquipmentSlot!=slot)return "combat_test_item_equipment_slot";
        if(!DefinitionAdmitted(d))return "combat_test_configured_definition_not_grantable";
        if(ConfiguredEquipmentBodyPolicy.Unavailable(player,d) is{} denied)return denied;
        if(level<d.RequiredLevel)return "combat_test_item_level_required";
        int cell=i.BagSlots.IndexOf(id);long old=i.Equipment.GetValueOrDefault(slot);
        i.BagSlots[cell]=old;i.Equipment[slot]=id;return null;
    }
    private static string? Unequip(StoredAdventureInventory i,int hp,long id,int generation,int slot)
    {
        if(hp<=0)return "combat_test_item_actor_dead";
        if(!i.Items.TryGetValue(id,out var item)||item.Generation!=generation||i.Equipment.GetValueOrDefault(slot)!=id)return "combat_test_item_not_equipped";
        int cell=i.BagSlots.IndexOf(0);if(cell<0)return "combat_test_item_bag_full";
        i.Equipment.Remove(slot);i.BagSlots[cell]=id;return null;
    }
    private static string? UnequipToBag(StoredAdventureInventory inventory,long id,int generation,int slot,CombatTestEquipmentBagDropRequest? drop)
    {
        if(drop is null||!CombatTestEquipmentBagDrop.Cells(slot,drop.TargetCell))return "combat_test_equipment_bag_cell_invalid";
        if(!inventory.Items.TryGetValue(id,out var item)||item.Generation!=generation||inventory.Equipment.GetValueOrDefault(slot)!=id)return "combat_test_item_not_equipped";
        if(item.Genre!=0)return "combat_test_equipment_bag_equipment_only";
        if(inventory.BagSlots[drop.TargetCell]!=0)return "combat_test_equipment_bag_target_occupied";
        // Both changes affect only the validated private proposal. The existing
        // service publishes revisions/receipt only after its atomic save succeeds.
        inventory.Equipment.Remove(slot);inventory.BagSlots[drop.TargetCell]=id;return null;
    }
    private static string? MoveBag(StoredAdventureInventory inventory,long id,int generation,int slot,CombatTestBagMoveRequest? move)
    {
        if(slot!=0||move is null||!CombatTestBagMove.Cells(move.SourceCell,move.TargetCell))return "combat_test_bag_move_cell_invalid";
        if(inventory.BagSlots[move.SourceCell]!=id||!inventory.Items.TryGetValue(id,out var item)||item.Generation!=generation)return "combat_test_bag_move_source_changed";
        if(item.Genre!=0)return "combat_test_bag_move_equipment_only";
        long target=inventory.BagSlots[move.TargetCell];
        if(target!=move.TargetInstanceId)return "combat_test_bag_move_target_changed";
        if(target==0?move.TargetGeneration!=0:!inventory.Items.TryGetValue(target,out var other)||other.Generation!=move.TargetGeneration)return "combat_test_bag_move_target_changed";
        // NEW whole-stack swap: source stays equipment; a potion target is never merged or consumed.
        if(target!=0&&inventory.Items[target].Genre is not(0 or 1))return "combat_test_bag_move_target_type_unsupported";
        inventory.BagSlots[move.SourceCell]=target;inventory.BagSlots[move.TargetCell]=id;return null;
    }
    // The existing validated private proposal owns all item records. Only its bag
    // position list changes; quantities, equipment and issuance/use ledgers do not.
    private static string? SortBag(StoredAdventureInventory inventory)
    {
        var cells=CombatTestBagOrder.Cells(inventory.BagSlots.Where(id=>id!=0).Select(id=>
        {var item=inventory.Items[id];return (id,item.Genre,item.Detail,item.Particular);}));
        if(inventory.BagSlots.SequenceEqual(cells))return "combat_test_bag_already_sorted";
        inventory.BagSlots=cells.ToList();return null;
    }
    // NEW atomic bulk unequip: reserve all cells before changing the private proposal.
    private static string? UnequipAll(StoredAdventureInventory inventory)
    {
        var equipped=inventory.Equipment.OrderBy(pair=>pair.Key).ToArray();
        if(equipped.Length==0)return "combat_test_nothing_equipped";
        var free=inventory.BagSlots.Select((id,index)=>(id,index)).Where(cell=>cell.id==0).Select(cell=>cell.index).ToArray();
        if(!CombatTestUnequipAll.CanFit(equipped.Length,free.Length))return "combat_test_item_bag_full";
        for(int index=0;index<equipped.Length;index++)inventory.BagSlots[free[index]]=equipped[index].Value;
        inventory.Equipment.Clear();return null;
    }
    // Plan from authoritative definitions; never replace an occupied slot. The caller
    // adopts this private clone only after every selected ordinary Equip succeeds.
    private static string? FillEmpty(StoredAdventureInventory inventory,StoredAdventurePlayer player,int level,int hp)
    {
        var candidates=inventory.BagSlots.Select((id,cell)=>(id,cell)).Where(x=>x.id!=0).Select(x=>
        {
            var item=inventory.Items[x.id];var d=Definition(item);
            bool eligible=d is not null&&!d.IsPotion&&DefinitionAdmitted(d)&&level>=d.RequiredLevel&&ConfiguredEquipmentBodyPolicy.Unavailable(player,d) is null;
            return (item.InstanceId,x.cell,d?.EquipmentSlot??0,eligible);
        });
        var selected=CombatTestFillEmpty.Select(inventory.Equipment.Keys,candidates);
        if(selected.Count==0)return "combat_test_no_empty_equipment_candidate";
        foreach(long id in selected)
        {
            var item=inventory.Items[id];var d=Definition(item)!;
            if(inventory.Equipment.ContainsKey(d.EquipmentSlot))return "combat_test_item_equipment_slot";
            var code=Equip(inventory,player,level,hp,id,item.Generation,d.EquipmentSlot);if(code is not null)return code;
        }
        return null;
    }
    private static int Restore(int value,int maximum,int percent) => checked((int)Math.Min(maximum,checked((long)value+(long)maximum*percent/100)));
    private static string? Use(StoredAdventureInventory i,StoredCombatTestItems t,long id,int generation,string op,long now,int maxHp,int maxMana,ref int hp,ref int mana)
    {
        if(hp<=0)return "combat_test_item_actor_dead";
        if(!i.Items.TryGetValue(id,out var item)||item.Generation!=generation||!i.BagSlots.Contains(id))return "combat_test_item_not_in_bag";
        var d=Definition(item);if(d is not{IsPotion:true})return "combat_test_item_not_potion";
        if(now<t.CooldownUntilUnixMs.GetValueOrDefault(NewConsumableCooldownPolicy.Current.Group(d)))return "combat_test_potion_cooldown";
        int afterHp=Restore(hp,maxHp,d.HpPercent),afterMana=Restore(mana,maxMana,d.ManaPercent);
        if(afterHp==hp&&afterMana==mana)return "combat_test_potion_resources_full";
        t.Uses.Add(new(){OperationId=op,AcceptedUnixMs=now,InstanceId=id,QuantityBefore=item.Quantity,HpBefore=hp,HpAfter=afterHp,MaxHp=maxHp,ManaBefore=mana,ManaAfter=afterMana,MaxMana=maxMana});
        t.Issued[id].TotalConsumed=checked(t.Issued[id].TotalConsumed+1);item.Quantity--;
        if(item.Quantity==0){i.BagSlots[i.BagSlots.IndexOf(id)]=0;i.Items.Remove(id);}
        t.CooldownUntilUnixMs[NewConsumableCooldownPolicy.Current.Group(d)]=NewConsumableCooldownPolicy.Current.Deadline(now);hp=afterHp;mana=afterMana;return null;
    }

    internal static void Validate(OnlineState state)
    {
        if(state.CombatTestWorld is not{} world)return;
        foreach(var (id,test) in world.Players)
        {
            if(!state.AdventurePlayers.TryGetValue(id,out var p)||!state.Gameplay.Actors.TryGetValue(id,out var a))throw new InvalidDataException("combat_test_item_owner_missing");
            ValidatePlayer(p,test,a.Level);
        }
    }
    internal static void ValidatePlayer(StoredAdventurePlayer p,StoredCombatTestPlayer test,int level)
    {
        var i=p.Inventory;var t=test.Items;
        if(test.Receipts is null)throw new InvalidDataException("combat_test_item_parent_receipts_missing");
        if(i is null||i.Width!=8||i.Height!=8||i.BagSlots is not{Count:64}||i.StorageSlots is not null||i.Items is null||i.Equipment is null||i.Equipment.Count>5||i.NextInstanceId is <1 or >((long)int.MaxValue+1))throw new InvalidDataException("combat_test_item_inventory_shape");
        if(t is null)
        {
            if(i.Items.Count!=0||i.Equipment.Count!=0||i.NextInstanceId!=1||i.BagSlots.Any(x=>x!=0)||i.MaximumWeight!=AdventureInitialPolicy.MaximumWeight||i.Version!=1||test.Receipts.Any(r=>IsGrantAction(r.Action)||r.Action=="use-potion"))throw new InvalidDataException("combat_test_item_unrecorded_inventory");
            return;
        }
        if(t.CooldownPolicySha256!=NewConsumableCooldownPolicy.Current.Identity||t.PolicyId!=Id||t.CatalogSha256!=CatalogSha256||t.MaximumWeight!=MaximumWeight||i.MaximumWeight!=MaximumWeight||i.Version!=2||t.Issued is null||t.Grants is null||t.Uses is null||t.CooldownUntilUnixMs is null||t.Grants.Count+t.Uses.Count>MaximumLedgerEntries||t.Grants.Count==0||t.Issued.Count>MaximumLedgerEntries||t.Issued.Count+1!=i.NextInstanceId)throw new InvalidDataException("combat_test_item_ledger_shape");
        if(t.Issued.Any(x=>x.Value is null)||test.Receipts is null)throw new InvalidDataException("combat_test_item_null_ledger");
        if(!t.Issued.Keys.Order().SequenceEqual(Enumerable.Range(1,t.Issued.Count).Select(x=>(long)x)))throw new InvalidDataException("combat_test_item_issuance_sequence");
        HashSet<long> located=[];
        foreach(long id in i.BagSlots)if(id!=0&&(!i.Items.ContainsKey(id)||!located.Add(id)))throw new InvalidDataException("combat_test_item_bag_ownership");
        foreach(var (slot,id) in i.Equipment)
            if(slot is <1 or >5||!i.Items.TryGetValue(id,out var item)||item.EquipmentSlot!=slot||item.RequiredLevel>level||item.Quantity!=1||!located.Add(id))throw new InvalidDataException("combat_test_item_equipment_ownership");
        if(located.Count!=i.Items.Count||i.CurrentWeight>MaximumWeight)throw new InvalidDataException("combat_test_item_inventory_capacity");
        foreach(var (id,item) in i.Items)
        {
            if(item is null||item.InstanceId!=id||Definition(item) is not{} d||!Matches(item,d)||!t.Issued.TryGetValue(id,out var issue)||issue.ItemKey!=d.Key)throw new InvalidDataException("combat_test_item_source_binding");
            ConfiguredEquipmentBodyPolicy.RequireCompatible(p,d);
        }
        Dictionary<string,StoredCombatTestItemGrant> grants=[];Dictionary<string,StoredCombatTestItemUse> uses=[];
        foreach(var g in t.Grants)if(g is null||!ValidOperation(g.OperationId)||!IsGrantAction(g.Action)||g.AcceptedUnixMs<0||g.Deltas is not{Count:>0 and <=64}||!grants.TryAdd(g.OperationId,g))throw new InvalidDataException("combat_test_item_grant_shape");
        foreach(var u in t.Uses)if(u is null||u.CooldownPolicySha256!=NewConsumableCooldownPolicy.Current.Identity||!ValidOperation(u.OperationId)||u.AcceptedUnixMs<0||u.AcceptedUnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-PotionCooldownMs||grants.ContainsKey(u.OperationId)||!uses.TryAdd(u.OperationId,u))throw new InvalidDataException("combat_test_item_use_shape");
        Dictionary<long,int> quantities=[],granted=[],consumed=[];Dictionary<int,long> cooldowns=[];
        HashSet<string> seen=[];long nextId=1;bool equipmentGranted=false;HashSet<string> equipmentGroups=[];HashSet<string> configuredKeys=[];
        foreach(var receipt in test.Receipts)
        {
            if(grants.TryGetValue(receipt.OperationId,out var g))
            {
                if(receipt.Action!=g.Action||receipt.AcceptedUnixMs!=g.AcceptedUnixMs||!seen.Add(g.OperationId))throw new InvalidDataException("combat_test_item_grant_receipt");
                if(g.Action==CombatTestBasicWeaponCatalog.Action&&level<CombatTestBasicWeaponCatalog.MinimumLevel)throw new InvalidDataException("combat_test_basic_weapon_level_history");
                var plan=Plan(g.Action);bool onceOnly=plan.OnceOnly;
                if(onceOnly&&!equipmentGroups.Add(g.Action))throw new InvalidDataException("combat_test_item_equipment_reissue");
                if(g.CatalogSha256!=GrantIdentity(g.Action))throw new InvalidDataException("combat_test_item_grant_catalog");
                var definitions=GrantDefinitions(g.Action).ToArray();
                var allowedKeys=definitions.Select(d=>d.Key).ToHashSet(StringComparer.Ordinal);
                if(IsConfiguredGrant(g.Action)&&definitions.Any(d=>!configuredKeys.Add(d.Key)))throw new InvalidDataException("combat_test_configured_item_reissue");
                HashSet<long> deltaIds=[];
                foreach(var delta in g.Deltas)
                {
                    if(!t.Issued.TryGetValue(delta.InstanceId,out var issue)||Definition(delta.ItemKey) is not{} d||issue.ItemKey!=delta.ItemKey||!allowedKeys.Contains(d.Key)||delta.Quantity<=0||!deltaIds.Add(delta.InstanceId))throw new InvalidDataException("combat_test_item_grant_delta");
                    if(!quantities.ContainsKey(delta.InstanceId)){if(delta.InstanceId!=nextId++)throw new InvalidDataException("combat_test_item_grant_order");quantities.Add(delta.InstanceId,0);granted.Add(delta.InstanceId,0);consumed.Add(delta.InstanceId,0);}
                    else if(quantities[delta.InstanceId]==0)throw new InvalidDataException("combat_test_item_deleted_instance_reused");
                    quantities[delta.InstanceId]=checked(quantities[delta.InstanceId]+delta.Quantity);granted[delta.InstanceId]=checked(granted[delta.InstanceId]+delta.Quantity);
                    if(quantities[delta.InstanceId]>d.MaximumStack)throw new InvalidDataException("combat_test_item_stack_overflow");
                }
                foreach(var d in definitions)
                    if(quantities.Where(x=>t.Issued[x.Key].ItemKey==d.Key).Sum(x=>x.Value)!=plan.TargetQuantity)throw new InvalidDataException("combat_test_item_grant_stock");
                if(g.Action=="grant-equipment")equipmentGranted=true;
            }
            else if(uses.TryGetValue(receipt.OperationId,out var u))
            {
                if(receipt.Action!="use-potion"||receipt.AcceptedUnixMs!=u.AcceptedUnixMs||!seen.Add(u.OperationId)||!t.Issued.TryGetValue(u.InstanceId,out var issue)||Definition(issue.ItemKey) is not{IsPotion:true} d||!quantities.TryGetValue(u.InstanceId,out int q)||q<=0||q!=u.QuantityBefore)throw new InvalidDataException("combat_test_item_use_receipt");
                if(u.MaxHp is <1 or >1000000||u.HpBefore is <=0||u.HpBefore>u.MaxHp||u.MaxMana is <0 or >1000000||u.ManaBefore<0||u.ManaBefore>u.MaxMana||u.HpAfter!=Restore(u.HpBefore,u.MaxHp,d.HpPercent)||u.ManaAfter!=Restore(u.ManaBefore,u.MaxMana,d.ManaPercent)||(u.HpAfter==u.HpBefore&&u.ManaAfter==u.ManaBefore)||u.AcceptedUnixMs<cooldowns.GetValueOrDefault(NewConsumableCooldownPolicy.Current.Group(d)))throw new InvalidDataException("combat_test_item_use_recovery");
                quantities[u.InstanceId]--;consumed[u.InstanceId]++;cooldowns[NewConsumableCooldownPolicy.Current.Group(d)]=NewConsumableCooldownPolicy.Current.Deadline(u.AcceptedUnixMs);
            }
            else if(IsGrantAction(receipt.Action)||receipt.Action=="use-potion")throw new InvalidDataException("combat_test_item_mutation_receipt_missing");
        }
        if(t.DefaultLoadoutApplied&&(!equipmentGranted||level<60))throw new InvalidDataException("combat_test_default_loadout_receipt");
        if(seen.Count!=grants.Count+uses.Count||nextId!=i.NextInstanceId||cooldowns.Count!=t.CooldownUntilUnixMs.Count||cooldowns.Any(x=>t.CooldownUntilUnixMs.GetValueOrDefault(x.Key)!=x.Value))throw new InvalidDataException("combat_test_item_history_closure");
        foreach(var (id,issue) in t.Issued)
            if(issue is null||issue.InstanceId!=id||!quantities.TryGetValue(id,out int q)||issue.TotalGranted!=granted[id]||issue.TotalConsumed!=consumed[id]||issue.TotalGranted-issue.TotalConsumed!=q||(q==0?i.Items.ContainsKey(id):!i.Items.TryGetValue(id,out var item)||item.Quantity!=q))throw new InvalidDataException("combat_test_item_conservation");
    }

    internal static CombatTestEquipmentStats EquippedStats(StoredAdventurePlayer p)
    {
        CombatTestItemDefinition? weapon=null;int outer=0,inner=0;
        foreach(var (slot,id) in p.Inventory.Equipment)
        {
            if(!p.Inventory.Items.TryGetValue(id,out var i)||Definition(i) is not{} d||!Matches(i,d)||d.EquipmentSlot!=slot)throw new InvalidDataException("combat_test_equipment_stats_binding");
            ConfiguredEquipmentBodyPolicy.RequireCompatible(p,d);
            if(d.IsWeapon)weapon=d;else {outer=checked(outer+d.OuterDefense);inner=checked(inner+d.InnerDefense);}
        }
        return new(weapon?.Detail??-1,weapon?.PhysicalMin??0,weapon?.PhysicalMax??0,weapon?.MagicMin??0,weapon?.MagicMax??0,outer,inner);
    }
    internal static IReadOnlyList<CombatTestItemSnapshot> View(OnlineState state,uint id,long now)
    {
        if(state.CombatTestWorld?.Players.TryGetValue(id,out var t)!=true||t is null||!state.AdventurePlayers.TryGetValue(id,out var p))return [];
        int level=state.Gameplay.Actors[id].Level;
        return p.Inventory.Items.Values.OrderBy(x=>x.InstanceId).Select(i=>
        {
            var d=Definition(i)??throw new InvalidDataException("combat_test_item_view_unknown");
            int equipped=p.Inventory.Equipment.SingleOrDefault(x=>x.Value==i.InstanceId).Key;int cell=p.Inventory.BagSlots.IndexOf(i.InstanceId);
            long cooldown=d.IsPotion?(t.Items?.CooldownUntilUnixMs.GetValueOrDefault(NewConsumableCooldownPolicy.Current.Group(d))??0):0;
            string code=p.Hp<=0?"combat_test_item_actor_dead":d.IsPotion?(cooldown>now?"combat_test_potion_cooldown":Restore(p.Hp,p.MaxHp,d.HpPercent)==p.Hp&&Restore(t.Resources.Mana,t.Resources.MaxMana,d.ManaPercent)==t.Resources.Mana?"combat_test_potion_resources_full":""):equipped>0?(p.Inventory.FreeCells==0?"combat_test_item_bag_full":""):level<d.RequiredLevel?"combat_test_item_level_required":"";
            if(!d.IsPotion&&ConfiguredEquipmentBodyPolicy.Unavailable(p,d) is{} bodyCode)code=bodyCode;
            return new CombatTestItemSnapshot{InstanceId=i.InstanceId,Generation=i.Generation,Genre=i.Genre,Detail=i.Detail,Particular=i.Particular,Name=i.Name,Quantity=i.Quantity,MaximumStack=d.MaximumStack,Weight=i.Weight,RequiredLevel=i.RequiredLevel,BagCell=cell,EquipmentSlot=equipped,AllowedEquipmentSlot=d.EquipmentSlot,WeaponType=d.IsWeapon?d.Detail:-1,CanEquip=!d.IsPotion&&equipped==0&&cell>=0&&code.Length==0,CanUnequip=!d.IsPotion&&equipped>0&&code.Length==0,CanUse=d.IsPotion&&cell>=0&&code.Length==0,UnavailableCode=code,HpRestorePercent=d.HpPercent,ManaRestorePercent=d.ManaPercent,CooldownUntilUnixMs=cooldown,SourceCatalogSha256=d.SourceSha256};
        }).ToArray();
    }
}
