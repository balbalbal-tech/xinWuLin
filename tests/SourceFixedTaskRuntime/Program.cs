using System.Reflection;
using System.Runtime.CompilerServices;
using Jianxia2.SourceMapDefinitions;
using System.Text.Json.Nodes;
using System.Text.Json;
using System.Security.Cryptography;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
if(args.Length is not(10 or 11))throw new ArgumentException("launch maps nav25 nav8 projection business fresh-output task-root growth-root experience-root");
if(Directory.Exists(args[6]))throw new IOException("fresh output required");Directory.CreateDirectory(args[6]);
int checks=0;void Check(bool b,string name){if(!b)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true};
var launch=JsonSerializer.Deserialize<SourceWorldLaunchConfiguration>(File.ReadAllBytes(args[0]),json)!;
var baseStartup=SourceWorldStartup.Load(args[0],args[1],args[2]);var pop=baseStartup.FixedPopulation!;
var tasks=StarterStoryMobileV2Catalog.Load(args[7],2);
SourceFixedTaskContactBinding Binding(string path,string role){var p=pop.Entries.Single(e=>e.RegionPath==path&&e.RecordIndex==0).Plan!;return new(role,p.OriginIdentitySha256,p.IdentitySha256,p.Template.IdentitySha256,p.ScriptRawHex,100,p.Region.VirtualPath,p.Region.Sha256,p.RecordIndex,p.RecordSha256,p.Template.Key,p.DisplayName);}
var contacts=new SourceFixedTaskContactConfiguration(1,SourceFixedTaskContactCatalog.Profile,pop.SourceInventorySha256,pop.IdentitySha256,tasks.Identity,
 [Binding(@"\maps\江南区\泉州\v_087\090_Region_S.dat","yesou"),Binding(@"\maps\江南区\泉州\v_093\086_Region_S.dat","weapons")],SourceFixedTaskContactCatalog.ExplicitInstances);
