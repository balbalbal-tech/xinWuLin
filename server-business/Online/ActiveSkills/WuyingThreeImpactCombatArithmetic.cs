using GsFoundation.EquipmentAttackSource;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using SourceAttack = GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;

namespace Jianxia2.BusinessHost.ActiveSkills;

// NEW finite three-impact arithmetic. Each authoritative ordinal independently
// samples against the current live HP with continuous per-character RNG streams.
// This helper neither schedules hits nor authorizes a target or standalone child.
internal static class WuyingThreeImpactCombatArithmetic
{
    internal const string Contract = "NEW-wuying42-188-189-L1-three-impact-v2";
    internal const string CanonicalRules =
        "root42-mobile11076-L1-real1005-Gas3-MP0-cost-once;source-ordinals42,188,189-X30,30,85-PB20-PD100-PX100;" +
        "source-Type1-Series7-UseAR1-WeaponLimit1-no-state;Unity-stage2-effects189,201,202-delay0,300,600ms;" +
        "NEW-pinned-target-creation-same-accepted-snapshot-each-impact-currentHP-independent-hit-sample-critical;" +
        "NEW-continuous-private-probability3877+29573-and-independent-external1664525+1013904223;" +
        "source-Type1-mode0-actual-glove-sampling-with-two-P0-overrides-on-hit;" +
        "NEW-L1-route0-fivebase10-Dacheng-accuracy120-hitcap95-defense4-percent3-penetration10-seriesindices0,0;" +
        "source189-L1-sub190-sub191-probability0-factor0;NEW-substitution-disabled-byte-RNG-not-reconstructed;" +
        "no-native-GS-nextwait-unit-conversion-no-missile55-no-AOE-no-independent188189190191-admission;" +
        "NEW-one-authoritative-outcome-per-ordinal-miss-consumes-ordinal-no-refund-cancel-death-scope-retirement-stops-pending";

    internal static void ValidateSource() => WuyingThreeImpactSource.Validate();

    private static ExplicitZeroAttackDomain Domain() => ExplicitZeroAttackDomain.Require(
        ExplicitZeroAttackDomain.RequiredOwnerByteOffsets.ToArray().ToDictionary(x => x, _ => 0), true);
    private static ProjectedPlayerAttack Project(LuohanMagicAttackSnapshot s) => SourceAttack.Project(
        new(5, s.PlayerRoute, s.Attributes, new(true, 1, true, s.Detail, s.Durability, 1, s.PhysicalPacked, s.MagicPacked), s.WeaponSeries), Domain());

