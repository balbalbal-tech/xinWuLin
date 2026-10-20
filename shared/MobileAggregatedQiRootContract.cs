using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Catalog23 private proposal. This resource is never Shaolin Gas or an MP0
// capability. Initial1/cap3 and primary-commit gain timing are explicitly NEW.
public sealed record MobileAggregatedQiCost(string PolicyId,int Version,int Amount);
public sealed record MobileAggregatedQiView(string PolicyId,int Version,string PolicySha256,bool Activated,int? Current,int Capacity,long? Revision);
public static class MobileAggregatedQiRootContract
{
    public const string PolicyId="NEW-mingjiao-aggregated-qi-owner-cap3-initial1-v3";
    public const string YangyanDefinitionId="gs2458-mobile11926-l1-aggregated-root-v2";
    public const string LieyangDefinitionId="gs1056-mobile11931-l1-two-impact-aggregated-v1";
    public const string RequirementPolicyId="NEW-aggregated-qi-source-cost-v1";
    public const string LethalSkip="NEW-lieyang-first-impact-lethal";
    public const string InsufficientError="aggregated_qi_insufficient";
    public const int Initial=1,Capacity=3;
    public const string CanonicalRules=
        "NEW-independent-AggregatedQi-not-ShaolinGas;actual-hex-identities-case-preserved;target-creation-int64;cap3;initial1-on-first-named-accepted-cast;"+
        "activation-same-wholecommit-with-first188;zero-resource-revision-empty-ledger;"+
        "no-passive-recovery;persist-across-session;activation-first-cast-sequence;"+
        "1056-accept-cost1-same-whole-commit-as188;cancel-no-refund;reject-no-change;"+
        "2458-first-primary-committed-hit-or-miss-plus1-once;pre-primary-cancel-no-gain;"+
        "post-primary-cancel-no-reversal;cap-zero-gain-receipt;no-old-history-award;"+
        "no-1070-or1201-proc-no-raw-wait-conversion;append-only4096;"+
        "replay-before-current-revision-and-balance-gates;same-parent-witness-required;"+
        "catalog23-new1056-two-impact-identity;source-stages0,333,266,333;NEW-accepted-monotonic333,599-stop1000;one195-two176;"+
        "NEW-current1001-L1-route0-single-target1.2m-source1056X100-1069X120;no-slow-owner-or-missile442;"+
        "source2458MP1;source1056qi1;NEW-cooldown1056=1000ms-2458=1500ms;old2458familyCD;"+
        "strict-optional-owner-cold-validate-no-repair;public-counter-only-no-private-receipt-or-RNG";
    private static string Digest(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    public static string PolicySha256{get;}=Digest(CanonicalRules).ToLowerInvariant();
    public static readonly MobileAggregatedQiCost LieyangCost=new(PolicyId,1,1);
    public static bool IsResourceDefinition(string? id)=>id is YangyanDefinitionId or LieyangDefinitionId;
    public static bool IsLieyang(string? id)=>id==LieyangDefinitionId;
    public static MobileBladeActionDefinition Yangyan()=>MobilePlayerRootBatch2Contract.Definition(MobilePlayerRootBatch2Contract.Yangyan) with
    {DefinitionId=YangyanDefinitionId,ConfigurationDigest=Digest("NEW-yangyan-primary-aggregated-v2|"+PolicySha256+"|"+MobilePlayerRootBatch2Contract.Yangyan.SourceSha256)};
    public static MobileBladeActionDefinition Lieyang()=>new()
    {
        DefinitionId=LieyangDefinitionId,SourceSkillId=1056,DisplaySkillId=11931,Level=1,ManaCost=0,
        ChantMilliseconds=0,ChannelMilliseconds=333,CastMilliseconds=266,NormalStopMilliseconds=1000,
        Requirement=new(RequirementPolicyId,1,1001,"aggregated_qi",1),AggregatedQiCost=LieyangCost,
        Cooldown=new("NEW-lieyang1056-cooldown-utc-ms-v1",1,1000),
        ConfigurationDigest=Digest("NEW-lieyang-two-aggregated-v1|"+PolicySha256+"|b69df8b12d20ecd3ed946348a5e7a3fa6c2462fb6bbf65e7679382e776fa9e75|295cc788db01691f04c4a4a14d75e88379c20f13dfbe4103d0b7621733287e0c")
    };
    public static MobileBladeActionDefinition? Find(string? id)=>id switch{YangyanDefinitionId=>Yangyan(),LieyangDefinitionId=>Lieyang(),_=>null};
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>d is not null&&Find(d.DefinitionId) is{} expected&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit)&&(d with{ConfigurationDigest=expected.ConfigurationDigest})==expected;
    public static MobileAggregatedQiView Inactive()=>new(PolicyId,1,PolicySha256,false,null,Capacity,null);
    public static bool IsViewValid(MobileAggregatedQiView? v)=>v is not null&&v.PolicyId==PolicyId&&v.Version==1&&v.PolicySha256==PolicySha256&&v.Capacity==Capacity&&
        (v.Activated?v.Current is >=0 and <=Capacity&&v.Revision is >=0:v.Current is null&&v.Revision is null);
    public static bool HasResources(MobileBladeActionDefinition? d,MobileAggregatedQiView? v)=>MatchesDefinition(d)&&IsViewValid(v)&&
        (!IsLieyang(d!.DefinitionId)||(v!.Activated?v.Current:Initial)>=LieyangCost.Amount);
    public static bool IsMonotonic(MobileAggregatedQiView? before,MobileAggregatedQiView? after)=>IsViewValid(after)&&
        (before is null||IsViewValid(before)&&(!before.Activated||after!.Activated&&after.Revision>=before.Revision&&
          (after.Revision!=before.Revision||after.Current==before.Current)));
}
