using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal static class MobileHpMedicinePolicy
{
    internal const string Id="new-mobile-xuming99-source60-normal-pk0-override0-attr9b0-v1";
    internal static readonly string ProfileSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(Id+"|NEW:pk5fd8=0;pk5ff0=0;override68f4=0;dynamic-disabled=none;special-status=none;required-level=0;grant99-once;wire34501-slot7;source-grade7;cooldown3240-normal-skipped;attr9b0|"+MobileHpMedicineSource.Sha256))).ToLowerInvariant();
    internal const int InventorySlot=1,MaximumUses=99;
    internal const uint WireSlot=7,DisplayType=34501;
    internal static uint WireGuid(uint id)
    {
        if(id is 0 or >=0x40000000u)throw new InvalidDataException("mobile_medicine_identity_domain");
        return 0xc0000000u|id;
    }
    internal static bool ItemShape(StoredAdventureItem item)
    {
        if(item is null||item.InstanceId is <1 or >2||item.Generation!=1)return false;
        var d=MobileHpMedicineSource.Definition;
        return item.Genre==d.Genre&&item.Detail==d.Detail&&item.Particular==d.Particular&&item.Name==d.Name&&item.Weight==d.Weight&&
            item.RequiredLevel==0&&item.EquipmentSlot==0&&item.SourceCatalogSha256==d.SourceSha256&&
            item.Quantity>=1&&item.Quantity<=MaximumUses&&item.Quantity<=d.MaximumStack;
    }
    // Pure construction only: caller must establish owner, contact, once-only receipt,
    // free slot and wire identity before inserting this item into the proposal.
    internal static StoredAdventureItem CreateGrantedItem(long instance)
    {
        if(instance is <1 or >2)throw new InvalidOperationException("mobile_medicine_instance_domain");
        var d=MobileHpMedicineSource.Definition;
        if(d.MaximumStack<MaximumUses)throw new InvalidDataException("mobile_medicine_source_stack_capacity");
        return new(){InstanceId=instance,Generation=1,Genre=d.Genre,Detail=d.Detail,Particular=d.Particular,
            Name=d.Name,Quantity=MaximumUses,Weight=d.Weight,RequiredLevel=0,EquipmentSlot=0,SourceCatalogSha256=d.SourceSha256};
    }
    internal static int Remaining(StoredMobileHpMedicine value)=>99-value.Uses.Count;
    internal static void ValidatePlayer(OnlineState state,uint id)
    {
        if(!state.MobileMetricRecords.TryGetValue(id,out var metric))throw new InvalidDataException("mobile_medicine_owner");
        if(metric.HpMedicine is not {} value)return;
        if(
            !state.AdventurePlayers.TryGetValue(id,out var p)||!state.Gameplay.Actors.TryGetValue(id,out var a)||
            value.Policy!=Id||value.CharacterId!=id||value.CharacterGeneration!=p.CharacterGeneration||
            metric.CharacterGeneration!=p.CharacterGeneration||value.SourceSha256!=MobileHpMedicineSource.Sha256||value.ProfileSha256!=ProfileSha256||value.SourceGrade!=MobileHpMedicineSource.Definition.SourceGrade||
            metric.GrowthPolicy!=MobileMetricGrowthPolicy.Id||metric.PracticeSkill is null||a.Level!=2||a.Economy?.Cash!=0||
            value.Grant is not {} grant||value.Uses is not{Count:<=MaximumUses})
            throw new InvalidDataException("mobile_medicine_owner");
        if(!MobilePracticeSkillPolicy.ValidOperation(grant.OperationId)||grant.AcceptedMs<p.CreatedUtc.ToUnixTimeMilliseconds()||grant.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||
            grant.AcceptedMs<metric.PracticeSkill.Learning.LearnedMs||grant.InstanceId is <1 or >2||grant.Generation!=1||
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
                use.QuantityBefore!=99-index||use.QuantityAfter!=98-index||use.MaxHp!=100||use.HpBefore is <1 or >=100||
                use.HpAfter!=MobileHpMedicineSource.RestoreLife(use.HpBefore,use.MaxHp)||use.CooldownUntilMs!=use.AcceptedMs||use.AppliedCooldown!=0||
                use.PlayerRevision<=pr||use.ActorRevision<=ar||use.MetricRevision<=mr)
                throw new InvalidDataException("mobile_medicine_use_receipt");
            Revision(use.PlayerRevision,use.ActorRevision,use.MetricRevision,p,a.Revision,metric);
            time=use.AcceptedMs;pr=use.PlayerRevision;ar=use.ActorRevision;mr=use.MetricRevision;
        }
    }
    private static void Revision(long pr,long ar,long mr,StoredAdventurePlayer p,long actorRevision,StoredMobileMetric metric)
    {
        if(pr<2||pr>p.Revision||ar<2||ar>actorRevision||mr<2||mr>metric.Revision)
            throw new InvalidDataException("mobile_medicine_receipt_revision");
    }
}
