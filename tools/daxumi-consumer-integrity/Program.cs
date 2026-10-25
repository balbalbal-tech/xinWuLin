using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: DaxumiConsumerIntegrity <source-root> [cost-only-variant]");
string root=Path.GetFullPath(args[0]);if(args.Length==2)MobileSkillRuntimeConfiguration.InitializeFromFile(args[1]);
var parameters=ConfiguredDaxumiL1Parameters.Parameters;var row=DaxumiSource.Row(41,1);
Check(ReferenceEquals(parameters,ConfiguredDaxumiL1Parameters.Parameters)&&ReferenceEquals(row,DaxumiSource.Row(41,1)),"one_cached_owned_snapshot");
var old=typeof(SourceDaxumiL1Snapshot).Assembly.GetType("Jianxia2.BusinessHost.ActiveSkills.DaxumiSource",true)!;var oldRow=old.GetMethod("Row",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{41,1});
Check(JsonSerializer.Serialize(row)==JsonSerializer.Serialize(oldRow),"old_row_serialization_exact");
foreach(string field in new[]{"RootSkill","DisplaySkill","FormerSkill","RootScript","SourcePins"})Check(Equals(typeof(DaxumiSource).GetField(field,BindingFlags.Static|BindingFlags.NonPublic)!.GetRawConstantValue(),old.GetField(field,BindingFlags.Static|BindingFlags.NonPublic)!.GetRawConstantValue()),"unchanged_contract:"+field);
byte[] helper=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatSkills/Resources/native/skillfunctions.lua")),script=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources/gas/41.lua")),snapshot=File.ReadAllBytes(Path.Combine(root,"server-business/Online/ActiveSkills/Resources/daxumi-l1-row.v1.json"));
Check(Hash(script)=="231591b8ebd6cde87892da169e00f15a26aebb38f2108a27e9aa8471e3131054"&&script.Length==1387,"original_script_identity");
var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,7);var parsed=SourceDaxumiL1Parameters.Compile(records);
Check(parameters.Damage.Value==parsed.Damage.Value&&parameters.Amplifier.Value==parsed.Amplifier.Value&&records.Count==6,"static_original_snapshot_vectors");
var descriptor=new{damage=new{vector=parameters.Damage.Value,factors=parameters.Damage.Factors},amplifier=new{vector=parameters.Amplifier.Value,factors=parameters.Amplifier.Factors}};
Check(parameters.Damage.Value=="damage_life,0,0,0,0,0,0,0,200,0,0,0,20,0,100,100"&&parameters.Amplifier.Value=="damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100","exact_source_vectors");
var d=parameters.Damage.Factors;var a=parameters.Amplifier.Factors;
int damageProbability=TrainingArithmetic.Probability(new(d[10],d[11],d[12],d[13],d[14],100,0,1)),amplifierProbability=TrainingArithmetic.Probability(new(a[10],a[11],a[12],a[13],a[14],100,0,1));
Check(damageProbability==100&&amplifierProbability==100&&damageProbability==TrainingArithmetic.Probability(new(0,20,0,100,100,100,0,1)),"old_probability_inputs_exact");
var defenseInputs=new[]{0,4,100}.Select(external=>new{external,percent=DaxumiSource.AddEnemyDefensePercent(0,row.DefenseAmplifierZ,external,3)}).ToArray();Check(defenseInputs.Select(x=>x.percent).SequenceEqual(new[]{0,8,200}),"unchanged_defense_formula");
int rejects=0;void Exact(Action call,string error){bool rejected=false;try{call();}catch(Exception e)when(e is InvalidDataException or NotSupportedException){rejected=e.Message==error;}Check(rejected,"exact_error:"+error);rejects++;}
foreach(var bad in new[]{(40,1),(41,0),(41,2),(186,1),(187,1)}){Exact(()=>DaxumiSource.Row(bad.Item1,bad.Item2),"daxumi_source_outside_41_L1");Exact(()=>ConfiguredDaxumiL1Parameters.Create(bad.Item1,bad.Item2),"configured_daxumi_l1_domain");}
var mutated=snapshot.ToArray();mutated[20]^=1;Exact(()=>SourceDaxumiL1Snapshot.Parse(mutated),"daxumi_l1_source_seal");Exact(()=>SourceDaxumiL1Snapshot.Parse(snapshot[..^1]),"daxumi_l1_source_seal");
bool immutable=false;try{((IList<int>)parameters.Damage.Factors)[11]=99;}catch(NotSupportedException){immutable=true;}Check(immutable&&parameters.Damage.PB==20,"immutable_owned_factor_array");
object? variant=null;if(args.Length==2)
{
 var c=MobileSkillRuntimeConfiguration.Current;byte[] effective=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(args[1]))!,"effective-gas-skills.txt"));byte[] master=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatSkills/Resources/native/skills.txt"));
 Check(c.SourceProfile=="NEW-test-variant"&&c.Rows.Single(r=>r.SourceSkillId==41).Cost.Amount==3&&Hash(effective)==c.EffectiveGasTable.Sha256&&effective.Length==c.EffectiveGasTable.Bytes&&RuntimeSkillGasTable.Read(master,effective,c.Rows)[41]==3,"accepted_static_cost_variant");
 Check(ReferenceEquals(parameters,ConfiguredDaxumiL1Parameters.Parameters)&&JsonSerializer.Serialize(row)==JsonSerializer.Serialize(DaxumiSource.Row(41,1)),"cost_profile_not_parameter_source");
 var alias=JsonNode.Parse(File.ReadAllBytes(args[1]))!;alias["rows"]!.AsArray().Single(x=>x!["sourceSkillId"]!.GetValue<int>()==41)!["source"]!["sha256"]=new string('a',64);Exact(()=>MobileSkillRuntimeConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(alias)),"skill_cost_configuration_gas_original_source");
 variant=new{c.SourceProfile,cost=3,staticEffectiveTableVerified=true,originalParametersUnchanged=true,changedSourceAliasRejected=true};
}
Console.WriteLine(JsonSerializer.Serialize(new{status="DAXUMI_CONSUMER_COMPONENT_PASS",componentOnly=true,actualUpdatedHostPending=true,sourceSkillId=41,level=1,descriptor,parametersSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(descriptor)),rowSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(row)),row,damageProbability,amplifierProbability,defenseInputs,rejections=rejects,immutabilityCheck=true,costVariant=variant,resolveSelectDrawCalled=false,originalLuaOrGsExecuted=false,hostOrStoreStarted=false}));
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();static void Check(bool value,string name){if(!value)throw new InvalidDataException(name);}
