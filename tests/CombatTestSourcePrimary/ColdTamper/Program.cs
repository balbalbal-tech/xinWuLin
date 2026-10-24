using Jianxia2.BusinessHost;
QaEnvironment.Initialize(args[0],Path.Combine(args[0],"server-business/Online/CombatTestItems/Resources"));
using(var valid=QaEnvironment.OpenStore(args[2],true)){BusinessStore.Validate(valid.State);}
using(var legacy=QaEnvironment.OpenStore(args[3],true)){BusinessStore.Validate(legacy.State);}
Console.WriteLine("VALID_SOURCE_AND_LEGACY_CONTROLS_PASS");
foreach(var rules in new[]{Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules.Load(null) with{ManaCost=2},Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules.Load(null) with{StaminaCost=0},Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules.Load(null) with{CooldownMs=2000}})
{
 bool denied=false;try{using var wrong=QaEnvironment.OpenStore(args[2],true,rules);}catch(InvalidDataException e){denied=e.Message=="combat_test_source_rules_domain";}
 if(!denied)throw new Exception("startup source rules not rejected");
}
Console.WriteLine("STARTUP_RULE_DOMAIN_REJECT_PASS 3");

int checks=0;foreach(var path in Directory.GetDirectories(args[1]).Order()){
 bool rejected=false;try{using var store=QaEnvironment.OpenStore(path,true);BusinessStore.Validate(store.State);}
 catch(Exception e) when(e is InvalidDataException or System.Text.Json.JsonException or InvalidOperationException or NotSupportedException){rejected=true;Console.WriteLine(Path.GetFileName(path)+" REJECT "+e.GetType().Name+" "+e.Message);}
 if(!rejected)throw new Exception("TAMPER ACCEPTED "+path);checks++;
}Console.WriteLine("COLD_TAMPER_PASS "+checks);
