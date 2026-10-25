using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTest;
int count=0;
void Check(bool value,string name){if(!value)throw new Exception(name);count++;Console.WriteLine(name+":ok");}
var oldType=typeof(BusinessStore).Assembly.GetType("Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules",true)!;
object Old(string? path){try{return oldType.GetMethod("Load",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,[path])!;}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
string Hash(object value)=>(string)value.GetType().GetProperty("Sha256",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(value)!;
string OldJson(object value)=>JsonSerializer.Serialize(value,oldType,BusinessStore.Json);
Exception? Error(Action action){try{action();return null;}catch(Exception e){return e;}}
Check(!BusinessStore.Json.PropertyNameCaseInsensitive&&BusinessStore.Json.UnmappedMemberHandling==System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow,"verified_existing_serializer_guards");
var defaults=CombatTestCombatRules.Load(null);var oldDefaults=Old(null);
Check(JsonSerializer.Serialize(defaults,BusinessStore.Json)==OldJson(oldDefaults)&&defaults.Sha256==Hash(oldDefaults),"default_json_hash_parity");
string temp=Path.GetTempFileName();
try
{
 foreach(string json in new[]{"{}","{\"Retaliation\":null,\"TargetRange\":null}","{\"HitPercent\":75,\"TargetRange\":{\"Minimum\":0.25,\"Maximum\":6},\"Retaliation\":{\"MinimumDamage\":4,\"LevelMultiplier\":3}}","{\"HitPercent\":75,\"Retaliation\":{\"MinimumDamage\":4},\"TargetRange\":{\"Minimum\":0.25}}","{\"\\u0048itPercent\":80}"})
 {
  File.WriteAllText(temp,json);var old=Old(temp);var actual=CombatTestCombatRules.Load(temp);
  Check(JsonSerializer.Serialize(actual,BusinessStore.Json)==OldJson(old)&&actual.Sha256==Hash(old),"valid_file_entire_json_hash_parity");
 }
 foreach(string json in new[]{"{\"HitPercent\":10,\"HitPercent\":90}","{\"Retaliation\":{\"MinimumDamage\":99,\"MinimumDamage\":1}}","{\"TargetRange\":{\"Maximum\":1,\"Maximum\":12}}","{\"TargetRange\":{\"Maximum\":1},\"TargetRange\":null}","{\"Retaliation\":{},\"Retaliation\":null}","{\"HitPercent\":90,\"HitPercent\":90}","{\"HitPercent\":10,\"\\u0048itPercent\":90}","{\"TargetRange\":{\"Maximum\":1,\"\\u004daximum\":12}}"})
 {
  File.WriteAllText(temp,json);Check(Error(()=>Old(temp)) is null,"old_duplicate_silent_acceptance_observed");
  var error=Error(()=>CombatTestCombatRules.Load(temp));Check(error is InvalidDataException&&error.Message=="combat_test_rules_duplicate_property","duplicate_file_rejected_before_overwrite");
 }
 foreach(string json in new[]{"{\"HitPercnet\":90}","{\"hitPercent\":90}","{\"HitPercent\":10,\"hitPercent\":90}","{\"Retaliation\":{\"MinimumDamge\":4}}","{\"TargetRange\":{\"Maximumm\":6}}","null","[]","{\"TargetRange\":{\"Maximum\":\"6\"}}","{\"TargetRange\":{\"Minimum\":0.6}}","{\"Retaliation\":{\"LevelMultiplier\":11}}","{\"HitPercent\":90,}","{/*comment*/\"HitPercent\":90}"})
 {
  File.WriteAllText(temp,json);var before=Error(()=>Old(temp));var after=Error(()=>CombatTestCombatRules.Load(temp));
  Check(before is not null&&after?.GetType()==before.GetType(),"existing_nonduplicate_error_type_preserved");
 }
 File.Delete(temp);var missing=Error(()=>CombatTestCombatRules.Load(temp));Check(missing is FileNotFoundException&&Error(()=>Old(temp)) is FileNotFoundException,"explicit_missing_file_still_fails");
 Check(Error(()=>CombatTestCombatRules.Load("")) is ArgumentException&&Error(()=>Old("")) is ArgumentException,"explicit_empty_path_still_fails");
}
finally{File.Delete(temp);}
Console.WriteLine($"PASS checks={count}; configuration-only; no save, actor, battle, RNG, Lua or GS executed");
