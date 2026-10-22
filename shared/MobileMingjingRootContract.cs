using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Private37 source-backed NEW single-NPC admission. Preserves all exact32 roots.
public static class MobileMingjingRootContract
{
    public const string DefinitionId="gs2367-mobile11049-l1-root-primary-recovery-v1";
    public const string PolicyId="NEW-mingjing2367-single-NPC-primary-recovery-v1";
    public const string ArithmeticRulesSha256="394a1b02b8eef021167449da141a96fcb6b079f3f9b4660cd595eeb8a9f078d2";
    public const string ValuePolicyId="NEW-mingjing-root-L1-route0-finite-five10-recovery-v1";
    public const string ValueRules="NEW-five10-not-original-birth-or-current-native-stats|strength10-rootbone10-dexterity10-energy10-observe10|actual-world48-standard49-field50-endurance-policy-hash-character-generation-L1-route0|actual1010-owner-instance3|accepted-actor-player-weapon-owner-revisions-distinct|history-nondecreasing-revisions-reproduce-accepted-witness-exact|no-missing-null-attribute-default-or-provider-fallback";
    public const string CanonicalRules="source2367-mobile11049-L1-monster-AtoE256-XF0-MP10-Gas0-GSweapon256-Unity512|source-GsType1-DamageType1-Series0-UseAR1-Faction1-Route3-Unitycareer4|NEW-cross-career-root-test-admission-not-original-learning-or-progression|actual1010-GS0,8,86-instance3|NEW-explicit-five10-producer-individual-truncation-raw125-only-in-this-domain|NEW-single-current-life-NPC-source-Type1-defense-ordering-neutral100-fixeddef4-percent3-penetration10|NEW-independent-hit-factor-critical-probability-stream-external0draw|source-stages0,501,466,366-primary-at501-remaining466-cast-plus366-cleanup|NEW-stop1334-preserve1333.3334ms-full-keytail|NEW-CD2000-not-original-GS-cast-interval1-unit-or-Unity-CD0|NEW-stationary-stop-before-cast-ordinary47-cancels-unlike-source-movable-and-noCancel|NEW-enforced1.2m-one-current-NPC-not-original-Unity6m-isCheckCastDist=false-GS600units-or-AOE|original193-action194-own-ytllyp-size1-first-token-only195-primary176-silent197-stop|source-Ready-Go-Missile-Hit-and-spellSoundCatalog-null-no-borrowed-fallback|source-five-MISSLE-records-retained-not-executed|no-original-missile603-count3-wait20-Sub2372-prob30-factor20-AOE-or-PVP|NEW-cancel-stops-only-this-owner194-sound-retire-clears-owned-audio|same-owner-target-creation-scope-wholecommit|cancel-no-refund-replay-no-charge-cold-pending-terminate|three-runtime-modes-two-exact-definition-digests-standard48-and-field49-use-standard-endurance50-use-health-wrap|actual-Field-witness-never-standard-world-alias|exact-held-world-owner2961-observer2964-retired2961-gates|legacy-null-fields-current32-all-prior-definition-hashes-unchanged";
    public static string ValueSha256{get;}=Digest(ValuePolicyId+"|"+ValueRules);
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+ValueSha256+"|"+Canonical+"|"+ArithmeticRulesSha256);
    public static string EnduranceSha256{get;}=EnduranceDigest(Sha256);
    public static readonly MobilePlayerRootSpec Spec=new(2367,11049,MobilePlayerSkillKind.DirectAttack,256,1010,"mp",10,0,501,466,1334,2000,1,"4f4c75a2945ab505bcb0d8d55fe3be32fe02e2c4ce68bbd5e6a6106f2b7cef04",DefinitionId);
    private const string Canonical="2367:11049:256:1010:mp10:0,501,466,366:1334:2000:primary1:4f4c75a2945ab505bcb0d8d55fe3be32fe02e2c4ce68bbd5e6a6106f2b7cef04";
    private static string Digest(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    private static string EnduranceDigest(string standard)
    {
        var h=MobileBladeRootEnduranceContract.TargetHealth;
        string value=FormattableString.Invariant($"blade-root-endurance-config-v1|base-definition={standard}|health-policy={h.Id}|version={h.Version}|base-hp={h.BaseHp}|multiplier={h.Multiplier}|maximum-hp={h.MaxHp}|target=28732|map=8");
        return Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(value)));
    }
    public static bool IsMingjing(string? id)=>id==DefinitionId||MobileSkillCostDomains.BaseDefinitionId(id)==DefinitionId;
    public static MobilePlayerRootSpec? Find(string? id)=>IsMingjing(id)?Spec:null;
    public static MobileBladeActionDefinition Definition()
    {
        if(!PlayerSkillCatalog.Matches(2367,11049))throw new InvalidDataException("mingjing_source_mapping");
        return new(){DefinitionId=DefinitionId,SourceSkillId=2367,DisplaySkillId=11049,Level=1,ManaCost=10,
            ChantMilliseconds=0,ChannelMilliseconds=501,CastMilliseconds=466,NormalStopMilliseconds=1334,
            Requirement=Spec.Requirement,Cooldown=Spec.Cooldown,ConfigurationDigest=Sha256};
    }
    public static bool MatchesWorldDefinition(MobileBladeActionDefinition? d,bool endurance)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?
        IsMingjing(d!.DefinitionId)&&MobileSkillCostDomains.MatchesWrappedDefinition(d,Definition() with{ConfigurationDigest=endurance?EnduranceSha256:Sha256}):d is not null&&
        d==(Definition() with{ConfigurationDigest=endurance?EnduranceSha256:Sha256});
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>MatchesWorldDefinition(d,false)||MatchesWorldDefinition(d,true);
}
