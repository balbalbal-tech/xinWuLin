using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;

int checks=0;void Must(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject<T>(Action action,string message) where T:Exception
{try{action();throw new Exception("accepted:"+message);}catch(T e){Must(e.Message==message,"error:"+message);}}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string Json(object value)=>JsonSerializer.Serialize(value,value.GetType());
string resources=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native","skillfunctions.lua"));
Must(helper.Length==7016&&Hash(helper)==RootWeaponSourceConfig.FunctionsHash,"helper_original_identity");
// Isolated deliberately invalid NEW cost files must not become original damage authority.
string cost=Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath);Directory.CreateDirectory(Path.GetDirectoryName(cost)!);File.WriteAllText(cost,"not valid NEW cost configuration");
string aliases=Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources");Directory.CreateDirectory(aliases);File.WriteAllText(Path.Combine(aliases,"51.lua"),"not original damage source");
var outputs=new List<object>();
foreach(var (id,folder) in new[]{(2374,"meihua"),(51,"indra"),(42,"wuying"),(188,"wuying"),(189,"wuying")})
{
 byte[] script=File.ReadAllBytes(Path.Combine(resources,folder,id+".lua"));
 var row=SourceSkillConfiguration.Current.Require(id);int maximum=row.MaxLevel??throw new Exception("missing source max");
 var raw=SourceSkillLiteralReader.ReadLevel(helper,script,1,maximum);
 var records=raw.Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
 object actual=id==2374?MeihuaSource.ReadParameters(helper,script):id==51?IndraRootCombatArithmetic.ReadParameters(helper,script):WuyingThreeImpactSource.ReadDamageParameters(id,helper,script);
 object compiled=id==2374?SourceDamageMonsterParameters.CompileSingle(records):SourceSingleXzDamageParameters.Compile(raw);
 Must(Json(actual)==Json(compiled),"unchanged_typed_compiler_"+id);
 string vector=records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB").Value;
 string expected=id==2374?MeihuaSource.DamageVector:id==51?IndraRootCombatArithmetic.DamageVector:$"damage_life,0,0,0,0,0,0,0,{(id==189?85:30)},0,0,0,20,0,100,100";
 Must(vector==expected,"full_original_damage_vector_"+id);
 FactorCoefficients coefficients=actual is SourceDamageMonsterParameters monster?monster.Coefficients:((SourceDamageLifeParameters)actual).Coefficients;
 foreach(int attack in new[]{0,1,99,100,1_000_000})
 {
  int value=TrainingArithmetic.Factor(new(new(10,10,10,10,10),coefficients,attack,999,1));
  int expectedValue=id==2374?100:checked(attack*(id==51?180:id==189?85:30)/100+(id==51?100:0));
  Must(value==expectedValue,"existing_pure_factor_formula_"+id);
 }
 var badScript=(byte[])script.Clone();badScript[^1]^=1;
 var badHelper=(byte[])helper.Clone();badHelper[^1]^=1;
 if(id==2374)
 {
  Reject<InvalidDataException>(()=>MeihuaSource.ReadParameters(helper,badScript),"meihua_source2374_hash");
  Reject<InvalidDataException>(()=>MeihuaSource.ReadParameters(badHelper,script),"meihua_source_functions_hash");
  Must(Json(MeihuaSource.Parameters)==Json(actual),"owned_meihua_cache");
 }
 else if(id==51)
 {
  Reject<InvalidDataException>(()=>IndraRootCombatArithmetic.ReadParameters(helper,badScript),"indra_original51_source_hash");
  Reject<InvalidDataException>(()=>IndraRootCombatArithmetic.ReadParameters(badHelper,script),"indra_original_helper_hash");
  Must(Json(IndraRootCombatArithmetic.Parameters)==Json(actual),"owned_indra_cache");
 }
 else
 {
  Reject<InvalidDataException>(()=>WuyingThreeImpactSource.ReadDamageParameters(id,helper,badScript),"wuying_damage_source_identity");
  Reject<InvalidDataException>(()=>WuyingThreeImpactSource.ReadDamageParameters(id,badHelper,script),"wuying_damage_source_identity");
  Must(Json(WuyingThreeImpactSource.DamageParameters(id))==Json(actual),"owned_wuying_cache_"+id);
 }
 Must(Json(actual)==Json(compiled),"caller_bytes_do_not_change_parameters_"+id);
 outputs.Add(new{sourceSkillId=id,level=1,sourceBytes=script.Length,sourceSha256=Hash(script),configurationRecordsSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(records)),records,parameterSha256=Hash(System.Text.Encoding.UTF8.GetBytes(Json(actual))),parameters=actual,masterLine=row.SourceLine,masterRowSha256=row.RawRowSha256});
}
foreach(int id in new[]{0,190,191,2377})
{
 Reject<NotSupportedException>(()=>WuyingThreeImpactSource.ReadDamageParameters(id,null!,null!),"wuying_damage_source_not_admitted");
 Reject<NotSupportedException>(()=>WuyingThreeImpactSource.DamageParameters(id),"wuying_damage_source_not_admitted");
}
MeihuaSource.ValidateSource();checks++;WuyingThreeImpactSource.ValidateOriginalSources(resources);checks++;
Must(File.ReadAllText(cost)=="not valid NEW cost configuration","NEW_cost_profile_not_rewritten_or_consumed");
Console.WriteLine(JsonSerializer.Serialize(new{status="PINNED_DAMAGE_STATIC_PASS",checks,configurations=outputs,legacyVmReadingApisInvoked=false,resolveRngCastTickReplayLuaGsExecuted=false,newCostProfileIntentionallyInvalid=true,sourceOnlyFamilySealsDoNotAdmit1901912377=true}));
