using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
string root=Path.GetFullPath(args[0]);int count=0;
using var golden=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/VerifySkillCostDomains/catalog-through45-golden.json")));
foreach(var row in golden.RootElement.EnumerateObject())
{
 string[] key=row.Name.Split('.');object? actual;
 if(key[0]=="Policy")actual=typeof(MobileBladeRootCombatPolicy).GetField(key[1],BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(null);
 else {var type=key[0]==nameof(BladeRootCombatDefinitions)?typeof(BladeRootCombatDefinitions):typeof(BladeRootEnduranceDefinitions);actual=type.GetProperty(key[1],BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!.GetValue(null);}
 if(JsonSerializer.Serialize(actual)!=JsonSerializer.Serialize(row.Value))throw new Exception("historical_golden_changed:"+row.Name);count++;
}
BladeRootCombatDefinitions.ValidateOriginalSources(Path.Combine(root,"server-business/Online/CombatSkills/Resources"));
using var export=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"config/ordinary-mp-domains.generated.json")));
foreach(bool endurance in new[]{false,true})
{
 var before=endurance?BladeRootEnduranceDefinitions.Catalog45All:BladeRootCombatDefinitions.Catalog45All;
 var current=endurance?BladeRootEnduranceDefinitions.All:BladeRootCombatDefinitions.All;
 if(!MobileSkillCostDomains.MatchesCatalogVersion(46,current))throw new Exception("current_catalog");
 foreach(var d in current)
 {
  var old=before.Single(x=>x.SourceSkillId==d.SourceSkillId);
  if(!MobileSkillCostDomains.IsConfigured(d.DefinitionId)){if(d!=old)throw new Exception("non_cost_or_other_24_changed");count++;continue;}
  var raw=export.RootElement.GetProperty("rows").EnumerateArray().Single(r=>r.GetProperty("sourceSkillId").GetInt32()==d.SourceSkillId);
  if(d.ManaCost!=raw.GetProperty("manaCost").GetInt32())throw new Exception("production_export_consumer_cost");
  _=ConfiguredSkillManaDebit.RequireDomain(MobileSkillCostDomains.DomainFor(d.DefinitionId)!,MobileSkillCostDomains.SourceDigest,d.SourceSkillId,d.DisplaySkillId,d.Level,d.ManaCost);
  if(!MobileSkillCostDomains.MatchesWrappedDefinition(d,old)||!MobileSkillCostDomains.MatchesDefinition(d))throw new Exception("execution_wrapper");count++;
 }
}
using(var arithmetic=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"tests/VerifySkillCostDomains/arithmetic-through261-golden.json"))))
foreach(var row in arithmetic.RootElement.EnumerateObject())
{
 var key=row.Name.Split('.');var type=typeof(BladeRootCombatDefinitions).Assembly.GetType("Jianxia2.BusinessHost.ActiveSkills."+key[0],true)!;
 if((string?)type.GetField(key[1],BindingFlags.Static|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(null)!=row.Value.GetString())throw new Exception("arithmetic_golden_changed:"+row.Name);count++;
}
var worlds=new[]{(48,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.Hash),(49,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.FieldHash),(50,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.EnduranceHash),(51,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.V2Hash),(52,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.V2FieldHash),(53,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.V2EnduranceHash),(54,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.RegisteredCostHash),(55,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.RegisteredCostFieldHash),(56,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.RegisteredCostEnduranceHash)};
foreach(var (version,policy,hash) in worlds)
{
 var witness=new LiuheAttributeWitness(1,LiuheRootCombatArithmetic.ProducerId,LiuheRootCombatArithmetic.ProducerHash,version,policy,hash,1,1,1,0,1,1,1,10,10,10,10,10);
 _=LiuheRootCombatArithmetic.RequireAttributes(witness);count++;
 foreach(var bad in new[]{witness with{WorldHash=new string('0',64)},witness with{WorldPolicy="unknown"},witness with{WorldVersion=57}})
 {
  bool denied=false;try{_=LiuheRootCombatArithmetic.RequireAttributes(bad);}catch(InvalidDataException){denied=true;}
  if(!denied)throw new Exception("liuhe_world_pin_loosened");count++;
 }
}
Console.WriteLine("PASS historical93, original arithmetic, pinned worlds and production generated consumers "+count);
