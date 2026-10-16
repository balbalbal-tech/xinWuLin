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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatRetaliation:true);
using var witness=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true);
MobileBootstrapClient client=primary;
BusinessServerOptions Options()=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatRetaliation:true));
var host=new BusinessServer(Options(),clock);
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
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="practice"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;var identity=target.CreationIdentity;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 // A real second role declines retaliation while sharing the actual map and target.
 client=witness;
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old peer actual TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="witness"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")}).Success,"old peer auth");
 var other=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="旁观乙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(other.Accepted&&other.Saved,"old peer real role");Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=other.CharacterId}).Success,"old peer selection");Enter();
 WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"old peer portal47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"old peer actual portal");Enter();
 Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"old peer target82");
 Check(!client.CanUseCombatRetaliation,"old peer has no retaliation capability");client=primary;
 WalkTo(34.0999984741f,52.2999992371f,1);
 Check(client.CanUseCombatRetaliation,"actual accepted retaliation capability");
 int casts=0;MobileRetaliationReceipt? hurt=null;
 while(hurt is null&&Skill().Gas>0)
 {
  if(host.CaptureOrdinaryCreature(8,28732).IsDead)
  {
   var retired=target;Until(()=>scope.Registry.FindController(guid) is {} live&&!ReferenceEquals(live.CreationIdentity,retired.CreationIdentity),"natural automatic recreation if prior random root killed");
   target=scope.Registry.FindController(guid)!;identity=target.CreationIdentity;
  }
  Check(casts++<10,"actual finite Gas budget");ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target),"actual cast ready");
  int before=Skill().Casts.Count;Check(client.TryCastCombatPractice(target),"actual187 root");
  Until(()=>Skill().Casts.Count==before+1,"actual root receipt");
  Until(()=>host.Store.State.MobileMetricRecords[character].Retaliations?.Any(r=>r.AppliedDamage>0)==true||Skill().Casts[^1].Status!="pending","first impact retaliation or actual root terminal");
  // Drain actual next-frame producer after a late final positive impact.
  for(int i=0;i<3;i++){clock.Advance(56);host.PollMobileBootstrapOnce();primary.Pump();witness.Pump();}
  hurt=host.Store.State.MobileMetricRecords[character].Retaliations?.FirstOrDefault(r=>r.AppliedDamage>0);
  if(hurt is null)Until(()=>Skill().Casts[^1].Status!="pending","finish actual miss root");
 }
 if(hurt is null)
 {
  Console.WriteLine("RETALIATION_DIAGNOSTIC announcements="+string.Join(" | ",client.SystemAnnouncements.TakeLast(12)));
  Console.WriteLine($"RETALIATION_DIAGNOSTIC heroHp={client.Presentation.CurrentHp} storedHp={host.Store.State.AdventurePlayers[character].Hp} metricHp={host.Store.State.MobileMetricRecords[character].Resources.Hp} accepted={host.MobileBootstrapDiagnostics.Accepted} ledgerCount={host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0} coreFailure={host.MobileAdmissionDiagnostics.LastFailure}");
 }
 Check(hurt is not null,"natural701 actual nonzero retaliation within real Gas budget");var receipt=hurt!;
 Until(()=>client.CombatRetaliationEvents.Any(e=>e.FinalHp==receipt.HpAfter&&e.Damage==receipt.AppliedDamage),"actual176 targeted hero");
 var ev=client.CombatRetaliationEvents.First(e=>e.FinalHp==receipt.HpAfter&&e.Damage==receipt.AppliedDamage);
 Check(ev.HeroGuid==client.HeroGuid&&ev.Attacker.Guid==guid&&ev.SkillId==0,"actual original176 hero target and ordinary spell0");
 Check(receipt.HpAfter==receipt.HpBefore-receipt.AppliedDamage&&receipt.HpAfter>=1&&receipt.Trace.SkillId==701&&receipt.Trace.SkillLevel==2,"actual701 source receipt and nonlethal cap");
 Until(()=>client.Presentation.CurrentHp==receipt.HpAfter,"actual own85 health");
 Check(host.Store.State.MobileMetricRecords[character].Resources.Hp==receipt.HpAfter&&host.Store.State.AdventurePlayers[character].Hp==receipt.HpAfter,"actual metric and durable player mirror");
 Until(()=>Skill().Casts[^1].Status!="pending","source root completes after retaliation");Fence();
 Check(host.Store.State.MobileMetricRecords[character].Retaliations!.GroupBy(r=>r.CastSequence).All(g=>g.Count()==1),"at most one retaliation per actual root");
 Check(witness.CombatRetaliationEvents.Count==0&&witness.Connection.Connected&&witness.Phase==MobileBootstrapPhase.InMap,"old capability peer no retaliation packet and stays live");
 Check(host.Store.State.AdventurePlayers[other.CharacterId].Hp==100,"observer player HP unchanged");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave saves actual HP");
 primary.Disconnect();witness.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 int savedHp=host.Store.State.AdventurePlayers[character].Hp;
 var cold=new BusinessServer(Options(),clock);
 try
 {
  Check(cold.Store.State.MobileMetricRecords[character].Retaliations!.Any(r=>r.Sequence==receipt.Sequence&&r.HpAfter==receipt.HpAfter),"coldload validates deterministic701 receipt");
  Check(cold.Store.State.MobileMetricRecords[character].Resources.Hp==cold.Store.State.AdventurePlayers[character].Hp&&cold.Store.State.AdventurePlayers[character].Hp==savedHp&&savedHp>=1,"coldload actual resources mirror preserved");
 }
 finally{cold.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 Console.WriteLine($"FINALPASS {checks} actual retaliation checks");
}
finally{primary.Disconnect();witness.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
