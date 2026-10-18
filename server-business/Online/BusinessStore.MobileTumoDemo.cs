using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed record StoredMobileTumoWorld
{
    [JsonRequired] public string Policy{get;init;}="";
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public string Sha256{get;init;}="";
}
internal sealed record StoredMobileTumoCast
{
    [JsonRequired] public long Sequence{get;init;}
    [JsonRequired] public string OperationId{get;init;}="";
    [JsonRequired] public string RequestHash{get;init;}="";
    [JsonRequired] public uint Serial{get;init;}
    [JsonRequired] public long AcceptedMs{get;init;}
    [JsonRequired] public long EndedMs{get;init;}
    [JsonRequired] public string Status{get;init;}="";
    [JsonRequired] public string Reason{get;init;}="";
    [JsonRequired] public int MpBefore{get;init;}
    [JsonRequired] public int MpAfter{get;init;}
    [JsonRequired] public int MaxMp{get;init;}
    [JsonRequired] public uint WeaponGuid{get;init;}
    [JsonRequired] public uint WeaponSerial{get;init;}
    [JsonRequired] public long TargetCreation{get;init;}
}
internal sealed record StoredMobileTumoCasts
{
    [JsonRequired] public int Version{get;init;}=1;
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}=1;
    [JsonRequired] public long NextSequence{get;init;}=1;
    [JsonRequired] public List<StoredMobileTumoCast> Casts{get;init;}=[];
}
internal static class MobileTumoDemoPolicy
{
    internal const int Version=1,MaximumCasts=1024;
    internal static readonly string Hash=AdventureInitialPolicy.Digest(MobileTumoDemoContract.RuntimeMode+"|male1011-fresh-only|source2359-mobile1038-L1-MP1|real-one-blade0-3-53|portal25-8-existing|known28732|no-damage|new-stage0-666-266-stop1000");
    internal static bool WorldEnabled(OnlineState state)=>state.MobileTumoWorld is{Version:Version,Policy:MobileTumoDemoContract.RuntimeMode} marker&&marker.Sha256==Hash;
    internal static void Open(OnlineState state,bool enabled,bool fileExisted)
    {
        if(!enabled)
        {if(state.MobileTumoWorld is not null||state.MobileTumoWeapons is not null||state.MobileTumoCasts is not null)throw new InvalidDataException("mobile_tumo_capability_required_for_save");return;}
        if(fileExisted)
        {if(!WorldEnabled(state))throw new InvalidDataException("mobile_tumo_fresh_world_required");return;}
        if(state.Characters.Count!=0||state.AdventurePlayers.Count!=0||state.Gameplay.Actors.Count!=0||state.MobileFemaleProfile is not null)
            throw new InvalidDataException("mobile_tumo_fresh_world_required");
        state.MobileTumoWorld=new(){Version=Version,Policy=MobileTumoDemoContract.RuntimeMode,Sha256=Hash};
        state.MobileTumoWeapons=[];state.MobileTumoCasts=[];
    }
    internal static bool Eligible(OnlineState s,uint id)
    {
        if(!WorldEnabled(s)||!s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
           !s.Characters.TryGetValue(id,out var c)||c.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind)return false;
        return AdventureInitialPolicy.ProfileValid(p)&&p.AppearanceId==1011&&p.Gender=="male"&&p.Experience==0&&p.Sect==0&&p.Route==0&&
            p.Hp==100&&p.MaxHp==100&&a.Level==1&&a.Potential==0&&a.Skills.Count==0&&a.Economy?.Cash==0&&
            a.Economy.Skill3Recipes is{Count:0}&&a.Travel?.FightState==0&&a.Travel.PartyId is null&&
            s.MobileTumoWeapons?.ContainsKey(id)==true&&s.MobileTumoCasts?.ContainsKey(id)==true&&
            p.CombatResources is null&&p.OrdinaryGrowth is null&&p.NoviceHunting is null&&p.OrdinaryCrafting is null&&
            p.OrdinaryProgression is null&&p.OrdinaryStorage is null&&p.HeadgearUse is null&&p.Quest283 is null&&
            p.FactionTravel is null&&p.CityTour is null&&p.StarterTraining is null&&p.StarterTown is null&&
            !s.ActiveSkills.ContainsKey(id)&&!s.CombatSkills.ContainsKey(id);
    }
    private static bool HashText(string s)=>s is{Length:64}&&s.All(char.IsAsciiHexDigit);
    internal static void Validate(OnlineState s)
    {
        if(s.MobileTumoWorld is null)
        {if(s.MobileTumoWeapons is not null||s.MobileTumoCasts is not null)throw new InvalidDataException("mobile_tumo_marker_required");return;}
        if(!WorldEnabled(s)||s.MobileTumoWeapons is null||s.MobileTumoCasts is null||s.MobileTumoWeapons.Count!=s.Characters.Count||
           s.MobileTumoCasts.Count!=s.Characters.Count||s.MobileMetricRecords.Count!=s.Characters.Count||s.MobileEquipmentPreviews.Count!=0||
           s.MobileFemaleProfile is not null||s.MobileFemaleEquipments is not null||s.MobileWeaponInstances is not null||s.MobileWeaponSupplies is not null||
           s.MobileIronSpears is not null||s.MobileEquipmentCombatWorld is not null||s.CombatTestWorld is not null||s.MobileRuntimeRecords.Count!=0)
            throw new InvalidDataException("mobile_tumo_profile_incompatible");
        MobileTumoEquipmentPolicy.Validate(s);
        foreach(var id in s.Characters.Keys)
        {
            if(!Eligible(s,id)||!MobileMetricStorePolicy.PortalBinding(s,id)||!s.MobileMetricRecords.TryGetValue(id,out var m)||
               m.PracticeSkill is not null||m.BasicAttack is not null||m.GrowthPolicy is not null||m.PlayerDeath is not null||m.Retaliations is not null||
               m.Medicine is not null||m.HpMedicine is not null||m.MedicineShortcut is not null||m.HpMedicineShortcut is not null)
                throw new InvalidDataException("mobile_tumo_role_domain");
            var c=s.MobileTumoCasts[id];var p=s.AdventurePlayers[id];
            if(c is null||c.Version!=1||c.Character!=id||c.Generation!=p.CharacterGeneration||c.Revision<1||c.Casts is null||
               c.Casts.Count>MaximumCasts||c.NextSequence!=c.Casts.Count+1||c.Casts.Select(x=>x.OperationId).Distinct().Count()!=c.Casts.Count)
                throw new InvalidDataException("mobile_tumo_cast_ledger");
            for(int i=0;i<c.Casts.Count;i++)
            {
                var v=c.Casts[i];
                if(v.Sequence!=i+1||!HashText(v.OperationId)||!HashText(v.RequestHash)||v.Serial==0||v.AcceptedMs<0||
                   v.MaxMp!=100||v.MpBefore<1||v.MpBefore>v.MaxMp||v.MpAfter!=v.MpBefore-1||
                   v.WeaponGuid!=MobileTumoWeaponCatalog.WireGuid(id)||v.WeaponSerial!=v.WeaponGuid||v.TargetCreation<1||
                   v.Status is not("pending" or "resolved" or "cancelled")||
                   (v.Status=="pending"?(i!=c.Casts.Count-1||v.EndedMs!=0||v.Reason.Length!=0):v.EndedMs<v.AcceptedMs||v.Reason.Length is <1 or >128))
                    throw new InvalidDataException("mobile_tumo_cast_receipt");
            }
        }
    }
    internal static StoredMobileTumoCast StageAccept(OnlineState next,uint id,int generation,string operation,string requestHash,uint serial,long now,
        int expectedMp,int expectedMaxMp,long targetCreation)
    {
        if(!WorldEnabled(next)||!Eligible(next,id)||next.AdventurePlayers[id].CharacterGeneration!=generation||!HashText(operation)||!HashText(requestHash)||serial==0||now<0||targetCreation<1)
            throw new InvalidOperationException("mobile_tumo_cast_owner");
        var casts=next.MobileTumoCasts![id];
        if(casts.Casts.FirstOrDefault(c=>c.OperationId==operation) is{} prior)
        {if(prior.RequestHash!=requestHash)throw new InvalidOperationException("mobile_tumo_cast_replay_conflict");return prior;}
        if(casts.Casts.Count>=MaximumCasts||casts.Casts.LastOrDefault() is{Status:"pending"})throw new InvalidOperationException("mobile_tumo_cast_busy_or_capacity");
        var weapon=MobileTumoEquipmentPolicy.View(next,id);var metric=next.MobileMetricRecords[id];
        if(!weapon.Known||!weapon.Approved||expectedMaxMp!=100||expectedMp<1||expectedMp>expectedMaxMp||metric.Resources.Mp!=expectedMp||metric.Resources.MaxMp!=expectedMaxMp)
            throw new InvalidOperationException("mobile_tumo_mana_or_weapon");
        var value=new StoredMobileTumoCast{Sequence=casts.NextSequence,OperationId=operation,RequestHash=requestHash,Serial=serial,AcceptedMs=now,Status="pending",
            MpBefore=expectedMp,MpAfter=expectedMp-1,MaxMp=expectedMaxMp,WeaponGuid=weapon.WireGuid,WeaponSerial=weapon.Serial,TargetCreation=targetCreation};
        next.MobileTumoCasts[id]=casts with{Revision=checked(casts.Revision+1),NextSequence=checked(casts.NextSequence+1),Casts=[..casts.Casts,value]};
        next.MobileMetricRecords[id]=metric with{Revision=checked(metric.Revision+1),Resources=metric.Resources with{Mp=expectedMp-1}};
        next.AdventurePlayers[id].Revision=checked(next.AdventurePlayers[id].Revision+1);next.Gameplay.Actors[id].Revision=checked(next.Gameplay.Actors[id].Revision+1);
        return value;
    }
    internal static StoredMobileTumoCast StageEnd(OnlineState next,uint id,long sequence,long now,bool cancelled,string reason)
    {
        var ledger=next.MobileTumoCasts?.GetValueOrDefault(id)??throw new InvalidOperationException("mobile_tumo_end_owner");
        var root=ledger.Casts.LastOrDefault()??throw new InvalidOperationException("mobile_tumo_end_root");
        if(root.Sequence!=sequence||now<root.AcceptedMs||reason.Length is <1 or >128)throw new InvalidOperationException("mobile_tumo_end_identity");
        if(root.Status!="pending")return root;
        var ended=root with{Status=cancelled?"cancelled":"resolved",EndedMs=now,Reason=reason};
        next.MobileTumoCasts![id]=ledger with{Revision=checked(ledger.Revision+1),Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),ended]};
        var metric=next.MobileMetricRecords[id];next.MobileMetricRecords[id]=metric with{Revision=checked(metric.Revision+1)};
        next.AdventurePlayers[id].Revision=checked(next.AdventurePlayers[id].Revision+1);
        return ended;
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileTumoDemoEnabled{get;}
    // Dedicated fresh-domain transaction. Reuse the existing whole-save and
    // captured owner publication protocol without enabling ManualGrowth or
    // marking the role as a member of the old learning/growth ledger.
    internal void CommitMobileTumoCastProposal(OnlineState proposal,Action publish,Action validateOwner)
    {
        ArgumentNullException.ThrowIfNull(proposal);ArgumentNullException.ThrowIfNull(publish);ArgumentNullException.ThrowIfNull(validateOwner);
        if(!MobileTumoDemoEnabled||!MobileTumoDemoPolicy.WorldEnabled(State)||!MobileTumoDemoPolicy.WorldEnabled(proposal))
            throw new InvalidOperationException("mobile_tumo_cast_transaction_disabled");
        if(HasPreparedWholeHold||WholeTransitionUnpublished||WholeTransitionReplacementAttempted)
            throw new InvalidOperationException("mobile_tumo_cast_transition_pending");
        string before=ActiveSkills.PreparedWholeTransition.Fingerprint(State);
        try
        {
            WritePreparedWholeTransition(proposal,before,validateOwner);
            publish();CompletePreparedWholePublication();
        }
        catch(Exception error)
        {
            if(WholeTransitionReplacementAttempted||WholeTransitionUnpublished)
            {
                LatchWholeTransitionRecoveryRequired();
                throw new InvalidOperationException("mobile_tumo_cast_cold_reload_required",error);
            }
            CompletePreparedWholePublication();throw;
        }
    }
}
