using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: JingangCoefficientConfigurationIntegrity <repository-root> [--deployed-cost-variant]");
string root=Path.GetFullPath(args[0]);bool variant=args.Length==2;if(variant){Check(args[1]=="--deployed-cost-variant","option");RuntimeSkillCostSource.ValidateStartup();}
string resources=Path.Combine(root,"server-business/Online/CombatSkills/Resources");byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native/skillfunctions.lua"));
byte[] masterBytes=File.ReadAllBytes(Path.Combine(resources,"native/skills.txt"));CheckPin(helper,7016,"1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818","2df0ce373692db6a3e2b807351070e50c304bce7");CheckPin(masterBytes,470245,"6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5","965d2b04a914b5aa486dfa7ddb920beb4487b56d");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var encoding=Encoding.GetEncoding("GB18030");var rawLines=encoding.GetString(masterBytes).Split('\n');var rows=new List<object>();int rejects=0,recordComparisons=0;
foreach(int id in new[]{2376,2380})
{
 byte[] script=File.ReadAllBytes(Path.Combine(resources,"jingang",id+".lua"));CheckPin(script,id==2376?1412:1235,id==2376?JingangSource.RootSha256:JingangSource.ChildSha256,id==2376?"3de63fc728c588d4e76babe040c4e15072494ef4":"52618eb1c4c1c5538760619504e4c5093ab61371");
 var master=SourceSkillConfiguration.Current.Require(id);string raw=rawLines[master.SourceLine-1].TrimEnd('\r');Check(raw.Split('\t').SequenceEqual(master.Cells)&&Hash(encoding.GetBytes(raw))==master.RawRowSha256&&master.MaxLevel==1,"original_master_cells");
 var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,1).Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();recordComparisons+=records.Length;Check(records.Length==(id==2376?6:4),"original_record_count");
 string vector=id==2376?"damage_life_monster,280,280,280,280,280,0,0,0,0,0,0,20,0,100,100":"damage_life_monster,350,350,350,350,350,0,0,0,0,0,0,0,0,100,100";Check(records[^1]==new TumoSourceRecord("SKILL_MAGIC_DAMAGE_ATTRIB",1,vector),"original_damage_record");
 int coefficient=id==2376?280:350;var expected=new SourceDamageMonsterParameters(new(coefficient,coefficient,coefficient,coefficient,coefficient,0,0,0,0),0,id==2376?20:0,0,100,100);
 var value=JingangSource.Parameters(id,1);Check(value==expected&&value==JingangSource.ReadParameters(id,1,helper,script),"all_original_coefficients_and_probabilities");rows.Add(new{sourceSkillId=id,level=1,parameterSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(value)),parameters=value,records=records.Length});
 for(int i=0;i<records.Length;i++)
 {
  int at=i;Reject(()=>JingangSource.CompileParameters(id,records.Where((_,n)=>n!=at).ToArray()),"missing_record");Reject(()=>JingangSource.CompileParameters(id,records.Concat(new[]{records[at]}).ToArray()),"duplicate_record");
  Reject(()=>JingangSource.CompileParameters(id,records.Select((v,n)=>n==at?v with{Index=v.Index+1}:v).ToArray()),"index");Reject(()=>JingangSource.CompileParameters(id,records.Select((v,n)=>n==at?v with{Category="UNKNOWN"}:v).ToArray()),"category");
 }
 foreach(string bad in new[]{vector+",0",vector.Replace("damage_life_monster","damage_life"),vector.Replace(",100",",0100")})Reject(()=>JingangSource.CompileParameters(id,records.Select((v,n)=>n==records.Length-1?v with{Value=bad}:v).ToArray()),"vector_shape");
 foreach(int field in new[]{6,7,8,9,10}){var fields=vector.Split(',');fields[field]="1";string changed=string.Join(',',fields);Reject(()=>JingangSource.CompileParameters(id,records.Select((v,n)=>n==records.Length-1?v with{Value=changed}:v).ToArray()),"unsupported_factor_or_cap");}
 var changedRecord=records.ToArray();changedRecord[^1]=records[^1] with{Value=vector.Replace(","+coefficient,","+(coefficient+1))};Check(JingangSource.CompileParameters(id,changedRecord).Coefficients.A==coefficient+1,"compiler_consumes_authored_values");
 foreach(int level in new[]{int.MinValue,-1,0,2,7,int.MaxValue}){Reject(()=>JingangSource.Parameters(id,level),"level_gate");Reject(()=>JingangSource.ReadParameters(id,level,helper,script),"reader_level_gate");}
 Reject(()=>JingangSource.ReadParameters(id,1,helper,script[..^1]),"truncated_original");var corrupt=script.ToArray();corrupt[20]^=1;Reject(()=>JingangSource.ReadParameters(id,1,helper,corrupt),"changed_original");var badHelper=helper.ToArray();badHelper[20]^=1;Reject(()=>JingangSource.ReadParameters(id,1,badHelper,script),"changed_helper");
 byte[] other=File.ReadAllBytes(Path.Combine(resources,"jingang",(id==2376?2380:2376)+".lua"));Reject(()=>JingangSource.ReadParameters(id,1,helper,other),"cross_source_alias");
}
foreach(int id in new[]{int.MinValue,0,35,2374,2377,2381,int.MaxValue})Reject(()=>JingangSource.Parameters(id,1),"source_gate");
var descriptor=FiniteNpcSubSkillArithmetic.JingangChild;var oldDescriptor=new FiniteNpcSubSkillDescriptor(2380,11065,350,100,false,JingangSource.ChildSha256);Check(descriptor==oldDescriptor&&JsonSerializer.Serialize(descriptor)==JsonSerializer.Serialize(oldDescriptor),"existing_descriptor_and_serialization");
var child=JingangSource.Parameters(2380,1);Check(JingangSource.CompileChildDescriptor(child with{Coefficients=new(351,351,351,351,351,0,0,0,0),PX=99})==new FiniteNpcSubSkillDescriptor(2380,11065,351,99,false,JingangSource.ChildSha256),"descriptor_consumes_authored_values");
foreach(var bad in new[]{child with{Coefficients=child.Coefficients with{B=351}},child with{Coefficients=child.Coefficients with{F=1}},child with{PA=1},child with{PB=1},child with{PC=1},child with{PD=99}})Reject(()=>JingangSource.CompileChildDescriptor(bad),"descriptor_rejects_unrepresentable_shape");
object? costVariant=null;
if(variant)
{
 var config=MobileSkillRuntimeConfiguration.Current;var cost=config.Rows.Single(r=>r.SourceSkillId==2376&&r.Level==1);Check(config.SourceProfile=="NEW-test-variant"&&cost.Cost.Amount==3,"cost_variant_domain");
 byte[] selected=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"config/runtime-skill-sources",cost.Source.LocalPath));
 bool alias=Hash(selected)!=JingangSource.RootSha256;var selectedRecords=SourceSkillLiteralReader.ReadLevel(helper,selected,1,1);
 if(alias){Check(selectedRecords.Any(x=>x.Value.StartsWith("damage_life_monster,281,",StringComparison.Ordinal)),"variant_coefficient_fixture");Reject(()=>JingangSource.ReadParameters(2376,1,helper,selected),"mutable_cost_alias_not_original_parameters");}
 Check(JingangSource.Parameters(2376,1).Coefficients==new FactorCoefficients(280,280,280,280,280,0,0,0,0)&&FiniteNpcSubSkillArithmetic.JingangChild==oldDescriptor,"cost_profile_independence");
 costVariant=new{config.SourceProfile,configuredCost=cost.Cost.Amount,configurationStartupAccepted=true,selectedCostSourceSha256=Hash(selected),originalDamageSourceSha256=JingangSource.RootSha256,changedCostSourceAlias=alias,rootCoefficient=280,childCoefficient=350,gameplayAdmitted=false};
}
Console.WriteLine(JsonSerializer.Serialize(new{status="JINGANG_EXISTING_L1_COEFFICIENT_CONFIGURATION_INTEGRITY_PASS",rows,descriptor,descriptorSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(descriptor)),originalRecordComparisons=recordComparisons,originalMasterCellComparisons=122,rejectedCases=rejects,costVariant,newRuntimeCostRows=0,newAdmittedLevels=0,gameplayExecuted=false,rngExecuted=false,originalOrLuaExecuted=false,hostEntryPointExecuted=false}));
void Reject(Action action,string name){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=true;}Check(rejected,name);rejects++;}
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
static void CheckPin(byte[] b,int bytes,string sha,string blob){Check(b.Length==bytes&&Hash(b)==sha,"source_sha256");Check(Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {b.Length}\0").Concat(b).ToArray())).ToLowerInvariant()==blob,"source_git_blob");}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
