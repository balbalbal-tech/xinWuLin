namespace Jianxia2.BusinessHost;

internal sealed partial class BusinessStore
{
    // The original wire owns one full33 snapshot. The two NEW durable owners
    // retain independent grant identities and only project their exact one cell.
    internal static IReadOnlyList<uint?>? ComposeMobileMedicineShortcut(StoredMobileMetric metric)
    {
        if(metric.MedicineShortcut is null&&metric.HpMedicineShortcut is null)return null;
        var slots=new uint?[MobileMedicineShortcutPolicy.SlotCount];
        if(metric.MedicineShortcut is {} mp)slots[MobileMedicineShortcutPolicy.MedicineSlot]=mp.Slots[MobileMedicineShortcutPolicy.MedicineSlot];
        if(metric.HpMedicineShortcut is {} hp)slots[MobileHpMedicineShortcutPolicy.MedicineSlot]=hp.Slots[MobileHpMedicineShortcutPolicy.MedicineSlot];
        return Array.AsReadOnly(slots);
    }
    internal StoredMobileMedicineShortcut StageMobileMedicineShortcutView(OnlineState next,uint id,int generation,
        long? expectedMpRevision,long? expectedHpRevision,IReadOnlyList<uint?> fullSlots,string operationId,long now,bool hpAccepted)
    {
        var m=RequireMobileMedicineProposal(next,id,generation,now);
        bool hpAllowed=MobileHpMedicineShortcutEnabled&&hpAccepted;
        if(m.HpMedicineShortcut is not null&&!hpAllowed)throw new InvalidOperationException("hp_medicine_shortcut_not_negotiated");
        if(m.MedicineShortcut?.Revision!=expectedMpRevision||m.HpMedicineShortcut?.Revision!=expectedHpRevision)
            throw new InvalidOperationException("medicine_shortcut_view_stale");
        if(m.MedicineShortcut is {} mpClock&&now<(mpClock.LastChange??mpClock.Initialized).AcceptedMs||
            m.HpMedicineShortcut is {} hpClock&&now<(hpClock.LastChange??hpClock.Initialized).AcceptedMs)
            throw new InvalidOperationException("medicine_shortcut_view_clock");
        var before=ComposeMobileMedicineShortcut(m)??throw new InvalidOperationException("medicine_shortcut_not_initialized");
        if(fullSlots is null||fullSlots.Count!=MobileMedicineShortcutPolicy.SlotCount)
            throw new InvalidOperationException("medicine_shortcut_view_shape");
        const int mpSlot=MobileMedicineShortcutPolicy.MedicineSlot,hpSlot=MobileHpMedicineShortcutPolicy.MedicineSlot;
        for(int i=0;i<fullSlots.Count;i++)
            if(i!=mpSlot&&i!=hpSlot&&fullSlots[i]!=before[i])throw new InvalidOperationException("medicine_shortcut_other_slot_changed");
        if(fullSlots[mpSlot] is not(null or MobileMedicineShortcutPolicy.DisplayType)||
            fullSlots[hpSlot] is not(null or MobileHpMedicineShortcutPolicy.DisplayType))
            throw new InvalidOperationException("medicine_shortcut_view_type");
        bool mpChanged=fullSlots[mpSlot]!=before[mpSlot],hpChanged=fullSlots[hpSlot]!=before[hpSlot];
        if(mpChanged&&hpChanged)throw new InvalidOperationException("medicine_shortcut_one_slot_per_operation");
        if(hpChanged||!mpChanged&&m.MedicineShortcut is null)
        {
            if(!hpAllowed||m.HpMedicineShortcut is not {} hp)throw new InvalidOperationException("hp_medicine_shortcut_not_initialized");
            // The complete incoming view was compared above before removing the
            // other owner's unchanged cell from this one-owner proposal.
            var projection=fullSlots.ToArray();projection[mpSlot]=null;
            return StageMobileHpMedicineShortcut(next,id,generation,hp.Revision,projection,operationId,now);
        }
        if(m.MedicineShortcut is not {} mp)throw new InvalidOperationException("medicine_shortcut_not_initialized");
        var mpProjection=fullSlots.ToArray();mpProjection[hpSlot]=null;
        return StageMobileMedicineShortcut(next,id,generation,mp.Revision,mpProjection,operationId,now);
    }
}
