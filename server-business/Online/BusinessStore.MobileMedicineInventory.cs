using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
internal static class MobileMedicineInventoryPolicy
{
    internal static bool HasMedicine(StoredMobileMetric m)=>m.Medicine is not null||m.HpMedicine is not null;
    internal static bool ItemShape(StoredAdventureItem item)=>MobileMedicinePolicy.ItemShape(item)||MobileHpMedicinePolicy.ItemShape(item);
    internal static void ValidateGuids(OnlineState state)
    {
        var ids=new HashSet<uint>();
        foreach(var m in state.MobileMetricRecords.Values)
        {
            if(m is null||m.Medicine is {} mpOwner&&mpOwner.Grant is null||m.HpMedicine is {} hpOwner&&hpOwner.Grant is null)
                throw new InvalidDataException("mobile_medicine_guid_owner");
            if(m.Medicine is {} mp&&!ids.Add(mp.Grant.WireGuid))throw new InvalidDataException("mobile_medicine_guid_conflict");
            if(m.HpMedicine is {} hp&&!ids.Add(hp.Grant.WireGuid))throw new InvalidDataException("mobile_medicine_guid_conflict");
        }
        foreach(var preview in state.MobileEquipmentPreviews.Values)
            if(preview.Items.Any(i=>ids.Contains(i.Guid)||ids.Contains(i.SerialNumber)))throw new InvalidDataException("mobile_medicine_preview_guid_conflict");
        MobileIronSpearPolicy.ValidateWireIdentifiers(state);
    }
    internal static bool GuidAvailable(OnlineState state,uint wire)=>
        MobileFemaleEquipmentPolicy.GuidAvailable(state,wire)&&
        state.MobileMetricRecords.Values.All(m=>m.Medicine?.Grant.WireGuid!=wire&&m.HpMedicine?.Grant.WireGuid!=wire)&&
        state.MobileEquipmentPreviews.Values.All(p=>p.Items.All(i=>i.Guid!=wire&&i.SerialNumber!=wire))&&
        MobileIronSpearPolicy.SpearGuidAvailable(state,wire)&&MobileWeaponSupplyPolicy.GuidAvailable(state,wire);
    internal static void ValidatePlayer(OnlineState state,uint id)
    {
        var m=state.MobileMetricRecords[id];var inventory=state.AdventurePlayers[id].Inventory;
        var grants=new List<(MobileMedicineGrantReceipt Grant,int Remaining,bool Hp)>();
        if(m.Medicine is {} mp)grants.Add((mp.Grant,MobileMedicinePolicy.Remaining(mp),false));
        if(m.HpMedicine is {} hp)grants.Add((hp.Grant,MobileHpMedicinePolicy.Remaining(hp),true));
        var chronological=grants.OrderBy(g=>g.Grant.PlayerRevision).ToArray();
        if(!chronological.Select(g=>g.Grant.InstanceId).SequenceEqual(Enumerable.Range(1,grants.Count).Select(x=>(long)x)))
            throw new InvalidDataException("mobile_medicine_grant_order");
        var history=new List<(string Operation,long Time,long Player,long Actor,long Metric)>();
        foreach(var (g,_,_) in grants)history.Add((g.OperationId,g.AcceptedMs,g.PlayerRevision,g.ActorRevision,g.MetricRevision));
        if(m.Medicine is {} mana)history.AddRange(mana.Uses.Select(u=>(u.OperationId,u.AcceptedMs,u.PlayerRevision,u.ActorRevision,u.MetricRevision)));
        if(m.HpMedicine is {} life)history.AddRange(life.Uses.Select(u=>(u.OperationId,u.AcceptedMs,u.PlayerRevision,u.ActorRevision,u.MetricRevision)));
        var ordered=history.OrderBy(h=>h.Player).ToArray();
        if(history.Select(h=>h.Operation).Distinct(StringComparer.Ordinal).Count()!=history.Count||
            ordered.Zip(ordered.Skip(1)).Any(pair=>pair.First.Player>=pair.Second.Player||pair.First.Actor>=pair.Second.Actor||
                pair.First.Metric>=pair.Second.Metric||pair.First.Time>pair.Second.Time))
            throw new InvalidDataException("mobile_medicine_cross_ledger_order");
        var issued=grants.Select(g=>g.Grant.InstanceId).Order().ToArray();
        if(grants.Count==0||!issued.SequenceEqual(Enumerable.Range(1,grants.Count).Select(x=>(long)x))||
            inventory.Version!=1||inventory.NextInstanceId!=grants.Count+1||inventory.Equipment.Count!=0||inventory.StorageSlots is not null||
            inventory.BagSlots.Count!=AdventureInitialPolicy.BagWidth*AdventureInitialPolicy.BagHeight||
            inventory.Items.Count!=grants.Count(g=>g.Remaining>0))throw new InvalidDataException("mobile_medicine_inventory_balance");
        var expected=new long[inventory.BagSlots.Count];
        foreach(var (g,remaining,isHp) in grants)
        {
            if(g.InventorySlot!=(isHp?MobileHpMedicinePolicy.InventorySlot:MobileMedicinePolicy.InventorySlot))throw new InvalidDataException("mobile_medicine_inventory_slot");
            if(remaining<=0)continue;
            expected[g.InventorySlot]=g.InstanceId;
            if(!inventory.Items.TryGetValue(g.InstanceId,out var item)||item.InstanceId!=g.InstanceId||item.Generation!=g.Generation||
                !(isHp?MobileHpMedicinePolicy.ItemShape(item):MobileMedicinePolicy.ItemShape(item))||item.Quantity!=remaining)
                throw new InvalidDataException("mobile_medicine_inventory_balance");
        }
        if(!inventory.BagSlots.SequenceEqual(expected))throw new InvalidDataException("mobile_medicine_inventory_balance");
    }
    internal static long RequireGrantSlot(OnlineState state,uint id,int inventorySlot,uint wireSlot,uint wire)
    {
        var m=state.MobileMetricRecords[id];var i=state.AdventurePlayers[id].Inventory;
        if(HasMedicine(m))ValidatePlayer(state,id);
        else if(i.Version!=1||i.NextInstanceId!=1||i.Items.Count!=0||i.Equipment.Count!=0||i.StorageSlots is not null||
            i.BagSlots.Count!=AdventureInitialPolicy.BagWidth*AdventureInitialPolicy.BagHeight||i.BagSlots.Any(x=>x!=0))
            throw new InvalidOperationException("mobile_medicine_fresh_inventory_required");
        if(i.NextInstanceId is <1 or >2||i.BagSlots[inventorySlot]!=0)throw new InvalidOperationException("mobile_medicine_inventory_slot_occupied");
        if(!state.MobileEquipmentPreviews.TryGetValue(id,out var p)||p.Generation!=state.AdventurePlayers[id].CharacterGeneration||
            p.Bag.Length!=64||p.Bag[wireSlot]!=0)throw new InvalidOperationException("mobile_medicine_wire_slot_occupied");
        if(!GuidAvailable(state,wire))throw new InvalidOperationException("mobile_medicine_guid_conflict");
        return i.NextInstanceId;
    }
}