    internal static BladeRootCombatTrace Resolve(int ordinal, LuohanMagicAttackSnapshot s, int hp, uint probabilitySeed, uint externalSeed,
        MobileBladeTargetHealthPolicy health, MobileDachengPassiveGrant? grant)
    {
        ValidateSource();
        var source = WuyingThreeImpactSource.ForOrdinal(ordinal);
        if (!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health) || hp < 1 || hp > health.MaxHp || s.Version != 1 ||
            s.PlayerLevel != 1 || s.PlayerRoute != 0 || s.Detail != 0 || s.Durability != 70 || s.WeaponGuid == 0 ||
            s.WeaponSerial != s.WeaponGuid || s.SourceInstanceId != 2 || s.SourceGeneration != 1 ||
            s.Attributes != BladeRootCombatArithmetic.ProjectTestAttributes(1, 0))
            throw new NotSupportedException("wuying_three_magic_finite_domain");
        var rebuilt = GsFoundation.EquipmentAttackSource.EquipmentAttackSource.RebuildOrdinaryWeapon(
            MobileTumoEquipmentPolicy.GloveTemplate, s.ItemSeed, s.CreationTime);
        if (s.PhysicalPacked != rebuilt.PhysicalPacked || s.MagicPacked != rebuilt.MagicPacked || s.WeaponSeries != rebuilt.Series)
            throw new InvalidDataException("wuying_three_magic_source_item");
        var projected = Project(s);
        if (s.Physical != projected.Physical || s.Magic != projected.Magic)
            throw new InvalidDataException("wuying_three_magic_projection");
        var parameters = WuyingThreeImpactSource.DamageParameters(source.GsSkillId);
        int accuracy = BladeRootCombatArithmetic.DachengAccuracy(grant);
        int rate = TrainingArithmetic.HitRate(new(accuracy, 0, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(probabilitySeed, rate);
        uint probability = hit.NextSeed, external = externalSeed;
        int draws = 1, externalDraws = 0;
        int? actorDraw = null, weaponDraw = null, attack = null, weapon = null, raw = null;
        ProbabilityDraw? factor = null, maximum = null, midpoint = null;
        ActiveDamageTrace? type1 = null;
        BladeRootCombatSettlement? settlement = null;
        int factorProbability = TrainingArithmetic.Probability(new(parameters.PA, parameters.PB, parameters.PC, parameters.PD, parameters.PX, 0, 0, 1));
        if (!hit.Passed) return Trace("miss");
        factor = TrainingArithmetic.DrawProbability(probability, factorProbability);
        probability = factor.Value.NextSeed; draws++;
        if (!factor.Value.Passed) return Trace("factor_miss");
        int Rand()
        {
            external = unchecked(external * 1664525u + 1013904223u);
            int value = (int)(external >> 1); externalDraws++;
            if (externalDraws == 1 && s.Magic.Minimum != s.Magic.Maximum) actorDraw = value;
            else weaponDraw = value;
            return value;
        }
        uint Lcg(uint limit)
        {
            if (limit != 100) throw new NotSupportedException("wuying_three_override_limit");
            var next = TrainingArithmetic.DrawProbability(probability, 0);
            probability = next.NextSeed; draws++;
            if (maximum is null) maximum = next;
            else if (midpoint is null) midpoint = next;
            else throw new InvalidDataException("wuying_three_override_count");
            return (uint)next.Draw;
        }
        var sample = SourceAttack.Sample(projected, Domain(), 1, 0, Rand, Lcg);
        if (sample.ProbabilityLcgDraws != 2 || sample.Values.ExternalRandDraws != externalDraws)
            throw new InvalidDataException("wuying_three_sample_count");
        attack = sample.Values.Attack; weapon = sample.Values.Weapon;
        uint criticalSeed = probability;
        type1 = ActiveSkillArithmetic.ResolveFactor(attack.Value, hp, criticalSeed, parameters.Coefficients.X,
            4, 3, 10, sourceZ: parameters.Coefficients.Z, sampledWeapon: weapon);
        var critical = TrainingArithmetic.DrawProbability(criticalSeed, type1.CriticalChance);
        if (type1.NextSeed != critical.NextSeed || type1.CriticalDraw != critical.Draw || type1.SeriesFactor != 100)
            throw new InvalidDataException("wuying_three_type1_critical_series");
        probability = type1.NextSeed; draws++; raw = type1.Factor;
        settlement = new(type1.PreDefense, type1.Defense.Fixed, type1.Defense.Percent, type1.Defense.Applied,
            checked((int)type1.Defense.Residual), type1.SeriesFactor, type1.CriticalChance, critical, type1.CriticalBonus,
            type1.Destiny, type1.Damage, type1.HpBefore, type1.HpAfter);
        return Trace("hit");

        BladeRootCombatTrace Trace(string outcome) => new(Contract, source.GsSkillId, 11076, 1, s.PlayerLevel, s.PlayerRoute,
            s.Attributes, raw, factorProbability, rate, probabilitySeed, probability, draws, hit, factor, settlement,
            hp, settlement?.HpAfter ?? hp, settlement?.Damage ?? 0, outcome)
        {
            DachengPassive = grant,
            MagicAttack = new(s, externalSeed, external, externalDraws, actorDraw, weaponDraw, maximum, midpoint,
                attack, weapon, type1)
        };
    }
}
