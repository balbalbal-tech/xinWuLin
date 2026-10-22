using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// New private34 proposal. No current catalogue registration or persisted owner
// accepts these definitions until the separate whole-store bridge is verified.
public static class MobileAggregatedQiRecoveryContract
{
    public const int Epoch=5,Version=1,Initial=1,Capacity=3;
    public const string PolicyId="NEW-player-aggregated-qi-four-root-slow-suffix-recovery-v5";
    public const string RequirementPolicyId="NEW-aggregated-qi-four-root-source-cost-recovery-v5";
    public const string YangyanDefinitionId="gs2458-mobile11926-l1-aggregated-root-recovery-v1";
    public const string LieyangDefinitionId="gs1056-mobile11931-l1-two-impact-aggregated-slow-recovery-v1";
    public const string MeihuaDefinitionId="gs2374-mobile11063-l1-aggregated-primary-recovery-v1";
    public const string JingangDefinitionId="gs2376-mobile11065-l1-cleanup-primary-recovery-v1";
    public const string SlowRulesSha256="ca1f2fa5ac29e4cdeed2e30f11c61fb517e8be2ba9c8913c47de4a11dcdd1cdf";
    public const string PendingPublicationSha256="0399d780fd9c3337d017779fd6f0312edd285adaeeee62e00a9acbe11a700b4f";
    public const string CanonicalRules=
        "NEW-recovery-only-not-lost-private25-bytes-or-authority;four-exact-current-parents-one-per-display;"+
        "independent-v5-suffix-highest-epoch-only-writer;v3-v4-complete-source-policies-immutable;"+
        "anchor-highest-v4-full-canonical-including-linked-v3-or-explicit-direct-v3-full-canonical;"+
        "opening-current-revision-total-resource-prefix-receipt-count-exact-no-refill;"+
        "initial1-only-no-owner-and-no-historical-resource-casts-cap3-no-regeneration-cold-load-no-migration;"+
        "missing-prefix-owner-or-new-owner-with-new-cast-rejected-no-reset;unknown-lost25-v5-policy-rejected;"+
        "first-new-policy-acceptance-same-wholecommit-upgrade-operation-firstsequence-definition-generation;"+
        "1056-cost1-2376-cost2-at-acceptance-cancel-no-refund;2458-and2374-primary-hit-or-legal-miss-gain1;"+
        "source2481-and2377-gain1-NEW-primary-commit-trigger-not-original-Next-wait-units;"+
        "same-MP-wholecommit-not-ShaolinGas;actual-current-cast-own-v5-accepted-and-primary-stamp;"+
        "old-exact-replay-preserved-highest-resource-view-no-new-v3-v4-writes-cross-family-CD;"+
        "1056-second1069-positive-surviving-28732-chase-enabled-only-NEW85percent3000ms-no-RNG-extra;"+
        "other-targets-and-ineligible-impacts-original-double-damage-no-implicit-slow-or-damage-rejection;"+
        "canonical-pending-speed-restore-before-next-slow-activation-private-receipts-never-public;"+
        "bounded4096-total-resource-events-exact-operation-replay-before-stale-CAS;"+
        "cold-pending-no-late-damage-gain-slow-or-refund-process-slow-never-resumed;"+
        "r6-mandatory-slow-plan-and-private-audit-rule-pin-all-four-definitions-exact-three-world-wire-digests";
    private static string Hash(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
    public static string PolicySha256{get;}=Hash(PolicyId+"|"+CanonicalRules+"|v4="+MobileAggregatedQiExtensionContract.PolicySha256+
        "|slow="+SlowRulesSha256+"|publication="+PendingPublicationSha256+"|ordinary-audit="+MobileLieyangSlowAuditContract.Sha256);
    public static string? ExecutionFamilyId(string? id)=>MobileSkillCostDomains.BaseDefinitionId(id)??id;
    public static bool IsResourceDefinition(string? id)=>ExecutionFamilyId(id) is YangyanDefinitionId or LieyangDefinitionId or MeihuaDefinitionId or JingangDefinitionId;
    public static bool IsGainDefinition(string? id)=>ExecutionFamilyId(id) is YangyanDefinitionId or MeihuaDefinitionId;
    public static bool IsLieyangFamily(string? id)=>ExecutionFamilyId(id)==LieyangDefinitionId||MobileAggregatedQiExtensionContract.IsLieyangFamily(id);
    public static bool IsMeihuaFamily(string? id)=>ExecutionFamilyId(id)==MeihuaDefinitionId||MobileAggregatedQiExtensionContract.IsMeihuaFamily(id);
    public static bool IsJingang(string? id)=>ExecutionFamilyId(id)==JingangDefinitionId||MobileAggregatedQiExtensionContract.IsJingang(id);
    public static MobileAggregatedQiView Inactive()=>new(PolicyId,Version,PolicySha256,false,null,Capacity,null);
    public static bool IsViewValid(MobileAggregatedQiView? v)=>v is not null&&v.PolicyId==PolicyId&&v.Version==Version&&v.PolicySha256==PolicySha256&&v.Capacity==Capacity&&
        (v.Activated?v.Current is >=0 and <=Capacity&&v.Revision is >=0:v.Current is null&&v.Revision is null);
    public static bool IsMonotonic(MobileAggregatedQiView? before,MobileAggregatedQiView? after)=>IsViewValid(after)&&
        (before is null||(IsViewValid(before)||MobileAggregatedQiExtensionContract.IsViewValid(before)||MobileAggregatedQiRootContract.IsViewValid(before))&&
        (!before.Activated||after!.Activated&&after.Revision>=before.Revision&&(after.Revision!=before.Revision||after.Current==before.Current)));
    public static bool HasResources(MobileBladeActionDefinition? d,MobileAggregatedQiView? v)=>MatchesDefinition(d)&&IsViewValid(v)&&
        (d!.AggregatedQiCost is null||(v!.Activated?v.Current:Initial)>=d.AggregatedQiCost.Amount);
    private static MobileBladeActionDefinition Bind(MobileBladeActionDefinition source,string id,int cost)=>source with
    {
        DefinitionId=id,Requirement=cost==0?source.Requirement:new(RequirementPolicyId,Version,source.Requirement!.WeaponType,"aggregated_qi",cost),
        AggregatedQiCost=cost==0?null:new(PolicyId,Version,cost),
        ConfigurationDigest=Hash(PolicyId+"|"+PolicySha256+"|"+id+"|"+source.ConfigurationDigest)
    };
    public static MobileBladeActionDefinition Yangyan()=>Bind(MobileAggregatedQiExtensionContract.Yangyan(),YangyanDefinitionId,0);
    public static MobileBladeActionDefinition Lieyang()=>Bind(MobileAggregatedQiExtensionContract.Lieyang(),LieyangDefinitionId,1);
    public static MobileBladeActionDefinition Meihua()=>Bind(MobileAggregatedQiExtensionContract.Meihua(),MeihuaDefinitionId,0);
    public static MobileBladeActionDefinition Jingang()=>Bind(MobileAggregatedQiExtensionContract.Jingang(),JingangDefinitionId,2);
    public static MobileBladeActionDefinition? Find(string? id)=>ExecutionFamilyId(id) switch{YangyanDefinitionId=>Yangyan(),LieyangDefinitionId=>Lieyang(),MeihuaDefinitionId=>Meihua(),JingangDefinitionId=>Jingang(),_=>null};
    // Shape only. Host must independently check exact world-bound digest and receipt.
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?
        IsResourceDefinition(d!.DefinitionId)&&MobileSkillCostDomains.MatchesDefinition(d):d is not null&&Find(d.DefinitionId) is{} e&&d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit)&&(d with{ConfigurationDigest=e.ConfigurationDigest})==e;
}
