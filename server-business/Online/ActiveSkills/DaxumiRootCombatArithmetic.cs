using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Captured by the Host from the confirmed live target's source-pinned initial-write profile.
// No native NPC defense-property getter is claimed by these values.
internal sealed record DaxumiTargetDefenseSnapshot(
    [property:JsonRequired] string PolicyId,[property:JsonRequired] int Version,
    [property:JsonRequired] uint MapId,[property:JsonRequired] uint Uid,
    [property:JsonRequired] uint PrototypeId,[property:JsonRequired] uint ModelId,
    [property:JsonRequired] string SessionEpoch,[property:JsonRequired] long CreationGeneration,
    [property:JsonRequired] long TargetRevision,[property:JsonRequired] int FixedDefense1a,
    [property:JsonRequired] int ExternalPercent9e,[property:JsonRequired] int InternalPercent9d)
{
    [JsonRequired] public string? SourceDescriptorSha256 {get;init;}
    [JsonRequired] public string? SourceRowSha256 {get;init;}
}
internal sealed record DaxumiRootAmplifierTrace(
    [property:JsonRequired] DaxumiTargetDefenseSnapshot Snapshot,
    [property:JsonRequired] int MagicId,[property:JsonRequired] int ResolvedZ,
    [property:JsonRequired] ProbabilityDraw? Draw,[property:JsonRequired] int GroupPercent);

internal static class DaxumiRootCombatArithmetic
{
    internal const string Contract="NEW-daxumi41-L1-real-glove-Type1-ID4-primary-v1";
    internal const string DefensePolicyId=SourceTargetDefense.PolicyId;
    // Historical Catalog45 recipe only. Current definitions bind the v2 source-defense digest.
    internal const string CanonicalRules="source41-mobile11075-L1-damage_life-X200-PB20-PD100-PX100;source-DamageType1-Series7-UseAR1;"+
        "source-ID4-damage_attack_enemy_def_add-Z2-PD100-PX100-before-ID10-independent-probability;"+
        "NEW-root1183-target-defense-snapshot-v1-v1-from-confirmed-current-map8-1183-4058-target-policy-fixed4-external9e3-internal9d3;"+
        "accepted-epoch-UID-creation-revision-frozen;impact-same-target-policy-revision-may-advance-for-real-heartbeat;"+
        "source-positiveZ-times-external9e-add-percent-points-no-divide-no-defense-mutation;group6-before-Type1-defense;"+
        "source-default-cost_gas_point2-NEW-reduction0-percent0;real1005-Detail0-WeaponLimit1-NEW-bit-rule-not-native-learning;"+
        "NEW-L1-route0-fivebase10-Dacheng-accuracy120-source-hitcap95;actual-Type1-mode0-glove-actor-and-weapon-sampling;"+
        "NEW-probability3877+29573-external1664525+1013904223;hit-amplifier-factor-actor-two-P0-overrides-weapon-critical;"+
        "NEW-penetration10-Series7-indices0,0;original-Burst11-range96-missile48-wait10-no-unit-conversion;"+
        "source-Former38-NEW-direct-catalog-selection;single-primary-no-original-missile-collision-or-186187-selector-or-fetter";
    internal static void ValidateSource()
    {
        var row=DaxumiSource.Row(41,1);
        if(DaxumiSource.RootSkill!=41||DaxumiSource.DisplaySkill!=11075||DaxumiSource.FormerSkill!=38||
           row.SkillId!=41||row.Level!=1||row.BurstRaw!=11||row.UseRange!=96||row.DamageX!=200||row.DefenseAmplifierZ!=2||
           DaxumiSource.GasCost(10)!=2||DaxumiSource.GasCost(2)!=2||
           row.DamageVector!="damage_life,0,0,0,0,0,0,0,200,0,0,0,20,0,100,100"||
           row.AmplifierVector!="damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100")
            throw new InvalidDataException("daxumi_root_exact_source41_L1");
        _=SourceType1PrimaryParameters.Current.Require(41,1);
    }
    internal static void ValidateDefense(DaxumiTargetDefenseSnapshot? target)
    {
        if(target is null||target.PolicyId!=DefensePolicyId||target.Version!=SourceTargetDefense.Version||target.MapId!=8||
           !MobileBladeRootFieldContract.IsTarget(target.Uid)||target.PrototypeId!=1183||target.ModelId!=4058||
           !MobileBladeRootCombatPolicy.IsEpoch(target.SessionEpoch)||target.CreationGeneration<1||target.TargetRevision<1||
           target.SourceDescriptorSha256!=SourceTargetDefense.ConfigurationSha256||target.SourceRowSha256!=SourceTargetDefense.Descriptor.RowSha256)
            throw new InvalidDataException("daxumi_target_defense_snapshot");
        var writes=OrdinaryGsTemplateAdapters.Current.DefenseFor(target.PrototypeId,target.ModelId);
        if(target.FixedDefense1a!=writes.Single(w=>w.AttributeIndex==0x1a).Value||target.ExternalPercent9e!=writes.Single(w=>w.AttributeIndex==0x9e).Value||target.InternalPercent9d!=writes.Single(w=>w.AttributeIndex==0x9d).Value)
            throw new InvalidDataException("daxumi_source_defense_values");
    }
    internal static void RequireDefenseIdentity(DaxumiTargetDefenseSnapshot? target,uint uid,string? epoch,long creation)
    {
        ValidateDefense(target);
        if(target!.Uid!=uid||target.SessionEpoch!=epoch||target.CreationGeneration!=creation)
            throw new InvalidDataException("daxumi_target_defense_identity");
    }
    internal static void ValidateAccepted(OnlineState state,StoredMobileTumoCast cast)
    {
        if(cast.SourceSkillId==41)
            RequireDefenseIdentity(cast.TargetDefense,MobileBladeRootCombatPolicy.TargetUidFor(state,cast),cast.TargetSessionEpoch,cast.TargetCreation);
        else if(cast.TargetDefense is not null)throw new InvalidDataException("daxumi_defense_forbidden_for_other_root");
    }
    internal static BladeRootCombatTrace Resolve(LuohanMagicAttackSnapshot snapshot,int hp,uint probabilitySeed,uint externalSeed,
        MobileBladeTargetHealthPolicy health,MobileDachengPassiveGrant? grant,DaxumiTargetDefenseSnapshot targetDefense)=>
        LuohanRootCombatArithmetic.ResolveDaxumi(snapshot,hp,probabilitySeed,externalSeed,health,grant,targetDefense);
}
