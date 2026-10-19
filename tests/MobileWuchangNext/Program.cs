using System.Diagnostics;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.IdleContinuation;
using Jianxia2.Server.GS.HeartbeatMaintenance;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source-root original-maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),save=Path.Combine(output,"save");
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;uint character=0,targetUid=28732;
object? creationSummary=null,lastHealthSummary=null;
var creationExceptions=new System.Collections.Concurrent.ConcurrentQueue<string>();
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool denied=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){denied=true;}Check(denied,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"];
var options=MobileBootstrapLaunch.Parse(cli)??throw new Exception("CLI");
Check(options.EnableBladeRootEndurance&&!options.EnableBladeRootCombat&&options.EnableMultiCornerPath&&options.EnableBoundedPortalLifetimeTransfer&&!options.EnableCombatPractice&&!options.EnableSourceLoop,"isolated default-off capability with exact existing transport parents");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-combat-practice","true"]),"old six-skill profile cannot mix");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-action-demo","true"]),"no-damage demo remains exclusive");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-combat","true"]),"single target RootCombat remains exclusive");
var oldCli=cli.Select(v=>v=="--mobile-blade-root-endurance"?"--mobile-blade-root-combat":v).ToArray();
var oldOptions=MobileBootstrapLaunch.Parse(oldCli)!;Check(oldOptions.EnableBladeRootCombat&&!oldOptions.EnableBladeRootEndurance,"old menu23 retains single-target capability");
Reject(()=>MobileBootstrapLaunch.Parse([..cli,"--mobile-blade-root-field","true"]),"Field29 profile remains exclusive");
Check(MobileBladeRootEnduranceContract.IsTargetHealthValid(MobileBladeRootEnduranceContract.TargetHealth)&&MobileBladeRootEnduranceContract.TargetHealth.MaxHp==1440,"exact NEW144x10 health policy");
Check(BladeRootEnduranceDefinitions.Tumo.ConfigurationDigest!=BladeRootCombatDefinitions.Tumo.ConfigurationDigest&&BladeRootEnduranceDefinitions.Wubu.ConfigurationDigest!=BladeRootCombatDefinitions.Wubu.ConfigurationDigest,"health1440 receives distinct definition digests");
var projection=options.Projection;MobileBootstrapLaunch.PrepareSaveDirectory(save,options.Audience,25,bladeRootEndurance:true);
var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
BusinessServer NewHost()
{var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:options));value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;}
var host=NewHost();BladeRootWireProbe? wire=null;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
long lastPump=Stopwatch.GetTimestamp();string username="blade"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
object Gate()=>typeof(BusinessServer).GetField("_gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
(MetricState State,NewMobileMetricQueueInspection Queue,bool Ready) Actual()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));}}
int ActualMana()
{lock(Gate()){var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("retired_metric_handle");return owner.Registry.CaptureMetric(owner.Handle).Resources.Mp;}}
bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.Ready;}
void Until(Func<bool> done,string label,int seconds=20)
{
 long until=Environment.TickCount64+seconds*1000;
 while(true)
 {
  long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);
  if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Environment.TickCount64>until)
   throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+client.BladeRootEnduranceError+":"+host.MobileAdmissionDiagnostics+":"+host.MobileBootstrapDiagnostics);
  if(done())return;Thread.Sleep(2);
 }
}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control"+op);return value!;}
void Enter(bool select)
{
 if(select)Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual role selection");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");
 Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.EquipmentState is not null,"82/56");
 client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));
 Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted&&client.BladeRootEnduranceState is {Saved:true,Status:not ("loading" or "save_pending")},"57 accepted/current saved non-loading2961");
}
void Refresh(){long before=client.BladeRootEnduranceState?.StateSequence??0;Check(client.RequestBladeRootEnduranceState(),"read-only2960");Until(()=>client.BladeRootEnduranceState?.StateSequence>before&&!client.BladeRootEndurancePending,"new2961");}
void WalkTo(float x,float z,bool portal=false)
{
 var path=client.RepeatedPath!;uint map=client.EnteredMap!.InstanceGuid.MapId;string navFile=map==8?west:east;
 var nav=NavigationMesh.Load(navFile);var metricNav=MetricNavigation.Load(navFile,MobileMapDefinition.Resolve(map,true));var before=Actual();
 var route=nav.FindPath(new(path.Motion.Position.X,0,path.Motion.Position.Z),new(x,0,z))??throw new Exception("whole route unavailable");
 Check(ActualIdle()&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),"whole47 actual-origin navigation");
 ulong walkToken=checked(before.Queue.LastToken+1);var old=owners[character];bool portalReady=false;
 if(portal)host.BeforeBoundedPortalCommitForTest=()=>portalReady=old.Registry.IsMetricSpatialTransferReady(old.Handle)&&old.Registry.InspectMetricQueue(old.Handle).PendingCount==0;
 Check(client.RequestRepeatedPath(new(x,0,z)),"one actual47 whole path");
 if(portal){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal43/44",65);host.BeforeBoundedPortalCommitForTest=null;Check(portalReady,"real portal idle/FIFO gate");return;}
 Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=walkToken,"47 accepted",65);
 Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>walkToken&&ActualIdle(),"actual49 stop token and completed current",65);
 Console.WriteLine($"ROUTE map={map} points={route.Count} actual={Actual().State.Position} local={path.Motion.Position} remaining={MetricPoint.Distance(Actual().State.Position,new(x,z)):R}");
}
StoredMobileTumoCasts Ledger(){lock(Gate())return host.Store.State.MobileTumoCasts![character];}
void CheckHealthPolicy()
{
 var view=client.BladeRootEnduranceState!;
 Check(view.Targets is null&&view.TargetUid==28732&&MobileBladeRootEnduranceContract.IsTargetHealthValid(view.TargetHealth),"negotiated single target policy and no field directory");
 var actual=host.CaptureOrdinaryCreature(8,targetUid);
 Check(actual.Configuration.SpawnId==28732&&actual.Configuration.PrototypeId==1183&&actual.Configuration.ModelId==4058&&actual.ResourceState.MaxHp==1440&&host.InspectMobileCombatRespawnWait(targetUid).DelayFrames==540,"actual same source identity and fixed1440/540 policy");
}
New_OrdinaryObject Target()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10))??throw new Exception("known Enemy absent");
void Equip(bool expected)
{
 var equipment=client.EquipmentState!;long seq=client.BladeRootEnduranceState!.StateSequence;int start=wire!.Observations.Count;
 Check(client.RequestEquipment(equipment,equipment.Items.Single()),"actual"+(expected?98:100));
 Until(()=>!equipment.Busy&&client.BladeRootEnduranceState is{Weapon:{} w}&&w.Approved==expected&&client.BladeRootEnduranceState.StateSequence>seq,"actual equipment and pushed qualification");
 var packets=wire.Observations.Skip(start).Where(p=>!p.Upload).ToArray();
 Check(packets.Where(p=>p.Packet.Opcode is 106 or 99 or 101 or 417).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{106,expected?(ushort)99:(ushort)101,417})&&packets.SkipWhile(p=>p.Packet.Opcode!=417).Skip(1).Any(p=>p.Packet.Opcode==2961),"swap then ack then417 then fresh2961");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();
 using(var demo=new GameConnection())
 {
  Check(demo.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old no-damage demo TCP");
  demo.SendAsync(Op.AuthRegister,new AuthRequest{RequestId="old-demo",Username=username,Password=password,BladeActionDemo=true,MultiCornerPath=true}).GetAwaiter().GetResult();AuthResult? denied=null;
  long end=Environment.TickCount64+10000;while(denied is null&&Environment.TickCount64<end){while(demo.Incoming.TryDequeue(out var p))if(p.Opcode==Op.AuthResult)denied=p.Json<AuthResult>();Thread.Sleep(2);}
  Check(denied is{Success:false,Error:"mobile_blade_action_capability_mismatch"}&&host.Store.State.Accounts.Count==0,"demo capability never registers in combat profile");
 }
 wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"Endurance1440 real TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.BladeRootEnduranceAccepted&&!auth.BladeRootFieldAccepted&&!auth.BladeRootCombatAccepted&&!auth.BladeActionDemoAccepted&&!auth.TumoDemoAccepted&&auth.MultiCornerPathAccepted&&!auth.CombatPracticeAccepted&&auth.RuntimeMode==MobileBladeRootEnduranceContract.RuntimeMode,"independent bilateral root capability/runtime");
 // Bounded test-only observation of the existing create transaction. The
 // handler neither changes exception handling nor retries the request. Accept
 // only symbolic business codes, never account/name/credentials or full stacks.
 EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> observeCreate=(_,e)=>
 {
  string code=e.Exception.Message;
  if((e.Exception is InvalidDataException or InvalidOperationException) &&
     code.Length is >0 and <=128 && code.All(c=>c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_') &&
     new[]{"adventure_","mobile_","blade_","metric_","online_","weapon_","inventory_"}.Any(prefix=>code.StartsWith(prefix,StringComparison.Ordinal)))
   lock(creationExceptions){if(creationExceptions.Count<4)creationExceptions.Enqueue(e.Exception.GetType().Name+":"+code);}
 };
 AdventureCreateResult created;
 AppDomain.CurrentDomain.FirstChanceException+=observeCreate;
 try{created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="刀主根测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});}
 finally{AppDomain.CurrentDomain.FirstChanceException-=observeCreate;}
 creationSummary=new{created.Accepted,created.Saved,created.Code};
 Console.WriteLine("CREATE_REPLY "+JsonSerializer.Serialize(new{reply=creationSummary,observedBusinessExceptions=creationExceptions.ToArray()}));
 Check(created.Accepted&&created.Saved,"fresh source character and one blade wholecommit");character=created.CharacterId;Enter(true);
 Check(client.EnteredMap!.InstanceGuid.MapId==25&&client.BladeRootEnduranceState is{Status:"wrong_map",Weapon:{Known:true,Approved:false}}&&client.EquipmentState is{TumoDomain:true,Items.Count:1},"fresh25 real single blade in bag and no cast");
 Equip(true);string blade=JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json);
 Check(!host.Store.MobileGrowthEnabled&&host.Store.State.MobileEquipmentPreviews.Count==0&&host.Store.State.Gameplay.Actors[character].Skills.Count==0&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"one blade ledger and no old growth or six-skill grant");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Enter(false);
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} selected&&client.BladeRootEnduranceState is{TargetKnown:true}&&client.IsBladeRootEnduranceTarget(selected),"known original single Enemy28732");
 CheckHealthPolicy();
 var initial=host.CaptureOrdinaryCreature(8,targetUid);
 Check(initial.Live&&!initial.IsDead&&initial.ResourceState.Hp==1440&&Target().Snapshot().Body.Values64[3]==1440&&Target().Snapshot().Body.Values64[4]==1440,"actual fresh82 carries full1440 HP and maximum");
 var npc=host.CaptureOrdinaryCreature(8,targetUid);WalkTo(npc.Position.X,npc.Position.Z);Refresh();
 Check(MetricPoint.Distance(Actual().State.Position,new(npc.Position.X,npc.Position.Z))<=1.2&&ActualIdle()&&client.CanCastBladeRootEndurance(Target(),1038),"actual stop/idle and NEW1.2m range");
 Check(client.BladeRootEnduranceState is{ActionCatalogVersion:11,SourceSkillId:0,DisplaySkillId:0,Level:0,ManaCost:0} actionCatalog&&MobileBladeRootEnduranceContract.IsCatalogShapeValid(actionCatalog.Definitions)&&actionCatalog.Definitions.Select(d=>d.DisplaySkillId).SequenceEqual(new[]{1038,11027,11036,11037,11040,11041,11038})&&actionCatalog.Definitions.Select(d=>d.ManaCost).SequenceEqual(new[]{1,1,2,5,3,6,14}),"exact seven-definition catalog11 with source MP1/1/2/5/3/6/14");
 Check(MobileDachengPassiveContract.IsGrantValid(client.BladeRootEnduranceState!.DachengPassive),"existing exact once-created passive grant retained");
 int normalCount=0,nonlethalHits=0;var nonlethalSkills=new HashSet<int>();
 StoredMobileTumoCast Normal(int display)
 {
  var definition=BladeRootEnduranceDefinitions.Find(display)!;
  // Do not wait for an unknown future refill to rescue the bounded MP budget.
  if(ActualMana()<definition.ManaCost)throw new InvalidOperationException("fixture_actual_mana_budget_exhausted_no_refill_wait");
  Until(()=>client.CanCastBladeRootEndurance(Target(),display),"current selected root ready");
  object hitCreation=host.CaptureOrdinaryCreature(8,targetUid).CreationIdentity;
  var hitTarget=Target();
  // Read-only fixture observer on the existing accepted player-visit hook.
  // Every entry is an actual NPC continuation result, never a planned heal.
  var sourceFrames=new SortedDictionary<long,OrdinaryNpcInspection>();
  void ObserveSourceHealth()
  {
   lock(Gate())
   {
    var current=host.InspectMobileCombatRespawnWait(targetUid);
    if(!ReferenceEquals(current.Creation,hitCreation))throw new InvalidOperationException("fixture_health_observer_creation_changed");
    if(!sourceFrames.ContainsKey(current.Runtime.LastFrame))
    {
     if(sourceFrames.Count>=1024)throw new InvalidOperationException("fixture_health_observer_bound");
     sourceFrames.Add(current.Runtime.LastFrame,current.Runtime);
    }
   }
  }
  lock(Gate())
  {
   if(host.BeforeMobileMetricHeartbeatForTest is not null)throw new InvalidOperationException("fixture_health_observer_already_owned");
   ObserveSourceHealth();host.BeforeMobileMetricHeartbeatForTest=id=>{if(id==character)ObserveSourceHealth();};
  }
  try
  {
  int begin=wire.Observations.Count;int ordinal=Ledger().Casts.Count+1;Check(client.TryCastBladeRootEndurance(Target(),display),"actual187 "+display);
  Until(()=>Ledger().Casts.Count==ordinal&&Ledger().Casts[^1].Status=="resolved"&&!client.BladeRootEndurancePending,"committed impact then normal197/fresh2961");
  var receipt=Ledger().Casts[^1];
  var firstImpact=receipt.RootImpact??throw new Exception("missing first actual impact");
  var impact=receipt.FollowupImpact??throw new Exception("missing second actual impact");var trace=impact.Trace;
  Check(receipt.FollowupSkipReason is null&&firstImpact.Trace.SourceSkillId==28&&trace.SourceSkillId==1910&&
   receipt.FirstImpactAcceptedCoreFrame==firstImpact.AcceptedCoreFrame&&firstImpact.AcceptedCoreFrame>0&&
   receipt.FollowupDueAcceptedCoreFrame==firstImpact.AcceptedCoreFrame+11&&impact.AcceptedCoreFrame>=receipt.FollowupDueAcceptedCoreFrame&&
   impact.TargetSessionEpoch==firstImpact.TargetSessionEpoch&&impact.TargetCreation==firstImpact.TargetCreation&&impact.TargetUid==firstImpact.TargetUid,
   "two committed source28/1910 transactions bind same creation and eleven accepted Core frames");
  Console.WriteLine("NEXT_FRAMES "+JsonSerializer.Serialize(new{first=firstImpact.AcceptedCoreFrame,due=receipt.FollowupDueAcceptedCoreFrame,second=impact.AcceptedCoreFrame,
   firstSourceFrame=firstImpact.Frame,secondSourceFrame=impact.Frame,receipt.TargetCreation,firstHp=firstImpact.Trace.HpAfter,secondHpBefore=trace.HpBefore}));
  var events=client.BladeRootEnduranceEvents.Where(e=>e.CastSerial==receipt.Serial).ToArray();
  Check(receipt.SourceSkillId==definition.SourceSkillId&&receipt.DisplaySkillId==display&&receipt.SkillLevel==1&&receipt.ManaCost==definition.ManaCost&&receipt.DefinitionId==definition.DefinitionId&&receipt.ConfigurationDigest==definition.ConfigurationDigest&&receipt.MpAfter==receipt.MpBefore-definition.ManaCost&&receipt.TargetUid==targetUid&&impact.TargetUid==targetUid&&receipt.TargetSessionEpoch==impact.TargetSessionEpoch&&receipt.TargetCreation==impact.TargetCreation&&MobileBladeRootEnduranceContract.IsTargetHealthValid(receipt.TargetHealth)&&impact.TargetHealth==receipt.TargetHealth&&impact.MaximumHp==1440,"durable exact definition/named MP/epoch/creation "+display);
  if(display is 11036 or 11037 or 11040 or 11041 or 11038)
  {
   var attack=trace.PhysicalAttack??throw new Exception("missing actual physical double-RNG trace");
   Check(receipt.ManaCost==(display==11038?14:display==11041?6:display==11040?3:display==11037?5:2)&&definition.ChannelMilliseconds==(display==11038?466:display is 11040 or 11041?600:666)&&definition.CastMilliseconds==(display==11038?400:display==11041?266:display==11040?433:333)&&definition.NormalStopMilliseconds==(display==11038?1301:display is 11036 or 11041?1000:1034)&&attack.Snapshot.WeaponGuid==receipt.WeaponGuid&&attack.Snapshot.WeaponSerial==receipt.WeaponSerial,"held source blade snapshot and exact MP2/MP5/MP3/MP6/MP14 NEW stage contract");
   if(trace.Outcome=="hit")Check(attack.SampledAttack is not null&&attack.SampledWeapon is not null&&attack.EvaluatedRawFactor==trace.RawFactor&&attack.MaximumOverrideDraw is not null&&attack.MidpointOverrideDraw is not null,"actual source physical Project/Sample plus both P0 probability draws");
   else Check(trace.Damage==0&&trace.HpAfter==trace.HpBefore,"natural physical root miss preserves HP");
   Console.WriteLine("PHYSICAL_ATTACK "+JsonSerializer.Serialize(new{display,attack.SampledAttack,attack.SampledWeapon,attack.EvaluatedRawFactor,attack.ExternalDrawCount,probabilityDraws=trace.DrawCount,physicalMinimum=attack.Snapshot.Physical.Minimum,physicalMaximum=attack.Snapshot.Physical.Maximum}));
  }
  Check(events.Select(e=>e.Kind).SequenceEqual(new[]{MobileTumoDemoEventKind.Chant,MobileTumoDemoEventKind.Channel,MobileTumoDemoEventKind.Cast,MobileTumoDemoEventKind.Hurt,MobileTumoDemoEventKind.Hurt,MobileTumoDemoEventKind.Stop})&&events.All(e=>e.SkillId==display&&e.DefinitionId==definition.DefinitionId)&&!events[^1].IsCanceled,"actual one stage sequence and two impact events "+display);
  var hurts=events.Where(e=>e.Kind==MobileTumoDemoEventKind.Hurt).ToArray();
  Check(hurts.Select(e=>e.ImpactOrdinal).SequenceEqual(new[]{1,2})&&hurts[0].Damage==firstImpact.Trace.Damage&&hurts[0].FinalHp==firstImpact.Trace.HpAfter,"strict consumed ordinals one then two");
  var hurtEvent=hurts[1];
  Check(hurtEvent.ImpactOrdinal==2&&hurtEvent.AttackResult==(trace.Outcome=="hit"?2:1)&&hurtEvent.Damage==trace.Damage&&hurtEvent.FinalHp==trace.HpAfter,"client consumes exact real176 including possible miss "+display);
  var packets=wire.Observations.Skip(begin).Where(p=>!p.Upload).ToArray();
  Check(packets.Where(p=>p.Packet.Opcode is 188 or 193 or 194 or 195 or 176 or 197).Select(p=>p.Packet.Opcode).SequenceEqual(new ushort[]{188,193,194,195,176,176,197}),"original owner FIFO stages/hurt/stop "+display);
  if(display==11041)
  {
   var sent=wire.Observations.Skip(begin).Single(p=>p.Upload&&p.Packet.Opcode==187);
   var stopped=packets.Single(p=>p.Packet.Opcode==197);
   double observedMilliseconds=Stopwatch.GetElapsedTime(sent.Timestamp,stopped.Timestamp).TotalMilliseconds;
   Check(observedMilliseconds>=1000,"actual Wuchang request-to197 monotonic duration honors NEW1000 minimum");
   Console.WriteLine($"WUCHANG_STOP observedRequestTo197Ms={observedMilliseconds:R} serverScheduledMinimumMs={definition.NormalStopMilliseconds}; no client render-progress inference");
  }
  var witnesses=packets.Where(p=>p.Packet.Opcode==2961&&p.Packet.Json<MobileTumoDemoState>().RootImpact is not null).ToArray();
  Check(witnesses.Length==2,"exactly two one-shot witnesses");
  var impactValues=new[]{firstImpact,impact};
  int previous=Array.FindIndex(packets,p=>p.Packet.Opcode==195);
  for(int i=0;i<2;i++)
  {
   var witness=witnesses[i].Packet.Json<MobileTumoDemoState>().RootImpact!;var value=impactValues[i];
   int wi=Array.FindIndex(packets,p=>ReferenceEquals(p,witnesses[i]));
   int hi=Array.FindIndex(packets,wi+1,p=>p.Packet.Opcode==176);
   int nextWitness=i==0?Array.FindIndex(packets,p=>ReferenceEquals(p,witnesses[1])):Array.FindIndex(packets,p=>p.Packet.Opcode==197);
   Check(wi>previous&&hi>wi&&nextWitness>hi&&witness.Ordinal==i+1&&witness.FollowupSkipReason is null&&
    witness.CastSerial==receipt.Serial&&witness.CastInstance==(((ulong)character<<32)|checked((uint)receipt.Sequence))&&
    witness.TargetUid==targetUid&&witness.TargetCreationGeneration==receipt.TargetCreation&&witness.Damage==value.Trace.Damage&&
    witness.HpBefore==value.Trace.HpBefore&&witness.HpAfter==value.Trace.HpAfter&&MobileBladeRootEnduranceContract.IsWitnessShapeValid(witness)&&
    witness.TargetHealth==receipt.TargetHealth,"per-impact committed witness before its native176 ordinal"+(i+1));previous=hi;
  }
  var mana85=packets.Where(p=>p.Packet.Opcode==85&&new PacketReader(p.Packet.Payload).Guid()==client.HeroGuid)
   .Select(p=>AttributeCodec.Decode(new(p.Packet.Opcode,p.Packet.Payload),ObjectPropertyType.Hero))
   .SelectMany(u=>u.Values.Where(v=>v.Index==5).Select(v=>v.AsSigned64())).ToArray();
  (long Hp,long MaximumHp,bool Dead,bool SameCreation,bool ExactSource,long Frame,int Idle,long ExpectedHp) CurrentHealth()
  {
   lock(Gate())
   {
    ObserveSourceHealth();
    var current=host.CaptureOrdinaryCreature(8,targetUid);var runtime=host.InspectMobileCombatRespawnWait(targetUid).Runtime;
    bool same=ReferenceEquals(current.CreationIdentity,hitCreation);long expected=trace.HpAfter;
    bool exact=same;var writes=new List<object>();
    if(trace.HpAfter>0&&!current.IsDead)
    {
     // Frame numbers select effects AFTER the impact transaction. Completed
     // counts prove no accepted NPC visits were missed; frame deltas are not
     // treated as callback counts. Replay only captured, already-applied writes.
     exact&=sourceFrames.TryGetValue(impact.Frame,out var origin);
     long completed=origin?.Completed??-1;
     foreach(var frame in sourceFrames.Where(p=>p.Key>impact.Frame&&p.Key<=runtime.LastFrame))
     {
      var step=frame.Value;var result=step.LastResult;
      exact&=step.Completed==completed+1&&result is{FullHeartbeatCompleted:true}&&!step.IsDead;
      completed=step.Completed;
      if(result is null){exact=false;continue;}
      if(result.Idle is{} idle)
       foreach(var write in idle.Effects.OfType<IdleAttributeWrite>().Where(w=>w.Slot==IdleAttributeSlot.Hp))
       {
        exact&=idle.CanApply&&idle.Regenerated&&write.Before==expected;
        writes.Add(new{frame=frame.Key,stage="idle",write.PC,write.Before,write.After});expected=write.After;
       }
      if(result.Maintenance is{} maintenance)
       foreach(var write in maintenance.Effects.Where(w=>w.Target==MaintenanceTarget.Attribute&&w.Index==2))
       {
        exact&=write.Before==expected;
        if(write.Before!=write.After)writes.Add(new{frame=frame.Key,stage="maintenance",write.PC,write.Before,write.After});
        expected=write.After;
       }
      exact&=result.Snapshot.Root.Attributes[2]==expected;
     }
     exact&=completed==runtime.Completed&&current.ResourceState.Hp==expected&&current.ResourceState.MaxHp==1440;
    }
    else exact&=trace.HpAfter==0&&current.IsDead&&current.ResourceState.Hp==1;
    // Do not persist managed identities, account data, or full actor snapshots.
    lastHealthSummary=new{display,committedHp=trace.HpAfter,actualHp=current.ResourceState.Hp,current.IsDead,sameCreation=same,
     expectedFromCommittedWrites=expected,exactSource=exact,impact.Frame,currentFrame=runtime.LastFrame,runtime.Idle18C4,
     observedNpcVisits=sourceFrames.Count,hpWrites=writes.TakeLast(8).ToArray(),expectedMp=receipt.MpAfter,observedHeroMp85=mana85.TakeLast(4).ToArray()};
    return(current.ResourceState.Hp,current.ResourceState.MaxHp,current.IsDead,same,exact,runtime.LastFrame,runtime.Idle18C4,expected);
   }
  }
  var afterImpact=CurrentHealth();
  Console.WriteLine("POST_IMPACT_HEALTH "+JsonSerializer.Serialize(lastHealthSummary));
  Check(mana85.Contains(receipt.MpAfter),"actual committed MP85 before owner stages "+display);
  // Witness/176 above prove the exact committed impact. Independent source idle
  // HP writes may follow it before197. Lethal command8 retains its exact dead/HP1
  // rule; no numeric tolerance or fabricated regen is accepted here.
  Check(afterImpact.SameCreation&&afterImpact.ExactSource,"same creation health explained by captured source writes or dead HP1 "+display);
  if(trace.Damage>0&&trace.HpAfter>0)
  {
   Until(()=>
   {
    var current=CurrentHealth();
    if(!current.SameCreation||!current.ExactSource||current.Dead)throw new InvalidOperationException("fixture_current_health_source_mismatch");
    return client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(targetUid,10)) is{} observed&&ReferenceEquals(observed,hitTarget)&&
     !observed.Snapshot().Body.Unit.IsDead&&observed.Snapshot().Body.Values64[3]==current.Hp&&observed.Snapshot().Body.Values64[4]==current.MaximumHp;
   },"independent85 matches current same-creation source HP");
   Console.WriteLine("CURRENT_HP85 "+JsonSerializer.Serialize(lastHealthSummary));
   Check(client.CurrentBladeRootEnduranceEvent(hurtEvent)&&hurtEvent.Damage>0&&hurtEvent.FinalHp>0&&!hitTarget.Snapshot().Body.Unit.IsDead,"real nonlethal hurt receipt remains current");
   nonlethalHits++;nonlethalSkills.Add(display);
  }
  Console.WriteLine($"ROOT display={display} outcome={trace.Outcome} damage={trace.Damage} hp={trace.HpBefore}->{trace.HpAfter} sourceFrame={impact.Frame} NEWtimingMs={receipt.EndedMs-receipt.AcceptedMs}");normalCount++;return receipt;
  }
  finally{lock(Gate())host.BeforeMobileMetricHeartbeatForTest=null;}
 }
 bool observedSecondHit=false;
 for(int attempt=0;attempt<3&&!observedSecondHit;attempt++)
 {
  var receipt=Normal(11041);observedSecondHit=receipt.FollowupImpact!.Trace.Damage>0;
 }
 Check(observedSecondHit,"one natural second-impact hit within at most three Wuchang attempts");
 // One real departure between the first committed impact and its due frame.
 // No clock manipulation, seed change, target-health change or delay injection.
 int beforeLeave=Ledger().Casts.Count,leavePacketStart=wire.Observations.Count;
 Check(ActualMana()>=6&&client.TryCastBladeRootEndurance(Target(),11041),"actual Wuchang departure root187 with bounded MP");
 Until(()=>Ledger().Casts.Count==beforeLeave+1&&Ledger().Casts[^1].RootImpact is not null&&
  client.BladeRootEnduranceEvents.Any(e=>e.Kind==MobileTumoDemoEventKind.Hurt&&e.CastSerial==Ledger().Casts[^1].Serial&&e.ImpactOrdinal==1),"first committed/consumed impact before departure");
 StoredMobileTumoCast accepted;long departureFrame;
 lock(Gate())
 {
  accepted=Ledger().Casts[^1];departureFrame=(long)typeof(BusinessServer).GetField("_mobileAcceptedFrames",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!;
  Check(accepted.Status=="pending"&&accepted.FollowupImpact is null&&accepted.FollowupSkipReason is null&&departureFrame<accepted.FollowupDueAcceptedCoreFrame,"departure observed before due accepted Core frame");
 }
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual CharacterLeave retires pending continuation");
 var retired=Ledger().Casts[^1];
 Check(retired.Status=="cancelled"&&retired.Reason=="accepted_departure"&&retired.RootImpact==accepted.RootImpact&&retired.FollowupImpact is null&&
  retired.MpBefore==accepted.MpBefore&&retired.MpAfter==accepted.MpAfter&&retired.MpBefore-retired.MpAfter==6,"departure retains first damage and one MP6 with no followup transaction");
 Until(()=>{lock(Gate())return(long)typeof(BusinessServer).GetField("_mobileAcceptedFrames",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host)!>retired.FollowupDueAcceptedCoreFrame;},"accepted Core advances beyond cancelled due without dispatch");
 Check(Ledger().Casts[^1]==retired&&wire.Observations.Skip(leavePacketStart).Count(p=>!p.Upload&&p.Packet.Opcode==176)==1,"cancelled due cannot emit second176 or mutate ledger");
 Console.WriteLine("NEXT_CANCEL "+JsonSerializer.Serialize(new{departureFrame,due=retired.FollowupDueAcceptedCoreFrame,retired.Status,retired.Reason,retired.MpBefore,retired.MpAfter,firstDamage=retired.RootImpact!.Trace.Damage}));
 checks+=WuchangNextReceiptChecks.Run(host.Store.State,character);
 string ledger=JsonSerializer.Serialize(Ledger(),BusinessStore.Json),rng=JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json);
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();wire.Dispose();wire=null;host=NewHost();
 Check(JsonSerializer.Serialize(MobileTumoEquipmentPolicy.Find(host.Store.State,character)!.Item,BusinessStore.Json)==blade&&JsonSerializer.Serialize(Ledger(),BusinessStore.Json)==ledger&&JsonSerializer.Serialize(host.Store.State.MobileBladeRootCombats![character],BusinessStore.Json)==rng,"cold exact blade/impact/retirement/RNG history");
 host.StartAsync().GetAwaiter().GetResult();wire=new(host.Port);Check(client.ConnectAsync("127.0.0.1",wire.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Enter(true);Refresh();
 Check(client.EnteredMap!.InstanceGuid.MapId==8&&client.BladeRootEnduranceState is{PendingCastSerial:0,RootImpact:null,Weapon:{Approved:true}}&&client.BladeRootEnduranceState.NextCastSequence==Ledger().Casts.Count+1&&!wire.Observations.Any(p=>!p.Upload&&p.Packet.Opcode is 188 or 193 or 194 or 195 or 197 or 176)&&host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==1440&&host.CaptureOrdinaryCreature(8,28732).ResourceState.MaxHp==1440&&MobileBladeRootEnduranceContract.IsTargetHealthValid(client.BladeRootEnduranceState.TargetHealth),"cold82/state never reapplies historical NPC damage");
 Console.WriteLine($"FINALPASS {checks} Wuchang28->1910 catalog11 TCP normalRoots={normalCount} nonlethalSecondHits={nonlethalHits}; at most3 normal roots and1 departure, oneMP6/two impacts, acceptedCore11 and cold; no original Next clock/knockback/child168 claim");
}
catch
{
 // Only bounded public cast/state facts. Never serialize authentication,
 // connection credentials or the opaque state MovementSession token.
 var evidence=new List<object>();
 foreach(var item in (wire?.Observations.ToArray()??[]))
 {
  var p=item.Packet;
  if(p.Opcode==187&&item.Upload)evidence.Add(new{kind="sent187",request=MobileWorldCodec.DecodeSpellCastRequest(new(p.Opcode,p.Payload))});
  else if(p.Opcode==188&&!item.Upload)evidence.Add(new{kind="received188",reply=MobileWorldCodec.DecodeSpellCastResponse(new(p.Opcode,p.Payload))});
  else if(p.Opcode is 193 or 194 or 195 or 197&&!item.Upload)evidence.Add(new{kind="receivedStage",opcode=p.Opcode});
  else if(p.Opcode==2961&&!item.Upload)
  {
   var s=p.Json<MobileTumoDemoState>();
   if(s.Code.Length!=0||s.PendingCastSerial!=0)evidence.Add(new{kind="received2961",s.Code,s.Status,s.StateSequence,s.Revision,s.NextCastSequence,s.PendingCastSerial,s.PendingCastInstance});
  }
 }
 var current=client.BladeRootEnduranceState;
 var currentSummary=current is null?null:new{current.Status,current.Code,current.StateSequence,current.PendingCastSerial,current.NextCastSequence,weapon=current.Weapon is{} w?new{w.Known,w.Approved,w.BagSlot}:null};
 var bounded=new{lastHealth=lastHealthSummary,creation=creationSummary,creationExceptions=creationExceptions.ToArray(),currentState=currentSummary,actualMap=client.EnteredMap?.InstanceGuid.MapId,equipment=client.EquipmentState is{} eq?new{eq.TumoDomain,eq.Active,eq.Busy,itemCount=eq.Items.Count}:null,events=evidence.TakeLast(32).ToArray(),clientPending=client.BladeRootEndurancePending,clientEvents=client.BladeRootEnduranceEvents.Select(e=>new{e.Kind,e.CastSerial,e.CastInstance}).TakeLast(12).ToArray(),castCount=character==0?0:Ledger().Casts.Count};
 string json=JsonSerializer.Serialize(bounded,new JsonSerializerOptions{WriteIndented=true});
 if(Directory.Exists(output))File.WriteAllText(Path.Combine(output,"failure-public-diagnostic.json"),json);
 Console.WriteLine("PUBLIC_DIAGNOSTIC "+json);throw;
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{wire?.Dispose();}}

