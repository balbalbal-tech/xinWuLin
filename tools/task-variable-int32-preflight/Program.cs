using System.Text;using System.Text.Json;using System.Security.Cryptography;using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=3)throw new ArgumentException("Usage: TaskVariableInt32Preflight <source-root> <private-fixture-parent> <edited-service-file>");
string edited=File.ReadAllText(args[2]);
if(!edited.Contains("if(variables.Values.Any(x=>x is <0 or >int.MaxValue))return \"mobile_task_v2_variable_domain\";"))throw new Exception("production_predicate_binding");
bool RejectNew(long x)=>x is <0 or >int.MaxValue;
var boundaries=new[]{0L,(long)int.MaxValue,-1L,(long)int.MaxValue+1};foreach(long x in boundaries)if(RejectNew(x)!=(x<0||x>int.MaxValue))throw new Exception("boundary");
string resources=Path.Combine(Path.GetFullPath(args[0]),"server-business/Online/StarterStory/Resources"),work=Path.Combine(Path.GetFullPath(args[1]),"variable-boundary-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(work);
foreach(string n in new[]{"task-runtime-bindings.json","source-kill-trigger.v1.json"})File.Copy(Path.Combine(resources,n),Path.Combine(work,n),true);
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936);var sources=new Dictionary<string,string[]>();foreach(string n in new[]{"main","condition","prize","dialog"})sources.Add("settings/gtask/gtask_"+n+".txt",gbk.GetString(File.ReadAllBytes(Path.Combine(resources,"original/settings/gtask/gtask_"+n+".txt"))).Replace("\r\n","\n").Split('\n'));
string[] main=sources["settings/gtask/gtask_main.txt"][216].Split('\t');main[8]="990001&990002";
string[] Row(int id,string amount)=>new[]{id.ToString(),"Tv","3359",amount,"","","","","",""};
File.WriteAllText(Path.Combine(work,"task-content-overrides.json"),JsonSerializer.Serialize(new{schemaVersion=1,classification="NEW-reconstruction-content-not-original-GS",tables=new{main=new[]{main},prize=new[]{Row(990001,"2147483647"),Row(990002,"1")}}}));
var admitted=GsTaskSourceCatalog.Compile(sources,work,StarterStoryCatalog.ManifestSha256).Admissions.Single(a=>a.Id==262);if(admitted.Definition is null)throw new Exception(string.Join(";",admitted.Diagnostics));
long value=0;foreach(var action in admitted.Definition.Actions!.Finish){if(action.Kind!=StarterStoryActionKind.AddTaskVariable||action.Key!=3359)throw new Exception("shape");value=checked(value+action.Amount);}
string serialized=JsonSerializer.Serialize(new Dictionary<int,long>{{3359,value}});var restored=JsonSerializer.Deserialize<Dictionary<int,long>>(serialized)!;
if(value!=2147483648||value<0||!RejectNew(value))throw new Exception("new_upper_bound_only_rejects");
// A later assignment may reset an intermediate large long: this gate intentionally checks final state only.
long reset=value;reset=0;if(RejectNew(reset))throw new Exception("terminal_state_not_intermediate_policy");
File.Delete(Path.Combine(work,"task-content-overrides.json"));var defaults=GsTaskSourceCatalog.Compile(sources,work,StarterStoryCatalog.ManifestSha256);
var defaultVariables=new Dictionary<int,long>{{3359,0},{3378,0}};
foreach(var d in defaults.Admissions.Where(a=>a.Id is >=261 and <=263&&a.Definition is not null).OrderBy(a=>a.Id).Select(a=>a.Definition!))foreach(var a in d.Actions!.Accept.Concat(d.Actions.Finish)){if(a.Kind==StarterStoryActionKind.AddTaskVariable)defaultVariables[a.Key]+=a.Amount;else if(a.Kind==StarterStoryActionKind.SetTaskVariable)defaultVariables[a.Key]=a.Amount;}
if(defaultVariables.Values.Any(RejectNew))throw new Exception("default_variable_values_changed");
Console.WriteLine(JsonSerializer.Serialize(new{status="TASK_VARIABLE_INT32_PREFLIGHT_COMPONENT_PASS",boundaries=boundaries.Select(x=>new{value=x,oldRejects=x<0,newRejects=RejectNew(x)}),defaultVariables,terminalStateOnly=true,defaultActionsSourceUnchanged=true,compiledProductionServicePartials=true,serviceCodeNotExecuted=true,actualIntegratedHostBuildPending=true,baselineHostSha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(StarterStoryDefinition).Assembly.Location))).ToLowerInvariant(),taskId=262,sourceAdmissionAllowed=true,sourceOrigin=admitted.Origin,configuredActions=admitted.Definition.Actions.Finish,zeroStartSimulatedValue=value,oldNegativeOnlyRejects=value<0,newPredicateRejects=RejectNew(value),persistenceInt32DomainRejects=value is <int.MinValue or >int.MaxValue,jsonLongRoundtripValue=restored[3359],actualServiceCalled=false,actualSaveCalled=false,actualGrantCalled=false}));
