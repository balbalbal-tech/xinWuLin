namespace Jianxia2.BusinessHost.ActiveSkills;

// Original GS42/L1 evidence only. The executable scope is deliberately one
// primary; these facts do not authorize 188/189/190/191 or any missile dispatch.
internal static class WuyingSource
{
    internal const string Commit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string RootBlob = "7543e22c84e0bfffdc02dc86effe5abb3c07f76a";
    internal const string RootSha256 = "1178b6cf12b87a1f9ded607b7c6a65bf6af8a3b230e44d410c1aff7bb97e33d4";
    internal const int SkillId = 42, DisplaySkillId = 11076, Level = 1;
    internal const int GasCost = 3, ManaCost = 0, DamageX = 30, DamageProbabilityB = 20;
    internal const int DamageProbabilityD = 100, DamageProbabilityX = 100;
    internal const int DamageType = 1, Series = 7, UseAr = 1, WeaponLimit = 1;
    internal const int FormerSkillId = 38951, NextSkillId = 188, MissileId = 55;
    // Values below preserve their original raw units. In particular, a Lua
    // override is not interchangeable with skills.txt's default or Unity ms.
    internal const int TableBurstRaw = 18, TableNextWaitRaw = 12, MissileWaitRaw = 5;
    internal const int LuaBurstRaw = 12, LuaNextWaitRaw = 6, LuaMissileCount = 3;
    internal const string DamageVector = "damage_life,0,0,0,0,0,0,0,30,0,0,0,20,0,100,100";
    internal const string StateVector = ""; // The original root has no state attribute.
    internal static readonly IReadOnlyList<int> UnityStageMilliseconds = Array.AsReadOnly(new[] { 0, 0, 566, 133 });
    internal static readonly IReadOnlyList<int> UnityDamageEffectIds = Array.AsReadOnly(new[] { 189, 201, 202 });
    internal static readonly IReadOnlyList<int> UnityDamageDelayMilliseconds = Array.AsReadOnly(new[] { 0, 300, 600 });
}
