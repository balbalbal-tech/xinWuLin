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
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatSecond:true);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatSecond:true)),clock);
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
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="practice"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 int learnedGas=Skill().Gas;uint learnedProbability=Skill().ProbabilitySeed,learnedBytes=Skill().ByteSeed;int learnedCasts=Skill().Casts.Count;
 Practice(()=>client.TryOpenCombatPractice(36),"second real open36");Practice(()=>client.TryLearnCombatPractice(36),"second real learn36");
 Check(Skill().SecondLearning is{SkillId:36,SkillLevel:1,ActualLevel:2}&&Skill().Gas==learnedGas&&Skill().ProbabilitySeed==learnedProbability&&Skill().ByteSeed==learnedBytes&&Skill().Casts.Count==learnedCasts,"second durable learning preserves Gas RNG cast sequence");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,36}),"actual learned35 and36 state");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 WalkTo(34.0999984741f,52.2999992371f,1);
 void CastOnce(int skillId)
 {
  ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,skillId),"actual selected skill ready");
  int count=Skill().Casts.Count;long hp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;int events=client.CombatPracticeEvents.Count;
  Check(client.TryCastCombatPractice(target,skillId),"actual187 selected root"+skillId);
  Until(()=>Skill().Casts.Count==count+1&&Skill().Casts[^1].Status!="pending","actual selected source resolution");
  var receipt=Skill().Casts[^1];Check((receipt.RootSkill??35)==skillId&&receipt.Sequence==count+1,"durable exact selected root and sequence");
  Check(receipt.Impacts.Count>0&&receipt.Impacts[0].StageSkill==skillId&&receipt.GasAfter==receipt.GasBefore-1,"actual root stage and one Gas debit");
  Check(receipt.Impacts[0].ResolvedMs>=receipt.AcceptedMs+(skillId==36?300:400),"actual first source timing floor");
  if(receipt.Impacts.Count==2)Check((skillId==36?receipt.Impacts[1].StageSkill is 179 or 180:receipt.Impacts[1].StageSkill is 177 or 178)&&receipt.Impacts[1].ResolvedMs>=receipt.AcceptedMs+(skillId==36?600:900),"actual selected child identity and timing");
  else Console.WriteLine("BOUNDARY source root ended before child; no fabricated extra impact");
  Until(()=>client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)>=receipt.Impacts.Count,"selected hurt wire");
  Check(client.CombatPracticeEvents.Skip(events).Where(e=>e.Kind is MobileCombatPracticeEventKind.Cast or MobileCombatPracticeEventKind.Hurt).All(e=>e.SkillId==(uint)(skillId==36?11070:11069)),"actual selected mobile display identity");
  Check(receipt.Impacts[^1].HpAfter==hp-receipt.Impacts.Sum(i=>i.Damage),"source exact damage equation");
  if(receipt.Impacts[^1].HpAfter==0)Until(()=>target.Snapshot().Body.Unit.IsDead,"actual selected death171");
  else Until(()=>target.Snapshot().Body.Values64[3]==receipt.Impacts[^1].HpAfter,"actual selected sampled85");
 }
 CastOnce(36);
 if(host.CaptureOrdinaryCreature(8,28732).IsDead)
 {
  var retired=target;
  Until(()=>scope.Registry.FindController(guid) is{} next&&!ReferenceEquals(next,retired)&&!next.Snapshot().Body.Unit.IsDead,"real source framed automatic replacement for35");
  target=scope.Registry.FindController(guid)!;
  Check(!scope.Current(retired)&&target.Snapshot().Body.Values64[3]==144,"natural replacement, no test HP write");
 }
 Practice(client.TryRequestCombatPracticeState,"two learned state before35");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,36}),"both real skills survive map and cast state");
 CastOnce(35);
 Check(Skill().Casts.Count==2&&(Skill().Casts[0].RootSkill??35)==36&&(Skill().Casts[1].RootSkill??35)==35,"36 then original35 independent source receipts");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(target),"old creation retired");
 Console.WriteLine($"FINALPASS {checks} actual second-skill checks; RNG unmodified");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
