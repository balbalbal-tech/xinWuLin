using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Private33 reconstruction proposal. This is a new identity/hash, not lost31.
// No old definition, catalog or world hash is modified by this standalone file.
public static class MobileBawangRootContract
{
    public const string DefinitionId="gs107-mobile11793-l1-root-primary-recovery-v3";
    public const string PolicyId="NEW-bawang107-GS-primary-recovery-catalog33-v3";
    public const int GsType=1,GsDamageType=0,GsSeries=7;
    public const string AttributeProducerId="NEW-bawang107-L1-route0-finite-attributes-v1";
    public const string AttributeProducerSha256="1acc54c151a55d6dbf44f4cea2d798d847b4d2e22fb803f714f7a298d4d69063";
    public const string ArithmeticRulesSha256="798e856010c97410e0225512aab6cb52378838f7870267e903e69738f75b96e2";
    public const string ValuePolicyId="NEW-bawang107-L1-route0-finite-five10-recovery-v3";
    public const string ValueRules="NEW-five10-not-original-birth|strength10-rootbone10-dexterity10-energy10-observe10|actual-world-policy-hash-character-generation-L1-route0|actual-equipped1005-source-instance2-generation1|accepted-actor-player-equipment-revisions-distinct|history-current-revisions-nondecreasing-reproduce-accepted-witness-exact|no-provider-defaults-or-foreign-root-policy|NEW-standard48-field49-endurance50-actual-world-witness-binding";
    public const string CanonicalRules="source-GS107-Type1-DamageType0-Series7-UseAR1-WeaponMask1-independent-fields|Unity11793-WeaponMask2-source-presentation-only|selected-GS-L1-X180-E0-not-Unity-literal-E100|MP4-Gas0-Qi0-real1005-normal-attack-sampled|NEW-physical-Type0-settlement-independent-probability-and-external-streams-not-original-RNG|source-stages0,566,333,0|NEW-stop1000-CD1000-cancel47-single-current-NPC-1.2m-not-Unity1.5m-selector.75-or-GS96-units|source126tracks1035keys-full.90000004-tail-serializedStop1-wrap0|actual187-188-193-194-195-176-197|same-target-creation-epoch-scope-owner-wholecommit|cancel-no-refund-replay-no-recharge-cold-pending-terminate|original-bwqC-positive-confirmed-primary-only|Hit-exact-Sphere-layer-only-NEW-hash-births-strict-end-rate-view-plane-signed-stretch-three-Shape19-nullSprite-disabled|dual-hand-Ready-disabled-unclosed-material-mesh-no-placeholder|child236-L1-probability0-factor0-no-dispatch-no-proc-draw|vertigo-control-missile61-AOE-PVP-unexecuted|new-recovered-v3-identity-no-lost31-or-private-v2-reinterpretation|NEW-three-worlds-standard48-field49-endurance50|field144-uses-standard-definition-digest-but-distinct-actual-field-world-hash-and-pinned29-target-directory|unknown-modes-denied";
    public static string ValueSha256{get;}=Digest(ValuePolicyId+"|"+ValueRules);
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+ValuePolicyId+"|"+ValueSha256+"|"+AttributeProducerId+"|"+AttributeProducerSha256+"|"+ArithmeticRulesSha256+"|"+Canonical+"|field-directory="+MobileBladeRootFieldContract.DirectoryDigest);
    public static string EnduranceSha256{get;}=EnduranceDigest(Sha256);
    private const string Canonical="107:11793:1:1005:mp4:0,566,333:1000:1000:primary1:db3a057a4d48863b1c859a74333ae2dd119f557c3b4321b9dc30e66ad27373f1";
    public static readonly MobilePlayerRootSpec Spec=new(107,11793,MobilePlayerSkillKind.DirectAttack,1,1005,"mp",4,0,566,333,1000,1000,1,"db3a057a4d48863b1c859a74333ae2dd119f557c3b4321b9dc30e66ad27373f1",DefinitionId);
    private static string Digest(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    private static string EnduranceDigest(string original)
    {
        var h=MobileBladeRootEnduranceContract.TargetHealth;
        return Digest(FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={original}|health-policy={h.Id}|version={h.Version}|base-hp={h.BaseHp}|multiplier={h.Multiplier}|maximum-hp={h.MaxHp}|target=28732|map=8"));
    }
    public static bool IsBawang(string? id)=>id==DefinitionId||MobileSkillCostDomains.LegacyDefinitionId(id)==DefinitionId;
    public static MobilePlayerRootSpec? Find(string? id)=>id==DefinitionId?Spec:null;
    public static MobileBladeActionDefinition Definition(bool endurance=false)
    {
        if(!PlayerSkillCatalog.Matches(107,11793))throw new InvalidDataException("bawang_source_mapping");
        return new(){DefinitionId=DefinitionId,SourceSkillId=107,DisplaySkillId=11793,Level=1,ManaCost=4,
            ChantMilliseconds=0,ChannelMilliseconds=566,CastMilliseconds=333,NormalStopMilliseconds=1000,
            Requirement=Spec.Requirement,Cooldown=Spec.Cooldown,ConfigurationDigest=endurance?EnduranceSha256:Sha256};
    }
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>d is not null&&d.DefinitionId==DefinitionId&&
        d.SourceSkillId==107&&d.DisplaySkillId==11793&&d.Level==1&&d.ManaCost==4&&d.ChantMilliseconds==0&&
        d.ChannelMilliseconds==566&&d.CastMilliseconds==333&&d.NormalStopMilliseconds==1000&&
        d.Requirement==Spec.Requirement&&d.Cooldown==Spec.Cooldown&&d.Followup is null&&d.AggregatedQiCost is null&&
        (d.ConfigurationDigest==Sha256||d.ConfigurationDigest==EnduranceSha256);
    public static bool MatchesExecutionDefinition(MobileBladeActionDefinition? value)=>MatchesDefinition(value)||IsBawang(value?.DefinitionId)&&MobileSkillCostDomains.MatchesDefinition(value);
    public static bool MatchesWorldDefinition(MobileBladeActionDefinition? d,string? runtimeMode)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?
        (runtimeMode==MobileBladeRootCombatContract.RuntimeMode||runtimeMode==MobileBladeRootFieldContract.RuntimeMode||runtimeMode==MobileBladeRootEnduranceContract.RuntimeMode)&&MobileSkillCostDomains.MatchesWrappedDefinition(d,Definition(runtimeMode==MobileBladeRootEnduranceContract.RuntimeMode)):
        MatchesDefinition(d)&&
        ((runtimeMode==MobileBladeRootCombatContract.RuntimeMode||runtimeMode==MobileBladeRootFieldContract.RuntimeMode)&&d!.ConfigurationDigest==Sha256||
         runtimeMode==MobileBladeRootEnduranceContract.RuntimeMode&&d!.ConfigurationDigest==EnduranceSha256);
}
