using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;

// NEW bounded supplemental rows. Published six-item and single-spear records
// keep their existing format and GUIDs; no automatic migration or issuance.
internal sealed record StoredMobileWeaponSupply(
    [property:JsonRequired] int Ordinal,[property:JsonRequired] uint Type,
    [property:JsonRequired] uint Guid,[property:JsonRequired] uint Serial,
    [property:JsonRequired] int BagSlot,[property:JsonRequired] MobileIronSpearGrant Grant);
internal sealed record StoredMobileWeaponSupplies
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string Policy{get;init;}="";
    [JsonRequired] public string SourceSha256{get;init;}="";
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}
    [JsonRequired] public List<StoredMobileWeaponSupply> Items{get;init;}=[];
}
internal static class MobileWeaponSupplyPolicy
{
    internal static StoredMobileWeaponSupplies? Find(OnlineState state,uint id)=>state.MobileWeaponSupplies?.GetValueOrDefault(id);
    internal static StoredMobileWeaponSupply? Find(OnlineState state,uint id,uint type)=>Find(state,id)?.Items.SingleOrDefault(x=>x.Type==type);
    internal static bool GuidAvailable(OnlineState state,uint value)=>value!=0&&
        state.MobileWeaponSupplies?.Values.All(v=>v.Items.All(x=>x.Guid!=value&&x.Serial!=value))!=false;
    internal static IEnumerable<MobileWeaponWireIdentity> AllIdentifiers(OnlineState state)
    {
        foreach(var item in MobileFemaleEquipmentPolicy.WireIdentities(state))yield return item;
        foreach(var item in MobileTumoEquipmentPolicy.WireIdentities(state))yield return item;
        foreach(var p in state.MobileEquipmentPreviews.Values)foreach(var i in p.Items)yield return new(i.Guid,i.SerialNumber);
        foreach(var m in state.MobileMetricRecords.Values)
        {
            if(m.Medicine is {} mp)yield return new(mp.Grant.WireGuid,mp.Grant.WireGuid);
            if(m.HpMedicine is {} hp)yield return new(hp.Grant.WireGuid,hp.Grant.WireGuid);
        }
        if(state.MobileIronSpears is {} spears)foreach(var s in spears.Values)
        {if(s is null)throw new InvalidDataException("mobile_iron_spear_record");yield return new(s.Guid,s.Serial);}
        if(state.MobileWeaponSupplies is {} supplies)foreach(var v in supplies.Values)
        {
            if(v?.Items is null)throw new InvalidDataException("mobile_weapon_supply_record");
            foreach(var i in v.Items)
            {if(i is null)throw new InvalidDataException("mobile_weapon_supply_record");yield return new(i.Guid,i.Serial);}
        }
    }
    internal static void ValidateWireIdentifiers(OnlineState state)
    {
        if(state.MobileIronSpears is null&&state.MobileWeaponSupplies is null)return;
        MobileWeaponSupplyCatalog.RequireUniqueIdentifiers(AllIdentifiers(state));
    }
    internal static void Validate(OnlineState state)
    {
        if(state.MobileWeaponSupplies is null)return;
        MobileWeaponSupplyCatalog.RequireCharacterDomain(state.Characters.Keys,state.NextCharacterId);
        if(state.MobileWeaponSupplies.Count>1000)throw new InvalidDataException("mobile_weapon_supply_capacity");
        ValidateWireIdentifiers(state);
        foreach(var (id,v) in state.MobileWeaponSupplies)
        {
            if(v is null||!state.AdventurePlayers.TryGetValue(id,out var player)||!state.Gameplay.Actors.TryGetValue(id,out var actor)||
                !state.MobileEquipmentPreviews.TryGetValue(id,out var preview)||!state.MobileMetricRecords.ContainsKey(id)||
                v.Character!=id||v.Generation!=player.CharacterGeneration||v.Generation!=preview.Generation||
                v.Version!=MobileWeaponSupplyCatalog.StorageVersion||v.Policy!=MobileWeaponSupplyCatalog.Policy||v.SourceSha256!=MobileWeaponSupplyCatalog.SourceSha256||
                v.Revision is <1 or >1_000_000_000||v.Items is null||v.Items.Count<1||v.Items.Count>MobileWeaponSupplyCatalog.Entries.Count||
                v.Items.Any(i=>i is null)||v.Items.Select(i=>i.Ordinal).Distinct().Count()!=v.Items.Count)
                throw new InvalidDataException("mobile_weapon_supply_owner_or_version");
            var operations=new HashSet<string>(StringComparer.Ordinal);
            if(MobileIronSpearPolicy.Find(state,id) is {} oldSpear)operations.Add(oldSpear.Grant.OperationId);
            foreach(var i in v.Items)
            {
                var entry=MobileWeaponSupplyCatalog.FindOrdinal(i.Ordinal);
                if(entry is null||i.Type!=entry.Type||i.Guid!=MobileWeaponSupplyCatalog.WireGuid(id,i.Ordinal)||i.Serial!=i.Guid||
                    i.BagSlot is <-1 or >=64 or 6 or 7||i.Grant is not {} g||!MobilePracticeSkillPolicy.ValidOperation(g.OperationId)||
                    !operations.Add(g.OperationId)||g.SourceNpc!=24849||g.SourceCreation<=0||
                    string.IsNullOrEmpty(g.MovementSession)||g.MovementSession.Length>128||
                    g.AcceptedMs<player.CreatedUtc.ToUnixTimeMilliseconds()||g.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
                    g.ActorRevision<1||g.ActorRevision>actor.Revision||g.PlayerRevision<1||g.PlayerRevision>player.Revision||g.PreviewRevision<1||g.PreviewRevision>preview.Revision)
                    throw new InvalidDataException("mobile_weapon_supply_identity_or_receipt");
            }
            var bag=MobileEquipmentExchangePolicy.Bag(state,id);var equipped=MobileEquipmentExchangePolicy.Equipped(state,id);
            if(bag.Any(i=>i.Slot is 6 or 7)||bag.Select(i=>i.Slot).Distinct().Count()!=bag.Count||
                equipped.Select(i=>i.Slot).Distinct().Count()!=equipped.Count)
                throw new InvalidDataException("mobile_weapon_supply_location_conflict");
        }
    }
    internal static ItemProp Prop(uint owner,StoredMobileWeaponSupply item)=>new(){Guid=item.Guid,SerialNumber=item.Serial,TypeId=item.Type,
        Count=1,Owner=owner,Creator=owner,Status=0};
    internal static void StageClaim(OnlineState next,uint id,int generation,uint type,MobileIronSpearGrant grant)
    {
        var entry=MobileWeaponSupplyCatalog.FindType(type)??throw new InvalidOperationException("mobile_weapon_supply_type");
        MobileWeaponSupplyCatalog.RequireCharacterDomain(next.Characters.Keys,next.NextCharacterId);
        if(Find(next,id,type) is not null)throw new InvalidOperationException("mobile_weapon_supply_already_owned");
        if(!next.AdventurePlayers.TryGetValue(id,out var player)||player.CharacterGeneration!=generation||
            !next.MobileEquipmentPreviews.TryGetValue(id,out var preview)||preview.Generation!=generation)
            throw new InvalidOperationException("mobile_weapon_supply_owner");
        if(preview.Bag[6]!=0||preview.Bag[7]!=0)throw new InvalidOperationException("mobile_weapon_supply_reserved_slots_occupied");
        uint wire=MobileWeaponSupplyCatalog.WireGuid(id,entry.Ordinal);
        if(!MobileIronSpearPolicy.GuidAvailable(next,wire)||!GuidAvailable(next,wire))throw new InvalidOperationException("mobile_weapon_supply_wire_collision");
        int cell=MobileEquipmentExchangePolicy.FreeBagCell(next,id,preferEight:true);if(cell<0)throw new InvalidOperationException("mobile_weapon_supply_bag_full");
        var v=Find(next,id)??new(){Version=MobileWeaponSupplyCatalog.StorageVersion,Policy=MobileWeaponSupplyCatalog.Policy,SourceSha256=MobileWeaponSupplyCatalog.SourceSha256,Character=id,Generation=generation,Revision=0};
        next.MobileWeaponSupplies??=[];
        next.MobileWeaponSupplies[id]=v with{Revision=checked(v.Revision+1),Items=[..v.Items,new(entry.Ordinal,type,wire,wire,cell,grant)]};
        Validate(next);
    }
}

