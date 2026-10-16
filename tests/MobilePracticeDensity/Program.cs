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
int checks=0;long ms=0;uint character=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
using var primary=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true);
using var witness=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true);
MobileBootstrapClient client=primary;
AttributeCaptureProxy? relay=null,witnessRelay=null;
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true)),clock);
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();primary.Pump();witness.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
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
StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("actual practice owner missing");
try
{
 host.StartAsync().GetAwaiter().GetResult();relay=new AttributeCaptureProxy(host.Port);Check(client.ConnectAsync("127.0.0.1",relay.Port).GetAwaiter().GetResult(),"actual local TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="practice"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28733,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 var untouchedIds=new uint[]{28732,28734};
 Until(()=>untouchedIds.All(id=>scope.Registry.FindController(ObjGuid.Create(id,10)) is not null),"all three actual target82");
 var untouched=untouchedIds.Select(id=>scope.Registry.FindController(ObjGuid.Create(id,10))!).ToArray();
 var untouchedCreations=untouched.Select(t=>t.CreationIdentity).ToArray();
 Check(untouchedIds.All(id=>host.CaptureOrdinaryCreature(8,id).ResourceState.Hp==144),"other two actual roots initially144");
 // A second authenticated real role deliberately declines density capability.
 client=witness;
 witnessRelay=new AttributeCaptureProxy(host.Port);
 Check(client.ConnectAsync("127.0.0.1",witnessRelay.Port).GetAwaiter().GetResult(),"legacy capability peer TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="density"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"legacy capability auth");
 var witnessCreated=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习乙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(witnessCreated.Accepted&&witnessCreated.Saved,"legacy capability actual fresh role");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=witnessCreated.CharacterId}).Success,"legacy capability selection");Enter();
 WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"legacy capability portal47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"legacy capability real portal");Enter();
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is not null,"legacy actual known original target");Fence();
 Check(client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28733,10)) is null&&client.OrdinaryScope.Registry.FindController(ObjGuid.Create(28734,10)) is null,"non-density peer excludes two extra targets");
 client=primary;
 WalkTo(36.590301513671875f,52.865699768066406f,1);
 int casts=0;while(!host.CaptureOrdinaryCreature(8,28733).IsDead&&Skill().Gas>0)
 {
  Check(casts++<10,"finite actual Gas budget");ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target),"actual cast ready");int beforeCount=Skill().Casts.Count;long beforeHp=host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp;int beforeEvents=client.CombatPracticeEvents.Count;
  var storedMetric=host.Store.State.MobileMetricRecords[character];Console.WriteLine($"CAST_DIAGNOSTIC motion={client.RepeatedPath!.Motion.Position} facing={client.RepeatedPath.Motion.Direction} target={target.Snapshot().Body.Locatable.Position} storedPoint={MobileMetricStorePolicy.Point(storedMetric)} storedFacing={MobileMetricStorePolicy.Facing(storedMetric)}");
  Check(client.TryCastCombatPractice(target),"actual187 submitted");Until(()=>Skill().Casts.Count==beforeCount+1&&Skill().Casts[^1].Status!="pending","actual source resolution");var receipt=Skill().Casts[^1];Check(receipt.Target.TargetUid==28733&&receipt.Impacts.All(i=>i.TargetBefore.TargetUid==28733),"only selected UID in root and phase receipts");Check(untouchedIds.All(id=>host.CaptureOrdinaryCreature(8,id).ResourceState.Hp==144),"other two HP unchanged after cast");Check(receipt.Impacts.Count>0&&receipt.GasAfter==receipt.GasBefore-1,"actual source impact receipt and Gas debit");
  Until(()=>client.CombatPracticeEvents.Skip(beforeEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)>=receipt.Impacts.Count,"actual hurt wire");Check(ReferenceEquals(identity,target.CreationIdentity)&&scope.Current(target),"same actual target creation");
  var last=receipt.Impacts[^1];Check(last.HpAfter==beforeHp-receipt.Impacts.Sum(i=>i.Damage),"actual source receipt HP reduction");
  if(last.HpAfter==0){Until(()=>host.CaptureOrdinaryCreature(8,28733).IsDead&&target.Snapshot().Body.Unit.IsDead,"actual source death171");Check(host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp==1,"source command8 HP1 while dead");break;}
  Until(()=>target.Snapshot().Body.Values64[3]==last.HpAfter,"natural sampled85 HP");
 }
 Check(host.CaptureOrdinaryCreature(8,28733).IsDead,"natural death required within actual Gas budget; no seed/HP override");
 Check(Skill().Gas>0,"actual remaining Gas for post-respawn cast");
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
 Check(untouched.Select((t,i)=>scope.Current(t)&&ReferenceEquals(t.CreationIdentity,untouchedCreations[i])&&host.CaptureOrdinaryCreature(8,untouchedIds[i]).ResourceState.Hp==144).All(x=>x),"other two creations and HP preserved across death and rebuild");
 Check(witness.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28733,10)) is null&&witness.OrdinaryScope.Registry.FindController(ObjGuid.Create(28734,10)) is null,"non-density peer still excludes automatic replacement");
 Check(witness.Phase==MobileBootstrapPhase.InMap&&witness.Connection.Connected,"non-density peer remains live in same map");
 Check(!witnessRelay!.Attributes.Any(p=>{var wire=new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload);var id=p.Opcode==83?MobileWorldCodec.DecodeRemoveObject(wire):MobileWorldCodec.DecodeCreateObject(wire,witness.HeroGuid).Guid;return id==ObjGuid.Create(28733,10)||id==ObjGuid.Create(28734,10);}),"actual non-density TCP never receives extra target82/83");
 Check(observedNewFrame>observedDeathFrame,"actual accepted frames progressed");
 Check(ReferenceEquals(scope,client.OrdinaryScope)&&!scope.Current(target)&&scope.Current(replacement),"same scope old creation retired and new creation current");
 var fresh=replacement.Snapshot().Body;
 Check(fresh.Values64[3]==144&&fresh.Values64[4]==144&&!fresh.Unit.IsDead,"actual fresh new82 HP144 and nondead");
 var lifecycle=relay.Attributes.ToArray().Where(p=>p.Opcode==83?MobileWorldCodec.DecodeRemoveObject(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload))==guid:MobileWorldCodec.DecodeCreateObject(new Jianxia2.MobileWorldProtocol.Packet(p.Opcode,p.Payload),client.HeroGuid).Guid==guid).ToArray();
 Check(lifecycle.Length==3&&lifecycle[0].Opcode==82&&lifecycle[1].Opcode==83&&lifecycle[2].Opcode==82,"actual TCP initial82 old83 new82 exact GUID order without2437");
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(replacement),"replacement actual cast ready");
 int previousCount=Skill().Casts.Count,previousGas=Skill().Gas,previousEvents=client.CombatPracticeEvents.Count;
 Check(client.TryCastCombatPractice(replacement),"actual187 on new creation");
 Until(()=>Skill().Casts.Count==previousCount+1&&Skill().Casts[^1].Status!="pending","replacement real source resolution");
 var nextReceipt=Skill().Casts[^1];
 Check(nextReceipt.Impacts.Count>0&&nextReceipt.GasAfter==previousGas-1,"new creation actual source impact and Gas debit");
 Check(nextReceipt.Target.CreationGeneration!=Skill().Casts[previousCount-1].Target.CreationGeneration,"durable new target creation stamp");
 Check(nextReceipt.Impacts[^1].HpAfter==144-nextReceipt.Impacts.Sum(i=>i.Damage),"new root actual source damage balance including natural miss");
 Until(()=>client.CombatPracticeEvents.Skip(previousEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)>=nextReceipt.Impacts.Count,"replacement actual hurt wire");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(replacement),"new creation retired on leave");
 Console.WriteLine($"FINALPASS {checks} actual three-target density checks; no2437; acceptedDelta={observedNewFrame-observedDeathFrame}");
}
finally{primary.Disconnect();witness.Disconnect();try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{relay?.Dispose();witnessRelay?.Dispose();}}
