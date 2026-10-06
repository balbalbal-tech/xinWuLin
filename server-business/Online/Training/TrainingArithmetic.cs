namespace Jianxia2.BusinessHost.Training;

/// <summary>
/// NEW training admission, not a claim that an original actor has zero-valued unknown attributes.
/// V1 selects non-both-0x200, non-both-kind5, ordinary nonproxy magic10, DamageType0,
/// X100, identity factor adjustment, Series7 with explicit table indices, no mixed damage,
/// no attack overrides, random-Series/Series6 overrides, reflection, absorption, sharing,
/// additional modifiers, shields, lethal protection, callbacks, rewards, or death lifecycle.
/// The host owns legal training targets, explicit fixture attributes and the NEW draw schedule.
/// </summary>
public enum TrainingArithmeticContract
{
    Unspecified = 0,
    NewTrainingNoSpecialStateV1 = 1,
    // User-approved own world-combat domain. This selects the same finite
    // arithmetic only; the world host owns identity, HP, death and rewards.
    NewWantedOrdinaryV1 = 2
}

public enum AttackOverride { None = 0, Maximum = 1, Midpoint = 2 }

public readonly record struct HitInput(int Hit, int Dodge, int Bonus, int Reduction,
    int A, int B, int MinimumRate, int MaximumRate);

/// <summary>
/// Modes 0/1/2/3 select sample/minimum/maximum/midpoint. ExternalIntegerDraw is supplied
/// separately by the NEW host. It is neither the probability LCG nor a reproduced libc rand stream.
/// Override is an explicit already-selected arithmetic branch; this function never draws probabilities.
/// </summary>
public readonly record struct AttackInput(int Minimum, int Maximum, int Mode,
    int ExternalIntegerDraw, AttackOverride Override);

public readonly record struct FactorStats(int A, int B, int C, int D, int E);
public readonly record struct FactorCoefficients(int A, int B, int C, int D, int E,
    int F, int X, int Y, int Z);
public readonly record struct FactorInput(FactorStats Stats, FactorCoefficients Coefficients,
    int Attack, int Weapon, int Level);
public readonly record struct ProbabilityInput(int PA, int PB, int PC, int PD, int PX,
    int Attack, int EffectiveLevelDifference, int Level);
public readonly record struct ProbabilityDraw(uint NextSeed, int Draw, bool Passed);

/// <summary>Explicit attributes; the fixed source config is chance 0/0/50 and damage bonus 10/0/300.</summary>
public readonly record struct CriticalAttributes(int ChanceAddA, int ChanceAddB, int ChanceReduction,
    int DamageAddA, int DamageAddB, int DamageReduction);
/// <summary>Explicit attributes; the selected non-both-0x200 config clamps to 600..1150 per thousand.</summary>
public readonly record struct DestinyAttributes(int AttackerBonus, int TargetReduction);

public readonly record struct SettlementInput(TrainingArithmeticContract Contract, int AttackValue,
    int FixedDefense, int PercentDefense, int PenetrationPercent, int AttackerSeries, int TargetSeries,
    CriticalAttributes Critical, DestinyAttributes Destiny, int CurrentHp,
    int GroupPercent, int CallerPercent, int CallerFlat);

public sealed record SettlementResult(int FactorValue, int PreDefenseDamage,
    int FixedDefenseAfterPenetration, int PercentageDefense, int TotalDefense, int AppliedDefense,
    long DamageAfterDefense, int SeriesFactor, long DamageAfterSeries,
    int CriticalChance, int CriticalBonus, ProbabilityDraw CriticalDraw, long DamageAfterCritical,
    int DestinyPerThousand, long DamageAfterDestiny, long DamageAfterMinimum,
    int Damage, int HpBefore, int HpAfter)
{
    public uint NextSeed => CriticalDraw.NextSeed;
}

/// <summary>
/// Bounded, pure arithmetic derived from COMBAT_ARITHMETIC_EVIDENCE.md and COMBAT_HP_BOUNDARIES.md.
/// All original int32 stages must remain representable; rejection is NEW admission, not GS overflow
/// behavior. Only the probability LCG deliberately wraps uint32. There is no clock, persistence,
/// network, actor lookup, initial-stat inference, original GS execution or full-game parity claim.
/// </summary>
public static class TrainingArithmetic
{
    // Exact 49 initial bytes in combat-hp-evidence/binary-evidence.json, g_SeriesArrib initial data.
    // This immutable API uses that selected table, not a claim about original runtime table writers.
    private static readonly byte[] SeriesTable =
    [
        100, 75, 75, 75, 75, 75, 0,
        125, 75, 150, 100, 50, 100, 50,
        125, 50, 75, 100, 100, 150, 50,
        125, 100, 100, 75, 150, 50, 50,
        125, 150, 100, 50, 75, 100, 50,
        125, 100, 50, 150, 100, 75, 50,
        150, 125, 125, 125, 125, 125, 75
    ];

