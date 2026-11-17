using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// NEW private test RNG ownership. The arithmetic uses the recovered LCG;
// this per-character stream is deliberately not the original global stream.
internal sealed record StoredMobileBladeRootCombat
{
    [JsonRequired] public int Version{get;init;}
    [JsonRequired] public uint Character{get;init;}
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public long Revision{get;init;}
    [JsonRequired] public uint InitialProbabilitySeed{get;init;}
    [JsonRequired] public uint ProbabilitySeed{get;init;}
    [JsonRequired] public long DrawCount{get;init;}
    // Nullable only to let an old catalog3 file reach the exact fresh-save diagnostic.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? InitialExternalSeed{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public uint? ExternalSeed{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? ExternalDrawCount{get;init;}
}

// A single committed root outcome, never a command to replay health on load.
// The Host owns the current live health lease and its publication transaction.
internal sealed record StoredMobileBladeRootImpact
{
    [JsonRequired] public long ResolvedMs{get;init;}
    [JsonRequired] public uint Frame{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? AcceptedCoreFrame{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public OrdinaryRootCollision? OrdinaryCollision{get;init;}
    [JsonRequired] public string TargetSessionEpoch{get;init;}="";
    [JsonRequired] public uint MapId{get;init;}
    [JsonRequired] public uint TargetUid{get;init;}
    [JsonRequired] public long TargetCreation{get;init;}
    [JsonRequired] public long TargetRevision{get;init;}
    [JsonRequired] public int MaximumHp{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MobileBladeTargetHealthPolicy? TargetHealth{get;init;}
    [JsonRequired] public BladeRootCombatTrace Trace{get;init;}=null!;
}

internal static class MobileBladeRootCombatPolicy
{
    internal const int Version=48,FieldVersion=49,EnduranceVersion=50;
    internal const int V2Version=51,V2FieldVersion=52,V2EnduranceVersion=53;
    internal const int RegisteredCostVersion=61,RegisteredCostFieldVersion=62,RegisteredCostEnduranceVersion=63;
    internal const int WuchangKnockbackVersion=MobileWuchangKnockbackProfileContract.WorldVersion;
    internal const string SeparateFreshError="blade_root_combat_requires_separate_fresh_save";
    internal const string FieldSeparateFreshError="blade_root_field_requires_separate_fresh_save";
    internal const string EnduranceSeparateFreshError="blade_root_endurance_requires_separate_fresh_save";
    // Recompute the exact sealed catalog3 identities from unchanged old records.
    // The append-only catalog4 must never turn a recognized old file into a
    // generic corruption error or silently reinterpret its RNG/receipt shape.
    internal static readonly string LegacyHash=AdventureInitialPolicy.Digest(MobileBladeRootCombatContract.RuntimeMode+
        "|male1011-fresh-only|cast-owner-v3|real-one-blade0-3-53|portal25-8-existing|known28732|"+
        BladeRootCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyFieldHash=AdventureInitialPolicy.Digest(MobileBladeRootFieldContract.RuntimeMode+
        "|cast-owner-v4|exact-target-uid-epoch-creation|hp144|"+MobileBladeRootFieldContract.DirectoryDigest+"|"+LegacyHash);
    internal static readonly string LegacyEnduranceHash=AdventureInitialPolicy.Digest(MobileBladeRootEnduranceContract.RuntimeMode+
        "|cast-owner-v5|exact-target-uid-epoch-creation-health-policy|NEW-single28732-test144x10-v1|base-world="+LegacyHash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    // Exact catalog4 legacy hashes still use only the sealed three records.
    internal static readonly string LegacyCatalog4Hash=AdventureInitialPolicy.Digest(LegacyHash+
        "|catalog4|cast-owner-v6|independent-external-seed-and-accepted-attack-snapshot|"+
        ZhanmoRootCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog4FieldHash=AdventureInitialPolicy.Digest(LegacyFieldHash+"|catalog4|cast-owner-v7|"+LegacyCatalog4Hash);
    internal static readonly string LegacyCatalog4EnduranceHash=AdventureInitialPolicy.Digest(LegacyEnduranceHash+"|catalog4|cast-owner-v8|"+LegacyCatalog4Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    // Catalog5 remains an exact recognized legacy world, not a migration.
    internal static readonly string LegacyCatalog5Hash=AdventureInitialPolicy.Digest(LegacyCatalog4Hash+
        "|catalog5|cast-owner-v9|closed-physical-source24-or27-same-dual-RNG|"+
        RanmuRootCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24 or 27).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog5FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog4FieldHash+"|catalog5|cast-owner-v10|"+LegacyCatalog5Hash);
    internal static readonly string LegacyCatalog5EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog4EnduranceHash+"|catalog5|cast-owner-v11|"+LegacyCatalog5Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24 or 27).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    // Catalog6 remains an exact recognized legacy world, not a migration.
    internal static readonly string LegacyCatalog6Hash=AdventureInitialPolicy.Digest(LegacyCatalog5Hash+
        "|catalog6|cast-owner-v12|closed-physical-source24-or25-or27-same-dual-RNG|"+
        FengmoRootCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24 or 27 or 25).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog6FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog5FieldHash+"|catalog6|cast-owner-v13|"+LegacyCatalog6Hash);
    internal static readonly string LegacyCatalog6EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog5EnduranceHash+"|catalog6|cast-owner-v14|"+LegacyCatalog6Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24 or 27 or 25).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    // Catalog7 remains an exact recognized legacy world, not a migration.
    internal static readonly string LegacyCatalog7Hash=AdventureInitialPolicy.Digest(LegacyCatalog6Hash+
        "|catalog7|cast-owner-v15|closed-physical-source24-or25-or27-or28-same-dual-RNG|"+
        WuchangRootCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24 or 27 or 25 or 28).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog7FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog6FieldHash+"|catalog7|cast-owner-v16|"+LegacyCatalog7Hash);
    internal static readonly string LegacyCatalog7EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog6EnduranceHash+"|catalog7|cast-owner-v17|"+LegacyCatalog7Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog9All.Where(d=>d.SourceSkillId is 2359 or 2360 or 24 or 27 or 25 or 28).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog8Hash=AdventureInitialPolicy.Digest(LegacyCatalog7Hash+
        "|catalog8|cast-owner-v18|closed-physical-source24-or25-or27-or28-or31-same-dual-RNG|"+
        DamoRootCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog9All.Select(d=>d.SourceSkillId==31?BladeRootCombatDefinitions.LegacyDamo:d).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog8FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog7FieldHash+"|catalog8|cast-owner-v19|"+LegacyCatalog8Hash);
    internal static readonly string LegacyCatalog8EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog7EnduranceHash+"|catalog8|cast-owner-v20|"+LegacyCatalog8Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog9All.Select(d=>d.SourceSkillId==31?BladeRootEnduranceDefinitions.LegacyDamo:d).Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog9Hash=AdventureInitialPolicy.Digest(LegacyCatalog8Hash+
        "|catalog9|cast-owner-v21|Damo31-next172-once-ordinal2-core18-after-first-impact|"+
        DamoNextCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog9All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog9FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog8FieldHash+"|catalog9|cast-owner-v22|"+LegacyCatalog9Hash);
    internal static readonly string LegacyCatalog9EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog8EnduranceHash+"|catalog9|cast-owner-v23|"+LegacyCatalog9Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog9All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog10Hash=AdventureInitialPolicy.Digest(LegacyCatalog9Hash+
        "|catalog10|cast-owner-v24|fresh-source30-grant-owner-rev2-accepted-frozen|"+MobileDachengPassiveContract.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog10All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog10FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog9FieldHash+"|catalog10|cast-owner-v25|"+LegacyCatalog10Hash);
    internal static readonly string LegacyCatalog10EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog9EnduranceHash+"|catalog10|cast-owner-v26|"+LegacyCatalog10Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog10All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog11Hash=AdventureInitialPolicy.Digest(LegacyCatalog10Hash+
        "|catalog11|cast-owner-v27|Wuchang28-next1910-once-ordinal2-core11-after-first-impact|"+
        WuchangNextCombatArithmetic.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog11All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog11FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog10FieldHash+"|catalog11|cast-owner-v28|"+LegacyCatalog11Hash);
    internal static readonly string LegacyCatalog11EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog10EnduranceHash+"|catalog11|cast-owner-v29|"+LegacyCatalog11Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog11All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog12Hash=AdventureInitialPolicy.Digest(LegacyCatalog11Hash+
        "|catalog12|cast-owner-v30|accepted-per-definition-UTC-cooldown-frozen|"+MobileBladeCooldownContract.CanonicalRules+"|"+
        string.Join("|",BladeRootCombatDefinitions.Catalog12All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog12FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog11FieldHash+"|catalog12|cast-owner-v31|"+LegacyCatalog12Hash);
    internal static readonly string LegacyCatalog12EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog11EnduranceHash+"|catalog12|cast-owner-v32|"+LegacyCatalog12Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog12All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog13Hash=AdventureInitialPolicy.Digest(LegacyCatalog12Hash+
        "|catalog13|cast-owner-v33|true-glove1005-Gas10-Type1-accepted-weapon-and-resource|"+MobileLuohanRootContract.CanonicalRules+"|"+
        LuohanRootCombatArithmetic.CanonicalRules+"|"+string.Join("|",BladeRootCombatDefinitions.Catalog13All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog13FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog12FieldHash+"|catalog13|cast-owner-v34|"+LegacyCatalog13Hash);
    internal static readonly string LegacyCatalog13EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog12EnduranceHash+"|catalog13|cast-owner-v35|"+LegacyCatalog13Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog13All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog14Hash=AdventureInitialPolicy.Digest(LegacyCatalog13Hash+
        "|catalog14|cast-owner-v36|Jiaye36-primary-closed-Type1-real-glove-Gas1|"+MobileJiayeRootContract.CanonicalRules+"|"+
        JiayeRootCombatArithmetic.CanonicalRules+"|"+string.Join("|",BladeRootCombatDefinitions.Catalog14All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog14FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog13FieldHash+"|catalog14|cast-owner-v37|"+LegacyCatalog14Hash);
    internal static readonly string LegacyCatalog14EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog13EnduranceHash+"|catalog14|cast-owner-v38|"+LegacyCatalog14Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog14All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog15Hash=AdventureInitialPolicy.Digest(LegacyCatalog14Hash+
        "|catalog15|cast-owner-v39|Weituo38-primary-closed-Type1-real-glove-Gas2|"+MobileWeituoRootContract.CanonicalRules+"|"+
        WeituoRootCombatArithmetic.CanonicalRules+"|"+string.Join("|",BladeRootCombatDefinitions.Catalog15All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog15FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog14FieldHash+"|catalog15|cast-owner-v40|"+LegacyCatalog15Hash);
    internal static readonly string LegacyCatalog15EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog14EnduranceHash+"|catalog15|cast-owner-v41|"+LegacyCatalog15Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog15All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog16Hash=AdventureInitialPolicy.Digest(LegacyCatalog15Hash+
        "|catalog16|cast-owner-v42|Wenshu39-primary-closed-Type1-real-glove-Gas2|"+MobileWenshuRootContract.CanonicalRules+"|"+
        WenshuRootCombatArithmetic.CanonicalRules+"|"+string.Join("|",BladeRootCombatDefinitions.Catalog16All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog16FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog15FieldHash+"|catalog16|cast-owner-v43|"+LegacyCatalog16Hash);
    internal static readonly string LegacyCatalog16EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog15EnduranceHash+"|catalog16|cast-owner-v44|"+LegacyCatalog16Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog16All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog17Hash=AdventureInitialPolicy.Digest(LegacyCatalog16Hash+
        "|catalog17|cast-owner-v45|Daxumi41-primary-ID4-target-defense-snapshot-Type1-real-glove-Gas2|"+MobileDaxumiRootContract.CanonicalRules+"|"+
        DaxumiRootCombatArithmetic.CanonicalRules+"|"+string.Join("|",BladeRootCombatDefinitions.Catalog17All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string LegacyCatalog17FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog16FieldHash+"|catalog17|cast-owner-v46|"+LegacyCatalog17Hash);
    internal static readonly string LegacyCatalog17EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog16EnduranceHash+"|catalog17|cast-owner-v47|"+LegacyCatalog17Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog17All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string Hash=AdventureInitialPolicy.Digest(LegacyCatalog17Hash+
        "|catalog18|cast-owner-v48|Fuhu46-primary-X70Z90-Type1-real-staff-MP8|"+MobileFuhuRootContract.CanonicalRules+"|"+
        FuhuRootCombatArithmetic.CanonicalRules+"|"+MobileFuhuWeaponCatalog.Policy+"|"+string.Join("|",BladeRootCombatDefinitions.Catalog18All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string FieldHash=AdventureInitialPolicy.Digest(LegacyCatalog17FieldHash+"|catalog18|cast-owner-v49|"+Hash);
    internal static readonly string EnduranceHash=AdventureInitialPolicy.Digest(LegacyCatalog17EnduranceHash+"|catalog18|cast-owner-v50|"+Hash+"|"+
        string.Join("|",BladeRootEnduranceDefinitions.Catalog18All.Select(d=>d.DefinitionId+":"+d.ConfigurationDigest)));
    internal static readonly string V2Hash=AdventureInitialPolicy.Digest(Hash+"|cost-v2|"+MobileBladeManaV2Contract.SourceDigest);
    internal static readonly string V2FieldHash=AdventureInitialPolicy.Digest(FieldHash+"|cost-v2|"+MobileBladeManaV2Contract.SourceDigest);
    internal static readonly string V2EnduranceHash=AdventureInitialPolicy.Digest(EnduranceHash+"|cost-v2|"+MobileBladeManaV2Contract.SourceDigest);
    internal static bool CostV2WorldEnabled(OnlineState state)=>state.MobileTumoWorld is{} m&&(
        m.Version==V2Version&&m.Policy==MobileBladeRootCombatContract.RuntimeMode&&m.Sha256==V2Hash||
        m.Version==V2FieldVersion&&m.Policy==MobileBladeRootFieldContract.RuntimeMode&&m.Sha256==V2FieldHash||
        m.Version==V2EnduranceVersion&&m.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&m.Sha256==V2EnduranceHash);
    internal static readonly string RegisteredCostHash=AdventureInitialPolicy.Digest(V2Hash+"|registered-cost-domains|"+MobileSkillCostDomains.SourceDigest+"|type1-source-defense-v3="+SourceTargetDefense.ConfigurationSha256);
    internal static readonly string RegisteredCostFieldHash=AdventureInitialPolicy.Digest(V2FieldHash+"|registered-cost-domains|"+MobileSkillCostDomains.SourceDigest+"|type1-source-defense-v3="+SourceTargetDefense.ConfigurationSha256);
    internal static readonly string RegisteredCostEnduranceHash=AdventureInitialPolicy.Digest(V2EnduranceHash+"|registered-cost-domains|"+MobileSkillCostDomains.SourceDigest+"|type1-source-defense-v3="+SourceTargetDefense.ConfigurationSha256+"|source-health="+SourceTargetHealth.ConfigurationSha256);
    internal static readonly string QiongtuSurvivalEnduranceHash=AdventureInitialPolicy.Digest(RegisteredCostEnduranceHash+"|"+MobileQiongtuSurvivalProfileContract.CanonicalRules);
    internal static readonly string WuchangKnockbackEnduranceHash=AdventureInitialPolicy.Digest(RegisteredCostEnduranceHash+"|"+MobileWuchangKnockbackProfileContract.CanonicalRules);
    internal static bool QiongtuSurvivalWorldEnabled(OnlineState state)=>state.MobileTumoWorld is{} m&&m.Version==MobileQiongtuSurvivalProfileContract.WorldVersion&&m.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&m.Sha256==QiongtuSurvivalEnduranceHash;
    internal static bool WuchangKnockbackWorldEnabled(OnlineState state)=>state.MobileTumoWorld is{} m&&m.Version==WuchangKnockbackVersion&&m.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&m.Sha256==WuchangKnockbackEnduranceHash;
    internal static bool RegisteredCostWorldEnabled(OnlineState state)=>state.MobileTumoWorld is{} m&&(
        m.Version==RegisteredCostVersion&&m.Policy==MobileBladeRootCombatContract.RuntimeMode&&m.Sha256==RegisteredCostHash||
        m.Version==RegisteredCostFieldVersion&&m.Policy==MobileBladeRootFieldContract.RuntimeMode&&m.Sha256==RegisteredCostFieldHash||
        m.Version==RegisteredCostEnduranceVersion&&m.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&m.Sha256==RegisteredCostEnduranceHash||
        QiongtuSurvivalWorldEnabled(state)||WuchangKnockbackWorldEnabled(state));
    internal static int CatalogVersion(OnlineState state)=>RegisteredCostWorldEnabled(state)?46:CostV2WorldEnabled(state)?45:44;
    internal static bool IsLegacyCatalogWorld(OnlineState state)=>state.MobileTumoWorld is{} marker&&(
        marker.Version==3&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyHash||
        marker.Version==4&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyFieldHash||
        marker.Version==5&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyEnduranceHash||
        marker.Version==6&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog4Hash||
        marker.Version==7&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog4FieldHash||
        marker.Version==8&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog4EnduranceHash||
        marker.Version==9&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog5Hash||
        marker.Version==10&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog5FieldHash||
        marker.Version==11&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog5EnduranceHash||
        marker.Version==12&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog6Hash||
        marker.Version==13&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog6FieldHash||
        marker.Version==14&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog6EnduranceHash||
        marker.Version==15&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog7Hash||
        marker.Version==16&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog7FieldHash||
        marker.Version==17&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog7EnduranceHash||
        marker.Version==18&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog8Hash||
        marker.Version==19&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog8FieldHash||
        marker.Version==20&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog8EnduranceHash||
        marker.Version==21&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog9Hash||
        marker.Version==22&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog9FieldHash||
        marker.Version==23&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog9EnduranceHash||
        marker.Version==24&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog10Hash||
        marker.Version==25&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog10FieldHash||
        marker.Version==26&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog10EnduranceHash||
        marker.Version==27&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog11Hash||
        marker.Version==28&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog11FieldHash||
        marker.Version==29&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog11EnduranceHash||
        marker.Version==30&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog12Hash||
        marker.Version==31&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog12FieldHash||
        marker.Version==32&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog12EnduranceHash||
        marker.Version==33&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog13Hash||
        marker.Version==34&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog13FieldHash||
        marker.Version==35&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog13EnduranceHash||
        marker.Version==36&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog14Hash||
        marker.Version==37&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog14FieldHash||
        marker.Version==38&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog14EnduranceHash||
        marker.Version==39&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog15Hash||
        marker.Version==40&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog15FieldHash||
        marker.Version==41&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog15EnduranceHash||
        marker.Version==42&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog16Hash||
        marker.Version==43&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog16FieldHash||
        marker.Version==44&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog16EnduranceHash||
        marker.Version==45&&marker.Policy==MobileBladeRootCombatContract.RuntimeMode&&marker.Sha256==LegacyCatalog17Hash||
        marker.Version==46&&marker.Policy==MobileBladeRootFieldContract.RuntimeMode&&marker.Sha256==LegacyCatalog17FieldHash||
        marker.Version==47&&marker.Policy==MobileBladeRootEnduranceContract.RuntimeMode&&marker.Sha256==LegacyCatalog17EnduranceHash);
    // Source-defense domains never reinterpret a historical stored snapshot.
    internal static bool SingleWorldEnabled(OnlineState state)=>RegisteredCostWorldEnabled(state)&&state.MobileTumoWorld!.Version==RegisteredCostVersion;
    internal static bool FieldWorldEnabled(OnlineState state)=>RegisteredCostWorldEnabled(state)&&state.MobileTumoWorld!.Version==RegisteredCostFieldVersion;
    internal static bool EnduranceWorldEnabled(OnlineState state)=>RegisteredCostWorldEnabled(state)&&state.MobileTumoWorld!.Version is RegisteredCostEnduranceVersion or MobileQiongtuSurvivalProfileContract.WorldVersion or WuchangKnockbackVersion;
    internal static bool WorldEnabled(OnlineState state)=>SingleWorldEnabled(state)||FieldWorldEnabled(state)||EnduranceWorldEnabled(state);
    internal static int LedgerVersion(OnlineState state)=>WorldEnabled(state)?state.MobileTumoWorld!.Version:throw new InvalidDataException("blade_root_world_version");
    internal static MobileBladeTargetHealthPolicy HealthPolicy(OnlineState state)=>RegisteredSkillTargetStore.Enabled(state)?RegisteredSkillTargets.Health:EnduranceWorldEnabled(state)?
        MobileBladeRootEnduranceContract.TargetHealth:MobileBladeRootEnduranceContract.StandardHealth;
    internal static MobileBladeTargetHealthPolicy TargetHealthFor(OnlineState state,StoredMobileTumoCast cast)
    {
        bool endurance=EnduranceWorldEnabled(state);
        if(endurance?cast.TargetHealth!=HealthPolicy(state):cast.TargetHealth is not null)
            throw new InvalidDataException("blade_root_accepted_target_health");
        return HealthPolicy(state);
    }
    internal static void RequireAcceptedTargetUid(OnlineState state,uint? uid)
    {
        if(RegisteredSkillTargetStore.Enabled(state)?uid is not uint registeredUid||!MobileConfiguredSpawnCatalog.IsMonster(registeredUid):EnduranceWorldEnabled(state)?uid is not uint enduranceUid||!MobileBladeEnduranceCampContract.IsTarget(enduranceUid):
           FieldWorldEnabled(state)?uid is not uint actual||!MobileBladeRootFieldContract.IsTarget(actual):uid is not null)
            throw new InvalidDataException("blade_root_accepted_target_uid");
    }
    internal static uint TargetUidFor(OnlineState state,StoredMobileTumoCast cast)
    {
        RequireAcceptedTargetUid(state,cast.TargetUid);
        return cast.TargetUid??MobileBladeRootCombatContract.TargetUid;
    }
    internal static bool IsEpoch(string? value)=>value is{Length:32}&&value.All(char.IsAsciiHexDigit);

    internal static void Open(OnlineState state,bool fileExisted,bool field=false,bool endurance=false,bool qiongtuSurvival=false,bool wuchangKnockback=false)
    {
        // Recognize old modes before inspecting their nullable new fields. No
        // account, item, receipt or marker is migrated into combat implicitly.
        if(IsLegacyCatalogWorld(state))throw new InvalidDataException(MobileBladeRootCombatContract.CatalogFreshError);
        if(field&&endurance||qiongtuSurvival&&(!endurance||field)||wuchangKnockback&&(!endurance||field||qiongtuSurvival))throw new InvalidDataException("blade_root_target_modes_exclusive");
        string error=endurance?EnduranceSeparateFreshError:field?FieldSeparateFreshError:SeparateFreshError;
        if(MobileTumoDemoPolicy.IsLegacyWorld(state)||MobileTumoDemoPolicy.DemoWorldEnabled(state))
            throw new InvalidDataException(error);
        if(fileExisted)
        {
            if(!(wuchangKnockback?WuchangKnockbackWorldEnabled(state):qiongtuSurvival?QiongtuSurvivalWorldEnabled(state):endurance?EnduranceWorldEnabled(state)&&!QiongtuSurvivalWorldEnabled(state)&&!WuchangKnockbackWorldEnabled(state):field?FieldWorldEnabled(state):SingleWorldEnabled(state))||state.MobileBladeRootCombats is null)
                throw new InvalidDataException(error);
            return;
        }
        if(state.Accounts.Count!=0||state.Characters.Count!=0||state.AdventurePlayers.Count!=0||state.Gameplay.Actors.Count!=0||
           state.MobileFemaleProfile is not null||state.MobileTumoWorld is not null||state.MobileTumoWeapons is not null||
           state.MobileTumoCasts is not null||state.MobileBladeRootCombats is not null||state.MobileDachengPassives is not null)
            throw new InvalidDataException(error);
        state.MobileTumoWorld=new(){Version=wuchangKnockback?WuchangKnockbackVersion:qiongtuSurvival?MobileQiongtuSurvivalProfileContract.WorldVersion:endurance?RegisteredCostEnduranceVersion:field?RegisteredCostFieldVersion:RegisteredCostVersion,
            Policy=endurance?MobileBladeRootEnduranceContract.RuntimeMode:field?MobileBladeRootFieldContract.RuntimeMode:MobileBladeRootCombatContract.RuntimeMode,
            Sha256=wuchangKnockback?WuchangKnockbackEnduranceHash:qiongtuSurvival?QiongtuSurvivalEnduranceHash:endurance?RegisteredCostEnduranceHash:field?RegisteredCostFieldHash:RegisteredCostHash};
        state.MobileTumoWeapons=[];state.MobileTumoCasts=[];state.MobileBladeRootCombats=[];state.MobileDachengPassives=[];
    }

    internal static void InitializeFresh(OnlineState next,uint id)
    {
        if(!WorldEnabled(next)||next.MobileBladeRootCombats is null||next.MobileBladeRootCombats.ContainsKey(id)||
           !next.AdventurePlayers.TryGetValue(id,out var player)||!next.Gameplay.Actors.ContainsKey(id)||player.CharacterGeneration<1)
            throw new InvalidOperationException("blade_root_fresh_owner_required");
        byte[] seeds=RandomNumberGenerator.GetBytes(8);
        uint seed=QiongtuSurvivalWorldEnabled(next)?1u:BinaryPrimitives.ReadUInt32LittleEndian(seeds),external=BinaryPrimitives.ReadUInt32LittleEndian(seeds.AsSpan(4));
        next.MobileBladeRootCombats.Add(id,new(){Version=LedgerVersion(next),Character=id,Generation=player.CharacterGeneration,
            Revision=1,InitialProbabilitySeed=seed,ProbabilitySeed=seed,DrawCount=0,
            InitialExternalSeed=external,ExternalSeed=external,ExternalDrawCount=0});
    }

    // These two exact parent/child pairs are the complete executable domain.
    // The original table's general Next field never grants arbitrary execution.
    private static MobileBladeFollowupDefinition? FollowupFor(OnlineState state,StoredMobileTumoCast cast)
    {
        if(MobileQiongtuRootContract.IsQiongtu(cast.DefinitionId))return MobileQiongtuSubskillContract.Followup;
        var definition=MobileTumoDemoPolicy.DefinitionFor(state,cast);
        if(definition.Followup is null)return null;
        if(definition.SourceSkillId==31&&definition.Followup==MobileBladeRootCombatContract.DamoFollowup||
           definition.SourceSkillId==28&&definition.Followup==MobileBladeRootCombatContract.WuchangFollowup)
            return definition.Followup;
        throw new InvalidDataException("blade_followup_closed_parent_source");
    }
    internal static bool HasFollowup(OnlineState state,StoredMobileTumoCast cast)=>FollowupFor(state,cast) is not null;
    internal static IReadOnlyList<StoredMobileBladeRootImpact> Impacts(StoredMobileTumoCast cast)=>
        MobileLieyangTwoPolicy.Is(cast)?cast.LieyangTwo?.Impacts.Select(x=>x.Impact).ToArray()??[]:
        MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId)?cast.WuyingThree?.Impacts.Select(x=>x.Impact).ToArray()??[]:
        cast.RootImpact is null?[]:cast.FollowupImpact is null?[cast.RootImpact]:[cast.RootImpact,cast.FollowupImpact];
    internal static StoredMobileBladeRootImpact? ImpactAt(StoredMobileTumoCast? cast,int ordinal)=>
        cast is null||ordinal<1?null:Impacts(cast).ElementAtOrDefault(ordinal-1);
    internal static bool FirstPositiveBefore(StoredMobileTumoCast cast,int ordinal)=>Impacts(cast).Take(ordinal-1).Any(i=>i.Trace.Damage>0);
    internal static bool IsLethalThree(StoredMobileTumoCast cast)=>MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId)&&
        Impacts(cast) is{Count:>0 and <3} hits&&hits[^1].Trace.HpAfter==0;

    internal static bool ImpactPlanComplete(OnlineState state,StoredMobileTumoCast cast)
    {
        if(MobileLieyangTwoPolicy.Is(cast))return MobileLieyangTwoPolicy.Complete(cast.LieyangTwo);
        if(MobileOrdinaryRootCastPolicy.IsOrdinary(cast))return MobileOrdinaryRootCastPolicy.Complete(cast);
        if(MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId))return MobileWuyingThreePolicy.Complete(cast.WuyingThree);
        if(cast.RootImpact is null)return false;
        if(MobileQiongtuRootContract.IsQiongtu(cast.DefinitionId))
        {
            MobileQiongtuRootPolicy.ValidateChild(cast,MobileBladeRootCombatPolicy.QiongtuSurvivalWorldEnabled(state));
            return cast.RootImpact.Trace.HpAfter==0||cast.QiongtuSubskill is{Status:"not-eligible" or "not-selected"}||
                cast.QiongtuSubskill is{Status:"resolved"}&&cast.FollowupImpact is not null;
        }
        if(!HasFollowup(state,cast))return cast.FollowupImpact is null&&cast.FollowupSkipReason is null;
        return cast.RootImpact.Trace.HpAfter==0?
            cast.FollowupImpact is null&&cast.FollowupSkipReason==MobileBladeRootCombatContract.FirstImpactLethalSkip:
            cast.FollowupImpact is not null&&cast.FollowupSkipReason is null;
    }
    private static void ValidatePlan(OnlineState state,StoredMobileTumoCast cast)
    {
        MobileJingangRootPolicy.ValidateCleanup(cast);
        MobileLieyangTwoPolicy.Validate(cast,TargetUidFor(state,cast),TargetHealthFor(state,cast));
        if(MobileLieyangTwoPolicy.Is(cast))return;
        MobileWuyingThreePolicy.Validate(cast,cast.WuyingThree,TargetUidFor(state,cast),TargetHealthFor(state,cast));
        if(MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId))return;
        var plan=FollowupFor(state,cast);bool follow=plan is not null;
        if(MobileQiongtuRootContract.IsQiongtu(cast.DefinitionId))
        {
            if(cast.RootImpact is null)
            {
                if(cast.QiongtuSubskill is not null||cast.FollowupImpact is not null||cast.FirstImpactAcceptedCoreFrame is not null||
                   cast.FollowupDueAcceptedCoreFrame is not null||cast.FollowupSkipReason is not null)
                    throw new InvalidDataException("qiongtu_child_requires_primary");
            }
            else
            {
                MobileQiongtuRootPolicy.ValidateChild(cast,MobileBladeRootCombatPolicy.QiongtuSurvivalWorldEnabled(state));
                if(cast.FirstImpactAcceptedCoreFrame is not long initial||initial<1||cast.RootImpact.AcceptedCoreFrame!=initial||
                   cast.FollowupDueAcceptedCoreFrame is not long due||initial>long.MaxValue-MobileQiongtuSubskillContract.DelayAcceptedCoreFrames||
                   due!=initial+MobileQiongtuSubskillContract.DelayAcceptedCoreFrames)
                    throw new InvalidDataException("qiongtu_child_core_frame_anchor");
                var child=cast.QiongtuSubskill!;
                if(cast.RootImpact.Trace.HpAfter==0)
                {
                    if(cast.FollowupImpact is not null||cast.FollowupSkipReason!=MobileBladeRootCombatContract.FirstImpactLethalSkip||child.Status!="not-eligible")
                        throw new InvalidDataException("qiongtu_child_lethal_skip");
                }
                else if(child.Status is "not-eligible" or "not-selected")
                {
                    if(cast.FollowupImpact is not null||cast.FollowupSkipReason!=MobileQiongtuSubskillContract.SkipReason)
                        throw new InvalidDataException("qiongtu_child_skip_receipt");
                }
                else if(child.Status=="pending")
                {
                    if(cast.FollowupImpact is not null||cast.FollowupSkipReason is not null||cast.Status!="pending")
                        throw new InvalidDataException("qiongtu_child_pending_receipt");
                }
                else if(child.Status=="resolved")
                {
                    if(cast.FollowupImpact is null||cast.FollowupSkipReason is not null)
                        throw new InvalidDataException("qiongtu_child_resolved_receipt");
                }
                else if(child.Status=="terminated")
                {
                    if(cast.Status!="cancelled"||cast.FollowupImpact is not null)
                        throw new InvalidDataException("qiongtu_child_terminated_receipt");
                }
                else throw new InvalidDataException("qiongtu_child_plan_state");
                if(cast.FollowupImpact is{} qsecond&&
                   (qsecond.AcceptedCoreFrame is not long qframe||qframe<due||qsecond.ResolvedMs<cast.RootImpact.ResolvedMs||
                    qsecond.Frame<cast.RootImpact.Frame||qsecond.TargetRevision<cast.RootImpact.TargetRevision||
                    cast.RootImpact.Trace.Damage>0&&qsecond.TargetRevision==cast.RootImpact.TargetRevision))
                    throw new InvalidDataException("qiongtu_child_timing_or_revision");
            }
            if(cast.Status=="resolved"&&!ImpactPlanComplete(state,cast))throw new InvalidDataException("blade_root_resolved_without_complete_plan");
            return;
        }
        if(!follow)
        {
            if(cast.FollowupImpact is not null||cast.FirstImpactAcceptedCoreFrame is not null||cast.FollowupDueAcceptedCoreFrame is not null||
               cast.FollowupSkipReason is not null||cast.RootImpact?.AcceptedCoreFrame is not null)
                throw new InvalidDataException("blade_single_impact_plan");
        }
        else if(cast.RootImpact is not{} first)
        {
            if(cast.FollowupImpact is not null||cast.FirstImpactAcceptedCoreFrame is not null||cast.FollowupDueAcceptedCoreFrame is not null||cast.FollowupSkipReason is not null)
                throw new InvalidDataException("blade_followup_requires_first");
        }
        else
        {
            if(cast.FirstImpactAcceptedCoreFrame is not long initial||initial<1||first.AcceptedCoreFrame!=initial||
               cast.FollowupDueAcceptedCoreFrame is not long due||initial>long.MaxValue-plan!.DelayAcceptedCoreFrames||due!=initial+plan!.DelayAcceptedCoreFrames)
                throw new InvalidDataException("blade_followup_core_frame_anchor");
            if(first.Trace is null)throw new InvalidDataException("blade_first_trace_required");
            if(first.Trace.HpAfter==0)
            {
                if(cast.FollowupImpact is not null||cast.FollowupSkipReason!=MobileBladeRootCombatContract.FirstImpactLethalSkip)
                    throw new InvalidDataException("blade_first_lethal_requires_skip");
            }
            else if(cast.FollowupSkipReason is not null)throw new InvalidDataException("blade_nonlethal_skip_forbidden");
            if(cast.FollowupImpact is{} second&&
               (second.AcceptedCoreFrame is not long executed||executed<due||second.ResolvedMs<first.ResolvedMs||
                second.Frame<first.Frame||(second.TargetRevision<first.TargetRevision||first.Trace.Damage>0&&second.TargetRevision==first.TargetRevision)))
                throw new InvalidDataException("blade_followup_timing_or_revision");
        }
        if(cast.Status=="resolved"&&!ImpactPlanComplete(state,cast))throw new InvalidDataException("blade_root_resolved_without_complete_plan");
    }
    internal static void Validate(OnlineState state)
    {
        MobileWuchangKnockbackStorePolicy.ValidateWorld(state);
        if(IsLegacyCatalogWorld(state))throw new InvalidDataException(MobileBladeRootCombatContract.CatalogFreshError);
        if(!WorldEnabled(state))
        {
            if(state.MobileBladeRootCombats is not null||state.MobileDachengPassives is not null)throw new InvalidDataException("blade_root_marker_required");
            return;
        }
        if(state.MobileBladeRootCombats is null||state.MobileBladeRootCombats.Count!=state.Characters.Count||state.MobileTumoCasts is null)
            throw new InvalidDataException("blade_root_ledger_membership");
        MobileDachengPassivePolicy.Validate(state);
        int version=LedgerVersion(state);
        foreach(var id in state.Characters.Keys)
        {
            if(!state.MobileBladeRootCombats.TryGetValue(id,out var owner)||owner is null||owner.Version!=version||owner.Character!=id||
               !state.AdventurePlayers.TryGetValue(id,out var player)||owner.Generation!=player.CharacterGeneration||
               !state.MobileTumoCasts.TryGetValue(id,out var casts)||casts.Version!=version||casts.Casts is null)
                throw new InvalidDataException("blade_root_ledger_owner");
            if(owner.InitialExternalSeed is not uint external||owner.ExternalSeed is null||owner.ExternalDrawCount is null or <0)
                throw new InvalidDataException("blade_root_external_rng_required");
            uint seed=owner.InitialProbabilitySeed;long draws=0,externalDraws=0,impacts=0,ended=0,ordinaryEvents=0;
            foreach(var cast in casts.Casts)
            {
                if(!IsEpoch(cast.TargetSessionEpoch))throw new InvalidDataException("blade_root_accepted_epoch");
                DaxumiRootCombatArithmetic.ValidateAccepted(state,cast);
                MobileDachengPassivePolicy.ValidateAccepted(state,id,cast.DachengPassive);
                var definition=MobileTumoDemoPolicy.DefinitionFor(state,cast);
                uint targetUid=TargetUidFor(state,cast);var health=TargetHealthFor(state,cast);
                if(definition.SourceSkillId is 35 or 36 or 38 or 39 or 41 or 42 or 46 or 51)
                {
                    if(definition.SourceSkillId is 46 or 51)LuohanRootCombatArithmetic.ValidateFuhuSnapshot(state,id,cast.MagicAttack);
                    else LuohanRootCombatArithmetic.ValidateSnapshot(state,id,cast.MagicAttack);
                    if(cast.PhysicalAttack is not null||cast.MagicAttack!.WeaponGuid!=cast.WeaponGuid||cast.MagicAttack.WeaponSerial!=cast.WeaponSerial)
                        throw new InvalidDataException("luohan_accepted_weapon_mismatch");
                }
                else if(cast.MagicAttack is not null)throw new InvalidDataException("luohan_magic_snapshot_source");
                if(cast.ConfiguredAttack is not null)ConfiguredWeaponCombatPolicy.ValidateAccepted(state,id,cast);
                else if(definition.SourceSkillId is 2 or 3 or 6 or 24 or 27 or 25 or 28 or 31 or 2458 or 1056 or 116 or 722)
                {
                    if(definition.SourceSkillId is 116 or 722)RootWeaponLiveCombatAdapter.ValidateSnapshot(definition.SourceSkillId,state,id,cast.PhysicalAttack);
                    else if(definition.SourceSkillId==6)OrdinaryStaffRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
                    else if(definition.SourceSkillId==2)OrdinaryGloveRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
                    else ZhanmoRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
                    if(cast.PhysicalAttack!.WeaponGuid!=cast.WeaponGuid||cast.PhysicalAttack.WeaponSerial!=cast.WeaponSerial)
                        throw new InvalidDataException("zhanmo_accepted_weapon_mismatch");
                }
                else if(cast.PhysicalAttack is not null)throw new InvalidDataException("blade_monster_factor_forbids_attack_snapshot");
                MobileMeihuaRootPolicy.ValidateAccepted(state,id,cast);MobileJingangRootPolicy.ValidateAccepted(state,id,cast);
                MobileQiongtuRootPolicy.ValidateAccepted(state,id,cast);
                MobileGunsaoRootPolicy.ValidateAccepted(state,id,cast);
                MobileBawangRootPolicy.ValidateAccepted(state,id,cast);
                MobileMingjingRootPolicy.ValidateAccepted(state,id,cast);
                MobileLiuheRootPolicy.ValidateAccepted(state,id,cast);
                MobileOrdinaryRootCastPolicy.Validate(state,id,cast);
                ordinaryEvents+=MobileOrdinaryRootCastPolicy.EventCount(cast);
                if(cast.Status!="pending")ended++;
                ValidatePlan(state,cast);
                var committed=Impacts(cast);
                for(int ordinal=1;ordinal<=committed.Count;ordinal++)Check(committed[ordinal-1],ordinal);
                void Check(StoredMobileBladeRootImpact? impact,int ordinal)
                {
                    if(impact is null)return;
                    bool triple=MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId);
                    bool lieyang=MobileLieyangTwoPolicy.Is(cast);
                    bool followup=!triple&&!lieyang&&ordinal==2;
                    int source=cast.SubSkillAcceptance is not null?MobileSubSkillProfile.Selection(cast).SelectedSkill:lieyang?LieyangSource.CandidateImpact(ordinal).SourceSkillId:triple?MobileWuyingThreePolicy.SourceFor(ordinal):followup?FollowupFor(state,cast)!.SourceSkillId:definition.SourceSkillId;
                    if(impact.Trace is not{} trace||impact.ResolvedMs<cast.AcceptedMs||
                       (cast.Status!="pending"&&impact.ResolvedMs>cast.EndedMs)||
                       impact.TargetSessionEpoch!=cast.TargetSessionEpoch||!IsEpoch(impact.TargetSessionEpoch)||
                       impact.MapId!=8||impact.TargetUid!=targetUid||
                       impact.TargetCreation!=cast.TargetCreation||cast.TargetDefense is{} defense&&impact.TargetRevision<defense.TargetRevision||impact.TargetCreation<1||impact.TargetRevision<1||impact.MaximumHp!=health.MaxHp||impact.TargetHealth!=cast.TargetHealth||
                       trace.SourceSkillId!=source||trace.DisplaySkillId!=definition.DisplaySkillId||trace.SkillLevel!=definition.Level||
                       trace.ActualPlayerLevel!=1||trace.ActualPlayerRoute!=0||trace.SeedBefore!=seed||trace.HpBefore<1||trace.HpBefore>health.MaxHp)
                        throw new InvalidDataException("blade_root_impact_identity");
                    // Replay checks each ordinal and both streams. It is never a
                    // command to reapply either HP mutation after a cold load.
                    var exact=ResolveCast(state,id,cast,trace.HpBefore,seed,external,health,followup,triple?ordinal:null,lieyang?ordinal:null);
                    if(trace!=exact)throw new InvalidDataException("blade_root_impact_arithmetic");
                    seed=exact.SeedAfter;draws=checked(draws+exact.DrawCount);
                    if(exact.PhysicalAttack is{} sampled)
                    {external=sampled.ExternalSeedAfter;externalDraws=checked(externalDraws+sampled.ExternalDrawCount);}
                    if(exact.MagicAttack is{} magic)
                    {external=magic.ExternalSeedAfter;externalDraws=checked(externalDraws+magic.ExternalDrawCount);}
                    if(exact.OrdinaryAttack is{} ordinary)
                    {external=ordinary.ExternalSeedAfter;externalDraws=checked(externalDraws+ordinary.ExternalDrawCount);}
                    impacts++;
                }
            }
            int knockbackTransitions=casts.Casts.Sum(c=>c.WuchangKnockback?.TransitionCount??0);
            if(owner.ProbabilitySeed!=seed||owner.DrawCount!=draws||owner.ExternalSeed!=external||owner.ExternalDrawCount!=externalDraws||owner.Revision!=checked(impacts+1)||
               casts.Revision!=checked(1+casts.Casts.Count+impacts+ended+ordinaryEvents+(casts.GasSupplies?.Count??0)+knockbackTransitions))
                throw new InvalidDataException("blade_root_rng_chain");
        }
    }

    // Each call stages one ordinal in a private whole-save proposal. The Host
    // holds a new live-health lease through commit/publication for that ordinal.
    internal static StoredMobileBladeRootImpact StageImpact(OnlineState next,uint id,int generation,long sequence,long now,uint frame,
        string sessionEpoch,long targetCreation,long targetRevision,int hpBefore,uint? targetUid=null,long acceptedCoreFrame=0,MobileWenshuOrigin? ordinaryTargetPoint=null,long? ordinaryCoreFrame=null)=>
        StageOrdinal(next,id,generation,sequence,now,frame,sessionEpoch,targetCreation,targetRevision,hpBefore,targetUid,acceptedCoreFrame,false,ordinaryTargetPoint,ordinaryCoreFrame);
    internal static StoredMobileBladeRootImpact StageFollowupImpact(OnlineState next,uint id,int generation,long sequence,long now,uint frame,
        string sessionEpoch,long targetCreation,long targetRevision,int hpBefore,uint? targetUid,long acceptedCoreFrame)=>
        StageOrdinal(next,id,generation,sequence,now,frame,sessionEpoch,targetCreation,targetRevision,hpBefore,targetUid,acceptedCoreFrame,true);
    internal static StoredMobileBladeRootImpact StageWuyingThreeImpact(OnlineState next,uint id,int generation,long sequence,long now,uint frame,
        string sessionEpoch,long targetCreation,long targetRevision,int hpBefore,uint? targetUid,int ordinal,long elapsedFromFirstMs)=>
        StageOrdinal(next,id,generation,sequence,now,frame,sessionEpoch,targetCreation,targetRevision,hpBefore,targetUid,0,false,
            tripleOrdinal:ordinal,tripleElapsedFromFirstMs:elapsedFromFirstMs);
    internal static StoredMobileBladeRootImpact StageLieyangImpact(OnlineState next,uint id,int generation,long sequence,long now,uint frame,
        string sessionEpoch,long targetCreation,long targetRevision,int hpBefore,uint? targetUid,int ordinal,long elapsedFromAcceptanceMs)=>
        StageOrdinal(next,id,generation,sequence,now,frame,sessionEpoch,targetCreation,targetRevision,hpBefore,targetUid,0,false,
            lieyangOrdinal:ordinal,lieyangElapsedFromAcceptanceMs:elapsedFromAcceptanceMs);
    internal static StoredMobileBladeRootImpact StageJingangCleanupImpact(OnlineState next,uint id,int generation,long sequence,long now,uint frame,
        string sessionEpoch,long targetCreation,long targetRevision,int hpBefore,uint? targetUid,long elapsedFromAcceptanceMs)=>
        StageOrdinal(next,id,generation,sequence,now,frame,sessionEpoch,targetCreation,targetRevision,hpBefore,targetUid,0,false,jingangElapsedFromAcceptanceMs:elapsedFromAcceptanceMs);
    private static StoredMobileBladeRootImpact StageOrdinal(OnlineState next,uint id,int generation,long sequence,long now,uint frame,
        string sessionEpoch,long targetCreation,long targetRevision,int hpBefore,uint? targetUid,long acceptedCoreFrame,bool followup,MobileWenshuOrigin? ordinaryTargetPoint=null,long? ordinaryCoreFrame=null,int? tripleOrdinal=null,long? tripleElapsedFromFirstMs=null,int? lieyangOrdinal=null,long? lieyangElapsedFromAcceptanceMs=null,long? jingangElapsedFromAcceptanceMs=null)
    {
        RequireAcceptedTargetUid(next,targetUid);int version=LedgerVersion(next);var health=HealthPolicy(next);
        if(!WorldEnabled(next)||!MobileTumoDemoPolicy.Eligible(next,id)||
           next.AdventurePlayers[id].CharacterGeneration!=generation||!IsEpoch(sessionEpoch)||targetCreation<1||targetRevision<1||
           hpBefore<1||hpBefore>health.MaxHp||next.MobileBladeRootCombats?.GetValueOrDefault(id) is not{} owner||
           owner.Version!=version||owner.Character!=id||owner.Generation!=generation||owner.ExternalSeed is null||owner.ExternalDrawCount is null||
           next.MobileTumoCasts?.GetValueOrDefault(id) is not{} casts||casts.Version!=version)
            throw new InvalidOperationException("blade_root_impact_owner");
        var cast=casts.Casts.LastOrDefault()??throw new InvalidOperationException("blade_root_impact_cast");
        if(cast.Sequence!=sequence||cast.Status!="pending"||now<cast.AcceptedMs||
           cast.TargetCreation!=targetCreation||cast.TargetSessionEpoch!=sessionEpoch||cast.TargetUid!=targetUid)
            throw new InvalidOperationException("blade_root_impact_stale_or_duplicate");
        ConfiguredWeaponCombatPolicy.RequireCurrent(next,id,cast);
        DaxumiRootCombatArithmetic.ValidateAccepted(next,cast);
        if(cast.TargetDefense is{} targetDefense&&targetRevision<targetDefense.TargetRevision)
            throw new InvalidOperationException("daxumi_impact_revision_before_acceptance");
        _=TargetHealthFor(next,cast);ValidatePlan(next,cast);
        bool triple=MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId);
        bool lieyang=MobileLieyangTwoPolicy.Is(cast);bool jingang=MobileJingangRootPolicy.Is(cast);
        var plan=FollowupFor(next,cast);bool planned=plan is not null;
        if(jingang)
        {
            if(followup||planned||tripleOrdinal is not null||lieyangOrdinal is not null||tripleElapsedFromFirstMs is not null||lieyangElapsedFromAcceptanceMs is not null||
               cast.RootImpact is not null||cast.JingangCleanup is not null||jingangElapsedFromAcceptanceMs is not long elapsed||elapsed<MobileAggregatedQiExtensionContract.JingangCleanupMilliseconds)
                throw new InvalidOperationException("jingang_cleanup_early_stale_or_duplicate");
        }
        else if(jingangElapsedFromAcceptanceMs is not null)throw new InvalidOperationException("jingang_cleanup_elapsed_forbidden");
        else if(lieyang)
        {
            if(followup||tripleOrdinal is not null||tripleElapsedFromFirstMs is not null||lieyangOrdinal is not int o||o is <1 or >2||
                o!=Impacts(cast).Count+1||lieyangElapsedFromAcceptanceMs is not long elapsed||elapsed<LieyangSource.CandidateImpact(o).OffsetMilliseconds||
                MobileLieyangTwoPolicy.Complete(cast.LieyangTwo))throw new InvalidOperationException("lieyang_early_stale_or_duplicate");
        }
        else if(lieyangOrdinal is not null||lieyangElapsedFromAcceptanceMs is not null)throw new InvalidOperationException("lieyang_ordinal_forbidden");
        else if(triple)
        {
            if(followup||tripleOrdinal is not int o||o!=Impacts(cast).Count+1||o is <1 or >3||
               tripleElapsedFromFirstMs is not long elapsed||elapsed<MobileWuyingThreePolicy.DelayFor(o)||
               MobileWuyingThreePolicy.Complete(cast.WuyingThree))throw new InvalidOperationException("wuying_three_early_stale_or_duplicate");
        }
        else if(tripleOrdinal is not null||tripleElapsedFromFirstMs is not null)throw new InvalidOperationException("wuying_three_ordinal_forbidden");
        else if(!followup)
        {
            if(cast.RootImpact is not null||cast.FollowupImpact is not null||planned&&(acceptedCoreFrame<1||acceptedCoreFrame>long.MaxValue-plan!.DelayAcceptedCoreFrames))
                throw new InvalidOperationException("blade_root_first_impact_plan");
        }
        else
        {
            if(!planned||cast.RootImpact is not{} first||first.Trace.HpAfter==0||cast.FollowupImpact is not null||cast.FollowupSkipReason is not null||
               cast.FollowupDueAcceptedCoreFrame is not long due||acceptedCoreFrame<due||
               now<first.ResolvedMs||frame<first.Frame||(targetRevision<first.TargetRevision||first.Trace.Damage>0&&targetRevision==first.TargetRevision))
                throw new InvalidOperationException("blade_followup_early_stale_or_duplicate");
        }
        OrdinaryRootCollision? ordinaryCollision=null;
        if(MobileOrdinaryRootCastPolicy.IsOrdinary(cast))
        {
            if(followup||ordinaryCoreFrame is not long sourceFrame||now<(cast.OrdinaryMissile?.ActivatedMs??cast.AcceptedMs)||
               !MobileOrdinaryRootCastPolicy.IsCurrentWeaponValid(next,id,cast))throw new InvalidOperationException("ordinary_root_impact_lifecycle_or_weapon");
            MobileOrdinaryRootCastPolicy.RequireCollision(cast,sourceFrame,ordinaryTargetPoint);
            ordinaryCollision=new(sourceFrame,ordinaryTargetPoint!);
        }
        else if(ordinaryTargetPoint is not null||ordinaryCoreFrame is not null)throw new InvalidOperationException("ordinary_root_collision_forbidden");
        var trace=ResolveCast(next,id,cast,hpBefore,owner.ProbabilitySeed,owner.ExternalSeed.Value,health,followup,tripleOrdinal,lieyangOrdinal);
        cast=MobileSubSkillProfile.SelectForImpact(next,id,cast);
        var impact=new StoredMobileBladeRootImpact{OrdinaryCollision=ordinaryCollision,ResolvedMs=now,Frame=frame,AcceptedCoreFrame=planned?acceptedCoreFrame:null,
            TargetSessionEpoch=sessionEpoch,MapId=8,TargetUid=TargetUidFor(next,cast),TargetCreation=targetCreation,
            TargetRevision=targetRevision,MaximumHp=health.MaxHp,TargetHealth=cast.TargetHealth,Trace=trace};
        var qiongtuChild=!followup&&MobileQiongtuRootContract.IsQiongtu(cast.DefinitionId)?
            MobileQiongtuRootPolicy.CreateChildReceipt(cast,trace,checked(acceptedCoreFrame+MobileQiongtuSubskillContract.DelayAcceptedCoreFrames),MobileBladeRootCombatPolicy.QiongtuSurvivalWorldEnabled(next)):null;
        var after=jingang?MobileJingangRootPolicy.AppendCleanup(cast,jingangElapsedFromAcceptanceMs!.Value,impact):lieyang?cast with{LieyangTwo=MobileLieyangTwoPolicy.Append(cast,lieyangOrdinal!.Value,lieyangElapsedFromAcceptanceMs!.Value,impact,TargetUidFor(next,cast),health)}:
            triple?cast with{WuyingThree=MobileWuyingThreePolicy.Append(cast,cast.WuyingThree,tripleOrdinal!.Value,tripleElapsedFromFirstMs!.Value,impact,TargetUidFor(next,cast),health)}:
            followup?cast with{FollowupImpact=impact,QiongtuSubskill=cast.QiongtuSubskill is{} child?child with{Status="resolved",Impact=impact}:null}:cast with{RootImpact=impact,QiongtuSubskill=qiongtuChild,
            FirstImpactAcceptedCoreFrame=planned?acceptedCoreFrame:null,FollowupDueAcceptedCoreFrame=planned?checked(acceptedCoreFrame+plan!.DelayAcceptedCoreFrames):null,
            FollowupSkipReason=MobileQiongtuRootContract.IsQiongtu(cast.DefinitionId)?trace.HpAfter==0?MobileBladeRootCombatContract.FirstImpactLethalSkip:qiongtuChild?.Status is "not-eligible" or "not-selected"?MobileQiongtuSubskillContract.SkipReason:null:planned&&trace.HpAfter==0?MobileBladeRootCombatContract.FirstImpactLethalSkip:null};
        after=MobileAggregatedQiStorePolicy.StagePrimary(next,id,after);
        after=MobileAggregatedQiExtensionStorePolicy.StagePrimary(next,id,after);
        after=MobileAggregatedQiRecoveryStorePolicy.StagePrimary(next,id,after);
        // Compute all checked increments before publishing any proposal field.
        var nextCasts=casts with{Revision=checked(casts.Revision+1),Casts=[..casts.Casts.Take(casts.Casts.Count-1),after]};
        var nextOwner=owner with{Revision=checked(owner.Revision+1),ProbabilitySeed=trace.SeedAfter,DrawCount=checked(owner.DrawCount+trace.DrawCount),
            ExternalSeed=trace.PhysicalAttack?.ExternalSeedAfter??trace.MagicAttack?.ExternalSeedAfter??trace.OrdinaryAttack?.ExternalSeedAfter??owner.ExternalSeed,
            ExternalDrawCount=checked(owner.ExternalDrawCount.Value+(trace.PhysicalAttack?.ExternalDrawCount??trace.MagicAttack?.ExternalDrawCount??trace.OrdinaryAttack?.ExternalDrawCount??0))};
        var metric=next.MobileMetricRecords[id];var nextMetric=metric with{Revision=checked(metric.Revision+1)};
        long playerRevision=checked(next.AdventurePlayers[id].Revision+1);
        next.MobileTumoCasts![id]=nextCasts;next.MobileBladeRootCombats![id]=nextOwner;next.MobileMetricRecords[id]=nextMetric;
        next.AdventurePlayers[id].Revision=playerRevision;return impact;
    }
    private static BladeRootCombatTrace ResolveCast(OnlineState state,uint id,StoredMobileTumoCast cast,
        int hp,uint probabilitySeed,uint externalSeed,MobileBladeTargetHealthPolicy health,bool followup=false,int? tripleOrdinal=null,int? lieyangOrdinal=null)
    {
        var definition=MobileTumoDemoPolicy.DefinitionFor(state,cast);
        MobileDachengPassivePolicy.ValidateAccepted(state,id,cast.DachengPassive);
        if(MobileLieyangTwoPolicy.Is(cast))
        {
            if(followup||tripleOrdinal is not null||lieyangOrdinal is not int ordinal||cast.MagicAttack is not null||cast.OrdinaryAttack is not null)
                throw new InvalidDataException("lieyang_snapshot_or_ordinal");
            LieyangRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
            return LieyangRootCombatArithmetic.Resolve(ordinal,cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(lieyangOrdinal is not null)throw new InvalidDataException("lieyang_ordinal_forbidden");
        if(MobilePlayerRootBatch2Contract.IsWuyingThree(cast.DefinitionId))
        {
            if(followup||tripleOrdinal is not int ordinal||cast.PhysicalAttack is not null||cast.OrdinaryAttack is not null)
                throw new InvalidDataException("wuying_three_snapshot_or_ordinal");
            LuohanRootCombatArithmetic.ValidateSnapshot(state,id,cast.MagicAttack);
            return WuyingThreeImpactCombatArithmetic.Resolve(ordinal,cast.MagicAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(tripleOrdinal is not null)throw new InvalidDataException("wuying_three_ordinal_forbidden");
        if(MobileMingjingRootContract.IsMingjing(cast.DefinitionId))
        {
            if(followup||tripleOrdinal is not null||lieyangOrdinal is not null)throw new InvalidDataException("mingjing_single_primary_only");
            MobileMingjingRootPolicy.ValidateAccepted(state,id,cast);
            return MingjingRootCombatArithmetic.Resolve(cast.MingjingSnapshot!.Staff,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(MobileGunsaoRootContract.IsGunsao(cast.DefinitionId))
        {
            if(followup||tripleOrdinal is not null||lieyangOrdinal is not null)throw new InvalidDataException("gunsao_single_primary_only");
            MobileGunsaoRootPolicy.ValidateAccepted(state,id,cast);
            return GunsaoRootCombatArithmetic.Resolve(cast.GunsaoSnapshot!.Stick,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(MobileLiuheRootContract.IsLiuhe(cast.DefinitionId))
        {
            if(followup||tripleOrdinal is not null||lieyangOrdinal is not null)throw new InvalidDataException("liuhe_single_primary_only");
            MobileLiuheRootPolicy.ValidateAccepted(state,id,cast);
            return LiuheRootCombatArithmetic.Resolve(cast.LiuheSnapshot!,true,hp,probabilitySeed,externalSeed,health,cast.DachengPassive).Combat;
        }
        if(MobileBawangRootContract.IsBawang(cast.DefinitionId))
        {
            if(followup||tripleOrdinal is not null||lieyangOrdinal is not null)throw new InvalidDataException("bawang_single_primary_only");
            MobileBawangRootPolicy.ValidateAccepted(state,id,cast);
            return BawangRootCombatArithmetic.Resolve(cast.BawangSnapshot!,true,hp,probabilitySeed,externalSeed,health,cast.DachengPassive).Combat;
        }
        if(MobileQiongtuRootContract.IsQiongtu(cast.DefinitionId))
        {
            if(tripleOrdinal is not null||lieyangOrdinal is not null)throw new InvalidDataException("qiongtu_single_primary_only");
            if(!followup)
            {
                MobileQiongtuRootPolicy.ValidateAccepted(state,id,cast);
                return QiongtuRootCombatArithmetic.Resolve(cast.QiongtuSnapshot!.Stick,hp,probabilitySeed,externalSeed,health,cast.DachengPassive,
                    MobileBladeRootCombatPolicy.QiongtuSurvivalWorldEnabled(state)?MobileQiongtuSurvivalProfileContract.PrimaryDamageCapPercent:0);
            }
        }
        if(MobileJingangRootPolicy.Is(cast))
        {
            if(followup)throw new InvalidDataException("jingang_primary_only");
            MobileJingangRootPolicy.ValidateAccepted(state,id,cast);
            MobileSubSkillProfile.ValidateAccepted(state,id,cast);
            return cast.SubSkillAcceptance is not null?MobileSubSkillProfile.Resolve(cast,hp,probabilitySeed,externalSeed,health):JingangRootCombatArithmetic.Resolve(cast.JingangSnapshot!,true,hp,probabilitySeed,externalSeed,health,cast.DachengPassive).Combat;
        }
        if(MobileAggregatedQiRecoveryContract.IsMeihuaFamily(cast.DefinitionId))
        {
            if(followup)throw new InvalidDataException("meihua_primary_only");
            MobileMeihuaRootPolicy.ValidateAccepted(state,id,cast);MobileJingangRootPolicy.ValidateAccepted(state,id,cast);
            return MeihuaRootCombatArithmetic.Resolve(cast.MeihuaSnapshot!,true,hp,probabilitySeed,externalSeed,health,cast.DachengPassive).Combat;
        }
        if(MobileOrdinaryRootCastPolicy.IsOrdinary(cast))
        {
            if(followup||cast.MagicAttack is not null)throw new InvalidDataException("ordinary_root_primary_only");
            if(cast.SourceSkillId==6)
            {
                if(cast.OrdinaryAttack is not null)throw new InvalidDataException("ordinary_staff_empty_snapshot_forbidden");
                OrdinaryStaffRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
                return OrdinaryStaffRootCombatArithmetic.Resolve(cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
            }
            if(cast.SourceSkillId==2)
            {
                if(cast.OrdinaryAttack is not null)throw new InvalidDataException("ordinary_glove_empty_snapshot_forbidden");
                OrdinaryGloveRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
                return OrdinaryGloveRootCombatArithmetic.Resolve(cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
            }
            if(cast.SourceSkillId==3)
            {
                if(cast.ConfiguredAttack is{} configured)
                {ConfiguredWeaponCombatPolicy.ValidateAccepted(state,id,cast);return ZhanmoRootCombatArithmetic.ResolveConfiguredBlade(configured.Source,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);}
                if(cast.OrdinaryAttack is not null)throw new InvalidDataException("ordinary_blade_empty_snapshot_forbidden");
                ZhanmoRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
                return OrdinaryBladeRootCombatArithmetic.Resolve(cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
            }
            if(cast.PhysicalAttack is not null)throw new InvalidDataException("ordinary_root_primary_only");
            OrdinaryRootCombatArithmetic.ValidateSnapshot(state,id,cast.OrdinaryAttack);
            return OrdinaryRootCombatArithmetic.Resolve(cast.OrdinaryAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(followup)
        {
            var plan=FollowupFor(state,cast)??throw new InvalidDataException("blade_followup_definition_required");
            if(MobileQiongtuRootContract.IsQiongtu(cast.DefinitionId))
                return QiongtuRootCombatArithmetic.ResolveChild(cast.RootImpact?.Trace??throw new InvalidDataException("qiongtu_child_primary_missing"),hp,probabilitySeed);
            ZhanmoRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
            return ZhanmoRootCombatArithmetic.ResolveSource(plan.SourceSkillId,cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(Type1PrimaryExecutionPlan.Find(definition.SourceSkillId) is {} primary)
        {
            if(followup||cast.PhysicalAttack is not null)throw new InvalidDataException("luohan_primary_only");
            primary.ValidateSnapshot(state,id,cast.MagicAttack);
            return primary.Resolve(cast.MagicAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive,cast.TargetDefense);
        }
        // These distinct mechanisms are deliberately NOT interpreted as Type1 primary plans.
        if(definition.SourceSkillId is 42 or 51)
        {
            if(followup||cast.PhysicalAttack is not null)throw new InvalidDataException("luohan_primary_only");
            if(definition.SourceSkillId==51)LuohanRootCombatArithmetic.ValidateFuhuSnapshot(state,id,cast.MagicAttack);
            else LuohanRootCombatArithmetic.ValidateSnapshot(state,id,cast.MagicAttack);
            return definition.SourceSkillId==42
                ?WuyingRootCombatArithmetic.Resolve(cast.MagicAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive)
                :IndraRootCombatArithmetic.Resolve(cast.MagicAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(cast.MagicAttack is not null)throw new InvalidDataException("luohan_magic_snapshot_source");
        if(definition.SourceSkillId is 116 or 722)
        {
            if(followup||cast.WuyingThree is not null)throw new InvalidDataException("root_weapon_skill_primary_only");
            RootWeaponLiveCombatAdapter.ValidateSnapshot(definition.SourceSkillId,state,id,cast.PhysicalAttack);
            return RootWeaponCombatArithmetic.Resolve(definition.SourceSkillId,cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(definition.SourceSkillId==2458)
        {
            YangyanRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
            return YangyanRootCombatArithmetic.Resolve(cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(definition.SourceSkillId is 3 or 24 or 27 or 25 or 28 or 31)
        {
            ZhanmoRootCombatArithmetic.ValidateSnapshot(state,id,cast.PhysicalAttack);
            return ZhanmoRootCombatArithmetic.ResolveSource(definition.SourceSkillId,cast.PhysicalAttack!,hp,probabilitySeed,externalSeed,health,cast.DachengPassive);
        }
        if(cast.PhysicalAttack is not null)throw new InvalidDataException("blade_monster_factor_forbids_attack_snapshot");
        return BladeRootCombatArithmetic.Resolve(definition.SourceSkillId,definition.DisplaySkillId,definition.Level,
            state.Gameplay.Actors[id].Level,state.AdventurePlayers[id].Route,hp,probabilitySeed,health,cast.DachengPassive);
    }
}
