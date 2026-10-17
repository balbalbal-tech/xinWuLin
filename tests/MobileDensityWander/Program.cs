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
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
string username="densitywander"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWander:true,enableCombatDensity:true,enableCombatField:true,enableCombatDensityWander:true);
AttributeCaptureProxy? relay=null;
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWander:true,EnableCombatDensity:true,EnableCombatField:true,EnableCombatDensityWander:true)),clock);
void Until(Func<bool> done,string label,int timeoutMs=15000){long end=Environment.TickCount64+timeoutMs;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();maxConcurrentMoving=Math.Max(maxConcurrentMoving,new uint[]{28732,28733,28734}.Count(uid=>host.CaptureOrdinaryCreature(8,uid).Move.IsMoving));client.Pump();client.OrdinaryScope?.AdvanceStopCorrections(.056f);if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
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
 host.StartAsync().GetAwaiter().GetResult();relay=new AttributeCaptureProxy(host.Port);Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),"actual local TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 var selectedIds=new uint[]{28732,28733,28734};
 var fieldDefinitions=MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true).Where(d=>d.PrototypeId==1183).ToArray();
 var beforeAdmission=fieldDefinitions.ToDictionary(d=>d.SpawnId,d=>host.CaptureOrdinaryCreature(8,d.SpawnId));
 foreach(var definition in fieldDefinitions)
 {var actual=beforeAdmission[definition.SpawnId];Check(actual.Position==new Vector3f(definition.X,definition.Y,definition.Z)&&!actual.Move.IsMoving,"actual original spawn position before map8 observer "+definition.SpawnId);}
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28733,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 Check(client.CanUseCombatDensityWander&&scope.AllowCombatDensityWander,"actual negotiated density wander capability");
 foreach(uint uid in selectedIds)
 {
  var original=beforeAdmission[uid];
  Until(()=>host.CaptureOrdinaryCreature(8,uid).Move.IsMoving&&host.CaptureOrdinaryCreature(8,uid).Position!=original.Position&&host.CaptureOrdinaryCreature(8,uid).Revision>original.Revision,"actual moving source owner "+uid);
  Check(ReferenceEquals(original.CreationIdentity,host.CaptureOrdinaryCreature(8,uid).CreationIdentity),"movement keeps actual creation "+uid);
  var entry=ActualEntry(uid);var current=entry.Creature.Capture();var projected=entry.Creature.InspectProjectedState();var runtime=entry.Creature.InspectRuntime();
  Check(runtime.Action==1&&runtime.PoolResolvesSame&&runtime.SameFifo&&runtime.AttributeOwnerIsSelf&&runtime.OwnsOccupancy,"actual moving source action1 FIFO/pool/occupancy "+uid);
  Check(projected.SourcePoint.ClassifiedNativeX==projected.Location.BaseX+(projected.Location.OffsetX>>10)&&projected.SourcePoint.ClassifiedNativeY==projected.Location.BaseY+(projected.Location.OffsetY>>10),"actual current sourcepoint synchronized "+uid);
  Check(projected.World.CopyOverlay(0x1170)[projected.SourcePoint.Location.CellY*16+projected.SourcePoint.Location.CellX]==1,"actual current private occupancy cell "+uid);
  Console.WriteLine($"DENSITY_SOURCE uid={uid} revision={current.Revision} action={runtime.Action} native={projected.SourcePoint.ClassifiedNativeX},{projected.SourcePoint.ClassifiedNativeY} metric={current.Position} creationSame={ReferenceEquals(original.CreationIdentity,current.CreationIdentity)}");
  Until(()=>relay.Attributes.Any(p=>p.Opcode==215&&new PacketReader(p.Payload).Guid()==ObjGuid.Create(uid,10)),"actual215 for "+uid);
  Until(()=>relay.Attributes.Any(p=>p.Opcode==217&&new PacketReader(p.Payload).Guid()==ObjGuid.Create(uid,10)),"actual217 for "+uid);
 }
 foreach(var definition in fieldDefinitions.Where(d=>!selectedIds.Contains(d.SpawnId)))
 {var actual=host.CaptureOrdinaryCreature(8,definition.SpawnId);Check(actual.Position==beforeAdmission[definition.SpawnId].Position&&!actual.Move.IsMoving&&!scope.AllowsCombatWander(ObjGuid.Create(definition.SpawnId,10)),"other Field target stays static "+definition.SpawnId);}
 var untouchedIds=new uint[]{28732,28734};
 var untouchedCreations=untouchedIds.ToDictionary(uid=>uid,uid=>host.CaptureOrdinaryCreature(8,uid).CreationIdentity);
 var initial=host.CaptureOrdinaryCreature(8,28733);
 Until(()=>host.CaptureOrdinaryCreature(8,28733).Move.IsMoving&&host.CaptureOrdinaryCreature(8,28733).Position!=initial.Position,"actual accepted-frame wandering movement");
 var moving=host.CaptureOrdinaryCreature(8,28733);
 Check(ReferenceEquals(initial.CreationIdentity,moving.CreationIdentity)&&moving.Revision>initial.Revision,"movement advances revision without replacing creation");
 Check(moving.ResourceState.Hp==144,"movement alone preserves actual HP");
 Until(()=>relay.Attributes.Any(p=>p.Opcode==215),"actual215 movement producer");
 Check(scope.Current(target)&&ReferenceEquals(identity,target.CreationIdentity),"215 keeps actual client creation");
 int movingRoots=0,movingImpacts=0;
 int casts=0;while(!host.CaptureOrdinaryCreature(8,28733).IsDead&&Skill().Gas>0)
 {
  Check(casts++<10,"finite actual Gas budget");ms+=5001;clock.Advance(2100);
  bool ReadyToCast()
  {
   var actual=host.CaptureOrdinaryCreature(8,28733);var hero=client.RepeatedPath!.Motion.Position;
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
    var actual=host.CaptureOrdinaryCreature(8,28733);
    throw new TimeoutException($"moving approach actual={actual.Position} moving={actual.Move.IsMoving} hero={client.RepeatedPath!.Motion.Position} held={target.Snapshot().Body.Locatable.Position} projectedMoving={scope.Project(target).Moving} canCast={client.CanCastCombatPractice(target)} state={client.CombatPractice.State} error={client.CombatPractice.Error}");
   }
  }
  if(host.CaptureOrdinaryCreature(8,28733).Move.IsMoving)movingRoots++;int beforeCount=Skill().Casts.Count;int beforeEvents=client.CombatPracticeEvents.Count;int beforeHealthPackets=relay.Attributes.Count(p=>p.Opcode==85&&new PacketReader(p.Payload).Guid()==guid);
  var storedMetric=host.Store.State.MobileMetricRecords[character];Console.WriteLine($"CAST_DIAGNOSTIC motion={client.RepeatedPath!.Motion.Position} facing={client.RepeatedPath.Motion.Direction} target={target.Snapshot().Body.Locatable.Position} storedPoint={MobileMetricStorePolicy.Point(storedMetric)} storedFacing={MobileMetricStorePolicy.Facing(storedMetric)}");
  Check(client.TryCastCombatPractice(target),"actual187 submitted");Until(()=>Skill().Casts.Count==beforeCount+1&&Skill().Casts[^1].Status!="pending","actual source resolution");var receipt=Skill().Casts[^1];Check(receipt.Target.TargetUid==28733&&receipt.Impacts.All(i=>i.TargetBefore.TargetUid==28733),"only selected28733 in actual root/impact receipts");Check(untouchedIds.All(uid=>host.CaptureOrdinaryCreature(8,uid).ResourceState.Hp==144),"other two moving targets HP unchanged");Check(receipt.GasAfter==receipt.GasBefore-1,"actual Gas debit retained for moving target");
  if(receipt.Impacts.Count==0){Check(receipt.Status=="cancelled","out-of-range moving target cancels without fake damage");continue;}
  if(receipt.Impacts.Any(i=>i.TargetBefore.Revision>receipt.Target.Revision))movingImpacts++;
  Check(receipt.Impacts.All(i=>i.TargetBefore.CreationGeneration==receipt.Target.CreationGeneration),"moving impact preserves durable target identity");
  Until(()=>client.CombatPracticeEvents.Skip(beforeEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)>=receipt.Impacts.Count,"actual hurt wire");Check(ReferenceEquals(identity,target.CreationIdentity)&&scope.Current(target),"same actual target creation");
  var last=receipt.Impacts[^1];Check(receipt.Impacts.All(i=>i.HpAfter==i.TargetBefore.Hp-i.Damage),"each impact uses its actual proved current HP");
  if(last.HpAfter==0){Until(()=>host.CaptureOrdinaryCreature(8,28733).IsDead&&target.Snapshot().Body.Unit.IsDead,"actual source death171");Check(host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp==1,"source command8 HP1 while dead");break;}
  void PrintHealth()
  {
   var actual=host.CaptureOrdinaryCreature(8,28733);var held=target.Snapshot().Body;
   var raw=relay.Attributes.Where(p=>p.Opcode==85&&new PacketReader(p.Payload).Guid()==guid).Select(p=>AttributeCodec.Decode(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload),ObjectPropertyType.Creature)).ToArray();
   Console.WriteLine($"HP_SAMPLE_DIAGNOSTIC receipt={last.HpAfter} host={actual.ResourceState.Hp}/{actual.ResourceState.MaxHp} held={held.Values64[3]}/{held.Values64[4]} accepted={host.MobileBootstrapDiagnostics.Accepted} samples={host.MobileBootstrapDiagnostics.Samples} revision={actual.Revision} position={actual.Position} moving={actual.Move.IsMoving} raw85count={raw.Length} raw85tail="+string.Join(";",raw.TakeLast(8).Select(u=>string.Join(",",u.Values.Select(v=>$"{v.Index}:{v.AsSigned64()}")))));
   Console.Out.Flush();
  }
  PrintHealth();
  try{Until(()=>
  {
   long actual=host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp;
   var packets=relay.Attributes.Where(p=>p.Opcode==85&&new PacketReader(p.Payload).Guid()==guid).ToArray();
   if(packets.Length<=beforeHealthPackets)return false;
   var latest=AttributeCodec.Decode(new Jianxia2.MobileWorldProtocol.Packet(packets[^1].Opcode,packets[^1].Payload),ObjectPropertyType.Creature);
   return actual>=last.HpAfter&&actual<=144&&target.Snapshot().Body.Values64[3]==actual&&latest.Values.Any(v=>v.Index==3&&v.AsSigned64()==actual);
  },"natural sampled85 current HP including original idle regeneration");}
  catch(TimeoutException){PrintHealth();throw;}
  PrintHealth();
 }
 Check(host.CaptureOrdinaryCreature(8,28733).IsDead,"natural death required within actual Gas budget; no seed/HP override");
 Console.WriteLine($"MOVING_CAST_DIAGNOSTIC roots={movingRoots} impacts={movingImpacts} casts={casts}");
 Check(movingRoots>0&&movingImpacts>0,"actual cast while moving and later-revision impact reached");
 Check(!client.CanCastCombatPractice(target),"old corpse cannot cast");
 var waitOwner=host.InspectMobileCombatRespawnWait(28733);
 Check(waitOwner.DelayFrames==540&&waitOwner.Runtime.IsDead,"actual owned source respawn delay540");
 long observedDeathFrame=host.MobileBootstrapDiagnostics.Accepted;
 // Advance the actual accepted-frame producer, not a wall-clock respawn timer.
 Until(()=>scope.Registry.FindController(guid) is {} next&&!ReferenceEquals(next.CreationIdentity,identity),"automatic source-deadline reconstruction82");
 long observedNewFrame=host.MobileBootstrapDiagnostics.Accepted;
 var replacement=scope.Registry.FindController(guid)!;
 var rebuiltOwner=host.InspectMobileCombatRespawnWait(28733);
 Check(!ReferenceEquals(waitOwner.Creation,rebuiltOwner.Creation)&&rebuiltOwner.DelayFrames==540,"actual root replaced and new source delay initialized");
 Console.WriteLine($"AUTO_RESPAWN observedDeathFrame={observedDeathFrame} observedNew82Frame={observedNewFrame} acceptedDelta={observedNewFrame-observedDeathFrame}; reception lag means these are not exact source deadlines");
 Check(observedNewFrame>observedDeathFrame,"actual accepted frames progressed");
 Check(ReferenceEquals(scope,client.OrdinaryScope)&&!scope.Current(target)&&scope.Current(replacement),"same scope old creation retired and new creation current");
 var fresh=replacement.Snapshot().Body;
 Check(fresh.Values64[3]==144&&fresh.Values64[4]==144&&!fresh.Unit.IsDead,"actual fresh new82 HP144 and nondead");
 var sourceSpawn=fieldDefinitions.Single(d=>d.SpawnId==28733);
 Check(fresh.Locatable.Position==new Vector3f(sourceSpawn.X,sourceSpawn.Y,sourceSpawn.Z),"actual replacement82 restores original configured position");
 var lifecycle=relay.Attributes.ToArray().Where(p=>p.Opcode is 82 or 83).Where(p=>p.Opcode==83?MobileWorldCodec.DecodeRemoveObject(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload))==guid:MobileWorldCodec.DecodeCreateObject(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload),client.HeroGuid).Guid==guid).ToArray();
 Check(lifecycle.Length==3&&lifecycle[0].Opcode==82&&lifecycle[1].Opcode==83&&lifecycle[2].Opcode==82,"actual TCP initial82 old83 new82 exact GUID order without2437");
 var rebuiltStart=host.CaptureOrdinaryCreature(8,28733);
 long lastWanderDiagnostic=host.MobileBootstrapDiagnostics.Accepted;
 Until(()=>
 {
  var actual=host.CaptureOrdinaryCreature(8,28733);
  if(host.MobileBootstrapDiagnostics.Accepted-lastWanderDiagnostic>=592)
  {
   lastWanderDiagnostic=host.MobileBootstrapDiagnostics.Accepted;
   var entry=ActualEntry(28733);var runtime=entry.Creature.InspectRuntime();
   var clocks=(System.Collections.IDictionary)typeof(BusinessServer).GetField("_mobileWanderClocks",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)!;
   var current=clocks[(uint)28733]!;object? Read(string name)=>current.GetType().GetField(name,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(current);
   Console.WriteLine($"NEW_WANDER_DIAGNOSTIC accepted={lastWanderDiagnostic} revision={actual.Revision} enabled={entry.Creature.PracticeWanderEnabled} live={actual.Live} dead={actual.IsDead} action={runtime.Action} sameCreation={ReferenceEquals(Read("Creation"),actual.CreationIdentity)} stamp={Read("Stamp")} decision={Read("LastDecision")} attemptFrame={Read("LastAttemptFrame")} attempt={Read("LastAttempt")} gate={Read("Gate")} offset={Read("Offset")} position={actual.Position} maxConcurrentMoving={maxConcurrentMoving}");
  }
  return actual.Move.IsMoving&&actual.Position!=rebuiltStart.Position;
 },"new actual creation resumes configured wandering after natural gate/navigation rejection",60000);
 Check(!host.CaptureOrdinaryCreature(8,28733).IsDead,"new wandering root remains alive");
 Check(untouchedIds.All(uid=>ReferenceEquals(untouchedCreations[uid],host.CaptureOrdinaryCreature(8,uid).CreationIdentity)&&host.CaptureOrdinaryCreature(8,uid).ResourceState.Hp==144),"other two roots unchanged across selected death/new creation");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(replacement),"new creation retired on leave");
 client.Disconnect();
 using(var oldClient=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true,enableCombatField:true,enableCombatWander:true))
 {
  Check(oldClient.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old Wander+Density peer actual TCP");
  T OldCall<T>(ushort op,Versioned request)where T:Versioned
  {string id=oldClient.SendControl(op,request);T? value=null;Until(()=>{oldClient.Pump();while(oldClient.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"old peer response");return value!;}
  var auth=OldCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});
  Check(auth.Success&&auth.CombatWanderAccepted&&auth.CombatDensityAccepted&&!auth.CombatDensityWanderAccepted,"legacy peer never silently negotiates DensityWander");
  Check(!OldCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"legacy capability saved map8 admission denied");
  Check(oldClient.OrdinaryScope is null&&!oldClient.ObservedOpcodes.Contains((ushort)215),"legacy peer receives no fake-static or unknown moving map8");
 }
 Console.WriteLine($"FINALPASS {checks} actual density three-target wandering checks; no2437; maxConcurrentMoving={maxConcurrentMoving}; acceptedDelta={observedNewFrame-observedDeathFrame}");
}
finally{client.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();}}
