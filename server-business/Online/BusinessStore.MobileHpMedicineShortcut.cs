namespace Jianxia2.BusinessHost;

internal static class MobileHpMedicineShortcutPolicy
{
    internal const string Id="new-mobile-hp-medicine-shortcut33-slot31-manual-v1";
    internal const int SlotCount=33,MedicineSlot=31;
    internal const uint DisplayType=34501;
    internal static void Validate(OnlineState state)
    {
        foreach(var (id,m) in state.MobileMetricRecords)
        {
            if(m.HpMedicineShortcut is not {} value)continue;
            if(m.HpMedicine is not {} medicine||value.Policy!=Id||value.CharacterId!=id||
                value.CharacterGeneration!=medicine.CharacterGeneration||value.InstanceId!=medicine.Grant.InstanceId||
                value.ItemGeneration!=medicine.Grant.Generation||value.SourceSha256!=MobileHpMedicineSource.Sha256||
                value.Revision<1||value.Slots is null||value.Slots.Count!=SlotCount||
                value.Slots.Where((v,i)=>i!=MedicineSlot).Any(v=>v is not null)||
                value.Slots[MedicineSlot] is not(null or DisplayType))
                throw new InvalidDataException("hp_medicine_shortcut_owner");
            var init=value.Initialized;
            if(init is null||init.Revision!=1||init.Before is not null||init.After is not null||
                init.AcceptedMs<medicine.Grant.AcceptedMs)
                throw new InvalidDataException("hp_medicine_shortcut_initialization");
            Check(init);
            if(value.Revision==1)
            {
                if(value.LastChange is not null||value.Slots.Any(v=>v is not null))throw new InvalidDataException("hp_medicine_shortcut_initial_empty");
            }
            else
            {
                var last=value.LastChange;
                if(last is null||last.Revision!=value.Revision||last.OperationId==init.OperationId||
                    last.AcceptedMs<init.AcceptedMs||last.Before is not(null or DisplayType)||last.After is not(null or DisplayType)||
                    last.After!=value.Slots[MedicineSlot]||last.PlayerRevision<=init.PlayerRevision||
                    last.ActorRevision<=init.ActorRevision||last.MetricRevision<=init.MetricRevision)
                    throw new InvalidDataException("hp_medicine_shortcut_last_change");
                Check(last);
            }
            if(m.MedicineShortcut is {} mp)
            {
                var history=new[]{value.Initialized,value.LastChange,mp.Initialized,mp.LastChange}.Where(x=>x is not null).Cast<MobileMedicineShortcutChange>().OrderBy(x=>x.PlayerRevision).ToArray();
                if(history.Select(x=>x.OperationId).Distinct(StringComparer.Ordinal).Count()!=history.Length||
                    history.Zip(history.Skip(1)).Any(pair=>pair.First.PlayerRevision>=pair.Second.PlayerRevision||
                        pair.First.ActorRevision>=pair.Second.ActorRevision||pair.First.MetricRevision>=pair.Second.MetricRevision||
                        pair.First.AcceptedMs>pair.Second.AcceptedMs))
                    throw new InvalidDataException("hp_medicine_shortcut_cross_owner_order");
            }
            void Check(MobileMedicineShortcutChange r)
            {
                if(!MobilePracticeSkillPolicy.ValidOperation(r.OperationId)||r.AcceptedMs<0||
                    r.PlayerRevision<1||r.ActorRevision<1||r.MetricRevision<1||
                    r.PlayerRevision>state.AdventurePlayers[id].Revision||r.ActorRevision>state.Gameplay.Actors[id].Revision||r.MetricRevision>m.Revision)
                    throw new InvalidDataException("hp_medicine_shortcut_revision");
            }
        }
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileHpMedicineShortcutEnabled{get;private set;}
    internal void ConfigureMobileHpMedicineShortcut(bool enabled)
    {
        if(enabled&&(!MobileHpMedicineEnabled||!MobileMedicineShortcutEnabled))throw new InvalidOperationException("hp_medicine_shortcut_requires_medicine");
        MobileHpMedicineShortcutEnabled=enabled;
    }
    private StoredMobileMetric RequireHpMedicineShortcut(OnlineState next,uint id,int generation,string operationId,long now)
    {
        if(!MobileHpMedicineShortcutEnabled)throw new InvalidOperationException("hp_medicine_shortcut_disabled");
        var m=RequireMobileHpMedicineProposal(next,id,generation,now);
        if(m.HpMedicine is not {} medicine||!MobilePracticeSkillPolicy.ValidOperation(operationId)||now<medicine.Grant.AcceptedMs||
            medicine.Uses.Any(u=>now<u.AcceptedMs))throw new InvalidOperationException("hp_medicine_shortcut_actual_grant_required");
        MobileHpMedicineShortcutPolicy.Validate(next);return m;
    }
    internal StoredMobileMedicineShortcut StageInitializeMobileHpMedicineShortcut(OnlineState next,uint id,int generation,string operationId,long now)
    {
        var m=RequireHpMedicineShortcut(next,id,generation,operationId,now);
        if(m.HpMedicineShortcut is {} existing)return existing;
        var grant=m.HpMedicine!.Grant;var r=MobileMedicineNextRevisions(next,id,m);
        var initial=new MobileMedicineShortcutChange(operationId,now,1,null,null,r.Player,r.Actor,r.Metric);
        var owner=new StoredMobileMedicineShortcut(MobileHpMedicineShortcutPolicy.Id,id,generation,grant.InstanceId,grant.Generation,
            MobileHpMedicineSource.Sha256,1,Array.AsReadOnly(new uint?[MobileHpMedicineShortcutPolicy.SlotCount]),initial,null);
        return PutHpMedicineShortcut(next,id,m,owner,r);
    }
    internal StoredMobileMedicineShortcut StageMobileHpMedicineShortcut(OnlineState next,uint id,int generation,long expectedRevision,
        IReadOnlyList<uint?> fullSlots,string operationId,long now)
    {
        var m=RequireHpMedicineShortcut(next,id,generation,operationId,now);
        var old=m.HpMedicineShortcut??throw new InvalidOperationException("hp_medicine_shortcut_not_initialized");
        if(old.LastChange?.OperationId==operationId)
        {
            if(fullSlots is null||!fullSlots.SequenceEqual(old.Slots))throw new InvalidOperationException("hp_medicine_shortcut_operation_conflict");
            return old;
        }
        if(old.Revision!=expectedRevision||old.Revision==long.MaxValue||fullSlots is null||fullSlots.Count!=MobileHpMedicineShortcutPolicy.SlotCount)
            throw new InvalidOperationException("hp_medicine_shortcut_stale_or_shape");
        for(int i=0;i<fullSlots.Count;i++)if(i!=MobileHpMedicineShortcutPolicy.MedicineSlot&&fullSlots[i]!=old.Slots[i])
            throw new InvalidOperationException("hp_medicine_shortcut_other_slot_changed");
        var after=fullSlots[MobileHpMedicineShortcutPolicy.MedicineSlot];
        if(after is not(null or MobileHpMedicineShortcutPolicy.DisplayType)||operationId==old.Initialized.OperationId||
            operationId==old.LastChange?.OperationId||now<(old.LastChange??old.Initialized).AcceptedMs)
            throw new InvalidDataException("hp_medicine_shortcut_change");
        if(after.HasValue&&MobileHpMedicinePolicy.Remaining(m.HpMedicine!)==0)throw new InvalidOperationException("hp_medicine_shortcut_no_actual_item");
        var r=MobileMedicineNextRevisions(next,id,m);
        var change=new MobileMedicineShortcutChange(operationId,now,old.Revision+1,old.Slots[MobileHpMedicineShortcutPolicy.MedicineSlot],after,r.Player,r.Actor,r.Metric);
        var owner=old with{Revision=old.Revision+1,Slots=Array.AsReadOnly(fullSlots.ToArray()),LastChange=change};
        return PutHpMedicineShortcut(next,id,m,owner,r);
    }
    private static StoredMobileMedicineShortcut PutHpMedicineShortcut(OnlineState next,uint id,StoredMobileMetric m,StoredMobileMedicineShortcut owner,
        (long Player,long Actor,long Metric) r)
    {
        next.AdventurePlayers[id].Revision=r.Player;next.Gameplay.Actors[id].Revision=r.Actor;
        next.MobileMetricRecords[id]=m with{Revision=r.Metric,HpMedicineShortcut=owner};
        MobileHpMedicineShortcutPolicy.Validate(next);return owner;
    }
}
