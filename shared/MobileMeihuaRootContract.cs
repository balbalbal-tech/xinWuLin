using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Proposed catalog22 slot. No catalog18/19/20/21 definition or world hash is
// reinterpreted. This is a finite NEW primary, not original AOE/Next restoration.
public static class MobileMeihuaRootContract
{
    public const string DefinitionId="gs2374-mobile11063-l1-root-primary-v1";
    public const string PolicyId="NEW-meihua2374-single-NPC-primary-catalog22-v1";
    public const string AttributeProducerSha256="1acc54c151a55d6dbf44f4cea2d798d847b4d2e22fb803f714f7a298d4d69063";
    public const string ArithmeticRulesSha256="6c0f5a276bf721d85c8a22bf6ab453df387ec2a4db97a8d192779f9dee182888";
    public const string ValuePolicyId="NEW-root-L1-route0-finite-five10-v1";
    public const string ValueRules="NEW-finite-world-five10-not-original-birth|strength10-rootbone10-dexterity10-energy10-observe10|actual-world-policy-hash-character-generation-L1-route0|actual-source1005-owner|accepted-actor-player-weapon-owner-revisions-distinct|history-nondecreasing-live-revisions-reproduce-accepted-witness-exact|only-gs2374-mobile11063|no-provider-fallback";
    public const string CanonicalRules="source2374-AtoE200-X0-Type1-Series0-NPC-only-MP1-Gas0|strict-full-five-attribute-snapshot|NEW-independent-probability-hit-factor-critical-external0draw|source0,133,566,0|NEW-stop1000-CD1000-preserve-keytail700.00005-serializedStop1000|NEW-existing1.2m-one-current-NPC-not-source-cast0.9-or-selector1.5m120deg-AOE|same-target-epoch-creation-and-live-glove-owner-wholecommit|actual187-188-193-194-195-176-197|cancel-no-refund-replay-no-charge-cold-pending-terminate|source-gaslimit-10-not-gas-cost|no-next2377-aggregated-qi-or-effect678-Recovery-missile604-combo-PVP|legacy-null-snapshot-and-all-old-hashes-unchanged";
    public static string ValueSha256{get;}=Digest(ValuePolicyId+"|"+ValueRules);
    public static string Sha256{get;}=Digest(PolicyId+"|"+CanonicalRules+"|"+ValuePolicyId+"|"+ValueSha256+"|"+Canonical+"|"+AttributeProducerSha256+"|"+ArithmeticRulesSha256);
    public static readonly MobilePlayerRootSpec Spec=new(2374,11063,MobilePlayerSkillKind.DirectAttack,1,1005,"mp",1,0,133,566,1000,1000,1,"e0e64d5ba1be85f44ba79ea52117463f7908ff67c89220e27291c7eae90d2ad7",DefinitionId);
    // Literal canonical is independent of static initialization order.
    private const string Canonical="2374:11063:1:1005:mp1:0,133,566:1000:1000:primary1:e0e64d5ba1be85f44ba79ea52117463f7908ff67c89220e27291c7eae90d2ad7";
    private static string Digest(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
    public static bool IsMeihua(string? id)=>id==DefinitionId;
    public static MobilePlayerRootSpec? Find(string? id)=>IsMeihua(id)?Spec:null;
    public static MobileBladeActionDefinition Definition()
    {
        if(!PlayerSkillCatalog.Matches(2374,11063))throw new InvalidDataException("meihua_source_mapping");
        return new(){DefinitionId=DefinitionId,SourceSkillId=2374,DisplaySkillId=11063,Level=1,ManaCost=1,
            ChantMilliseconds=0,ChannelMilliseconds=133,CastMilliseconds=566,NormalStopMilliseconds=1000,
            Requirement=Spec.Requirement,Cooldown=Spec.Cooldown,ConfigurationDigest=Sha256};
    }
    public static bool MatchesDefinition(MobileBladeActionDefinition? d)=>d is not null&&d.DefinitionId==DefinitionId&&
        d.SourceSkillId==2374&&d.DisplaySkillId==11063&&d.Level==1&&d.ManaCost==1&&d.ChantMilliseconds==0&&
        d.ChannelMilliseconds==133&&d.CastMilliseconds==566&&d.NormalStopMilliseconds==1000&&
        d.Requirement==Spec.Requirement&&d.Cooldown==Spec.Cooldown&&d.Followup is null&&
        d.ConfigurationDigest is{Length:64}&&d.ConfigurationDigest.All(char.IsAsciiHexDigit);
}
