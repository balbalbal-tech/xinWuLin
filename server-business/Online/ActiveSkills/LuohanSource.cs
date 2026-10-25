using Jianxia2.BusinessHost.Training;
using GsFoundation.EquipmentAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Reconstructed from restored pinned source21 JSON, not a recovered lost report.
internal static class LuohanSource
{
    private static readonly Lazy<int[]> LearningLevelValues=new(()=>Enumerable.Range(1,7).Select(ConfiguredLearningExperience.Luohan.RequiredPlayerLevel).ToArray());
    internal static int[] LearningLevels=>LearningLevelValues.Value;
    private static readonly Lazy<int[]> LearningExperienceValues=new(()=>Enumerable.Range(0,7).Select(level=>checked((int)ConfiguredLearningExperience.Luohan.Cost(level))).ToArray());
    internal static int[] LearningExperience=>LearningExperienceValues.Value;
    internal static LuohanSourceRow Row(int skill,int level)
    {
        if(level is <1 or >7||skill is not(35 or 177 or 178))throw new InvalidDataException("luohan_source_domain");
        return skill==35?ConfiguredRootStageScalars.Create(skill,level):ConfiguredChildStageParameters.Create(skill,level);
    }
    internal static LuohanImpactTrace Resolve(LuohanSourceRow source,LuohanQaProfile p,int hp,uint seed)=>
        ResolveCore(source,p,hp,seed,null);
    // NEW equipment-profile admission; source sampling is lazy after successful
    // hit/factor admission. Other profiles retain their old fixed-input schedule.
    internal static LuohanImpactTrace ResolveEquipment(LuohanSourceRow source,LuohanQaProfile p,int hp,uint seed,
        Func<DualAttackSample> sample)=>ResolveCore(source,p,hp,seed,sample);
    private static LuohanImpactTrace ResolveCore(LuohanSourceRow source,LuohanQaProfile p,int hp,uint seed,
        Func<DualAttackSample>? sample)
    {
        uint before=seed;int? rate=null,draw=null;
        if(source.UseAr!=0)
        {
            rate=TrainingArithmetic.HitRate(new(p.Hit,p.Dodge,0,0,10,10,5,95));
            var hit=TrainingArithmetic.DrawProbability(seed,rate.Value);seed=hit.NextSeed;draw=hit.Draw;
            if(!hit.Passed)return new(before,seed,rate,draw,null,null,null,null,"miss");
        }
        int probability=TrainingArithmetic.Probability(new(0,source.DamageProbabilityB,0,100,source.DamageProbabilityX,p.Attack,p.EffectiveLevelDifference,source.Level));
        var factor=TrainingArithmetic.DrawProbability(seed,probability);seed=factor.NextSeed;
        if(!factor.Passed)return new(before,seed,rate,draw,probability,factor.Draw,null,null,"factor_miss");
        var sampled=sample?.Invoke();
        var damage=ActiveSkillArithmetic.ResolveFactor(sampled?.Attack??p.Attack,hp,seed,source.DamageX,
            p.FixedDefense,p.PercentDefense,p.Penetration,sampledWeapon:sampled?.Weapon);
        var fetter=TrainingArithmetic.DrawProbability(damage.NextSeed,source.StateProbabilityX);
        return new(before,fetter.NextSeed,rate,draw,probability,factor.Draw,fetter.Draw,damage,"hit");
    }
}
