using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// PRIVATE catalog26 proposal. Source identity is not a source-dispatch claim.
// Prior23 history and definitions are retained byte-for-byte.
public static class MobileQiongtuRootContract
{
    public const string DefinitionId="gs2336-mobile11802-l1-root-primary-v1";
    public const string PolicyId="NEW-qiongtu2336-single-NPC-primary-catalog26-v1";
    public const string ArithmeticRulesSha256="982b0a8e6115fd0c320ea1ecaf1507beee9eddc34ac471850d91ca187eed089c";
    public const string ValuePolicyId="NEW-qiongtu-root-L1-route0-finite-five10-v1";
    public const string ValueRules="NEW-five10-not-original-birth-or-current-native-stats|strength10-rootbone10-dexterity10-energy10-observe10|exact-world-policy-hash-character-generation-L1-route0|actual1009-owner-instance8|accepted-actor-player-weapon-owner-revisions-distinct|history-nondecreasing-revisions-reproduce-accepted-witness-exact|no-missing-null-attribute-default-or-provider-fallback";
    public const string CanonicalRules="source2336-mobile11802-L1-damage_life_monster-AtoE432-XF0-MP1-Gas0-GSweapon32-Unity64|actual1009-GS0,5,29-instance8|NEW-explicit-five10-producer-terms-truncate-individually-raw215-only-in-this-domain|NEW-single-current-life-NPC-Type0-neutral-Series0-fixeddef4-percent3-penetration10|NEW-independent-hit-factor-critical-probability-stream-external0draw|source-stages0,166,166,266|NEW-stop834-CD1000-preserve-full833.3334ms-keytail|NEW-existing1.2m-one-current-NPC-not-GS300-unit-conversion-or-Unity2.5m90deg-AOE|original193-action194-silent195-primary176-qsgf197-stop|same-owner-target-creation-scope-wholecommit|cancel-no-refund-replay-no-charge-cold-pending-terminate|no-original-missile69-wait16-Sub2340-prob30-factor20-Next2341-wait3-or-PVP|Hit-prefab-not-rendered-unresolved-mesh-material-no-placeholder|legacy-null-fields-and-all-prior-definition-hashes-unchanged";
    public static string ValueSha256{get;}=Digest(ValuePolicyId+"|"+ValueRules);
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+ValueSha256+"|"+Canonical+"|"+ArithmeticRulesSha256);
    public static readonly MobilePlayerRootSpec Spec=new(2336,11802,MobilePlayerSkillKind.DirectAttack,32,1009,"mp",1,0,166,166,834,1000,1,"db176d18f780faa8e734493c157c4e39f784ed158ece78af0ceab67dee979c11",DefinitionId);
    private const string Canonical="2336:11802:32:1009:mp1:0,166,166:834:1000:primary1:db176d18f780faa8e734493c157c4e39f784ed158ece78af0ceab67dee979c11";
    private static string Digest(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)));
    public static bool IsQiongtu(string? id)=>id==DefinitionId||MobileSkillCostDomains.BaseDefinitionId(id)==DefinitionId;
    public static MobilePlayerRootSpec? Find(string? id)=>IsQiongtu(id)?Spec:null;
    public static MobileBladeActionDefinition Definition()
    {
        if(!PlayerSkillCatalog.Matches(2336,11802))throw new InvalidDataException("qiongtu_source_mapping");
        return new(){DefinitionId=DefinitionId,SourceSkillId=2336,DisplaySkillId=11802,Level=1,ManaCost=1,
            ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=166,NormalStopMilliseconds=834,
            Requirement=Spec.Requirement,Cooldown=Spec.Cooldown,ConfigurationDigest=Sha256};
    }
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>MobileSkillCostDomains.IsConfigured(d?.DefinitionId)?
        IsQiongtu(d!.DefinitionId)&&MobileSkillCostDomains.MatchesDefinition(d):d is not null&&d.DefinitionId==DefinitionId&&
        d.SourceSkillId==2336&&d.DisplaySkillId==11802&&d.Level==1&&d.ManaCost==1&&d.ChantMilliseconds==0&&
        d.ChannelMilliseconds==166&&d.CastMilliseconds==166&&d.NormalStopMilliseconds==834&&
        d.Requirement==Spec.Requirement&&d.Cooldown==Spec.Cooldown&&d.Followup is null&&d.AggregatedQiCost is null&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
}
