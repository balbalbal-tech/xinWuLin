using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using GsFoundation.EquipmentAttackSource;
using SourceAttack=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
namespace Jianxia2.BusinessHost;

// NEW independent female inventory/instance owner. The underlying Adventure
// inventory is real; no six-item preview or male supply receipt is created.
internal sealed record StoredFemaleEquipmentGrant
{
    [JsonRequired] public string OperationId{get;init;}="";
    [JsonRequired] public long AcceptedMs{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public uint SourceNpc{get;init;}
    [JsonRequired] public long SourceCreation{get;init;}
    [JsonRequired] public long ActorRevision{get;init;}
    [JsonRequired] public long PlayerRevision{get;init;}
    [JsonRequired] public long InventoryRevision{get;init;}
}
internal sealed record StoredFemaleEquipmentInstance
{
    [JsonRequired] public int Ordinal{get;init;}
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
    [JsonRequired] public StoredFemaleEquipmentGrant Grant{get;init;}=null!;
}
internal sealed record StoredFemaleEquipmentOwner
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string Policy{get;init;}="";
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}
    [JsonRequired] public List<StoredFemaleEquipmentInstance> Items{get;init;}=[];
}
internal static class MobileFemaleEquipmentPolicy
{
    internal readonly record struct Template(int Weight,WeaponTemplate Fields);
    internal static Template Resolve(uint type)
    {
        // Keep the NEW three-type admission closed before touching source configuration.
        var identity=type switch
        {
            1012=>(Genre:0,Detail:10,Particular:64),
            1014=>(Genre:0,Detail:12,Particular:10013),
            1004=>(Genre:0,Detail:13,Particular:1),
            _=>throw new InvalidDataException("mobile_female_equipment_unproven_type")
        };
        var row=GsWeaponSourceCatalog.Shipping.Require(identity.Genre,identity.Detail,identity.Particular);
        // Original construction operands only; protocol labels and capability rules remain NEW.
        return new(row.Number(4),row.Construction());
    }
    internal static bool HasCapacity(int freeCells,long currentWeight,int maximumWeight,int addedWeight)=>
        freeCells>0&&currentWeight>=0&&maximumWeight>=currentWeight&&addedWeight>=0&&addedWeight<=maximumWeight-currentWeight;
    internal static StoredFemaleEquipmentOwner Create(uint id,int generation)=>new()
    {Version=MobileFemaleEquipmentCatalog.StorageVersion,Policy=MobileFemaleEquipmentCatalog.Policy,Character=id,Generation=generation,Revision=1};
    internal static StoredFemaleEquipmentOwner? Find(OnlineState state,uint id)=>state.MobileFemaleEquipments?.GetValueOrDefault(id);
    internal static IEnumerable<MobileWeaponWireIdentity> WireIdentities(OnlineState state)
    {
        if(state.MobileFemaleEquipments is not {} owners)yield break;
        foreach(var owner in owners.Values)
        {
            if(owner?.Items is null)throw new InvalidDataException("mobile_female_equipment_owner");
            foreach(var i in owner.Items)
            {if(i is null)throw new InvalidDataException("mobile_female_equipment_item");yield return new(i.Guid,i.Serial);}
        }
    }
    internal static bool GuidAvailable(OnlineState state,uint value)=>value!=0&&WireIdentities(state).All(x=>x.Guid!=value&&x.Serial!=value);
    internal static void Validate(OnlineState state)
    {
        if(state.MobileFemaleEquipments is null)return;
        if(!MobileFemaleProfilePolicy.EquipmentWorld(state)||state.MobileFemaleEquipments.Count!=state.Characters.Count||
            state.NextCharacterId is 0 or >MobileFemaleEquipmentCatalog.CharacterLimitExclusive)
            throw new InvalidDataException("mobile_female_equipment_world_owner");
        MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(state));
        foreach(var id in state.Characters.Keys)ValidatePlayer(state,id);
    }
    internal static void ValidatePlayer(OnlineState state,uint id)
    {
        if(!state.AdventurePlayers.TryGetValue(id,out var player)||!state.Gameplay.Actors.TryGetValue(id,out var actor)||
            Find(state,id) is not {} owner||owner.Version!=MobileFemaleEquipmentCatalog.StorageVersion||owner.Policy!=MobileFemaleEquipmentCatalog.Policy||
            owner.Character!=id||owner.Generation!=player.CharacterGeneration||id is 0 or >=MobileFemaleEquipmentCatalog.CharacterLimitExclusive||
            owner.Revision is <1 or >1_000_000_000||owner.Items is null||owner.Items.Count>3||owner.Items.Any(x=>x is null)||
            owner.Items.Select(x=>x.Ordinal).Distinct().Count()!=owner.Items.Count)
            throw new InvalidDataException("mobile_female_equipment_owner_or_version");
        var inventory=player.Inventory;
        if(inventory.Version!=1||inventory.NextInstanceId!=owner.Items.Count+1||inventory.Items.Count!=owner.Items.Count||
            inventory.StorageSlots is not null||inventory.Equipment.Count>1||inventory.Equipment.Keys.Any(x=>x!=2)||
            !owner.Items.Select(x=>x.SourceInstanceId).Order().SequenceEqual(Enumerable.Range(1,owner.Items.Count).Select(x=>(long)x)))
            throw new InvalidDataException("mobile_female_equipment_inventory_membership");
        var operations=new HashSet<string>(StringComparer.Ordinal);
        foreach(var item in owner.Items)
        {
            var entry=MobileFemaleEquipmentCatalog.FindOrdinal(item.Ordinal);var g=item.Grant;
            if(entry is null||item.Type!=entry.Type||item.Guid!=MobileFemaleEquipmentCatalog.WireGuid(id,entry.Ordinal)||item.Serial!=item.Guid||
                item.SourceGeneration!=1||item.SourceSha256!=MobileFemaleEquipmentCatalog.SourceSha256||item.RebuildSha256!=MobileWeaponInstancePolicy.RebuildSha256||
                g is null||!MobilePracticeSkillPolicy.ValidOperation(g.OperationId)||!operations.Add(g.OperationId)||g.SourceNpc!=MobileFemaleEquipmentCatalog.Supplier||
                g.SourceCreation<=0||g.MovementSession is not{Length:>=1 and <=128}||g.AcceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||
                g.ActorRevision<1||g.ActorRevision>actor.Revision||g.PlayerRevision<1||g.PlayerRevision>player.Revision||
                g.InventoryRevision<1||g.InventoryRevision>=owner.Revision||item.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(g.AcceptedMs))
                throw new InvalidDataException("mobile_female_equipment_identity_or_receipt");
            var template=Resolve(item.Type);
            var rebuilt=SourceAttack.RebuildOrdinaryWeapon(template.Fields,item.ItemSeed,item.CreationTime);
            if(item.MaximumDurability!=rebuilt.MaximumDurability||item.CurrentDurability!=item.MaximumDurability||
                item.PhysicalPacked!=rebuilt.PhysicalPacked||item.MagicPacked!=rebuilt.MagicPacked||item.Series!=rebuilt.Series||
                !inventory.Items.TryGetValue(item.SourceInstanceId,out var source)||source.InstanceId!=item.SourceInstanceId||source.Generation!=item.SourceGeneration||
                source.Genre!=entry.Genre||source.Detail!=entry.Detail||source.Particular!=entry.Particular||source.Name!=entry.Name||source.Quantity!=1||
                source.Weight!=template.Weight||source.RequiredLevel!=1||source.EquipmentSlot!=2||source.SourceCatalogSha256!=MobileFemaleEquipmentCatalog.SourceSha256)
                throw new InvalidDataException("mobile_female_equipment_source_instance");
        }
        // Ordinary inventory validation owns unique location, capacity and weight.
        AdventureCreationService.ValidateInventory(inventory,actor.Level);
    }
    internal static int BagSlot(StoredAdventureInventory inventory,long id)=>inventory.Equipment.GetValueOrDefault(2)==id?-1:inventory.BagSlots.IndexOf(id);
    internal static ItemProp Prop(uint id,StoredFemaleEquipmentInstance item)=>new()
    {Guid=item.Guid,SerialNumber=item.Serial,TypeId=item.Type,Count=1,Owner=id,Creator=id,Status=0};
    internal static List<ItemInSlot> Bag(OnlineState state,uint id)
    {
        var owner=Find(state,id)??throw new InvalidDataException("mobile_female_equipment_owner");var inv=state.AdventurePlayers[id].Inventory;
        return owner.Items.Select(x=>(Item:x,Cell:BagSlot(inv,x.SourceInstanceId))).Where(x=>x.Cell>=0)
            .OrderBy(x=>x.Cell).Select(x=>new ItemInSlot{Slot=(uint)x.Cell,Item=Prop(id,x.Item)}).ToList();
    }
    internal static List<ItemInSlot> Equipped(OnlineState state,uint id)
    {
        var owner=Find(state,id)??throw new InvalidDataException("mobile_female_equipment_owner");var inv=state.AdventurePlayers[id].Inventory;
        return owner.Items.Where(x=>BagSlot(inv,x.SourceInstanceId)==-1).Select(x=>new ItemInSlot{Slot=10,Item=Prop(id,x)}).ToList();
    }
    internal static StoredFemaleEquipmentInstance StageClaim(OnlineState next,uint id,uint type,StoredFemaleEquipmentGrant grant,MobileWeaponInstanceInputs inputs)
    {
        ValidatePlayer(next,id);var owner=Find(next,id)!;var player=next.AdventurePlayers[id];var inventory=player.Inventory;
        var entry=MobileFemaleEquipmentCatalog.FindType(type)??throw new InvalidOperationException("mobile_female_equipment_type");
        if(owner.Items.Any(x=>x.Type==type))throw new InvalidOperationException("mobile_female_equipment_already_owned");
        int cell=inventory.BagSlots.IndexOf(0);var template=Resolve(type);
        if(!HasCapacity(inventory.FreeCells,inventory.CurrentWeight,inventory.MaximumWeight,template.Weight))throw new InvalidOperationException("mobile_female_equipment_bag_full");
        uint wire=MobileFemaleEquipmentCatalog.WireGuid(id,entry.Ordinal);
        if(MobileWeaponSupplyPolicy.AllIdentifiers(next).Any(x=>x.Guid==wire||x.Serial==wire))throw new InvalidOperationException("mobile_female_equipment_wire_collision");
        if(grant.InventoryRevision!=owner.Revision||grant.PlayerRevision!=player.Revision||grant.ActorRevision!=next.Gameplay.Actors[id].Revision||
            inputs.CreationTime!=MobileWeaponInstancePolicy.TimeSeconds(grant.AcceptedMs))throw new InvalidOperationException("mobile_female_equipment_grant_stale");
        long sourceId=inventory.NextInstanceId;var built=SourceAttack.RebuildOrdinaryWeapon(template.Fields,inputs.Seed,inputs.CreationTime);
        var value=new StoredFemaleEquipmentInstance{Ordinal=entry.Ordinal,Type=entry.Type,Guid=wire,Serial=wire,SourceInstanceId=sourceId,SourceGeneration=1,
            ItemSeed=inputs.Seed,CreationTime=inputs.CreationTime,MaximumDurability=built.MaximumDurability,CurrentDurability=built.MaximumDurability,
            PhysicalPacked=built.PhysicalPacked,MagicPacked=built.MagicPacked,Series=built.Series,SourceSha256=MobileFemaleEquipmentCatalog.SourceSha256,
            RebuildSha256=MobileWeaponInstancePolicy.RebuildSha256,Grant=grant};
        inventory.Items.Add(sourceId,new(){InstanceId=sourceId,Generation=1,Genre=entry.Genre,Detail=entry.Detail,Particular=entry.Particular,Name=entry.Name,
            Quantity=1,Weight=template.Weight,RequiredLevel=1,EquipmentSlot=2,SourceCatalogSha256=MobileFemaleEquipmentCatalog.SourceSha256});
        inventory.BagSlots[cell]=sourceId;inventory.NextInstanceId=checked(sourceId+1);
        next.MobileFemaleEquipments![id]=owner with{Revision=checked(owner.Revision+1),Items=[..owner.Items,value]};
        player.Revision=checked(player.Revision+1);ValidatePlayer(next,id);return value;
    }
    internal static (uint Equipment,uint Bag) StageSwap(OnlineState next,uint id,uint sourceSlot,uint targetSlot,bool equip)
    {
        ValidatePlayer(next,id);var owner=Find(next,id)!;var player=next.AdventurePlayers[id];var inventory=player.Inventory;uint bag;
        if(equip)
        {
            if(sourceSlot>=64||inventory.BagSlots[(int)sourceSlot]==0||targetSlot!=uint.MaxValue&&targetSlot!=11)
                throw new InvalidDataException("mobile_female_equipment_source_or_target");
            long source=inventory.BagSlots[(int)sourceSlot];inventory.BagSlots[(int)sourceSlot]=inventory.Equipment.GetValueOrDefault(2);inventory.Equipment[2]=source;bag=sourceSlot;
        }
        else
        {
            if(sourceSlot!=10||!inventory.Equipment.TryGetValue(2,out long source))throw new InvalidDataException("mobile_female_equipment_source_slot");
            int cell=targetSlot==uint.MaxValue?inventory.BagSlots.IndexOf(0):targetSlot<64?(int)targetSlot:-1;
            if(cell<0||inventory.BagSlots[cell]!=0)throw new InvalidDataException("mobile_female_equipment_target_bag");
            inventory.Equipment.Remove(2);inventory.BagSlots[cell]=source;bag=(uint)cell;
        }
        next.MobileFemaleEquipments![id]=owner with{Revision=checked(owner.Revision+1)};player.Revision=checked(player.Revision+1);
        ValidatePlayer(next,id);return(10,bag);
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileFemaleEquipmentEnabled{get;}
    internal T CommitMobileFemaleEquipment<T>(uint id,int generation,Func<OnlineState,T> stage,Action validateOwner)
    {
        if(!MobileFemaleEquipmentEnabled||HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted||
            !State.AdventurePlayers.TryGetValue(id,out var player)||player.CharacterGeneration!=generation)
            throw new InvalidOperationException("mobile_female_equipment_transition_unavailable");
        validateOwner();string before=ActiveSkills.PreparedWholeTransition.Fingerprint(State);var next=CloneMetricState();var result=stage(next);
        Validate(next);
        try
        {
            WritePreparedWholeTransition(next,before,validateOwner);
            // The existing live player object remains owned by the same runtime.
            player.Inventory=next.AdventurePlayers[id].Inventory;player.Revision=next.AdventurePlayers[id].Revision;
            State.MobileFemaleEquipments=next.MobileFemaleEquipments;
            CompletePreparedWholePublication();return result;
        }
        catch
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)LatchWholeTransitionRecoveryRequired();else CompletePreparedWholePublication();
            throw;
        }
    }
}
