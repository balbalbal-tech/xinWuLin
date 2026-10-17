using Jianxia2.MobileMetric;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int checks=0,maxConcurrentMoving=0;long ms=0;uint character=0;
var allFieldIds=MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true).Where(d=>d.PrototypeId==1183).Select(d=>d.SpawnId).ToArray();
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
string username="fieldwander"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWander:true,enableCombatDensity:true,enableCombatField:true,enableCombatDensityWander:true,enableCombatFieldWander:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableCombatRetaliation:true,enableCombatChase:true);
AttributeCaptureProxy? relay=null;
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWander:true,EnableCombatDensity:true,EnableCombatField:true,EnableCombatDensityWander:true,EnableCombatFieldWander:true,EnableCombatMedicine:true,EnableCombatHpMedicine:true,EnableCombatRetaliation:true,EnableCombatChase:true)),clock);
void Until(Func<bool> done,string label,int timeoutMs=15000){long end=Environment.TickCount64+timeoutMs;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();maxConcurrentMoving=Math.Max(maxConcurrentMoving,allFieldIds.Count(uid=>host.CaptureOrdinaryCreature(8,uid).Move.IsMoving));client.Pump();client.OrdinaryScope?.AdvanceStopCorrections(.056f);if(done())return;if(Environment.TickCount64>end){DumpFieldFailure();throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);}Thread.Yield();}}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
void Fence(){Until(()=>!client.NativeClock.Pending,"clock idle");long count=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>count,"native3/4 FIFO");}
void Enter(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"82/56");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(client.Presentation.Map!.InstanceGuid.MapId==8?west:east));Fence();}
void WalkTo(float x,float z,double trim=0)
{
 var path=client.RepeatedPath!;uint map=client.Presentation.Map!.InstanceGuid.MapId;var nav=NavigationMesh.Load(map==8?west:east);
 var start=path.Motion.Position;var route=(nav.FindPath(new(start.X,0,start.Z),nav.Closest(new(x,0,z)))??throw new Exception("actual navigation route missing")).ToList();
 double remaining=trim;while(remaining>0&&route.Count>0){var b=route[^1];var a=route.Count>1?route[^2]:new Vec3(start.X,0,start.Z);double n=Math.Sqrt(Math.Pow(b.X-a.X,2)+Math.Pow(b.Z-a.Z,2));if(n<=remaining){remaining-=n;route.RemoveAt(route.Count-1);continue;}float f=(float)((n-remaining)/n);route[^1]=new(a.X+(b.X-a.X)*f,0,a.Z+(b.Z-a.Z)*f);break;}
 foreach(var point in route){var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 route segment");Until(()=>client.MovementWritesCompleted,"47 writer completion");Fence();Until(()=>{client.AdvanceRepeated(.056);return !path.Motion.Moving&&client.MovementWritesCompleted;},"49 arrival");Fence();}
}
void Story(Func<bool> request,ushort op){Check(request(),"actual261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107");Check(client.Starter261.Reply is{Accepted:true,Saved:true} r&&r.RequestOpcode==op,"actual261 saved");}
void Practice(Func<bool> request,string label){Check(request(),label+" submitted");Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice response");Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&client.CombatPractice.Lesson is{Saved:true},label+" saved:"+client.CombatPractice.Error);}
MobileOrdinaryMapEntry ActualEntry(uint uid)
{
 var maps=(MobileOrdinaryMapEntries)(typeof(BusinessServer).GetField("_mobileOrdinaryMaps",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)??throw new Exception("actual map owner missing"));
 return maps.Find(8,uid)??throw new Exception("actual target missing");
}
StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("actual practice owner missing");
(object Owner,long Stamp,uint Gate,uint Offset,string Decision) WanderClock(uint uid)
{
 var clocks=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileWanderClocks",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)!;
 var value=clocks[uid]??throw new Exception("actual wander clock missing "+uid);
 object Read(string name)=>value.GetType().GetField(name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(value)!;
 return (value,(long)Read("Stamp"),(uint)Read("Gate"),(uint)Read("Offset"),(string)Read("LastDecision"));
}
void DumpFieldFailure()
{
 foreach(uint uid in new uint[]{28732,28735})
 {
  var actual=host.CaptureOrdinaryCreature(8,uid);var entry=ActualEntry(uid);var runtime=entry.Creature.InspectRuntime();var c=WanderClock(uid);
  var clocks=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileWanderClocks",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)!;var raw=clocks[uid]!;
  object? Read(string name)=>raw.GetType().GetField(name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(raw);
  Console.WriteLine($"FIELD_FAILURE uid={uid} accepted={host.MobileBootstrapDiagnostics.Accepted} revision={actual.Revision} live={actual.Live} dead={actual.IsDead} moving={actual.Move.IsMoving} enabled={entry.Creature.PracticeWanderEnabled} action={runtime.Action} stamp={c.Stamp} decision={c.Decision} attempt={Read("LastAttempt")} attemptFrame={Read("LastAttemptFrame")} gate={c.Gate} offset={c.Offset} sameCreation={ReferenceEquals(Read("Creation"),actual.CreationIdentity)} position={actual.Position}");
 }
 Console.WriteLine("CHASE_FAILURE "+host.InspectMobileCombatChaseDecisions());Console.Out.Flush();
}
void ChaseCoexistence()
{
 var scope=client.OrdinaryScope!;var guid=ObjGuid.Create(28732,10);var target=scope.Registry.FindController(guid)??throw new Exception("actual Chase target missing");
 var otherIds=allFieldIds.Where(uid=>uid!=28732).ToArray();
 var others=otherIds.ToDictionary(uid=>uid,uid=>(Clock:WanderClock(uid),Creature:host.CaptureOrdinaryCreature(8,uid)));
 // Pick the Hero's real47 approach among reachable points. Source-region
 // boundaries still apply to every production chase endpoint; a 4m nav ring
 // alone does not promise that the NPC can cross its native region to follow.
 bool HasActualChaseRoute(Vec3 heroPoint)
 {
  var actual=host.CaptureOrdinaryCreature(8,28732);var creature=ActualEntry(28732).Creature;
  double angle=Math.Atan2(actual.Position.Z-heroPoint.Z,actual.Position.X-heroPoint.X);
  for(int sample=0;sample<16;sample++)
  {
   double theta=angle+sample*Math.PI/8;
   if(creature.InspectPracticeChasePlan(new MetricPoint(heroPoint.X+2.5*Math.Cos(theta),heroPoint.Z+2.5*Math.Sin(theta)))=="ready")return true;
  }
  return false;
 }
 // Approach only through real47 navigation. GS35 root UseRange=144/32=4.5m
 // can survive one positive hit at HP144, unlike deterministic lethal Fuhu46.
 // Capture after the FIRST impact, not after a child may naturally cancel/kill.
 // The existing child range remains 96/32=3m and is never widened for this test.
 int tries=0;
 while(host.InspectMobileCombatChase().Pending==0)
 {
  Check(tries++<10&&Skill().Gas>0,"finite remaining natural GS35 Gas budget for coexistence");
  if(host.CaptureOrdinaryCreature(8,28732).IsDead)
  {
   var old=target;Until(()=>scope.Registry.FindController(guid) is {} fresh&&!ReferenceEquals(fresh.CreationIdentity,old.CreationIdentity),"natural respawn");target=scope.Registry.FindController(guid)!;
  }
  // Cool down BEFORE approach. Route arclength trimming is not Euclidean
  // distance; select a genuinely navigable point on the current 4m ring.
  ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,35),"real GS35 ready");
  var ringNav=NavigationMesh.Load(west);long approachDeadline=Environment.TickCount64+15000;double approachDistance=double.NaN;
  while(true)
  {
   Until(()=>!host.CaptureOrdinaryCreature(8,28732).Move.IsMoving&&client.CanCastCombatPractice(target,35),"natural idle GS35 approach opportunity");
   var actualPosition=host.CaptureOrdinaryCreature(8,28732).Position;var heroPosition=client.RepeatedPath!.Motion.Position;
   double distance=Math.Sqrt(Math.Pow(heroPosition.X-actualPosition.X,2)+Math.Pow(heroPosition.Z-actualPosition.Z,2));
   Console.WriteLine($"RING actualDistance={distance:R} hero=({heroPosition.X:R},{heroPosition.Z:R}) npc=({actualPosition.X:R},{actualPosition.Z:R})");
   if(distance>=3.5&&distance<=4.1&&HasActualChaseRoute(new(heroPosition.X,0,heroPosition.Z))){approachDistance=distance;break;}
   if(Environment.TickCount64>approachDeadline)throw new TimeoutException("actual47 ring approach did not converge");
   Vec3? destination=null;double bestLength=double.PositiveInfinity;
   double angle=Math.Atan2(heroPosition.Z-actualPosition.Z,heroPosition.X-actualPosition.X);
   for(int sample=0;sample<32;sample++)
   {
    double theta=angle+sample*Math.PI/16;
    var point=ringNav.Closest(new(actualPosition.X+4*(float)Math.Cos(theta),0,actualPosition.Z+4*(float)Math.Sin(theta)));
    double ringDistance=Math.Sqrt(Math.Pow(point.X-actualPosition.X,2)+Math.Pow(point.Z-actualPosition.Z,2));
    if(ringDistance<3.5||ringDistance>4.1||!HasActualChaseRoute(point))continue;
    var planned=ringNav.FindPath(new(heroPosition.X,0,heroPosition.Z),point);if(planned is null)continue;
    var prior=new Vec3(heroPosition.X,0,heroPosition.Z);double length=0;
    foreach(var waypoint in planned){length+=Math.Sqrt(Math.Pow(waypoint.X-prior.X,2)+Math.Pow(waypoint.Z-prior.Z,2));prior=waypoint;}
    if(length<bestLength){bestLength=length;destination=point;}
   }
   if(destination is not {} selected)throw new InvalidOperationException("no real47 GS35 ring point with an actual source-region Chase endpoint");
   WalkTo(selected.X,selected.Z); // real47 + native clock fence + real49 only
  }
  Check(approachDistance>3&&approachDistance<=4.5,"actual position within GS35 4.5m but beyond701 3m");
  int before=Skill().Casts.Count;Check(client.TryCastCombatPractice(target,35),"actual187 surviving GS35 root");
  Until(()=>Skill().Casts.Count==before+1&&(Skill().Casts[^1].Impacts.Any(x=>x.Damage>0)||Skill().Casts[^1].Status!="pending"),"actual first GS35 positive impact or natural terminal");
  var resolvedRoot=Skill().Casts[^1];Console.WriteLine($"SOURCE35 sequence={resolvedRoot.Sequence} status={resolvedRoot.Status} impacts={resolvedRoot.Impacts.Count} damage={resolvedRoot.Impacts.LastOrDefault()?.Damage} hpAfter={resolvedRoot.Impacts.LastOrDefault()?.HpAfter} pending={host.InspectMobileCombatChase().Pending} decision={host.InspectMobileCombatChaseDecisions()} announcement={client.SystemAnnouncements.LastOrDefault()}");
  if(Skill().Casts[^1].Impacts.Any(x=>x.Damage>0)&&!host.CaptureOrdinaryCreature(8,28732).IsDead)
   Check(host.InspectMobileCombatChase().Pending==1,"first positive impact captures actual owner");
 }

 var capture=host.InspectMobileCombatChase();var held=WanderClock(28732);int observedPending=0;
 Check(capture.Pending==1&&capture.Character==character&&capture.CastSequence==Skill().Casts[^1].Sequence,"coexisting capture is only actual28732 and current actor/cast");
 Check(ReferenceEquals(capture.NpcRoot,ActualEntry(28732).Creature.InspectRuntime().RootLifetime),"Chase holds actual28732 runtime root");
 Check(otherIds.All(uid=>!ReferenceEquals(capture.NpcRoot,ActualEntry(uid).Creature.InspectRuntime().RootLifetime)),"other28 actual roots do not inherit single-target Chase");
 int beforeRetaliations=host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0;
 var start=host.CaptureOrdinaryCreature(8,28732);
 Until(()=>
 {
  var current=host.InspectMobileCombatChase();
  if(current.Pending!=0)
  {
   observedPending++;
   var clockState=WanderClock(28732);
   if(!ReferenceEquals(current.NpcRoot,capture.NpcRoot)||clockState.Gate!=held.Gate||clockState.Offset!=held.Offset)
    throw new Exception("captured28732 wander RNG advanced or Chase root changed");
   if(otherIds.Any(uid=>!ReferenceEquals(others[uid].Clock.Owner,WanderClock(uid).Owner)))
    throw new Exception("single-target capture replaced another Field wander clock");
  }
  return current.Pending==0;
 },"finite coexisting Chase completion");
 Check(observedPending>0,"captured28732 was observed while its independent wander stream stayed paused");
 Check((host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0)==beforeRetaliations+1,"coexisting Chase naturally reaches unchanged701 once");
 var receipt=host.Store.State.MobileMetricRecords[character].Retaliations![^1];
 Check(receipt.CastSequence==capture.CastSequence&&receipt.Trace.SkillId==701,"coexisting701 belongs to exact captured cause");
 Check(host.CaptureOrdinaryCreature(8,28732).Position!=start.Position,"captured source position actually advances toward current Hero");
 long afterCapture=host.MobileBootstrapDiagnostics.Accepted;
 Until(()=>host.MobileBootstrapDiagnostics.Accepted-afterCapture>=74,"two actual wander scheduling windows after capture");
 Check(otherIds.All(uid=>ReferenceEquals(others[uid].Clock.Owner,WanderClock(uid).Owner)&&WanderClock(uid).Stamp>others[uid].Clock.Stamp),"all other28 independent source scheduler clocks continue across Chase");
 Check(otherIds.All(uid=>ReferenceEquals(others[uid].Creature.CreationIdentity,host.CaptureOrdinaryCreature(8,uid).CreationIdentity)&&host.CaptureOrdinaryCreature(8,uid).ResourceState.Hp==144),"single-target Chase preserves other28 creations and HP");
 Console.WriteLine($"FIELD_CHASE_COEXISTENCE captureUid=28732 pendingObservations={observedPending} otherClocks=28 acceptedAfterCapture={host.MobileBootstrapDiagnostics.Accepted-afterCapture}; HP capability negotiated, no extra medicine grant fixture");
}
try
{
 // Strict launch parser/default/dependency checks, without starting external game software.
 Check(!MobileCombatDensityWanderLaunchOptions.Parse([],true,true,true),"DensityWander defaults false");
 Check(MobileCombatDensityWanderLaunchOptions.Parse(["--mobile-combat-density-wander","true"],true,true,true),"DensityWander exact enabled pair");
 Check(MobileCombatDensityLaunchOptions.Parse(["--mobile-combat-density","true","--mobile-combat-density-wander","true"],true,true),"Density parser does not steal child flag");
 foreach(var bad in new[]{new[]{"--mobile-combat-density-wander","TRUE"},new[]{"--mobile-combat-density-wander=true"},new[]{"--mobile-combat-density-wander","true","--mobile-combat-density-wander","false"}})
 {bool rejected=false;try{MobileCombatDensityWanderLaunchOptions.Parse(bad,true,true,true);}catch(InvalidDataException){rejected=true;}Check(rejected,"DensityWander malformed flag rejected");}
 foreach(var dependencies in new[]{(false,true),(true,false),(false,false)})
 {bool rejected=false;try{MobileCombatDensityWanderLaunchOptions.Parse(["--mobile-combat-density-wander","true"],true,dependencies.Item1,dependencies.Item2);}catch(InvalidDataException){rejected=true;}Check(rejected,"DensityWander requires Wander and Density");}
 Check(!MobileCombatFieldWanderLaunchOptions.Parse([],true,true,true),"FieldWander defaults false");
 Check(MobileCombatFieldWanderLaunchOptions.Parse(["--mobile-combat-field-wander","true"],true,true,true),"FieldWander exact enabled pair");
 Check(MobileCombatFieldLaunchOptions.Parse(["--mobile-combat-field","true","--mobile-combat-field-wander","true"],true,true),"Field parser does not steal child flag");
 foreach(var bad in new[]{new[]{"--mobile-combat-field-wander","TRUE"},new[]{"--mobile-combat-field-wander=true"},new[]{"--mobile-combat-field-wander","true","--mobile-combat-field-wander","false"}})
 {bool rejected=false;try{MobileCombatFieldWanderLaunchOptions.Parse(bad,true,true,true);}catch(InvalidDataException){rejected=true;}Check(rejected,"FieldWander malformed flag rejected");}
 foreach(var dependencies in new[]{(false,true),(true,false),(false,false)})
 {bool rejected=false;try{MobileCombatFieldWanderLaunchOptions.Parse(["--mobile-combat-field-wander","true"],true,dependencies.Item1,dependencies.Item2);}catch(InvalidDataException){rejected=true;}Check(rejected,"FieldWander requires DensityWander and Field");}
 host.StartAsync().GetAwaiter().GetResult();relay=new AttributeCaptureProxy(host.Port);Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),"actual local TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 var selectedIds=new uint[]{28732,28733,28734,28735};
 var fieldDefinitions=MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true).Where(d=>d.PrototypeId==1183).ToArray();
 var beforeAdmission=fieldDefinitions.ToDictionary(d=>d.SpawnId,d=>host.CaptureOrdinaryCreature(8,d.SpawnId));
 foreach(var definition in fieldDefinitions)
 {var actual=beforeAdmission[definition.SpawnId];Check(actual.Position==new Vector3f(definition.X,definition.Y,definition.Z)&&!actual.Move.IsMoving,"actual original spawn position before map8 observer "+definition.SpawnId);}
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28735,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 Check(client.CanUseCombatFieldWander&&scope.AllowCombatFieldWander&&client.CanUseCombatHpMedicine&&client.CanUseCombatChase,"actual negotiated FieldWander plus HP and Chase capabilities");
 Check(fieldDefinitions.Length==29&&fieldDefinitions.Select(d=>d.SpawnId).Distinct().Count()==29&&fieldDefinitions.Select(d=>(d.X,d.Y,d.Z)).Distinct().Count()==29,"29 exact distinct configured source points; duplicate28741 excluded");
 Until(()=>fieldDefinitions.All(d=>scope.Registry.FindController(ObjGuid.Create(d.SpawnId,10)) is {} known&&scope.Current(known)),"all29 actual visible current client creations");
 Check(fieldDefinitions.All(d=>scope.AllowsCombatWander(ObjGuid.Create(d.SpawnId,10)))&&!scope.AllowsCombatWander(ObjGuid.Create(28741,10)),"all29 exact path consumers admitted; overlapping omitted28741 denied");
 foreach(uint uid in selectedIds)
 {
  var original=beforeAdmission[uid];
  Until(()=>host.CaptureOrdinaryCreature(8,uid).Move.IsMoving&&host.CaptureOrdinaryCreature(8,uid).Position!=original.Position&&host.CaptureOrdinaryCreature(8,uid).Revision>original.Revision,"actual moving source owner "+uid);
  Check(ReferenceEquals(original.CreationIdentity,host.CaptureOrdinaryCreature(8,uid).CreationIdentity),"movement keeps actual creation "+uid);
  var entry=ActualEntry(uid);var current=entry.Creature.Capture();var projected=entry.Creature.InspectProjectedState();var runtime=entry.Creature.InspectRuntime();
  Check(runtime.Action==1&&runtime.PoolResolvesSame&&runtime.SameFifo&&runtime.AttributeOwnerIsSelf&&runtime.OwnsOccupancy,"actual moving source action1 FIFO/pool/occupancy "+uid);
  Check(projected.SourcePoint.ClassifiedNativeX==projected.Location.BaseX+(projected.Location.OffsetX>>10)&&projected.SourcePoint.ClassifiedNativeY==projected.Location.BaseY+(projected.Location.OffsetY>>10),"actual current sourcepoint synchronized "+uid);
  Check(projected.World.CopyOverlay(0x1170)[projected.SourcePoint.Location.CellY*16+projected.SourcePoint.Location.CellX]==1,"actual current private occupancy cell "+uid);
  Console.WriteLine($"FIELD_SOURCE uid={uid} revision={current.Revision} action={runtime.Action} native={projected.SourcePoint.ClassifiedNativeX},{projected.SourcePoint.ClassifiedNativeY} metric={current.Position} creationSame={ReferenceEquals(original.CreationIdentity,current.CreationIdentity)}");
  Until(()=>relay.Attributes.Any(p=>p.Opcode==215&&new PacketReader(p.Payload).Guid()==ObjGuid.Create(uid,10)),"actual215 for "+uid);
  Until(()=>relay.Attributes.Any(p=>p.Opcode==217&&new PacketReader(p.Payload).Guid()==ObjGuid.Create(uid,10)),"actual217 for "+uid);
 }
 var untouchedIds=fieldDefinitions.Where(d=>d.SpawnId!=28735).Select(d=>d.SpawnId).ToArray();
 var untouchedCreations=untouchedIds.ToDictionary(uid=>uid,uid=>host.CaptureOrdinaryCreature(8,uid).CreationIdentity);
 // The representative loop already proved this root moving and received its217.
 // Keep that real first-movement evidence; do not require an extra random gate
 // before entering the existing current-position47/cast consumer below.
 var initial=beforeAdmission[28735];
 var moving=host.CaptureOrdinaryCreature(8,28735);
 Check(ReferenceEquals(initial.CreationIdentity,moving.CreationIdentity)&&moving.Revision>initial.Revision,"movement advances revision without replacing creation");
 Check(moving.ResourceState.Hp==144,"movement alone preserves actual HP");
 Until(()=>relay.Attributes.Any(p=>p.Opcode==215),"actual215 movement producer");
 Check(scope.Current(target)&&ReferenceEquals(identity,target.CreationIdentity),"215 keeps actual client creation");
 int movingRoots=0,movingImpacts=0;
 int casts=0;while(!host.CaptureOrdinaryCreature(8,28735).IsDead&&Skill().Gas>0)
 {
  Check(casts++<10,"finite actual Gas budget");ms+=5001;clock.Advance(2100);
  bool ReadyToCast()
  {
   var actual=host.CaptureOrdinaryCreature(8,28735);var hero=client.RepeatedPath!.Motion.Position;
   double dx=actual.Position.X-hero.X,dz=actual.Position.Z-hero.Z;
   return actual.Move.IsMoving&&scope.Project(target).Moving&&dx*dx+dz*dz<=9&&client.CanCastCombatPractice(target);
  }
  // Test driver follows newly received positions with real47. A previous stop point
  // is not a promise that a freely moving source target will return to that range.
  long approachEnd=Environment.TickCount64+60000;
  while(!ReadyToCast())
  {
   var chase=target.Snapshot().Body.Locatable.Position;var hero=client.RepeatedPath!.Motion.Position;
   if(Math.Pow(chase.X-hero.X,2)+Math.Pow(chase.Z-hero.Z,2)>1)WalkTo(chase.X,chase.Z,.5);
   long frame=host.MobileBootstrapDiagnostics.Accepted;
   Until(()=>ReadyToCast()||host.MobileBootstrapDiagnostics.Accepted-frame>=80,"actual moving target observation window");
   if(Environment.TickCount64>approachEnd)
   {
    var actual=host.CaptureOrdinaryCreature(8,28735);
    throw new TimeoutException($"moving approach actual={actual.Position} moving={actual.Move.IsMoving} hero={client.RepeatedPath!.Motion.Position} held={target.Snapshot().Body.Locatable.Position} projectedMoving={scope.Project(target).Moving} canCast={client.CanCastCombatPractice(target)} state={client.CombatPractice.State} error={client.CombatPractice.Error}");
   }
  }
  if(host.CaptureOrdinaryCreature(8,28735).Move.IsMoving)movingRoots++;int beforeCount=Skill().Casts.Count;int beforeEvents=client.CombatPracticeEvents.Count;int beforeHealthPackets=relay.Attributes.Count(p=>p.Opcode==85&&new PacketReader(p.Payload).Guid()==guid);
  var storedMetric=host.Store.State.MobileMetricRecords[character];Console.WriteLine($"CAST_DIAGNOSTIC motion={client.RepeatedPath!.Motion.Position} facing={client.RepeatedPath.Motion.Direction} target={target.Snapshot().Body.Locatable.Position} storedPoint={MobileMetricStorePolicy.Point(storedMetric)} storedFacing={MobileMetricStorePolicy.Facing(storedMetric)}");
  Check(client.TryCastCombatPractice(target),"actual187 submitted");Until(()=>Skill().Casts.Count==beforeCount+1&&Skill().Casts[^1].Status!="pending","actual source resolution");var receipt=Skill().Casts[^1];Check(receipt.Target.TargetUid==28735&&receipt.Impacts.All(i=>i.TargetBefore.TargetUid==28735),"only selected28735 in actual root/impact receipts");Check(untouchedIds.All(uid=>host.CaptureOrdinaryCreature(8,uid).ResourceState.Hp==144),"other28 target HP unchanged");Check(receipt.GasAfter==receipt.GasBefore-1,"actual Gas debit retained for moving target");
  if(receipt.Impacts.Count==0){Check(receipt.Status=="cancelled","out-of-range moving target cancels without fake damage");continue;}
  if(receipt.Impacts.Any(i=>i.TargetBefore.Revision>receipt.Target.Revision))movingImpacts++;
  Check(receipt.Impacts.All(i=>i.TargetBefore.CreationGeneration==receipt.Target.CreationGeneration),"moving impact preserves durable target identity");
  Until(()=>client.CombatPracticeEvents.Skip(beforeEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)>=receipt.Impacts.Count,"actual hurt wire");Check(ReferenceEquals(identity,target.CreationIdentity)&&scope.Current(target),"same actual target creation");
  var last=receipt.Impacts[^1];Check(receipt.Impacts.All(i=>i.HpAfter==i.TargetBefore.Hp-i.Damage),"each impact uses its actual proved current HP");
  if(last.HpAfter==0){Until(()=>host.CaptureOrdinaryCreature(8,28735).IsDead&&target.Snapshot().Body.Unit.IsDead,"actual source death171");Check(host.CaptureOrdinaryCreature(8,28735).ResourceState.Hp==1,"source command8 HP1 while dead");break;}
  void PrintHealth()
  {
   var actual=host.CaptureOrdinaryCreature(8,28735);var held=target.Snapshot().Body;
   var raw=relay.Attributes.Where(p=>p.Opcode==85&&new PacketReader(p.Payload).Guid()==guid).Select(p=>AttributeCodec.Decode(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload),ObjectPropertyType.Creature)).ToArray();
   Console.WriteLine($"HP_SAMPLE_DIAGNOSTIC receipt={last.HpAfter} host={actual.ResourceState.Hp}/{actual.ResourceState.MaxHp} held={held.Values64[3]}/{held.Values64[4]} accepted={host.MobileBootstrapDiagnostics.Accepted} samples={host.MobileBootstrapDiagnostics.Samples} revision={actual.Revision} position={actual.Position} moving={actual.Move.IsMoving} raw85count={raw.Length} raw85tail="+string.Join(";",raw.TakeLast(8).Select(u=>string.Join(",",u.Values.Select(v=>$"{v.Index}:{v.AsSigned64()}")))));
   Console.Out.Flush();
  }
  PrintHealth();
  try{Until(()=>
  {
   long actual=host.CaptureOrdinaryCreature(8,28735).ResourceState.Hp;
   var packets=relay.Attributes.Where(p=>p.Opcode==85&&new PacketReader(p.Payload).Guid()==guid).ToArray();
   if(packets.Length<=beforeHealthPackets)return false;
   var latest=AttributeCodec.Decode(new Jianxia2.MobileWorldProtocol.Packet(packets[^1].Opcode,packets[^1].Payload),ObjectPropertyType.Creature);
   return actual>=last.HpAfter&&actual<=144&&target.Snapshot().Body.Values64[3]==actual&&latest.Values.Any(v=>v.Index==3&&v.AsSigned64()==actual);
  },"natural sampled85 current HP including original idle regeneration");}
  catch(TimeoutException){PrintHealth();throw;}
  PrintHealth();
 }
 Check(host.CaptureOrdinaryCreature(8,28735).IsDead,"natural death required within actual Gas budget; no seed/HP override");
 Console.WriteLine($"MOVING_CAST_DIAGNOSTIC roots={movingRoots} impacts={movingImpacts} casts={casts}");
 Check(movingRoots>0&&movingImpacts>0,"actual cast while moving and later-revision impact reached");
 Check(!client.CanCastCombatPractice(target),"old corpse cannot cast");
 var waitOwner=host.InspectMobileCombatRespawnWait(28735);
 Check(waitOwner.DelayFrames==540&&waitOwner.Runtime.IsDead,"actual owned source respawn delay540");
 long observedDeathFrame=host.MobileBootstrapDiagnostics.Accepted;
 // Advance the actual accepted-frame producer, not a wall-clock respawn timer.
 Until(()=>scope.Registry.FindController(guid) is {} next&&!ReferenceEquals(next.CreationIdentity,identity),"automatic source-deadline reconstruction82");
 long observedNewFrame=host.MobileBootstrapDiagnostics.Accepted;
 var replacement=scope.Registry.FindController(guid)!;
 var rebuiltOwner=host.InspectMobileCombatRespawnWait(28735);
 Check(!ReferenceEquals(waitOwner.Creation,rebuiltOwner.Creation)&&rebuiltOwner.DelayFrames==540,"actual root replaced and new source delay initialized");
 Console.WriteLine($"AUTO_RESPAWN observedDeathFrame={observedDeathFrame} observedNew82Frame={observedNewFrame} acceptedDelta={observedNewFrame-observedDeathFrame}; reception lag means these are not exact source deadlines");
 Check(observedNewFrame>observedDeathFrame,"actual accepted frames progressed");
 Check(ReferenceEquals(scope,client.OrdinaryScope)&&!scope.Current(target)&&scope.Current(replacement),"same scope old creation retired and new creation current");
 var fresh=replacement.Snapshot().Body;
 Check(fresh.Values64[3]==144&&fresh.Values64[4]==144&&!fresh.Unit.IsDead,"actual fresh new82 HP144 and nondead");
 var sourceSpawn=fieldDefinitions.Single(d=>d.SpawnId==28735);
 Check(fresh.Locatable.Position==new Vector3f(sourceSpawn.X,sourceSpawn.Y,sourceSpawn.Z),"actual replacement82 restores original configured position");
 var lifecycle=relay.Attributes.ToArray().Where(p=>p.Opcode is 82 or 83).Where(p=>p.Opcode==83?MobileWorldCodec.DecodeRemoveObject(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload))==guid:MobileWorldCodec.DecodeCreateObject(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload),client.HeroGuid).Guid==guid).ToArray();
 Check(lifecycle.Length==3&&lifecycle[0].Opcode==82&&lifecycle[1].Opcode==83&&lifecycle[2].Opcode==82,"actual TCP initial82 old83 new82 exact GUID order without2437");
 var rebuiltStart=host.CaptureOrdinaryCreature(8,28735);
 long lastWanderDiagnostic=host.MobileBootstrapDiagnostics.Accepted;
 Until(()=>
 {
  var actual=host.CaptureOrdinaryCreature(8,28735);
  if(host.MobileBootstrapDiagnostics.Accepted-lastWanderDiagnostic>=592)
  {
   lastWanderDiagnostic=host.MobileBootstrapDiagnostics.Accepted;
   var entry=ActualEntry(28735);var runtime=entry.Creature.InspectRuntime();
   var clocks=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileWanderClocks",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)!;
   var current=clocks[(uint)28735]!;object? Read(string name)=>current.GetType().GetField(name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(current);
   Console.WriteLine($"NEW_WANDER_DIAGNOSTIC accepted={lastWanderDiagnostic} revision={actual.Revision} enabled={entry.Creature.PracticeWanderEnabled} live={actual.Live} dead={actual.IsDead} action={runtime.Action} sameCreation={ReferenceEquals(Read("Creation"),actual.CreationIdentity)} stamp={Read("Stamp")} decision={Read("LastDecision")} attemptFrame={Read("LastAttemptFrame")} attempt={Read("LastAttempt")} gate={Read("Gate")} offset={Read("Offset")} position={actual.Position} maxConcurrentMoving={maxConcurrentMoving}");
  }
  return actual.Move.IsMoving&&actual.Position!=rebuiltStart.Position;
 },"new actual creation resumes configured wandering after natural gate/navigation rejection",60000);
 Check(!host.CaptureOrdinaryCreature(8,28735).IsDead,"new wandering root remains alive");
 Check(untouchedIds.All(uid=>ReferenceEquals(untouchedCreations[uid],host.CaptureOrdinaryCreature(8,uid).CreationIdentity)&&host.CaptureOrdinaryCreature(8,uid).ResourceState.Hp==144),"other28 roots unchanged across selected death/new creation");
 ChaseCoexistence();
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(replacement),"new creation retired on leave");
 client.Disconnect();
 using(var oldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true,enableCombatField:true,enableCombatWander:true,enableCombatDensityWander:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableCombatRetaliation:true,enableCombatChase:true))
 {
  Check(oldClient.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old Field+DensityWander peer actual TCP");
  T OldCall<T>(ushort op,Versioned request)where T:Versioned
  {string id=oldClient.SendControl(op,request);T? value=null;Until(()=>{oldClient.Pump();while(oldClient.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"old peer response");return value!;}
  var auth=OldCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
  Check(auth.Success&&auth.CombatWanderAccepted&&auth.CombatDensityAccepted&&auth.CombatDensityWanderAccepted&&auth.CombatFieldAccepted&&auth.CombatHpMedicineAccepted&&auth.CombatChaseAccepted&&!auth.CombatFieldWanderAccepted,"legacy peer never silently negotiates FieldWander");
  Check(!OldCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"legacy capability saved map8 admission denied");
  Check(oldClient.OrdinaryScope is null&&!oldClient.ObservedOpcodes.Contains((ushort)215),"legacy peer receives no fake-static or unknown moving map8");
 }
 Console.WriteLine($"FINALPASS {checks} actual field29 visibility and selected-moving-owner checks; no2437; maxConcurrentMoving={maxConcurrentMoving}; acceptedDelta={observedNewFrame-observedDeathFrame}");
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();}}
