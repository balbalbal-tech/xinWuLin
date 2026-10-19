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
internal sealed record StoredTumoWeaponOwner
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string Policy{get;init;}="";
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}
    [JsonRequired] public StoredTumoWeaponInstance Item{get;init;}=null!;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredTumoWeaponInstance? Glove{get;init;}
}
internal static class MobileTumoEquipmentPolicy
{
    internal static WeaponTemplate Template=>new(0,3,0,70,SourceAttack.PackPair(new(20,40)),0);
    internal static WeaponTemplate GloveTemplate=>MobileWeaponInstancePolicy.Resolve(MobileLuohanWeaponCatalog.Type).Fields;
    internal static StoredTumoWeaponOwner? Find(OnlineState state,uint id)=>state.MobileTumoWeapons?.GetValueOrDefault(id);
    private static bool Dual(OnlineState state)=>MobileBladeRootCombatPolicy.WorldEnabled(state);
    internal static IEnumerable<StoredTumoWeaponInstance> Instances(StoredTumoWeaponOwner owner)
    {yield return owner.Item;if(owner.Glove is{} glove)yield return glove;}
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
        MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(state));
        foreach(var id in state.Characters.Keys)ValidatePlayer(state,id);
    }
    internal static void ValidatePlayer(OnlineState state,uint id)
    {
        bool dual=Dual(state);
        if(!MobileTumoDemoPolicy.WorldEnabled(state)||!state.AdventurePlayers.TryGetValue(id,out var player)||
           !state.Gameplay.Actors.TryGetValue(id,out var actor)||Find(state,id) is not{} owner||
           owner.Version!=(dual?MobileLuohanWeaponCatalog.StorageVersion:MobileTumoWeaponCatalog.StorageVersion)||
           owner.Policy!=(dual?MobileLuohanWeaponCatalog.Policy:MobileTumoWeaponCatalog.Policy)||
           owner.Character!=id||owner.Generation!=player.CharacterGeneration||
           id is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive||owner.Revision is <1 or >1_000_000_000||owner.Item is null||
           dual!=(owner.Glove is not null))throw new InvalidDataException("mobile_tumo_weapon_owner_or_version");
        var inventory=player.Inventory;int count=dual?2:1;
        if(inventory is null||inventory.Version!=1||inventory.NextInstanceId!=count+1||inventory.Items is null||inventory.Items.Count!=count||
           inventory.StorageSlots is not null||inventory.Equipment is null||inventory.Equipment.Count>1||inventory.Equipment.Keys.Any(x=>x!=2)||
           inventory.Equipment.Values.Any(x=>x<1||x>count))throw new InvalidDataException("mobile_tumo_weapon_inventory_membership");
        ValidateItem(owner.Item,false);
        if(owner.Glove is{} glove)ValidateItem(glove,true);
        AdventureCreationService.ValidateInventory(inventory,actor.Level);
        void ValidateItem(StoredTumoWeaponInstance item,bool glove)
        {
            uint type=glove?MobileLuohanWeaponCatalog.Type:MobileTumoWeaponCatalog.Type;
            uint wire=glove?MobileLuohanWeaponCatalog.WireGuid(id):MobileTumoWeaponCatalog.WireGuid(id);
            int instance=glove?2:1,detail=glove?0:3,particular=glove?3:53,weight=glove?35:30;
            string name=glove?MobileLuohanWeaponCatalog.Name:MobileTumoWeaponCatalog.Name;
            var grant=item.Grant;
            if(item.Type!=type||item.Guid!=wire||item.Serial!=wire||item.SourceInstanceId!=instance||item.SourceGeneration!=1||
               item.SourceSha256!=MobileTumoWeaponCatalog.SourceSha256||item.RebuildSha256!=MobileWeaponInstancePolicy.RebuildSha256||
               grant is null||grant.Kind!=(glove?MobileLuohanWeaponCatalog.InitialGrant:MobileTumoWeaponCatalog.InitialGrant)||
               grant.AcceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||grant.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
               grant.PlayerRevision<1||grant.PlayerRevision>=player.Revision||grant.ActorRevision<1||grant.ActorRevision>actor.Revision||
               item.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(grant.AcceptedMs))
                throw new InvalidDataException("mobile_tumo_weapon_identity_or_receipt");
            var rebuilt=SourceAttack.RebuildOrdinaryWeapon(glove?GloveTemplate:Template,item.ItemSeed,item.CreationTime);
            if(item.MaximumDurability!=rebuilt.MaximumDurability||item.CurrentDurability!=item.MaximumDurability||
               item.PhysicalPacked!=rebuilt.PhysicalPacked||item.MagicPacked!=rebuilt.MagicPacked||item.Series!=rebuilt.Series||
               !inventory.Items.TryGetValue(instance,out var source)||source.InstanceId!=instance||source.Generation!=1||
               source.Genre!=0||source.Detail!=detail||source.Particular!=particular||source.Name!=name||source.Quantity!=1||
               source.Weight!=weight||source.RequiredLevel!=1||source.EquipmentSlot!=2||source.SourceCatalogSha256!=MobileTumoWeaponCatalog.SourceSha256)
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
        uint[] wires=dual?[MobileTumoWeaponCatalog.WireGuid(id),MobileLuohanWeaponCatalog.WireGuid(id)]:[MobileTumoWeaponCatalog.WireGuid(id)];
        if(MobileWeaponSupplyPolicy.AllIdentifiers(next).Any(x=>wires.Contains(x.Guid)||wires.Contains(x.Serial)))
            throw new InvalidOperationException("mobile_tumo_weapon_wire_collision");
        var blade=Create(false,inputs);
        // Separate persisted source construction input. Never copy a preview,
        // reuse the blade identity or derive a live combat sampling seed.
        var glove=dual?Create(true,MobileWeaponInstancePolicy.NewInputs(acceptedMs)):null;
        next.MobileTumoWeapons??=[];
        next.MobileTumoWeapons.Add(id,new(){Version=dual?MobileLuohanWeaponCatalog.StorageVersion:MobileTumoWeaponCatalog.StorageVersion,
            Policy=dual?MobileLuohanWeaponCatalog.Policy:MobileTumoWeaponCatalog.Policy,Character=id,Generation=generation,Revision=1,Item=blade,Glove=glove});
        inventory.NextInstanceId=dual?3:2;player.Revision=checked(player.Revision+1);ValidatePlayer(next,id);
        StoredTumoWeaponInstance Create(bool glove,MobileWeaponInstanceInputs sourceInputs)
        {
            int index=glove?2:1;uint wire=wires[index-1];
            var built=SourceAttack.RebuildOrdinaryWeapon(glove?GloveTemplate:Template,sourceInputs.Seed,sourceInputs.CreationTime);
            var item=new StoredTumoWeaponInstance{Type=glove?MobileLuohanWeaponCatalog.Type:MobileTumoWeaponCatalog.Type,
                Guid=wire,Serial=wire,SourceInstanceId=index,SourceGeneration=1,ItemSeed=sourceInputs.Seed,CreationTime=sourceInputs.CreationTime,
                MaximumDurability=built.MaximumDurability,CurrentDurability=built.MaximumDurability,PhysicalPacked=built.PhysicalPacked,
                MagicPacked=built.MagicPacked,Series=built.Series,SourceSha256=MobileTumoWeaponCatalog.SourceSha256,RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,
                Grant=new(){Kind=glove?MobileLuohanWeaponCatalog.InitialGrant:MobileTumoWeaponCatalog.InitialGrant,AcceptedMs=acceptedMs,PlayerRevision=player.Revision,ActorRevision=actor.Revision}};
            inventory.Items.Add(index,new(){InstanceId=index,Generation=1,Genre=0,Detail=glove?0:3,Particular=glove?3:53,
                Name=glove?MobileLuohanWeaponCatalog.Name:MobileTumoWeaponCatalog.Name,Quantity=1,Weight=glove?35:30,RequiredLevel=1,EquipmentSlot=2,SourceCatalogSha256=MobileTumoWeaponCatalog.SourceSha256});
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
        ValidatePlayer(next,id);var owner=Find(next,id)!;var player=next.AdventurePlayers[id];var inventory=player.Inventory;uint bag;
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
            CompletePreparedWholePublication();return result;
        }
        catch
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)LatchWholeTransitionRecoveryRequired();else CompletePreparedWholePublication();
            throw;
        }
    }
}
