extern alias baseline;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
using OldQiongtu=baseline::Jianxia2.BusinessHost.ActiveSkills.QiongtuRootCombatArithmetic;
using OldGunsao=baseline::Jianxia2.BusinessHost.ActiveSkills.GunsaoRootCombatArithmetic;

int checks=0;void Must(bool v,string name){if(!v)throw new Exception(name);checks++;}
void Reject(Action a,string error){try{a();throw new Exception("accepted:"+error);}catch(Exception e){if(e is TargetInvocationException {InnerException:{} inner})e=inner;Must(e.Message==error,"error:"+error);}}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");byte[] helper=File.ReadAllBytes(Path.Combine(root,"native/skillfunctions.lua"));
string cost=Path.Combine(AppContext.BaseDirectory,MobileSkillRuntimeConfiguration.RelativePath);Directory.CreateDirectory(Path.GetDirectoryName(cost)!);File.WriteAllText(cost,"invalid NEW cost profile");
var outputs=new List<object>();
foreach(var(id,folder,factor) in new[]{(2336,"qiongtu",432),(2337,"gunsao",162)})
{
 var script=File.ReadAllBytes(Path.Combine(root,folder,id+".lua"));
 var c=id==2336?QiongtuSourceConfig.ReadOriginalLiteral(id,1,helper,script):GunsaoSourceConfig.ReadOriginalLiteral(id,1,helper,script);
 if(id==2336){OldQiongtu.ValidateConfiguration(c);QiongtuRootCombatArithmetic.ValidateConfiguration(c);}else{OldGunsao.ValidateConfiguration(c);GunsaoRootCombatArithmetic.ValidateConfiguration(c);}checks+=2;
 Must(c.Records.Count==5&&c.SkillId==id&&c.Level==1&&c.ManaPointCost==1,"complete_five_records_"+id);
 string expected=$"damage_life_monster,{factor},{factor},{factor},{factor},{factor},0,0,0,0,0,0,20,0,100,100";
 Must(c.Records[4].Value==expected,"full_original_vector_"+id);
 var typed=SourceDamageMonsterParameters.Parse(c);Must(typed.Coefficients==new FactorCoefficients(factor,factor,factor,factor,factor,0,0,0,0)&&typed.PA==0&&typed.PB==20&&typed.PC==0&&typed.PD==100&&typed.PX==100,"typed_old_shape_"+id);
 foreach(int stat in new[]{0,1,10,100,10050})Must(TrainingArithmetic.Factor(new(new(stat,stat,stat,stat,stat),typed.Coefficients,0,0,1))==checked(5*(factor*stat/100)),"pure_old_factor_"+id);
 string error=id==2336?"qiongtu_exact_original_source_configuration":"gunsao_exact_original_source_configuration";
 for(int i=0;i<5;i++)
 {
  var records=c.Records.ToList();records.RemoveAt(i);var bad=c with{Records=records};
  if(id==2336)Reject(()=>QiongtuRootCombatArithmetic.ValidateConfiguration(bad),error);else Reject(()=>GunsaoRootCombatArithmetic.ValidateConfiguration(bad),error);
 }
 var altered=c.Records.ToArray();altered[4]=altered[4] with{Value=altered[4].Value.Replace(",20,0,100,100",",21,0,100,100",StringComparison.Ordinal)};
 if(id==2336)Reject(()=>QiongtuRootCombatArithmetic.ValidateConfiguration(c with{Records=altered}),error);else Reject(()=>GunsaoRootCombatArithmetic.ValidateConfiguration(c with{Records=altered}),error);
 var badScript=(byte[])script.Clone();badScript[^1]^=1;var badHelper=(byte[])helper.Clone();badHelper[^1]^=1;
 if(id==2336)
 {
  Reject(()=>QiongtuSourceConfig.ReadOriginalLiteral(0,2,[],[]),"qiongtu_source_L1_only");Reject(()=>QiongtuSourceConfig.ReadOriginalLiteral(0,1,[],[]),"qiongtu_only_source2336");
  Reject(()=>QiongtuSourceConfig.ReadOriginalLiteral(id,1,helper,badScript),"qiongtu_configuration_source_identity");Reject(()=>QiongtuSourceConfig.ReadOriginalLiteral(id,1,badHelper,script),"qiongtu_configuration_source_identity");
  QiongtuRootCombatArithmetic.ValidateSource();checks++;
 }
 else
 {
  Reject(()=>GunsaoSourceConfig.ReadOriginalLiteral(0,1,[],[]),"gunsao_source_L1_only");Reject(()=>GunsaoSourceConfig.ReadOriginalLiteral(id,2,[],[]),"gunsao_source_L1_only");
  Reject(()=>GunsaoSourceConfig.ReadOriginalLiteral(id,1,helper,badScript),"gunsao_original_source_identity");Reject(()=>GunsaoSourceConfig.ReadOriginalLiteral(id,1,badHelper,script),"gunsao_original_source_identity");
  GunsaoRootCombatArithmetic.ValidateSource();checks++;
 }
 // Read only the existing private typed cache; never invoke the resolver.
 var owner=id==2336?typeof(QiongtuRootCombatArithmetic):typeof(GunsaoRootCombatArithmetic);
 var lazy=(Lazy<SourceDamageMonsterParameters>)owner.GetField("Parameters",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
 Must(lazy.Value==typed,"private_typed_cache_"+id);
 var row=SourceSkillConfiguration.Current.Require(id);Must(row.MaxLevel==1,"original_master_max_"+id);
 outputs.Add(new{sourceSkillId=id,level=1,configurationSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(c)),configuration=c,parameterSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(typed)),parameters=typed,masterLine=row.SourceLine,masterRowSha256=row.RawRowSha256});
}
Must(File.ReadAllText(cost)=="invalid NEW cost profile","cost_profile_not_consumed");
Console.WriteLine(JsonSerializer.Serialize(new{status="MONSTER_STICK_STATIC_PASS",checks,configurations=outputs,legacyReadInvoked=false,privateVmInvoked=false,resolveRngCastTickReplayLuaGsExecuted=false,monsterAiChildOrDamageExecutionChanged=false}));
