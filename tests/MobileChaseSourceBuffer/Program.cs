using System.Diagnostics;
using System.Reflection;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(ArgumentException){rejected=true;}Check(rejected,label);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",business,"--maps",args[1],"--data-dir",output,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-manual-level-up","true","--ordinary-growth-data",args[3],"--ordinary-growth-experience-data",args[4],"--mobile-starter-261","true","--starter-story-data",args[5],"--mobile-combat-practice","true","--mobile-combat-wander","true","--mobile-multicorner-path","true"];
MobileBootstrapOptions Parse(string[] options)=>MobileBootstrapLaunch.Parse(options)??throw new InvalidOperationException("CLI not parsed");
string[] bufferedFlags=["--mobile-source-loop","true","--mobile-source-movement-buffer","true"],chaseFlags=["--mobile-combat-retaliation","true","--mobile-combat-chase","true"];
Check(!Parse([..cli,..chaseFlags]).EnableSourceMovementBuffer,"single Chase remains default immediate");
Check(Parse([..cli,..bufferedFlags,..chaseFlags]).EnableCombatChase,"explicit single Chase source-buffer profile");
Check(Parse([..cli,..bufferedFlags,..chaseFlags,"--mobile-map","8"]).MobileMapId==8,"same profile permits existing map8 selection");
Reject(()=>Parse([..cli,..chaseFlags,"--mobile-source-movement-buffer","true"]),"Chase buffer still requires SourceLoop");
Reject(()=>Parse([..cli,..bufferedFlags,..chaseFlags,"--mobile-combat-density","true","--mobile-combat-density-wander","true"]),"Chase plus Density excluded");
Reject(()=>Parse([..cli,..bufferedFlags,..chaseFlags,"--mobile-combat-density","true","--mobile-combat-density-wander","true","--mobile-combat-density-chase","true"]),"DensityChase excluded");
Reject(()=>Parse([..cli,..bufferedFlags,..chaseFlags,"--mobile-combat-density","true","--mobile-combat-density-wander","true","--mobile-combat-field","true","--mobile-combat-field-wander","true"]),"Chase plus Field excluded");
Check(Parse([..cli,..bufferedFlags]).EnableSourceMovementBuffer,"previous single Wander tier admitted");
Check(Parse([..cli,..bufferedFlags,"--mobile-combat-density","true","--mobile-combat-density-wander","true"]).EnableCombatDensityWander,"previous Density3 tier admitted");
Check(Parse([..cli,..bufferedFlags,"--mobile-combat-density","true","--mobile-combat-density-wander","true","--mobile-combat-field","true","--mobile-combat-field-wander","true"]).EnableCombatFieldWander,"previous Field29 tier admitted");
foreach(bool buffered in new[]{false,true})
{
 string mode=buffered?"buffered":"default",save=Path.Combine(output,mode);uint character=0;
 MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
  EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWander:true,EnableCombatRetaliation:true,EnableCombatChase:true,EnableSourceLoop:true,EnableSourceMovementBuffer:buffered,EnableMultiCornerPath:true);
 var owners=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
 BusinessServer NewHost()
 {
  var value=new BusinessServer(new(business,save,args[1],0,AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],MobileBootstrap:options));
  value.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);return value;
 }
 var host=NewHost();string username="chasebuf"+Guid.NewGuid().ToString("N")[..10],password=Guid.NewGuid().ToString("N");
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWander:true,enableCombatRetaliation:true,enableCombatChase:true,enableMultiCornerPath:true);
 AttributeCaptureProxy? relay=null;long lastPump=Stopwatch.GetTimestamp();
 object? Field(string name)=>typeof(BusinessServer).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(host);
 (MetricState State,NewMobileMetricQueueInspection Queue,bool SpatialReady) Actual()
 {
  lock(Field("_gate")!)
  {
   var owner=owners[character];if(!owner.Registry.IsLive(owner.Handle))throw new InvalidOperationException("current_metric_handle_retired");
   return(owner.Registry.CaptureMetric(owner.Handle).State,owner.Registry.InspectMetricQueue(owner.Handle),owner.Registry.IsMetricSpatialTransferReady(owner.Handle));
  }
 }
 // A completed repeated stop deliberately remains current metadata. The existing
 // read-only readiness gate proves it is completed, rather than treating it as FIFO work.
 bool ActualIdle(){var a=Actual();return !a.State.Moving&&a.Queue.PendingCount==0&&a.Queue.RouteToken is null&&a.SpatialReady;}
 void CurrentOwnerObservation()
 {
  lock(Field("_gate")!)
  {
   if(!owners.TryGetValue(character,out var owner)||!owner.Registry.IsLive(owner.Handle)){Console.WriteLine($"OWNER {mode} retired_or_not_selected");return;}
   var a=Actual();Console.WriteLine($"OWNER {mode} actual={a.State.Position} moving={a.State.Moving} command={a.State.LastCommandSequence} frame={a.State.LastAcceptedFrame} pending={a.Queue.PendingCount} lastToken={a.Queue.LastToken} currentToken={a.Queue.CurrentToken} routeToken={a.Queue.RouteToken} execution={a.Queue.ExecutionSequence} spatialReady={a.SpatialReady}");
  }
 }

 void WalkObservation(string phase,Vec3? destination=null)
 {
  MetricState? actual;lock(Field("_gate")!)actual=host.MobileLastMetricHeartbeatResult?.Snapshot.State;
  var local=client.RepeatedPath?.Motion;var map=client.EnteredMap?.InstanceGuid.MapId;
  bool? actualClear=actual is not null&&destination is{} point&&map is 25 or 8?NavigationMesh.Load(map==8?west:east).ContainsSegment(new((float)actual.Position.X,0,(float)actual.Position.Z),point):null;
  Console.WriteLine($"WALK {mode} phase={phase} accepted={host.MobileBootstrapDiagnostics.Accepted} local={local} actualPosition={actual?.Position} actualMoving={actual?.Moving} actualCommand={actual?.LastCommandSequence} actualFrame={actual?.LastAcceptedFrame} destination={destination} actualClear={actualClear}");
 }
 void Diagnostic(){WalkObservation("failure");CurrentOwnerObservation();Console.WriteLine($"DIAGNOSTIC {mode} phase={client.Phase} failure={client.Failure} admission={host.MobileAdmissionDiagnostics} core={host.MobileBootstrapDiagnostics} source={host.MobileSourceLoopDiagnostics} chaseAdmission={host.InspectSourceChaseAdmission()} chase={host.InspectMobileCombatChase()} decisions={host.InspectMobileCombatChaseDecisions()} practice={client.CombatPractice.Error}");foreach(var p in host.InspectSourceMovementBuffer().Peers)Console.WriteLine("DIAGNOSTIC "+p);if(Field("_mobileLoop") is Task task)Console.WriteLine($"DIAGNOSTIC loop={task.Status} error={task.Exception}");}
 void Until(Func<bool> done,string label,int seconds=15)
 {
  long end=Environment.TickCount64+seconds*1000;
  while(true){long now=Stopwatch.GetTimestamp();double dt=Stopwatch.GetElapsedTime(lastPump,now).TotalSeconds;lastPump=now;client.Pump();client.AdvanceRepeated(dt);client.OrdinaryScope?.AdvanceStopCorrections((float)dt);
   if(client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected||Field("_mobileLoop") is Task{IsFaulted:true}||Environment.TickCount64>end){Diagnostic();throw new TimeoutException(mode+":"+label);}
   if(done())return;Thread.Sleep(2);}
 }
 T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control");return value!;}
 void Enter(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),mode+" actual45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.EnteredMap!.InstanceGuid.MapId==8?west:east));Until(()=>client.RepeatedPath.CanClick&&client.MovementWritesCompleted,"56/57 ready");}
 void WalkTo(float x,float z,bool portal=false)
 {
  var path=client.RepeatedPath??throw new InvalidOperationException("current_repeated_path_required");
  uint map=client.EnteredMap!.InstanceGuid.MapId;var navPath=map==8?west:east;var nav=NavigationMesh.Load(navPath);
  var metricNav=MetricNavigation.Load(navPath,MobileMapDefinition.Resolve(map,true));var local=path.Motion.Position;var targetPoint=new Vec3(x,0,z);
  var route=nav.FindPath(new(local.X,0,local.Z),targetPoint)??throw new Exception("whole_navigation_route_missing");
  var before=Actual();
  Check(ActualIdle()&&metricNav.TryAcceptPath(before.State.Position,new(x,z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out _,out _),mode+" full47 route accepted from actual origin");
  // No other movement command is submitted by this helper. The original queue
  // increments once for accepted47 and once for terminal49, even on a short path.
  ulong walkToken=checked(before.Queue.LastToken+1);long started=Stopwatch.GetTimestamp();WalkObservation("before-whole47",targetPoint);
  var oldOwner=owners[character];bool actualIdleAtPortal=false;
  if(portal)host.BeforeBoundedPortalCommitForTest=()=>{lock(Field("_gate")!)actualIdleAtPortal=oldOwner.Registry.IsMetricSpatialTransferReady(oldOwner.Handle)&&oldOwner.Registry.InspectMetricQueue(oldOwner.Handle).PendingCount==0;};
  Check(client.RequestRepeatedPath(new(x,0,z)),mode+" one original47 carries whole route");
  if(portal)
  {
   // The actual transfer retires the old metric handle before the client receives44.
   // Observe the existing transfer gate; never read that handle after retirement.
   Until(()=>client.Phase==MobileBootstrapPhase.Loading,"real portal43/44",60);host.BeforeBoundedPortalCommitForTest=null;
   Check(actualIdleAtPortal,mode+" actual portal gate saw idle owner and empty FIFO");
   Console.WriteLine($"ROUTE {mode} map={map} points={route.Count} terminal=real_portal seconds={Stopwatch.GetElapsedTime(started).TotalSeconds:R}");return;
  }
  Until(()=>client.MovementWritesCompleted&&Actual().Queue.LastToken>=walkToken,"whole47 accepted",60);
  Until(()=>!path.Motion.Moving&&client.MovementWritesCompleted&&Actual().Queue.LastToken>walkToken&&ActualIdle(),"original49 applied to actual idle empty FIFO",60);
  var stopped=Actual();var predicted=path.Motion.Position;CurrentOwnerObservation();
  Console.WriteLine($"ROUTE {mode} map={map} points={route.Count} walkToken={walkToken} stopToken={stopped.Queue.LastToken} actual=({stopped.State.Position.X:R},{stopped.State.Position.Z:R}) local=({predicted.X:R},{predicted.Z:R}) endpointDistance={MetricPoint.Distance(stopped.State.Position,new(x,z)):R} acceptedFrame={stopped.State.LastAcceptedFrame} seconds={Stopwatch.GetElapsedTime(started).TotalSeconds:R}");
 }
 void Story(Func<bool> request,ushort op){Check(request(),mode+" actual261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107");Check(client.Starter261.Reply is{Accepted:true,Saved:true} r&&r.RequestOpcode==op,mode+" actual261 saved");}
 void Practice(Func<bool> request,string label){Check(request(),mode+" "+label);Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice");Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&client.CombatPractice.Lesson is{Saved:true},mode+" actual saved practice state");}
 StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("actual skill missing");
 MobileOrdinaryMapEntry Entry()=>((MobileOrdinaryMapEntries)Field("_mobileOrdinaryMaps")!).Find(8,28732)!;
 string[] ChasePlans(MetricPoint hero)
 {
  lock(Field("_gate")!)
  {
   var snap=host.CaptureOrdinaryCreature(8,28732);double angle=Math.Atan2(snap.Position.Z-hero.Z,snap.Position.X-hero.X);
   return Enumerable.Range(0,16).Select(n=>{double a=angle+n*Math.PI/8;return Entry().Creature.InspectPracticeChasePlan(new(hero.X+2.5*Math.Cos(a),hero.Z+2.5*Math.Sin(a)));}).ToArray();
  }
 }
 bool CapturePrecondition(string label)
 {
  lock(Field("_gate")!)
  {
   var a=Actual();var npc=host.CaptureOrdinaryCreature(8,28732);var local=client.RepeatedPath!.Motion.Position;
   double distance=MetricPoint.Distance(a.State.Position,new(npc.Position.X,npc.Position.Z)),predictionError=MetricPoint.Distance(a.State.Position,new(local.X,local.Z));
   var plans=ChasePlans(a.State.Position);var runtime=Entry().Creature.InspectRuntime();var queue=Entry().Creature.InspectPracticeChaseQueue();
   Console.WriteLine($"PRECONDITION {mode} phase={label} heroActual=({a.State.Position.X:R},{a.State.Position.Z:R}) heroLocal=({local.X:R},{local.Z:R}) npc=({npc.Position.X:R},{npc.Position.Z:R}) hp={npc.ResourceState.Hp} npcMoving={npc.Move.IsMoving} creationTag={System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(npc.CreationIdentity)} rootTag={System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(runtime.RootLifetime)} npcAction={runtime.Action} npcPending={queue.PendingCount} distance={distance:R} predictionError={predictionError:R} heroIdle={ActualIdle()} plans=[{string.Join(';',plans)}]");
   return npc.Live&&!npc.IsDead&&!npc.Move.IsMoving&&ActualIdle()&&distance is >=3.5 and <=4.1&&predictionError<=1&&plans.Contains("ready");
  }
 }
 Vec3? ChooseRing(bool shortFollowUp)
 {
  var nav=NavigationMesh.Load(west);var metricNav=MetricNavigation.Load(west,MobileMapDefinition.Resolve(8,true));
  var npc=host.CaptureOrdinaryCreature(8,28732);var actual=Actual().State.Position;var local=client.RepeatedPath!.Motion.Position;
  double angle=Math.Atan2(actual.Z-npc.Position.Z,actual.X-npc.Position.X),best=double.PositiveInfinity;Vec3? chosen=null;
  int navRejected=0,regionRejected=0,shortBudgetRejected=0;
  for(int n=0;n<32;n++)
  {
   double a=angle+n*Math.PI/16;var point=nav.Closest(new(npc.Position.X+4*(float)Math.Cos(a),0,npc.Position.Z+4*(float)Math.Sin(a)));
   double distance=MetricPoint.Distance(new(point.X,point.Z),new(npc.Position.X,npc.Position.Z));if(distance is <3.5 or >4.1)continue;
   var route=nav.FindPath(new(local.X,0,local.Z),point);
   if(route is null||!metricNav.TryAcceptPath(actual,new(point.X,point.Z),route.Select(p=>new MetricPoint(p.X,p.Z)).ToArray(),out var accepted,out _)){navRejected++;continue;}
   if(shortFollowUp&&accepted!.Length>8){shortBudgetRejected++;continue;}
   if(!ChasePlans(new(point.X,point.Z)).Contains("ready")){regionRejected++;continue;}
   if(accepted!.Length<best){best=accepted.Length;chosen=point;}
  }
  Console.WriteLine($"RING {mode} selected={chosen} length={best:R} navRejected={navRejected} chasePlanRejected={regionRejected} shortBudgetRejected={shortBudgetRejected} shortFollowUp={shortFollowUp}; no NPC or clock mutation");return chosen;
 }
 try
 {
  host.StartAsync().GetAwaiter().GetResult();relay=new AttributeCaptureProxy(host.Port);Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),mode+" actual TCP");
  Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,mode+" auth");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=buffered?"追近乙":"追近甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,mode+" fresh role");character=created.CharacterId;
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,mode+" selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
  var elder=host.CaptureOrdinaryCreature(25,24849);double elderDistance=MetricPoint.Distance(Actual().State.Position,new(elder.Position.X,elder.Position.Z));
  Console.WriteLine($"ELDER {mode} actualDistance={elderDistance:R} actual={Actual().State.Position} sourceNpc={elder.Position}");
  Check(ActualIdle()&&elderDistance<=2,mode+" actual2m idle elder contact before real261");
  Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
  Check(client.TryRequestManualLevelUp(),mode+" actual622");Until(()=>client.Presentation.CurrentLevel==2,"real level2");
  Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"real growth timer",30);
  Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"learn35");Check(Skill().Learning.SkillId==35&&Skill().Learning.ActualLevel==2&&Skill().Gas==10,mode+" original261 and actual learned GS35L1");
  var drain=Field("_mobileMovementDrain");var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,true);Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal");Enter();
  Check(client.EnteredMap!.InstanceGuid.MapId==8&&client.CanUseCombatChase&&ReferenceEquals(drain,Field("_mobileMovementDrain")),mode+" map8 exact Chase capability and same global drain");Practice(client.TryRequestCombatPracticeState,"west practice state");
  Check(client.MultiCornerPathAccepted,mode+" same current accepted multi-corner capability after portal");
  var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual28732");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;
  int attempts=0,approaches=0,castPacketStart=0;long sourceBefore=0,chaseAdmissionBefore=0;
  while(host.InspectMobileCombatChase().Pending==0)
  {
   Check(attempts++<10,mode+" bounded natural GS35 attempt budget");
   if(host.CaptureOrdinaryCreature(8,28732).IsDead){var old=target.CreationIdentity;Until(()=>scope.Registry.FindController(guid) is{} fresh&&!ReferenceEquals(fresh.CreationIdentity,old),"natural respawn",45);target=scope.Registry.FindController(guid)!;}
   Until(()=>client.CanCastCombatPractice(target,35)&&!host.CaptureOrdinaryCreature(8,28732).Move.IsMoving,"naturally idle and ready",45);
   while(!CapturePrecondition("before187"))
   {
    if(approaches>=2)throw new InvalidOperationException(mode+":preparation_failed_after_long_route_and_one_short_approach; Chase buffer not exercised");
    var selected=ChooseRing(approaches==1);if(selected is null)throw new InvalidOperationException(mode+":no_current_legal_ring; Chase buffer not exercised");
    approaches++;WalkTo(selected.Value.X,selected.Value.Z);
    Until(()=>client.CanCastCombatPractice(target,35)&&!host.CaptureOrdinaryCreature(8,28732).Move.IsMoving,"natural idle after explicit whole route",45);
   }
   int before=Skill().Casts.Count;castPacketStart=relay.Attributes.Count;sourceBefore=host.InspectSourceMovementBuffer().Peers.Single().Admitted;chaseAdmissionBefore=host.InspectSourceChaseAdmission()?.Count??0;
   Check(client.TryCastCombatPractice(target,35),mode+" actual187 surviving35");
   Until(()=>Skill().Casts.Count==before+1&&(Skill().Casts[^1].Impacts.Any(i=>i.Damage>0)||Skill().Casts[^1].Status!="pending"),"actual first positive impact or natural miss");
   Console.WriteLine($"OBSERVED {mode} cast={Skill().Casts[^1].Sequence} status={Skill().Casts[^1].Status} damages={string.Join(',',Skill().Casts[^1].Impacts.Select(i=>i.Damage))} chase={host.InspectMobileCombatChase()} decisions={host.InspectMobileCombatChaseDecisions()}");
  }
  var capture=host.InspectMobileCombatChase();var initial=host.CaptureOrdinaryCreature(8,28732);int priorRetaliations=host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0;
  Check(capture.Character==character&&capture.CastSequence==Skill().Casts[^1].Sequence&&Skill().Casts[^1].Impacts.Any(i=>i.Damage>0),mode+" actual positive hit owns one exact Chase");
  Until(()=>host.CaptureOrdinaryCreature(8,28732).Move.IsMoving&&host.InspectMobileCombatChase().Pending==1,"actual Chase command2",10);
  var moving=host.CaptureOrdinaryCreature(8,28732);Check(ReferenceEquals(initial.CreationIdentity,moving.CreationIdentity)&&ReferenceEquals(capture.NpcRoot,host.InspectMobileCombatChase().NpcRoot),mode+" actual moving Chase same root creation");
  if(buffered)
  {
   var admitted=host.InspectSourceChaseAdmission();
   Check(admitted is not null&&admitted.Count>chaseAdmissionBefore&&admitted.Uid==28732&&admitted.Opcode==215&&
    ReferenceEquals(admitted.Creation,initial.CreationIdentity)&&ReferenceEquals(admitted.NpcRoot,capture.NpcRoot)&&
    admitted.PeerId==host.InspectSourceMovementBuffer().Peers.Single().Id&&admitted.AcceptedFrame<=host.MobileBootstrapDiagnostics.Accepted,
    mode+" exact current Chase callback215 actually admitted with same captured root");
   Console.WriteLine($"OBSERVED {mode} exactChaseAdmission count={admitted!.Count} uid={admitted.Uid} opcode={admitted.Opcode} frame={admitted.AcceptedFrame} peerSourceAdmitted={admitted.PeerAdmitted}");
  }
  else Check(host.InspectSourceChaseAdmission() is null,mode+" default path creates no Chase source admission");
  Until(()=>host.InspectMobileCombatChase().Pending==0,"natural close-range or cancellation",25);
  var stopped=host.CaptureOrdinaryCreature(8,28732);var motion=host.InspectMobileCombatChaseMotion();
  Check(!stopped.Move.IsMoving&&ReferenceEquals(initial.CreationIdentity,stopped.CreationIdentity)&&ReferenceEquals(capture.NpcRoot,motion.Runtime.RootLifetime),mode+" terminal retains actual root and stops");
  Check(motion.Runtime.QueueCount==0&&motion.Queue.PendingCount==0&&motion.Queue.RouteToken is null&&motion.Queue.CurrentToken is null,mode+" stop clears actual FIFO and route");
  var receipts=host.Store.State.MobileMetricRecords[character].Retaliations;bool hit=(receipts?.Count??0)>priorRetaliations;
  if(hit){var receipt=receipts![^1];Check(receipt.CastSequence==capture.CastSequence&&receipt.Trace.SkillId==701,mode+" actual near-range701 exact cause");Until(()=>client.CombatRetaliationEvents.Any(e=>e.FinalHp==receipt.HpAfter&&e.Damage==receipt.AppliedDamage),"actual701176");}
  else Check(host.InspectMobileCombatChaseDecisions().Contains("rejected",StringComparison.Ordinal)||host.InspectMobileCombatChaseDecisions().Contains("elapsed=",StringComparison.Ordinal),mode+" cancellation has actual recorded cause and no701");
  Until(()=>relay.Attributes.Skip(castPacketStart).Any(p=>p.Opcode==217&&new PacketReader(p.Payload).Guid()==guid),"actual stop217");
  // Actual packet capture complements the exact admitted-root observation;
  // aggregate source counts alone also include autonomous Wander and are not proof.
  var observed=relay.Attributes.Skip(castPacketStart).ToArray();int start=Array.FindIndex(observed,p=>p.Opcode==215&&new PacketReader(p.Payload).Guid()==guid);int stop=Array.FindIndex(observed,start+1,p=>p.Opcode==217&&new PacketReader(p.Payload).Guid()==guid);
  Check(start>=0&&stop>start,mode+" actual source215 precedes NEWstop217");
  if(hit){int hurt=Array.FindIndex(observed,p=>p.Opcode==176&&MobileWorldCodec.DecodeUnitHurt(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload)).Target==client.HeroGuid);Check(hurt>stop,mode+" stop217 precedes701 hurt176");var lastMovement=observed.Take(hurt).Last(p=>p.Opcode is 215 or 217&&new PacketReader(p.Payload).Guid()==guid);Check(lastMovement.Opcode==217,mode+" final movement before701 is actual217, including any replan");}
  var b=host.InspectSourceMovementBuffer();if(buffered){Until(()=>{b=host.InspectSourceMovementBuffer();return b.Peers.Single().Admitted==b.Peers.Single().Written;},"source writes complete");var peer=b.Peers.Single();Check(peer.Admitted>sourceBefore&&peer.HeldAtAdmission==peer.Admitted&&peer.ReleasedAtOpportunity+peer.ReleasedByBarrier==peer.Admitted,mode+" aggregate proved movement admission and ordered release");Check(peer.PeakFrames<=64&&peer.ReservedBytes<=1048576&&!peer.Closed,mode+" unchanged shared inflight budget");Check(b.Main>=b.Outer&&b.Main<=b.Outer+1&&b.Toggle==(byte)(b.Outer&1),mode+" one global accepted drain");Console.WriteLine($"OBSERVED {mode} main={b.Main} outer={b.Outer} toggle={b.Toggle} source={peer}");}
  else Check(!b.Enabled&&b.Main==0&&b.Outer==0&&b.Peers.Single().Admitted==0,mode+" default writer unchanged");
  Console.WriteLine($"OBSERVED {mode} terminal={(hit?"near701":"cancel")} actualSequence={capture.CastSequence} attempts={attempts} position=({stopped.Position.X:R},{stopped.Position.Z:R}) sourceClock={host.MobileSourceLoopDiagnostics}");
 }
 finally{client.Dispose();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();}}
 Check(true,mode+" actual source-loop/writer shutdown joined");
}
Console.WriteLine($"FINALPASS {checks} actual single28732 Chase default/off and source-buffer/on; actual fresh original whole47 routes and authoritative49 stop; no save/position/clock/HP/RNG/queue overrides; no recovered source Chase217 claim");
