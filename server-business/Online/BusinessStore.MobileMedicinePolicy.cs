using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal static class MobileMedicinePolicy
{
    internal const string Id="new-mobile-wuchang99-source60-normal-pk0-override0-v1";
    internal static readonly string ProfileSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Id+"|NEW:pk5fd8=0;pk5ff0=0;override68f4=0;dynamic-disabled=none;special-status=none;required-level=0;grant99-once;wire34511-slot6;source-grade7;cooldown1080-normal-skipped|"+MobileMedicineSource.Sha256))).ToLowerInvariant();
    internal const int InventorySlot=0,MaximumUses=99;
    internal const uint WireSlot=6,DisplayType=34511;
    internal static uint WireGuid(uint id)
    {
        if(id is 0 or >=0x80000000u)throw new InvalidDataException("mobile_medicine_identity_domain");
        return 0x80000000u|id;
    }
    internal static bool ItemShape(StoredAdventureItem item)=>item is not null&&item.InstanceId==1&&item.Generation==1&&
        item.Genre==1&&item.Detail==0&&item.Particular==45&&item.Name=="无常散"&&item.Weight==0&&
        item.RequiredLevel==0&&item.EquipmentSlot==0&&item.SourceCatalogSha256==MobileMedicineSource.Sha256&&item.Quantity is >=1 and <=99;
    internal static int Remaining(StoredMobileMedicine value)=>99-value.Uses.Count;
    internal static bool InventoryEligible(OnlineState state,uint id)
    {
        try{ValidatePlayer(state,id);return true;}
        catch(InvalidDataException){return false;}
    }
    internal static void Validate(OnlineState state)
    {
        foreach(var (id,metric) in state.MobileMetricRecords)
            if(metric?.Medicine is not null)ValidatePlayer(state,id);
    }
    private static void ValidatePlayer(OnlineState state,uint id)
    {
        if(!state.MobileMetricRecords.TryGetValue(id,out var metric)||metric.Medicine is not {} value||
            !state.AdventurePlayers.TryGetValue(id,out var p)||!state.Gameplay.Actors.TryGetValue(id,out var a)||
            value.Policy!=Id||value.CharacterId!=id||value.CharacterGeneration!=p.CharacterGeneration||
            metric.CharacterGeneration!=p.CharacterGeneration||value.SourceSha256!=MobileMedicineSource.Sha256||value.ProfileSha256!=ProfileSha256||value.SourceGrade!=7||
            metric.GrowthPolicy!=MobileMetricGrowthPolicy.Id||metric.PracticeSkill is null||a.Level!=2||a.Economy?.Cash!=0||
            value.Grant is not {} grant||value.Uses is not{Count:<=MaximumUses})
            throw new InvalidDataException("mobile_medicine_owner");
        if(!MobilePracticeSkillPolicy.ValidOperation(grant.OperationId)||grant.AcceptedMs<p.CreatedUtc.ToUnixTimeMilliseconds()||grant.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||
            grant.AcceptedMs<metric.PracticeSkill.Learning.LearnedMs||grant.InstanceId!=1||grant.Generation!=1||
            grant.InventorySlot!=InventorySlot||grant.WireSlot!=WireSlot||grant.WireGuid!=WireGuid(id)||grant.Quantity!=99)
            throw new InvalidDataException("mobile_medicine_grant");
        MobilePracticeSkillPolicy.RequireSupplyContact(grant.Contact);
        Revision(grant.PlayerRevision,grant.ActorRevision,grant.MetricRevision,p,a.Revision,metric);
        foreach(var preview in state.MobileEquipmentPreviews.Values)
            if(preview.Items.Any(i=>i.Guid>=0x80000000u))throw new InvalidDataException("mobile_medicine_preview_namespace");
        if(!state.MobileEquipmentPreviews.TryGetValue(id,out var ownPreview)||ownPreview.Generation!=p.CharacterGeneration||
            ownPreview.Bag.Length!=64||ownPreview.Bag[WireSlot]!=0)
            throw new InvalidDataException("mobile_medicine_wire_slot_reserved");
        long time=grant.AcceptedMs,pr=grant.PlayerRevision,ar=grant.ActorRevision,mr=grant.MetricRevision;
        var operations=new HashSet<string>(StringComparer.Ordinal){grant.OperationId};
        for(int index=0;index<value.Uses.Count;index++)
        {
            var use=value.Uses[index];
            if(use is null||use.Sequence!=index+1L||!MobilePracticeSkillPolicy.ValidOperation(use.OperationId)||!operations.Add(use.OperationId)||
                use.AcceptedMs<time||use.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||use.InstanceId!=grant.InstanceId||use.Generation!=grant.Generation||
                use.QuantityBefore!=99-index||use.QuantityAfter!=98-index||use.MaxMp!=100||use.MpBefore is <0 or >=100||
                use.MpAfter!=MobileMedicineSource.RestoreMana(use.MpBefore,use.MaxMp)||use.CooldownUntilMs!=use.AcceptedMs||use.AppliedCooldown!=0||
                use.PlayerRevision<=pr||use.ActorRevision<=ar||use.MetricRevision<=mr)
                throw new InvalidDataException("mobile_medicine_use_receipt");
            Revision(use.PlayerRevision,use.ActorRevision,use.MetricRevision,p,a.Revision,metric);
            time=use.AcceptedMs;pr=use.PlayerRevision;ar=use.ActorRevision;mr=use.MetricRevision;
        }
        var inventory=p.Inventory;int remaining=Remaining(value);
        if(inventory.Version!=1||inventory.NextInstanceId!=2||inventory.Equipment.Count!=0||inventory.StorageSlots is not null||
            inventory.BagSlots.Count!=AdventureInitialPolicy.BagWidth*AdventureInitialPolicy.BagHeight||
            inventory.Items.Count!=(remaining>0?1:0)||inventory.BagSlots.Where((_,i)=>i!=InventorySlot).Any(v=>v!=0)||
            inventory.BagSlots[InventorySlot]!=(remaining>0?1:0)||
            remaining>0&&(!inventory.Items.TryGetValue(1,out var item)||!ItemShape(item)||item.Quantity!=remaining))
            throw new InvalidDataException("mobile_medicine_inventory_balance");
    }
    private static void Revision(long pr,long ar,long mr,StoredAdventurePlayer p,long actorRevision,StoredMobileMetric metric)
    {
        if(pr<2||pr>p.Revision||ar<2||ar>actorRevision||mr<2||mr>metric.Revision)
            throw new InvalidDataException("mobile_medicine_receipt_revision");
    }
}