var adapterConfig=new SourceFixedTaskAdapterConfiguration(1,SourceFixedTaskContactCatalog.Profile,args[7],JsonSerializer.SerializeToElement(contacts,json));
launch=launch with{FixedTasks=adapterConfig};string configured=Path.Combine(args[6],"launch.json");File.WriteAllBytes(configured,JsonSerializer.SerializeToUtf8Bytes(launch,json));
File.WriteAllBytes(Path.Combine(args[6],"contact-example.json"),JsonSerializer.SerializeToUtf8Bytes(adapterConfig,json));
var startup=SourceWorldStartup.Load(configured,args[1],args[2]);Check(startup.FixedTaskContacts is not null&&!startup.FixedTaskContacts.ClaimsWholeMapUniqueness,"explicit partial source contacts compiled");
// Retained single-map preflight rejects task config before any task resource read.
string definitions=Path.GetDirectoryName(args[4])!;
string recovery=Directory.GetParent(Directory.GetParent(definitions)!.FullName)!.FullName;
var defs=SourceMapDefinitionCompiler.Compile(new(File.ReadAllBytes(Path.Combine(definitions,"raw/maps__map_list.ini")),File.ReadAllBytes(Path.Combine(definitions,"raw/servercfg.ini")),File.ReadAllBytes(Path.Combine(definitions,"raw/maps__worldset_1.ini")),File.ReadAllBytes(Path.Combine(definitions,"effective-map-catalog.json"))));
string domainPath=Path.Combine(Directory.GetParent(definitions)!.FullName,"config/source-single-map/gs108-map9-domain-v1.json");
var domainBytes=File.ReadAllBytes(domainPath);var domain=SourceSingleMapStartup.Prepare(domainBytes,Convert.ToHexString(SHA256.HashData(domainBytes)).ToLowerInvariant(),defs,File.ReadAllBytes(Path.Combine(definitions,"navigation.json.gz")),File.ReadAllBytes(args[1]));
var envelope=JsonNode.Parse(File.ReadAllBytes(Path.Combine(recovery,"map-fixed-c2/prepare-envelope.json")))!.AsObject();
string envelopePath=Path.Combine(args[6],"single-map-envelope.json");
void WriteEnvelope()=>File.WriteAllText(envelopePath,envelope.ToJsonString(json));
WriteEnvelope();_=SourceSingleMapPopulationPreparation.Prepare(domain,defs,envelopePath,Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(envelopePath))).ToLowerInvariant());Check(true,"retained single-map valid control");
envelope["inputs"]!["fixedTasks"]=JsonSerializer.SerializeToNode(adapterConfig with{ResourceRoot="/not-retained/do-not-read"},json);WriteEnvelope();
try{_=SourceSingleMapPopulationPreparation.Prepare(domain,defs,envelopePath,Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(envelopePath))).ToLowerInvariant());throw new Exception("single-map task config accepted");}
catch(InvalidDataException e){Check(e.Message=="single_map_population_scope","retained single-map explicitly rejects tasks before missing task path");}
// Exercise the actual descriptor producer independently of native allocation.
var duplicateEnvelope=envelope.ToJsonString(json).Replace("\"fixedTasks\":", "\"fixedTasks\": null, \"fixedTasks\":",StringComparison.Ordinal);
File.WriteAllText(envelopePath,duplicateEnvelope);
try{_=SourceSingleMapPopulationPreparation.Prepare(domain,defs,envelopePath,Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(envelopePath))).ToLowerInvariant());throw new Exception("duplicate task config accepted");}
catch(InvalidDataException e){Check(e.Message=="source_world_duplicate_property","retained duplicate task property cannot hide an unretained source");}
int Produced(StarterStoryMobileV2Catalog? taskCatalog,SourceWorldStartup? source)
{
 var shell=(BusinessServer)RuntimeHelpers.GetUninitializedObject(typeof(BusinessServer));
 typeof(BusinessServer).GetField("_mobileTaskFlowV2Catalog",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(shell,taskCatalog);
 typeof(BusinessServer).GetField("_sourceWorldStartup",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(shell,source);
 var list=new List<MobileConfiguredSpawnDescriptor>();
 typeof(BusinessServer).GetMethod("CollectConfiguredTaskNpcDescriptors",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(shell,[list]);return list.Count;
}
Check(Produced(null,null)==0,"default producer emits no task fixture");
Check(Produced(tasks,null)==1,"legacy task profile still emits its original weapon fixture");
Check(Produced(null,baseStartup)==0,"readonly source producer unchanged");
Check(Produced(tasks,startup)==0,"explicit source adapter produces zero legacy task fixtures");
string save=Path.Combine(args[6],"save");
string[] flags=["--mobile-bootstrap-profile",SourceWorldWire.Profile,"--mobile-bootstrap-projection",args[4],"--mobile-source-world-config",configured,"--business-data",args[5],"--maps",args[1],"--data-dir",save,"--adventure-navigation",args[2],"--mobile-navigation",args[3],"--mobile-map","25","--mobile-source-fixed-tasks","1","--starter-story-data",args[7],"--ordinary-growth-data",args[8],"--ordinary-growth-experience-data",args[9]];
var options=MobileBootstrapLaunch.Parse(flags)!;Check(options.TaskFlowVersion==4&&options.EnableStarter261&&options.EnableManualLevelUp,"explicit closed launch tuple");
// Independent review: pure task-source rejection must precede all save files.
void CopySourceInput(string from,string to){foreach(string file in Directory.EnumerateFiles(from,"*",SearchOption.AllDirectories)){string path=Path.Combine(to,Path.GetRelativePath(from,file));Directory.CreateDirectory(Path.GetDirectoryName(path)!);File.Copy(file,path);}}
string wrongGrowth=Path.Combine(args[6],"changed-growth-input"),wrongExperience=Path.Combine(args[6],"changed-experience-input");
CopySourceInput(args[8],wrongGrowth);CopySourceInput(args[9],wrongExperience);
File.AppendAllText(Path.Combine(wrongGrowth,"script/global/playerloginin.lua"),"\n-- independent wrong source");
File.AppendAllText(Path.Combine(wrongExperience,"settings/uplevel.txt"),"\n");
var sourceSideEffects=new List<string>();
foreach(var invalid in new[]{
 (Name:"different-task-root",Task:args[7]+"/.",Growth:(string?)args[8],Experience:(string?)args[9]),
 (Name:"missing-task-directory",Task:Path.Combine(args[6],"missing-task-input"),Growth:(string?)args[8],Experience:(string?)args[9]),
 (Name:"missing-growth-root",Task:args[7],Growth:(string?)null,Experience:(string?)args[9]),
 (Name:"missing-experience-root",Task:args[7],Growth:(string?)args[8],Experience:(string?)null),
 (Name:"invalid-growth-directory",Task:args[7],Growth:(string?)Path.Combine(args[6],"missing-growth-input"),Experience:(string?)args[9]),
 (Name:"invalid-experience-directory",Task:args[7],Growth:(string?)args[8],Experience:(string?)Path.Combine(args[6],"missing-experience-input")),
 (Name:"changed-growth-source",Task:args[7],Growth:(string?)wrongGrowth,Experience:(string?)args[9]),
 (Name:"changed-experience-source",Task:args[7],Growth:(string?)args[8],Experience:(string?)wrongExperience)})
{
 string rejectedSave=Path.Combine(args[6],"rejected-"+invalid.Name);Exception? rejected=null;
 try{using var rejectedScope=BusinessServer.CreateUninitialized(new(args[5],rejectedSave,args[1],0,AdventureNavigationPath:args[2],StarterStoryRoot:invalid.Task,OrdinaryGrowthRoot:invalid.Growth,OrdinaryGrowthExperienceRoot:invalid.Experience,MobileBootstrap:options));}
 catch(Exception e) when(e is InvalidDataException or IOException or InvalidOperationException){rejected=e;}
 Check(rejected is not null,"direct source preflight rejects "+invalid.Name);
 bool clean=!Directory.Exists(rejectedSave);Console.WriteLine("PREFLIGHT "+invalid.Name+" clean="+clean+" error="+rejected!.Message);
 if(!clean)sourceSideEffects.Add(invalid.Name);
}
string changedTaskRoot=Path.Combine(args[6],"changed-task-input");CopySourceInput(args[7],changedTaskRoot);
string changedTaskConfig=Path.Combine(args[6],"changed-task-launch.json");
File.WriteAllBytes(changedTaskConfig,JsonSerializer.SerializeToUtf8Bytes(launch with{FixedTasks=adapterConfig with{ResourceRoot=changedTaskRoot}},json));
var changedStartup=SourceWorldStartup.Load(changedTaskConfig,args[1],args[2]);
File.AppendAllText(Path.Combine(changedTaskRoot,"original/settings/gtask/gtask_main.txt"),"\n");
string changedTaskSave=Path.Combine(args[6],"rejected-changed-task-catalog");bool changedTaskRejected=false;
try{using var rejectedScope=BusinessServer.CreateUninitialized(new(args[5],changedTaskSave,args[1],0,AdventureNavigationPath:args[2],StarterStoryRoot:changedTaskRoot,OrdinaryGrowthRoot:args[8],OrdinaryGrowthExperienceRoot:args[9],MobileBootstrap:options with{SourceWorld=changedStartup}));}
catch(InvalidDataException){changedTaskRejected=true;}
Check(changedTaskRejected&&!Directory.Exists(changedTaskSave),"direct changed task catalog rejects before save side effects");
Check(sourceSideEffects.Count==0,"direct source rejection zero save side effects: "+string.Join(",",sourceSideEffects));
if(args.Length==11&&args[10]=="--prepare-only"){Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,preparationOnly=true,hostInitialized=false}));return;}
// New task-only entry cannot repurpose readonly/text-only/single-map profiles.
foreach(bool textOnly in new[]{false,true})
{
 string controlLaunch=textOnly?Path.Combine(Directory.GetParent(recovery)!.FullName,"npc-fixed-text-preview/prepared-final/launch.json"):args[0];
 var controlStartup=SourceWorldStartup.Load(controlLaunch,args[1],args[2]);
 var controlOptions=options with{SourceWorld=controlStartup,EnableStarter261=false,EnableManualLevelUp=false,TaskFlowVersion=0,TaskExperienceRulesVersion=1};
 using var controlScope=BusinessServer.CreateUninitialized(new(args[5],Path.Combine(args[6],textOnly?"text-control":"readonly-control"),args[1],0,AdventureNavigationPath:args[2],MobileBootstrap:controlOptions),new TestClock());
 var control=controlScope.Initialize();try{
  try{control.InitializeSourceFixedTaskCoreForOfflineTransportTest();throw new Exception("readonly task Init accepted");}catch(InvalidOperationException e){Check(e.Message=="fixed_task_offline_core_scope","task-only entry rejects "+(textOnly?"text-only":"readonly"));}
  if(textOnly){control.InitializeMobileCoreForOfflineTransportTest();Check(control.Port==0,"legacy text-only offline entry still works");}
 }finally{control.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
var singleStartup=SourceSingleMapStartup.Load(domain,domain.Plan.Identity);
using(var singleScope=BusinessServer.CreateUninitialized(new(args[5],Path.Combine(args[6],"single-control"),args[1],0,MobileBootstrap:new(options.Projection,MobileMapId:singleStartup.Plan.Definition.MobileMapId,SingleMap:singleStartup))))
{
 var singleHost=singleScope.Initialize();try{try{singleHost.InitializeSourceFixedTaskCoreForOfflineTransportTest();throw new Exception("single-map task Init accepted");}catch(InvalidOperationException e){Check(e.Message=="fixed_task_offline_core_scope","task-only entry rejects single-map");}}finally{singleHost.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
// Actual Core.Init failure never becomes an admission to Attach, Start or Poll.
var brokenClock=new TestClock();using(var brokenScope=BusinessServer.CreateUninitialized(new(args[5],Path.Combine(args[6],"core-failure"),args[1],0,AdventureNavigationPath:args[2],StarterStoryRoot:args[7],OrdinaryGrowthRoot:args[8],OrdinaryGrowthExperienceRoot:args[9],MobileBootstrap:options),brokenClock))
{
 var broken=brokenScope.Initialize();var brokenRoots=((SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(broken)!).Entries.ToArray();
 try{brokenClock.FailTimestamp=true;try{broken.InitializeSourceFixedTaskCoreForOfflineTransportTest();throw new Exception("fault missed");}catch(InvalidOperationException e){Check(e.Message=="test_clock_init_fault","task-only Core.Init failure surfaces");}brokenClock.FailTimestamp=false;
  try{broken.PollMobileBootstrapOnce();throw new Exception("faulted poll accepted");}catch(InvalidOperationException e){Check(e.Message=="offline_mobile_core_faulted","faulted task Core cannot poll");}
  try{broken.InitializeSourceFixedTaskCoreForOfflineTransportTest();throw new Exception("faulted retry accepted");}catch(InvalidOperationException e){Check(e.Message=="fixed_task_offline_core_scope","faulted task Core cannot retry");}
  try{broken.StartAsync().GetAwaiter().GetResult();throw new Exception("faulted Start accepted");}catch(InvalidOperationException e){Check(e.Message=="business_initialization_incomplete"&&broken.Port==0,"faulted task Core cannot start listener");}
  var refused=BoundedDuplex.Pair();broken.AttachOwnedStreamAsync(refused.A).GetAwaiter().GetResult();Check(refused.A.Closed,"faulted task Core closes transferred transport");refused.B.Dispose();
 }finally{brokenClock.FailTimestamp=false;broken.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 Check(brokenRoots.Length==38&&brokenRoots.All(e=>!e.Creature.Live),"faulted task Core cleanup retires38 source roots");
}
// Inject after actual root allocation and prove cleanup retires every native owner.
string faultSave=Path.Combine(args[6],"init-failure");
using(var faultScope=BusinessServer.CreateUninitialized(new(args[5],faultSave,args[1],0,AdventureNavigationPath:args[2],StarterStoryRoot:args[7],OrdinaryGrowthRoot:args[8],OrdinaryGrowthExperienceRoot:args[9],MobileBootstrap:options),new TestClock()))
{
 var faultHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(faultScope)!;
 MobileOrdinaryMapEntry[] roots=[];Jianxia2.MobileWorldRegions.New_MobileWorldRegionSet? worlds=null;
 faultHost.SharedProfileFaultForTest=stage=>{if(stage!="after-bootstrap")return;var population=(SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(faultHost)!;roots=population.Entries.ToArray();worlds=(Jianxia2.MobileWorldRegions.New_MobileWorldRegionSet)typeof(BusinessServer).GetField("_mobileTypedWorlds",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(faultHost)!;throw new InvalidOperationException("task_test_initialize_fault");};
 try{faultScope.Initialize();throw new Exception("fault injection not reached");}catch(InvalidOperationException e){Check(e.Message=="task_test_initialize_fault","actual initialization fault surfaces");}
 faultHost.SharedProfileFaultForTest=null;faultScope.Dispose();faultScope.Dispose();
 Check(roots.Length==38&&roots.All(e=>!e.Creature.Live),"failed initialization retires all38 actual source roots");
 try{_=worlds!.Count;throw new Exception("worlds still live");}catch(InvalidOperationException e){Check(e.Message=="mobile_world_region_set_retired","failed initialization retires typed world owner");}
 using(var released=new FileStream(Path.Combine(faultSave,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))Check(released.CanWrite,"failed initialization releases actual exclusive Store lock without deleting marker");
}
var clock=new TestClock();using var initialization=BusinessServer.CreateUninitialized(new(args[5],save,args[1],0,AdventureNavigationPath:args[2],StarterStoryRoot:args[7],OrdinaryGrowthRoot:args[8],OrdinaryGrowthExperienceRoot:args[9],MobileBootstrap:options),clock);
var host=initialization.Initialize();
uint savedCharacter=0;long savedWeapon=0;
 AuthRequest? savedCredentials=null;SourceFixedTaskTarget? oldWorldTarget=null;
 var fixedInput=launch.FixedPopulation!;var fixedCatalog=SourceVisualCatalog.LoadForFixedPopulation(File.ReadAllBytes(fixedInput.VisualCatalogPath),File.ReadAllBytes(fixedInput.VisualEvidencePath),fixedInput.VisualEvidenceSha256);
 var fixedConfig=new SourceFixedClientConfiguration(startup.FixedPublicContract!,fixedCatalog);
 var dynamicCatalog=SourceVisualCatalog.LoadForFixedWorldV2(File.ReadAllBytes(launch.VisualCatalogPath),File.ReadAllBytes(launch.VisualEvidencePath),launch.VisualEvidenceSha256!);
 var dynamicConfig=new SourceNpcClientConfiguration(startup.PublicContract,dynamicCatalog,fixedConfig);
 var identity=new SourceFixedTaskAdapterIdentity(1,SourceFixedTaskContactCatalog.Profile,startup.FixedTaskContacts!.Identity,tasks.Identity,startup.Identity,fixedConfig.Identity);

try
{
 host.InitializeSourceFixedTaskCoreForOfflineTransportTest();Check(host.Port==0,"offline actual task-only Host no listener");
 try{host.InitializeSourceFixedTaskCoreForOfflineTransportTest();throw new Exception("duplicate Init accepted");}catch(InvalidOperationException e){Check(e.Message=="fixed_task_offline_core_scope","task offline Init one-shot");}
 try{host.StartAsync().GetAwaiter().GetResult();throw new Exception("offline Start accepted");}catch(InvalidOperationException e){Check(e.Message=="offline_mobile_core_cannot_start_listener"&&host.Port==0,"task offline Init prohibits listener");}
 using var client=new MobileBootstrapClient(monotonicMilliseconds:()=>clock.Milliseconds,unixMilliseconds:()=>clock.GetUtcNow().ToUnixTimeMilliseconds(),sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig,enableStarter261:true,enableManualLevelUp:true,taskFlowVersion:4,fixedTaskAdapter:identity);
 var pair=BoundedDuplex.Pair();var tap=new TaskTap(pair.A);Task run=host.AttachOwnedStreamAsync(tap);client.AttachOwnedStream(pair.B);
 void PumpUntil(Func<bool> done,string name){long until=Environment.TickCount64+30000;while(!done()){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception(name+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure);if(Environment.TickCount64>until)throw new Exception("timeout:"+name+":"+client.Phase+":"+client.Failure);Thread.Sleep(2);}}
 T Call<T>(ushort op,Versioned request){string id=client.SendControl(op,request);MobileControlReply? found=null;PumpUntil(()=>{while(client.ControlReplies.TryDequeue(out var reply)){if(reply.RequestId==id){found=reply;return true;}}return false;},"control "+op);return (T)(object)found!.Value;}
 var credentials=new AuthRequest{Username="tasks"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};
 savedCredentials=credentials;var registered=Call<AuthResult>(Op.AuthRegister,credentials);Check(registered.Success&&registered.FixedTaskAdapterAccepted?.Identity==identity,"actual independent adapter authentication");
 var creation=Call<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest,new EmptyRequest());var choice=creation.Choices.First();
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="原任务接线",AppearanceId=choice.AppearanceId,Gender=choice.Gender,PolicyId=creation.PolicyId,PolicyVersion=creation.PolicyVersion});Check(created.Accepted&&created.Saved,"fresh actual character");savedCharacter=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual selection");PumpUntil(()=>client.Phase==MobileBootstrapPhase.Loading,"load44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual ready45");
 PumpUntil(()=>client.Phase==MobileBootstrapPhase.InMap&&client.SourceFixedRoster?.IsCommitted==true&&client.SourceWorldRoster?.IsCommitted==true,"committed source rosters");
 Check(client.SourceFixedRoster!.Entries.Count()==38,"true38 fixed instances");
 SourceFixedTaskTarget? currentTarget=null;MobileRepeatedPathState? installedNavigationPath=null;
 void SelectAndWalk(string role)
 {
  var c=contacts.Bindings.Single(x=>x.NpcKey==role);var entry=client.SourceFixedRoster!.Entries.Single(e=>e.Instance.OriginIdentitySha256==c.OriginIdentitySha256);
  PumpUntil(()=>client.OrdinaryScope?.Registry.FindController(entry.Guid) is{Alive:true},"actual target82");
  var navigation=NavigationMesh.Load(args[2]);if(!ReferenceEquals(installedNavigationPath,client.RepeatedPath)){client.RepeatedPath!.SetNavigation(navigation);installedNavigationPath=client.RepeatedPath;}var origin=client.RepeatedPath!.Motion.Position;
  var route=navigation.FindPath(new(origin.X,0,origin.Z),new(entry.Instance.X,0,entry.Instance.Z))??throw new Exception("actual target unreachable");
  Console.WriteLine($"ACTUAL_ROUTE {role}: {origin.X},{origin.Z} -> {entry.Instance.X},{entry.Instance.Z} corners={route.Count}");
  foreach(var point in route){Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual movement queued");for(int i=0;i<12;i++){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();Thread.Sleep(2);}PumpUntil(()=>{client.AdvanceRepeated(.02);return client.RepeatedPath?.ActiveOperation is null;},"actual path");for(int i=0;i<4;i++){clock.Advance(20);host.PollMobileBootstrapOnce();client.Pump();Thread.Sleep(2);}}
  Check(client.TrySelectTaskFlowNpc(client.OrdinaryScope!.Registry.FindController(entry.Guid)!),"select exact source target "+role);
  currentTarget=new(identity,role,100,client.SourceFixedRoster.Instance.Raw,c.OriginIdentitySha256,c.TypedPlanIdentitySha256,c.TemplateIdentitySha256,entry.Guid.Raw,entry.Instance.Generation,client.SourceFixedRoster.WorldEpoch!,client.SourceFixedRoster.SelectionEpoch!.Value);
 }
 void AwaitTask(string label){PumpUntil(()=>client.Starter261.PendingOpcode is null,label);var r=client.Starter261.Reply;Check(r is{Accepted:true,Saved:true},label+":"+r?.Code);}
 void Open(){Check(client.TryRequestStarter261State(),"state queued");AwaitTask("state");Check(client.TryOpenStarter261(),"open queued");AwaitTask("open");Check(client.Starter261.Reply!.Menu is{SourceSpawnId:0,SourceEntryId:0,Target:not null},"target-aware menu never masquerades as legacy source UID");}
 void Task(int id,bool finish){Check(client.TryChooseTaskFlow(id,finish),$"task{id} queued {finish}");AwaitTask($"task{id} result {finish}");}
 SelectAndWalk("yesou");Open();Task(261,false);Task(261,true);Task(262,false);
 SelectAndWalk("weapons");Open();
 var liveStore=(BusinessStore)typeof(BusinessServer).GetField("_store",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 var beforeGrant=JsonSerializer.Serialize(liveStore.State.AdventurePlayers[created.CharacterId].Inventory,BusinessStore.Json);
 int beforeReceipts=liveStore.State.AdventurePlayers[created.CharacterId].MobileTaskFlow!.Receipts.Count;
 int finishFaultHits=0;
 liveStore.BeforeReplace=()=>{if(new System.Diagnostics.StackTrace().GetFrames().Any(f=>f.GetMethod()?.DeclaringType==typeof(StarterStoryService)&&f.GetMethod()?.Name=="Execute")){finishFaultHits++;throw new IOException("NEW fixed-task real Store replacement fault");}};
 try{Check(client.TryChooseTaskFlow(262,true),"262 faulted real Finish queued");PumpUntil(()=>client.Starter261.PendingOpcode is null,"faulted finish reply");Check(client.Starter261.Reply is{Accepted:false,Saved:false},"262 real Store save failure refused");}
 finally{liveStore.BeforeReplace=null;}
 Check(finishFaultHits==1,"fault reached exactly one real StarterStory transaction replacement");
 Check(beforeReceipts==liveStore.State.AdventurePlayers[created.CharacterId].MobileTaskFlow!.Receipts.Count&&beforeGrant==JsonSerializer.Serialize(liveStore.State.AdventurePlayers[created.CharacterId].Inventory,BusinessStore.Json),"failed Finish preserves inventory/history exactly");
 Open();Task(262,true);
 var item=client.Starter261.Reply!.State!.Items.Single(i=>i.Genre==0&&i.Detail==0&&i.Particular==10015);Check(item.EquipmentSlot==0,"real262 original source weapon initially in bag");savedWeapon=item.InstanceId;
 // Adversarial live-state component cases use actual authenticated menu/root and
 // canonical Store objects under the Host gate. No mutation is saved or emitted.
 for(int idle=0;idle<4;idle++){clock.Advance(250);host.PollMobileBootstrapOnce();client.Pump();Thread.Sleep(2);}
 var gate=typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
 lock(gate)
 {
  var peers=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_peers",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  var owner=(long)peers.Keys.Cast<object>().Single();var peer=peers[owner]!;
  var held=peer.GetType().GetField("FixedTaskMenu",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(peer)!;
  var caller=new StarterStoryCaller(created.CharacterId,client.Starter261.Reply!.State!.Generation,credentials.Username,owner);
  var resolve=typeof(BusinessServer).GetMethod("ResolveSourceFixedTask",BindingFlags.Instance|BindingFlags.NonPublic)!;
  var validMenu=typeof(BusinessServer).GetMethod("CurrentFixedTaskMenu",BindingFlags.Instance|BindingFlags.NonPublic)!;
  bool Current(){var live=resolve.Invoke(host,[peer,currentTarget!]);return (bool)validMenu.Invoke(host,[peer,caller,held,live])!;}
  var p=liveStore.State.AdventurePlayers[created.CharacterId];var a=liveStore.State.Gameplay.Actors[created.CharacterId];
  long issued=(long)held.GetType().GetProperty("Revision")!.GetValue(held)!;
  long issuedMetric=(long)held.GetType().GetProperty("MetricRevision")!.GetValue(held)!;
  long metricNow=liveStore.State.MobileMetricRecords[created.CharacterId].Revision;
  Check(p.Revision>issued&&p.Revision-issued==metricNow-issuedMetric,"actual idle advances only equal player and metric revision deltas");
  Check(Current(),"actual current menu remains valid after idle metric bookkeeping");
  var legacyService=(StarterStoryService)typeof(BusinessServer).GetField("_starterStory",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  long originalRevision=p.Revision;int originalReceipts=p.MobileTaskFlow!.Receipts.Count;
  var legacyAttempt=legacyService.Accept(caller,"yesou",261,p.Revision);
  Check(!legacyAttempt.Accepted&&legacyAttempt.Code=="starter_npc_contact_required"&&p.Revision==originalRevision&&p.MobileTaskFlow.Receipts.Count==originalReceipts,"legacy null-proof service retains original fixture coordinate gate at real source NPC:"+legacyAttempt.Code+":"+legacyService.CanContact(p.Position,"yesou"));
  void Tamper(Action change,Action restore,string label){change();try{Check(!Current(),"live menu rejects "+label);}finally{restore();}Check(Current(),"exact restored menu control "+label);}
  int bag=p.Inventory.BagSlots.IndexOf(item.InstanceId),empty=p.Inventory.BagSlots.IndexOf(0);
  Tamper(()=>{p.Inventory.BagSlots[bag]=0;p.Inventory.BagSlots[empty]=item.InstanceId;},()=>{p.Inventory.BagSlots[empty]=0;p.Inventory.BagSlots[bag]=item.InstanceId;},"actual bag location change");
  Tamper(()=>{p.Inventory.BagSlots[bag]=0;p.Inventory.Equipment.Add(2,item.InstanceId);},()=>{p.Inventory.Equipment.Remove(2);p.Inventory.BagSlots[bag]=item.InstanceId;},"actual equipment location change");
  int key=p.Tasks.Keys.First();long oldTask=p.Tasks[key];Tamper(()=>p.Tasks[key]=oldTask+1,()=>p.Tasks[key]=oldTask,"actual task variable change");
  long oldActor=a.Revision;Tamper(()=>a.Revision=oldActor+1,()=>a.Revision=oldActor,"actual actor revision change");
  int route=p.Route;Tamper(()=>p.Route=route+1,()=>p.Route=route,"actual route prerequisite change");
  long oldRevision=p.Revision;Tamper(()=>p.Revision=oldRevision+1,()=>p.Revision=oldRevision,"unaccounted player revision advance");
 }
 Check(client.TryEquipTaskItem(item.InstanceId,true),"real task inventory equip queued");AwaitTask("real task item equipped");
 Open();Task(263,false);Task(263,true);
 Check(client.Starter261.Reply!.State!.Tasks.Where(t=>t.TaskId is>=261 and<=263).All(t=>t.Completed),"actual261263 chain completed");
 Check(client.Starter261.Reply.State.TaskItemReceipts!.Count>0&&client.Starter261.Reply.State.TaskEquipmentReceipts!.Count>0,"original Store item and equipment receipts present");
 Jianxia2.Shared.StarterStoryReply Raw(MobileTaskFlowRequest r,ushort opcode){while(tap.Replies.TryDequeue(out _)){}client.Connection.SendPacketAsync(new(opcode,WireJson.Encode(r))).GetAwaiter().GetResult();Jianxia2.Shared.StarterStoryReply? response=null;long deadline=Environment.TickCount64+10000;
 // Hostile raw sender intentionally does not pass forged-target replies through
 // the trusted facade's pending-response validator. Observe unchanged real output.
 while(response is null){clock.Advance(20);host.PollMobileBootstrapOnce();while(tap.Replies.TryDequeue(out var v)){if(v.RequestId==r.RequestId)response=v;}if(Environment.TickCount64>deadline)throw new Exception("raw refusal timeout");Thread.Sleep(2);}return response;}
 oldWorldTarget=currentTarget;var current=client.Starter261.Reply!;var valid=new MobileTaskFlowRequest{RequestId=Guid.NewGuid().ToString("N"),TaskFlowVersion=4,CatalogIdentity=tasks.Identity,NpcKey="weapons",Target=currentTarget,TaskId=263,Session=current.Menu!.Session,ExpectedRevision=current.Menu.Revision};
 Check(!Raw(valid,StarterStoryOp.Finish).Accepted,"duplicate Finish no grant");
 foreach(var bad in new[]{currentTarget! with{SelectionEpoch=currentTarget!.SelectionEpoch+1},currentTarget! with{WorldEpoch=Guid.NewGuid().ToString("N")},currentTarget! with{RootGeneration=currentTarget!.RootGeneration+1},currentTarget! with{OriginIdentitySha256=new string('0',64)}})
  Check(!Raw(valid with{RequestId=Guid.NewGuid().ToString("N"),Target=bad},StarterStoryOp.StateRequest).Accepted,"wrong target lease denied");
 foreach(int id in Enumerable.Range(264,4))Check(!Raw(valid with{RequestId=Guid.NewGuid().ToString("N"),TaskId=id},StarterStoryOp.Accept).Accepted,"future task denied "+id);
 client.Disconnect();long until=Environment.TickCount64+5000;while(!run.IsCompleted&&Environment.TickCount64<until){clock.Advance(20);host.PollMobileBootstrapOnce();Thread.Sleep(2);}run.GetAwaiter().GetResult();
 Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,actualHostAndFacade=true,listenerOpened=false,guiRun=false,save,configuration=configured}));
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
clock.Advance(1000); // Preserve monotonic simulated wall time across the new Host.
using(var reopenScope=BusinessServer.CreateUninitialized(new(args[5],save,args[1],0,AdventureNavigationPath:args[2],StarterStoryRoot:args[7],OrdinaryGrowthRoot:args[8],OrdinaryGrowthExperienceRoot:args[9],MobileBootstrap:options),clock))
{
 var reopened=reopenScope.Initialize();try{
  var store=(BusinessStore)typeof(BusinessServer).GetField("_store",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(reopened)!;
  var player=store.State.AdventurePlayers[savedCharacter];
  Check(player.MobileTaskFlow!.Receipts.Count==6&&player.MobileTaskFlow.Receipts.Count(r=>r.Finish)==3,"cold reopen retains exactly six task transitions and three finishes");
  Check(player.Inventory.Items.ContainsKey(savedWeapon)&&player.Inventory.Equipment.GetValueOrDefault(2)==savedWeapon&&player.MobileTaskFlow.EquipmentReceipts.Count==1,"cold reopen retains exact owned source weapon equipment");
  reopened.InitializeSourceFixedTaskCoreForOfflineTransportTest();
  using var coldClient=new MobileBootstrapClient(monotonicMilliseconds:()=>clock.Milliseconds,unixMilliseconds:()=>clock.GetUtcNow().ToUnixTimeMilliseconds(),sourceWorldConfiguration:dynamicConfig,sourceFixedConfiguration:fixedConfig,enableStarter261:true,enableManualLevelUp:true,taskFlowVersion:4,fixedTaskAdapter:identity);
  var coldPair=BoundedDuplex.Pair();var coldTap=new TaskTap(coldPair.A);var coldRun=reopened.AttachOwnedStreamAsync(coldTap);coldClient.AttachOwnedStream(coldPair.B);
  void ColdPump(Func<bool> done){long deadline=Environment.TickCount64+30000;while(!done()){clock.Advance(20);reopened.PollMobileBootstrapOnce();coldClient.Pump();if(coldClient.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)throw new Exception("cold client:"+coldClient.Failure);if(Environment.TickCount64>deadline)throw new Exception("cold timeout");Thread.Sleep(2);}}
  T ColdCall<T>(ushort op,Versioned request){string id=coldClient.SendControl(op,request);MobileControlReply? found=null;ColdPump(()=>{while(coldClient.ControlReplies.TryDequeue(out var r))if(r.RequestId==id){found=r;return true;}return false;});return (T)(object)found!.Value;}
  Check(ColdCall<AuthResult>(Op.AuthLogin,savedCredentials!).Success,"cold new Host authenticates same owner");
  Check(ColdCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=savedCharacter}).Success,"cold selects persisted character");
  ColdPump(()=>coldClient.Phase==MobileBootstrapPhase.Loading);Check(coldClient.CompleteMapLoad(coldClient.ScopeEpoch),"cold ready45");
  ColdPump(()=>coldClient.Phase==MobileBootstrapPhase.InMap&&coldClient.SourceFixedRoster?.IsCommitted==true);
  var selected=contacts.Bindings.Single(c=>c.NpcKey=="weapons");var replacement=coldClient.SourceFixedRoster!.Entries.Single(e=>e.Instance.OriginIdentitySha256==selected.OriginIdentitySha256);
  ColdPump(()=>coldClient.OrdinaryScope?.Registry.FindController(replacement.Guid) is{Alive:true});
  Check(coldClient.SourceFixedRoster.WorldEpoch!=oldWorldTarget!.WorldEpoch,"actual same source NPC recreated in new Host world epoch");
  Check(coldClient.TrySelectTaskFlowNpc(coldClient.OrdinaryScope!.Registry.FindController(replacement.Guid)!),"actual new exact source root selectable");
  Check(coldClient.TryRequestStarter261State(),"cold current root state queued");ColdPump(()=>coldClient.Starter261.PendingOpcode is null);
  Check(coldClient.Starter261.Reply is{Accepted:true},"cold current exact root authorized");
  while(coldTap.Replies.TryDequeue(out _)){}
  var staleRequest=new MobileTaskFlowRequest{RequestId=Guid.NewGuid().ToString("N"),TaskFlowVersion=4,CatalogIdentity=tasks.Identity,NpcKey="weapons",Target=oldWorldTarget};
  coldClient.Connection.SendPacketAsync(new(StarterStoryOp.StateRequest,WireJson.Encode(staleRequest))).GetAwaiter().GetResult();
  Jianxia2.Shared.StarterStoryReply? staleReply=null;long staleDeadline=Environment.TickCount64+10000;
  while(staleReply is null){clock.Advance(20);reopened.PollMobileBootstrapOnce();while(coldTap.Replies.TryDequeue(out var r))if(r.RequestId==staleRequest.RequestId)staleReply=r;if(Environment.TickCount64>staleDeadline)throw new Exception("cold stale refusal timeout");Thread.Sleep(2);}
  Check(!staleReply.Accepted,"previous actual source root target rejected after Host reincarnation");
  coldClient.Disconnect();long closeDeadline=Environment.TickCount64+5000;while(!coldRun.IsCompleted&&Environment.TickCount64<closeDeadline){clock.Advance(20);reopened.PollMobileBootstrapOnce();Thread.Sleep(2);}coldRun.GetAwaiter().GetResult();

 }finally{reopened.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,coldReopen=true,listenerOpened=false,guiRun=false}));

sealed class TaskTap(Stream inner):Stream
{
 internal readonly ConcurrentQueue<Jianxia2.Shared.StarterStoryReply> Replies=new();
 public override bool CanRead=>inner.CanRead;public override bool CanWrite=>inner.CanWrite;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override ValueTask<int> ReadAsync(Memory<byte> b,CancellationToken token=default)=>inner.ReadAsync(b,token);
 public override async ValueTask WriteAsync(ReadOnlyMemory<byte> b,CancellationToken token=default){await inner.WriteAsync(b,token);if(b.Length>=4&&BinaryPrimitives.ReadUInt16LittleEndian(b.Span[2..])==StarterStoryOp.Reply){using var copy=new MemoryStream(b.ToArray());var frame=await FrameCodec.ReadAsync(copy,token)??throw new Exception("missing frame");if(Replies.Count>=128)throw new IOException("observation budget");Replies.Enqueue(WireJson.Decode<Jianxia2.Shared.StarterStoryReply>(frame.Payload));}}
 protected override void Dispose(bool disposing){if(disposing)inner.Dispose();base.Dispose(disposing);}public override int Read(byte[] b,int o,int c)=>inner.Read(b,o,c);public override void Write(byte[] b,int o,int c)=>WriteAsync(b.AsMemory(o,c)).AsTask().GetAwaiter().GetResult();public override void Flush()=>inner.Flush();public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long v)=>throw new NotSupportedException();
}
