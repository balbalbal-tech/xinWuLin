using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;

// Source parameter reads and pure scalar arithmetic only; no cast, RNG or Host startup.
var configuration=SourceType1PrimaryParameters.Current;
var companion=configuration.RequireDefenseCompanion(41,1);
Check(companion==new SourceType1PrimaryParameters.DefenseCompanionParameters(2,0,0,0,100,100),"source41_companion");
Check(ReferenceEquals(companion,configuration.RequireDefenseCompanion(41,1)),"same_lazy_source_snapshot");
int probability=TrainingArithmetic.Probability(new(companion.PA,companion.PB,companion.PC,companion.PD,companion.PX,0,0,1));
Check(probability==100,"unchanged_companion_probability");
int rejected=0;
foreach(int source in new[]{35,36,38,39,46})
{
    _=configuration.Require(source,1); bool failed=false;
    try{_=configuration.RequireDefenseCompanion(source,1);}catch(NotSupportedException){failed=true;}
    Check(failed,"no_new_companion_admission");rejected++;
}
const string vector="damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100";
foreach(var record in new[]{new TumoSourceRecord("SKILL_MAGIC_STATE_ATTRIB",2,vector),new TumoSourceRecord("SKILL_MAGIC_DAMAGE_ATTRIB",1,vector),new TumoSourceRecord("SKILL_MAGIC_DAMAGE_ATTRIB",2,vector.Replace(",2,",",3,")),new TumoSourceRecord("SKILL_MAGIC_DAMAGE_ATTRIB",2,vector+",0"),new TumoSourceRecord("SKILL_MAGIC_DAMAGE_ATTRIB",2,vector.Replace("100,100","100,99"))})
{
    bool failed=false;try{_=SourceType1PrimaryParameters.CompileDefenseCompanion(record);}catch(InvalidDataException){failed=true;}
    Check(failed,"exact_companion_witness");rejected++;
}
int comparisons=0;
foreach(int external in new[]{-1000,-1,0,1,3,100,1000})foreach(int internalPercent in new[]{-1000,-1,0,1,3,100,1000})
{
    Check(DaxumiSource.AddEnemyDefensePercent(0,companion.Z,external,internalPercent)==DaxumiSource.AddEnemyDefensePercent(0,2,external,internalPercent),"scalar_equivalence");comparisons++;
}
Console.WriteLine(JsonSerializer.Serialize(new {status="TYPE1_DEFENSE_SOURCE_PARAMETER_INTEGRITY_PASS",sourceSkillId=41,level=1,companion,probability,scalarComparisons=comparisons,rejectedCases=rejected,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false}));
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
