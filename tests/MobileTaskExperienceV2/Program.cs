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
void VerifySymbols(string dll,string pdb)
{
 using var pe=new System.Reflection.PortableExecutable.PEReader(File.OpenRead(dll));
 var entry=pe.ReadDebugDirectory().Single(x=>x.Type==System.Reflection.PortableExecutable.DebugDirectoryEntryType.CodeView);
 var codeView=pe.ReadCodeViewDebugDirectoryData(entry);
 using var provider=System.Reflection.Metadata.MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));
 var id=new System.Reflection.Metadata.BlobContentId(provider.GetMetadataReader().DebugMetadataHeader!.Id);
 if(codeView.Guid!=id.Guid||entry.Stamp!=id.Stamp)throw new InvalidDataException("DLL_PDB_IDENTITY_MISMATCH "+Path.GetFileName(dll));
 Console.WriteLine("PDB_MATCH "+Path.GetFileName(dll)+" "+id.Guid+" "+id.Stamp+" "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(pdb))).ToLowerInvariant());
}
if(args.Length==3&&args[0]=="symbols"){VerifySymbols(args[1],args[2]);return;}
if(args.Length is not(6 or 7))throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
bool production=args.Length==7&&args[6]=="production";
int checks=0;uint aId=0,bId=0;const bool aDisconnected=false;
foreach(var assembly in new[]{typeof(MobileBootstrapClient).Assembly,typeof(MobileTaskFlowContract).Assembly,typeof(BusinessServer).Assembly}){
 string file=assembly.Location;VerifySymbols(file,Path.ChangeExtension(file,".pdb"));string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant();
 Console.WriteLine("RUNTIME_ASSEMBLY "+assembly.GetName().Name+" "+hash+" "+file);
 string? expected=Environment.GetEnvironmentVariable(assembly.GetName().Name=="Jianxia2.Client"?"FROZEN261_CLIENT_SHA":assembly.GetName().Name=="Jianxia2.Shared"?"FROZEN261_SHARED_SHA":"CANDIDATE262_HOST_SHA");
 if(expected is null||hash!=expected)throw new Exception("runtime binary identity mismatch "+assembly.GetName().Name);
}
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
MobileBootstrapClient Client()=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:false,taskFlowVersion:MobileTaskFlowContract.Version);
using var a=Client();using var b=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableMultiCornerPath:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:false,TaskFlowVersion:MobileTaskFlowContract.Version,TaskExperienceRulesVersion:2));
var source=StarterStoryMobileV2Catalog.Load(args[5],2);
const string fixtureIdentity="TEST-ONLY-NEW-positive-experience-rules2-262-37EXP-not-original-GS";
var defs=source.Story.Definitions.ToDictionary(x=>x.Key,x=>x.Value with{SourceRuleIdentity=fixtureIdentity});
StarterStoryActionRules Actions(int reward)=> (StarterStoryActionRules)typeof(StarterStoryActionRules).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object[]{defs[261].Actions!.Accept.ToArray(),defs[261].Actions!.Finish.Select(x=>x.Kind==StarterStoryActionKind.Experience?x with{Amount=reward}:x).ToArray()});
var conditions=(StarterStoryConditionRules)typeof(StarterStoryConditionRules).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object[]{new[]{new StarterStoryCondition(1,StarterStoryConditionKind.PreviousTaskComplete)},Array.Empty<StarterStoryCondition>()});
defs[262]=defs[261] with{Id=262,Name="TEST ONLY task262 source-mechanism EXP37",Conditions=conditions,Actions=Actions(37)};
defs[263]=defs[261] with{Id=263,Actions=Actions(0)};
var story=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{defs,null,null,null});
var fixture=production?source:new StarterStoryMobileV2Catalog(story,fixtureIdentity,source.Storage,source.ActiveSlots,2);
Check(fixture.Capability(261)==""&&(production?fixture.Capability(262)!="":fixture.Capability(262)==""),"production source or independent test capabilities");
if(!production)Check(fixture.Capability(263)=="mobile_task_v2_experience_unsupported","zero award explicitly unsupported before mutation");
if(!production){
 var alternateDefs=defs.ToDictionary(x=>x.Key,x=>x.Value);alternateDefs[262]=alternateDefs[262] with{Actions=Actions(40)};
 var alternateStory=(StarterStoryCatalog)typeof(StarterStoryCatalog).GetConstructors(BindingFlags.NonPublic|BindingFlags.Instance).Single().Invoke(new object?[]{alternateDefs,null,null,null});
 var alternate=new StarterStoryMobileV2Catalog(alternateStory,fixtureIdentity,source.Storage,source.ActiveSlots,2);
 Check(alternate.ExperienceDomain.Maximum==50&&alternate.ExperienceDomain.Quantum==10&&alternate.Identity!=fixture.Identity,"supported config reward40 automatically changes trusted budget and identity");
}
checks+=ExperienceCatalogSafety.Run(source,args[5]);
var host=production?new BusinessServer(options,clock):new BusinessServer(options,clock,fixture);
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