    public static int HitRate(HitInput input)
    {
        Range(input.A, 1, 10000, nameof(input.A));
        Range(input.B, 1, 10000, nameof(input.B));
        Range(input.MinimumRate, 0, 100, nameof(input.MinimumRate));
        Range(input.MaximumRate, input.MinimumRate, 100, nameof(input.MaximumRate));

        // Deliberately round inputs and the multiply to binary32 before doing the binary64 ratio.
        float dodge = MathF.Max((float)input.Dodge, 1.0f);
        float denominator = (float)input.A * dodge;
        int quotient = TruncateInt32((double)(float)input.Hit * 100.0 / (double)denominator);
        checked
        {
            // Preserve the otherwise-cancelling original 100-minus intermediate overflow domain.
            int avoidance = (100 - quotient * input.B) + input.Reduction;
            int rate = (100 - avoidance) + input.Bonus;
            return Math.Clamp(rate, input.MinimumRate, input.MaximumRate);
        }
    }

    public static int SampleAttack(AttackInput input)
    {
        Range(input.Mode, 0, 3, nameof(input.Mode));
        if (input.Maximum < input.Minimum)
            throw new ArgumentOutOfRangeException(nameof(input.Maximum), "training_attack_range_reversed");
        if (input.ExternalIntegerDraw < 0)
            throw new ArgumentOutOfRangeException(nameof(input.ExternalIntegerDraw), "training_attack_draw_negative");
        if (input.Override is not (AttackOverride.None or AttackOverride.Maximum or AttackOverride.Midpoint))
            throw new ArgumentOutOfRangeException(nameof(input.Override), "training_attack_override_unknown");
        checked
        {
            int total = input.Minimum + input.Maximum;
            if (total <= 0) return 0;
            if (input.Mode == 1) return input.Minimum;
            if (input.Mode == 2) return input.Maximum;
            int midpoint = total / 2;
            if (input.Mode == 3) return midpoint;
            int sampled = input.Minimum == input.Maximum ? input.Minimum
                : input.Minimum + input.ExternalIntegerDraw % (input.Maximum - input.Minimum);
            return input.Override switch
            {
                AttackOverride.Maximum => input.Maximum,
                AttackOverride.Midpoint => midpoint,
                _ => sampled
            };
        }
    }

    /// <summary>Ordinary nonproxy factor only; no adjustment or later damage settlement is implied.</summary>
    public static int Factor(FactorInput input)
    {
        FactorStats s = input.Stats;
        FactorCoefficients f = input.Coefficients;
        checked
        {
            int sum = f.A * s.A / 100;
            sum += f.B * s.B / 100;
            sum += f.C * s.C / 100;
            sum += f.D * s.D / 100;
            sum += f.E * s.E / 100;
            double value = f.X * input.Attack / 100;
            value += (1.0 + (double)f.Y * (double)input.Level / 100.0) * (double)sum;
            value += f.F * input.Weapon / 100;
            value = (double)f.Z + value;
            return TruncateInt32(value);
        }
    }

    public static int Probability(ProbabilityInput input)
    {
        checked
        {
            int value = input.PA * input.Attack / 100 + input.PB * input.EffectiveLevelDifference;
            value += input.PC * input.Level / 100;
            value = value * input.PD / 100 + input.PX;
            return Math.Max(value, 0); // Deliberately no upper clamp to 100.
        }
    }

    /// <summary>Only the explicitly absent/identity adjustment case; original M&lt;=0 skips the cap.</summary>
    public static int ApplyIdentityCap(int value, int originalM) => originalM > 0 ? Math.Min(value, originalM) : value;

    public static ProbabilityDraw DrawProbability(uint seed, int probability)
    {
        uint next = unchecked(seed * 3877u + 29573u);
        int draw = (int)(next % 100u);
        return new(next, draw, draw < probability); // P<=0 and P>=100 still consume exactly one draw.
    }

