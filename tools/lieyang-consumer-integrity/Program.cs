using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: LieyangConsumerIntegrity <source-root> [cost-only-variant]");
string root=Path.GetFullPath(args[0]);if(args.Length==2)MobileSkillRuntimeConfiguration.InitializeFromFile(args[1]);
string resources=Path.Combine(root,"server-business/Online/CombatSkills/Resources");byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native/skillfunctions.lua")),master=File.ReadAllBytes(Path.Combine(resources,"native/skills.txt"));
int rejects=0;void Exact(Action call,string error){bool rejected=false;try{call();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=e.Message==error;}Check(rejected,"exact_error:"+error);rejects++;}
var rows=new List<object>();var parameterList=new List<SourceDamageLifeParameters>();var originals=new Dictionary<int,TumoSourceRecord[]>();
foreach(int id in new[]{1056,1069})
{
 byte[] script=File.ReadAllBytes(Path.Combine(resources,"lieyang",id+".lua"));var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,7).Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();originals.Add(id,records);
 var parameters=LieyangRootCombatArithmetic.OriginalParameters(id);parameterList.Add(parameters);int x=id==1056?100:120;
 Check(parameters==LieyangRootCombatArithmetic.ReadOriginalParameters(id,helper,script)&&parameters==LieyangRootCombatArithmetic.CompileOriginalParameters(id,records),"pinned_parameters_equal");
 Check(parameters.Coefficients==new FactorCoefficients(0,0,0,0,0,0,x,0,0)&&parameters.Maximum==0&&parameters.PA==0&&parameters.PB==20&&parameters.PC==0&&parameters.PD==100&&parameters.PX==100,"exact_original_parameters");
 var catalog=SourceSkillConfiguration.Current.Require(id);Check(catalog.SourceLine==(id==1056?958:971)&&catalog.MaxLevel==7&&catalog.RawRowSha256==(id==1056?"b2412082bcff9be24ea642ce0934cf6ec41b8dfd8fdc9bbd87b6853a36038a02":"ed62b1a4084f02ce22caf0830170ed0f1aa3d328c2fbbb4e89f7e95961d5499c"),"source_master_identity");
 Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding("GB18030");string rawRow=enc.GetString(master).Split('\n')[catalog.SourceLine-1].TrimEnd('\r');Check(Hash(enc.GetBytes(rawRow))==catalog.RawRowSha256&&rawRow.Split('\t').SequenceEqual(catalog.Cells),"original_master_cells");
 var pure=new List<object>();foreach(int attack in new[]{0,1,7,17,1000})
 {
  int raw=TrainingArithmetic.Factor(new(new(0,0,0,0,0),parameters.Coefficients,attack,31,1));int chance=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,0,0,1));
  Check(raw==TrainingArithmetic.Factor(new(new(0,0,0,0,0),new(0,0,0,0,0,0,x,0,0),attack,31,1))&&chance==100&&chance==TrainingArithmetic.Probability(new(0,20,0,100,100,0,0,1)),"old_pure_inputs_exact");pure.Add(new{attack,weapon=31,raw,chance});
 }
 for(int i=0;i<records.Length;i++)
 {
  int at=i;Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(id,records.Where((_,n)=>n!=at).ToArray()),"lieyang_exact_source_configuration");Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(id,records.Concat(new[]{records[at]}).ToArray()),"lieyang_exact_source_configuration");
  Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(id,records.Select((v,n)=>n==at?v with{Index=9}:v).ToArray()),"lieyang_exact_source_configuration");Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(id,records.Select((v,n)=>n==at?v with{Value=v.Value+",0"}:v).ToArray()),"lieyang_exact_source_configuration");Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(id,records.Select((v,n)=>n==at?v with{Category="OTHER"}:v).ToArray()),"lieyang_exact_source_configuration");
 }
 if(records.Length>1)Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(id,records.Reverse().ToArray()),"lieyang_exact_source_configuration");
 var changed=script.ToArray();changed[20]^=1;Exact(()=>LieyangRootCombatArithmetic.ReadOriginalParameters(id,helper,changed),"lieyang_source"+id);Exact(()=>LieyangRootCombatArithmetic.ReadOriginalParameters(id,helper,script[..^1]),"lieyang_source"+id);var badHelper=helper.ToArray();badHelper[20]^=1;Exact(()=>LieyangRootCombatArithmetic.ReadOriginalParameters(id,badHelper,script),"literal_skill_helper_identity");
 rows.Add(new{sourceSkillId=id,level=1,parameters,parametersSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(parameters)),exactOriginalRecords=records,pureInputs=pure});
}
foreach(int id in new[]{0,1070,1201})Exact(()=>LieyangRootCombatArithmetic.OriginalParameters(id),"lieyang_original_parameter_source");
Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(1056,originals[1069]),"lieyang_exact_source_configuration");Exact(()=>LieyangRootCombatArithmetic.CompileOriginalParameters(1069,originals[1056]),"lieyang_exact_source_configuration");
foreach(int ordinal in new[]{0,3,-1})Exact(()=>LieyangSource.CandidateImpact(ordinal),"lieyang_impact_ordinal");
Check(LieyangSource.CandidateImpact(1)==new LieyangImpactPlan(1,1056,333)&&LieyangSource.CandidateImpact(2)==new LieyangImpactPlan(2,1069,599),"unchanged_candidate_plans");
var old=typeof(SourceSkillLiteralReader).Assembly.GetType("Jianxia2.BusinessHost.ActiveSkills.LieyangRootCombatArithmetic",true)!;
foreach(string field in new[]{"Contract","CanonicalRules"})Check(Equals(typeof(LieyangRootCombatArithmetic).GetField(field,System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.GetRawConstantValue(),old.GetField(field,System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic)!.GetRawConstantValue()),"unchanged_contract:"+field);
object? variant=null;if(args.Length==2)
{
 var c=MobileSkillRuntimeConfiguration.Current;var row=c.Rows.Single(r=>r.SourceSkillId==1056);byte[] effective=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(args[1]))!,"effective-gas-skills.txt"));
 Check(c.SourceProfile=="NEW-test-variant"&&row.Cost.Amount==2&&effective.Length==c.EffectiveGasTable.Bytes&&Hash(effective)==c.EffectiveGasTable.Sha256&&RuntimeSkillGasTable.Read(master,effective,c.Rows)[1056]==2,"accepted_static_cost_variant");
 Check(parameterList.SequenceEqual(new[]{LieyangRootCombatArithmetic.OriginalParameters(1056),LieyangRootCombatArithmetic.OriginalParameters(1069)}),"cost_profile_not_parameter_source");
 var alias=JsonNode.Parse(File.ReadAllBytes(args[1]))!;var aliasRow=alias["rows"]!.AsArray().Single(x=>x!["sourceSkillId"]!.GetValue<int>()==1056)!;aliasRow["source"]!["sha256"]=new string('a',64);Exact(()=>MobileSkillRuntimeConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(alias)),"skill_cost_configuration_gas_original_source");
 variant=new{c.SourceProfile,cost=2,staticEffectiveTableVerified=true,originalParametersUnchanged=true,changedSourceAliasRejected=true};
}
Console.WriteLine(JsonSerializer.Serialize(new{status="LIEYANG_CONSUMER_COMPONENT_PASS",componentOnly=true,actualUpdatedHostPending=true,level=1,rows,parametersSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(parameterList)),rejections=rejects,costVariant=variant,resolveSelectDrawCalled=false,originalLuaOrGsExecuted=false,hostOrStoreStarted=false}));
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();static void Check(bool value,string name){if(!value)throw new InvalidDataException(name);}
