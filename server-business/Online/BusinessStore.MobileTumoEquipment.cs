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
}
internal static class MobileTumoEquipmentPolicy
{
    // Exact GS (0,3,53), weapon.txt line98. The source's novice prohibition is
    // deliberately not claimed as recovered gameplay: this fresh test grants it.
    internal static WeaponTemplate Template=>new(0,3,0,70,SourceAttack.PackPair(new(20,40)),0);
    internal static StoredTumoWeaponOwner? Find(OnlineState state,uint id)=>state.MobileTumoWeapons?.GetValueOrDefault(id);
    internal static IEnumerable<MobileWeaponWireIdentity> WireIdentities(OnlineState state)
    {
        if(state.MobileTumoWeapons is not {} owners)yield break;
        foreach(var owner in owners.Values)
        {
            if(owner?.Item is not {} item)throw new InvalidDataException("mobile_tumo_weapon_owner");
            yield return new(item.Guid,item.Serial);
        }
    }
    internal static void Validate(OnlineState state)
    {
        if(state.MobileTumoWeapons is null)
        {
            if(MobileTumoDemoPolicy.WorldEnabled(state))throw new InvalidDataException("mobile_tumo_weapon_ledger_required");
            return;
        }
        if(!MobileTumoDemoPolicy.WorldEnabled(state)||state.MobileTumoWeapons.Count!=state.Characters.Count||
            state.NextCharacterId is 0 or >MobileTumoWeaponCatalog.CharacterLimitExclusive)
            throw new InvalidDataException("mobile_tumo_weapon_world_owner");
        MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(state));
        foreach(var id in state.Characters.Keys)ValidatePlayer(state,id);
    }
    internal static void ValidatePlayer(OnlineState state,uint id)
    {
        if(!MobileTumoDemoPolicy.WorldEnabled(state)||!state.AdventurePlayers.TryGetValue(id,out var player)||
            !state.Gameplay.Actors.TryGetValue(id,out var actor)||Find(state,id) is not {} owner||
            owner.Version!=MobileTumoWeaponCatalog.StorageVersion||owner.Policy!=MobileTumoWeaponCatalog.Policy||
            owner.Character!=id||owner.Generation!=player.CharacterGeneration||
            id is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive||owner.Revision is <1 or >1_000_000_000||owner.Item is not {} item)
            throw new InvalidDataException("mobile_tumo_weapon_owner_or_version");
        var inventory=player.Inventory;
        if(inventory is null||inventory.Version!=1||inventory.NextInstanceId!=2||inventory.Items is not{Count:1}||
            inventory.StorageSlots is not null||inventory.Equipment is null||inventory.Equipment.Count>1||inventory.Equipment.Keys.Any(x=>x!=2))
            throw new InvalidDataException("mobile_tumo_weapon_inventory_membership");
        var grant=item.Grant;
        if(item.Type!=MobileTumoWeaponCatalog.Type||item.Guid!=MobileTumoWeaponCatalog.WireGuid(id)||item.Serial!=item.Guid||
            item.SourceInstanceId!=1||item.SourceGeneration!=1||item.SourceSha256!=MobileTumoWeaponCatalog.SourceSha256||
            item.RebuildSha256!=MobileWeaponInstancePolicy.RebuildSha256||grant is null||grant.Kind!=MobileTumoWeaponCatalog.InitialGrant||
            grant.AcceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||grant.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
            grant.PlayerRevision<1||grant.PlayerRevision>=player.Revision||grant.ActorRevision<1||grant.ActorRevision>actor.Revision||
            item.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(grant.AcceptedMs))
            throw new InvalidDataException("mobile_tumo_weapon_identity_or_receipt");
        var rebuilt=SourceAttack.RebuildOrdinaryWeapon(Template,item.ItemSeed,item.CreationTime);
        if(item.MaximumDurability!=rebuilt.MaximumDurability||item.CurrentDurability!=item.MaximumDurability||
            item.PhysicalPacked!=rebuilt.PhysicalPacked||item.MagicPacked!=rebuilt.MagicPacked||item.Series!=rebuilt.Series||
            !inventory.Items.TryGetValue(1,out var source)||source.InstanceId!=1||source.Generation!=1||
            source.Genre!=MobileTumoWeaponCatalog.Genre||source.Detail!=MobileTumoWeaponCatalog.Detail||
            source.Particular!=MobileTumoWeaponCatalog.Particular||source.Name!=MobileTumoWeaponCatalog.Name||source.Quantity!=1||
            source.Weight!=MobileTumoWeaponCatalog.Weight||source.RequiredLevel!=1||source.EquipmentSlot!=2||
            source.SourceCatalogSha256!=MobileTumoWeaponCatalog.SourceSha256)
            throw new InvalidDataException("mobile_tumo_weapon_source_instance");
        // Existing ordinary inventory validation owns 8x8 dimensions, one real
        // location per item, capacity/weight and native equipment-slot identity.
        AdventureCreationService.ValidateInventory(inventory,actor.Level);
    }
    internal static void InitializeFresh(OnlineState next,uint id,int generation,long acceptedMs,MobileWeaponInstanceInputs inputs)
    {
        if(!MobileTumoDemoPolicy.WorldEnabled(next)||id is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive||
            !next.AdventurePlayers.TryGetValue(id,out var player)||player.CharacterGeneration!=generation||
            !next.Gameplay.Actors.TryGetValue(id,out var actor)||Find(next,id) is not null||
            acceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||inputs.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(acceptedMs))
            throw new InvalidOperationException("mobile_tumo_weapon_fresh_owner_required");
        var inventory=player.Inventory;
        AdventureCreationService.ValidateInventory(inventory,actor.Level);
        if(inventory.Version!=1||inventory.NextInstanceId!=1||inventory.Items.Count!=0||inventory.Equipment.Count!=0||
            inventory.StorageSlots is not null||inventory.BagSlots.Any(x=>x!=0))
            throw new InvalidOperationException("mobile_tumo_weapon_empty_inventory_required");
        uint wire=MobileTumoWeaponCatalog.WireGuid(id);
        if(MobileWeaponSupplyPolicy.AllIdentifiers(next).Any(x=>x.Guid==wire||x.Serial==wire))
            throw new InvalidOperationException("mobile_tumo_weapon_wire_collision");
        var built=SourceAttack.RebuildOrdinaryWeapon(Template,inputs.Seed,inputs.CreationTime);
        var item=new StoredTumoWeaponInstance{Type=MobileTumoWeaponCatalog.Type,Guid=wire,Serial=wire,SourceInstanceId=1,SourceGeneration=1,
            ItemSeed=inputs.Seed,CreationTime=inputs.CreationTime,MaximumDurability=built.MaximumDurability,CurrentDurability=built.MaximumDurability,
            PhysicalPacked=built.PhysicalPacked,MagicPacked=built.MagicPacked,Series=built.Series,SourceSha256=MobileTumoWeaponCatalog.SourceSha256,
            RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,
            Grant=new(){Kind=MobileTumoWeaponCatalog.InitialGrant,AcceptedMs=acceptedMs,PlayerRevision=player.Revision,ActorRevision=actor.Revision}};
        inventory.Items.Add(1,new(){InstanceId=1,Generation=1,Genre=MobileTumoWeaponCatalog.Genre,Detail=MobileTumoWeaponCatalog.Detail,
            Particular=MobileTumoWeaponCatalog.Particular,Name=MobileTumoWeaponCatalog.Name,Quantity=1,Weight=MobileTumoWeaponCatalog.Weight,
            RequiredLevel=1,EquipmentSlot=2,SourceCatalogSha256=MobileTumoWeaponCatalog.SourceSha256});
        inventory.BagSlots[0]=1;inventory.NextInstanceId=2;
        next.MobileTumoWeapons??=[];
        next.MobileTumoWeapons.Add(id,new(){Version=MobileTumoWeaponCatalog.StorageVersion,Policy=MobileTumoWeaponCatalog.Policy,
            Character=id,Generation=generation,Revision=1,Item=item});
        player.Revision=checked(player.Revision+1);ValidatePlayer(next,id);
    }
    private static int Location(StoredAdventureInventory inventory)=>inventory.Equipment.GetValueOrDefault(2)==1?-1:inventory.BagSlots.IndexOf(1);
    internal static ItemProp Prop(uint id,StoredTumoWeaponInstance item)=>new()
    {Guid=item.Guid,SerialNumber=item.Serial,TypeId=item.Type,Count=1,Owner=id,Creator=id,Status=0};
    internal static List<ItemInSlot> Bag(OnlineState state,uint id)
    {
        ValidatePlayer(state,id);var item=Find(state,id)!.Item;int slot=Location(state.AdventurePlayers[id].Inventory);
        return slot>=0?[new(){Slot=(uint)slot,Item=Prop(id,item)}]:[];
    }
    internal static List<ItemInSlot> Equipped(OnlineState state,uint id)
    {
        ValidatePlayer(state,id);var item=Find(state,id)!.Item;
        return Location(state.AdventurePlayers[id].Inventory)==-1?[new(){Slot=10,Item=Prop(id,item)}]:[];
    }
    internal static ItemProp? CurrentWeapon(OnlineState state,uint id)=>Equipped(state,id).SingleOrDefault()?.Item;
    internal static MobileTumoWeaponState View(OnlineState state,uint id)
    {
        ValidatePlayer(state,id);var owner=Find(state,id)!;var item=owner.Item;int slot=Location(state.AdventurePlayers[id].Inventory);
        return new(){Known=true,Approved=slot==-1,WireGuid=item.Guid,Serial=item.Serial,Type=item.Type,SourceInstanceId=item.SourceInstanceId,
            SourceGeneration=item.SourceGeneration,BagSlot=slot,InventoryRevision=owner.Revision};
    }
    internal static (uint Equipment,uint Bag) StageSwap(OnlineState next,uint id,uint sourceSlot,uint targetSlot,bool equip)
    {
        ValidatePlayer(next,id);var owner=Find(next,id)!;var player=next.AdventurePlayers[id];var inventory=player.Inventory;uint bag;
        if(equip)
        {
            if(sourceSlot>=64||inventory.BagSlots[(int)sourceSlot]!=1||targetSlot!=uint.MaxValue&&targetSlot!=11||inventory.Equipment.Count!=0)
                throw new InvalidDataException("mobile_tumo_weapon_source_or_target");
            inventory.BagSlots[(int)sourceSlot]=0;inventory.Equipment.Add(2,1);bag=sourceSlot;
        }
        else
        {
            if(sourceSlot!=10||inventory.Equipment.GetValueOrDefault(2)!=1)throw new InvalidDataException("mobile_tumo_weapon_source_slot");
            int cell=targetSlot==uint.MaxValue?inventory.BagSlots.IndexOf(0):targetSlot<64?(int)targetSlot:-1;
            if(cell<0||inventory.BagSlots[cell]!=0)throw new InvalidDataException("mobile_tumo_weapon_target_bag");
            inventory.Equipment.Remove(2);inventory.BagSlots[cell]=1;bag=(uint)cell;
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