// One finite combined inventory coordinator and swapper, shared by legacy
// single-spear requests and new catalog requests. No per-weapon transaction.
internal static class MobileEquipmentExchangePolicy
{
    internal static bool HasOwner(OnlineState state,uint id)=>MobileIronSpearPolicy.Find(state,id) is not null||MobileWeaponSupplyPolicy.Find(state,id) is not null;
    internal static List<ItemInSlot> Bag(OnlineState state,uint id)
    {
        var items=MobileEquipmentPreviewPolicy.Bag(state.MobileEquipmentPreviews[id]);
        if(MobileIronSpearPolicy.Find(state,id) is {BagSlot:>=0} spear)items.Add(new(){Slot=(uint)spear.BagSlot,Item=MobileIronSpearPolicy.Prop(spear)});
        if(MobileWeaponSupplyPolicy.Find(state,id) is {} v)foreach(var item in v.Items.Where(i=>i.BagSlot>=0))items.Add(new(){Slot=(uint)item.BagSlot,Item=MobileWeaponSupplyPolicy.Prop(id,item)});
        return items.OrderBy(x=>x.Slot).ToList();
    }
    internal static List<ItemInSlot> Equipped(OnlineState state,uint id)
    {
        var items=MobileEquipmentPreviewPolicy.Equipped(state.MobileEquipmentPreviews[id]);
        if(MobileIronSpearPolicy.Find(state,id) is {BagSlot:-1} spear)items.Add(new(){Slot=10,Item=MobileIronSpearPolicy.Prop(spear)});
        if(MobileWeaponSupplyPolicy.Find(state,id) is {} v)foreach(var item in v.Items.Where(i=>i.BagSlot==-1))items.Add(new(){Slot=10,Item=MobileWeaponSupplyPolicy.Prop(id,item)});
        return items.OrderBy(x=>x.Slot).ToList();
    }
    // Rebuilt wire storage uses equipment slot10. Original GS native equipSlot2
    // is a separate namespace and is only constructed after resolving this ItemProp.
    // This single authoritative combined view includes the old six items and all sidecars.
    internal static ItemProp? CurrentWeapon(OnlineState state,uint id)=>
        Equipped(state,id).Where(entry=>entry.Slot==10).Select(entry=>entry.Item).SingleOrDefault();
    internal static int FreeBagCell(OnlineState state,uint id,uint requested=uint.MaxValue,bool preferEight=false)
    {
        var occupied=Bag(state,id).Select(i=>i.Slot).ToHashSet();
        if(requested!=uint.MaxValue)return requested<64&&requested is not(6 or 7)&&!occupied.Contains(requested)?(int)requested:-1;
        var cells=preferEight?Enumerable.Range(8,56).Concat(Enumerable.Range(0,6)):Enumerable.Range(0,64);
        return cells.FirstOrDefault(i=>i is not(6 or 7)&&!occupied.Contains((uint)i),-1);
    }
    internal static (uint Equipment,uint Bag) StageSwap(OnlineState next,uint id,uint sourceSlot,uint targetSlot,bool equip)
    {
        if(!HasOwner(next,id))throw new InvalidOperationException("mobile_equipment_exchange_owner");
        var preview=next.MobileEquipmentPreviews[id];uint equipmentSlot,bagSlot;
        var source=(equip?Bag(next,id):Equipped(next,id)).SingleOrDefault(i=>i.Slot==sourceSlot)??throw new InvalidDataException("mobile_equipment_source_slot");
        if(equip)
        {
            equipmentSlot=source.Item.TypeId==MobileIronSpearPolicy.Type||MobileWeaponSupplyCatalog.FindType(source.Item.TypeId) is not null?10u:MobileEquipmentPreviewPolicy.Slot(source.Item.TypeId);
            bagSlot=sourceSlot;
            if(targetSlot!=uint.MaxValue&&targetSlot!=equipmentSlot+1)throw new InvalidDataException("mobile_equipment_target_slot");
            var displaced=Equipped(next,id).SingleOrDefault(i=>i.Slot==equipmentSlot);
            Remove(source.Item);if(displaced is not null)Remove(displaced.Item);
            Place(source.Item,-1,equipmentSlot);if(displaced is not null)Place(displaced.Item,checked((int)bagSlot),equipmentSlot);
        }
        else
        {
            equipmentSlot=sourceSlot;int cell=FreeBagCell(next,id,targetSlot);if(cell<0)throw new InvalidDataException("mobile_equipment_target_bag");bagSlot=(uint)cell;
            Remove(source.Item);Place(source.Item,cell,equipmentSlot);
        }
        preview.Revision=checked(preview.Revision+1);
        if(MobileIronSpearPolicy.Find(next,id) is {} spear)next.MobileIronSpears![id]=spear with{Revision=checked(spear.Revision+1)};
        if(MobileWeaponSupplyPolicy.Find(next,id) is {} supply)next.MobileWeaponSupplies![id]=supply with{Revision=checked(supply.Revision+1)};
        MobileEquipmentPreviewPolicy.Validate(next);MobileIronSpearPolicy.Validate(next);MobileWeaponSupplyPolicy.Validate(next);
        return(equipmentSlot,bagSlot);
        void Remove(ItemProp item)
        {
            if(preview.Items.Any(i=>i.Guid==item.Guid))
            {for(int i=0;i<preview.Bag.Length;i++)if(preview.Bag[i]==item.Guid)preview.Bag[i]=0;foreach(uint slot in preview.Equipment.Where(x=>x.Value==item.Guid).Select(x=>x.Key).ToArray())preview.Equipment.Remove(slot);}
            // Sidecar records retain their old location only inside this private
            // proposal until Place; no validation/persistence occurs in between.
        }
        void Place(ItemProp item,int cell,uint slot)
        {
            if(preview.Items.Any(i=>i.Guid==item.Guid))
            {if(cell<0)preview.Equipment.Add(slot,item.Guid);else preview.Bag[cell]=item.Guid;return;}
            if(MobileIronSpearPolicy.Find(next,id) is {} old&&old.Guid==item.Guid)
            {next.MobileIronSpears![id]=old with{BagSlot=cell};return;}
            var v=MobileWeaponSupplyPolicy.Find(next,id)??throw new InvalidDataException("mobile_equipment_exchange_item");
            int index=v.Items.FindIndex(i=>i.Guid==item.Guid);if(index<0)throw new InvalidDataException("mobile_equipment_exchange_item");
            v.Items[index]=v.Items[index] with{BagSlot=cell};
        }
    }
}

