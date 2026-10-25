using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;

int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine(label+":ok");}
T Property<T>(object obj,string name)=>(T)obj.GetType().GetProperty(name,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(obj)!;
var host=typeof(BusinessStore).Assembly;
var oldType=host.GetType("Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules",true)!;
var old=oldType.GetMethod("Load",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,[null])!;
var rules=CombatTestCombatRules.Load(null);
Check(JsonSerializer.Serialize(old,oldType,BusinessStore.Json)==JsonSerializer.Serialize(rules,BusinessStore.Json),"legacy_default_complete_json_byte_parity");
Check(Property<string>(old,"Sha256")==rules.Sha256,"legacy_default_rule_hash_parity");
var customLegacy=new CombatTestCombatRules{HitPercent=75,LevelDamage=4,MonsterRetaliates=false};
string oldCustomJson=JsonSerializer.Serialize(customLegacy,BusinessStore.Json);
var oldCustom=JsonSerializer.Deserialize(oldCustomJson,oldType,BusinessStore.Json)!;
Check(JsonSerializer.Serialize(oldCustom,oldType,BusinessStore.Json)==oldCustomJson&&Property<string>(oldCustom,"Sha256")==customLegacy.Sha256,"legacy_nondefault_unrelated_rules_byte_parity");
var roundtrip=JsonSerializer.Deserialize<CombatTestCombatRules>(oldCustomJson,BusinessStore.Json)!;roundtrip.Validate();
Check(roundtrip.Retaliation is null&&roundtrip.Sha256==customLegacy.Sha256,"old_configuration_missing_field_roundtrip");
static int Legacy(int hp,int lo,int hi,int level,int defense)=>Math.Min(hp,Math.Max(1,checked((lo+hi)/2+level-defense)));
(int Hp,int Lo,int Hi,int Level,int Defense)[] vectors=[(100,0,0,1,0),(100,1,2,1,0),(1,100,200,20,0),(100,0,0,200,1000000),(100,1000000,1000000,200,0),(0,0,1,1,0),(100,7,8,2,3),(100,0,0,1,int.MaxValue)];
foreach(var v in vectors)Check(rules.RetaliationDamage(v.Hp,v.Lo,v.Hi,v.Level,v.Defense)==Legacy(v.Hp,v.Lo,v.Hi,v.Level,v.Defense),"legacy_arithmetic_boundary");
var tuned=rules with{Retaliation=new(){MinimumDamage=4,LevelMultiplier=3}};tuned.Validate();
Check(tuned.RetaliationDamage(100,7,8,2,3)==10&&tuned.RetaliationDamage(100,0,0,1,999)==4&&tuned.RetaliationDamage(2,100,100,200,0)==2,"tuned_proxy_floor_level_and_hp_cap");
Check(tuned.Sha256!=rules.Sha256,"nondefault_enters_existing_epoch_rules_hash");
string json=JsonSerializer.Serialize(tuned,BusinessStore.Json);
var loaded=JsonSerializer.Deserialize<CombatTestCombatRules>(json,BusinessStore.Json)!;loaded.Validate();
Check(loaded.Retaliation==tuned.Retaliation&&loaded.Sha256==tuned.Sha256,"nondefault_serialization_and_clone_preserved");
var cloned=tuned with{HitPercent=80};Check(cloned.Retaliation==tuned.Retaliation,"record_copy_retains_policy");
var zero=rules with{Retaliation=new(){MinimumDamage=1,LevelMultiplier=0}};zero.Validate();Check(zero.RetaliationDamage(100,7,8,200,0)==7,"zero_level_multiplier");
var max=rules with{Retaliation=new(){MinimumDamage=100,LevelMultiplier=10}};max.Validate();Check(max.RetaliationDamage(10000000,1000000,1000000,200,0)==1002000,"maximum_admitted_source_inputs_safe");
foreach(var policy in new[]{new CombatTestRetaliationRules{MinimumDamage=0},new(){MinimumDamage=101},new(){LevelMultiplier=-1},new(){LevelMultiplier=11}})
{
 bool rejected=false;try{(rules with{Retaliation=policy}).Validate();}catch(InvalidDataException e){rejected=e.Message=="combat_test_retaliation_rules_domain";}
 Check(rejected,"invalid_tuning_domain_rejected");
}
foreach(var bad in new[]{"{\"Retaliation\":{\"Unexpected\":1}}","{\"Retaliation\":{\"MinimumDamage\":null}}","{\"Retaliation\":{\"LevelMultiplier\":1.5}}"})
{
 bool rejected=false;try{JsonSerializer.Deserialize<CombatTestCombatRules>(bad,BusinessStore.Json);}catch(JsonException){rejected=true;}Check(rejected,"malformed_nested_policy_rejected");
}
bool overflow=false;try{_=tuned.RetaliationDamage(100,0,0,int.MaxValue,0);}catch(OverflowException){overflow=true;}Check(overflow,"nondefault_int32_overflow_rejected");
bool oldOverflow=false,newOverflow=false;try{_=Legacy(100,int.MaxValue,1,1,0);}catch(OverflowException){oldOverflow=true;}try{_=rules.RetaliationDamage(100,int.MaxValue,1,1,0);}catch(OverflowException){newOverflow=true;}Check(oldOverflow&&newOverflow,"legacy_checked_sum_overflow_preserved");
string temp=Path.GetTempFileName();
try
{
    File.WriteAllText(temp,json);
    var viaFile=CombatTestCombatRules.Load(temp);
    Check(viaFile.Retaliation==tuned.Retaliation&&viaFile.Sha256==tuned.Sha256,"existing_rules_path_load_consumes_tuning");
    File.WriteAllText(temp,"{\"Retaliation\":{\"LevelMultiplier\":11}}");
    bool badFile=false;try{CombatTestCombatRules.Load(temp);}catch(InvalidDataException e){badFile=e.Message=="combat_test_retaliation_rules_domain";}
    Check(badFile,"existing_rules_path_validates_tuning");
}
finally{File.Delete(temp);}
Console.WriteLine($"PASS checks={checks}; pure NEW policy/configuration/arithmetic only; no combat service, RNG, Lua or GS invoked");