void Snapshot(string name)
{
 string path=Path.Combine(output,name);Directory.CreateDirectory(path);
 foreach(string f in Directory.GetFiles(save).Where(f=>!f.EndsWith(".lock")))File.Copy(f,Path.Combine(path,Path.GetFileName(f)));
}
try {
 host.StartAsync().GetAwaiter().GetResult();
 Check(b.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"legacy client actual TCP");
 var stateBefore=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
 var denied=Call<AuthResult>(b,Op.AuthRegister,new AuthRequest{Username="oldclient",Password="temporary-test-pass"});
 Check(!denied.Success&&host.Store.State.Accounts.Count==0,"legacy version rejected before account creation");
 Check(stateBefore.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"legacy auth rejection no disk write");
 Check(a.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP");
 var auth=Call<AuthResult>(a,Op.AuthRegister,new AuthRequest{Username=aUser,Password=aPassword});
 Check(auth.Success&&auth.TaskFlowVersionAccepted==2&&auth.TaskFlowCatalogIdentity==fixture.Identity,"actual v2 authentication identity");
 Snapshot("registered-zero-role-v2");
 checks+=TaskFlowSafety.Run(Client,auth,fixture.ExperienceDomain);
 var created=Call<AdventureCreateResult>(a,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="配置任务二",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh v2 actual role");aId=created.CharacterId;
 var empty=host.Store.State.AdventurePlayers[aId];
 Check(empty.MobileTaskFlow is{Receipts.Count:0}&&empty.Experience==0,"new v2 empty history before first task");Snapshot("empty-v2");
 Check(Call<ActionResult>(a,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}).Success,"actual select");Enter(a);
 Walk(a,aId,74.4160003662f,79.4822998047f);
 Story(a,a.TryRequestStarter261State);Story(a,a.TryOpenStarter261);
 Check(a.Starter261.Reply!.State!.Tasks.Count==3&&a.Starter261.Reply.Menu!.Tasks.Any(t=>t.TaskId==262),"real Mobile state and menu carry different-ID262");
 if(!production)Check(a.Starter261.Reply.Menu!.Tasks.Single(t=>t.TaskId==262) is{CanAccept:false,AcceptCode:"starter_prerequisite"},"previous-task condition derived before accept");
 string before=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId].Tasks);int receipts=host.Store.State.AdventurePlayers[aId].MobileTaskFlow!.Receipts.Count;
 Check(!a.TryChooseTaskFlow(262,false),"production client refuses disabled prerequisite");
 // Raw current-context request proves server independently rejects; no client gate bypass in production.
 var menu=a.Starter261.Reply!.Menu!;
 
 Check(before==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId].Tasks)&&receipts==0,"prerequisite no task/reward mutation");
 string rawId="negative-prerequisite";
 var raw=new MobileTaskFlowRequest{RequestId=rawId,TaskFlowVersion=2,CatalogIdentity=fixture.Identity,TaskId=262,Session=menu.Session,ExpectedRevision=menu.Revision};
 for(int settle=0;settle<40;settle++){host.PollMobileBootstrapOnce();a.Pump();b.Pump();Thread.Sleep(1);}
 var beforeNegative=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
 var sending=typeof(MobileBootstrapClient).GetField("_starter261Sending",BindingFlags.NonPublic|BindingFlags.Instance)!;
 sending.SetValue(a,true);try{rawId=a.SendControl(StarterStoryOp.Accept,raw);}finally{sending.SetValue(a,false);}
 Jianxia2.Shared.StarterStoryReply? deniedTask=null;
 Until(()=>{while(a.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==rawId)deniedTask=(Jianxia2.Shared.StarterStoryReply)reply.Value;return deniedTask is not null;},"server negative prerequisite",frozen:true);
 Check(deniedTask is{Accepted:false}&&deniedTask.Code==(production?fixture.Capability(262):"starter_prerequisite"),"server independently rejects unsupported/prerequisite request");
 File.WriteAllBytes(Path.Combine(output,"before-negative.json"),beforeNegative);File.Copy(Path.Combine(save,"business-world.json"),Path.Combine(output,"after-negative.json"));
 Check(beforeNegative.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"server negative request preserves exact save bytes");
 Story(a,a.TryRequestStarter261State);Story(a,a.TryOpenStarter261);
 Story(a,()=>a.TryChooseTaskFlow(261,false));Story(a,()=>a.TryChooseTaskFlow(261,true));
 Check(host.Store.State.AdventurePlayers[aId].Experience==10,"v2 original261 reward10");
 if(!production){
 Story(a,()=>a.TryChooseTaskFlow(262,false));
 for(int settle=0;settle<40;settle++){host.PollMobileBootstrapOnce();a.Pump();b.Pump();Thread.Sleep(1);}
 var atomicBefore=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
 var atomicState=JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]);bool injected=false;
 host.Store.BeforeReplace=()=>{if(typeof(BusinessServer).GetField("_mobileGrowthLease",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)is not null){injected=true;throw new IOException("TEST_ONLY_before_replace");}};
 try {Check(a.TryChooseTaskFlow(262,true),"actual reward request with storage fault");Until(()=>a.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"atomic failure reply",frozen:true);}
 finally {host.Store.BeforeReplace=null;}
 Check(injected&&a.Starter261.Reply is{Accepted:false},"storage failure rejects whole reward");
 Check(atomicBefore.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json")))&&atomicState==JsonSerializer.Serialize(host.Store.State.AdventurePlayers[aId]),"storage failure preserves exact disk and task/EXP state");
 Story(a,()=>a.TryChooseTaskFlow(262,true));
 var player=host.Store.State.AdventurePlayers[aId];
 Check(a.TaskFlowDomain==new MobileTaskFlowExperienceDomain(1,47),"actual frozen261 client received source GCD1 budget47");
 Check(player.Experience==47&&player.MobileTaskFlow!.Receipts.Last().ExperienceAward==37,"actual different-ID262 source-action37 receipt");
 Until(()=>a.HeroAttributes?.ReadRaw(22)==47,"actual85 frozen261 client receives47");Check(a.HeroAttributes!.AppliedMessages>0,"actual85 reward overlay applied in frozen261 DLL");
 Check(!a.TryChooseTaskFlow(262,true)&&player.Experience==47,"completed task cannot award twice");
 Check(a.Starter261.Reply!.Menu!.Tasks.Single(t=>t.TaskId==263).AcceptCode=="mobile_task_v2_experience_unsupported","unsupported0 exact menu reason");
 }
 Snapshot("rewarded-v2");Story(a,a.TryCloseStarter261);
 Check(a.TryRequestManualLevelUp(),"actual original622 level-up request");
 Until(()=>host.Store.State.Gameplay.Actors[aId].Level==2,"actual v2 earned reward spend");
 Until(()=>a.HeroAttributes?.ReadRaw(22)==(ulong)(production?0:37),"actual85 frozen261 client receives post-upgrade balance");
 Check(host.Store.State.AdventurePlayers[aId].Experience==(production?0:37),"actual source awards minus verified growth cost10");
} finally {host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
var coldClock=new TestClock();coldClock.SetUtc(clock.GetUtcNow());
var cold=production?new BusinessServer(options,coldClock):new BusinessServer(options,coldClock,fixture);
try {
 var player=cold.Store.State.AdventurePlayers[aId];
 Check(player.Experience==(production?0:37)&&cold.Store.State.Gameplay.Actors[aId].Level==2,"cold Host source receipts minus growth receipts");
 Check(player.MobileTaskFlow!.Receipts.Count==(production?2:4)&&MobileTaskFlowPolicy.Complete(player,production?261:262),production?"cold Host replays originalGS261 receipt":"cold Host replays different-ID262 receipt");
 cold.StartAsync().GetAwaiter().GetResult();using var reconnected=Client();
 Check(reconnected.ConnectAsync("127.0.0.1",cold.Port).GetAwaiter().GetResult(),"frozen261 client connects cold262 Host");
 void ColdUntil(Func<bool> done,string label){long end=Environment.TickCount64+25000;while(!done()){coldClock.Advance(56);cold.PollMobileBootstrapOnce();reconnected.Pump();if(reconnected.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>end)throw new Exception(label+":"+reconnected.Failure);Thread.Sleep(1);}}
 TReply ColdControl<TReply>(ushort op,Versioned request)where TReply:Versioned{string id=reconnected.SendControl(op,request);TReply? reply=null;ColdUntil(()=>{while(reconnected.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)reply=(TReply)r.Value;return reply is not null;},"cold control");return reply!;}
 Check(ColdControl<AuthResult>(Op.AuthLogin,new AuthRequest{Username=aUser,Password=aPassword}).Success,"cold login preserves trusted task domain");
 Check(ColdControl<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=aId}).Success,"cold select rewarded role");
 ColdUntil(()=>reconnected.Phase==MobileBootstrapPhase.Loading,"cold44");Check(reconnected.CompleteMapLoad(reconnected.ScopeEpoch),"cold45");
 ColdUntil(()=>reconnected.Phase==MobileBootstrapPhase.InMap&&reconnected.HeroAttributes is not null,"cold82");
 Check(reconnected.HeroAttributes!.ReadRaw(22)==(ulong)(production?0:37),"frozen261 client cold hero creation preserves exact post-spend balance");
 checks+=TaskFlowColdSafety.Run(options,fixture,output,clock.GetUtcNow(),production);
 Console.WriteLine($"FINALPASS {checks} actual Mobile v2 checks");
 File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{passed=true,assertions=checks}));
} finally {cold.DisposeAsync().AsTask().GetAwaiter().GetResult();}
