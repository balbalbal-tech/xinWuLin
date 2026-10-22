using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using GsFoundation.EquipmentAttackSource;
using SourceAttack=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
namespace Jianxia2.BusinessHost;

// NEW fresh-demo initial grant. This receipt is not an original quest/NPC grant
// and does not convert an old six-item preview into an authoritative instance.
internal sealed record StoredTumoWeaponGrant
{
    [JsonRequired] public string Kind{get;init;}="";
    [JsonRequired] public long AcceptedMs{get;init;}
    [JsonRequired] public long PlayerRevision{get;init;}
    [JsonRequired] public long ActorRevision{get;init;}
}
internal sealed record StoredTumoWeaponInstance
{
    [JsonRequired] public uint Type{get;init;}
    [JsonRequired] public uint Guid{get;init;}
    [JsonRequired] public uint Serial{get;init;}
    [JsonRequired] public long SourceInstanceId{get;init;}
    [JsonRequired] public int SourceGeneration{get;init;}
    [JsonRequired] public uint ItemSeed{get;init;}
    [JsonRequired] public uint CreationTime{get;init;}
    [JsonRequired] public ushort MaximumDurability{get;init;}
    [JsonRequired] public ushort CurrentDurability{get;init;}
    [JsonRequired] public int PhysicalPacked{get;init;}
    [JsonRequired] public int MagicPacked{get;init;}
    [JsonRequired] public int Series{get;init;}
    [JsonRequired] public string SourceSha256{get;init;}="";
    [JsonRequired] public string RebuildSha256{get;init;}="";
    [JsonRequired] public StoredTumoWeaponGrant Grant{get;init;}=null!;
}
internal sealed partial record StoredTumoWeaponOwner
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string Policy{get;init;}="";
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}
    [JsonRequired] public StoredTumoWeaponInstance Item{get;init;}=null!;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredTumoWeaponInstance? Glove{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredTumoWeaponInstance? Staff{get;init;}
}
internal static class MobileTumoEquipmentPolicy
{
    internal static WeaponTemplate Template=>MobileWeaponSourceTemplates.Require(MobileTumoWeaponCatalog.Type,MobileTumoWeaponCatalog.SourceSha256).Fields;
    internal static WeaponTemplate GloveTemplate=>MobileWeaponInstancePolicy.Resolve(MobileLuohanWeaponCatalog.Type).Fields;
    // Exact original weapon.txt line140: GS(0,8,86), durability70, physical13..27, magic22..44.
    internal static WeaponTemplate StaffTemplate=>MobileWeaponSourceTemplates.Require(MobileFuhuWeaponCatalog.Type,MobileTumoWeaponCatalog.SourceSha256).Fields;
    private readonly record struct ItemDefinition(uint Type,uint Wire,int Index,int Detail,int Particular,int Weight,string Name,string Grant,WeaponTemplate Template,int RequiredLevel=1);
    private static ItemDefinition Definition(uint id,int index)=>index switch
    {
        1=>SourceDefinition(MobileTumoWeaponCatalog.Type,MobileTumoWeaponCatalog.WireGuid(id),1,MobileTumoWeaponCatalog.InitialGrant),
        2=>SourceDefinition(MobileLuohanWeaponCatalog.Type,MobileLuohanWeaponCatalog.WireGuid(id),2,MobileLuohanWeaponCatalog.InitialGrant),
        3=>SourceDefinition(MobileFuhuWeaponCatalog.Type,MobileFuhuWeaponCatalog.WireGuid(id),3,MobileFuhuWeaponCatalog.InitialGrant),
        8 or 9=>RootExtraDefinition(id,index),
        _=>throw new InvalidDataException("mobile_tumo_weapon_unproven_instance")
    };
    private static ItemDefinition SourceDefinition(uint type,uint wire,int index,string grant)
    {
        var d=MobileWeaponSourceTemplates.Require(type,MobileTumoWeaponCatalog.SourceSha256).Ordinary;
        return new(type,wire,index,d.Detail,d.Particular,d.Weight,d.Name,grant,d.Template,d.RequiredLevel);
    }
    private static ItemDefinition RootExtraDefinition(uint id,int index)
    {
        var d=MobileRootWeaponExtensionPolicy.Definition(index);
        return new(d.Type,d.WireGuid(id),d.SourceInstanceId,d.Detail,d.Particular,d.Weight,d.Name,MobileRootWeaponExtensionPolicy.InitialGrant,d.Template);
    }
    internal static StoredTumoWeaponOwner? Find(OnlineState state,uint id)=>state.MobileTumoWeapons?.GetValueOrDefault(id);
    private static bool Dual(OnlineState state)=>MobileBladeRootCombatPolicy.WorldEnabled(state);
    internal static IEnumerable<StoredTumoWeaponInstance> Instances(StoredTumoWeaponOwner owner)
    {yield return owner.Item;if(owner.Glove is{} glove)yield return glove;if(owner.Staff is{} staff)yield return staff;foreach(var item in MobileRootWeaponExtensionPolicy.Instances(owner))yield return item;foreach(var item in ConfiguredWeaponPolicy.Instances(owner))yield return item;}
    internal static IReadOnlyList<StoredTumoWeaponInstance> LegacyInstances(OnlineState state,uint id)
    {
        ValidatePlayer(state,id);var owner=Find(state,id)!;
        var proved=ConfiguredWeaponPolicy.Instances(owner).ToHashSet();
        return Array.AsReadOnly(Instances(owner).Where(i=>!proved.Contains(i)).ToArray());
    }
    internal static StoredTumoWeaponInstance Instance(OnlineState state,uint id,uint type)=>
        Instances(Find(state,id)??throw new InvalidDataException("mobile_tumo_weapon_owner")).SingleOrDefault(x=>x.Type==type)
        ??throw new InvalidDataException("mobile_tumo_weapon_type");
    internal static IEnumerable<MobileWeaponWireIdentity> WireIdentities(OnlineState state)
    {
        if(state.MobileTumoWeapons is not{} owners)yield break;
        foreach(var owner in owners.Values)
        {
            if(owner?.Item is null)throw new InvalidDataException("mobile_tumo_weapon_owner");
            foreach(var item in Instances(owner))yield return new(item.Guid,item.Serial);
        }
    }
    internal static void Validate(OnlineState state)
    {
        if(state.MobileTumoWeapons is null)
        {if(MobileTumoDemoPolicy.WorldEnabled(state))throw new InvalidDataException("mobile_tumo_weapon_ledger_required");return;}
        if(!MobileTumoDemoPolicy.WorldEnabled(state)||state.MobileTumoWeapons.Count!=state.Characters.Count||
            state.NextCharacterId is 0 or >MobileTumoWeaponCatalog.CharacterLimitExclusive)
            throw new InvalidDataException("mobile_tumo_weapon_world_owner");
        MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(state),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(state));
        foreach(var id in state.Characters.Keys)ValidatePlayer(state,id);
    }
    internal static void ValidatePlayer(OnlineState state,uint id)
    {
        bool dual=Dual(state);
        if(!MobileTumoDemoPolicy.WorldEnabled(state)||!state.AdventurePlayers.TryGetValue(id,out var player)||
           !state.Gameplay.Actors.TryGetValue(id,out var actor)||Find(state,id) is not{} owner||
           (dual?!ConfiguredWeaponPolicy.SupportedOwner(owner):owner.Version!=MobileTumoWeaponCatalog.StorageVersion)||
           owner.Policy!=(dual?MobileFuhuWeaponCatalog.Policy:MobileTumoWeaponCatalog.Policy)||
           owner.Character!=id||owner.Generation!=player.CharacterGeneration||
           id is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive||owner.Revision is <1 or >1_000_000_000||owner.Item is null||
           dual!=(owner.Glove is not null)||dual!=(owner.Staff is not null))throw new InvalidDataException("mobile_tumo_weapon_owner_or_version");
        var inventory=player.Inventory;
        bool rootMedicine=dual&&MobileRootMedicinePolicy.HasMedicine(state,id);
        if(dual)
        {
            MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(owner,inventory,rootMedicine,MobileRootMedicinePolicy.Items(state,id).Select(i=>i.SourceInstanceId),MobileRootMedicinePolicy.ConfiguredGrant(state,id));
            MobileRootWeaponExtensionPolicy.ValidateExtension(owner,inventory,player.CharacterGeneration,player.CreatedUtc.ToUnixTimeMilliseconds(),player.Revision,actor.Revision);
        }
        else if(owner.RootWeaponExtension is not null||inventory is null||inventory.Version!=1||inventory.NextInstanceId!=2||inventory.Items is null||inventory.Items.Count!=1||
            inventory.StorageSlots is not null||inventory.Equipment is null||inventory.Equipment.Count>1||inventory.Equipment.Keys.Any(x=>x!=2)||inventory.Equipment.Values.Any(x=>x!=1))
            throw new InvalidDataException("mobile_tumo_weapon_inventory_membership");
        ValidateItem(owner.Item,1);
        if(owner.Glove is{} glove)ValidateItem(glove,2);
        if(owner.Staff is{} staff)ValidateItem(staff,3);
        ConfiguredWeaponPolicy.Validate(state,id);
        MobileRootMedicinePolicy.ValidateInventory(state,id);
        AdventureCreationService.ValidateInventory(inventory,actor.Level,allowRootMedicine:rootMedicine);
        void ValidateItem(StoredTumoWeaponInstance item,int index)
        {
            var d=Definition(id,index);
            uint type=d.Type,wire=d.Wire;int instance=d.Index,detail=d.Detail,particular=d.Particular,weight=d.Weight;
            string name=d.Name;
            var grant=item.Grant;
            if(item.Type!=type||item.Guid!=wire||item.Serial!=wire||item.SourceInstanceId!=instance||item.SourceGeneration!=1||
               item.SourceSha256!=MobileTumoWeaponCatalog.SourceSha256||item.RebuildSha256!=MobileWeaponInstancePolicy.RebuildSha256||
               grant is null||grant.Kind!=d.Grant||
               grant.AcceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||grant.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
               grant.PlayerRevision<1||grant.PlayerRevision>=player.Revision||grant.ActorRevision<1||grant.ActorRevision>actor.Revision||
               item.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(grant.AcceptedMs))
                throw new InvalidDataException("mobile_tumo_weapon_identity_or_receipt");
            var rebuilt=SourceAttack.RebuildOrdinaryWeapon(d.Template,item.ItemSeed,item.CreationTime);
            if(item.MaximumDurability!=rebuilt.MaximumDurability||item.CurrentDurability!=item.MaximumDurability||
               item.PhysicalPacked!=rebuilt.PhysicalPacked||item.MagicPacked!=rebuilt.MagicPacked||item.Series!=rebuilt.Series||
               !inventory.Items.TryGetValue(instance,out var source)||source.InstanceId!=instance||source.Generation!=1||
               source.Genre!=0||source.Detail!=detail||source.Particular!=particular||source.Name!=name||source.Quantity!=1||
               source.Weight!=weight||source.RequiredLevel!=d.RequiredLevel||source.EquipmentSlot!=2||source.SourceCatalogSha256!=MobileTumoWeaponCatalog.SourceSha256)
                throw new InvalidDataException("mobile_tumo_weapon_source_instance");
        }
    }
    internal static void InitializeFresh(OnlineState next,uint id,int generation,long acceptedMs,MobileWeaponInstanceInputs inputs)
    {
        if(!MobileTumoDemoPolicy.WorldEnabled(next)||id is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive||
           !next.AdventurePlayers.TryGetValue(id,out var player)||player.CharacterGeneration!=generation||
           !next.Gameplay.Actors.TryGetValue(id,out var actor)||Find(next,id) is not null||
           acceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||inputs.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(acceptedMs))
            throw new InvalidOperationException("mobile_tumo_weapon_fresh_owner_required");
        var inventory=player.Inventory;AdventureCreationService.ValidateInventory(inventory,actor.Level);
        if(inventory.Version!=1||inventory.NextInstanceId!=1||inventory.Items.Count!=0||inventory.Equipment.Count!=0||
           inventory.StorageSlots is not null||inventory.BagSlots.Any(x=>x!=0))throw new InvalidOperationException("mobile_tumo_weapon_empty_inventory_required");
        bool dual=Dual(next);
        uint[] wires=dual?[MobileTumoWeaponCatalog.WireGuid(id),MobileLuohanWeaponCatalog.WireGuid(id),MobileFuhuWeaponCatalog.WireGuid(id)]:[MobileTumoWeaponCatalog.WireGuid(id)];
        if(MobileWeaponSupplyPolicy.AllIdentifiers(next).Any(x=>wires.Contains(x.Guid)||wires.Contains(x.Serial)))
            throw new InvalidOperationException("mobile_tumo_weapon_wire_collision");
        var blade=Create(1,inputs);
        // Separate persisted source construction input. Never copy a preview,
        // reuse the blade identity or derive a live combat sampling seed.
        var glove=dual?Create(2,MobileWeaponInstancePolicy.NewInputs(acceptedMs)):null;
        var staff=dual?Create(3,MobileWeaponInstancePolicy.NewInputs(acceptedMs)):null;
        next.MobileTumoWeapons??=[];
        next.MobileTumoWeapons.Add(id,new(){Version=dual?MobileFuhuWeaponCatalog.StorageVersion:MobileTumoWeaponCatalog.StorageVersion,
            Policy=dual?MobileFuhuWeaponCatalog.Policy:MobileTumoWeaponCatalog.Policy,Character=id,Generation=generation,Revision=1,Item=blade,Glove=glove,Staff=staff});
        inventory.NextInstanceId=dual?4:2;player.Revision=checked(player.Revision+1);ValidatePlayer(next,id);
        StoredTumoWeaponInstance Create(int index,MobileWeaponInstanceInputs sourceInputs)
        {
            var d=Definition(id,index);uint wire=wires[index-1];
            var built=SourceAttack.RebuildOrdinaryWeapon(d.Template,sourceInputs.Seed,sourceInputs.CreationTime);
            var item=new StoredTumoWeaponInstance{Type=d.Type,
                Guid=wire,Serial=wire,SourceInstanceId=index,SourceGeneration=1,ItemSeed=sourceInputs.Seed,CreationTime=sourceInputs.CreationTime,
                MaximumDurability=built.MaximumDurability,CurrentDurability=built.MaximumDurability,PhysicalPacked=built.PhysicalPacked,
                MagicPacked=built.MagicPacked,Series=built.Series,SourceSha256=MobileTumoWeaponCatalog.SourceSha256,RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,
                Grant=new(){Kind=d.Grant,AcceptedMs=acceptedMs,PlayerRevision=player.Revision,ActorRevision=actor.Revision}};
            inventory.Items.Add(index,new(){InstanceId=index,Generation=1,Genre=0,Detail=d.Detail,Particular=d.Particular,
                Name=d.Name,Quantity=1,Weight=d.Weight,RequiredLevel=d.RequiredLevel,EquipmentSlot=2,SourceCatalogSha256=MobileTumoWeaponCatalog.SourceSha256});
            inventory.BagSlots[index-1]=index;return item;
        }
    }
    private static int Location(StoredAdventureInventory inventory,long instance)=>inventory.Equipment.GetValueOrDefault(2)==instance?-1:inventory.BagSlots.IndexOf(instance);
    internal static ItemProp Prop(uint id,StoredTumoWeaponInstance item)=>new()
    {Guid=item.Guid,SerialNumber=item.Serial,TypeId=item.Type,Count=1,Owner=id,Creator=id,Status=0};
    internal static List<ItemInSlot> Bag(OnlineState state,uint id)
    {
        ValidatePlayer(state,id);var inventory=state.AdventurePlayers[id].Inventory;
        return Instances(Find(state,id)!).Select(item=>(Item:item,Slot:Location(inventory,item.SourceInstanceId)))
            .Where(x=>x.Slot>=0).Select(x=>new ItemInSlot{Slot=(uint)x.Slot,Item=Prop(id,x.Item)}).ToList();
    }
    internal static List<ItemInSlot> Equipped(OnlineState state,uint id)
    {
        ValidatePlayer(state,id);var inventory=state.AdventurePlayers[id].Inventory;
        return Instances(Find(state,id)!).Where(item=>Location(inventory,item.SourceInstanceId)==-1)
            .Select(item=>new ItemInSlot{Slot=10,Item=Prop(id,item)}).ToList();
    }
    internal static ItemProp? CurrentWeapon(OnlineState state,uint id)=>Equipped(state,id).SingleOrDefault()?.Item;
    internal static MobileTumoWeaponState View(OnlineState state,uint id)
    {
        ValidatePlayer(state,id);var owner=Find(state,id)!;var inventory=state.AdventurePlayers[id].Inventory;
        var item=Instances(owner).SingleOrDefault(x=>Location(inventory,x.SourceInstanceId)==-1)??owner.Item;
        int slot=Location(inventory,item.SourceInstanceId);
        return new(){Known=true,Approved=slot==-1,WireGuid=item.Guid,Serial=item.Serial,Type=item.Type,SourceInstanceId=item.SourceInstanceId,
            SourceGeneration=item.SourceGeneration,BagSlot=slot,InventoryRevision=owner.Revision};
    }
    internal static (uint Equipment,uint Bag) StageSwap(OnlineState next,uint id,uint sourceSlot,uint targetSlot,bool equip)
    {
        ValidatePlayer(next,id);
        if(next.MobileTumoCasts?.GetValueOrDefault(id)?.Casts.LastOrDefault() is{Status:"pending",ConfiguredAttack:not null})throw new InvalidOperationException("configured_combat_pending_equip_forbidden");
        var owner=Find(next,id)!;var player=next.AdventurePlayers[id];var inventory=player.Inventory;uint bag;
        if(equip)
        {
            if(sourceSlot>=64||inventory.BagSlots[(int)sourceSlot] is not >0||targetSlot!=uint.MaxValue&&targetSlot!=11)
                throw new InvalidDataException("mobile_tumo_weapon_source_or_target");
            long incoming=inventory.BagSlots[(int)sourceSlot],previous=inventory.Equipment.GetValueOrDefault(2);
            if(!Instances(owner).Any(x=>x.SourceInstanceId==incoming)||!Dual(next)&&previous!=0)
                throw new InvalidDataException("mobile_tumo_weapon_source_or_target");
            inventory.BagSlots[(int)sourceSlot]=previous;inventory.Equipment[2]=incoming;bag=sourceSlot;
        }
        else
        {
            if(sourceSlot!=10||inventory.Equipment.GetValueOrDefault(2) is not >0)
                throw new InvalidDataException("mobile_tumo_weapon_source_slot");
            int cell=targetSlot==uint.MaxValue?inventory.BagSlots.IndexOf(0):targetSlot<64?(int)targetSlot:-1;
            if(cell<0||inventory.BagSlots[cell]!=0)throw new InvalidDataException("mobile_tumo_weapon_target_bag");
            inventory.BagSlots[cell]=inventory.Equipment[2];inventory.Equipment.Remove(2);bag=(uint)cell;
        }
        next.MobileTumoWeapons![id]=owner with{Revision=checked(owner.Revision+1)};player.Revision=checked(player.Revision+1);
        ValidatePlayer(next,id);return(10,bag);
    }
}
internal sealed partial class BusinessStore
{
    internal T CommitMobileTumoEquipment<T>(uint id,int generation,Func<OnlineState,T> stage,Action validateOwner)
    {
        if(!MobileTumoDemoEnabled||HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted||
            !State.AdventurePlayers.TryGetValue(id,out var player)||player.CharacterGeneration!=generation)
            throw new InvalidOperationException("mobile_tumo_weapon_transition_unavailable");
        validateOwner();string before=ActiveSkills.PreparedWholeTransition.Fingerprint(State);var next=CloneMetricState();var result=stage(next);
        Validate(next);
        try
        {
            WritePreparedWholeTransition(next,before,validateOwner);
            player.Inventory=next.AdventurePlayers[id].Inventory;player.Revision=next.AdventurePlayers[id].Revision;
            State.MobileTumoWeapons=next.MobileTumoWeapons;
            State.ConfiguredWeaponNextWireV2=next.ConfiguredWeaponNextWireV2;
            CompletePreparedWholePublication();return result;
        }
        catch
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)LatchWholeTransitionRecoveryRequired();else CompletePreparedWholePublication();
            throw;
        }
    }
}
