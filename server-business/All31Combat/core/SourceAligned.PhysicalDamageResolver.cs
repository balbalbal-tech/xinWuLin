using System.Collections.Immutable;

namespace XinWuLin.SourceAlignedDamage;

/// <summary>
/// NEW pure integration boundary over an existing bounded source-recovered arithmetic slice.
/// No HP write, gameplay activation, equipment projection, original actor inference, or RNG owner.
/// Source operation order is preserved; bounds and rejection behavior are explicit NEW admission.
/// </summary>
public static class PhysicalDamageResolver
{
    public const string PolicyId = "NEW-source-aligned-unarmed-or-owned-projected-type0-v2";
    private static readonly byte[] SeriesTable =
    [
        100,75,75,75,75,75,0, 125,75,150,100,50,100,50,
        125,50,75,100,100,150,50, 125,100,100,75,150,50,50,
        125,150,100,50,75,100,50, 125,100,50,150,100,75,50,
        150,125,125,125,125,125,75
    ];

    public static DamageResolution Resolve(DamageInput? input, RandomInput random)
    {
        var sources = ImmutableArray<InputTrace>.Empty;
        DamageResolution Reject(string reason) => new(DamageOutcome.Rejected, reason,
            random.ProbabilitySeed, random.ProbabilitySeed, 0, 0, null, null, null, 0, null, null,
            sources, ImmutableArray<ProbabilityStep>.Empty, null);
        if (input is null) return Reject("input_missing");
        if (input.Domain is not (PhysicalDamageDomain.KnownUnarmedNoSpecialStatesV1 or PhysicalDamageDomain.NewOwnedWeaponProjectedActorV1))
            return Reject("explicit_known_unarmed_no_special_state_domain_required");
        if (input.Attack is null || input.Hit is null || input.Defense is null || input.Series is null ||
            input.Critical is null || input.Destiny is null || input.Caller is null)
            return Reject("input_section_missing");
        var fields = Fields(input).ToArray();
        var missing = fields.Where(x => !x.Number.IsKnown).Select(x => x.Name).ToArray();
        if (missing.Length != 0) return Reject("unknown_input:" + string.Join(',', missing));
        sources = fields.Select(x => new InputTrace(x.Name, x.Number.Value!.Value,
            x.Number.Origin, x.Number.Evidence!)).ToImmutableArray();
        int V(KnownNumber number) => number.Value!.Value;
        var a = input.Attack; var h = input.Hit; var d = input.Defense;
        var c = input.Critical; var destiny = input.Destiny; var caller = input.Caller;
        try
        {
            Require(V(a.Minimum), 0, 1_000_000, "attack_minimum");
            Require(V(a.Maximum), V(a.Minimum), 1_000_000, "attack_maximum");
            Require(V(h.Hit), 0, 1_000_000, "hit"); Require(V(h.Dodge), 0, 1_000_000, "dodge");
            Require(V(h.CoefficientA), 1, 10_000, "hit_coefficient_a");
            Require(V(h.CoefficientB), 1, 10_000, "hit_coefficient_b");
            Require(V(h.MinimumRate), 0, 100, "hit_minimum");
            Require(V(h.MaximumRate), V(h.MinimumRate), 100, "hit_maximum");
            Require(V(d.Fixed), 0, 1_000_000, "fixed_defense");
            Require(V(d.Percent), 0, 100, "percent_defense");
            Require(V(d.PenetrationPercent), 0, 100, "penetration");
            Require(V(input.Series.Attacker), 0, 6, "attacker_series");
            Require(V(input.Series.Target), 0, 6, "target_series");
            Require(V(caller.CallerPercent), 0, 100, "caller_percent");
            Require(V(caller.CallerFlat), 0, int.MaxValue, "caller_flat");
            Require(V(input.TargetHp), 1, int.MaxValue, "target_hp");
            if (random.ExternalAttackDraw is < 0) return Reject("external_attack_draw_negative");
            checked
            {
                // Original rounds each operand and multiplication to binary32 before a binary64 ratio.
                float dodge = MathF.Max((float)V(h.Dodge), 1.0f);
                float denominator = (float)V(h.CoefficientA) * dodge;
                int quotient = Truncate((double)(float)V(h.Hit) * 100.0 / denominator);
                int avoidance = (100 - quotient * V(h.CoefficientB)) + V(h.Reduction);
                int rate = Math.Clamp((100 - avoidance) + V(h.Bonus), V(h.MinimumRate), V(h.MaximumRate));
                uint seed = random.ProbabilitySeed;
                var draws = ImmutableArray.CreateBuilder<ProbabilityStep>();
                bool Draw(string stage, int threshold)
                {
                    uint before = seed; seed = unchecked(seed * 3877u + 29573u);
                    int value = (int)(seed % 100u); bool passed = value < threshold;
                    draws.Add(new(stage, before, seed, value, threshold, passed)); return passed;
                }
                int hp = V(input.TargetHp);
                if (!Draw("hit", rate))
                    return new(DamageOutcome.Miss, "miss", random.ProbabilitySeed, seed, draws.Count,
                        0, null, rate, null, 0, hp, hp, sources, draws.ToImmutable(), null);

                int sample = 0, externalDraws = 0; int? externalUsed = null;
                if (V(a.Minimum) + V(a.Maximum) > 0)
                {
                    if (V(a.Minimum) == V(a.Maximum)) sample = V(a.Minimum);
                    else
                    {
                        if (random.ExternalAttackDraw is not int external) return Reject("external_attack_draw_required");
                        sample = V(a.Minimum) + external % (V(a.Maximum) - V(a.Minimum));
                        externalDraws = 1; externalUsed = external;
                    }
                    // Explicit zero override probabilities still consume two original LCG draws.
                    Draw("maximum_override_zero", 0); Draw("midpoint_override_zero", 0);
                }
                Draw("factor_always", 100);
                // Fixed Type0/X100, identity adjustment; no weapon factor or mixed-damage branch.
                int factor = sample * 100 / 100;
                int corrected = factor * (100 + V(caller.GroupPercent) - V(caller.CallerPercent)) / 100 - V(caller.CallerFlat);
                int preDefense = Math.Max(corrected, 1);
                int fixedDefense = V(d.Fixed) * (100 - V(d.PenetrationPercent)) / 100;
                int percentageDefense = V(d.Percent) * preDefense * 100 / 10000;
                int totalDefense = fixedDefense + percentageDefense;
                int appliedDefense = Math.Clamp(totalDefense, 0, preDefense);
                long afterDefense = preDefense - appliedDefense;
                int series = SeriesTable[V(input.Series.Attacker) * 7 + V(input.Series.Target)];
                long afterSeries = afterDefense * series / 100;
                int criticalChance = Math.Clamp(V(c.ChanceAddA) + V(c.ChanceAddB) - V(c.ChanceReduction), 0, 50);
                bool critical = Draw("critical", criticalChance);
                int criticalBonus = critical ? Math.Clamp(10 + V(c.DamageAddA) + V(c.DamageAddB) - V(c.DamageReduction), 0, 300) : 0;
                long afterCritical = critical ? afterSeries * (100 + criticalBonus) / 100 : afterSeries;
                int fate = Math.Clamp(1000 + V(destiny.AttackerBonus) - V(destiny.TargetReduction), 600, 1150);
                long afterDestiny = afterCritical * fate / 1000;
                long afterMinimum = Math.Max(afterDestiny, 1L);
                int damage = (int)Math.Min(afterMinimum, hp);
                var trace = new SettlementTrace(sample, preDefense, fixedDefense, percentageDefense,
                    totalDefense, appliedDefense, afterDefense, series, afterSeries, criticalChance,
                    criticalBonus, afterCritical, fate, afterDestiny, afterMinimum);
                return new(DamageOutcome.Hit, "hit", random.ProbabilitySeed, seed, draws.Count,
                    externalDraws, externalUsed, rate, sample, damage, hp, hp - damage,
                    sources, draws.ToImmutable(), trace);
            }
        }
        catch (ArgumentOutOfRangeException error) { return Reject("outside_new_bounded_domain:" + error.ParamName); }
        catch (OverflowException) { return Reject("outside_source_int32_arithmetic_domain"); }
    }

