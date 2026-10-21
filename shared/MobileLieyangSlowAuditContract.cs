using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Recovery-r6 binding: independent of computed resource hashes to prevent cycles.
// The v5 policy pins this hash; its four definitions pin the v5 policy hash.
public static class MobileLieyangSlowAuditContract
{
    public const string PolicyId="NEW-lieyang-ordinary34-same-hp-audit-recovery-r6";
    public const string CanonicalRules="mandatory-plan-for-every-new1056-at-ordinary-acceptance;other-target-plan-explicit-not-eligible;only-new-parent1056-second1069-positive-alive28732-chase;"+
        "same-source-damage-wholecommit-private-audit-before-actual-held-hp-and-speed-publication;"+
        "global-process-no-refresh-capacity-suppresses-only-effect;actual-parent-accepted-impact-and-revision-digests;"+
        "cold-never-replay-process-lease-clock-or-speed;other-target-double-damage-unchanged;no-source-probability-or-persist-unit-claim";
    public static string Sha256{get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(PolicyId+"|"+CanonicalRules+
        "|slow="+MobileAggregatedQiRecoveryContract.SlowRulesSha256+"|publication="+MobileAggregatedQiRecoveryContract.PendingPublicationSha256))).ToLowerInvariant();
}
