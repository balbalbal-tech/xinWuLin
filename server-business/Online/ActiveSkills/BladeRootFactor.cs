using System.Globalization;
using Jianxia2.BusinessHost.Training;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Caller-owned known values. A NEW test producer may supply these, but absence
// is never original zero, and this type does not discover a live actor's stats.
internal readonly record struct KnownBladeFactorInt
{
    private readonly int value;
    internal bool IsKnown { get; }
    private KnownBladeFactorInt(int value) { this.value = value; IsKnown = true; }
    internal static KnownBladeFactorInt FromKnown(int value) => new(value);
    internal int Require(string field) => IsKnown ? value : throw new NotSupportedException("blade_factor_unknown_" + field);
}

internal sealed record BladeRootFactorInput(KnownBladeFactorInt Strength, KnownBladeFactorInt Vitality,
    KnownBladeFactorInt Dexterity, KnownBladeFactorInt Energy, KnownBladeFactorInt Observe,
    KnownBladeFactorInt EffectiveLevelDifference);

internal sealed record BladeRootFactorResult(int SourceSkillId, int DisplaySkillId, int Level,
    int RawFactor, int FactorProbability)
{
    // This is the original generic arithmetic prefix only, never a hit/HP result.
    internal const string Boundary = "before-adjustment-magic12-dispatch-Series0-settlement";
}

internal sealed class BladeRootFactor
{
    private const string Category = "SKILL_MAGIC_DAMAGE_ATTRIB";
    internal int SourceSkillId { get; }
    internal int DisplaySkillId { get; }
    internal int Level => 1;
    internal int MagicIndex => 12;
    internal int OriginalM { get; }
    internal FactorCoefficients Coefficients { get; }
    private readonly int pa, pb, pc, pd, px;

    private BladeRootFactor(int source, int display, int[] f)
    {
        SourceSkillId = source; DisplaySkillId = display; OriginalM = f[6];
        Coefficients = new(f[0], f[1], f[2], f[3], f[4], f[5], f[7], f[8], f[9]);
        pa = f[10]; pb = f[11]; pc = f[12]; pd = f[13]; px = f[14];
    }

    // Consume the existing pinned Lua reader's data; do not execute the named
    // magic, its child/state records, a KSkill dispatch or any gameplay callback.
    internal static BladeRootFactor Parse(TumoSourceConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        var (display, coefficient) = configuration.SkillId switch
        {
            2359 => (1038, 400),
            2360 => (11027, 320),
            _ => throw new NotSupportedException("blade_factor_root_domain")
        };
        if (configuration.Level != 1 || configuration.ManaPointCost != 1 || configuration.Records is null)
            throw new NotSupportedException("blade_factor_level_or_configuration_domain");
        if (configuration.Records.Any(r => r is null)) throw new InvalidDataException("blade_factor_null_record");
        var rows = configuration.Records.Where(r => r.Category == Category).ToArray();
        if (rows.Length != 1 || rows[0].Index != 1 || rows[0].Value is not { Length: > 0 and <= 319 } text)
            throw new InvalidDataException("blade_factor_damage_row_shape");
        string[] tokens = text.Split(',');
        if (tokens.Length != 16 || tokens[0] != "damage_life_monster")
            throw new InvalidDataException("blade_factor_damage_name_or_length");
        var f = new int[15];
        for (int i = 0; i < f.Length; i++)
            if (!int.TryParse(tokens[i + 1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out f[i]) ||
                f[i].ToString(CultureInfo.InvariantCulture) != tokens[i + 1])
                throw new InvalidDataException("blade_factor_canonical_int32_required");
        // The bounded two-root contract is exact. Do not accidentally admit
        // future coefficients needing unknown Attack/Weapon/Y/M/adjustment paths.
        int[] expected = [coefficient, coefficient, coefficient, coefficient, coefficient, 0, 0, 0, 0, 0, 0, 20, 0, 100, 100];
        if (!f.SequenceEqual(expected)) throw new NotSupportedException("blade_factor_unproved_configuration");
        return new(configuration.SkillId, display, f);
    }

    internal BladeRootFactorResult Evaluate(BladeRootFactorInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        int strength = input.Strength.Require("strength"), vitality = input.Vitality.Require("vitality"),
            dexterity = input.Dexterity.Require("dexterity"), energy = input.Energy.Require("energy"),
            observe = input.Observe.Require("observe"), difference = input.EffectiveLevelDifference.Require("level_difference");
        // Same explicit bounded projected-stat domain as the existing source
        // zero-attack adapter. These are admission bounds, not GS birth defaults.
        if (new[] { strength, vitality, dexterity, energy, observe }.Any(v => v is < 0 or > 10050) ||
            difference is < -65535 or > 65535)
            throw new NotSupportedException("blade_factor_known_input_outside_finite_domain");
        // A..E order is 12/15/13/14/16: Strength/Vitality/Dexterity/Energy/Observe.
        // X/F/PA are proven zero in Parse. Zero here supplies only their zero
        // contribution; it claims no live attack value or skipped original draw.
        int raw = TrainingArithmetic.Factor(new(new(strength, vitality, dexterity, energy, observe), Coefficients, 0, 0, Level));
        int probability = TrainingArithmetic.Probability(new(pa, pb, pc, pd, px, 0, difference, Level));
        return new(SourceSkillId, DisplaySkillId, Level, raw, probability);
    }
}
