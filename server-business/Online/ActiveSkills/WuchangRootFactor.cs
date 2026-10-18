using System.Globalization;
using Jianxia2.BusinessHost.Training;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record WuchangFactorInput(KnownBladeFactorInt Attack, KnownBladeFactorInt Weapon,
    KnownBladeFactorInt EffectiveLevelDifference);
internal sealed record WuchangFactorResult(int SourceSkillId, int DisplaySkillId, int Level,
    int RawFactor, int FactorProbability);

// Exact damage_life input only. The caller must own real attack sampling; this
// parser does not dispatch damage, knockback, missiles, children or mutate health.
internal sealed class WuchangRootFactor
{
    internal const int SourceSkillId = 28, DisplaySkillId = 11041, Level = 1, ManaCost = 6;
    internal const string DamageVector = "damage_life,0,0,0,0,0,0,0,140,0,0,0,20,0,100,100";
    internal const string KnockbackVector = "damage_knockback,0,0,0,0,0,0,0,0,0,1,0,0,0,100,100";
    internal const string NextDamageVector = "damage_life,0,0,0,0,0,0,0,140,0,0,0,0,0,100,100";
    internal FactorCoefficients Coefficients { get; }
    private readonly int pa, pb, pc, pd, px;
    private WuchangRootFactor(int[] f)
    {
        Coefficients = new(f[0], f[1], f[2], f[3], f[4], f[5], f[7], f[8], f[9]);
        pa = f[10]; pb = f[11]; pc = f[12]; pd = f[13]; px = f[14];
    }
    internal static WuchangRootFactor Parse(TumoSourceConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if (configuration.SkillId != SourceSkillId || configuration.Level != Level || configuration.ManaPointCost != ManaCost)
            throw new NotSupportedException("wuchang_factor_configuration_domain");
        if (configuration.Records is null || configuration.Records.Count != 7 || configuration.Records.Any(r => r is null))
            throw new InvalidDataException("wuchang_factor_record_shape");
        TumoSourceRecord[] expected =
        [
            new("SKILL_LEVEL_BASE_ATTRIB", 1, "skill_sub_skill1_probability,0"),
            new("SKILL_LEVEL_BASE_ATTRIB", 2, "skill_sub_skill1_factor,0"),
            new("SKILL_LEVEL_COST_ATTRIB", 1, "cost_mana_point,6"),
            new("SKILL_LEVEL_MISSLE_ATTRIB", 1, "missle_vanish_after_collide,1"),
            new("SKILL_LEVEL_MISSLE_ATTRIB", 2, "missle_damage_interval,-1"),
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 1, DamageVector),
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 2, KnockbackVector)
        ];
        if (!configuration.Records.SequenceEqual(expected))
            throw new NotSupportedException("wuchang_factor_unproved_configuration");
        string[] fields = configuration.Records[5].Value.Split(',');
        if (fields.Length != 16 || fields[0] != "damage_life")
            throw new InvalidDataException("wuchang_factor_damage_shape");
        var f = new int[15];
        for (int i = 0; i < f.Length; i++)
            if (!int.TryParse(fields[i + 1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out f[i]) ||
                f[i].ToString(CultureInfo.InvariantCulture) != fields[i + 1])
                throw new InvalidDataException("wuchang_factor_canonical_int32");
        return new(f);
    }
    // Source-only proof of the independent Next1910 file. This deliberately
    // returns no factor/executor and exposes no child scheduling operation.
    internal static void ValidateNextConfiguration(TumoSourceConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if (configuration.SkillId != 1910 || configuration.Level != 1 || configuration.ManaPointCost is not null)
            throw new NotSupportedException("wuchang_next_configuration_domain");
        if (configuration.Records is null || configuration.Records.Count != 2 || configuration.Records.Any(r => r is null))
            throw new InvalidDataException("wuchang_next_record_shape");
        TumoSourceRecord[] expected =
        [
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 1, NextDamageVector),
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 2, KnockbackVector)
        ];
        if (!configuration.Records.SequenceEqual(expected))
            throw new NotSupportedException("wuchang_next_unproved_configuration");
    }
    internal WuchangFactorResult Evaluate(WuchangFactorInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        int attack = input.Attack.Require("attack"), weapon = input.Weapon.Require("weapon"),
            difference = input.EffectiveLevelDifference.Require("level_difference");
        if (attack is < 0 or > 1000000 || weapon is < 0 or > 1000000 || difference is < -65535 or > 65535)
            throw new NotSupportedException("wuchang_factor_known_input_outside_finite_domain");
        // A..F/Y/Z/M/PA are exact zeros in the parsed source. Supplying zero
        // contribution here neither invents unknown live stats nor skips draws.
        int raw = TrainingArithmetic.Factor(new(new(0, 0, 0, 0, 0), Coefficients, attack, weapon, Level));
        int probability = TrainingArithmetic.Probability(new(pa, pb, pc, pd, px, attack, difference, Level));
        return new(SourceSkillId, DisplaySkillId, Level, raw, probability);
    }
}
