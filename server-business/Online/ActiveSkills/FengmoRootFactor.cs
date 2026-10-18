using System.Globalization;
using Jianxia2.BusinessHost.Training;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record FengmoFactorInput(KnownBladeFactorInt Attack, KnownBladeFactorInt Weapon,
    KnownBladeFactorInt EffectiveLevelDifference);
internal sealed record FengmoFactorResult(int SourceSkillId, int DisplaySkillId, int Level,
    int RawFactor, int FactorProbability);

// Exact damage_life input only. The caller must own real attack sampling; this
// parser does not dispatch damage, enmity, missiles, children or mutate health.
internal sealed class FengmoRootFactor
{
    internal const int SourceSkillId = 25, DisplaySkillId = 11040, Level = 1, ManaCost = 3;
    internal const string DamageVector = "damage_life,0,0,0,0,0,0,0,180,0,0,0,20,0,100,100";
    internal const string EnmityVector = "damage_add_enmity_p,0,0,0,0,0,0,0,0,0,100,0,0,0,100,100";
    internal FactorCoefficients Coefficients { get; }
    private readonly int pa, pb, pc, pd, px;
    private FengmoRootFactor(int[] f)
    {
        Coefficients = new(f[0], f[1], f[2], f[3], f[4], f[5], f[7], f[8], f[9]);
        pa = f[10]; pb = f[11]; pc = f[12]; pd = f[13]; px = f[14];
    }
    internal static FengmoRootFactor Parse(TumoSourceConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if (configuration.SkillId != SourceSkillId || configuration.Level != Level || configuration.ManaPointCost != ManaCost)
            throw new NotSupportedException("fengmo_factor_configuration_domain");
        if (configuration.Records is null || configuration.Records.Count != 7 || configuration.Records.Any(r => r is null))
            throw new InvalidDataException("fengmo_factor_record_shape");
        TumoSourceRecord[] expected =
        [
            new("SKILL_LEVEL_BASE_ATTRIB", 1, "skill_sub_skill1_probability,0"),
            new("SKILL_LEVEL_BASE_ATTRIB", 2, "skill_sub_skill1_factor,0"),
            new("SKILL_LEVEL_COST_ATTRIB", 1, "cost_mana_point,3"),
            new("SKILL_LEVEL_MISSLE_ATTRIB", 1, "missle_vanish_after_collide,1"),
            new("SKILL_LEVEL_MISSLE_ATTRIB", 2, "missle_damage_interval,-1"),
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 1, DamageVector),
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 2, EnmityVector)
        ];
        if (!configuration.Records.SequenceEqual(expected))
            throw new NotSupportedException("fengmo_factor_unproved_configuration");
        string[] fields = configuration.Records[5].Value.Split(',');
        if (fields.Length != 16 || fields[0] != "damage_life")
            throw new InvalidDataException("fengmo_factor_damage_shape");
        var f = new int[15];
        for (int i = 0; i < f.Length; i++)
            if (!int.TryParse(fields[i + 1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out f[i]) ||
                f[i].ToString(CultureInfo.InvariantCulture) != fields[i + 1])
                throw new InvalidDataException("fengmo_factor_canonical_int32");
        return new(f);
    }
    internal FengmoFactorResult Evaluate(FengmoFactorInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        int attack = input.Attack.Require("attack"), weapon = input.Weapon.Require("weapon"),
            difference = input.EffectiveLevelDifference.Require("level_difference");
        if (attack is < 0 or > 1000000 || weapon is < 0 or > 1000000 || difference is < -65535 or > 65535)
            throw new NotSupportedException("fengmo_factor_known_input_outside_finite_domain");
        // A..F/Y/Z/M/PA are exact zeros in the parsed source. Supplying zero
        // contribution here neither invents unknown live stats nor skips draws.
        int raw = TrainingArithmetic.Factor(new(new(0, 0, 0, 0, 0), Coefficients, attack, weapon, Level));
        int probability = TrainingArithmetic.Probability(new(pa, pb, pc, pd, px, attack, difference, Level));
        return new(SourceSkillId, DisplaySkillId, Level, raw, probability);
    }
}
