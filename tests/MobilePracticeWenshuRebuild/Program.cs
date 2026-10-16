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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWenshu:true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWenshu:true)),clock);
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
 Practice(()=>client.TryOpenCombatPractice(39),"Wenshu real open39");Practice(()=>client.TryLearnCombatPractice(39),"Wenshu real learn39");
 Check(Skill().WenshuLearning is {SkillId:39,SkillLevel:1,ActualLevel:2},"actual durable L2 WenshuL1 learning receipt");
 Check(Skill().Gas==learnedGas&&Skill().ProbabilitySeed==learnedProbability&&Skill().ByteSeed==learnedBytes&&Skill().Casts.Count==learnedCasts,"Wenshu learning preserves Gas RNG cast sequence");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,39}),"actual learned35 and39 state without Second capability");
 Check(client.Presentation.CurrentMp==100&&client.Presentation.CurrentMaxMp==100,"actual cold82 mana100");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 WalkTo(34.0999984741f,52.2999992371f,1);
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,39),"actual Wenshu ready");
 int castCount=Skill().Casts.Count;int events=client.CombatPracticeEvents.Count;
 int gasBefore=Skill().Gas;uint bytesBefore=Skill().ByteSeed;uint selectionBefore=Skill().SelectionSeed??throw new Exception("selection owner missing");
 Check(client.TryCastCombatPractice(target,39),"actual187 Wenshu root39");
 Until(()=>Skill().Casts.Count==castCount+1&&Skill().Casts[^1].Status!="pending","actual source missile retirement");
 var receipt=Skill().Casts[^1];var ledgerEvents=receipt.MissileLedger?.Events??throw new Exception("actual missile ledger missing");
 var impacts=MobilePracticeSkillPolicy.DamageImpacts(receipt);
 Check(receipt.RootSkill==39&&receipt.Sequence==castCount+1,"durable exact root39 and sequence");
 Check(receipt.GasCost==2&&receipt.GasBefore==gasBefore&&receipt.GasAfter==gasBefore-2&&Skill().Gas==gasBefore-2,"actual root consumes Gas2 once");
 Check(receipt.Impacts.Count==0&&receipt.RootSub is null&&receipt.Mana is null,"missile ledger owns impacts without fake fixed stages");
 Check(ledgerEvents.Count>0&&ledgerEvents.Select(e=>e.Sequence).SequenceEqual(Enumerable.Range(1,ledgerEvents.Count).Select(x=>(long)x)),"ordered actual source event ledger");
 Check(ledgerEvents.Zip(ledgerEvents.Skip(1)).All(pair=>pair.First.Frame<=pair.Second.Frame),"source frame order");
 Check(ledgerEvents.Any(e=>e.Kind=="dispatch"&&e.StageSkill==39)&&ledgerEvents.Any(e=>e.Kind=="activate")&&ledgerEvents.Any(e=>e.Kind=="collision"),"actual dispatch activate collision visited");
 uint selection=selectionBefore;
 foreach(var e in ledgerEvents.Where(e=>e.Kind=="collision"))
 {
  Check(e.SelectionSeedBefore==selection,"selection seed follows separate owner");
  var direct=e.DirectCells??throw new Exception("direct cells missing");var area=e.AreaCells??throw new Exception("area cells missing");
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
 Check(Skill().SelectionSeed==selection,"selection ledger final seed");
 uint expectedBytes=bytesBefore;
 foreach(var e in ledgerEvents.Where(e=>e.Kind=="dispatch"&&e.StageOrdinal==1))
 {
  uint before=expectedBytes;for(int i=0;i<3;i++){uint c=(expectedBytes>>16)&255;expectedBytes=(expectedBytes&0xffff)|((c==255?1:c+1)<<16);}
  Check(e.DispatchSub is {} sub&&sub.SeedBefore==before&&sub.SeedAfter==expectedBytes&&sub.SecondDraw.HasValue&&sub.SelectedSkill==184,"actual next184 dispatch owns three zero-probability draws");
 }
 Check(Skill().ByteSeed==expectedBytes,"root39 has no invented root sub-selection draws");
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
 Check(casts.Length==1&&casts[0].SkillId==11073&&casts[0].CastSerial>0&&casts[0].CastInstance>0,"exactly one original195 root action");
 Check(hurts.Select(e=>e.ImpactOrdinal).SequenceEqual(Enumerable.Range(1,impacts.Count).Select(x=>(long)x)),"authorized176 full cast ordinals no dedup");
 for(int i=0;i<impacts.Count;i++)
 {
  var hit=hurts[i];var impact=impacts[i];
  Check(hit.SkillId==11073&&hit.CastSerial==casts[0].CastSerial&&hit.CastInstance==casts[0].CastInstance&&hit.Target.Guid.Uid==impact.TargetBefore.TargetUid&&ReferenceEquals(hit.TargetCreation,hit.Target.CreationIdentity)&&hit.Damage==impact.Damage&&hit.FinalHp==impact.HpAfter,"actual authorized defender damage cast binding");
 }
 if(impacts.Last().HpAfter==0)Until(()=>target.Snapshot().Body.Unit.IsDead,"actual source death171");
 else Until(()=>target.Snapshot().Body.Values64[3]==impacts.Last().HpAfter,"actual sampled85");
 Console.WriteLine("SOURCE_OUTCOME status="+receipt.Status+" events="+ledgerEvents.Count+" impacts="+impacts.Count+" selection="+selection+" death="+target.Snapshot().Body.Unit.IsDead);
 // Independent evidence batch: only natural damage and existing2437 recreate.
 while(!target.Snapshot().Body.Unit.IsDead&&Skill().Gas>=4)
 {
  Practice(client.TryRequestCombatPracticeState,"natural continuation state");
  ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,39),"natural continuation ready");
  int count=Skill().Casts.Count;int offset=client.CombatPracticeEvents.Count;
  Check(client.TryCastCombatPractice(target,39),"natural continuation187");
  Until(()=>Skill().Casts.Count==count+1&&Skill().Casts[^1].Status!="pending","natural continuation retirement");
  var natural=MobilePracticeSkillPolicy.DamageImpacts(Skill().Casts[^1]);
  Until(()=>client.CombatPracticeEvents.Skip(offset).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==natural.Count,"natural continuation176");Fence();
 }
 Check(target.Snapshot().Body.Unit.IsDead&&Skill().Gas>=2,"natural death with actual Gas reserved for second creation; no HP or RNG injection");
 Practice(client.TryRequestCombatPracticeState,"dead source State");
 long oldServerGeneration=client.CombatPractice.Lesson!.TargetCreationGeneration??throw new Exception("server generation missing");
 Check(client.CanRebuildCombatPractice(target),"actual corpse rebuild admission");
 Practice(()=>client.TryRebuildCombatPractice(target),"actual2437 corpse recreate");
 Until(()=>scope.Registry.FindController(guid) is {} replacement&&!ReferenceEquals(replacement,target),"actual83 followed by replacement82");
 var nextTarget=scope.Registry.FindController(guid)!;var newCreation=nextTarget.CreationIdentity;
 Check(!scope.Current(target)&&scope.Current(nextTarget)&&!ReferenceEquals(identity,newCreation),"same GUID receives distinct current creation");
 Check(!client.CanCastCombatPractice(target,39),"old target reference cannot cast after recreation");
 Check(nextTarget.Snapshot().Body.Values64[3]==144&&!nextTarget.Snapshot().Body.Unit.IsDead,"new actual target full HP144");
 Practice(client.TryRequestCombatPracticeState,"new creation source State");
 Check(client.CombatPractice.Lesson!.TargetCreationGeneration is {} nextGeneration&&nextGeneration!=oldServerGeneration,"new actual server generation receipt");
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(nextTarget,39),"new creation actual39 ready");
 int newCount=Skill().Casts.Count,newEvents=client.CombatPracticeEvents.Count,newGas=Skill().Gas;
 Check(client.TryCastCombatPractice(nextTarget,39),"new creation actual187");
 Until(()=>Skill().Casts.Count==newCount+1&&Skill().Casts[^1].Status!="pending","new creation actual source retirement");
 var newRoot=Skill().Casts[^1];var newImpacts=MobilePracticeSkillPolicy.DamageImpacts(newRoot);
 Check(newRoot.RootSkill==39&&newRoot.GasBefore==newGas&&newRoot.GasAfter==newGas-2&&newRoot.Target.CreationGeneration!=receipt.Target.CreationGeneration,"new root owns real new generation and Gas2");
 Check(newImpacts.Count>0,"new creation produces actual collision hits");
 Until(()=>client.CombatPracticeEvents.Skip(newEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==newImpacts.Count,"new creation authorized176");Fence();
 var newWire=client.CombatPracticeEvents.Skip(newEvents).ToArray();var newCast=newWire.Single(e=>e.Kind==MobileCombatPracticeEventKind.Cast);var newHurts=newWire.Where(e=>e.Kind==MobileCombatPracticeEventKind.Hurt).ToArray();
 Check(newCast.CastSerial!=casts[0].CastSerial&&newCast.CastInstance!=casts[0].CastInstance,"new cast serial and instance never reuse old root token");
 Check(newHurts.Select(e=>e.ImpactOrdinal).SequenceEqual(Enumerable.Range(1,newHurts.Length).Select(i=>(long)i)),"new root authorization ordinal restarts at one");
 for(int i=0;i<newHurts.Length;i++)Check(ReferenceEquals(newHurts[i].Target,nextTarget)&&ReferenceEquals(newHurts[i].TargetCreation,newCreation)&&newHurts[i].CastSerial==newCast.CastSerial&&newHurts[i].CastInstance==newCast.CastInstance&&newHurts[i].Damage==newImpacts[i].Damage&&newHurts[i].FinalHp==newImpacts[i].HpAfter,"second root each actual authorization binds only new creation");
 Console.WriteLine("REBUILD_OUTCOME roots="+Skill().Casts.Count+" oldGeneration="+oldServerGeneration+" newGeneration="+newRoot.Target.CreationGeneration+" newHits="+newImpacts.Count);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(target),"old creation retired");
 string ledger=JsonSerializer.Serialize(Skill());int savedMp=host.Store.State.MobileMetricRecords[character].Resources.Mp;
 client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(Skill())==ledger&&host.Store.State.MobileMetricRecords[character].Resources.Mp==savedMp,"cold load actual Wenshu ledger and MP");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual cold TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"actual cold authentication");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual cold role selection");Enter();
 Practice(client.TryRequestCombatPracticeState,"cold actual Wenshu learned state");
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,39}),"cold wire keeps actual independent Wenshu learning");
 Check(client.Presentation.CurrentMp==host.Store.State.MobileMetricRecords[character].Resources.Mp,"cold82 current actual MP");
 Console.WriteLine($"FINALPASS {checks} actual Wenshu recreation checks; source RNG observed");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
