using Jianxia2.BusinessHost.Training;
using GsFoundation.EquipmentAttackSource;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Reconstructed from restored pinned source21 JSON, not a recovered lost report.
internal sealed record LuohanSourceRow(int SkillId,int Level,int BurstRaw,int NextWaitRaw,
    int MissileWaitRaw,int MissileCount,int UseAr,int UseRange,int SubProbability,int SubFactor,
    int DamageX,int DamageProbabilityB,int DamageProbabilityX,int StateZ,int StateProbabilityX,int PersistRaw,
    string DamageVector,string StateVector);
internal static class LuohanSource
{
    internal static readonly int[] LearningLevels=[12,15,18,21,24,27,30];
    private static readonly Lazy<int[]> LearningExperienceValues=new(()=>Enumerable.Range(0,7).Select(level=>checked((int)ConfiguredLearningExperience.Luohan.Cost(level))).ToArray());
    internal static int[] LearningExperience=>LearningExperienceValues.Value;
    private static readonly int[] MainX=[95,100,105,110,115,120,125];
    private static readonly int[] ChildX=[95,100,105,110,135,145,155];
    private static readonly int[] SubP=[0,0,8,9,10,12,15],SubF=[0,0,10,12,15,17,20];
    internal static LuohanSourceRow Row(int skill,int level)
    {
        if(level is <1 or >7||skill is not(35 or 177 or 178))throw new InvalidDataException("luohan_source_domain");
        int i=level-1,x=skill==35?MainX[i]:ChildX[i]+(skill==178?50:0),pb=skill==178?0:20,z=skill==178?0:1,px=skill==178?100:25;
        var row = new LuohanSourceRow(skill,level,skill==35?(level<5?12:19):0,skill==35?(level<5?9:14):0,
            skill==35?4:0,skill==35&&level>=5?2:1,skill==178?0:1,skill==35?144:96,
            skill==177?SubP[i]:0,skill==177?SubF[i]:0,x,pb,100,z,px,2,
            $"damage_life,0,0,0,0,0,0,0,{x},0,0,0,{pb},0,100,100",
            $"state_fetter,0,0,0,0,0,0,0,0,0,{z},0,0,0,100,{px}");
        return ConfiguredSkillTableParameters.Bind(skill==35?ConfiguredRootStageScalars.Bind(row):ConfiguredChildStageParameters.Bind(row));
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
