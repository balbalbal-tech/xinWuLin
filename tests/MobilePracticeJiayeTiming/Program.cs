using System.Text.Json;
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
MobileBootstrapClient NewClient(bool timing)=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true,enableCombatSecond:true,enableCombatJiayeTiming:timing);
var client=NewClient(true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,EnableCombatSecond:true,EnableCombatJiayeTiming:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Transport is allowed to drain without advancing the authoritative test clock.
// This proves193/194 now and no195 before the exact166ms presentation gate.
void UntilFrozen(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+client.CombatPractice.Error);Thread.Yield();}}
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
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.CombatJiayeTimingAccepted,"actual independent timing capability accepted");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();Check(client.CanUseCombatJiayeTiming,"in-map negotiated timing consumer");WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 Practice(()=>client.TryOpenCombatPractice(36),"real36 lesson open");Practice(()=>client.TryLearnCombatPractice(36),"real36 lesson learn");
 Check(Skill().SecondLearning is {SkillId:36,SkillLevel:1,ActualLevel:2}&&Skill().Gas==10,"actual durable36L1 learning preserves Gas10");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,36}),"actual35 and36 learned without Fuhu");
 Check(client.Presentation.CurrentMp==100&&client.Presentation.CurrentMaxMp==100,"actual cold82 mana100");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 WalkTo(35.7f,53.6f);
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,36),"actual36 ready");
 int events=client.CombatPracticeEvents.Count;int casts=Skill().Casts.Count;long hp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;
 Check(client.TryCastCombatPractice(target,36),"actual187 root36");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"actual188193194");
 var chant=client.CombatPracticeEvents.Skip(events).Single(e=>e.Kind==MobileCombatPracticeEventKind.Chant);
 Check(chant.CastSerial!=0&&chant.CastInstance!=0&&chant.SkillId==11070,"193 binds actual nonzero188");
 Check(client.CombatPracticeEvents.Skip(events).Select(e=>e.Kind).SequenceEqual(new[]{MobileCombatPracticeEventKind.Chant,MobileCombatPracticeEventKind.Channel}),"zero Chant sends193194 immediately");
 Check(Skill().Casts.Count==casts+1&&Skill().Casts[^1].Impacts.Count==0&&host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==hp,"presentation grants no early damage");
 long accepted=Skill().Casts[^1].AcceptedMs;
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+165));host.PollMobileBootstrapOnce();client.Pump();
 Check(client.CombatPracticeEvents.Skip(events).All(e=>e.Kind is MobileCombatPracticeEventKind.Chant or MobileCombatPracticeEventKind.Channel)&&Skill().Casts[^1].Impacts.Count==0,"165 still no195 or176");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+166));
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"166 exact195");
 Check(Skill().Casts[^1].Impacts.Count==0,"166195 does not advance300 damage");
 var stages=client.CombatPracticeEvents.Skip(events).ToArray();
 Check(stages.Select(e=>e.Kind).SequenceEqual(new[]{MobileCombatPracticeEventKind.Chant,MobileCombatPracticeEventKind.Channel,MobileCombatPracticeEventKind.Cast}),"193194195 exactly once in order");
 Check(stages.All(e=>e.CastSerial==chant.CastSerial&&e.CastInstance==chant.CastInstance&&ReferenceEquals(e.TargetCreation,identity)),"stages retain actual188 and target creation");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+299));host.PollMobileBootstrapOnce();client.Pump();
 Check(Skill().Casts[^1].Impacts.Count==0,"299 preserves old first impact floor");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+300));
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==1,"300 actual first176");
 var first=Skill().Casts[^1];Check(MobilePracticeSkillPolicy.RootSkill(first)==36&&first.Impacts.Count==1&&first.Impacts[0].ResolvedMs==accepted+300&&first.Status=="pending","first original formula at exact NEW300");
 Check(first.GasBefore==10&&first.GasAfter==9&&first.GasCost==1&&first.Mana is null,"original practice Gas1 and no Fuhu MP debit");
 Check(first.Impacts[0].HpAfter==hp-first.Impacts[0].Damage,"first real health equation");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+599));host.PollMobileBootstrapOnce();client.Pump();
 Check(Skill().Casts[^1].Impacts.Count==1,"599 preserves old child impact floor");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+600));
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==2&&client.CombatPractice.Lesson?.Combat?.PendingCastId=="","600 actual child176 then terminal");
 var resolved=Skill().Casts[^1];Check(resolved.Impacts.Count==2&&resolved.Impacts[1].ResolvedMs==accepted+600&&resolved.Status!="pending","child original formula at exact NEW600");
 Check(client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Cast)==1&&!client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),"normal hurt terminal neither replays195 nor cancels");
 Console.WriteLine("SOURCE_OUTCOME first="+resolved.Impacts[0].Damage+" child="+resolved.Impacts[1].Damage+" status="+resolved.Status);
 // Exercise cancellation after presentation195 but before the first300ms hit.
 var next=scope.Registry.FindController(ObjGuid.Create(28733,10))??throw new Exception("second actual density root missing");
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(next,36),"second35 ready");
 int cancelEvents=client.CombatPracticeEvents.Count;long nextHp=host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp;
 Check(client.TryCastCombatPractice(next,36),"second actual187");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"second actual193194");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(Skill().Casts[^1].AcceptedMs+166));
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"second195 before cancellation");
 Check(client.RequestRepeatedPath(new(35.8f,0,53.6f)),"real47 after195 before300");
 UntilFrozen(()=>Skill().Casts[^1].Status=="cancelled"&&client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),"authoritative empty pending cancels zero-hit cast");
 Check(Skill().Casts[^1].Impacts.Count==0&&host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp==nextHp,"cancel gives no176 or damage");
 Check(!client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),"cancel never creates synthetic176");
 Fence();Until(()=>{client.AdvanceRepeated(.056);return !client.RepeatedPath!.Motion.Moving;},"cancel movement arrival");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"scope retired");Check(!scope.Current(target),"old creation retired");
 string ledger=JsonSerializer.Serialize(Skill());client.Disconnect();client.Dispose();client=NewClient(false);host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(Skill())==ledger,"cold actual36 ledger unchanged");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold actual TCP");
 var old=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(old.Success&&!old.CombatJiayeTimingAccepted,"old-cap peer negotiates no36 timing");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold selection");Enter();Practice(client.TryRequestCombatPracticeState,"cold practice state");
 Check(!client.CanUseCombatJiayeTiming&&!client.CombatPracticeEvents.Any(),"cold old scope has no timing replay");
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28734,10)) is not null,"cold actual target82");
 var legacy=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28734,10))!;ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(legacy,36),"legacy36 ready");
 int oldEvents=client.CombatPracticeEvents.Count;Check(client.TryCastCombatPractice(legacy,36),"old-cap real187");
 Until(()=>client.CombatPracticeEvents.Skip(oldEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),"old-cap actual195176");
 Check(client.CombatPracticeEvents.Skip(oldEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Cast)==1&&client.CombatPracticeEvents.Skip(oldEvents).All(e=>e.Kind is MobileCombatPracticeEventKind.Cast or MobileCombatPracticeEventKind.Hurt or MobileCombatPracticeEventKind.Death),"old-cap stays195-only");
 Console.WriteLine($"FINALPASS {checks} actual36 timing checks; source RNG observed");
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
