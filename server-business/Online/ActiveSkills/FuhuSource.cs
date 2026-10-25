using Jianxia2.BusinessHost.Training;
namespace Jianxia2.BusinessHost.ActiveSkills;

internal static class FuhuSource
{
    internal const string Pins="gs5988037:46=da4b945f8b1d3cbef087310e492ed12add2dcbd7;195=cb1c9c796d98436b3512366524f1b6182490f042;196=6df2e356402ca7f0460911ab830c12075e2519d7";
    internal static LuohanSourceRow Row(int level)
    {
        if(level!=1)throw new InvalidDataException("fuhu_l1_only");
        return ConfiguredFuhuL1Parameters.Create(level);
    }
    // Original69C818: order then P1/P2, even both zero. Explicit NEW
    // practice modifiers are zero; Type2 195 cannot be selected in this domain.
    internal static LuohanSubTrace Select(uint seed)
    {
        var order=LuohanSubSelection.Draw(seed);var first=LuohanSubSelection.Draw(order.Seed);
        var second=LuohanSubSelection.Draw(first.Seed);
        return new(seed,second.Seed,order.Draw,first.Draw,second.Draw,0,46,
            order.Draw<50?"sub1-sub2":"sub2-sub1",true);
    }
    internal static LuohanImpactTrace Resolve(LuohanQaProfile profile,int hp,uint seed)
    {
        // Keep the caller's old input domain; only the independently original-
        // sealed snapshot supplies coefficients. No caller row becomes authority.
        int attack=profile.Attack;
        var parameters=ConfiguredFuhuL1Parameters.Damage;var f=parameters.Factors;
        int probability=TrainingArithmetic.Probability(new(f[10],f[11],f[12],f[13],f[14],attack,profile.EffectiveLevelDifference,1));
        var factor=TrainingArithmetic.DrawProbability(seed,probability);
        if(!factor.Passed)return new(seed,factor.NextSeed,null,null,probability,factor.Draw,null,null,"factor_miss");
        var damage=ActiveSkillArithmetic.ResolveFactor(profile.Attack,hp,factor.NextSeed,parameters.X,
            profile.FixedDefense,profile.PercentDefense,profile.Penetration,sourceZ:parameters.Z);
        return new(seed,damage.NextSeed,null,null,probability,factor.Draw,null,damage,"hit");
    }
}
