namespace Jianxia2.BusinessHost.ActiveSkills;

// Original GS 5988037 skills.txt + its actual LvlSetScript, L1 only.
// This source module does not admit a mobile cast or change CombatTest's proxy.
internal static class WeituoSource
{
    internal const int RootSkill = 38, NextSkill = 182, DisplaySkill = 11072;
    internal const string RootScript = @"\script\skill\少林武僧\韦陀拳.lua";
    internal const string ChildScript = @"\script\skill\少林武僧\韦陀拳(子).lua";
    // The table really points 183 at the ROOT script, not 韦陀拳(招).lua.
    internal const string Unadmitted183Script = RootScript;
    internal const string SourcePins = "gs5988037fa7f800370581c30c23d3b12a37655a9c;skills=965d2b04a914b5aa486dfa7ddb920beb4487b56d;38=a706247aa2d584b31d90fbe707f547d3db6c283d;182=d4a1f3a6e561399be4d6bc809a8d7ba828d280e0;missles=d25c89285a1a86bfbe222ca75333d10b6f28d59d";

    internal static LuohanSourceRow Row(int skill, int level)
    {
        if (level != 1 || skill is not (RootSkill or NextSkill))
            throw new NotSupportedException("weituo_source_outside_38_182_L1");
        var row = new LuohanSourceRow(skill, 1, skill == RootSkill ? 13 : 0, skill == RootSkill ? 10 : 0,
            skill == RootSkill ? 3 : 0, skill == RootSkill ? 2 : 1, 1, 96,
            0, 0, 80, 20, 100, 1, 10, 1,
            "damage_life,0,0,0,0,0,0,0,80,0,0,0,20,0,100,100",
            "state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,10");
        return ConfiguredSkillTableParameters.Bind(skill==38&&level==1?ConfiguredRootStageScalars.Bind(row):row);
    }

    internal static int GasCost(int current) => ActiveSkillArithmetic.GasCost(2, 0, 0, current);

    // At L1 with all sub modifiers zero, both probabilities are zero. The
    // original dispatcher STILL draws order, first and second, then keeps 182.
    internal static LuohanSubTrace SelectNext(uint seed, LuohanQaProfile profile)
    {
        RequireFiniteProfile(profile);
        var order = LuohanSubSelection.Draw(seed);
        var first = LuohanSubSelection.Draw(order.Seed);
        var second = LuohanSubSelection.Draw(first.Seed);
        return new(seed, second.Seed, order.Draw, first.Draw, second.Draw, 0, NextSkill,
            order.Draw < 50 ? "sub1-sub2" : "sub2-sub1", true);
    }

    internal static LuohanImpactTrace Resolve(int skill, int level, LuohanQaProfile profile, int hp, uint seed)
    {
        var row = Row(skill, level);
        RequireFiniteProfile(profile);
        if (hp is < 1 or > 144) throw new InvalidDataException("weituo_live_finite_hp");
        return LuohanSource.Resolve(row, profile, hp, seed);
    }

    // Explicit NEW existing mobile-practice inputs, not inferred native stats.
    // Nonzero modifiers could select 183 and are deliberately outside this batch.
    private static void RequireFiniteProfile(LuohanQaProfile p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if (p.Attack != 100 || p.Hit != 100 || p.Dodge != 0 || p.FixedDefense != 4 ||
            p.PercentDefense != 3 || p.Penetration != 10 || p.EffectiveLevelDifference != 0 ||
            p.GasPercent != 0 || p.GasReduction != 0 || p.SubAttribute9f != 0 || p.SubAdd105 != 0 ||
            p.SubAddE3 != 0 || p.SubRecordSigned16 != 0 || p.SubByteBonus != 0 ||
            p.FetterImmunity != 0 || p.TargetMaxHp != 144)
            throw new NotSupportedException("weituo_outside_NEW_finite_practice_profile");
    }
}
