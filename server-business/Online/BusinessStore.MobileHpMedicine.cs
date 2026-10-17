using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    internal bool MobileHpMedicineEnabled {get;private set;}
    private MobileHpMedicineDefinition? _mobileHpMedicineDefinition;
    internal void ConfigureMobileHpMedicine(bool enabled,MobileHpMedicineDefinition? definition=null)
    {
        if(enabled&&(!MobileMedicineEnabled||definition!=new MobileHpMedicineDefinition(1,0,42,"续命丹",0,1,99,7,3240,199,60,MobileHpMedicineSource.Sha256)))
            throw new InvalidOperationException("mobile_medicine_actual_source_required");
        MobileHpMedicineEnabled=enabled;_mobileHpMedicineDefinition=enabled?definition:null;
    }
    private StoredMobileMetric RequireMobileHpMedicineProposal(OnlineState next,uint id,int generation,long now)
    {
        if(!MobileHpMedicineEnabled||_mobileHpMedicineDefinition is null)throw new InvalidOperationException("mobile_hp_medicine_disabled");
        return RequireMobileMedicineProposal(next,id,generation,now);
    }
    private static void PublishMobileHpMedicineProposal(OnlineState next,uint id,StoredMobileMetric m,
        StoredMobileHpMedicine value,(long Player,long Actor,long Metric) r,int? health=null)
    {
        var p=next.AdventurePlayers[id];p.Revision=r.Player;next.Gameplay.Actors[id].Revision=r.Actor;
        if(health is {} hp)p.Hp=hp;
        next.MobileMetricRecords[id]=m with{Revision=r.Metric,HpMedicine=value,Resources=health is {} h?m.Resources with{Hp=h}:m.Resources};
        MobileMedicinePolicy.Validate(next);MobilePracticeSkillPolicy.Validate(next);
    }
    internal MobileMedicineGrantReceipt StageMobileHpMedicineGrant(OnlineState next,uint id,int generation,
        string operationId,long now,MobilePracticeSupplyContact contact)
    {
        var m=RequireMobileHpMedicineProposal(next,id,generation,now);
        if(m.HpMedicine is not null)throw new InvalidOperationException("mobile_medicine_already_claimed");
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId))throw new InvalidDataException("mobile_medicine_operation");
        MobilePracticeSkillPolicy.RequireSupplyContact(contact);
        if(now<m.PracticeSkill!.Learning.LearnedMs)throw new InvalidDataException("mobile_medicine_clock");
        var inventory=next.AdventurePlayers[id].Inventory;
        uint wire=MobileHpMedicinePolicy.WireGuid(id);
        long instance=MobileMedicineInventoryPolicy.RequireGrantSlot(next,id,MobileHpMedicinePolicy.InventorySlot,MobileHpMedicinePolicy.WireSlot,wire);
        var r=MobileMedicineNextRevisions(next,id,m);
        var grant=new MobileMedicineGrantReceipt(operationId,now,contact,instance,1,MobileHpMedicinePolicy.InventorySlot,MobileHpMedicinePolicy.WireSlot,wire,99,r.Player,r.Actor,r.Metric);
        // RequiredLevel0 is explicit NEW unrestricted host metadata. Original7
        // remains SourceGrade and is not an equipment/player-level requirement.
        inventory.Items.Add(instance,new StoredAdventureItem{InstanceId=instance,Generation=1,Genre=1,Detail=0,Particular=42,
            Name="续命丹",Quantity=99,Weight=0,RequiredLevel=0,EquipmentSlot=0,SourceCatalogSha256=MobileHpMedicineSource.Sha256});
        inventory.NextInstanceId=checked(instance+1);inventory.BagSlots[MobileHpMedicinePolicy.InventorySlot]=instance;
        var ledger=new StoredMobileHpMedicine(MobileHpMedicinePolicy.Id,id,generation,MobileHpMedicineSource.Sha256,
            MobileHpMedicinePolicy.ProfileSha256,7,grant,[]);
        PublishMobileHpMedicineProposal(next,id,m,ledger,r);
        return grant;
    }
    internal MobileHpMedicineUseReceipt StageMobileHpMedicineUse(OnlineState next,uint id,int generation,
        long instanceId,int itemGeneration,string operationId,long now,int expectedHp,int maxHp)
    {
        var m=RequireMobileHpMedicineProposal(next,id,generation,now);
        var ledger=m.HpMedicine??throw new InvalidOperationException("mobile_medicine_unclaimed");
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||operationId==ledger.Grant.OperationId||ledger.Uses.Any(u=>u.OperationId==operationId))
            throw new InvalidDataException("mobile_medicine_operation");
        if(now<ledger.Grant.AcceptedMs||ledger.Uses.LastOrDefault() is {} last&&now<last.AcceptedMs)
            throw new InvalidDataException("mobile_medicine_clock");
        if(ledger.Uses.Count>=MobileHpMedicinePolicy.MaximumUses)throw new InvalidOperationException("mobile_medicine_exhausted");
        if(instanceId!=ledger.Grant.InstanceId||itemGeneration!=ledger.Grant.Generation||
            !next.AdventurePlayers[id].Inventory.Items.TryGetValue(instanceId,out var item)||!MobileHpMedicinePolicy.ItemShape(item))
            throw new InvalidOperationException("mobile_medicine_item_identity");
        if(next.AdventurePlayers[id].Hp!=expectedHp||next.AdventurePlayers[id].MaxHp!=maxHp||
            m.Resources.Hp!=expectedHp||m.Resources.MaxHp!=maxHp)throw new InvalidOperationException("mobile_medicine_health_stale");
        int after=MobileHpMedicineSource.RestoreLife(expectedHp,maxHp);var r=MobileMedicineNextRevisions(next,id,m);
        // Original positive3240 is skipped for the explicitly NEW non-PK,
        // override0/no-special-state profile. There is no fabricated180s timer.
        var use=new MobileHpMedicineUseReceipt(ledger.Uses.Count+1L,operationId,now,instanceId,itemGeneration,
            item.Quantity,item.Quantity-1,expectedHp,maxHp,after,now,0,r.Player,r.Actor,r.Metric);
        item.Quantity--;
        if(item.Quantity==0)
        {
            var inventory=next.AdventurePlayers[id].Inventory;
            inventory.Items.Remove(instanceId);inventory.BagSlots[MobileHpMedicinePolicy.InventorySlot]=0;
        }
        PublishMobileHpMedicineProposal(next,id,m,ledger with{Uses=ledger.Uses.Append(use).ToArray()},r,after);
        return use;
    }
}
