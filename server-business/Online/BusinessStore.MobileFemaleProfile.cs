using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// NEW world-level enrollment marker, never a replacement for the existing
// persisted female creation policy, Gender or original source-sex mapping.
internal sealed record StoredMobileFemaleProfile
{
    [JsonRequired] public required string Policy {get;init;}
    [JsonRequired] public required int Version {get;init;}
    [JsonRequired] public required string Sha256 {get;init;}
}
internal static class MobileFemaleProfilePolicy
{
    internal const string Id="new-mobile-female-map25-v1";
    internal const string TwoPlayerEquipmentId="new-mobile-two-female-equipment-map25-v1";
    internal const int Version=1;
    internal static readonly string Hash=AdventureInitialPolicy.Digest(Id+"|female-create:"+AdventureInitialPolicy.FemaleSha256+
        "|true-appearance10212-genderfemale-sourceSex2|fresh-world-only|map25-single-owner|repeated-metric4-R18|new-HP100-MP100-AP100|empty-inventory-no-skills-no-growth-no-crossmap");
    internal static readonly string EquipmentHash=AdventureInitialPolicy.Digest(MobileFemaleEquipmentCatalog.RuntimeMode+"|female-create:"+AdventureInitialPolicy.FemaleSha256+"|map25-single-owner-new100-metric4-R18|empty-at-birth|real-npc24849-known2m-idle|female-three-once-source-instances-v1");
    internal static readonly string TwoPlayerEquipmentHash=AdventureInitialPolicy.Digest(TwoPlayerEquipmentId+"|female-create:"+AdventureInitialPolicy.FemaleSha256+"|map25-two-distinct-accounts-one-known-remote-new100-metric4-R18|empty-at-birth|real-npc24849-known2m-idle|female-three-once-source-instances-v1");
    internal static bool TwoPlayerEquipmentWorld(OnlineState s)=>s.MobileFemaleProfile is{Policy:TwoPlayerEquipmentId,Version:Version} m&&m.Sha256==TwoPlayerEquipmentHash;
    internal static bool EquipmentWorld(OnlineState s)=>TwoPlayerEquipmentWorld(s)||s.MobileFemaleProfile is{Policy:MobileFemaleEquipmentCatalog.RuntimeMode,Version:Version} m&&m.Sha256==EquipmentHash;
    internal static bool Valid(StoredMobileFemaleProfile? value)=>value is{Version:Version}&&(value.Policy==Id&&value.Sha256==Hash||value.Policy==MobileFemaleEquipmentCatalog.RuntimeMode&&value.Sha256==EquipmentHash||value.Policy==TwoPlayerEquipmentId&&value.Sha256==TwoPlayerEquipmentHash);
    internal static void Open(OnlineState state,bool enabled,bool fileExisted,bool equipmentEnabled=false,bool twoPlayersEnabled=false)
    {
        if(twoPlayersEnabled&&(!enabled||!equipmentEnabled))throw new InvalidDataException("mobile_two_female_requires_equipment_profile");
        if(equipmentEnabled&&!enabled)throw new InvalidDataException("mobile_female_equipment_requires_profile");
        if(!enabled)
        {if(state.MobileFemaleProfile is not null||state.MobileFemaleEquipments is not null)throw new InvalidDataException("mobile_female_profile_required_for_save");return;}
        if(fileExisted)
        {if(!Valid(state.MobileFemaleProfile)||EquipmentWorld(state)!=equipmentEnabled||TwoPlayerEquipmentWorld(state)!=twoPlayersEnabled)throw new InvalidDataException("mobile_female_fresh_world_required");return;}
        // An existing empty or ordinary world is not silently reclassified.
        if(state.Characters.Count!=0||state.AdventurePlayers.Count!=0||state.Gameplay.Actors.Count!=0)
            throw new InvalidDataException("mobile_female_fresh_world_required");
        state.MobileFemaleProfile=new(){Policy=twoPlayersEnabled?TwoPlayerEquipmentId:equipmentEnabled?MobileFemaleEquipmentCatalog.RuntimeMode:Id,Version=Version,Sha256=twoPlayersEnabled?TwoPlayerEquipmentHash:equipmentEnabled?EquipmentHash:Hash};
        if(equipmentEnabled)state.MobileFemaleEquipments=[];
    }
    internal static bool Eligible(OnlineState s,uint id)
    {
        if(!Valid(s.MobileFemaleProfile)||!s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
           !s.Characters.TryGetValue(id,out var c)||c.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind||c.ProvenanceDescription!=AdventureInitialPolicy.FemaleProvenance)return false;
        // Deliberately independent from male BaseEligible: do not widen any male
        // practice/261/Growth/health/skill admission or infer female source stats.
        return AdventureInitialPolicy.ProfileValid(p)&&p.AppearanceId==AdventureInitialPolicy.FemaleAppearanceId&&p.Gender=="female"&&
            AdventureInitialPolicy.SourceSex(p.Gender)==2&&p.Experience==0&&p.Sect==0&&p.Route==0&&p.Hp==100&&p.MaxHp==100&&
            p.Position.Map==100&&p.MovementProfileId==AdventureInitialPolicy.MovementId&&p.MovementProfileRevision==1&&
            a.Level==1&&a.Potential==0&&a.Skills.Count==0&&a.Economy?.Cash==0&&a.Economy.Skill3Recipes is{Count:0}&&
            a.Travel?.FightState==0&&a.Travel.PartyId is null&&
            (EquipmentWorld(s)?s.MobileFemaleEquipments?.ContainsKey(id)==true:p.Inventory.Items.Count==0&&p.Inventory.Equipment.Count==0&&p.Inventory.BagSlots.All(v=>v==0))&&
            p.CombatResources is null&&p.OrdinaryGrowth is null&&p.NoviceHunting is null&&p.OrdinaryCrafting is null&&
            p.OrdinaryProgression is null&&p.OrdinaryStorage is null&&p.HeadgearUse is null&&p.Quest283 is null&&
            p.FactionTravel is null&&p.CityTour is null&&p.StarterTraining is null&&p.StarterTown is null&&
            !s.ActiveSkills.ContainsKey(id)&&!s.CombatSkills.ContainsKey(id)&&!s.MobileRuntimeRecords.ContainsKey(id);
    }
    internal static void Validate(OnlineState s)
    {
        if(s.MobileFemaleProfile is null)
        {if(s.MobileFemaleEquipments is not null)throw new InvalidDataException("mobile_female_equipment_requires_profile");return;}
        if(EquipmentWorld(s)?s.MobileFemaleEquipments is null:s.MobileFemaleEquipments is not null)throw new InvalidDataException("mobile_female_equipment_profile_mismatch");
        if(!Valid(s.MobileFemaleProfile)||s.MobileMetricRecords.Count!=s.Characters.Count||s.AdventurePlayers.Count!=s.Characters.Count||
            s.CombatTestWorld is not null||s.MobileEquipmentPreviews.Count!=0||s.MobileIronSpears is not null||s.MobileWeaponSupplies is not null||
            s.MobileWeaponInstances is not null||s.MobileEquipmentCombatWorld is not null||s.MobileRuntimeRecords.Count!=0)
            throw new InvalidDataException("mobile_female_world_profile_incompatible");
        foreach(var id in s.Characters.Keys)
        {
            if(!Eligible(s,id)||!s.MobileMetricRecords.TryGetValue(id,out var r)||r is null||r.Policy!=NewMobileRepeatedMetricProfile.PolicyId||
               r.GrowthPolicy is not null||r.PracticeSkill is not null||r.BasicAttack is not null||r.Retaliations is not null||r.PlayerDeath is not null||
               r.Medicine is not null||r.HpMedicine is not null||r.MedicineShortcut is not null||r.HpMedicineShortcut is not null||
               MobileMetricStorePolicy.MapOf(r).MobileMapId!=25||MobileMetricStorePolicy.MapOf(r).AllowsPortalTravel||r.Migration!="fresh-fixed1e6-v1")
                throw new InvalidDataException("mobile_female_role_profile_incompatible");
        }
        MobileFemaleEquipmentPolicy.Validate(s);
    }
}
internal sealed partial class BusinessStore
{
    internal bool MobileFemaleProfileEnabled {get;}
}
