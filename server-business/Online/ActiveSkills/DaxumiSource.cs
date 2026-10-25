using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record DaxumiSourceRow(int SkillId, int Level, int BurstRaw, int UseRange,
    int DamageX, int DefenseAmplifierZ, string DamageVector, string AmplifierVector);
internal sealed record DaxumiImpactTrace(uint SeedBefore, uint SeedAfter, int HitRate, int HitDraw,
    int? AmplifierProbability, int? AmplifierDraw, int GroupPercent, int? FactorProbability,
    int? FactorDraw, ActiveDamageTrace? Damage, string Outcome);

// Bounded original 41 L1 data and ordinary arithmetic. No mobile admission.
internal static class DaxumiSource
{
    internal const int RootSkill = 41, DisplaySkill = 11075, FormerSkill = 38;
    internal const string RootScript = @"\script\skill\少林武僧\大须弥掌.lua";
    internal const string SourcePins = "gs5988037fa7f800370581c30c23d3b12a37655a9c;skills=965d2b04a914b5aa486dfa7ddb920beb4487b56d;41=e704f776a6055a9051dee0aea5fdba6390b9457f;skillfunctions=2df0ce373692db6a3e2b807351070e50c304bce7";

    internal static DaxumiSourceRow Row(int skill, int level)
    {
        if (skill != RootSkill || level != 1)
            throw new NotSupportedException("daxumi_source_outside_41_L1");
        return ConfiguredDaxumiL1Parameters.Create(skill,level);
    }

    internal static int GasCost(int current) => ActiveSkillArithmetic.GasCost(2, 0, 0, current);

    // Original 5C68BC: positive Z uses EXTERNAL percentage slot9e; negative Z
    // uses INTERNAL slot9d. It adds percentage points to the damage accumulator,
    // with no division by100 here and no mutation of either defense attribute.
    // checked arithmetic deliberately rejects native signed32 overflow domains.
    internal static int AddEnemyDefensePercent(int accumulator, int resolvedZ,
        int externalPercentSlot9e, int internalPercentSlot9d)
    {
        checked
        {
            return accumulator + (resolvedZ > 0 ? resolvedZ * externalPercentSlot9e :
                resolvedZ < 0 ? -resolvedZ * internalPercentSlot9d : 0);
        }
    }

    // Both original IDs186/187 exist but both L1 probabilities/factors are zero.
    // These NEW explicit modifier inputs must all be zero, including the separate
    // second-branch slot106 and second signed16 record absent in older QA profiles.
    internal static LuohanSubTrace SelectStage(uint seed, LuohanQaProfile p,
        int sub2Add106 = 0, int sub2RecordSigned16 = 0)
    {
        RequireFiniteProfile(p);
        if (sub2Add106 != 0 || sub2RecordSigned16 != 0)
            throw new NotSupportedException("daxumi_unclosed_sub2_modifiers");
        var order = LuohanSubSelection.Draw(seed);
        var first = LuohanSubSelection.Draw(order.Seed);
        var second = LuohanSubSelection.Draw(first.Seed);
        return new(seed, second.Seed, order.Draw, first.Draw, second.Draw, 0, RootSkill,
            order.Draw < 50 ? "sub1-sub2" : "sub2-sub1", true);
    }

    // externalPercentSlot9e is an explicit independent NEW input, not p.PercentDefense
    // (which is INTERNAL slot9d). The future practice consumer must own its value.
    internal static DaxumiImpactTrace Resolve(int skill, int level, LuohanQaProfile p,
        int externalPercentSlot9e, int hp, uint seed)
    {
        var row = Row(skill, level);
        RequireFiniteProfile(p);
        if (externalPercentSlot9e is < 0 or > 100)
            throw new NotSupportedException("daxumi_external_percent_outside_NEW_finite_domain");
        if (hp is < 1 or > 144) throw new InvalidDataException("daxumi_live_finite_hp");
        uint before = seed;
        int rate = TrainingArithmetic.HitRate(new(p.Hit, p.Dodge, 0, 0, 10, 10, 5, 95));
        var hit = TrainingArithmetic.DrawProbability(seed, rate); seed = hit.NextSeed;
        if (!hit.Passed) return new(before, seed, rate, hit.Draw, null, null, 0, null, null, null, "miss");

        // 5C6118 sorts magic ID4 before ID10, despite the Lua's opposite order.
        // 5C62F7 draws each record independently; Lua defaults are pD=pX=100.
        var parameters = ConfiguredDaxumiL1Parameters.Parameters;
        var af = parameters.Amplifier.Factors;
        int amplifierProbability = TrainingArithmetic.Probability(new(af[10], af[11], af[12], af[13], af[14],
            p.Attack, p.EffectiveLevelDifference, level));
        var amplifier = TrainingArithmetic.DrawProbability(seed, amplifierProbability); seed = amplifier.NextSeed;
        int percent = amplifier.Passed ? AddEnemyDefensePercent(0, row.DefenseAmplifierZ,
            externalPercentSlot9e, p.PercentDefense) : 0;
        var df = parameters.Damage.Factors;
        int probability = TrainingArithmetic.Probability(new(df[10], df[11], df[12], df[13], df[14],
            p.Attack, p.EffectiveLevelDifference, level));
        var factor = TrainingArithmetic.DrawProbability(seed, probability); seed = factor.NextSeed;
        if (!factor.Passed) return new(before, seed, rate, hit.Draw, amplifierProbability, amplifier.Draw,
            percent, probability, factor.Draw, null, "factor_miss");
        // 5C8DC6 consumes the accumulated percentage before ordinary Type1 defense.
        // No fetter/state record exists: do not call LuohanSource.Resolve, which
        // would consume an additional state probability draw after the critical draw.
        var damage = ActiveSkillArithmetic.ResolveFactor(p.Attack, hp, seed, row.DamageX,
            p.FixedDefense, p.PercentDefense, p.Penetration, groupPercent: percent);
        return new(before, damage.NextSeed, rate, hit.Draw, amplifierProbability, amplifier.Draw,
            percent, probability, factor.Draw, damage, "hit");
    }

    private static void RequireFiniteProfile(LuohanQaProfile p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if (p.Attack != 100 || p.Hit != 100 || p.Dodge != 0 || p.FixedDefense != 4 ||
            p.PercentDefense != 3 || p.Penetration != 10 || p.EffectiveLevelDifference != 0 ||
            p.GasPercent != 0 || p.GasReduction != 0 || p.SubAttribute9f != 0 || p.SubAdd105 != 0 ||
            p.SubAddE3 != 0 || p.SubRecordSigned16 != 0 || p.SubByteBonus != 0 ||
            p.FetterImmunity != 0 || p.TargetMaxHp != 144)
            throw new NotSupportedException("daxumi_outside_NEW_finite_practice_profile");
    }
}