internal sealed partial class BusinessStore
{
    internal bool MobileWeaponSupplyEnabled{get;private set;}
    internal void ConfigureMobileWeaponSupplies(bool enabled)
    {
        if(!enabled&&State.MobileWeaponSupplies is not null)throw new InvalidDataException("mobile_weapon_supply_capability_required_for_save");
        if(enabled)
        {
            if(!MobileIronSpearEnabled||!MobileEquipmentPreviewEnabled)throw new InvalidDataException("mobile_weapon_supply_requires_iron_spear");
            MobileWeaponSupplyCatalog.RequireCharacterDomain(State.Characters.Keys,State.NextCharacterId);
        }
        MobileWeaponSupplyPolicy.Validate(State);MobileWeaponSupplyEnabled=enabled;
    }
    internal T CommitMobileEquipmentExchange<T>(uint character,int generation,Func<OnlineState,T> stage,Action validateOwner)
    {
        if(!MobileIronSpearEnabled||!MobileEquipmentPreviewEnabled||HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted)
            throw new InvalidOperationException("mobile_iron_spear_transition_disabled_or_pending");
        if(State.MobileWeaponSupplies is not null&&!MobileWeaponSupplyEnabled)throw new InvalidOperationException("mobile_weapon_supply_capability_required_for_save");
        if(MobileWeaponSupplyEnabled)MobileWeaponSupplyCatalog.RequireCharacterDomain(State.Characters.Keys,State.NextCharacterId);
        validateOwner();
        if(MobileEquipmentCombatEnabled&&State.MobileMetricRecords.GetValueOrDefault(character)?.PracticeSkill?.Casts.LastOrDefault()?.Status=="pending")
            throw new InvalidOperationException("mobile_equipment_combat_cast_pending");
        if(!State.AdventurePlayers.TryGetValue(character,out var owner)||owner.CharacterGeneration!=generation)
            throw new InvalidOperationException("mobile_iron_spear_owner");
        string before=Jianxia2.BusinessHost.ActiveSkills.PreparedWholeTransition.Fingerprint(State);var next=CloneMetricState();var result=stage(next);
        if(next.MobileWeaponSupplies is not null&&!MobileWeaponSupplyEnabled)throw new InvalidOperationException("mobile_weapon_supply_transition_disabled");
        MobileEquipmentPreviewPolicy.Validate(next);MobileIronSpearPolicy.Validate(next);MobileWeaponSupplyPolicy.Validate(next);
        MobileWeaponInstancePolicy.RequireCapability(next,MobileWeaponInstanceEnabled);
        try
        {
            WritePreparedWholeTransition(next,before,validateOwner);
            // One durable replacement precedes publishing every participating
            // owner section. No independent per-weapon half-commit is possible.
            State.MobileEquipmentPreviews[character]=next.MobileEquipmentPreviews[character];
            State.MobileIronSpears=next.MobileIronSpears;State.MobileWeaponSupplies=next.MobileWeaponSupplies;State.MobileWeaponInstances=next.MobileWeaponInstances;
            CompletePreparedWholePublication();return result;
        }
        catch
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)LatchWholeTransitionRecoveryRequired();
            else CompletePreparedWholePublication();
            throw;
        }
    }
}
