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
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWeituo:true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWeituo:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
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
 int learnedGas=Skill().Gas;uint learnedProbability=Skill().ProbabilitySeed,learnedBytes=Skill().ByteSeed;int learnedCasts=Skill().Casts.Count;
 Practice(()=>client.TryOpenCombatPractice(38),"Weituo real open38");Practice(()=>client.TryLearnCombatPractice(38),"Weituo real learn38");
 Check(Skill().WeituoLearning is {SkillId:38,SkillLevel:1,ActualLevel:2},"actual durable L2 WeituoL1 learning receipt");
 Check(Skill().Gas==learnedGas&&Skill().ProbabilitySeed==learnedProbability&&Skill().ByteSeed==learnedBytes&&Skill().Casts.Count==learnedCasts,"Weituo learning preserves Gas RNG cast sequence");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,38}),"actual learned35 and38 state without Second capability");
 Check(client.Presentation.CurrentMp==100&&client.Presentation.CurrentMaxMp==100,"actual cold82 mana100");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 WalkTo(34.0999984741f,52.2999992371f,1);
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,38),"actual Weituo ready");
 int castCount=Skill().Casts.Count;int events=client.CombatPracticeEvents.Count;
 int gasBefore=Skill().Gas;uint bytesBefore=Skill().ByteSeed;uint selectionBefore=Skill().WeituoSelectionSeed??throw new Exception("selection owner missing");
 Check(client.TryCastCombatPractice(target,38),"actual187 Weituo root38");
 Until(()=>Skill().Casts.Count==castCount+1&&Skill().Casts[^1].Status!="pending","actual source missile retirement");
 var receipt=Skill().Casts[^1];var ledgerEvents=receipt.MissileLedger?.Events??throw new Exception("actual missile ledger missing");
 var impacts=MobilePracticeSkillPolicy.DamageImpacts(receipt);
 Check(receipt.RootSkill==38&&receipt.Sequence==castCount+1,"durable exact root38 and sequence");
 Check(receipt.MissileLedger!.Policy==MobilePracticeMissileSource.WeituoLedgerPolicy,"dedicated38 ledger policy");
 var rootDispatch=ledgerEvents.Single(e=>e.Kind=="dispatch"&&e.StageOrdinal==0);
 var nextDispatch=ledgerEvents.Single(e=>e.Kind=="dispatch"&&e.StageOrdinal==1);
 Check(nextDispatch.StageSkill==182&&nextDispatch.Frame>=rootDispatch.Frame+10,"actual next182 after source ten-frame gate");
 Check(rootDispatch.Allocations!.Select(a=>(a.Prototype,a.DelayFrames,a.LifeFrames)).SequenceEqual(new[]{(46,2L,8L),(46,7L,13L)})&&nextDispatch.Allocations!.Single() is {Prototype:47,DelayFrames:0,LifeFrames:6},"actual source46/47 allocations");
 Check(nextDispatch.DispatchTarget is {} fresh&&fresh.TargetUid==28732&&fresh.CreationGeneration==receipt.Target.CreationGeneration&&fresh.Revision>=receipt.Target.Revision,"next stage retains actual same creation fresh revision");
 Check(receipt.GasCost==2&&receipt.GasBefore==gasBefore&&receipt.GasAfter==gasBefore-2&&Skill().Gas==gasBefore-2,"actual root consumes Gas2 once");
 Check(receipt.Impacts.Count==0&&receipt.RootSub is null&&receipt.Mana is null,"missile ledger owns impacts without fake fixed stages");
 Check(ledgerEvents.Count>0&&ledgerEvents.Select(e=>e.Sequence).SequenceEqual(Enumerable.Range(1,ledgerEvents.Count).Select(x=>(long)x)),"ordered actual source event ledger");
 Check(ledgerEvents.Zip(ledgerEvents.Skip(1)).All(pair=>pair.First.Frame<=pair.Second.Frame),"source frame order");
 Check(ledgerEvents.Any(e=>e.Kind=="dispatch"&&e.StageSkill==38)&&ledgerEvents.Any(e=>e.Kind=="activate")&&ledgerEvents.Any(e=>e.Kind=="collision"),"actual dispatch activate collision visited");
 uint selection=selectionBefore;
 foreach(var e in ledgerEvents.Where(e=>e.Kind=="collision"))
 {
  Check(e.SelectionSeedBefore==selection,"selection seed follows separate owner");
  var direct=e.DirectCells??throw new Exception("direct cells missing");var area=e.AreaCells??throw new Exception("area cells missing");
  Check(direct.Count==9&&(area.Count==0||area.Count==9)&&e.Cells!.Count<=9,"actual bounded3x3 collision authorization");
  if(direct.Any(cell=>cell.Candidates.Count>0))selection=unchecked(selection*1664525u+1013904223u);
  foreach(var cell in area)
  {
   if(cell.Candidates.Count==0)continue;
   uint before=selection;selection=unchecked(selection*1664525u+1013904223u);
   var chosen=e.Cells!.Single(c=>c.X==cell.X&&c.Y==cell.Y);
   Check(chosen.SelectionSeedBefore==before&&chosen.SelectionSeedAfter==selection&&chosen.SelectionDraw==selection&&chosen.SelectedIndex==(int)(selection%(uint)cell.Candidates.Count),"independent NEW selection RNG actual cell draw");
  }
  Check(e.SelectionSeedAfter==selection,"collision selection seed commits actual draws");
 }
 Check(Skill().WeituoSelectionSeed==selection,"selection ledger final seed");
 uint expectedBytes=bytesBefore;
 foreach(var e in ledgerEvents.Where(e=>e.Kind=="dispatch"&&e.StageOrdinal==1))
 {
  uint before=expectedBytes;for(int i=0;i<3;i++){uint c=(expectedBytes>>16)&255;expectedBytes=(expectedBytes&0xffff)|((c==255?1:c+1)<<16);}
  Check(e.DispatchSub is {} sub&&sub.SeedBefore==before&&sub.SeedAfter==expectedBytes&&sub.SecondDraw.HasValue&&sub.SelectedSkill==182,"actual next182 dispatch owns three zero-probability draws");
 }
 Check(Skill().ByteSeed==expectedBytes,"root38 has no invented root sub-selection draws");
 foreach(var e in ledgerEvents.Where(e=>e.Kind=="collision"))Check(ledgerEvents.Any(a=>a.Kind=="activate"&&a.Missile==e.Missile&&a.Frame<e.Frame),"activation does not fall through into same-frame collision");
 foreach(var e in ledgerEvents.Where(e=>e.Kind=="retire"&&e.Reason=="collision"))Check(ledgerEvents.Any(c=>c.Kind=="collision"&&c.Missile==e.Missile&&c.Frame<e.Frame),"collision retirement is a later source visit");

 if(receipt.Status=="resolved")
 {
  var dispatched=ledgerEvents.Where(e=>e.Kind=="dispatch").ToArray();
  Check(dispatched.Length==2&&dispatched.SelectMany(e=>e.Allocations!).All(a=>ledgerEvents.Any(e=>e.Kind=="retire"&&e.Missile==a.Key)),"resolved only after actual allocations retire");
 }
 else Check(receipt.Status=="cancelled"&&ledgerEvents.Last().Kind=="cancel","actual cancellation retains completed prefix");
 Check(impacts.Count>0,"actual collision produced a consumable hurt");
 Until(()=>client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==impacts.Count,"all authorized actual176 consumed");Fence();
 var actualEvents=client.CombatPracticeEvents.Skip(events).ToArray();var casts=actualEvents.Where(e=>e.Kind==MobileCombatPracticeEventKind.Cast).ToArray();var hurts=actualEvents.Where(e=>e.Kind==MobileCombatPracticeEventKind.Hurt).ToArray();
 Check(casts.Length==1&&casts[0].SkillId==11072&&casts[0].CastSerial>0&&casts[0].CastInstance>0,"exactly one original195 root action");
 Check(hurts.Select(e=>e.ImpactOrdinal).SequenceEqual(Enumerable.Range(1,impacts.Count).Select(x=>(long)x)),"authorized176 full cast ordinals no dedup");
 for(int i=0;i<impacts.Count;i++)
 {
  var hit=hurts[i];var impact=impacts[i];
  Check(hit.SkillId==11072&&hit.CastSerial==casts[0].CastSerial&&hit.CastInstance==casts[0].CastInstance&&hit.Target.Guid.Uid==impact.TargetBefore.TargetUid&&ReferenceEquals(hit.TargetCreation,hit.Target.CreationIdentity)&&hit.Damage==impact.Damage&&hit.FinalHp==impact.HpAfter,"actual authorized defender damage cast binding");
 }
 if(impacts.Last().HpAfter==0)Until(()=>target.Snapshot().Body.Unit.IsDead,"actual source death171");
 else Until(()=>target.Snapshot().Body.Values64[3]==impacts.Last().HpAfter,"actual sampled85");
 Console.WriteLine("SOURCE_OUTCOME status="+receipt.Status+" events="+ledgerEvents.Count+" impacts="+impacts.Count+" selection="+selection+" death="+target.Snapshot().Body.Unit.IsDead);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(target),"old creation retired");
 string ledger=JsonSerializer.Serialize(Skill());int savedMp=host.Store.State.MobileMetricRecords[character].Resources.Mp;
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(Skill())==ledger&&host.Store.State.MobileMetricRecords[character].Resources.Mp==savedMp,"cold load actual Weituo ledger and MP");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual cold TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual cold authentication");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual cold role selection");Enter();
 Practice(client.TryRequestCombatPracticeState,"cold actual Weituo learned state");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,38}),"cold wire keeps actual independent Weituo learning");
 Check(client.Presentation.CurrentMp==host.Store.State.MobileMetricRecords[character].Resources.Mp,"cold82 current actual MP");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold actual leave");
 client.Disconnect();
 using var legacy=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
  enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true);
 void LegacyUntil(Func<bool> done,string label)
 {
  long end=Environment.TickCount64+15000;
  while(!done()){clock.Advance(56);host.PollMobileBootstrapOnce();legacy.Pump();if(Environment.TickCount64>end)throw new TimeoutException(label+":"+legacy.Failure);Thread.Yield();}
 }
 T LegacyCall<T>(ushort op,Versioned request)where T:Versioned
 {string requestId=legacy.SendControl(op,request);T? value=null;LegacyUntil(()=>{while(legacy.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==requestId)value=(T)reply.Value;return value is not null;},"legacy control");return value!;}
 Check(legacy.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual legacy TCP");
 Check(LegacyCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}) is {Success:true,CombatWeituoAccepted:false},"legacy peer never gains38 capability");
 Check(LegacyCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"legacy saved role selection");
 LegacyUntil(()=>legacy.Phase==MobileBootstrapPhase.Loading,"legacy44");Check(legacy.CompleteMapLoad(legacy.ScopeEpoch),"legacy45");
 LegacyUntil(()=>legacy.Phase==MobileBootstrapPhase.InMap,"legacy82/56");
 Check(legacy.TryRequestCombatPracticeState(),"legacy actual lesson state");
 LegacyUntil(()=>legacy.CombatPractice.State==MobileCombatPracticeLoadState.Ready,"legacy lesson reply");
 Check(legacy.CombatPractice.Lesson!.Learned.Select(x=>x.Id).SequenceEqual(new[]{35})&&!legacy.CanUseCombatWeituo&&!legacy.TryOpenCombatPractice(38),"legacy gets neither learned38 nor clickable38");
 int legacyCasts=Skill().Casts.Count;
 var forbidden=MobileWorldCodec.EncodeSpellCastRequest(new(11072,600,ObjGuid.Create(28732,10),new(34.1f,0,52.3f),0,new(34.1f,0,52.3f),new(1,0,0)));
 legacy.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(forbidden.Opcode,forbidden.Payload)).GetAwaiter().GetResult();
 LegacyUntil(()=>legacy.SystemAnnouncements.Any(x=>x.Contains("mobile_practice_skill_not_enabled",StringComparison.Ordinal)),"actual legacy forged187 rejection");
 Check(Skill().Casts.Count==legacyCasts&&legacy.CombatPracticeEvents.All(e=>e.SkillId!=11072),"legacy raw187 cannot create38 root or unknown confirmation");
 Check(LegacyCall<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual legacy leave");
 Console.WriteLine($"FINALPASS {checks} actual Weituo checks; source RNG observed; legacy unknown38 rejected");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
