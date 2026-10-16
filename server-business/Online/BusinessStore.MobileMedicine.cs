using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    internal bool MobileMedicineEnabled {get;private set;}
    private MobileMedicineDefinition? _mobileMedicineDefinition;
    internal void ConfigureMobileMedicine(bool enabled,MobileMedicineDefinition? definition=null)
    {
        if(enabled&&(!MobilePracticeEnabled||definition!=new MobileMedicineDefinition(1,0,45,"无常散",0,1,99,7,1080,198,60,MobileMedicineSource.Sha256)))
            throw new InvalidOperationException("mobile_medicine_actual_source_required");
        MobileMedicineEnabled=enabled;_mobileMedicineDefinition=enabled?definition:null;
    }
    private StoredMobileMetric RequireMobileMedicineProposal(OnlineState next,uint id,int generation,long now)
    {
        if(!MobileMedicineEnabled||_mobileMedicineDefinition is null)throw new InvalidOperationException("mobile_medicine_disabled");
        var m=RequireMobilePracticeProposal(next,id,generation,now);
        if(m.PracticeSkill is null||MobilePlayerDeathPolicy.IsDead(m)||m.Resources.Hp<=0||m.PracticeSkill.Casts.LastOrDefault()?.Status=="pending")
            throw new InvalidOperationException("mobile_medicine_alive_no_pending_required");
        var skill=m.PracticeSkill;
        if(now<skill.Learning.LearnedMs||skill.SecondLearning is {} second&&now<second.LearnedMs||
            skill.FuhuLearning is {} fuhu&&now<fuhu.LearnedMs||skill.WenshuLearning is {} wenshu&&now<wenshu.LearnedMs||
            skill.Supplies?.Any(x=>now<x.AcceptedMs)==true||skill.Casts.Any(c=>now<c.AcceptedMs||
                c.Impacts.Any(i=>now<i.ResolvedMs)||c.MissileLedger?.Events.Any(e=>now<e.AcceptedMs)==true))
            throw new InvalidDataException("mobile_medicine_clock");
        MobilePracticeSkillPolicy.Validate(next);
        MobileMedicinePolicy.Validate(next);
        return m;
    }
    private static (long Player,long Actor,long Metric) MobileMedicineNextRevisions(OnlineState next,uint id,StoredMobileMetric m)
    {
        var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        if(p.Revision>=AdventureInitialPolicy.MaximumRevision||m.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
            throw new InvalidOperationException("mobile_medicine_revision_capacity");
        return(p.Revision+1,a.Revision+1,m.Revision+1);
    }
    private static void PublishMobileMedicineProposal(OnlineState next,uint id,StoredMobileMetric m,
        StoredMobileMedicine value,(long Player,long Actor,long Metric) revisions,int? mana=null)
    {
        next.AdventurePlayers[id].Revision=revisions.Player;next.Gameplay.Actors[id].Revision=revisions.Actor;
        next.MobileMetricRecords[id]=m with{Revision=revisions.Metric,Medicine=value,
            Resources=mana is {} mp?m.Resources with{Mp=mp}:m.Resources};
        MobileMedicinePolicy.Validate(next);MobilePracticeSkillPolicy.Validate(next);
    }
    internal MobileMedicineGrantReceipt StageMobileMedicineGrant(OnlineState next,uint id,int generation,
        string operationId,long now,MobilePracticeSupplyContact contact)
    {
        var m=RequireMobileMedicineProposal(next,id,generation,now);
        if(m.Medicine is not null)throw new InvalidOperationException("mobile_medicine_already_claimed");
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId))throw new InvalidDataException("mobile_medicine_operation");
        MobilePracticeSkillPolicy.RequireSupplyContact(contact);
        if(now<m.PracticeSkill!.Learning.LearnedMs)throw new InvalidDataException("mobile_medicine_clock");
        var inventory=next.AdventurePlayers[id].Inventory;
        if(inventory.Version!=1||inventory.NextInstanceId!=1||inventory.Items.Count!=0||inventory.Equipment.Count!=0||
            inventory.StorageSlots is not null||inventory.BagSlots.Any(x=>x!=0))
            throw new InvalidOperationException("mobile_medicine_fresh_inventory_required");
        if(!next.MobileEquipmentPreviews.TryGetValue(id,out var preview)||preview.Generation!=generation||preview.Bag.Length!=64||preview.Bag[MobileMedicinePolicy.WireSlot]!=0)
            throw new InvalidOperationException("mobile_medicine_wire_slot_occupied");
        uint wire=MobileMedicinePolicy.WireGuid(id);
        foreach(var value in next.MobileEquipmentPreviews.Values)
            if(value.Items.Any(item=>item.Guid>=0x80000000u))throw new InvalidDataException("mobile_medicine_preview_namespace");
        var r=MobileMedicineNextRevisions(next,id,m);
        var grant=new MobileMedicineGrantReceipt(operationId,now,contact,1,1,MobileMedicinePolicy.InventorySlot,MobileMedicinePolicy.WireSlot,wire,99,r.Player,r.Actor,r.Metric);
        // RequiredLevel0 is explicit NEW unrestricted host metadata. Original7
        // remains SourceGrade and is not an equipment/player-level requirement.
        inventory.Items.Add(1,new StoredAdventureItem{InstanceId=1,Generation=1,Genre=1,Detail=0,Particular=45,
            Name="无常散",Quantity=99,Weight=0,RequiredLevel=0,EquipmentSlot=0,SourceCatalogSha256=MobileMedicineSource.Sha256});
        inventory.NextInstanceId=2;inventory.BagSlots[MobileMedicinePolicy.InventorySlot]=1;
        var ledger=new StoredMobileMedicine(MobileMedicinePolicy.Id,id,generation,MobileMedicineSource.Sha256,
            MobileMedicinePolicy.ProfileSha256,7,grant,[]);
        PublishMobileMedicineProposal(next,id,m,ledger,r);
        return grant;
    }
    internal MobileMedicineUseReceipt StageMobileMedicineUse(OnlineState next,uint id,int generation,
        long instanceId,int itemGeneration,string operationId,long now,int expectedMp,int maxMp)
    {
        var m=RequireMobileMedicineProposal(next,id,generation,now);
        var ledger=m.Medicine??throw new InvalidOperationException("mobile_medicine_unclaimed");
        if(!MobilePracticeSkillPolicy.ValidOperation(operationId)||operationId==ledger.Grant.OperationId||ledger.Uses.Any(u=>u.OperationId==operationId))
            throw new InvalidDataException("mobile_medicine_operation");
        if(now<ledger.Grant.AcceptedMs||ledger.Uses.LastOrDefault() is {} last&&now<last.AcceptedMs)
            throw new InvalidDataException("mobile_medicine_clock");
        if(ledger.Uses.Count>=MobileMedicinePolicy.MaximumUses)throw new InvalidOperationException("mobile_medicine_exhausted");
        if(instanceId!=ledger.Grant.InstanceId||itemGeneration!=ledger.Grant.Generation||
            !next.AdventurePlayers[id].Inventory.Items.TryGetValue(instanceId,out var item)||!MobileMedicinePolicy.ItemShape(item))
            throw new InvalidOperationException("mobile_medicine_item_identity");
        if(m.Resources.Mp!=expectedMp||m.Resources.MaxMp!=maxMp)throw new InvalidOperationException("mobile_medicine_mana_stale");
        int after=MobileMedicineSource.RestoreMana(expectedMp,maxMp);var r=MobileMedicineNextRevisions(next,id,m);
        // Original positive1080 is skipped for the explicitly NEW non-PK,
        // override0/no-special-state profile. There is no fabricated60s timer.
        var use=new MobileMedicineUseReceipt(ledger.Uses.Count+1L,operationId,now,instanceId,itemGeneration,
            item.Quantity,item.Quantity-1,expectedMp,maxMp,after,now,0,r.Player,r.Actor,r.Metric);
        item.Quantity--;
        if(item.Quantity==0)
        {
            var inventory=next.AdventurePlayers[id].Inventory;
            inventory.Items.Remove(instanceId);inventory.BagSlots[MobileMedicinePolicy.InventorySlot]=0;
        }
        PublishMobileMedicineProposal(next,id,m,ledger with{Uses=ledger.Uses.Append(use).ToArray()},r,after);
        return use;
    }
}
