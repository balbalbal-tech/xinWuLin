using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// Optional independent Root inventory ledger. A missing owner is an unclaimed
// old save, not an instruction to grant inventory during load or selection.
internal sealed record StoredMobileRootMedicine
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredConfiguredMedicineV3? ConfiguredV3{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredRootMedicineExecutionV2? ExecutionV2{get;init;}
    [JsonRequired] public string PolicyId{get;init;}="";
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public uint CharacterId{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}
    [JsonRequired] public string SourceSha256{get;init;}="";
    [JsonRequired] public string ProfileSha256{get;init;}="";
    [JsonRequired] public MobileRootMedicineGrantReceipt Grant{get;init;}=null!;
    [JsonRequired] public IReadOnlyList<MobileRootMedicineUseReceipt> Uses{get;init;}=[];
}

internal static partial class MobileRootMedicinePolicy
{
    // Native status slots are not imported. These explicit NEW inputs are only
    // admitted inside the current closed Root role/status domain below.
    internal const string DomainRules="NEW-root-medicine-domain-pk5fd8=0;pk5ff0=0;override68f4=0;attr9b=0;dynamic-disabled=none;special-status=none;"+
        "actual-root-only;FightState0;Party-null;no-learned-active-combat-or-Practice-status-owner;sourceGrade7-not-level-gate";
    internal static readonly string ProfileSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
        MobileRootMedicineContract.CanonicalRules+"|"+DomainRules+"|source="+MobileMedicineSource.Sha256))).ToLowerInvariant();
    private static readonly Lazy<(ImmediateMedicineDefinition Hp,ImmediateMedicineDefinition Mp)> Source=new(()=>
    {
        var catalog=MobileImmediateMedicineCatalog.Load(Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources","usable.txt"));
        var hp=catalog.Require(1,0,42,ImmediateMedicineEffect.LifePercent);var mp=catalog.Require(1,0,45,ImmediateMedicineEffect.ManaPercent);
        if(hp.MaximumStack!=MobileRootMedicineContract.MaximumStack||mp.MaximumStack!=MobileRootMedicineContract.MaximumStack)
            throw new InvalidDataException("root_medicine_original_source");
        return(hp,mp);
    });
    internal static void ValidateSource(){_=Source.Value;}
    private static ImmediateMedicineDefinition DefinitionFor(long instance)=>MobileRootMedicineContract.IsHp(instance)?Source.Value.Hp:Source.Value.Mp;
    internal static StoredMobileRootMedicine? Find(OnlineState state,uint id)=>state.MobileMetricRecords.GetValueOrDefault(id)?.RootMedicine;
    internal static bool HasMedicine(OnlineState state,uint id)=>MobileBladeRootCombatPolicy.WorldEnabled(state)&&Find(state,id) is not null;
    internal static long Revision(OnlineState state,uint id)=>Find(state,id)?.Revision??0;
    internal static int HpUsed(OnlineState state,uint id)=>Find(state,id) is{} owner?AllUses(owner).Count(u=>MobileRootMedicineContract.IsHp(u.ItemBefore.SourceInstanceId)):0;
    internal static int MpUsed(OnlineState state,uint id)=>Find(state,id) is{} owner?AllUses(owner).Count(u=>u.ItemBefore.SourceInstanceId is 6 or 7):0;

    // Same recovered multiply-before-signed-divide source branches, with exact
    // NEW Root maxima. These are separate entries; old Max100 helpers stay closed.
    internal static int RestoreLife(int before,int maximum)
    {
        if(maximum!=105||before<1||before>=maximum)throw new InvalidOperationException("root_medicine_health_domain_or_full");
        return Source.Value.Hp.Restore(before,maximum);
    }
    internal static int RestoreMana(int before,int maximum)
    {
        if(maximum!=110||before<0||before>=maximum)throw new InvalidOperationException("root_medicine_mana_domain_or_full");
        return Source.Value.Mp.Restore(before,maximum);
    }
    internal static bool ItemShape(StoredAdventureItem? item)
    {
        if(item?.InstanceId>=10)return ConfiguredItemShape(item);
        if(item is null||item.InstanceId is <4 or >7||item.Generation!=1)return false;
        var d=DefinitionFor(item.InstanceId);
        return item.Genre==d.Genre&&item.Detail==d.Detail&&item.Particular==d.Particular&&item.Name==d.Name&&item.Weight==d.Weight&&
            item.RequiredLevel==0&&item.EquipmentSlot==0&&item.SourceCatalogSha256==d.SourceSha256&&item.Quantity>=1&&
            item.Quantity<=d.MaximumStack&&item.Quantity<=MobileRootMedicineContract.InitialQuantity(item.InstanceId);
    }
    private static StoredMobileRootMedicine Shape(OnlineState state,uint id)
    {
        var owner=Find(state,id)??throw new InvalidDataException("root_medicine_owner");
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!state.AdventurePlayers.TryGetValue(id,out var p)||
           owner.PolicyId!=MobileRootMedicineContract.PolicyId||!VersionShape(owner)||owner.CharacterId!=id||owner.Generation!=p.CharacterGeneration||
           owner.SourceSha256!=MobileMedicineSource.Sha256||owner.ProfileSha256!=ProfileSha256||
           !MobileRootMedicineContract.IsGrantValid(owner.Grant)||owner.Grant.CharacterId!=id||owner.Grant.Generation!=owner.Generation||
           owner.Uses is not{Count:<=MobileRootMedicineContract.MaximumUses}||owner.Uses.Any(u=>u is null)||owner.Revision!=1L+AllUses(owner).Count()+(owner.Version==3?1:0)||AllUses(owner).Count()>(owner.Version==3?201:200))
            throw new InvalidDataException("root_medicine_owner_shape");
        return owner;
    }
    private static int Remaining(StoredMobileRootMedicine owner,long instance)=>checked((int)MobileRootMedicineContract.InitialQuantity(instance)-AllUses(owner).Count(u=>u.ItemBefore.SourceInstanceId==instance));
    internal static int HeldStackCount(OnlineState state,uint id)
    {var owner=Shape(state,id);return Items(state,id).Length;}
    internal static MobileRootMedicineItem[] Items(OnlineState state,uint id)
    {
        if(Find(state,id) is null)return [];
        var owner=Shape(state,id);
        return owner.Grant.Items.Where(i=>Remaining(owner,i.SourceInstanceId)>0)
            .Select(i=>i with{Count=checked((uint)Remaining(owner,i.SourceInstanceId))})
            .Concat(owner.ConfiguredV3 is{} v&&ConfiguredUsed(owner)==0?new[]{v.Grant.Item}:Array.Empty<MobileRootMedicineItem>()).ToArray();
    }
    internal static void ValidateInventory(OnlineState state,uint id)
    {
        if(Find(state,id) is null)return;
        var owner=Shape(state,id);var inventory=state.AdventurePlayers[id].Inventory;
        MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(MobileTumoEquipmentPolicy.Find(state,id)??throw new InvalidDataException("root_medicine_weapon_owner"),inventory,true,Items(state,id).Select(i=>i.SourceInstanceId),ConfiguredGrant(state,id));
        ValidateConfiguredGrant(state,id,owner);
        foreach(var initial in owner.Grant.Items)
        {
            long instance=initial.SourceInstanceId;int left=Remaining(owner,instance);
            if(left<0)throw new InvalidDataException("root_medicine_inventory_underflow");
            if(left==0)
            {
                if(inventory.Items.ContainsKey(instance)||inventory.BagSlots.Contains(instance)||inventory.Equipment.Values.Contains(instance))
                    throw new InvalidDataException("root_medicine_exhausted_item");
            }
            else if(!inventory.Items.TryGetValue(instance,out var item)||!ItemShape(item)||item.Quantity!=left||
                inventory.BagSlots[(int)initial.Slot]!=instance||inventory.BagSlots.Count(v=>v==instance)!=1||inventory.Equipment.Values.Contains(instance))
                throw new InvalidDataException("root_medicine_actual_stack");
        }
    }
    internal static void Validate(OnlineState state)
    {
        MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(state),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(state));
        foreach(var (id,metric) in state.MobileMetricRecords)
        {
            if(metric?.RootMedicine is null)continue;
            var owner=Shape(state,id);var p=state.AdventurePlayers[id];var actor=state.Gameplay.Actors[id];var g=owner.Grant;
            RequireDomain(state,id,metric);
            if(metric.CharacterGeneration!=owner.Generation||g.AcceptedMs<p.CreatedUtc.ToUnixTimeMilliseconds()||g.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
               metric.Medicine is not null||metric.HpMedicine is not null)
                throw new InvalidDataException("root_medicine_grant_owner");

            var operations=new HashSet<string>(StringComparer.Ordinal){g.OperationId};
            long time=g.AcceptedMs,pr=g.PlayerRevision,ar=g.ActorRevision,mr=g.MetricRevision;
            CheckRevisions(pr,ar,mr,p.Revision,actor.Revision,metric.Revision);
            var counts=g.Items.ToDictionary(i=>i.SourceInstanceId,i=>i.Count);
            var vg=owner.ConfiguredV3?.Grant;int legacyCount=owner.Uses.Count+(owner.ExecutionV2?.Uses.Count??0);
            if(vg is not null)counts.Add(vg.Item.SourceInstanceId,1);
            var combined=AllUses(owner).ToArray();
            for(int index=0;index<combined.Length;index++)
            {
                if(vg is not null&&index==legacyCount){time=vg.AcceptedMs;pr=vg.PlayerRevision;ar=vg.ActorRevision;mr=vg.MetricRevision;}
                var u=combined[index];
                if(!MobileRootMedicineV2Contract.AnyUse(u)||u.Sequence!=index+1L+(u.PolicyVersion==3?1:0)||u.CharacterId!=id||u.Generation!=owner.Generation||
                   !operations.Add(u.OperationId)||u.AcceptedMs<time||u.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
                   u.PlayerRevision<=pr||u.ActorRevision<=ar||u.MetricRevision<=mr)
                    throw new InvalidDataException("root_medicine_use_receipt");
                var initial=vg is not null&&u.ItemBefore.SourceInstanceId==vg.Item.SourceInstanceId?vg.Item:g.Items.Single(i=>i.SourceInstanceId==u.ItemBefore.SourceInstanceId);
                if(u.Execution is{} descriptor)
                {
                    if(u.PolicyVersion==3)
                    {
                        if(vg is null||!MobileRootMedicineV3Contract.Matches(descriptor,initial,id,vg))throw new InvalidDataException("configured_medicine_receipt_binding");
                        if(initial.SourceInstanceId==vg.Item.SourceInstanceId){if(descriptor!=vg.Execution)throw new InvalidDataException("configured_medicine_receipt_archive");}
                        else ConfiguredMedicineCatalog.VerifyLegacy(descriptor);
                    }
                    else MobileMedicineDefinitionRegistry.VerifyArchived(descriptor);
                }
                var restored=u.Execution is{} effect?(u.PolicyVersion==3?MobileRootMedicineV3Contract.Apply(effect,u.HpBefore,u.MpBefore):MobileRootMedicineV2Contract.Apply(effect,u.HpBefore,u.MpBefore)):DefinitionFor(initial.SourceInstanceId).Apply(u.HpBefore,u.MaxHp,u.MpBefore,u.MaxMp);
                if(counts[initial.SourceInstanceId]==0||u.ItemBefore!=(initial with{Count=counts[initial.SourceInstanceId]})||
                   u.HpAfter!=restored.Hp||u.MpAfter!=restored.Mp)
                    throw new InvalidDataException("root_medicine_source_effect_or_quantity");
                counts[initial.SourceInstanceId]--;CheckRevisions(u.PlayerRevision,u.ActorRevision,u.MetricRevision,p.Revision,actor.Revision,metric.Revision);
                time=u.AcceptedMs;pr=u.PlayerRevision;ar=u.ActorRevision;mr=u.MetricRevision;
            }
            if(HpUsed(state,id)>100||MpUsed(state,id)>100)throw new InvalidDataException("root_medicine_bounded_supply");
            ValidateInventory(state,id);
        }
    }
    private static void CheckRevisions(long player,long actor,long metric,long currentPlayer,long currentActor,long currentMetric)
    {
        if(player<2||player>currentPlayer||actor<2||actor>currentActor||metric<2||metric>currentMetric)
            throw new InvalidDataException("root_medicine_revision");
    }
    private static StoredMobileMetric Require(OnlineState state,uint id,int generation,string operation,string requestHash,long now,string session,int map)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!MobileTumoDemoPolicy.Eligible(state,id)||
           !MobileRootMedicineContract.Scope(id,generation,session,map)||!MobileRootMedicineContract.Hash(operation)||!MobileRootMedicineContract.Hash(requestHash)||
           !state.AdventurePlayers.TryGetValue(id,out var p)||p.CharacterGeneration!=generation||!state.MobileMetricRecords.TryGetValue(id,out var m)||
           m.CharacterGeneration!=generation||MobileMetricStorePolicy.MapOf(m).MobileMapId!=map||now<p.CreatedUtc.ToUnixTimeMilliseconds()||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())
            throw new InvalidOperationException("root_medicine_owner_scope");
        ValidateSource();RequireDomain(state,id,m);Validate(state);return m;
    }
    private static void RequireDomain(OnlineState state,uint id,StoredMobileMetric m)
    {
        var actor=state.Gameplay.Actors[id];
        if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!MobileTumoDemoPolicy.Eligible(state,id)||
           actor.Travel is null||actor.Travel.FightState!=0||actor.Travel.PartyId is not null||actor.Skills.Count!=0||
           state.ActiveSkills.ContainsKey(id)||state.CombatSkills.ContainsKey(id)||m.PracticeSkill is not null||m.BasicAttack is not null||
           m.GrowthPolicy is not null||m.PlayerDeath is not null||m.Retaliations is not null||m.Medicine is not null||m.HpMedicine is not null||
           m.MedicineShortcut is not null||m.HpMedicineShortcut is not null)
            throw new InvalidOperationException("root_medicine_closed_nonpk_status_domain_required");
    }
    private static void RequireAvailable(OnlineState state,uint id,StoredMobileMetric m,long now)
    {
        if(MobileRootEnemyCombatPolicy.IsDead(m)||m.Resources.Hp<=0||state.AdventurePlayers[id].Hp<=0)
            throw new InvalidOperationException(MobileRootMedicineContract.DeadError);
        if(state.MobileTumoCasts![id].Casts.LastOrDefault() is{Status:"pending"})throw new InvalidOperationException(MobileRootMedicineContract.PendingError);
        if(m.Resources.MaxHp!=105||m.Resources.MaxMp!=110||state.AdventurePlayers[id].Hp!=m.Resources.Hp||state.AdventurePlayers[id].MaxHp!=105)
            throw new InvalidOperationException("root_medicine_actual_resource_domain");
        var owner=Find(state,id);var last=state.MobileTumoCasts![id].Casts.LastOrDefault();
        if(now<MobileTumoDemoPolicy.MaximumAcceptedMs(state,id)||now<(last?.EndedMs??0)||
           owner is not null&&(now<owner.Grant.AcceptedMs||now<LatestUseMs(owner))||
           m.RootEnemyCombat is{} enemy&&(now<(enemy.Counters.LastOrDefault()?.AcceptedMs??0)||now<(enemy.Revives.LastOrDefault()?.AcceptedMs??0)))
            throw new InvalidOperationException("root_medicine_clock_rollback");
    }
    private static (long Player,long Actor,long Metric) NextRevisions(OnlineState state,uint id,StoredMobileMetric metric)
    {
        var p=state.AdventurePlayers[id];var a=state.Gameplay.Actors[id];
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||metric.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("root_medicine_revision_capacity");
        return(p.Revision+1,a.Revision+1,metric.Revision+1);
    }
    internal static MobileRootMedicineGrantReceipt StageSupply(OnlineState next,uint id,int generation,string operation,string requestHash,
        long now,long expectedPlayerRevision,string movementSession,int mapId)
    {
        var m=Require(next,id,generation,operation,requestHash,now,movementSession,mapId);
        if(m.RootMedicine is{} existing)
        {
            if(existing.Grant.OperationId==operation)
            {if(existing.Grant.RequestHash!=requestHash)throw new InvalidOperationException("root_medicine_replay_conflict");return existing.Grant;}
            throw new InvalidOperationException(MobileRootMedicineContract.SupplyError);
        }
        RequireAvailable(next,id,m,now);
        var p=next.AdventurePlayers[id];var inventory=p.Inventory;
        if(p.Revision!=expectedPlayerRevision)throw new InvalidOperationException(MobileRootMedicineContract.StaleError);
        MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(MobileTumoEquipmentPolicy.Find(next,id)??throw new InvalidDataException("root_medicine_weapon_owner"),inventory,false,[]);
        var slots=Enumerable.Range(0,inventory.BagSlots.Count).Where(i=>inventory.BagSlots[i]==0).Take(4).ToArray();
        if(slots.Length!=4)throw new InvalidOperationException("root_medicine_four_free_slots_required");
        var r=NextRevisions(next,id,m);var rows=new MobileRootMedicineItem[4];
        for(int index=0;index<4;index++)
        {
            int instance=4+index;bool hp=MobileRootMedicineContract.IsHp(instance);uint wire=MobileRootMedicineContract.WireGuid(id,instance);
            if(MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(next),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(next)).Any(i=>i.Guid==wire||i.Serial==wire))throw new InvalidOperationException("root_medicine_wire_collision");
            rows[index]=new(instance,1,wire,wire,1,(uint)slots[index],MobileRootMedicineContract.InitialQuantity(instance),hp?34501u:34511u);
        }
        var grant=new MobileRootMedicineGrantReceipt(MobileRootMedicineContract.PolicyId,1,operation,requestHash,id,generation,movementSession,mapId,now,r.Player,r.Actor,r.Metric,rows);
        foreach(var row in rows)
        {
            var d=DefinitionFor(row.SourceInstanceId);
            inventory.Items.Add(row.SourceInstanceId,new StoredAdventureItem{InstanceId=row.SourceInstanceId,Generation=1,
                Genre=d.Genre,Detail=d.Detail,Particular=d.Particular,Name=d.Name,Quantity=(int)row.Count,Weight=d.Weight,
                RequiredLevel=0,EquipmentSlot=0,SourceCatalogSha256=d.SourceSha256});
            inventory.BagSlots[(int)row.Slot]=row.SourceInstanceId;
        }
        inventory.NextInstanceId=MobileRootWeaponExtensionPolicy.NextInstanceId(MobileTumoEquipmentPolicy.Find(next,id)??throw new InvalidDataException("root_medicine_weapon_owner"),true);
        var owner=new StoredMobileRootMedicine{PolicyId=MobileRootMedicineContract.PolicyId,Version=1,CharacterId=id,Generation=generation,Revision=1,
            SourceSha256=MobileMedicineSource.Sha256,ProfileSha256=MobileRootMedicinePolicy.ProfileSha256,Grant=grant,Uses=[]};
        Publish(next,id,m,owner,r,m.Resources);return grant;
    }
    internal static MobileRootMedicineUseReceipt StageUse(OnlineState next,uint id,int generation,string operation,string requestHash,
        long now,long expectedMedicineRevision,MobileRootMedicineItem expectedItem,int expectedHp,int maxHp,int expectedMp,int maxMp,string movementSession,int mapId)
    {
        var m=Require(next,id,generation,operation,requestHash,now,movementSession,mapId);
        var owner=m.RootMedicine??throw new InvalidOperationException("root_medicine_not_supplied");
        if(owner.Version!=1)throw new InvalidOperationException("root_medicine_v2_required");
        if(owner.Uses.FirstOrDefault(u=>u.OperationId==operation) is{} prior)
        {if(prior.RequestHash!=requestHash)throw new InvalidOperationException("root_medicine_replay_conflict");return prior;}
        if(owner.Version==3)throw new InvalidOperationException("root_medicine_v3_required");
        if(owner.Grant.OperationId==operation)throw new InvalidOperationException("root_medicine_operation_conflict");
        RequireAvailable(next,id,m,now);
        if(owner.Revision!=expectedMedicineRevision||!MobileRootMedicineContract.IsItemValid(expectedItem,id)||
           Items(next,id).SingleOrDefault(i=>i.SourceInstanceId==expectedItem.SourceInstanceId)!=expectedItem||
           m.Resources.Hp!=expectedHp||m.Resources.MaxHp!=maxHp||m.Resources.Mp!=expectedMp||m.Resources.MaxMp!=maxMp)
            throw new InvalidOperationException(MobileRootMedicineContract.StaleError);
        var definition=DefinitionFor(expectedItem.SourceInstanceId);
        if(definition.IsFull(expectedHp,maxHp,expectedMp,maxMp))throw new InvalidOperationException(MobileRootMedicineContract.FullError);
        if(owner.Uses.Count>=MobileRootMedicineContract.MaximumUses)throw new InvalidOperationException("root_medicine_exhausted");
        var (afterHp,afterMp)=definition.Apply(expectedHp,maxHp,expectedMp,maxMp);
        var r=NextRevisions(next,id,m);MobileRootMedicineItem? after=expectedItem.Count==1?null:expectedItem with{Count=expectedItem.Count-1};
        var use=new MobileRootMedicineUseReceipt(MobileRootMedicineContract.PolicyId,1,owner.Uses.Count+1L,operation,requestHash,id,generation,movementSession,mapId,now,
            owner.Revision,checked(owner.Revision+1),expectedItem,after,expectedHp,afterHp,maxHp,expectedMp,afterMp,maxMp,r.Player,r.Actor,r.Metric);
        var inventory=next.AdventurePlayers[id].Inventory;var item=inventory.Items[expectedItem.SourceInstanceId];
        item.Quantity--;
        if(item.Quantity==0){inventory.Items.Remove(item.InstanceId);inventory.BagSlots[(int)expectedItem.Slot]=0;}
        Publish(next,id,m,owner with{Revision=use.RevisionAfter,Uses=[..owner.Uses,use]},r,m.Resources with{Hp=afterHp,Mp=afterMp});return use;
    }
    private static void Publish(OnlineState next,uint id,StoredMobileMetric before,StoredMobileRootMedicine owner,
        (long Player,long Actor,long Metric) r,StoredMobileMetricResources resources)
    {
        var p=next.AdventurePlayers[id];p.Hp=resources.Hp;p.Revision=r.Player;next.Gameplay.Actors[id].Revision=r.Actor;
        next.MobileMetricRecords[id]=before with{Revision=r.Metric,RootMedicine=owner,Resources=resources};
        Validate(next);MobileTumoEquipmentPolicy.ValidatePlayer(next,id);
    }
}
