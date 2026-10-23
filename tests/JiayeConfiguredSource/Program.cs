using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;

int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject(Action action,string name){try{action();}catch(NotSupportedException){checks++;return;}throw new Exception(name);}
var rows=RuntimeSkillCostSource.ReadConfiguredLevel(36,1);
var damage=rows.Where(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
Check(damage.Length==1&&damage[0].Index==1,"single original damage record");
Check(damage[0].Value=="damage_life,0,0,0,0,0,0,0,75,0,0,0,20,0,100,100","exact original GS36 L1 vector");
var parameters=SourceDamageLifeParameters.Parse(new(damage[0].Category,damage[0].Index,damage[0].Value));
Check(parameters.Coefficients==new FactorCoefficients(0,0,0,0,0,0,75,0,0)&&parameters.Maximum==0&&parameters.PA==0&&parameters.PB==20&&parameters.PC==0&&parameters.PD==100&&parameters.PX==100,"all source numeric fields");
JiayeRootCombatArithmetic.ValidateSource();
var cached=JiayeRootCombatArithmetic.Parameters;
JiayeRootCombatArithmetic.ValidateSource();
Check(ReferenceEquals(cached,JiayeRootCombatArithmetic.Parameters)&&cached==parameters,"same actual consumer cache");
int sourceProbability=TrainingArithmetic.Probability(new(cached.PA,cached.PB,cached.PC,cached.PD,cached.PX,0,0,1));
Check(sourceProbability==TrainingArithmetic.Probability(new(0,20,0,100,100,0,0,1)),"unchanged probability arithmetic");
foreach(uint seed in new uint[]{0,1,42,123456789,uint.MaxValue})
{
    Check(TrainingArithmetic.DrawProbability(seed,sourceProbability)==TrainingArithmetic.DrawProbability(seed,TrainingArithmetic.Probability(new(0,20,0,100,100,0,0,1))),"same factor RNG draw/next seed");
    foreach(int attack in new[]{0,1,17,33,100,9999,1000000})
    {
        var actual=ActiveSkillArithmetic.ResolveFactor(attack,1000,seed,cached.Coefficients.X,4,3,10,sampledWeapon:17);
        var legacy=ActiveSkillArithmetic.ResolveFactor(attack,1000,seed,75,4,3,10,sampledWeapon:17);
        Check(actual==legacy,"same complete Type1 trace/rounding/next seed");
    }
}
Exception? Failure(Action action){try{action();return null;}catch(Exception error){return error;}}
foreach(int attack in new[]{int.MaxValue,int.MinValue})
{
    var actual=Failure(()=>ActiveSkillArithmetic.ResolveFactor(attack,1000,42,cached.Coefficients.X,4,3,10,sampledWeapon:17));
    var legacy=Failure(()=>ActiveSkillArithmetic.ResolveFactor(attack,1000,42,75,4,3,10,sampledWeapon:17));
    Check(actual is OverflowException&&legacy?.GetType()==actual.GetType(),"unchanged checked overflow boundary");
}
Check(rows.Any(r=>r.Category=="SKILL_MAGIC_STATE_ATTRIB"&&r.Value=="state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25"),"state remains source data, not executed");
Reject(()=>RuntimeSkillCostSource.ReadConfiguredLevel(36,2),"unconfigured level rejected");
Reject(()=>RuntimeSkillCostSource.ReadConfiguredLevel(179,1),"child not independently admitted");
Console.WriteLine($"PASS {checks} GS36 configured source checks; no world or cast created.");
