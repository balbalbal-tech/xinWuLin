using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost;

internal sealed record MobileMedicineShortcutChange(
    [property:JsonRequired] string OperationId,[property:JsonRequired] long AcceptedMs,
    [property:JsonRequired] long Revision,[property:JsonRequired] uint? Before,
    [property:JsonRequired] uint? After,[property:JsonRequired] long PlayerRevision,
    [property:JsonRequired] long ActorRevision,[property:JsonRequired] long MetricRevision);
internal sealed record StoredMobileMedicineShortcut(
    [property:JsonRequired] string Policy,[property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int CharacterGeneration,[property:JsonRequired] long InstanceId,
    [property:JsonRequired] int ItemGeneration,[property:JsonRequired] string SourceSha256,
    [property:JsonRequired] long Revision,[property:JsonRequired] IReadOnlyList<uint?> Slots,
    [property:JsonRequired] MobileMedicineShortcutChange Initialized,
    [property:JsonRequired] MobileMedicineShortcutChange? LastChange);

internal static class MobileMedicineShortcutPolicy
{
    internal const string Id="new-mobile-medicine-shortcut33-slot30-v1";
    internal const int SlotCount=33,MedicineSlot=30;
    internal const uint DisplayType=34511;
    internal static void Validate(OnlineState state)
    {
        foreach(var (id,m) in state.MobileMetricRecords)
        {
            if(m.MedicineShortcut is not {} value)continue;
            if(m.Medicine is not {} medicine||value.Policy!=Id||value.CharacterId!=id||
                value.CharacterGeneration!=medicine.CharacterGeneration||value.InstanceId!=medicine.Grant.InstanceId||
                value.ItemGeneration!=medicine.Grant.Generation||value.SourceSha256!=MobileMedicineSource.Sha256||
                value.Revision<1||value.Slots is null||value.Slots.Count!=SlotCount||
                value.Slots.Where((v,i)=>i!=MedicineSlot).Any(v=>v is not null)||
                value.Slots[MedicineSlot] is not(null or DisplayType))
                throw new InvalidDataException("medicine_shortcut_owner");
            var init=value.Initialized;
            if(init is null||init.Revision!=1||init.Before is not null||init.After is not null||
                init.AcceptedMs<medicine.Grant.AcceptedMs)
                throw new InvalidDataException("medicine_shortcut_initialization");
            Check(init);
            if(value.Revision==1)
            {
                if(value.LastChange is not null||value.Slots.Any(v=>v is not null))throw new InvalidDataException("medicine_shortcut_initial_empty");
            }
            else
            {
                var last=value.LastChange;
                if(last is null||last.Revision!=value.Revision||last.OperationId==init.OperationId||
                    last.AcceptedMs<init.AcceptedMs||last.Before is not(null or DisplayType)||last.After is not(null or DisplayType)||
                    last.After!=value.Slots[MedicineSlot]||last.PlayerRevision<=init.PlayerRevision||
                    last.ActorRevision<=init.ActorRevision||last.MetricRevision<=init.MetricRevision)
                    throw new InvalidDataException("medicine_shortcut_last_change");
                Check(last);
            }
            void Check(MobileMedicineShortcutChange r)
            {
                if(!MobilePracticeSkillPolicy.ValidOperation(r.OperationId)||r.AcceptedMs<0||
                    r.PlayerRevision<1||r.ActorRevision<1||r.MetricRevision<1||
                    r.PlayerRevision>state.AdventurePlayers[id].Revision||r.ActorRevision>state.Gameplay.Actors[id].Revision||r.MetricRevision>m.Revision)
                    throw new InvalidDataException("medicine_shortcut_revision");
            }
        }
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileMedicineShortcutEnabled{get;private set;}
    internal void ConfigureMobileMedicineShortcut(bool enabled)
    {
        if(enabled&&!MobileMedicineEnabled)throw new InvalidOperationException("medicine_shortcut_requires_medicine");
        MobileMedicineShortcutEnabled=enabled;
    }
    private StoredMobileMetric RequireMedicineShortcut(OnlineState next,uint id,int generation,string operationId,long now)
    {
        if(!MobileMedicineShortcutEnabled)throw new InvalidOperationException("medicine_shortcut_disabled");
        var m=RequireMobileMedicineProposal(next,id,generation,now);
        if(m.Medicine is not {} medicine||!MobilePracticeSkillPolicy.ValidOperation(operationId)||now<medicine.Grant.AcceptedMs||
            medicine.Uses.Any(u=>now<u.AcceptedMs))throw new InvalidOperationException("medicine_shortcut_actual_grant_required");
        MobileMedicineShortcutPolicy.Validate(next);return m;
    }
    internal StoredMobileMedicineShortcut StageInitializeMobileMedicineShortcut(OnlineState next,uint id,int generation,string operationId,long now)
    {
        var m=RequireMedicineShortcut(next,id,generation,operationId,now);
        if(m.MedicineShortcut is {} existing)return existing;
        var grant=m.Medicine!.Grant;var r=MobileMedicineNextRevisions(next,id,m);
        var initial=new MobileMedicineShortcutChange(operationId,now,1,null,null,r.Player,r.Actor,r.Metric);
        var owner=new StoredMobileMedicineShortcut(MobileMedicineShortcutPolicy.Id,id,generation,grant.InstanceId,grant.Generation,
            MobileMedicineSource.Sha256,1,Array.AsReadOnly(new uint?[MobileMedicineShortcutPolicy.SlotCount]),initial,null);
        return PutMedicineShortcut(next,id,m,owner,r);
    }
    internal StoredMobileMedicineShortcut StageMobileMedicineShortcut(OnlineState next,uint id,int generation,long expectedRevision,
        IReadOnlyList<uint?> fullSlots,string operationId,long now)
    {
        var m=RequireMedicineShortcut(next,id,generation,operationId,now);
        var old=m.MedicineShortcut??throw new InvalidOperationException("medicine_shortcut_not_initialized");
        if(old.LastChange?.OperationId==operationId)
        {
            if(fullSlots is null||!fullSlots.SequenceEqual(old.Slots))throw new InvalidOperationException("medicine_shortcut_operation_conflict");
            return old;
        }
        if(old.Revision!=expectedRevision||old.Revision==long.MaxValue||fullSlots is null||fullSlots.Count!=MobileMedicineShortcutPolicy.SlotCount)
            throw new InvalidOperationException("medicine_shortcut_stale_or_shape");
        for(int i=0;i<fullSlots.Count;i++)if(i!=MobileMedicineShortcutPolicy.MedicineSlot&&fullSlots[i]!=old.Slots[i])
            throw new InvalidOperationException("medicine_shortcut_other_slot_changed");
        var after=fullSlots[MobileMedicineShortcutPolicy.MedicineSlot];
        if(after is not(null or MobileMedicineShortcutPolicy.DisplayType)||operationId==old.Initialized.OperationId||
            operationId==old.LastChange?.OperationId||now<(old.LastChange??old.Initialized).AcceptedMs)
            throw new InvalidDataException("medicine_shortcut_change");
        var r=MobileMedicineNextRevisions(next,id,m);
        var change=new MobileMedicineShortcutChange(operationId,now,old.Revision+1,old.Slots[MobileMedicineShortcutPolicy.MedicineSlot],after,r.Player,r.Actor,r.Metric);
        var owner=old with{Revision=old.Revision+1,Slots=Array.AsReadOnly(fullSlots.ToArray()),LastChange=change};
        return PutMedicineShortcut(next,id,m,owner,r);
    }
    private static StoredMobileMedicineShortcut PutMedicineShortcut(OnlineState next,uint id,StoredMobileMetric m,StoredMobileMedicineShortcut owner,
        (long Player,long Actor,long Metric) r)
    {
        next.AdventurePlayers[id].Revision=r.Player;next.Gameplay.Actors[id].Revision=r.Actor;
        next.MobileMetricRecords[id]=m with{Revision=r.Metric,MedicineShortcut=owner};
        MobileMedicineShortcutPolicy.Validate(next);return owner;
    }
}
