using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;uint aId=0,bId=0;const bool aDisconnected=false;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:false);
using var a=Client();using var b=Client();
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableMultiCornerPath:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:false));
var host=new BusinessServer(options,clock);
host.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);
object Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
object Gate()=>Field("_gate");
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual(uint id)
{lock(Gate()){var o=owners[id];if(!o.Registry.IsLive(o.Handle))throw new Exception("actual handle retired");return(o.Registry.CaptureMetric(o.Handle).State,o.Registry.InspectMetricQueue(o.Handle),o.Registry.IsMetricSpatialTransferReady(o.Handle));}}
bool Idle(uint id){var x=Actual(id);return !x.State.Moving&&x.Queue.PendingCount==0&&x.Queue.RouteToken is null&&x.Ready;}
void Until(Func<bool> done,string label,bool frozen=false,int seconds=25)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  if(!frozen){clock.Advance(56);}host.PollMobileBootstrapOnce();a.Pump();b.Pump();
  if(!frozen){a.AdvanceRepeated(.056);b.AdvanceRepeated(.056);}
  if(a.Phase==MobileBootstrapPhase.Failed||b.Phase==MobileBootstrapPhase.Failed||(!aDisconnected&&aId!=0&&a.Phase==MobileBootstrapPhase.Disconnected)||bId!=0&&b.Phase==MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":A="+a.Phase+":"+a.Failure+":"+a.CombatPractice.Error+":B="+b.Phase+":"+b.Failure+":"+b.CombatPractice.Error+":host="+host.MobileAdmissionDiagnostics);
  if(done())return;Thread.Sleep(1);
 }
}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request,bool frozen=false)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op,frozen);return value!;}
void Enter(MobileBootstrapClient c)
{Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"actual45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"82/56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.EnteredMap!.InstanceGuid.MapId==8?west:east));Until(()=>c.RepeatedPath.CanClick&&c.MovementWritesCompleted,"actual57 ready");}
void Walk(MobileBootstrapClient c,uint id,float x,float z,bool portal=false)
{
 var path=c.RepeatedPath!;uint map=c.EnteredMap!.InstanceGuid.MapId;string file=map==8?west:east;
 var nav=NavigationMesh.Load(file);var metricNav=MetricNavigation.Load(file,MobileMapDefinition.Resolve(map,true));var before=Actual(id);
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("navigation path absent");
 Check(Idle(id)&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 validated from actual origin");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[id];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(c.RequestRepeatedPath(new(x,0,z)),"actual original47 whole route");
 if(portal){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal43/44",seconds:60);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"actual portal idle/FIFO gate");return;}
 Until(()=>c.MovementWritesCompleted&&Actual(id).Queue.LastToken>=walkToken,"47 queued",seconds:60);
 Until(()=>!path.Motion.Moving&&c.MovementWritesCompleted&&Actual(id).Queue.LastToken>walkToken&&Idle(id),"original49 actual stop token/idle/empty FIFO",seconds:60);
 Console.WriteLine($"ROUTE actor={id} map={map} points={route.Count} actual={Actual(id).State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual(id).State.Position,new(x,z)):R}");
}
void Story(MobileBootstrapClient c,Func<bool> request)
{Check(request(),"actual261 request");Until(()=>c.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"261 result");Check(c.Starter261.Reply is{Accepted:true,Saved:true},"261 saved");}
string aUser="retirea"+Guid.NewGuid().ToString("N")[..10],aPassword=Guid.NewGuid().ToString("N");
uint Create(MobileBootstrapClient c,int port,string name,string user,string password)
{
 Check(c.ConnectAsync("127.0.0.1",port).GetAwaiter().GetResult(),"actual TCP");
 Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username=user,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh actual role");uint id=created.CharacterId;
 Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"actual select");Enter(c);
 Walk(c,id,74.4160003662f,79.4822998047f);
 var elder=host.CaptureOrdinaryCreature(25,24849);Check(MetricPoint.Distance(Actual(id).State.Position,new(elder.Position.X,elder.Position.Z))<=2,"actual elder contact2m");
 Story(c,c.TryRequestStarter261State);Story(c,c.TryOpenStarter261);
 var service=(StarterStoryService)Field("_starterStory");
 var catalogField=typeof(StarterStoryService).GetField("catalog",BindingFlags.NonPublic|BindingFlags.Instance)!;
 var original=(StarterStoryCatalog)catalogField.GetValue(service)!;
 var json=JsonNode.Parse(File.ReadAllText(Path.Combine(args[5],"first-slice-source-contract.json")))!;
 json["conditions"]!.AsArray().Single(x=>x!["cells"]![0]!.GetValue<string>()=="296")!["cells"]![2]="2";
 var definitions=original.Definitions.ToDictionary(x=>x.Key,x=>x.Value);
 definitions[261]=definitions[261] with{Conditions=StarterStoryConditionRules.Compile("296&303&822","",JsonSerializer.SerializeToElement(json["conditions"]))};
 var fixture=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{definitions,null,null,null});
 // Test-only substitution after production source verification. No production override is exposed.
 lock(Gate())catalogField.SetValue(service,fixture);
 string beforeTasks=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[id].Tasks);
 long beforeExperience=host.Store.State.AdventurePlayers[id].Experience;
 Check(c.TryAcceptStarter261(),"real Mobile261 configured accept request");
 Until(()=>c.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"configured denied",frozen:true);
 Check(c.Starter261.Reply is{Accepted:false,Code:"starter_prerequisite"},"Mobile261 consumes configured minimum2");
 Check(JsonSerializer.Serialize(host.Store.State.AdventurePlayers[id].Tasks)==beforeTasks&&host.Store.State.AdventurePlayers[id].Experience==beforeExperience,"Mobile rejection preserves all quest variables and experience (bookkeeping revision may advance)");
 lock(Gate())catalogField.SetValue(service,original);
 Story(c,c.TryRequestStarter261State);Story(c,c.TryOpenStarter261);
 // A same-shape source-identity fixture cannot exceed legacy wire/save IDs.
 var sameShape=original.Definitions.ToDictionary(x=>x.Key,x=>x.Value);
 sameShape[262]=sameShape[261] with{Id=262};
 var shapeFixture=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{sameShape,null,null,null});
 lock(Gate())catalogField.SetValue(service,shapeFixture);
 Check(service.MobileTaskCapability(262,out _)=="mobile_starter_legacy_task_domain","same-shape trusted262 fails request capability before store");
 Story(c,c.TryRequestStarter261State);Story(c,c.TryOpenStarter261);
 Check(c.Starter261.Reply!.State!.Tasks.Select(t=>t.TaskId).SequenceEqual(new[]{261})&&c.Starter261.Reply.Menu!.Tasks.Select(t=>t.TaskId).SequenceEqual(new[]{261}),"actual Mobile state and menu never transmit compatible but unrepresentable262");
 lock(Gate())catalogField.SetValue(service,original);
 // Test-only valid ordinary source amount outside the unchanged Mobile10 profile.
 var rewardJson=JsonNode.Parse(File.ReadAllText(Path.Combine(args[5],"first-slice-source-contract.json")))!;
 rewardJson["actionsAndRewards"]!.AsArray().Single(x=>x!["cells"]![0]!.GetValue<string>()=="243")!["cells"]![2]="20";
 var changed=original.Definitions.ToDictionary(x=>x.Key,x=>x.Value);
 changed[261]=changed[261] with{Actions=StarterStoryActionRules.Compile("241","243&964",JsonSerializer.SerializeToElement(rewardJson["actionsAndRewards"]))};
 var rewardFixture=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{changed,null,null,null});
 lock(Gate())catalogField.SetValue(service,rewardFixture);
 beforeTasks=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[id].Tasks);beforeExperience=host.Store.State.AdventurePlayers[id].Experience;
 Check(c.TryAcceptStarter261(),"actual Mobile request with unsupported reward fixture");
 Until(()=>c.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"reward capability rejected",frozen:true);
 Check(c.Starter261.Reply is{Accepted:false,Code:"mobile_starter_reward_capability"},"Mobile rejects source20 capability before accept transaction");
 Check(JsonSerializer.Serialize(host.Store.State.AdventurePlayers[id].Tasks)==beforeTasks&&host.Store.State.AdventurePlayers[id].Experience==beforeExperience,"capability rejection leaves all task variables and EXP unchanged");
 Check(c.Starter261.Reply!.State!.Tasks.Single().AcceptCode=="mobile_starter_reward_capability"&&!c.Starter261.Reply.State.Tasks.Single().CanAccept,"disabled task remains protocol-valid and reports exact reason");
 lock(Gate())catalogField.SetValue(service,original);
 Story(c,c.TryRequestStarter261State);Story(c,c.TryOpenStarter261);Story(c,c.TryAcceptStarter261);Story(c,c.TryFinishStarter261);
 Check(host.Store.State.AdventurePlayers[id].Experience==10,"current Mobile original10EXP unchanged");
 Check(!c.TryFinishStarter261()&&host.Store.State.AdventurePlayers[id].Experience==10,"client rejects completed Mobile task without reward");
 Story(c,c.TryCloseStarter261);return id;
}
try {
 host.StartAsync().GetAwaiter().GetResult();
 aId=Create(a,host.Port,"条件验证",aUser,aPassword);
 Check(aId>0,"actual creation and current entry complete");

} finally {host.DisposeAsync().AsTask().GetAwaiter().GetResult();}

var cold=new BusinessServer(options,new TestClock());
try {
 var player=cold.Store.State.AdventurePlayers[aId];
 Check(player.Experience==10&&player.Tasks[3359]==1,"cold actual Host keeps original Mobile10 reward and accept counter");
 Check((player.Tasks[StarterStoryPolicy.CompletionVariable(261)]&StarterStoryPolicy.CompletionMask(261))!=0,"cold actual Host keeps261 completion");
 Console.WriteLine($"FINALPASS {checks} actual Mobile261 conditions and cold Host checks");
 File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,assertions=checks}));
} finally {cold.DisposeAsync().AsTask().GetAwaiter().GetResult();}
