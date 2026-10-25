using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: DachengPassiveConfigurationIntegrity <repository-source-root> [cost-only-variant-manifest]");
string root=Path.GetFullPath(args[0]);
if(args.Length==2&&args[1].StartsWith("--expect-original-error=",StringComparison.Ordinal))
{
 string expected=args[1]["--expect-original-error=".Length..];bool rejected=false;
 try{_=DachengPassiveSource.Original;}catch(Exception e){rejected=e.Message==expected;}
 Check(rejected,"static_manifest_guard:"+expected);Console.WriteLine(JsonSerializer.Serialize(new{status="DACHENG_STATIC_MANIFEST_REJECTION_PASS",expected,originalOrLuaExecuted=false}));return;
}
if(args.Length==2)MobileSkillRuntimeConfiguration.InitializeFromFile(args[1]);
byte[] helper=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatSkills/Resources/native/skillfunctions.lua"));byte[] script=File.ReadAllBytes(Path.Combine(root,"server-business/Online/CombatSkills/Resources/dacheng/30.lua"));
CheckPin(script,1127,DachengPassiveSource.ScriptSha256,"a923f1aee6aa94532f7fc2d0ad1ee070b8b3abbc");CheckPin(helper,7016,"1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818","2df0ce373692db6a3e2b807351070e50c304bce7");
var records=SourceSkillLiteralReader.ReadLevel(helper,script,1,10).Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();var config=new TumoSourceConfiguration(30,1,records,OriginalManaBatch.ReadManaPointCost(records.Where(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Select(r=>r.Value),0,int.MaxValue,"tumo_configuration_cost_shape"));Check(config.Records.Count==3&&config.ManaPointCost is null,"original_three_no_cost_records");var source=DachengPassiveSource.Original;var values=new DachengPassiveValues(5,10,20);Check(source.Values==values&&DachengPassiveSource.Parse(config).Values==values&&DachengPassiveSource.ReadOriginal(helper,script).Values==values,"source_parameters_equal");
var table=SourceSkillConfiguration.Current.Require(30);Check(table.SourceLine==31&&table.RawRowSha256=="a7bd524bd979565fabd5fb9f6937281be5ffa20f20b7bc755447e6ccd0f3a888"&&table.MaxLevel==10,"original_master_identity_not_admission");
var owner=new DachengOwner(1,1);DachengKnownInt K(int n)=>DachengKnownInt.FromKnown(n);DachengPassiveState State(int hp=100,int mp=100,int accuracy=100,bool selected=true)=>new(NewDachengPassiveContributions.Policy,1,owner,2,selected,false,new(hp,mp,accuracy));
var projections=new List<object>();int rejects=0;
foreach(var c in new[]{(1,1,0),(19,100,100),(20,100,100),(99,100,100),(100,100,100),(952381,999990,999980)})
{
 var state=State(c.Item1,c.Item2,c.Item3);var p=NewDachengPassiveContributions.Project(state,new(K(0),K(0)));var expected=new DachengPassiveProjection(0,checked(c.Item1+(int)((long)c.Item1*5/100)),0,checked(c.Item2+10),checked(c.Item3+20),values);Check(p==expected,"maximums_exact_old_formula");projections.Add(new{baseline=state.Baseline,projection=p});
}
var inactive=NewDachengPassiveContributions.Project(State(1000000,1000000,1000000,false),new(K(1000000),K(1000000)));Check(inactive==new DachengPassiveProjection(1000000,1000000,1000000,1000000,1000000,new(0,0,0)),"inactive_no_contribution");
var initial=NewDachengPassiveContributions.Create(owner,source,new(K(100),K(100),K(100)));var selected=NewDachengPassiveContributions.Select(initial,owner,1,true,new(K(100),K(100)));var fresh=selected.Projection;Check(selected.Changed&&selected.State.Revision==2&&fresh==new DachengPassiveProjection(100,105,100,110,120,values),"existing_fresh_projection_no_free_heal");
var repeated=NewDachengPassiveContributions.Select(selected.State,owner,2,true,new(K(100),K(100)));Check(!repeated.Changed&&repeated.State==selected.State&&repeated.Projection==fresh,"no_stack_no_new_revision");
var rebased=NewDachengPassiveContributions.Rebase(selected.State,owner,2,new(K(80),K(80),K(100)),new(K(105),K(110)));Check(rebased.Projection==new DachengPassiveProjection(84,84,90,90,120,values)&&rebased.State.Revision==3,"rebase_clamps_without_heal");
var retired=NewDachengPassiveContributions.Retire(selected.State,owner,2,new(K(105),K(110)));Check(retired.State.Retired&&!retired.State.Selected&&retired.State.Revision==3&&retired.Projection==new DachengPassiveProjection(100,100,100,100,100,new(0,0,0)),"retire_clamp");
void Exact(Action call,string reason,Type? type=null){bool yes=false;try{call();}catch(Exception e){yes=e.Message==reason&&e.GetType()==(type??typeof(InvalidDataException));}Check(yes,"old_error:"+reason);rejects++;}
Exact(()=>TumoSourceConfig.PrepareDachengOriginal(31,1,helper,script),"dacheng_configuration_skill_domain",typeof(NotSupportedException));
Exact(()=>TumoSourceConfig.PrepareDachengOriginal(30,2,helper,script),"dacheng_configuration_level_domain",typeof(NotSupportedException));
foreach(var bad in new[]{config with{SkillId=31},config with{Level=2},config with{ManaPointCost=0}})Exact(()=>DachengPassiveSource.Parse(bad),"dacheng_source_identity_or_cost",typeof(NotSupportedException));
Exact(()=>DachengPassiveSource.Parse(config with{Records=null!}),"dacheng_source_exact_three_states");
for(int i=0;i<3;i++)
{
 int at=i;Exact(()=>DachengPassiveSource.Parse(config with{Records=config.Records.Where((_,n)=>n!=at).ToArray()}),"dacheng_source_exact_three_states");Exact(()=>DachengPassiveSource.Parse(config with{Records=config.Records.Concat(new[]{config.Records[at]}).ToArray()}),"dacheng_source_exact_three_states");Exact(()=>DachengPassiveSource.Parse(config with{Records=config.Records.Select((v,n)=>n==at?v with{Index=9}:v).ToArray()}),"dacheng_source_exact_three_states");Exact(()=>DachengPassiveSource.Parse(config with{Records=config.Records.Select((v,n)=>n==at?v with{Value=v.Value+",0"}:v).ToArray()}),"dacheng_source_exact_three_states");
}
Exact(()=>DachengPassiveSource.Parse(config with{Records=config.Records.Reverse().ToArray()}),"dacheng_source_exact_three_states");
foreach(var bad in new[]{State() with{Policy="wrong"},State() with{Version=2},State() with{Owner=new(0,1)},State() with{Revision=0},State() with{Baseline=null!},State() with{Retired=true}})Exact(()=>NewDachengPassiveContributions.Project(bad,new(K(0),K(0))),"dacheng_owner_state");
foreach(var bad in new[]{State(0),State(100,0),State(100,100,-1),State(1000001,100,100,false),State(100,1000001,100,false),State(100,100,1000001,false),State(952382),State(100,999991),State(100,100,999981)})Exact(()=>NewDachengPassiveContributions.Project(bad,new(K(0),K(0))),"dacheng_baseline_domain");
foreach(var current in new[]{new DachengCurrentInput(K(-1),K(0)),new(K(106),K(0)),new(K(0),K(-1)),new(K(0),K(111))})Exact(()=>NewDachengPassiveContributions.Project(State(),current),"dacheng_current_resource_domain");
Exact(()=>NewDachengPassiveContributions.Create(owner,source,new(default,K(100),K(100))),"dacheng_unknown_input");Exact(()=>NewDachengPassiveContributions.Project(State(),new(default,K(0))),"dacheng_unknown_input");Exact(()=>NewDachengPassiveContributions.Select(State(),new(2,1),2,true,new(K(0),K(0))),"dacheng_stale_owner_or_revision",typeof(InvalidOperationException));Exact(()=>NewDachengPassiveContributions.Select(State(),owner,1,true,new(K(0),K(0))),"dacheng_stale_owner_or_revision",typeof(InvalidOperationException));Exact(()=>NewDachengPassiveContributions.Select(retired.State,owner,3,true,new(K(0),K(0))),"dacheng_retired",typeof(InvalidOperationException));
var corrupt=script.ToArray();corrupt[20]^=1;Exact(()=>DachengPassiveSource.ReadOriginal(helper,corrupt),"tumo_configuration_source_identity");Exact(()=>DachengPassiveSource.ReadOriginal(helper,script[..^1]),"tumo_configuration_source_identity");var badHelper=helper.ToArray();badHelper[20]^=1;Exact(()=>DachengPassiveSource.ReadOriginal(badHelper,script),"tumo_configuration_source_identity");
object? variant=null;if(args.Length==2){var cost=MobileSkillRuntimeConfiguration.Current;Check(cost.SourceProfile=="NEW-test-variant"&&cost.Rows.All(x=>x.SourceSkillId!=30),"passive_not_runtime_cost_row");Check(DachengPassiveSource.Original.Values==values,"cost_profile_not_parameter_source");variant=new{cost.SourceProfile,source30HasCostRow=false,parametersUnchanged=true};}
Console.WriteLine(JsonSerializer.Serialize(new{status="DACHENG_PASSIVE_COMPONENT_CONFIGURATION_INTEGRITY_PASS",componentOnly=true,realHostDependencies=true,actualUpdatedHostBuildPending=true,sourceSkillId=30,level=1,originalMaxLevel=10,sourceValues=source.Values,sourceValuesSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(source.Values)),freshProjection=fresh,freshProjectionSha256=Hash(JsonSerializer.SerializeToUtf8Bytes(fresh)),boundProjections=projections,unchangedPureNoStackNoFreeHeal=true,rejectedOldErrorsAndSourceCases=rejects,costVariant=variant,hostStoreAndGameplayExecuted=false,originalOrLuaExecuted=false,rngExecuted=false}));
static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();static void CheckPin(byte[] b,int length,string sha,string blob){Check(b.Length==length&&Hash(b)==sha,"original_sha256");Check(Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes($"blob {b.Length}\0").Concat(b).ToArray())).ToLowerInvariant()==blob,"original_git_blob");}static void Check(bool value,string name){if(!value)throw new InvalidDataException(name);}
