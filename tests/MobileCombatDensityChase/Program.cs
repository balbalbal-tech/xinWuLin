using System.Text.Json;
using Jianxia2.MobileMetric;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=8)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root mode(hit|expiry|leave|capability) npcUid(28732|28733|28734)");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]),mode=args[6];
if(mode is not ("hit" or "expiry" or "leave" or "capability"))throw new ArgumentException("mode");
uint npcUid=uint.Parse(args[7],System.Globalization.CultureInfo.InvariantCulture);
if(npcUid is not (28732 or 28733 or 28734))throw new ArgumentException("exact three-NPC domain");
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int checks=0;long ms=0;uint character=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatFuhu:true,enableCombatRetaliation:true,enableCombatWander:true,enableCombatChase:true,enableCombatDensity:true,enableCombatDensityWander:true,enableCombatDensityChase:mode!="capability");
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatFuhu:true,EnableCombatRetaliation:true,EnableCombatWander:true,EnableCombatChase:true,EnableCombatDensity:true,EnableCombatDensityWander:true,EnableCombatDensityChase:true)),clock);
var host=NewHost();
AttributeCaptureProxy? relay=null;
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();client.OrdinaryScope?.AdvanceStopCorrections(.056f);if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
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
// Read-only actual source planner inspection; no runtime writes or bypass.
MobileOrdinaryMapEntry ActualEntry(uint uid)
{
 var maps=(MobileOrdinaryMapEntries)(typeof(BusinessServer).GetField("_mobileOrdinaryMaps",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)??throw new Exception("actual map owner missing"));
 return maps.Find(8,uid)??throw new Exception("actual target missing");
}
bool HasActualChaseRoute(Vec3 heroPoint)
{
 var actual=host.CaptureOrdinaryCreature(8,npcUid);var creature=ActualEntry(npcUid).Creature;
 double angle=Math.Atan2(actual.Position.Z-heroPoint.Z,actual.Position.X-heroPoint.X);
 for(int sample=0;sample<16;sample++)
 {
  double theta=angle+sample*Math.PI/8;
  if(creature.InspectPracticeChasePlan(new MetricPoint(heroPoint.X+2.5*Math.Cos(theta),heroPoint.Z+2.5*Math.Sin(theta)))=="ready")return true;
 }
 return false;
}
StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("actual practice owner missing");
void Reject(Action action,string label){bool refused=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException){refused=true;}Check(refused,label);}
Check(host.InspectMobileCombatChaseTargets().SequenceEqual(new uint[]{28732,28733,28734}),"exact three source identities; never Field29");
Check(!MobileCombatDensityChaseLaunchOptions.Parse([],true,true,true),"density chase default off");
string[] densityAllFlags=["--mobile-combat-density","true","--mobile-combat-density-wander","true","--mobile-combat-density-chase","true"];
bool parsedDensity=MobileCombatDensityLaunchOptions.Parse(densityAllFlags,true,true);
bool parsedWander=MobileCombatDensityWanderLaunchOptions.Parse(densityAllFlags,true,true,parsedDensity);
Check(parsedDensity&&parsedWander&&MobileCombatDensityChaseLaunchOptions.Parse(densityAllFlags,true,true,parsedWander),"full Godot density parser chain admits three independent exact flags");
Check(!MobileCombatDensityLaunchOptions.Parse(["--mobile-combat-density-chase","false"],true,true),"child flag does not accidentally enable parent density");
Reject(()=>MobileCombatDensityLaunchOptions.Parse(["--mobile-combat-density-unknown","true"],true,true),"parent still rejects unknown density prefix");
Reject(()=>MobileCombatDensityChaseLaunchOptions.Parse(["--mobile-combat-density-chase-extra","true"],true,true,true),"child rejects malformed known prefix");
Check(!MobileCombatDensityChaseLaunchOptions.Parse(["--mobile-combat-density-chase","false"],false,false,false),"density false preserves old domain");
Check(MobileCombatDensityChaseLaunchOptions.Parse(["--mobile-combat-density-chase","true"],true,true,true),"density strict independent opt-in");
Reject(()=>MobileCombatDensityChaseLaunchOptions.Parse(["--mobile-combat-density-chase","true"],true,false,true),"density requires chase");
Reject(()=>MobileCombatDensityChaseLaunchOptions.Parse(["--mobile-combat-density-chase","true"],true,true,false),"density requires density wander");
Reject(()=>MobileCombatDensityChaseLaunchOptions.Parse(["--mobile-combat-density-chase","1"],true,true,true),"density rejects nonboolean flag");
Reject(()=>MobileCombatDensityChaseLaunchOptions.Parse(["--mobile-combat-density-chase","true","--mobile-combat-density-chase","true"],true,true,true),"density rejects duplicate flag");
Check(!JsonSerializer.Serialize(new AuthRequest()).Contains("CombatDensityChase")&&!JsonSerializer.Serialize(new ResumeRequest()).Contains("CombatDensityChase")&&!JsonSerializer.Serialize(new AuthResult()).Contains("CombatDensityChase"),"disabled density capability absent from all auth wire shapes");
Check(!MobileCombatChaseLaunchOptions.Parse([],true,true,true),"chase default off");
Check(!MobileCombatChaseLaunchOptions.Parse(["--mobile-combat-chase","false"],false,false,false),"explicit false preserves old domain");
Check(MobileCombatChaseLaunchOptions.Parse(["--mobile-combat-chase","true"],true,true,true),"strict independent opt-in");
Reject(()=>MobileCombatChaseLaunchOptions.Parse(["--mobile-combat-chase","true"],true,false,true),"requires wander");
Reject(()=>MobileCombatChaseLaunchOptions.Parse(["--mobile-combat-chase","true"],true,true,false),"requires retaliation");
Reject(()=>MobileCombatChaseLaunchOptions.Parse(["--mobile-combat-chase","1"],true,true,true),"reject nonboolean flag");
Reject(()=>MobileCombatChaseLaunchOptions.Parse(["--mobile-combat-chase","true","--mobile-combat-chase","true"],true,true,true),"reject duplicate chase flag");
Check(!JsonSerializer.Serialize(new AuthRequest()).Contains("CombatChase"),"disabled auth request omits capability");
try
{
 host.StartAsync().GetAwaiter().GetResult();relay=new AttributeCaptureProxy(host.Port);Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),"actual local TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 int learnedGas=Skill().Gas;uint learnedProbability=Skill().ProbabilitySeed,learnedBytes=Skill().ByteSeed;int learnedCasts=Skill().Casts.Count;
 Practice(()=>client.TryOpenCombatPractice(46),"Fuhu real open46");Practice(()=>client.TryLearnCombatPractice(46),"Fuhu real learn46");
 Check(Skill().FuhuLearning is {SkillId:46,SkillLevel:1,ActualLevel:2},"actual durable L2 FuhuL1 learning receipt");
 Check(Skill().Gas==learnedGas&&Skill().ProbabilitySeed==learnedProbability&&Skill().ByteSeed==learnedBytes&&Skill().Casts.Count==learnedCasts,"Fuhu learning preserves Gas RNG cast sequence");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,46}),"actual learned35 and46 state without Second capability");
 Check(client.Presentation.CurrentMp==100&&client.Presentation.CurrentMaxMp==100,"actual cold82 mana100");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);
 var priorRuntime=host.MobileAdmissionDiagnostics.Handle;
 Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");
 if(mode=="capability")
 {
  Until(()=>{client.AdvanceRepeated(.056);return host.MobileAdmissionDiagnostics.LastFailure?.Contains("mobile_density_chase_map_requires_capability",StringComparison.Ordinal)==true;},"legacy chase peer refused at actual map8 portal");
  Check(client.CanUseCombatChase&&client.CanUseCombatDensityWander&&!client.CanUseCombatDensityChase,"old peer retains explicit old capabilities only");
  Check(client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Map!.InstanceGuid.MapId==25,"missing new capability stays on old actual map25");
  Check(ReferenceEquals(priorRuntime,host.MobileAdmissionDiagnostics.Handle),"map8 refusal does not replace actual player root");
  Check(host.InspectMobileCombatChaseOwners().Length==0,"map8 refusal creates no NPC owner");
  Console.WriteLine($"FINALPASS {checks} actual density chase capability checks; no target override");return;
 }
 Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(npcUid,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 Check(client.CanUseCombatChase&&client.CanUseCombatDensityChase&&client.CanUseCombatDensityWander,"independent density chase accepted with chase and density wander");
 // Approach only through real47 navigation. GS35 root UseRange=144/32=4.5m
 // can survive one positive hit at HP144, unlike deterministic lethal Fuhu46.
 // Capture after the FIRST impact, not after a child may naturally cancel/kill.
 // The existing child range remains 96/32=3m and is never widened for this test.
 int tries=0;
 while(host.InspectMobileCombatChase(npcUid).Pending==0)
 {
  Check(tries++<10,"finite natural GS35 hit budget within real Gas10");
  if(host.CaptureOrdinaryCreature(8,npcUid).IsDead)
  {
   var old=target;Until(()=>scope.Registry.FindController(guid) is {} fresh&&!ReferenceEquals(fresh.CreationIdentity,old.CreationIdentity),"natural respawn");target=scope.Registry.FindController(guid)!;
  }
  // Cool down BEFORE approach. Route arclength trimming is not Euclidean
  // distance; select a genuinely navigable point on the current 4m ring.
  ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,35),"real GS35 ready");
  var ringNav=NavigationMesh.Load(west);long approachDeadline=Environment.TickCount64+15000;double approachDistance=double.NaN;
  while(true)
  {
   Until(()=>!host.CaptureOrdinaryCreature(8,npcUid).Move.IsMoving&&client.CanCastCombatPractice(target,35),"natural idle GS35 approach opportunity");
   var actualPosition=host.CaptureOrdinaryCreature(8,npcUid).Position;var heroPosition=client.RepeatedPath!.Motion.Position;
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
  var resolvedRoot=Skill().Casts[^1];Console.WriteLine($"SOURCE35 sequence={resolvedRoot.Sequence} status={resolvedRoot.Status} impacts={resolvedRoot.Impacts.Count} damage={resolvedRoot.Impacts.LastOrDefault()?.Damage} hpAfter={resolvedRoot.Impacts.LastOrDefault()?.HpAfter} pending={host.InspectMobileCombatChase(npcUid).Pending} decision={host.InspectMobileCombatChaseDecisions()} announcement={client.SystemAnnouncements.LastOrDefault()}");
  if(Skill().Casts[^1].Impacts.Any(x=>x.Damage>0)&&!host.CaptureOrdinaryCreature(8,npcUid).IsDead)
   Check(host.InspectMobileCombatChase(npcUid).Pending==1,"first positive impact captures actual owner");
 }
 var capture=host.InspectMobileCombatChase(npcUid);
 Check(capture.Character==character&&capture.CastSequence==Skill().Casts[^1].Sequence,"exact actor and cast capture");
 var owners=host.InspectMobileCombatChaseOwners();
 Check(owners.Length==1&&owners[0].NpcUid==npcUid&&owners[0].Character==character&&owners[0].CastSequence==capture.CastSequence,"exact NPC and actor locks share one captured context");
 var original=host.CaptureOrdinaryCreature(8,npcUid);var actualRoot=capture.NpcRoot;
 var hp=host.Store.State.AdventurePlayers[character].Hp;int beforeRetaliations=host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0;
 Until(()=>host.CaptureOrdinaryCreature(8,npcUid).Move.IsMoving,"actual command2 chase establishment");
 var start=host.CaptureOrdinaryCreature(8,npcUid);
 Check(ReferenceEquals(original.CreationIdentity,start.CreationIdentity),"chase keeps creature creation");
 Check(ReferenceEquals(actualRoot,host.InspectMobileCombatChase(npcUid).NpcRoot),"chase keeps actual NPC root");
 Check(host.Store.State.AdventurePlayers[character].Hp==hp,"no damage before 3m arrival");
 if(mode=="hit")
 {
  Until(()=>(host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0)>beforeRetaliations,"actual chase reaches 3m and commits701");
  var receipt=host.Store.State.MobileMetricRecords[character].Retaliations![^1];
  var stopped=host.CaptureOrdinaryCreature(8,npcUid);var motion=host.InspectMobileCombatChaseMotion(npcUid);
  Check(receipt.CastSequence==capture.CastSequence&&receipt.Trace.SkillId==701&&receipt.Trace.SkillLevel==2,"unchanged source701 exact cast ledger");
  Check(stopped.Live&&!stopped.IsDead&&!stopped.Move.IsMoving&&ReferenceEquals(stopped.CreationIdentity,original.CreationIdentity),"arrival liveStop keeps live creation");
  Check(motion.Runtime.QueueCount==0&&motion.Queue.PendingCount==0&&motion.Queue.RouteToken is null&&motion.Queue.CurrentToken is null&&motion.Runtime.Action==0,"arrival clears actual FIFO and current route/command");
  Check(ReferenceEquals(motion.Runtime.RootLifetime,actualRoot)&&motion.Runtime.PoolResolvesSame&&motion.Runtime.OwnsOccupancy,"arrival keeps actual registered occupied root");
  Check(stopped.Position!=start.Position,"authoritative NPC position actually advanced");
  Check(stopped.ResourceState.Hp>=start.ResourceState.Hp&&stopped.ResourceState.Hp<=144&&stopped.ResourceState.MaxHp==start.ResourceState.MaxHp&&stopped.ResourceState.Mp==start.ResourceState.Mp,"live stop preserves resources with existing idle HP producer");
  Until(()=>client.CombatRetaliationEvents.Any(x=>x.FinalHp==receipt.HpAfter&&x.Damage==receipt.AppliedDamage),"real176 target feedback");
  Until(()=>client.Presentation.CurrentHp==receipt.HpAfter,"real85 hero health");
  var packets=relay!.Attributes.ToArray();int hurt=Array.FindLastIndex(packets,p=>p.Opcode==176&&MobileWorldCodec.DecodeUnitHurt(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload)).Target==client.HeroGuid);
  Check(hurt>=0&&packets.Take(hurt).Any(p=>p.Opcode==215)&&packets.Take(hurt).Last(p=>p.Opcode is 215 or 217).Opcode==217,"actual215 then217 before701 hurt publication");
  Check(host.InspectMobileCombatChase(npcUid).Pending==0,"one capture retires after one701 attempt");
  var ledger=host.Store.State.MobileMetricRecords[character].Retaliations!;
  Check(ledger.Zip(ledger.Skip(1)).All(pair=>pair.First.CastSequence<pair.Second.CastSequence),"global per-actor retaliation CastSequence monotonic");
 }
 else
 {
  if(mode=="expiry")clock.Advance(20001);
  else Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave while chasing");
  Until(()=>host.InspectMobileCombatChase(npcUid).Pending==0,"chase cancellation releases capture");
  var stopped=host.CaptureOrdinaryCreature(8,npcUid);var motion=host.InspectMobileCombatChaseMotion(npcUid);
  Check(stopped.Live&&!stopped.IsDead&&!stopped.Move.IsMoving&&ReferenceEquals(stopped.CreationIdentity,original.CreationIdentity),"cancellation liveStop retains current creature");
  Check(motion.Runtime.QueueCount==0&&motion.Queue.PendingCount==0&&motion.Queue.RouteToken is null&&motion.Queue.CurrentToken is null,"cancellation clears actual FIFO and route");
  Check(ReferenceEquals(motion.Runtime.RootLifetime,actualRoot),"cancellation does not retire NPC root");
  Check((host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0)==beforeRetaliations,"cancelled capture writes no delayed701 receipt");
 }
 Check(host.InspectMobileCombatChaseOwners().Length==0,"completion or cancellation releases NPC owner lock");
 Console.WriteLine($"FINALPASS {checks} actual density received-hit chase checks npc={npcUid} mode={mode}; no seed, HP, position or ledger override");
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();}}
