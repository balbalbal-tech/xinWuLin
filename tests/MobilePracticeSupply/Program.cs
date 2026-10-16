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
string username="supply"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true)),clock);
BusinessServer NewHost()=>new(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true)),clock);
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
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
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 WalkTo(34.0999984741f,52.2999992371f,1);
 int casts=0;while(casts==0)
 {
  Check(casts++<10,"finite actual Gas budget");ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target),"actual cast ready");int beforeCount=Skill().Casts.Count;long beforeHp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;int beforeEvents=client.CombatPracticeEvents.Count;
  var storedMetric=host.Store.State.MobileMetricRecords[character];Console.WriteLine($"CAST_DIAGNOSTIC motion={client.RepeatedPath!.Motion.Position} facing={client.RepeatedPath.Motion.Direction} target={target.Snapshot().Body.Locatable.Position} storedPoint={MobileMetricStorePolicy.Point(storedMetric)} storedFacing={MobileMetricStorePolicy.Facing(storedMetric)}");
  Check(client.TryCastCombatPractice(target),"actual187 submitted");Until(()=>Skill().Casts.Count==beforeCount+1&&Skill().Casts[^1].Status!="pending","actual source resolution");var receipt=Skill().Casts[^1];Check(receipt.Impacts.Count>0&&receipt.GasAfter==receipt.GasBefore-1,"actual source impact receipt and Gas debit");
  Until(()=>client.CombatPracticeEvents.Skip(beforeEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)>=receipt.Impacts.Count,"actual hurt wire");Check(ReferenceEquals(identity,target.CreationIdentity)&&scope.Current(target),"same actual target creation");
  var last=receipt.Impacts[^1];Check(last.HpAfter==beforeHp-receipt.Impacts.Sum(i=>i.Damage),"actual source receipt HP reduction");
  if(last.HpAfter==0){Until(()=>host.CaptureOrdinaryCreature(8,28732).IsDead&&target.Snapshot().Body.Unit.IsDead,"actual source death171");Check(host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==1,"source command8 HP1 while dead");break;}
  Until(()=>target.Snapshot().Body.Values64[3]==last.HpAfter,"natural sampled85 HP");
 }
 Check(Skill().Gas==9&&Skill().Casts.Count==1,"one actual root consumes one Gas");
 Until(()=>client.CombatPractice.Lesson?.Combat?.PendingCastId=="","actual terminal Changed");
 var returnPortal=MobileWalkPortal.ForMap(8);WalkTo((float)returnPortal.X,(float)returnPortal.Z,3);
 Check(client.RequestRepeatedPath(new((float)returnPortal.X,0,(float)returnPortal.Z)),"real return portal47");
 Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real return transition");Enter();
 Check(client.Presentation.Map!.InstanceGuid.MapId==25,"returned actual town");WalkTo(74.4160003662f,79.4822998047f);
 Practice(client.TryRequestCombatPracticeState,"supply state");Practice(client.TryOpenCombatPractice,"supply actual teacher contact");
 Check(client.CombatPractice.Lesson is {CanSupply:true,LearningToken.Length:>0},"actual teacher allows finite refill");
 var issued=client.CombatPractice.Lesson!;var previous=Skill();string previousLearning=JsonSerializer.Serialize(previous.Learning),previousCasts=JsonSerializer.Serialize(previous.Casts);
 long nextSequence=issued.Combat!.NextCastSequence;
 Practice(client.TrySupplyCombatPractice,"actual2436 supply");
 Check(Skill().Gas==10&&client.CombatPractice.Lesson?.Combat?.Gas==10,"durable and wire Gas10");
 Check(Skill().ProbabilitySeed==previous.ProbabilitySeed&&Skill().ByteSeed==previous.ByteSeed,"supply preserves actual RNG cursors");
 Check(JsonSerializer.Serialize(Skill().Learning)==previousLearning&&JsonSerializer.Serialize(Skill().Casts)==previousCasts,"supply preserves learning and full cast receipts");
 Check(client.CombatPractice.Lesson!.Combat!.NextCastSequence==nextSequence,"supply does not consume cast sequence");
 Check(Skill().Supplies is {Count:1} supplies&&supplies[0].GasBefore==9&&supplies[0].GasAfter==10,"actual supply ledger");
 Check(!client.TrySupplyCombatPractice(),"full Gas facade refuses second supply");
 string fullSnapshot=JsonSerializer.Serialize(Skill());var fullView=client.CombatPractice.Lesson!;
 // Negative network contract: use the actual issued token without the facade's CanSupply gate.
 client.Connection.SendAsync(OrdinaryCombatOp.Supply,new OrdinaryCombatSupplyRequest{RequestId=Guid.NewGuid().ToString("N"),Generation=issued.Generation,MovementSession=issued.MovementSession,PositionRevision=issued.PositionRevision,LearningToken=issued.LearningToken,ExpectedActorRevision=issued.ActorRevision,ExpectedPlayerRevision=issued.PlayerRevision}).GetAwaiter().GetResult();Fence();
 Practice(client.TryRequestCombatPracticeState,"state after full supply rejection");
 Check(JsonSerializer.Serialize(Skill())==fullSnapshot,"full supply rejection preserves durable ledger");
 Check(client.CombatPractice.Lesson!.ActorRevision==fullView.ActorRevision,"full supply rejection preserves actor revision");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave before cold restart");client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 host=NewHost();Check(JsonSerializer.Serialize(Skill())==fullSnapshot,"coldload retains exact supplied ledger");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP cold reconnect");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold authentication");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold role selection");Enter();
 Practice(client.TryRequestCombatPracticeState,"cold practice state");
 Check(client.CombatPractice.Lesson?.Combat?.Gas==10&&client.CombatPractice.Lesson.Combat.NextCastSequence==nextSequence,"cold network state retains Gas and sequence");
 Console.WriteLine($"FINALPASS {checks} actual practice supply checks");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