    public static int SeriesFactor(int attackerSeries, int targetSeries)
    {
        Range(attackerSeries, 0, 6, nameof(attackerSeries));
        Range(targetSeries, 0, 6, nameof(targetSeries));
        return SeriesTable[attackerSeries * 7 + targetSeries];
    }

    public static int CriticalChance(CriticalAttributes attributes)
    {
        checked { return Math.Clamp(0 + attributes.ChanceAddA + attributes.ChanceAddB - attributes.ChanceReduction, 0, 50); }
    }

    public static int CriticalDamageBonus(CriticalAttributes attributes)
    {
        checked { return Math.Clamp(10 + attributes.DamageAddA + attributes.DamageAddB - attributes.DamageReduction, 0, 300); }
    }

    public static int DestinyPerThousand(DestinyAttributes attributes)
    {
        checked { return Math.Clamp(1000 + attributes.AttackerBonus - attributes.TargetReduction, 600, 1150); }
    }

    /// <summary>
    /// One admitted, already-hit NEW training settlement. The host separately schedules hit and
    /// factor-probability draws. This function consumes exactly one critical draw, even at P0,
    /// and owns no shared RNG state. It returns arithmetic HP only, never a death/reward event.
    /// Group/caller corrections must be explicit; the V1 host fixes each to NEW0.
    /// </summary>
    public static SettlementResult ResolveSettlement(SettlementInput input, uint probabilitySeed)
    {
        if (input.Contract is not (TrainingArithmeticContract.NewTrainingNoSpecialStateV1 or TrainingArithmeticContract.NewWantedOrdinaryV1))
            throw new ArgumentException("explicit_finite_no_special_state_contract_required", nameof(input));
        Range(input.CurrentHp, 0, int.MaxValue, nameof(input.CurrentHp));
        Range(input.CallerPercent, 0, 100, nameof(input.CallerPercent));
        Range(input.CallerFlat, 0, int.MaxValue, nameof(input.CallerFlat));
        int series = SeriesFactor(input.AttackerSeries, input.TargetSeries);
        checked
        {
            // X100 is intentionally multiplied before dividing. Widening would admit undocumented overflow.
            int factor = input.AttackValue * 100 / 100;
            int corrected = factor * (100 + input.GroupPercent - input.CallerPercent) / 100 - input.CallerFlat;
            int preDefense = Math.Max(corrected, 1);
            int fixedDefense = input.FixedDefense * (100 - input.PenetrationPercent) / 100;
            int percentageDefense = input.PercentDefense * preDefense * 100 / 10000;
            int totalDefense = fixedDefense + percentageDefense;
            int appliedDefense = Math.Clamp(totalDefense, 0, preDefense);
            long afterDefense = preDefense - appliedDefense;
            long afterSeries = afterDefense * series / 100;
            int criticalChance = CriticalChance(input.Critical);
            ProbabilityDraw criticalDraw = DrawProbability(probabilitySeed, criticalChance);
            // The original bonus helper is reached only after a successful critical draw.
            int criticalBonus = criticalDraw.Passed ? CriticalDamageBonus(input.Critical) : 0;
            long afterCritical = criticalDraw.Passed ? afterSeries * (100 + criticalBonus) / 100 : afterSeries;
            int destiny = DestinyPerThousand(input.Destiny);
            long afterDestiny = afterCritical * destiny / 1000;
            long afterMinimum = Math.Max(afterDestiny, 1L);
            int damage = (int)Math.Min(afterMinimum, input.CurrentHp);
            return new(factor, preDefense, fixedDefense, percentageDefense, totalDefense, appliedDefense,
                afterDefense, series, afterSeries, criticalChance, criticalBonus, criticalDraw, afterCritical,
                destiny, afterDestiny, afterMinimum, damage, input.CurrentHp, input.CurrentHp - damage);
        }
    }

    private static int TruncateInt32(double value)
    {
        if (!double.IsFinite(value)) throw new OverflowException("training_nonfinite_int32_conversion");
        double truncated = Math.Truncate(value);
        if (truncated < int.MinValue || truncated > int.MaxValue)
            throw new OverflowException("training_out_of_range_int32_conversion");
        return checked((int)truncated);
    }

    private static void Range(int value, int minimum, int maximum, string parameter)
    {
        if (value < minimum || value > maximum)
            throw new ArgumentOutOfRangeException(parameter, "training_arithmetic_outside_admitted_range");
    }
}