    private static int Truncate(double value)
    {
        if (!double.IsFinite(value)) throw new OverflowException();
        double truncated = Math.Truncate(value);
        if (truncated < int.MinValue || truncated > int.MaxValue) throw new OverflowException();
        return checked((int)truncated);
    }
    private static void Require(int value, int low, int high, string name)
    { if (value < low || value > high) throw new ArgumentOutOfRangeException(name); }
    private static IEnumerable<(string Name, KnownNumber Number)> Fields(DamageInput x)
    {
        yield return ("attack.minimum", x.Attack.Minimum); yield return ("attack.maximum", x.Attack.Maximum);
        yield return ("hit.hit", x.Hit.Hit); yield return ("hit.dodge", x.Hit.Dodge);
        yield return ("hit.bonus", x.Hit.Bonus); yield return ("hit.reduction", x.Hit.Reduction);
        yield return ("hit.coefficientA", x.Hit.CoefficientA); yield return ("hit.coefficientB", x.Hit.CoefficientB);
        yield return ("hit.minimumRate", x.Hit.MinimumRate); yield return ("hit.maximumRate", x.Hit.MaximumRate);
        yield return ("defense.fixed", x.Defense.Fixed); yield return ("defense.percent", x.Defense.Percent);
        yield return ("defense.penetration", x.Defense.PenetrationPercent);
        yield return ("series.attacker", x.Series.Attacker); yield return ("series.target", x.Series.Target);
        yield return ("critical.chanceA", x.Critical.ChanceAddA); yield return ("critical.chanceB", x.Critical.ChanceAddB);
        yield return ("critical.chanceReduction", x.Critical.ChanceReduction);
        yield return ("critical.damageA", x.Critical.DamageAddA); yield return ("critical.damageB", x.Critical.DamageAddB);
        yield return ("critical.damageReduction", x.Critical.DamageReduction);
        yield return ("destiny.attackerBonus", x.Destiny.AttackerBonus); yield return ("destiny.targetReduction", x.Destiny.TargetReduction);
        yield return ("caller.groupPercent", x.Caller.GroupPercent); yield return ("caller.percent", x.Caller.CallerPercent);
        yield return ("caller.flat", x.Caller.CallerFlat); yield return ("target.hp", x.TargetHp);
    }
}
