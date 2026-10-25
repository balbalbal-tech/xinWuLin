using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Training;
using Jianxia2.Shared;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: AdmittedSkillConsumerIntegrity <source-root> [cost-only-variant]");
string root=Path.GetFullPath(args[0]);if(args.Length==2)MobileSkillRuntimeConfiguration.InitializeFromFile(args[1]);
var host=typeof(RuntimeSkillCostSource).Assembly;int rejects=0;var observations=new List<object>();
object? Old(string type,string method,params object[] values)=>Invoke(host.GetType(type,true)!,method,values);
static object? Invoke(Type type,string method,params object[] values){try{return type.GetMethod(method,BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)!.Invoke(null,values);}catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
void Exact(Action call,string message,Type? type=null){bool rejected=false;try{call();}catch(Exception e){rejected=e.Message==message&&e.GetType()==(type??typeof(InvalidDataException));}Check(rejected,"exact_error:"+message);rejects++;}
string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();string Json(object? x)=>JsonSerializer.Serialize(x);void Same(object? a,object? b,string name)=>Check(a is System.Runtime.CompilerServices.ITuple||b is System.Runtime.CompilerServices.ITuple?Equals(a,b):Json(a)==Json(b),name);
// Old comparison entrypoints here are pure count/wait/topology/allocation/RawL1.
// Never call either old or new Resolve, Select, Draw, private Lua Read or Host entry.
const string Missile="Jianxia2.BusinessHost.MobilePracticeMissileSource";
foreach(int id in new[]{38,39,41})
{
 int stages=MobilePracticeMissileSource.StageCount(id);Same(stages,Old(Missile,"StageCount",id),"stage_count");
 for(int stage=0;stage<stages;stage++)
 {
  int count=MobilePracticeMissileSource.MissileCount(id,stage);Same(count,Old(Missile,"MissileCount",id,stage),"missile_count");
  int skill=MobilePracticeMissileSource.StageSkill(id,stage);Same(skill,Old(Missile,"StageSkill",id,stage),"stage_skill");
  observations.Add(new{root=id,stage,skill,level=1,count});
  for(int ordinal=0;ordinal<count;ordinal++)Same(MobilePracticeMissileSource.Allocation(id,stage,ordinal),Old(Missile,"Allocation",id,stage,ordinal),"allocation_unchanged");
 }
 if(id!=41)Same(MobilePracticeMissileSource.NextWait(id),Old(Missile,"NextWait",id),"next_wait_unchanged");
}
Same(MobilePracticeMissileSource.WeituoProfileSha256,host.GetType(Missile)!.GetProperty("WeituoProfileSha256",BindingFlags.Static|BindingFlags.NonPublic)!.GetValue(null),"weituo_profile_hash");
Same(MobilePracticeMissileSource.DaxumiProfileSha256,host.GetType(Missile)!.GetProperty("DaxumiProfileSha256",BindingFlags.Static|BindingFlags.NonPublic)!.GetValue(null),"daxumi_profile_hash");
foreach(int id in new[]{38,39,41})Same(MobilePracticeMissileSource.LedgerPolicy(id),Old(Missile,"LedgerPolicy",id),"ledger_policy_unchanged");
var waits=new[]{new{root=38,wait=MobilePracticeMissileSource.NextWait(38)},new{root=39,wait=MobilePracticeMissileSource.NextWait(39)}};
foreach(int id in new[]{int.MinValue,-1,0,37,40,42,int.MaxValue})
{
 Exact(()=>MobilePracticeMissileSource.StageCount(id),"missile_root",typeof(NotSupportedException));Exact(()=>MobilePracticeMissileSource.NextWait(id),"missile_root",typeof(NotSupportedException));
 foreach(int stage in new[]{-1,0,1,2}){Exact(()=>MobilePracticeMissileSource.MissileCount(id,stage),"missile_stage",typeof(NotSupportedException));Exact(()=>MobilePracticeMissileSource.StageSkill(id,stage),"missile_stage",typeof(NotSupportedException));}
}
foreach(var pair in new[]{(38,-1),(38,2),(39,-1),(39,2),(41,-1),(41,1)}){Exact(()=>MobilePracticeMissileSource.MissileCount(pair.Item1,pair.Item2),"missile_stage",typeof(NotSupportedException));Exact(()=>MobilePracticeMissileSource.StageSkill(pair.Item1,pair.Item2),"missile_stage",typeof(NotSupportedException));}
Exact(()=>MobilePracticeMissileSource.NextWait(41),"missile_root",typeof(NotSupportedException));
foreach(var item in new[]{(38,0,-1,"weituo_missile_outside_closed_profile"),(38,0,2,"weituo_missile_outside_closed_profile"),(38,1,1,"weituo_missile_outside_closed_profile"),(38,2,0,"weituo_stage_outside_closed_profile"),(39,0,-1,"wenshu_allocation_outside_closed_profile"),(39,0,2,"wenshu_allocation_outside_closed_profile"),(39,1,1,"wenshu_allocation_outside_closed_profile"),(39,2,0,"wenshu_allocation_outside_closed_profile"),(41,0,1,"daxumi_only_one_stage_one_missile")})Exact(()=>MobilePracticeMissileSource.Allocation(item.Item1,item.Item2,item.Item3),item.Item4,typeof(NotSupportedException));
var root39=WenshuSource.Row(39,1);foreach(var row in new[]{root39 with{SkillId=38},root39 with{Level=2},root39 with{MissileCount=1},root39 with{MissileCount=3}})Exact(()=>Invoke(typeof(MobilePracticeMissileSource),"RequireExistingMissileCount",row,39,2),"missile_count_source_closed_profile");
foreach(var row in new[]{root39 with{SkillId=38},root39 with{Level=2},root39 with{NextWaitRaw=5},root39 with{NextWaitRaw=7}})Exact(()=>Invoke(typeof(MobilePracticeMissileSource),"RequireExistingWenshuNextWait",row),"wenshu_next_wait_source_closed_profile");
var fuhu=ConfiguredFuhuL1Parameters.Damage;Check(fuhu.Value=="damage_life,0,0,0,0,0,0,0,70,0,90,0,20,0,100,100","fuhu_exact_original_vector");var ff=fuhu.Factors;
Same(FuhuSource.Row(1),Old("Jianxia2.BusinessHost.ActiveSkills.FuhuSource","Row",1),"fuhu_serialized_row_unchanged");Exact(()=>FuhuSource.Row(2),"fuhu_l1_only");
var probabilityInputs=new List<object>();foreach(int attack in new[]{0,1,100,1000000})foreach(int difference in new[]{-10,0,10})
{
 int actual=TrainingArithmetic.Probability(new(ff[10],ff[11],ff[12],ff[13],ff[14],attack,difference,1));Check(actual==TrainingArithmetic.Probability(new(0,20,0,100,100,attack,difference,1)),"fuhu_probability_operands");probabilityInputs.Add(new{attack,difference,probability=actual});
}
Check(fuhu.X==70&&fuhu.Z==90,"fuhu_factor_operands");var forged=FuhuSource.Row(1) with{DamageX=1,DamageVector="damage_life,0,0,0,0,0,0,0,1,0,2,0,3,0,100,100"};Check(ConfiguredFuhuL1Parameters.Damage.Value==fuhu.Value&&forged.DamageVector!=fuhu.Value,"caller_row_not_authority");
byte[] helper=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatSkills/Resources/native/skillfunctions.lua")),script=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatSkills/Resources/mingjing/2367.lua"));
var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,1).Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();var config=new TumoSourceConfiguration(2367,1,records,10);MingjingSourceConfig.Validate(config);
var parameters=MingjingSourceConfig.OriginalParameters;Same(parameters,MingjingSourceConfig.ReadOriginalParameters(2367,1,helper,script),"mingjing_pinned_parameters");Check(parameters.Coefficients==new FactorCoefficients(256,256,256,256,256,0,0,0,0)&&parameters.PA==0&&parameters.PB==20&&parameters.PC==0&&parameters.PD==100&&parameters.PX==100,"mingjing_exact_coefficients");
var stats=new FactorStats(10,10,10,10,10);int raw=MingjingSourceConfig.RawL1(stats);Same(raw,Old("Jianxia2.BusinessHost.ActiveSkills.MingjingSourceConfig","RawL1",stats),"mingjing_raw_old_pure_equality");Check(raw==125,"mingjing_raw125");int chance=TrainingArithmetic.Probability(new(parameters.PA,parameters.PB,parameters.PC,parameters.PD,parameters.PX,0,0,1));Check(chance==100,"mingjing_probability100");MingjingRootCombatArithmetic.ValidateSource();
foreach(var bad in new[]{new FactorStats(9,10,10,10,10),new(10,11,10,10,10),new(10,10,0,10,10),new(10,10,10,0,10),new(10,10,10,10,int.MaxValue)})Exact(()=>MingjingSourceConfig.RawL1(bad),"mingjing_explicit_five10_source_fixture_only",typeof(NotSupportedException));
foreach(var bad in new[]{config with{SkillId=2368},config with{Level=2},config with{ManaPointCost=11},config with{Records=null!},config with{Records=records.Reverse().ToArray()}})Exact(()=>MingjingSourceConfig.Validate(bad),"mingjing_exact_source_configuration");
for(int i=0;i<records.Length;i++){int at=i;Exact(()=>MingjingSourceConfig.Validate(config with{Records=records.Where((_,n)=>n!=at).ToArray()}),"mingjing_exact_source_configuration");Exact(()=>MingjingSourceConfig.Validate(config with{Records=records.Select((v,n)=>n==at?v with{Value=v.Value+",0"}:v).ToArray()}),"mingjing_exact_source_configuration");}
Exact(()=>MingjingSourceConfig.ReadOriginalParameters(2368,1,helper,script),"mingjing_source_L1_only",typeof(NotSupportedException));Exact(()=>MingjingSourceConfig.ReadOriginalParameters(2367,2,helper,script),"mingjing_source_L1_only",typeof(NotSupportedException));
var corrupt=script.ToArray();corrupt[20]^=1;Exact(()=>MingjingSourceConfig.ReadOriginalParameters(2367,1,helper,corrupt),"mingjing_original_source_identity");Exact(()=>MingjingSourceConfig.ReadOriginalParameters(2367,1,helper,script[..^1]),"mingjing_original_source_identity");var wrongHelper=helper.ToArray();wrongHelper[20]^=1;Exact(()=>MingjingSourceConfig.ReadOriginalParameters(2367,1,wrongHelper,script),"mingjing_original_source_identity");
var alias=JsonNode.Parse(File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-costs.json")))!;alias["sourceProfile"]="NEW-test-variant";var gas=alias["rows"]!.AsArray().Single(x=>x!["sourceSkillId"]!.GetValue<int>()==39)!;gas["source"]!["sha256"]=new string('0',64);Exact(()=>MobileSkillRuntimeConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(alias)),"skill_cost_configuration_gas_original_source");
object? variant=null;if(args.Length==2){var c=MobileSkillRuntimeConfiguration.Current;Check(c.SourceProfile=="NEW-test-variant"&&c.Rows.Single(x=>x.SourceSkillId==46).Cost.Amount==9&&c.Rows.Single(x=>x.SourceSkillId==2367).Cost.Amount==11,"accepted_cost_only_variant");foreach(var item in new[]{(Id:46,Max:7,Cost:9),(Id:2367,Max:1,Cost:11)}){var bytes=File.ReadAllBytes(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(args[1]))!,item.Id+".lua"));var pin=c.Rows.Single(r=>r.SourceSkillId==item.Id).Source;Check(bytes.Length==pin.Bytes&&Hash(bytes)==pin.Sha256,"variant_cost_source_pin");Check(SourceSkillLiteralReader.QueryMana(helper,bytes,1,item.Max)==item.Cost,"variant_cost_static_query");}
variant=new{c.SourceProfile,fuhuCost=9,mingjingCost=11,staticVariantCostsVerified=true,originalConsumerParametersUnchanged=true};}
var missile=new{stages=observations,waits};var fuhuValues=new{vector=fuhu.Value,x=fuhu.X,z=fuhu.Z,pa=ff[10],pb=ff[11],pc=ff[12],pd=ff[13],px=ff[14]};
Console.WriteLine(JsonSerializer.Serialize(new{status="ADMITTED_SKILL_CONSUMER_COMPONENT_PASS",componentOnly=true,actualUpdatedHostPending=true,missile,missileSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(missile)),fuhu=fuhuValues,fuhuSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(fuhuValues)),fuhuRowSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(FuhuSource.Row(1))),mingjing=parameters,mingjingSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(parameters)),mingjingRaw=raw,mingjingChance=chance,mingjingSourceRecords=records,rejections=rejects,probabilityInputs,costVariant=variant,resolveSelectDrawCalled=false,originalLuaOrGsExecuted=false,hostOrStoreStarted=false}));
