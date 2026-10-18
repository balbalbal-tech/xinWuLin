using System.Globalization;
using Jianxia2.BusinessHost.Training;

namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record DamoFactorInput(KnownBladeFactorInt Attack, KnownBladeFactorInt Weapon,
    KnownBladeFactorInt EffectiveLevelDifference);
internal sealed record DamoFactorResult(int SourceSkillId, int DisplaySkillId, int Level,
    int RawFactor, int FactorProbability);

// Exact damage_life input only. The caller must own real attack sampling; this
// parser does not dispatch damage, vertigo, missiles, children or mutate health.
internal sealed class DamoRootFactor
{
    internal const int SourceSkillId = 31, DisplaySkillId = 11038, Level = 1, ManaCost = 14;
    internal const string DamageVector = "damage_life,0,0,0,0,0,0,0,120,0,0,0,20,0,100,100";
    internal const string NextVertigoVector = "state_vertigo,0,0,0,0,0,0,0,0,0,0,0,0,0,100,15";
    internal const string NextDamageVector = "damage_life,0,0,0,0,0,0,0,140,0,0,0,20,0,100,100";
    internal FactorCoefficients Coefficients { get; }
    private readonly int pa, pb, pc, pd, px;
    private DamoRootFactor(int[] f)
    {
        Coefficients = new(f[0], f[1], f[2], f[3], f[4], f[5], f[7], f[8], f[9]);
        pa = f[10]; pb = f[11]; pc = f[12]; pd = f[13]; px = f[14];
    }
    internal static DamoRootFactor Parse(TumoSourceConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if (configuration.SkillId != SourceSkillId || configuration.Level != Level || configuration.ManaPointCost != ManaCost)
            throw new NotSupportedException("damo_factor_configuration_domain");
        if (configuration.Records is null || configuration.Records.Count != 2 || configuration.Records.Any(r => r is null))
            throw new InvalidDataException("damo_factor_record_shape");
        TumoSourceRecord[] expected =
        [
            new("SKILL_LEVEL_COST_ATTRIB", 1, "cost_mana_point,14"),
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 1, DamageVector)
        ];
        if (!configuration.Records.SequenceEqual(expected))
            throw new NotSupportedException("damo_factor_unproved_configuration");
        string[] fields = configuration.Records[1].Value.Split(',');
        if (fields.Length != 16 || fields[0] != "damage_life")
            throw new InvalidDataException("damo_factor_damage_shape");
        var f = new int[15];
        for (int i = 0; i < f.Length; i++)
            if (!int.TryParse(fields[i + 1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out f[i]) ||
                f[i].ToString(CultureInfo.InvariantCulture) != fields[i + 1])
                throw new InvalidDataException("damo_factor_canonical_int32");
        return new(f);
    }
    // Source-only proof of the independent Next172 file. This deliberately
    // returns no factor/executor and exposes no child scheduling operation.
    internal static void ValidateNextConfiguration(TumoSourceConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if (configuration.SkillId != 172 || configuration.Level != 1 || configuration.ManaPointCost is not null)
            throw new NotSupportedException("damo_next_configuration_domain");
        if (configuration.Records is null || configuration.Records.Count != 7 || configuration.Records.Any(r => r is null))
            throw new InvalidDataException("damo_next_record_shape");
        TumoSourceRecord[] expected =
        [
            new("SKILL_LEVEL_BASE_ATTRIB", 1, "skill_sub_skill1_probability,0"),
            new("SKILL_LEVEL_BASE_ATTRIB", 2, "skill_sub_skill1_factor,0"),
            new("SKILL_LEVEL_BASE_ATTRIB", 3, "skill_sub_skill2_probability,0"),
            new("SKILL_LEVEL_BASE_ATTRIB", 4, "skill_sub_skill2_factor,0"),
            new("SKILL_LEVEL_BASE_ATTRIB", 5, "skill_effect_persist_time,2"),
            new("SKILL_MAGIC_DAMAGE_ATTRIB", 1, NextDamageVector),
            new("SKILL_MAGIC_STATE_ATTRIB", 1, NextVertigoVector)
        ];
        if (!configuration.Records.SequenceEqual(expected))
            throw new NotSupportedException("damo_next_unproved_configuration");
    }
    internal DamoFactorResult Evaluate(DamoFactorInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        int attack = input.Attack.Require("attack"), weapon = input.Weapon.Require("weapon"),
            difference = input.EffectiveLevelDifference.Require("level_difference");
        if (attack is < 0 or > 1000000 || weapon is < 0 or > 1000000 || difference is < -65535 or > 65535)
            throw new NotSupportedException("damo_factor_known_input_outside_finite_domain");
        // A..F/Y/Z/M/PA are exact zeros in the parsed source. Supplying zero
        // contribution here neither invents unknown live stats nor skips draws.
        int raw = TrainingArithmetic.Factor(new(new(0, 0, 0, 0, 0), Coefficients, attack, weapon, Level));
        int probability = TrainingArithmetic.Probability(new(pa, pb, pc, pd, px, attack, difference, Level));
        return new(SourceSkillId, DisplaySkillId, Level, raw, probability);
    }
}
