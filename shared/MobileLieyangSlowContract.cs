using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared;

// New recovery candidate. Source values are not an assertion of native units,
// RNG execution or a recovered GS state owner. No public root is registered here.
public static class MobileLieyangSlowContract
{
    public const string PolicyId = "NEW-lieyang1069-target28732-speed85-3000ms-recovery-r2";
    public const string DefinitionId = "gs1056-mobile11931-l1-two-impact-aggregated-slow-recovery-v1";
    public const string SourceRepository = "balbalbal-tech/gs";
    public const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string SourcePath = "script/skill/明教圣战/烈炀斩(子).lua";
    public const string SourceBlob = "deb32bc7a34019f90bf4e01304274bf4d3b5f49c";
    public const string SourceSha256 = "295cc788db01691f04c4a4a14d75e88379c20f13dfbe4103d0b7621733287e0c";
    public const int SourceSkill = 1069, RootSkill = 1056, Level = 1, Ordinal = 2;
    public const int RawSlowZ = 15, RawPersist = 3, RawProbabilityB = 20, RawProbabilityX = 100;
    public const uint TargetUid = 28732, Map = 8;
    public const int DurationMilliseconds = 3000, SpeedPercent = 85, MaximumProcessReceipts = 4096;
    public const float BaseSpeed = 4f, SlowSpeed = 3.4f;
    public const ushort AttributeOpcode = 84, AttributeSlot = 9;
    public const string CanonicalRules =
        "NEW-source-Z15-and-persist3-are-raw-no-native-unit-or-probability-claim;" +
        "exact-new-parent-only-source1056-secondary1069-L1-ordinal2-positive-alive-same-HP-wholecommit;" +
        "target28732-map8-current-chase-enabled-runtime-root-character-equals-uid-creation64-session-generation;" +
        "NEW-monotonic-3000ms-speed4-times85percent-no-extra-damage-RNG-draw;" +
        "target-global-no-stack-no-refresh-including-other-players;duplicate-parent-before-CAS-conflict-rejected;" +
        "process-local-boot-bound-lease-no-cold-resume;expiry-death-scope-exit-replacement-recovery-retire;" +
        "NEW-bounded4096-process-receipts-capacity-suppresses-effect-never-rejects-primary-damage;" +
        "immutable-proposal-no-HP-resource-save-movement-or-packet-authority-default-off;" +
        "only-held-runtime-writer-may-publish-canonical-F32-slot9-original84-current-peer-creation;" +
        "recovery-r2-new-source-and-test-identities-not-lost996f-artifact";
    public static string Sha256 { get; } = Convert.ToHexString(SHA256.HashData(
        Encoding.UTF8.GetBytes(PolicyId + "|" + DefinitionId + "|" + CanonicalRules + "|" + SourceSha256))).ToLowerInvariant();
    internal static bool Hex(string? value, int length) => value is not null &&
        value.Length == length && value.All(char.IsAsciiHexDigit);
}
