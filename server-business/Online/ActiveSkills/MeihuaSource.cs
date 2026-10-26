using System.Security.Cryptography;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Source facts, not a generic registration interface or a native dispatch claim.
internal static class MeihuaSource
{
    internal const int SkillId = 2374, DisplaySkillId = 11063, Level = 1;
    internal const int ManaCost = 1, GasCost = 0, GasLimitRaw = -10;
    internal const int Type = 1, Series = 0, UseAr = 1, WeaponLimit = 1;
    internal const int NextSkill = 2377, NextWaitRaw = 3, MissileId = 604,
        MissileWaitRaw = 12, MissileCount = 2, BurstRaw = 18, BurstSpeed = 150;
    internal const string DamageVector =
        "damage_life_monster,200,200,200,200,200,0,0,0,0,0,0,20,0,100,100";
    internal const string NextImmediateVector =
        "imme_agggas_point,0,0,0,0,0,0,0,0,0,1,0,0,0,100,100";
    internal const string RootSha256 = "e0e64d5ba1be85f44ba79ea52117463f7908ff67c89220e27291c7eae90d2ad7";
    internal const string NextSha256 = "6c72342c320816f05b0710e9266ac26d46933e3716d5cb949a06203eca7a0972";
    internal static IReadOnlyList<int> UnityStageMilliseconds { get; } =
        Array.AsReadOnly(new[] { 0, 133, 566, 0 });
    internal const int DamageEffectId = 150, DamageStage = 2, DamageDelayMs = 0;
    internal const int RecoveryEffectId = 678, RecoveryEffectType = 9;
    internal const string RecoveryArgs = "0,0";
    internal const string Scope =
        "NEW single admitted current NPC primary; source AOE, missile604/count2 and Next2377 not dispatched; " +
        "Recovery678 args0,0 and original aggregated-qi owner/cap/persistence are unresolved. " +
        "No Shaolin-gas gain, no PVP, no automatic original combo or original global-RNG claim.";
    private static readonly Lazy<bool> Verified = new(() =>
    {
        ValidateSource(Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources"));
        return true;
    });
    private static readonly Lazy<SourceDamageMonsterParameters> ConfiguredParameters = new(() =>
    {
        _ = Verified.Value; // Keep root, child, helper and master-table proof.
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return ReadParameters(File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root,"meihua","2374.lua")));
    });
    internal static SourceDamageMonsterParameters Parameters => ConfiguredParameters.Value;
    internal static SourceDamageMonsterParameters ReadParameters(byte[] helper,byte[] source)
    {
        ArgumentNullException.ThrowIfNull(helper);ArgumentNullException.ThrowIfNull(source);
        Require(source,1386,RootSha256,"meihua_source2374_hash");
        Require(helper,7016,RootWeaponSourceConfig.FunctionsHash,"meihua_source_functions_hash");
        int maximum=SourceSkillConfiguration.Current.Require(SkillId).MaxLevel
            ??throw new InvalidDataException("meihua_source_level_domain");
        // Cost-only NEW-test-variant scripts never become damage authority.
        var records=SourceSkillLiteralReader.ReadLevel(helper,source,Level,maximum)
            .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
        return SourceDamageMonsterParameters.CompileSingle(records);
    }
    internal static void ValidateSource() => _ = Verified.Value;
    internal static void ValidateSource(string resourceRoot)
    {
        Require(File.ReadAllBytes(Path.Combine(resourceRoot, "meihua", "2374.lua")), 1386,
            RootSha256, "meihua_source2374_hash");
        Require(File.ReadAllBytes(Path.Combine(resourceRoot, "meihua", "2377.lua")), 1018,
            NextSha256, "meihua_source2377_hash");
        Require(File.ReadAllBytes(Path.Combine(resourceRoot, "native", "skillfunctions.lua")), 7016,
            "1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818",
            "meihua_source_functions_hash");
        Require(File.ReadAllBytes(Path.Combine(resourceRoot, "native", "skills.txt")), 470245,
            "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5",
            "meihua_source_skills_hash");
    }
    private static void Require(byte[] bytes, int length, string hash, string reason)
    {
        if (bytes.Length != length ||
            !Convert.ToHexString(SHA256.HashData(bytes)).Equals(hash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(reason);
    }
}
