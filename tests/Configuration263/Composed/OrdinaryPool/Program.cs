using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length is not(4 or 5)||!int.TryParse(args[3],out int multiplier)||multiplier is <1 or >3||args.Length==5&&args[4] is not("legacy" or "lifecycle-default" or "lifecycle-third")||args.Length==5&&args[4]=="legacy"&&multiplier!=1)throw new ArgumentException("source-root original-maps fresh-output multiplier1|2|3 [legacy|lifecycle-default|lifecycle-third]");
bool v2=args.Length==4||args[4]!="legacy",lifecycle=args.Length==5&&args[4].StartsWith("lifecycle-",StringComparison.Ordinal);int maximum=144*multiplier;
int respawnFrames=lifecycle&&args[4]=="lifecycle-third"?180:540;
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
string configPath=Path.Combine(AppContext.BaseDirectory,"Adventure/Resources/ordinary-gs-health-domains-v2.json");
var deployment=JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(File.ReadAllText(configPath))!;
deployment["current"]="ordinary-new-x"+multiplier;File.WriteAllText(configPath,deployment.ToJsonString());
string lifecyclePath=Path.Combine(AppContext.BaseDirectory,"Adventure/Resources/ordinary-gs-lifecycle-v1.json");
var lifecycleDeployment=JsonSerializer.Deserialize<System.Text.Json.Nodes.JsonObject>(File.ReadAllText(lifecyclePath))!;
lifecycleDeployment["enabled"]=lifecycle;lifecycleDeployment["current"]=(respawnFrames==180?"new-fast-third-x":"gs-default-x")+multiplier;File.WriteAllText(lifecyclePath,lifecycleDeployment.ToJsonString());
int checks=0;uint character=0;uint selectedUid=630100;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
string business=Path.Combine(root,"server-business/ModernLua/data/npc-learning"),growth=Path.Combine(root,"server-business/ModernLua/data/mobile-growth/growth"),experience=Path.Combine(root,"server-business/ModernLua/data/mobile-growth/experience"),starter=Path.Combine(root,"server-business/Online/StarterStory/Resources");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-manual-level-up","true","--mobile-starter-261","true","--mobile-combat-practice","true","--mobile-combat-basic-attack","true","--mobile-gs-npc-health-v2",v2?"true":"false","--ordinary-growth-data",growth,"--ordinary-growth-experience-data",experience,"--starter-story-data",starter];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("actual launch parser");
MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience);
var clock=new TestClock();var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost(){var h=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,OrdinaryGrowthRoot:growth,OrdinaryGrowthExperienceRoot:experience,StarterStoryRoot:starter,MobileBootstrap:options),clock);h.BeforeMobilePlayerPublishForTest=(r,v)=>owners[uint.Parse(v.Input.CharacterId)]=(r,v);return h;}
var host=NewHost();
MobileBootstrapClient NewClient()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatBasicAttack:true,enableGsNpcHealthV2:v2);
var client=NewClient();using var mainClient=client;using var observer=NewClient();
object Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;
object Gate()=>Field("_gate");
MobileOrdinaryMapEntry Entry(){lock(Gate())return((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,selectedUid)!;}
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual(){lock(Gate()){var o=owners[character];return(o.Registry.CaptureMetric(o.Handle).State,o.Registry.InspectMetricQueue(o.Handle),o.Registry.IsMetricSpatialTransferReady(o.Handle));}}
bool Idle(){var x=Actual();return !x.State.Moving&&x.Queue.PendingCount==0&&x.Queue.RouteToken is null&&x.Ready;}
var observedDeaths=new Dictionary<object,(long Frame,int Deadline)>();
int preciseFrameSamples=0;
void Step()
{
 var previous=lifecycle?((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,selectedUid):null;
 var prior=previous?.Creature.InspectRuntime();
 // Below one 18fps core frame: also assert actual increments instead of inferring them.
 clock.Advance(50);host.PollMobileBootstrapOnce();mainClient.Pump();observer.Pump();mainClient.AdvanceRepeated(.050);observer.AdvanceRepeated(.050);
 if(lifecycle&&((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,selectedUid) is {} current)
 {var d=current.Creature.InspectRuntime();
  if(prior is{Action:5 or 6}&&ReferenceEquals(previous!.CreationIdentity,current.CreationIdentity))
  {long delta=d.LastFrame-prior.LastFrame;if(delta is <0 or >1)throw new Exception("native death-phase frame increment must be0or1: "+delta);preciseFrameSamples++;}
  if(d.Action==6)observedDeaths.TryAdd(current.CreationIdentity,(d.LastFrame,d.Duration));}
}
void Until(Func<bool> done,string label,int seconds=60)
{
 long deadline=Environment.TickCount64+seconds*1000;
 while(true){Step();
  if(client.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>deadline)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.CombatPractice.Error+":"+host.MobileAdmissionDiagnostics);
  if(done())return;Thread.Sleep(1);}
}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Enter(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"real82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted,"real57 ready");}
void Walk(float x,float z,bool portal=false)
{
 var path=client.RepeatedPath!;var before=Actual();ulong token=checked(before.Queue.LastToken+1);
 Check(client.RequestRepeatedPath(new(x,0,z)),"real47 route");
 if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal43/44");return;}
 Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=token,"route accepted");
 Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>token&&Idle(),"real49 idle");
}
void Story(Func<bool> request){Check(request(),"actual261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"story reply");Check(client.Starter261.Reply is{Accepted:true,Saved:true},"story saved");}
New_OrdinaryObject Target()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(selectedUid,10))??throw new Exception("target not known");
void Reject(Action act,string label){try{act();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){Check(true,label);return;}throw new Exception("expected reject:"+label);}
void CoreContracts()
{
 var world=Entry().LoadedWorld!;var health=Entry().Creature.GsHealthDomain!;var life=Entry().Creature.GsLifecycleDomain!;
 for(int fail=0;fail<=24;fail++)
 {
  using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2,24);using var registry=pool.CreateRegistry(world.Navigation);
  int at=fail;
  Reject(()=>ConfiguredOrdinaryPopulation.Create(MobileConfiguredSpawnCatalog.Monsters,InstGuid.Create(1,8,1),clock,registry,world,health,life,[],i=>{if(i==at)throw new InvalidOperationException("injected");}),"atomic rollback boundary "+fail);
  Check(Enumerable.Range(0,27).All(i=>registry.InspectActualNpcPoolRoot(i) is null),"no reserved root leak "+fail);
 }
 using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2,23))using(var registry=pool.CreateRegistry(world.Navigation))
 {
  Reject(()=>ConfiguredOrdinaryPopulation.Create(MobileConfiguredSpawnCatalog.Monsters,InstGuid.Create(1,8,1),clock,registry,world,health,life,[]),"native slot exhaustion rollback");
  Check(Enumerable.Range(0,26).All(i=>registry.InspectActualNpcPoolRoot(i) is null),"exhaustion leaves no roots");
 }
 Reject(()=>ConfiguredOrdinaryPopulation.Preflight(MobileConfiguredSpawnCatalog.Monsters,world,[630101]),"reserved UID cannot overlap");
 var eastEntry=((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(25,24849)!;
 using(var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(2,1))using(var registry=pool.CreateRegistry(eastEntry.LoadedWorld!.Navigation))
 using(var npc=MobileOrdinaryMapEntry.CreateConfigured(MobileConfiguredSpawnCatalog.NonCombatNpcs.Single(),InstGuid.Create(1,25,1),clock,registry,eastEntry.LoadedWorld))
 {
  var snap=npc.Creature.Capture();
  Check(npc.Role==MobileConfiguredSpawnRole.NonCombatNpc&&snap.ResourceState.Hp==100&&npc.Creature.GsHealthDomain is null&&npc.Creature.GsLifecycleDomain is null&&npc.Creature.GsSourceAttributes is null,"merchant display only NEW100 no GS combat template/domain");
  Reject(()=>npc.Creature.PrepareCombatHealth(npc.CreationIdentity,snap.Revision),"merchant cannot obtain CombatHealth even with HP field");
  Check(!MobileConfiguredSpawnCatalog.IsMonster(24834)&&!MobileOrdinaryDefinitions.IsCombatPracticeTarget(25,24834,true,true),"merchant excluded from basic and old skill target catalog");
 }
}
try
{
 CoreContracts();
 host.StartAsync().GetAwaiter().GetResult();
 using var starterProbe=new StarterReplyWireProbe(host.Port);
 if(v2)using(var oldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatBasicAttack:true))
 {
  Check(oldClient.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old client real TCP");
  int accountCount=host.Store.State.Accounts.Count;
  string id=oldClient.SendControl(Op.AuthRegister,new AuthRequest{Username="old"+Guid.NewGuid().ToString("N")[..10],Password=Guid.NewGuid().ToString("N")});AuthResult? refused=null;
  Until(()=>{oldClient.Pump();while(oldClient.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)refused=(AuthResult)reply.Value;return refused is not null;},"old client incompatible auth");
  Check(refused is{Success:false,Error:"mobile_gs_npc_health_capability_mismatch"}&&host.Store.State.Accounts.Count==accountCount,"old client rejected before account creation");oldClient.Disconnect();
 }

 Check(client.ConnectAsync("127.0.0.1",starterProbe.Port).GetAwaiter().GetResult(),"real TCP");
 string username="health"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Console.WriteLine("SAFE_ORDINARY_AUTH "+JsonSerializer.Serialize(new{RequestedTaskFlowVersion=client.TaskFlowVersion,auth.TaskFlowVersionAccepted,auth.TaskFlowCatalogIdentity,TaskItemPolicyNull=auth.TaskItemPolicyIdentity is null,TaskItemCapabilitiesNull=auth.TaskItemCapabilities is null}));
 Check(auth.Success&&auth.GsNpcHealthAcceptedVersion==(v2?2:0)&&(v2?auth.GsNpcHealthDomainV2?.MaxHp==maximum:auth.GsNpcHealthDomainV2 is null),"real health-v2 auth/domain");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="测试无赖",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh real character");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual select");Enter();
 if(v2)foreach(ushort opcode in new[]{Op.AuthLogin,Op.AuthResume})
 {
  using var oldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatBasicAttack:true);
  Check(oldClient.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"legacy credential flow real TCP");
  string ticketState=JsonSerializer.Serialize(Field("_tickets")),accountState=JsonSerializer.Serialize(host.Store.State.Accounts);object hero=client.Presentation.Hero!;long epoch=client.ScopeEpoch;
  Versioned req=opcode==Op.AuthLogin?new AuthRequest{Username=username,Password=password}:new ResumeRequest{Token=auth.Token};string id=oldClient.SendControl(opcode,req);AuthResult? refused=null;
  Until(()=>{oldClient.Pump();while(oldClient.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)refused=(AuthResult)reply.Value;return refused is not null;},"legacy credential rejection");
  Check(refused is{Success:false,Error:"mobile_gs_npc_health_capability_mismatch"}&&JsonSerializer.Serialize(Field("_tickets"))==ticketState&&JsonSerializer.Serialize(host.Store.State.Accounts)==accountState&&ReferenceEquals(client.Presentation.Hero,hero)&&client.ScopeEpoch==epoch&&client.Phase==MobileBootstrapPhase.InMap,"credential checked then v2 reject before ticket/owner/account mutation "+opcode);
  oldClient.Disconnect();
 }

 Walk(74.4160003662f,79.4822998047f);Story(client.TryRequestStarter261State);Story(client.TryOpenStarter261);Story(client.TryAcceptStarter261);Story(client.TryFinishStarter261);Story(client.TryCloseStarter261);
 Check(client.TryRequestManualLevelUp(),"real622");Until(()=>client.Presentation.CurrentLevel==2,"level2");Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"growth timer");
 var portal=MobileWalkPortal.ForMap(25);Walk((float)portal.X,(float)portal.Z,true);Enter();Check(client.EnteredMap!.InstanceGuid.MapId==8,"real map8");Walk(MobileConfiguredSpawnCatalog.Monsters[0].X+1,MobileConfiguredSpawnCatalog.Monsters[0].Z);
 Check(client.TryRequestCombatPracticeState(),"actual combat state request");Until(()=>client.CombatPractice.State==MobileCombatPracticeLoadState.Ready,"combat ready");

 Check(auth.ConfiguredPopulationDigest==MobileConfiguredSpawnCatalog.Digest,"auth binds current exact config");
 Check(host.Store.State.ConfiguredPopulationDigest==MobileConfiguredSpawnCatalog.Digest,"durable fresh header config");
 Check(((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).ForMap(8).Count(x=>x.Role==MobileConfiguredSpawnRole.CombatMonster)==24,"24 actual roots, not old+24");
 Check(((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,28732) is null,"old28732 omitted only pool mode");
 // All 24 traverse real server82, client decoder/dictionary and typed generation roster.
 Until(()=>client.CombatPractice.Lesson?.Targets?.Count==24,"24 client generation rows");
 foreach(var d in MobileConfiguredSpawnCatalog.Monsters)
 {
  var e=((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,d.RuntimeUid)!;
  var c=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(d.RuntimeUid,10));
  Check(c is not null&&e.Subject.SourceNpcId==d.RuntimeUid&&e.Creature.InspectRuntime().PoolResolvesSame,"UID full native+wire+decoded "+d.RuntimeUid);
 }
 var primaryId=character;var primaryScope=client.OrdinaryScope!;var primaryA=Target();
 // A second real TCP observer enters the shared population.
 client=observer;
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"observer TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="observe"+Guid.NewGuid().ToString("N")[..8],Password=Guid.NewGuid().ToString("N")}).Success,"observer auth");
 var other=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="观察新怪",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=1});
 Check(other.Accepted,"observer fresh character");character=other.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"observer select");Enter();
 Walk((float)portal.X,(float)portal.Z,true);Enter();
 Check(client.TryRequestCombatPracticeState(),"observer combat roster request");Until(()=>client.CombatPractice.Lesson?.Targets?.Count==24,"observer same24");
 var observerA=Target();client=mainClient;character=primaryId;
 MobileSpellCastRequest? lastWire=null;
 void Attack()
 {
  Until(()=>client.CanCastCombatBasicAttack(Target())&&Idle(),"basic ready");int n=host.Store.State.MobileMetricRecords[character].BasicAttack?.Casts.Count??0;
  var motion=client.RepeatedPath!.Motion;var targetPosition=Target().Snapshot().Body.Locatable.Position;
  if(!MobileTargetCastDirection.TryResolve(motion.Position,targetPosition,motion.Direction,out var dir))throw new Exception("target direction");
  uint serial=(uint)typeof(MobileBootstrapClient).GetField("_combatSerial",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!+1;
  uint speed=(uint)typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
  lastWire=new(11001,serial,Target().Guid,targetPosition,speed,motion.Position,dir){ConfiguredTarget=new(MobileConfiguredSpawnCatalog.Digest,client.EnteredMap!.InstanceGuid.Raw,client.CombatPractice.Lesson!.Targets!.Single(t=>t.TargetUid==selectedUid).CreationGeneration)};
  Check(MobileWorldCodec.DecodeSpellCastRequest(MobileWorldCodec.EncodeSpellCastRequest(lastWire))==lastWire,"UID and generation codec roundtrip");
  Check(client.TryCastCombatBasicAttack(Target()),"actual selected target187 "+selectedUid);
  Until(()=>host.Store.State.MobileMetricRecords[character].BasicAttack is {} b&&b.Casts.Count==n+1&&b.Casts[^1].Status!="pending","actual impact receipt");
  var cast=host.Store.State.MobileMetricRecords[character].BasicAttack!.Casts[^1];
  Check(cast.Status=="resolved"&&cast.Target.TargetUid==selectedUid&&cast.Target.PopulationDigest==MobileConfiguredSpawnCatalog.Digest&&cast.Target.CreationGeneration>0,"impact exact registered target generation "+selectedUid);
 }
 var a=Entry();var aIdentity=a.CreationIdentity;var b=((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).Find(8,630101)!;long bHp=b.Creature.Capture().ResourceState.Hp;
 do{Attack();}while(a.Creature.Capture().ResourceState.Hp==maximum&&!a.Creature.Capture().IsDead);
 Check(b.Creature.Capture().ResourceState.Hp==bHp,"A hit never damages B");
 string history=JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json);var oldRequest=lastWire!;
 void Raw(MobileSpellCastRequest request){var p=MobileWorldCodec.EncodeSpellCastRequest(request);client.Connection.SendPacketAsync(new(p.Opcode,p.Payload)).GetAwaiter().GetResult();for(int i=0;i<25;i++){Step();Thread.Sleep(1);}}
 Raw(oldRequest);Check(JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json)==history,"identical replay causes no RNG/damage/receipt");

 Until(()=>observerA.Snapshot().Body.Values64[3]==a.Creature.Capture().ResourceState.Hp,"second observer receives A HP");
 long aHp=a.Creature.Capture().ResourceState.Hp;selectedUid=630101;var bd=MobileConfiguredSpawnCatalog.Monsters[1];Walk(bd.X+1,bd.Z);
 do{Attack();}while(b.Creature.Capture().ResourceState.Hp==maximum&&!b.Creature.Capture().IsDead);
 Check(a.Creature.Capture().ResourceState.Hp==aHp,"B hit never damages A");
 selectedUid=630100;Walk(MobileConfiguredSpawnCatalog.Monsters[0].X+1,MobileConfiguredSpawnCatalog.Monsters[0].Z);
 while(!a.Creature.Capture().IsDead)Attack();
 Until(()=>primaryA.Snapshot().Body.Unit.IsDead&&observerA.Snapshot().Body.Unit.IsDead,"both observers receive death");
 Check(a.Creature.ReadPracticeRespawnDelay()==540,"captured source lifecycle540");
 Until(()=>a.Creature.InspectRuntime().Action==6,"action6 deadline");int expiry=a.Creature.InspectRuntime().Duration;
 while(a.Creature.InspectRuntime().LastFrame<expiry){Step();Check(ReferenceEquals(Entry().CreationIdentity,aIdentity),"no replacement before deadline");}
 Check(ReferenceEquals(Entry().CreationIdentity,aIdentity),"no replacement at exact deadline");
 Until(()=>!ReferenceEquals(Entry().CreationIdentity,aIdentity)&&client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(selectedUid,10)) is {} rebuiltMain&&!ReferenceEquals(rebuiltMain,primaryA)&&observer.OrdinaryScope!.Registry.FindController(ObjGuid.Create(selectedUid,10)) is {} rebuiltObserver&&!ReferenceEquals(rebuiltObserver,observerA),"both observers83+82 generation replacement");
 Check(Entry().Creature.Capture().ResourceState.Hp==maximum&&b.Creature.Capture().ResourceState.Hp<maximum,"only dead A rebuilt; B remains damaged");
 Check(!mainClient.CanCastCombatBasicAttack(primaryA),"retired selected object cannot attack new sameUID");
 var oldScope=client.OrdinaryScope;var oldTarget=Target();var westPortal=MobileWalkPortal.ForMap(8);Walk((float)westPortal.X,(float)westPortal.Z,true);Enter();
 Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(630100,10)) is null&&!client.CanCastCombatBasicAttack(oldTarget),"map exit clears target/generation/object");
 Walk((float)portal.X,(float)portal.Z,true);Enter();Until(()=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(630100,10)) is not null,"reenter creates current view");
 Check(!ReferenceEquals(Target(),oldTarget),"reentry does not reuse retired client object");
 // Destructive malicious-packet tests last: production client intentionally fails closed on unsolicited188.
 string beforeBad=JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json);
 Raw(oldRequest with{Target=ObjGuid.Create(630101,10)});
 Check(JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json)==beforeBad,"same serial changed target rejected without mutation");
 client=observer;character=other.CharacterId;long newHp=Entry().Creature.Capture().ResourceState.Hp;string otherHistory=JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json);
 Raw(oldRequest with{SpellSerial=oldRequest.SpellSerial+10000});
 Check(JsonSerializer.Serialize(host.Store.State.MobileMetricRecords[character].BasicAttack,BusinessStore.Json)==otherHistory&&Entry().Creature.Capture().ResourceState.Hp==newHp,"stale generation rejected after sameUID respawn without mutation");
 observer.Disconnect();for(int i=0;i<8;i++)Step();
 Check(((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")).ForMap(8).Count(x=>x.Role==MobileConfiguredSpawnRole.CombatMonster)==24,"observer exit preserves population without duplicate creation");
}
finally{mainClient.Disconnect();observer.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine("PASS actual configured pool TCP checks="+checks);
internal sealed class TestClock:TimeProvider
{
 long ticks;long utcMilliseconds=new DateTimeOffset(2026,10,15,23,58,0,TimeSpan.Zero).ToUnixTimeMilliseconds();
 public override long TimestampFrequency=>TimeSpan.TicksPerSecond;public override long GetTimestamp()=>Interlocked.Read(ref ticks);
 public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Interlocked.Read(ref utcMilliseconds));
 internal void Advance(long milliseconds){Interlocked.Add(ref ticks,checked(milliseconds*TimeSpan.TicksPerMillisecond));Interlocked.Add(ref utcMilliseconds,milliseconds);}
 public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new InertTimer();
 sealed class InertTimer:ITimer{public bool Change(TimeSpan dueTime,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
