using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
int checks=0;void Must(bool v,string name){if(!v)throw new Exception(name);checks++;}
void Reject(Action a,string error){try{a();throw new Exception("accepted:"+error);}catch(Exception e){if(e is TargetInvocationException {InnerException:{} inner})e=inner;Must(e.Message==error,"error:"+error);}}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");byte[] h=File.ReadAllBytes(Path.Combine(root,"native/skillfunctions.lua"));
string cost=Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath);Directory.CreateDirectory(Path.GetDirectoryName(cost)!);File.WriteAllText(cost,"invalid NEW cost profile");
var outputs=new List<object>();
foreach(var(id,folder,mp,x) in new[]{(107,"bawang",4,180),(110,"liuhe",5,200)})
{
 var script=File.ReadAllBytes(Path.Combine(root,folder,id+".lua"));
 object value=id==107?BawangSourceConfig.ReadOriginalLiteral(id,1,h,script):LiuheSourceConfig.ReadOriginalLiteral(id,1,h,script);
 var c=id==107?(TumoSourceConfiguration)value:((LiuheL1Parameters)value).Configuration;
 TumoSourceRecord[] expected=[new("SKILL_LEVEL_BASE_ATTRIB",1,"skill_sub_skill1_probability,0"),new("SKILL_LEVEL_BASE_ATTRIB",2,"skill_sub_skill1_factor,0"),new("SKILL_LEVEL_BASE_ATTRIB",3,"skill_effect_persist_time,1"),new("SKILL_LEVEL_COST_ATTRIB",1,$"cost_mana_point,{mp}"),new("SKILL_MAGIC_DAMAGE_ATTRIB",1,$"damage_life,0,0,0,0,0,0,0,{x},0,0,0,20,0,100,100"),new("SKILL_MAGIC_STATE_ATTRIB",1,"state_vertigo,0,0,0,0,0,0,0,0,0,0,0,0,0,100,15")];
 Must(c.SkillId==id&&c.Level==1&&c.ManaPointCost==mp&&c.Records.SequenceEqual(expected),"complete_six_old_records_"+id);
 var row=SourceSkillConfiguration.Current.Require(id);Must(row.MaxLevel==(id==107?5:6),"original_master_max_"+id);
 var damage=SourceDamageLifeParameters.Parse(c.Records[4]);Must(damage.Maximum==0&&damage.Coefficients==new FactorCoefficients(0,0,0,0,0,0,x,0,0)&&damage.PA==0&&damage.PB==20&&damage.PC==0&&damage.PD==100&&damage.PX==100,"typed_damage_"+id);
 if(id==107)Must(BawangSource.Parameters==damage,"owned_bawang_damage");
 else {var p=LiuheSource.Parameters;Must(p.Damage==damage.Coefficients&&p.CapM==0&&p.PA==0&&p.PB==20&&p.PC==0&&p.PD==100&&p.PX==100,"owned_liuhe_typed");Must(JsonSerializer.Serialize(p.Configuration)==JsonSerializer.Serialize(c),"owned_liuhe_configuration");}
 foreach(int attack in new[]{0,1,99,100,1_000_000})Must(TrainingArithmetic.Factor(new(default,damage.Coefficients,attack,0,1))==checked(attack*x/100),"pure_old_factor_"+id);
 var type=id==107?typeof(BawangSourceConfig):typeof(LiuheSourceConfig);var compile=type.GetMethod("Compile",BindingFlags.NonPublic|BindingFlags.Static)!;
 string exact=id==107?"bawang_exact_L1_source_records":"liuhe_exact_L1_records";
 for(int i=0;i<6;i++)
 {
  var list=expected.ToList();list.RemoveAt(i);string error=id==107&&i==3?"bawang_exact_MP4":exact;
  Reject(()=>compile.Invoke(null,[id,1,list]),error);
 }
 var altered=expected.ToList();altered[4]=altered[4] with{Value=altered[4].Value.Replace($",{x},0,0,",$",{x+1},0,0,",StringComparison.Ordinal)};Reject(()=>compile.Invoke(null,[id,1,altered]),exact);
 var changed=(byte[])script.Clone();changed[^1]^=1;var helper=(byte[])h.Clone();helper[^1]^=1;
 if(id==107)
 {
  Reject(()=>BawangSourceConfig.ReadOriginalLiteral(0,2,[],[]),"bawang_source_L1_only");
  Reject(()=>BawangSourceConfig.ReadOriginalLiteral(0,1,[],[]),"bawang_only_source107");
  Reject(()=>BawangSourceConfig.ReadOriginalLiteral(id,1,h,changed),"bawang_configuration_source_identity");
  Reject(()=>BawangSourceConfig.ReadOriginalLiteral(id,1,helper,script),"bawang_configuration_source_identity");
 }
 else
 {
  Reject(()=>LiuheSourceConfig.ReadOriginalLiteral(0,2,[],[]),"liuhe_source110_only");
  Reject(()=>LiuheSourceConfig.ReadOriginalLiteral(id,2,[],[]),"liuhe_source_L1_only");
  Reject(()=>LiuheSourceConfig.ReadOriginalLiteral(id,1,h,changed),"liuhe_configuration_source_identity");
  Reject(()=>LiuheSourceConfig.ReadOriginalLiteral(id,1,helper,script),"liuhe_configuration_source_identity");
 }
 outputs.Add(new{sourceSkillId=id,level=1,configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(c)),configuration=c,typedSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(value,value.GetType())),typed=value,masterLine=row.SourceLine,masterRowSha256=row.RawRowSha256});
}
Must(File.ReadAllText(cost)=="invalid NEW cost profile","cost_profile_not_consumed");
Console.WriteLine(JsonSerializer.Serialize(new{status="BEGGAR_STATIC_SOURCE_PASS",checks,configurations=outputs,legacyReadInvoked=false,privateVmInvoked=false,resolveRngCastTickReplayLuaGsExecuted=false,vertigoOrChildExecutionAdded=false}));
