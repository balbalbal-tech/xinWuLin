using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Private39 source proposal. It grants no permission until independently built and verified.
// No old definition, catalog or world hash is modified by this standalone file.
public static class MobileLiuheRootContract
{
    public const string DefinitionId="gs110-mobile11798-l1-root-primary-recovery-v1";
    public const string PolicyId="NEW-liuhe110-GS-primary-recovery-catalog39-v1";
    public const int GsType=1,GsDamageType=0,GsSeries=7;
    public const string AttributeProducerId="NEW-liuhe110-L1-route0-explicit-finite-attributes-v1";
    public const string AttributeProducerSha256="f8b959f755c143bef0831111b604d252f3f917e692b049ae3ae5e48cf7d9c4db";
    public const string ArithmeticRulesSha256="855d3aa8fee35a2d67c333359d3eda8898a70aaad9739d6f7da8bb3c7b618bc1";
    public const string ValuePolicyId="NEW-liuhe110-L1-route0-finite-five10-recovery-v1";
    public const string ValueRules="NEW-five10-not-original-birth|strength10-rootbone10-dexterity10-energy10-observe10|actual-world-version-policy-hash-character-generation-L1-route0|actual-equipped1005-source-instance2-generation1|accepted-actor-player-equipment-revisions-distinct|history-current-revisions-nondecreasing-reproduce-accepted-witness-exact|no-provider-defaults-or-foreign-root-policy|NEW-standard48-field49-endurance50-actual-world-witness-binding";
    public const string CanonicalRules="source-GS110-Type1-DamageType0-Series7-UseAR1-WeaponMask1-independent-fields|Unity11798-WeaponMask2-presentation|selected-GS-L1-X200-E0-not-Unity-E100|MP5-Gas0-Qi0-real1005-source-normal-attack|NEW-generic-Type0-neutral-settlement-two-independent-streams-not-original-global-RNG|source-stages0,566,300,0|NEW-primary195-single-current-NPC-1.2m-stop1000-CD2000-cancel47|CD2000-selected-NEW-not-GSinterval36-conversion|original-movabletrue-cancelfalse-not-admission|source126tracks831keys-max23-tail.86666673-serializedStop1-wrap0|source-Channel194-lhqfA-delay0-one-size-selected-entry-from-four-original-groups|source-positive176-lhqfC|NEW-197-cancel-stops-action-and-owned-Hit-tail-not-Channel-one-shot|NEW-scope-or-caster-Retire-clears-owned-audio|Go-mesh-texture-unclosed-disabled-no-substitute|Hit-unclosed-disabled-no-substitute|Ready-original-null|same-target-creation-epoch-scope-wholecommit|cancel-no-refund-duplicate-no-recharge-cold-pending-terminate|child239-L1-prob0-factor0-no-dispatch-or-proc-draw|vertigo-sector-missile67-PVP-unexecuted|NEW-L1-finite-learning-not-original-level40-prerequisite11793-L4|NEW-standard48-field49-endurance50-exact-owner-world|field144-standard-definition-digest-distinct-owner-hash-and-pinned29-target-directory|unknown-modes-denied";
    public static string ValueSha256{get;}=Digest(ValuePolicyId+"|"+ValueRules);
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+ValuePolicyId+"|"+ValueSha256+"|"+AttributeProducerId+"|"+AttributeProducerSha256+"|"+ArithmeticRulesSha256+"|"+Canonical+"|field-directory="+MobileBladeRootFieldContract.DirectoryDigest);
    public static string EnduranceSha256{get;}=EnduranceDigest(Sha256);
    private const string Canonical="110:11798:1:1005:mp5:0,566,300:1000:2000:primary1:a5d3fc78e3962a625fce3357971c9ed6225e639325852a0a714904863c278ed7";
    public static readonly MobilePlayerRootSpec Spec=new(110,11798,MobilePlayerSkillKind.DirectAttack,1,1005,"mp",5,0,566,300,1000,2000,1,"a5d3fc78e3962a625fce3357971c9ed6225e639325852a0a714904863c278ed7",DefinitionId);
    private static string Digest(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    private static string EnduranceDigest(string original)
    {
        var h=MobileBladeRootEnduranceContract.TargetHealth;
        return Digest(FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={original}|health-policy={h.Id}|version={h.Version}|base-hp={h.BaseHp}|multiplier={h.Multiplier}|maximum-hp={h.MaxHp}|target=28732|map=8"));
    }
    public static bool IsLiuhe(string? id)=>id==DefinitionId||MobileSkillCostDomains.LegacyDefinitionId(id)==DefinitionId;
    public static MobilePlayerRootSpec? Find(string? id)=>id==DefinitionId?Spec:null;
    public static MobileBladeActionDefinition Definition(bool endurance=false)
    {
        if(!PlayerSkillCatalog.Matches(110,11798))throw new InvalidDataException("liuhe_source_mapping");
        return new(){DefinitionId=DefinitionId,SourceSkillId=110,DisplaySkillId=11798,Level=1,ManaCost=5,
            ChantMilliseconds=0,ChannelMilliseconds=566,CastMilliseconds=300,NormalStopMilliseconds=1000,
            Requirement=Spec.Requirement,Cooldown=Spec.Cooldown,ConfigurationDigest=endurance?EnduranceSha256:Sha256};
    }
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>d is not null&&d.DefinitionId==DefinitionId&&
        d.SourceSkillId==110&&d.DisplaySkillId==11798&&d.Level==1&&d.ManaCost==5&&d.ChantMilliseconds==0&&
        d.ChannelMilliseconds==566&&d.CastMilliseconds==300&&d.NormalStopMilliseconds==1000&&
        d.Requirement==Spec.Requirement&&d.Cooldown==Spec.Cooldown&&d.Followup is null&&d.AggregatedQiCost is null&&
        (d.ConfigurationDigest==Sha256||d.ConfigurationDigest==EnduranceSha256);
    public static bool MatchesExecutionDefinition(MobileBladeActionDefinition? value)=>MatchesDefinition(value)||IsLiuhe(value?.DefinitionId)&&MobileSkillCostDomains.MatchesDefinition(value);
    public static bool MatchesWorldDefinition(MobileBladeActionDefinition? d,string? runtimeMode)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?
        (runtimeMode==MobileBladeRootCombatContract.RuntimeMode||runtimeMode==MobileBladeRootFieldContract.RuntimeMode||runtimeMode==MobileBladeRootEnduranceContract.RuntimeMode)&&MobileSkillCostDomains.MatchesWrappedDefinition(d,Definition(runtimeMode==MobileBladeRootEnduranceContract.RuntimeMode)):
        MatchesDefinition(d)&&
        ((runtimeMode==MobileBladeRootCombatContract.RuntimeMode||runtimeMode==MobileBladeRootFieldContract.RuntimeMode)&&d!.ConfigurationDigest==Sha256||
         runtimeMode==MobileBladeRootEnduranceContract.RuntimeMode&&d!.ConfigurationDigest==EnduranceSha256);
}
