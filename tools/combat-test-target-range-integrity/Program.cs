using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;

int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine(label+":ok");}
T Property<T>(object obj,string name)=>(T)obj.GetType().GetProperty(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(obj)!;
var oldType=typeof(BusinessStore).Assembly.GetType("Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules",true)!;
var old=oldType.GetMethod("Load",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,[null])!;
var rules=CombatTestCombatRules.Load(null);
Check(JsonSerializer.Serialize(old,oldType,BusinessStore.Json)==JsonSerializer.Serialize(rules,BusinessStore.Json),"legacy_default_complete_json_byte_parity");
Check(Property<string>(old,"Sha256")==rules.Sha256,"legacy_default_rule_hash_parity");
var prior=rules with{SourceRangeScale=.02,Retaliation=new(){MinimumDamage=4,LevelMultiplier=3}};
string priorJson=JsonSerializer.Serialize(prior,BusinessStore.Json);var oldPrior=JsonSerializer.Deserialize(priorJson,oldType,BusinessStore.Json)!;
Check(JsonSerializer.Serialize(oldPrior,oldType,BusinessStore.Json)==priorJson&&Property<string>(oldPrior,"Sha256")==prior.Sha256,"existing_retaliation_and_scale_json_hash_parity");
int[] sourceInputs=[int.MinValue,-1,0,1,49,50,51,1199,1200,1201,int.MaxValue];
foreach(double scale in new[]{.001,.01,.1})
{
 var legacy=rules with{SourceRangeScale=scale};legacy.Validate();
 Check(sourceInputs.All(x=>BitConverter.DoubleToInt64Bits(legacy.TargetRangeLimit(x))==BitConverter.DoubleToInt64Bits(Math.Clamp(x*scale,.5,12))),"default_double_bits_and_multiply_order");
}
var tuned=prior with{TargetRange=new(){Minimum=.25,Maximum=6}};tuned.Validate();
Check(tuned.TargetRangeLimit(1)==.25&&tuned.TargetRangeLimit(100)==2&&tuned.TargetRangeLimit(10000)==6,"configured_floor_middle_ceiling");
Check(tuned.Sha256!=prior.Sha256,"tuning_enters_existing_rules_hash");
string json=JsonSerializer.Serialize(tuned,BusinessStore.Json);var roundtrip=JsonSerializer.Deserialize<CombatTestCombatRules>(json,BusinessStore.Json)!;roundtrip.Validate();
Check(roundtrip.TargetRange==tuned.TargetRange&&roundtrip.Retaliation==tuned.Retaliation&&roundtrip.Sha256==tuned.Sha256,"roundtrip_preserves_both_policies_and_hash");
Check((tuned with{HitPercent=80}).TargetRange==tuned.TargetRange,"record_copy_preserves_policy");
var missing=JsonSerializer.Deserialize<CombatTestCombatRules>(priorJson,BusinessStore.Json)!;missing.Validate();Check(missing.TargetRange is null&&missing.Sha256==prior.Sha256,"old_json_missing_new_field");
foreach(var policy in new[]{new CombatTestTargetRangeRules{Minimum=.1,Maximum=.1},new(){Minimum=.1,Maximum=12},new(){Minimum=.5,Maximum=.5},new(){Minimum=.25,Maximum=6}})
{
 var narrowed=rules with{TargetRange=policy};narrowed.Validate();
 Check(sourceInputs.All(x=>narrowed.TargetRangeLimit(x)<=rules.TargetRangeLimit(x)),"bounded_policy_never_widens_old_range");
}
foreach(var policy in new[]{new CombatTestTargetRangeRules{Minimum=.09},new(){Minimum=.51},new(){Maximum=12.01},new(){Minimum=.5,Maximum=.49},new(){Minimum=double.NaN},new(){Maximum=double.PositiveInfinity},new(){Minimum=double.NegativeInfinity}})
{
 bool reject=false;try{(rules with{TargetRange=policy}).Validate();}catch(InvalidDataException e){reject=e.Message=="combat_test_target_range_rules_domain";}Check(reject,"invalid_bound_rejected");
}
foreach(var bad in new[]{"{\"TargetRange\":{\"Unknown\":1}}","{\"TargetRange\":{\"Minimum\":null}}","{\"TargetRange\":{\"Maximum\":\"6\"}}"})
{
 bool reject=false;try{JsonSerializer.Deserialize<CombatTestCombatRules>(bad,BusinessStore.Json);}catch(JsonException){reject=true;}Check(reject,"malformed_nested_policy_rejected");
}
// This observes only the existing comparison operators, not world/cast execution.
double limit=tuned.TargetRangeLimit(10000);
double boundary=6;
Check(!(boundary>limit)&&boundary<=limit&&Math.BitIncrement(limit)>limit&&!(Math.BitIncrement(limit)<=limit),"unchanged_closed_boundary_live_replay_operators");
string temp=Path.GetTempFileName();
try
{
 File.WriteAllText(temp,json);var loaded=CombatTestCombatRules.Load(temp);
 Check(loaded.TargetRange==tuned.TargetRange&&loaded.Sha256==tuned.Sha256,"existing_file_load_consumes_target_range");
 File.WriteAllText(temp,"{\"TargetRange\":{\"Minimum\":0.6}}");bool reject=false;
 try{CombatTestCombatRules.Load(temp);}catch(InvalidDataException e){reject=e.Message=="combat_test_target_range_rules_domain";}Check(reject,"existing_file_load_rejects_widening");
}
finally{File.Delete(temp);}
Console.WriteLine($"PASS checks={checks}; configuration and pure clamp arithmetic only; no combat, RNG, navigation, Lua or GS executed");
