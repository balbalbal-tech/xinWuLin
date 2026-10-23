using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;

int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
Exception? Failure(Action action){try{action();return null;}catch(Exception error){return error;}}
var sources=new (int Id,int X,int Z,int Count,Action Validate)[]
{
    (35,95,0,1,LuohanRootCombatArithmetic.ValidateSource),
    (36,75,0,1,JiayeRootCombatArithmetic.ValidateSource),
    (38,80,0,1,WeituoRootCombatArithmetic.ValidateSource),
    (39,70,0,1,WenshuRootCombatArithmetic.ValidateSource),
    (41,200,0,2,DaxumiRootCombatArithmetic.ValidateSource),
    (46,70,90,1,FuhuRootCombatArithmetic.ValidateSource)
};
foreach(var source in sources)
{
    source.Validate();
    var registry=SourceType1PrimaryParameters.Current;
    var parameters=registry.Require(source.Id,1);
    source.Validate();
    Check(ReferenceEquals(parameters,registry.Require(source.Id,1)),"same per-entry cache");
    Check(parameters.Coefficients==new FactorCoefficients(0,0,0,0,0,0,source.X,0,source.Z)&&parameters.Maximum==0&&
        parameters.PA==0&&parameters.PB==20&&parameters.PC==0&&parameters.PD==100&&parameters.PX==100,"all actual source parameter fields");
    var records=RuntimeSkillCostSource.ReadConfiguredLevel(source.Id,1).Where(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
    Check(records.Length==source.Count&&records[0].Index==1&&records[0].Value==$"damage_life,0,0,0,0,0,0,0,{source.X},0,{source.Z},0,20,0,100,100","actual complete damage category");
    if(source.Id==41)Check(records[1].Index==2&&records[1].Value=="damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100","41 companion retained as proof, not executed by loader");
    int probability=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,0,0,1));
    Check(probability==TrainingArithmetic.Probability(new(0,20,0,100,100,0,0,1)),"same old probability inputs");
    foreach(uint seed in new uint[]{0,1,42,123456789,uint.MaxValue})
    {
        Check(TrainingArithmetic.DrawProbability(seed,probability)==TrainingArithmetic.DrawProbability(seed,100),"same factor draw and next seed");
        foreach(int attack in new[]{0,1,17,33,100,9999,100000})
        foreach(int group in source.Id==41?new[]{0,2,17}:new[]{0})
        {
            var actual=ActiveSkillArithmetic.ResolveFactor(attack,1000,seed,parameters.Coefficients.X,4,3,10,groupPercent:group,sourceZ:parameters.Coefficients.Z,sampledWeapon:17);
            var legacy=ActiveSkillArithmetic.ResolveFactor(attack,1000,seed,source.X,4,3,10,groupPercent:group,sourceZ:source.Z,sampledWeapon:17);
            Check(actual==legacy,"complete Type1 trace, X truncation then Z, checked arithmetic and RNG unchanged");
        }
    }
    foreach(int attack in new[]{int.MinValue,int.MaxValue})
    {
        var actual=Failure(()=>ActiveSkillArithmetic.ResolveFactor(attack,1000,42,parameters.Coefficients.X,4,3,10,sourceZ:parameters.Coefficients.Z));
        var legacy=Failure(()=>ActiveSkillArithmetic.ResolveFactor(attack,1000,42,source.X,4,3,10,sourceZ:source.Z));
        Check(actual is OverflowException&&legacy?.GetType()==actual.GetType(),"checked overflow remains rejection");
    }
    Check(Failure(()=>registry.Require(source.Id,2)) is NotSupportedException,"level2 not admitted");
}
foreach(int unknown in new[]{0,37,42,179,180,999999})
    Check(Failure(()=>SourceType1PrimaryParameters.Current.Require(unknown,1)) is NotSupportedException,"unknown source/child/profile rejected");
Check(ReferenceEquals(JiayeRootCombatArithmetic.Parameters,SourceType1PrimaryParameters.Current.Require(36,1)),"legacy36 API delegates to common cache");
Console.WriteLine($"PASS {checks} six-source configured parameter checks; no world or game cast created.");
