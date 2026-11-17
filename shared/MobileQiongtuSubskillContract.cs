using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// The checked-in GS2336 row supplies child probability, factor and delay
// literals. This separately versioned runtime policy states which portions
// remain NEW because the GS child effect/dispatch has not been recovered.
public static class MobileQiongtuSubskillContract
{
    public const int ChildSkillId=2340,ChildLevel=1,Probability=30,FactorPercent=20,DelayAcceptedCoreFrames=16,Ordinal=2;
    public const string PolicyId="NEW-qiongtu2336-child2340-prob30-factor20-wait16-dedicated-receipt-v1";
    public const string SkipReason="qiongtu-child-not-selected";
    public const string CanonicalRules="source2336-sub2340-prob30-factor20-MissileWait16|NEW-dedicated-seed-derived-from-cast-sequence-target-uid-life-generation-and-primary-seed|NEW-proc-only-after-positive-nonlethal-primary|NEW-child-damage-floor-primary-committed-damage-times20percent-cap-current-target-hp|same-target-session-and-creation-generation|ordinal2-one-child-receipt-no-recursive-child|cold-or-target-retirement-terminates-pending-no-replay-or-refund|original-missile69-projectile-collision-child-runtime-formula-next2341-wait3-pvp-and-award-not-recovered";
    public static string Sha256{get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(PolicyId+"|"+CanonicalRules)));
    public static MobileBladeFollowupDefinition Followup{get;}=new(ChildSkillId,ChildLevel,DelayAcceptedCoreFrames,PolicyId);
}
