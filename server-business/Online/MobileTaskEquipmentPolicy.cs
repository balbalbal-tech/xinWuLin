using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed record StoredMobileTaskEquipmentProof(int ConditionSourceId,int NativeSlot,int InventorySlot,long InstanceId,
    int InstanceGeneration,string DefinitionIdentity,long LocationRevision);
internal static class MobileTaskEquipmentPolicy
{
    internal static StoredMobileTaskEquipmentProof? Proof(StarterStoryMobileV2Catalog catalog,IReadOnlyList<SourceItemGrantReceipt> grants,
        IReadOnlyList<SourceItemLocationReceipt> events,StarterStoryCondition condition,uint owner,int generation,long revision)
    {
        if(condition.Item is not{} key||!SourceEquipmentCatalog.Admitted(catalog.SourceItems,condition.Key,key)||!catalog.EquipmentEnabled)return null;
        var definition=catalog.SourceItems.RequireGrant(key);
        if(!SourceItemLocationContract.TryReplay(catalog.SourceItems.Grants.Values.Select(SourceItemWireProjection.Capability).ToArray(),
            grants.Select(SourceItemWireProjection.Receipt).ToArray(),events,owner,generation,revision,out var locations))throw new InvalidDataException("task_equipment_history");
        var match=grants.SingleOrDefault(g=>g.Key==key&&locations.TryGetValue(g.InstanceId,out var location)&&location.EquipmentSlot==definition.Equipment!.InventorySlot);
        if(match is null)return null;
        var locationEvent=events.LastOrDefault(e=>e.InstanceId==match.InstanceId||e.SwappedInstanceId==match.InstanceId);
        if(locationEvent is null||!locationEvent.Equip||locationEvent.InstanceId!=match.InstanceId)return null;
        return new(condition.SourceId,condition.Key,definition.Equipment!.InventorySlot,match.InstanceId,match.InstanceGeneration,definition.Identity,locationEvent.PlayerRevisionAfter);
    }
    internal static StoredMobileTaskEquipmentProof? CurrentProof(StarterStoryMobileV2Catalog catalog,StoredAdventurePlayer p,StarterStoryCondition condition)
    {
        var proof=Proof(catalog,MobileTaskSourceItemPolicy.Receipts(p),p.MobileTaskFlow!.EquipmentReceipts,condition,p.CharacterId,p.CharacterGeneration,p.Revision);
        return proof is not null&&p.Inventory.Equipment.GetValueOrDefault(proof.InventorySlot)==proof.InstanceId&&p.Inventory.Items.TryGetValue(proof.InstanceId,out var item)&&
            item.Generation==proof.InstanceGeneration&&item.SourceCatalogSha256==proof.DefinitionIdentity?proof:null;
    }
    internal static SourceItemLocationReceipt Prepare(StarterStoryMobileV2Catalog catalog,StoredAdventurePlayer p,int level,long instance,int generation,bool equip,long now,string requestId)
    {
        if(!catalog.EquipmentEnabled||requestId is not{Length:>=1 and <=96}||requestId.Any(char.IsControl)||p.MobileTaskFlow is not{} h||
            h.EquipmentReceipts.Count>=SourceItemLocationContract.MaximumEvents||now<MobileTaskSourceItemPolicy.CommittedTime(p)||
            !p.Inventory.Items.TryGetValue(instance,out var item)||item.Generation!=generation)
            throw new InvalidOperationException("task_equipment_capability_or_instance");
        SourceItemInventoryHostAdapter.ValidateTaskOnly(catalog.SourceItems,p,MobileTaskSourceItemPolicy.Receipts(p),h.EquipmentReceipts);
        var definition=catalog.SourceItems.RequireGrant(new(item.Genre,item.Detail,item.Particular));
        if(definition.Equipment is not{} capability||level<definition.RequiredLevelMetadata||item.EquipmentSlot!=capability.InventorySlot)
            throw new InvalidOperationException("task_equipment_eligibility");
        int bag=equip?p.Inventory.BagSlots.IndexOf(instance):p.Inventory.BagSlots.IndexOf(0);
        if(bag<0||(!equip&&p.Inventory.Equipment.GetValueOrDefault(capability.InventorySlot)!=instance))throw new InvalidOperationException("task_equipment_location_or_space");
        long swapped=equip?p.Inventory.Equipment.GetValueOrDefault(capability.InventorySlot):0;
        string operation=SourceItemCatalog.Digest(FormattableString.Invariant($"task-equipment\n{catalog.Identity}\n{p.CharacterId}\n{p.CharacterGeneration}\n{requestId}"));
        if(h.EquipmentReceipts.Any(e=>e.OperationId==operation))throw new InvalidOperationException("task_equipment_duplicate_operation");
        string request=SourceItemCatalog.Digest(FormattableString.Invariant($"{operation}\n{p.Revision}\n{instance}\n{generation}\n{(equip?1:0)}"));
        var receipt=new SourceItemLocationReceipt(h.EquipmentReceipts.Count+1,p.CharacterId,p.CharacterGeneration,catalog.Identity,catalog.SourceItems.Identity,
            operation,request,p.Revision,checked(p.Revision+1),now,level,equip,instance,generation,definition.Identity,bag,capability.InventorySlot,
            swapped,swapped==0?0:p.Inventory.Items[swapped].Generation,"");
        return receipt with{ReceiptIdentity=SourceItemLocationContract.ReceiptIdentity(receipt)};
    }
    internal static void Apply(StoredAdventurePlayer p,SourceItemLocationReceipt r)
    {
        if(r.Equip){p.Inventory.BagSlots[r.BagCell]=r.SwappedInstanceId;p.Inventory.Equipment[r.EquipmentSlot]=r.InstanceId;}
        else{p.Inventory.Equipment.Remove(r.EquipmentSlot);p.Inventory.BagSlots[r.BagCell]=r.InstanceId;}
        p.MobileTaskFlow!.EquipmentReceipts.Add(r);
    }
}
