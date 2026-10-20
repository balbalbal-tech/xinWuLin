using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Private catalog24 proposal. No existing catalog23 definition, policy hash or
// owner is rewritten. Public admission is closed until its separate bridge lands.
public static class MobileAggregatedQiExtensionContract
{
    public const string PolicyId="NEW-player-aggregated-qi-four-root-extension-v4";
    public const string YangyanDefinitionId="gs2458-mobile11926-l1-aggregated-root-v3";
    public const string LieyangDefinitionId="gs1056-mobile11931-l1-two-impact-aggregated-v2";
    public const string MeihuaDefinitionId="gs2374-mobile11063-l1-aggregated-primary-v2";
    public const string JingangDefinitionId="gs2376-mobile11065-l1-cleanup-primary-v1";
    public const string RequirementPolicyId="NEW-aggregated-qi-four-root-source-cost-v4";
    public const int Initial=1,Capacity=3,JingangCleanupMilliseconds=866;
    public const string JingangArithmeticRulesSha256="40a3a2d446eec4c43f29b4cbe8e8340387dc25dfef1b08f7b6ce256cb842d619";
    public const string JingangProducerSha256="1acc54c151a55d6dbf44f4cea2d798d847b4d2e22fb803f714f7a298d4d69063";
    public const string JingangValuePolicyId="NEW-jingang2376-L1-route0-finite-five10-v1";
    public const string JingangValueRules="NEW-explicit-world-owned-five10-not-original-birth|source2376-only|actual-world-policy-hash-character-generation-L1-route0-real1005-owner|distinct-accepted-actor-player-weapon-revisions|history-live-revisions-nondecreasing-reproduce-accepted-values|no-provider-default";
    public static string JingangValueSha256{get;}=Hash(JingangValuePolicyId+"|"+JingangValueRules);
    public const string CanonicalRules=
        "NEW-four-current-identities-no-reinterpretation-of-catalog23-v3;"+
        "first-new-authorized-accepted-cast-same-wholecommit-extension-upgrade-no-pending-or-incomplete-publication;"+
        "legacy-v3-owner-activation-current-revision-receipt-prefix-canonical-sha256-anchor;"+
        "legacy-prefix-immutable-independent-v4-suffix-global-resource-revision-continuous;"+
        "missing-legacy-owner-with-any-v3-cast-rejected-never-fresh;old-operation-replay-keeps-current-v4-public-view;"+
        "no-legacy-owner-only-initial1-once-cap3-no-passive-recovery-login-never-migrates;"+
        "2458-primary-committed-hit-or-miss-gain1;2374-primary-committed-hit-or-miss-source2377-gain1-NEW-trigger-not-rawWait3;"+
        "1056-accepted-cost1;2376-accepted-source-cost2;insufficient-no-marker-or-owner-write;cancel-no-refund;"+
        "four-exact-new-identities-old-v3-denied-for-new-acceptance-after-upgrade-historical-replay-preserved;"+
        "same-operation-definition-ordinal-generation-session-target-epoch-creation-actual-parent-digest-whole-revision;"+
        "same-wholecommit-source-MP1-meihua-independent-qi-gain-no-ShaolinGas;"+
        "NEW-jingang-0,266,600,0-Cleanup3-primary-at866-not-195-Cast2;stop1000-CD1000;"+
        "NEW-jingang-L1-route0-explicit-five10-value-policy-not-provider-default-original-birth;"+
        "NEW-one-current-NPC-1.2m-no-AOE-PVP-missile634-sub2380-proc;"+
        "cross-version-family-cooldown-no-reset-cold-pending-terminate-no-refund-or-late-primary;"+
        "bounded4096-combined-resource-events-exact-replay-before-stale-CAS-no-double-gain";
    private static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    public static string PolicySha256{get;}=Hash(PolicyId+"|"+CanonicalRules+"|jingang-arithmetic="+JingangArithmeticRulesSha256+"|jingang-producer="+JingangProducerSha256+"|"+JingangValuePolicyId+"|"+JingangValueSha256);
    public static bool IsResourceDefinition(string? id)=>id is YangyanDefinitionId or LieyangDefinitionId or MeihuaDefinitionId or JingangDefinitionId;
    public static bool IsLieyangFamily(string? id)=>id is LieyangDefinitionId or MobileAggregatedQiRootContract.LieyangDefinitionId;
    public static bool IsMeihuaFamily(string? id)=>id is MeihuaDefinitionId or MobileMeihuaRootContract.DefinitionId;
    public static MobileAggregatedQiView Inactive()=>new(PolicyId,1,PolicySha256,false,null,Capacity,null);
    public static bool IsViewValid(MobileAggregatedQiView? v)=>v is not null&&v.PolicyId==PolicyId&&v.Version==1&&v.PolicySha256==PolicySha256&&v.Capacity==Capacity&&
        (v.Activated?v.Current is >=0 and <=Capacity&&v.Revision is >=0:v.Current is null&&v.Revision is null);
    public static bool HasResources(MobileBladeActionDefinition? d,MobileAggregatedQiView? v)=>MatchesDefinition(d)&&IsViewValid(v)&&
        (d!.AggregatedQiCost is null||(v!.Activated?v.Current:Initial)>=d.AggregatedQiCost.Amount);
    public static bool IsMonotonic(MobileAggregatedQiView? before,MobileAggregatedQiView? after)=>IsViewValid(after)&&
        (before is null||(IsViewValid(before)||MobileAggregatedQiRootContract.IsViewValid(before))&&(!before.Activated||after!.Activated&&after.Revision>=before.Revision&&
          (after.Revision!=before.Revision||after.Current==before.Current)));
    public static bool IsMeihua(string? id)=>id==MeihuaDefinitionId;
    public static bool IsJingang(string? id)=>id==JingangDefinitionId;
    public static MobileBladeActionDefinition Yangyan()=>MobileAggregatedQiRootContract.Yangyan() with
    {DefinitionId=YangyanDefinitionId,ConfigurationDigest=Hash(PolicyId+"|"+PolicySha256+"|"+MobileAggregatedQiRootContract.Yangyan().ConfigurationDigest)};
    public static MobileBladeActionDefinition Lieyang()=>MobileAggregatedQiRootContract.Lieyang() with
    {DefinitionId=LieyangDefinitionId,Requirement=new(RequirementPolicyId,1,1001,"aggregated_qi",1),AggregatedQiCost=new(PolicyId,1,1),ConfigurationDigest=Hash(PolicyId+"|"+PolicySha256+"|"+MobileAggregatedQiRootContract.Lieyang().ConfigurationDigest)};
    public static MobileBladeActionDefinition Meihua()=>MobileMeihuaRootContract.Definition() with
    {DefinitionId=MeihuaDefinitionId,ConfigurationDigest=Hash(PolicyId+"|"+PolicySha256+"|"+MobileMeihuaRootContract.Definition().ConfigurationDigest)};
    public static MobileBladeActionDefinition Jingang()=>new()
    {
        DefinitionId=JingangDefinitionId,SourceSkillId=2376,DisplaySkillId=11065,Level=1,ManaCost=0,
        ChantMilliseconds=0,ChannelMilliseconds=266,CastMilliseconds=600,NormalStopMilliseconds=1000,
        Requirement=new(RequirementPolicyId,1,1005,"aggregated_qi",2),AggregatedQiCost=new(PolicyId,1,2),
        Cooldown=new("NEW-jingang2376-cooldown-utc-ms-v1",1,1000),
        ConfigurationDigest=Hash(PolicyId+"|"+PolicySha256+"|203cafbd15ddc7dbbc9ef13e9e7c6f4626156ada4f9574cb2fe4d2417f5d7b60")
    };
    public static MobileBladeActionDefinition? Find(string? id)=>id switch{YangyanDefinitionId=>Yangyan(),LieyangDefinitionId=>Lieyang(),MeihuaDefinitionId=>Meihua(),JingangDefinitionId=>Jingang(),_=>null};
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>d is not null&&Find(d.DefinitionId) is{} expected&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit)&&(d with{ConfigurationDigest=expected.ConfigurationDigest})==expected;
}
