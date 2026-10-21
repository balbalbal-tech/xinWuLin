using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared;

// Independently versioned NEW trial, not the native meditation dispatcher.
public static class MobileChanyuanContract
{
    public const string PolicyId = "NEW-mobile-chanyuan45-standing-mana40-rebuild-v10";
    public const int Version = 1;
    public const int GsSkillId = 45, UnitySpellId = 11051, IconId = 30036;
    public const uint WeaponType = 1010, TeacherSourceUid = 24849;
    public const int ManaPerWindow = 40, WindowMs = 10000, MaximumSampleGapMs = 1000;
    public const int MaximumSamples = 1024, MaximumTicks = 256;
    public const string SourceLuaSha256 = "f4b785c1c6dd5b9a81691a9842b0103820c94ce545f4546bf38b3dce66336101";
    public const string UnityLuaSha256 = "76b8565e7c4de1c80a5f90b8f9196379703a152585b881db6dce3ea59542f75d";
    public const string Canonical =
        "NEW-mobile-chanyuan45-standing-mana40-rebuild-v10|v1|GS45|Unity11051|L1|owned1010|teacher24849|free-explicit-trial|" +
        "alive-authoritative-stop10000ms|gap<=1000ms|extraMP40|cap-currentMaxMp|no-full-or-offline-bank|" +
        "interrupt-move-turn-cast-counter-item-equip-death-map-runtime|separate-original-idle|wholecommit|samples<=1024|ticks<=256+actual-store-budget";
    public static string PolicySha256 { get; } =
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical))).ToLowerInvariant();
}
