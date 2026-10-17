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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatFuhu:true,enableCombatDensity:true,enableCombatFuhuTiming:timing);
var client=NewClient(true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatFuhu:true,EnableCombatDensity:true,EnableCombatFuhuTiming:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Transport is allowed to drain without advancing the authoritative test clock.
// This proves193 now and no194/195/176 before the real633ms gate.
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
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.CombatFuhuTimingAccepted,"actual independent timing capability accepted");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();Check(client.CanUseCombatFuhuTiming,"in-map negotiated timing consumer");WalkTo(74.4160003662f,79.4822998047f);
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
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 WalkTo(35.7f,53.6f);
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,46),"actual Fuhu ready");
 int castCount=Skill().Casts.Count;long hp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;int events=client.CombatPracticeEvents.Count;
 var heroCreation=client.Presentation.Hero;var attributes=client.HeroAttributes!;var manaUpdates=new List<long>();
 attributes.PropertyChanged+=index=>{if(index==1005)manaUpdates.Add(checked((long)attributes.ReadRaw(5)));};
 uint byteBefore=Skill().ByteSeed;int gasBefore=Skill().Gas;
 Check(client.TryCastCombatPractice(target,46),"actual187 Fuhu root46");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Chant),"actual188 then193");
 var chant=client.CombatPracticeEvents.Skip(events).Single(e=>e.Kind==MobileCombatPracticeEventKind.Chant);
 Check(chant.CastSerial!=0&&chant.CastInstance!=0&&chant.SkillId==11046,"193 binds actual nonzero188 identity");
 Check(Skill().Casts.Count==castCount+1&&Skill().Casts[^1].Status=="pending"&&host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==hp,"193 precedes damage commit");
 Check(client.CombatFuhuCastbar is {Active:true,DurationMs:633,RemainingMs:633},"actual193 starts original633 castbar");
 long accepted=Skill().Casts[^1].AcceptedMs;
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+632));host.PollMobileBootstrapOnce();client.Pump();
 Check(Skill().Casts[^1].Status=="pending"&&client.CombatPracticeEvents.Skip(events).All(e=>e.Kind==MobileCombatPracticeEventKind.Chant),"at632 no194195176 and durable root pending");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+633));
 UntilFrozen(()=>Skill().Casts.Count==castCount+1&&Skill().Casts[^1].Status!="pending","actual633 Fuhu source resolution");
 var receipt=Skill().Casts[^1];Check(receipt.RootSkill==46&&receipt.Sequence==castCount+1,"durable exact root46 and sequence");
 Check(receipt.Impacts.Count==1&&receipt.Impacts[0].StageSkill==46&&receipt.GasAfter==receipt.GasBefore&&Skill().Gas==gasBefore,"one real Fuhu impact and unchanged Gas");
 uint expectedBytes=byteBefore;
 for(int i=0;i<3;i++){uint c=(expectedBytes>>16)&255;expectedBytes=(expectedBytes&0xffff)|((c==255?1:c+1)<<16);}
 Check(Skill().ByteSeed==expectedBytes,"root zero-probability prefix consumes exact three actor byte draws");
 Check(receipt.RootSub is {} sub&&sub.SeedBefore==byteBefore&&sub.SeedAfter==expectedBytes&&sub.Probability==0&&sub.SecondDraw.HasValue&&sub.SelectedSkill==46,"actual root sub-selection receipt retains zero branch three draws");
 Check(receipt.Mana is {MpBefore:100,MaxMp:100,MpAfter:92,Cost:8},"durable root exact real MP8 receipt");
 Check(receipt.Impacts[0].ResolvedMs>=receipt.AcceptedMs+633,"explicit NEW633ms timing floor");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==1&&client.CombatPractice.Lesson?.Combat?.PendingCastId=="","194195176 then terminal Changed");
 var stages=client.CombatPracticeEvents.Skip(events).Where(e=>e.Kind is MobileCombatPracticeEventKind.Chant or MobileCombatPracticeEventKind.Channel or MobileCombatPracticeEventKind.Cast or MobileCombatPracticeEventKind.Hurt).ToArray();
 Check(stages.Select(e=>e.Kind).SequenceEqual(new[]{MobileCombatPracticeEventKind.Chant,MobileCombatPracticeEventKind.Channel,MobileCombatPracticeEventKind.Cast,MobileCombatPracticeEventKind.Hurt}),"wire193194195176 exact once order");
 Check(stages.All(e=>e.CastSerial==chant.CastSerial&&e.CastInstance==chant.CastInstance&&ReferenceEquals(e.TargetCreation,identity)),"all stages preserve188 and actual target creation");
 Check(!client.CombatFuhuCastbar.Active,"195 ends castbar without restarting193");
 Check(receipt.Impacts[0].ResolvedMs==accepted+633,"zero Channel introduces no additional damage wait");
 Check(client.CombatPracticeEvents.Skip(events).Where(e=>e.Kind is MobileCombatPracticeEventKind.Cast or MobileCombatPracticeEventKind.Hurt).All(e=>e.SkillId==11046),"actual Fuhu display11046");
 Check(receipt.Impacts[0].HpAfter==hp-receipt.Impacts[0].Damage,"source exact damage equation");
 Until(()=>manaUpdates.Contains(92),"actual85 mana debit8 observed before any source regeneration");
 Check(client.Presentation.CurrentMaxMp==100&&ReferenceEquals(heroCreation,client.Presentation.Hero),"MP overlay preserves actual Hero creation and max");
 if(receipt.Impacts[0].HpAfter==0)Until(()=>target.Snapshot().Body.Unit.IsDead,"actual Fuhu death171");
 else Until(()=>target.Snapshot().Body.Values64[3]==receipt.Impacts[0].HpAfter,"actual Fuhu sampled85");
 Console.WriteLine("SOURCE_OUTCOME damage="+receipt.Impacts[0].Damage+" naturalDeath="+(receipt.Impacts[0].HpAfter==0)+" byteBefore="+byteBefore+" byteAfter="+Skill().ByteSeed);
 // A real accepted47 during Chant cancels the pending root; no synthetic197.
 var next=scope.Registry.FindController(ObjGuid.Create(28733,10))??throw new Exception("second actual density root missing");
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(next,46),"second Fuhu ready");
 int cancelEvents=client.CombatPracticeEvents.Count;long nextHp=host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp;
 Check(client.TryCastCombatPractice(next,46),"second actual187");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Chant),"second193");
 Check(client.RequestRepeatedPath(new(35.8f,0,53.6f)),"real47 during Chant");
 UntilFrozen(()=>Skill().Casts[^1].Status=="cancelled"&&client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),"movement terminal Changed cancels Chant");
 Check(!client.CombatFuhuCastbar.Active&&host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp==nextHp,"cancel clears bar without target damage");
 Check(client.CombatPracticeEvents.Skip(cancelEvents).All(e=>e.Kind is MobileCombatPracticeEventKind.Chant or MobileCombatPracticeEventKind.ChantCancelled),"cancel sends no194195176");
 Fence();Until(()=>{client.AdvanceRepeated(.056);return !client.RepeatedPath!.Motion.Moving;},"cancel movement arrival");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(target),"old creation retired");
 string ledger=JsonSerializer.Serialize(Skill());int savedMp=host.Store.State.MobileMetricRecords[character].Resources.Mp;
 client.Disconnect();client.Dispose();client=NewClient(false);host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(Skill())==ledger&&host.Store.State.MobileMetricRecords[character].Resources.Mp==savedMp,"cold load actual Fuhu ledger and MP");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual cold TCP");
 var oldAuth=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(oldAuth.Success&&!oldAuth.CombatFuhuTimingAccepted&&!client.CanUseCombatFuhuTiming,"cold old-cap peer negotiates no timing");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual cold role selection");Enter();
 Practice(client.TryRequestCombatPracticeState,"cold actual Fuhu learned state");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,46}),"cold wire keeps actual independent Fuhu learning");
 Check(client.Presentation.CurrentMp==host.Store.State.MobileMetricRecords[character].Resources.Mp,"cold82 current actual MP");
 Check(!client.CombatFuhuCastbar.Active,"cold scope has no replayed Chant");
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28734,10)) is not null,"cold actual target82");
 var legacy=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28734,10))??throw new Exception("third actual density root missing");
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(legacy,46),"legacy Fuhu ready");
 int legacyEvents=client.CombatPracticeEvents.Count;
 Check(client.TryCastCombatPractice(legacy,46),"old-cap actual187");
 Until(()=>client.CombatPracticeEvents.Skip(legacyEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),"old-cap actual195176");
 Check(client.CombatPracticeEvents.Skip(legacyEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Cast)==1&&client.CombatPracticeEvents.Skip(legacyEvents).All(e=>e.Kind is MobileCombatPracticeEventKind.Cast or MobileCombatPracticeEventKind.Hurt or MobileCombatPracticeEventKind.Death),"old-cap195-only presentation never receives193194");
 Console.WriteLine($"FINALPASS {checks} actual Fuhu timing checks; source RNG observed");
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
