using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// Named NEW Root105 adapter. Old Practice100 admission and its source/profile
// identity stay unchanged. Only the already recovered coefficient/arithmetic is reused.
internal static class MobileNpc701RootSource
{
    internal const string CanonicalRules="NEW-root105-npc701-L2;attack8;hit100-dodge0-hit10,10,5,95;source-X100-probability0,0,0,100,100;"+
        "fixed-defense0-percent0-penetration0-series-neutral100-critical0-destiny0;independent-enemy-LCG-hit-factor-critical;lethal-clamp-to-actual-HP;no-reward-no-state-no-child";
    internal static string SourceSha256=>MobileNpc701PracticeSource.SourceSha256;
    internal static string ProfileSha256=>AdventureInitialPolicy.Digest(CanonicalRules+"|"+MobileBladeEnemyCombatContract.CanonicalRules);
    // Only movement provenance differs; the recovered coefficient and Resolve body stay unchanged.
    internal static string ChaseProfileSha256=>AdventureInitialPolicy.Digest(CanonicalRules+"|"+MobileBladeEnemyChaseContract.CanonicalRules);
    internal static MobileNpc701PracticeTrace Resolve(int actualPlayerHp,uint seed)
    {
        if(actualPlayerHp is <1 or >MobileBladeEnemyCombatContract.MaximumHp)
            throw new InvalidDataException("root_enemy_player_hp_domain");
        var parameters=MobileNpc701OriginalParameters.Current;
        uint before=seed;
        int rate=TrainingArithmetic.HitRate(new(100,0,0,0,10,10,5,95));
        var hit=TrainingArithmetic.DrawProbability(seed,rate);
        if(!hit.Passed)return new(701,2,actualPlayerHp,before,hit.NextSeed,rate,hit.Draw,null,null,null,0,"miss");
        int probability=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,MobileNpc701PracticeSource.Attack,0,2));
        var factor=TrainingArithmetic.DrawProbability(hit.NextSeed,probability);
        if(!factor.Passed)return new(701,2,actualPlayerHp,before,factor.NextSeed,rate,hit.Draw,probability,factor.Draw,null,0,"factor_miss");
        var damage=ActiveSkillArithmetic.ResolveFactor(MobileNpc701PracticeSource.Attack,actualPlayerHp,factor.NextSeed,parameters.Coefficients.X,0,0,0);
        return new(701,2,actualPlayerHp,before,damage.NextSeed,rate,hit.Draw,probability,factor.Draw,damage,damage.Damage,"hit");
    }
}
