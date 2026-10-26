extern alias baseline;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using OldConsumer=baseline::Jianxia2.BusinessHost.ActiveSkills.RootWeaponCombatArithmetic;

int checks=0;
void Must(bool value,string name){if(!value)throw new Exception(name);checks++;}
void Reject<T>(Action action,string message) where T:Exception
{try{action();throw new Exception("accepted:"+message);}catch(T e){Must(e.Message==message,"error:"+message);}}
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
if(args.Length!=1)throw new ArgumentException("usage: <source-repository-root>");
string repository=Path.GetFullPath(args[0]);
string resources=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native","skillfunctions.lua"));
Must(helper.Length==7016&&Hash(helper)==RootWeaponSourceConfig.FunctionsHash,"original_helper_bytes");
byte[] table=File.ReadAllBytes(Path.Combine(repository,"server-business/Online/CombatSkills/Resources/native/skills.txt"));
Must(table.Length==470245&&Hash(table)=="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5","original_master_bytes");
var outputs=new List<object>();
foreach(int id in new[]{116,722})
{
 byte[] script=File.ReadAllBytes(Path.Combine(resources,"root-weapons",id+".lua"));
 Must(script.Length==(id==116?1502:1173)&&Hash(script)==(id==116?RootWeaponSourceConfig.StickHash:RootWeaponSourceConfig.SpearHash),"original_script_"+id);
 var row=SourceSkillConfiguration.Current.Require(id);
 Must(row.MaxLevel==7&&row.LevelScript==(id==116?"\\script\\skill\\丐帮污衣\\驱蛇棍法.lua":"\\script\\skill\\杨门枪骑\\杨家破风枪.lua"),"master_identity_"+id);
 var c=RootWeaponSourceConfig.ReadOriginalLiteral(id,1,helper,script);
 OldConsumer.ValidateConfiguration(c);checks++;
 RootWeaponCombatArithmetic.ValidateConfiguration(c);checks++;
 Must(c.ManaPointCost==3&&c.Records.Count==(id==116?7:4),"complete_L1_configuration_"+id);
 var damage=SourceDamageLifeParameters.Parse(c.Records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB"));
 Must(damage.Maximum==0&&damage.Coefficients.X==(id==116?80:30)&&damage.Coefficients.C==(id==116?55:0)&&damage.Coefficients.E==(id==116?45:0)&&damage.Coefficients.F==0&&damage.PA==0&&damage.PB==20&&damage.PC==0&&damage.PD==100&&damage.PX==100,"damage_and_helper_defaults_"+id);
 string serialized=JsonSerializer.Serialize(c);
 var mutated=c.Records.ToArray();mutated[^1]=mutated[^1] with{Value=mutated[^1].Value.Replace("20,0,100,100","21,0,100,100",StringComparison.Ordinal)};
 Reject<InvalidDataException>(()=>RootWeaponCombatArithmetic.ValidateConfiguration(c with{Records=mutated}),"root_weapon_exact_source_records");
 Reject<InvalidDataException>(()=>RootWeaponCombatArithmetic.ValidateConfiguration(c with{Level=2}),"root_weapon_configuration_domain");
 Reject<InvalidDataException>(()=>RootWeaponCombatArithmetic.ValidateConfiguration(c with{ManaPointCost=4}),"root_weapon_configuration_domain");
 var changed=(byte[])script.Clone();changed[^1]^=1;
 Reject<InvalidDataException>(()=>RootWeaponSourceConfig.ReadOriginalLiteral(id,1,helper,changed),"root_weapon_configuration_source_identity");
 var changedHelper=(byte[])helper.Clone();changedHelper[^1]^=1;
 Reject<InvalidDataException>(()=>RootWeaponSourceConfig.ReadOriginalLiteral(id,1,changedHelper,script),"root_weapon_configuration_source_identity");
 foreach(int level in new[]{0,8})Reject<NotSupportedException>(()=>RootWeaponSourceConfig.ReadOriginalLiteral(id,level,helper,script),"root_weapon_source_level_domain");
 // The production private Lazy must obtain its own pinned source, not the caller's records.
 var attributes=BladeRootCombatArithmetic.ProjectTestAttributes(1,0);
 foreach(int attack in new[]{0,1,99,100,1_000_000})foreach(int weapon in new[]{0,1,1_000_000})
 {
  int expected=checked(attack*(id==116?80:30)/100+(id==116?9:0));
  Must(RootWeaponCombatArithmetic.EvaluateRaw(id,attack,weapon,attributes)==expected,"pure_factor_prior_formula_"+id);
 }
 foreach(int attack in new[]{-1,1_000_001})Reject<NotSupportedException>(()=>RootWeaponCombatArithmetic.EvaluateRaw(id,attack,0,attributes),"root_weapon_factor_finite_domain");
 foreach(int weapon in new[]{-1,1_000_001})Reject<NotSupportedException>(()=>RootWeaponCombatArithmetic.EvaluateRaw(id,0,weapon,attributes),"root_weapon_factor_finite_domain");
 Must(JsonSerializer.Serialize(c)==serialized,"input_snapshot_unchanged_"+id);
 outputs.Add(new{sourceSkillId=id,level=1,configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(c)),configuration=c,masterLine=row.SourceLine,masterRowSha256=row.RawRowSha256});
}
RootWeaponCombatArithmetic.ValidateSource();checks++;
Reject<NotSupportedException>(()=>RootWeaponSourceConfig.ReadOriginalLiteral(35,1,helper,File.ReadAllBytes(Path.Combine(resources,"root-weapons/116.lua"))),"root_weapon_source_not_deployed");
Console.WriteLine(JsonSerializer.Serialize(new{status="ROOT_WEAPON_STATIC_SOURCE_PASS",checks,configurations=outputs,legacyReadInvoked=false,resolveRngCastTickReplayLuaGsExecuted=false,scope="original bytes, complete L1 configurations, old pure validator, pure factor only"}));
