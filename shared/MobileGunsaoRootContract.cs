using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// New recovery-v2 proposal32. This never claims to restore absent unpublished
// private29 bytes. Exact250+177/current28 identities must remain unchanged.
public static class MobileGunsaoRootContract
{
    public const string DefinitionId="gs2337-mobile11803-l1-root-primary-recovery-v2";
    public const string PolicyId="NEW-gunsao2337-single-NPC-primary-recovery-v2";
    public const string ArithmeticRulesSha256="54a5292796b1843de165a7b7ec80ab9a91591e17af3775e035ce7bfe70e8dd07";
    public const string ValuePolicyId="NEW-gunsao-root-L1-route0-finite-five10-recovery-v2";
    public const string ValueRules="NEW-five10-not-original-birth-or-current-native-stats|strength10-rootbone10-dexterity10-energy10-observe10|exact-world-policy-hash-character-generation-L1-route0|actual1009-owner-instance8|accepted-actor-player-weapon-owner-revisions-distinct|history-nondecreasing-revisions-reproduce-accepted-witness-exact|no-missing-null-attribute-default-or-provider-fallback";
    public const string CanonicalRules="source2337-mobile11803-L1-monster-AtoE162-XF0-MP1-Gas0-GSweapon32-Unity64|source-GsType1-DamageType0-Series0-UseAR1|actual1009-GS0,5,29-instance8|NEW-explicit-five10-producer-individual-truncation-raw80-only-in-this-domain|NEW-single-current-life-NPC-bounded-Type0-defense-ordering-neutral100-fixeddef4-percent3-penetration10-not-original-Type1-dispatch|NEW-independent-hit-factor-critical-probability-stream-external0draw|source-stages0,233,700,0-primary-at233-remaining700ms-cast|NEW-stop934-CD1000-preserve933.3334ms-full-keytail|NEW-stationary-stop-before-cast-ordinary47-cancels-unlike-source-movable-and-noCancel|source-Unity-declared1.2000000476837158m-isCheckCastDist=false|NEW-enforced1.2m-one-current-NPC-not-original-GS300-unit-conversion-or-AOE|original193-action194-silent195-primary176-own-g197-stop|same-owner-target-creation-scope-wholecommit|cancel-no-refund-replay-no-charge-cold-pending-terminate|no-original-missile596-wait16-Sub2342-prob30-factor20-AOE-or-PVP|six-Go-mesh-source-deadbeef-unresolved-no-placeholder-or-invisible-hook|exact-standard-Endurance-definition-digest-must-match-held-world-owner-observer-retired-state|no-private29-history-identity-reuse|legacy-null-fields-current28-all-prior-definition-hashes-unchanged";
    public static string ValueSha256{get;}=Digest(ValuePolicyId+"|"+ValueRules);
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+ValueSha256+"|"+Canonical+"|"+ArithmeticRulesSha256);
    public static string EnduranceSha256{get;}=EnduranceDigest(Sha256);
    public static readonly MobilePlayerRootSpec Spec=new(2337,11803,MobilePlayerSkillKind.DirectAttack,32,1009,"mp",1,0,233,700,934,1000,1,"fb77640abdaa522b42373d8d7652ed78c9e76a1e2977e20c658bd0aa29db17b0",DefinitionId);
    private const string Canonical="2337:11803:32:1009:mp1:0,233,700:934:1000:primary1:fb77640abdaa522b42373d8d7652ed78c9e76a1e2977e20c658bd0aa29db17b0";
    private static string Digest(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    private static string EnduranceDigest(string standard)
    {
        var h=MobileBladeRootEnduranceContract.TargetHealth;
        string value=FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={standard}|health-policy={h.Id}|version={h.Version}|base-hp={h.BaseHp}|multiplier={h.Multiplier}|maximum-hp={h.MaxHp}|target=28732|map=8");
        return Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(value)));
    }
    public static bool IsGunsao(string? id)=>id==DefinitionId||MobileSkillCostDomains.BaseDefinitionId(id)==DefinitionId;
    public static MobilePlayerRootSpec? Find(string? id)=>IsGunsao(id)?Spec:null;
    public static MobileBladeActionDefinition Definition()
    {
        if(!PlayerSkillCatalog.Matches(2337,11803))throw new InvalidDataException("gunsao_source_mapping");
        return new(){DefinitionId=DefinitionId,SourceSkillId=2337,DisplaySkillId=11803,Level=1,ManaCost=1,
            ChantMilliseconds=0,ChannelMilliseconds=233,CastMilliseconds=700,NormalStopMilliseconds=934,
            Requirement=Spec.Requirement,Cooldown=Spec.Cooldown,ConfigurationDigest=Sha256};
    }
    public static bool MatchesWorldDefinition(MobileBladeActionDefinition? d,bool endurance)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?
        IsGunsao(d!.DefinitionId)&&MobileSkillCostDomains.MatchesWrappedDefinition(d,Definition() with{ConfigurationDigest=endurance?EnduranceSha256:Sha256}):d is not null&&
        d==(Definition() with{ConfigurationDigest=endurance?EnduranceSha256:Sha256});
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>
        MatchesWorldDefinition(d,false)||MatchesWorldDefinition(d,true);
}
