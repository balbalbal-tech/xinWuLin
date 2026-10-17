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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true,enableCombatBasicAttack:timing);
var client=NewClient(true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,EnableCombatBasicAttack:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Transport is allowed to drain without advancing the authoritative test clock.
// This proves193/194 now and no195 before the exact667ms presentation gate.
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
void State(){Check(client.TryRequestCombatPracticeState(),"actual2430");Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"actual2431");Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&client.CombatPractice.Lesson is{Saved:true,Code:""},"actual basic state saved:"+client.CombatPractice.Error);}
StoredMobileBasicAttack Basic()=>host.Store.State.MobileMetricRecords[character].BasicAttack??throw new Exception("basic owner missing");
MobileBasicRootReceipt Last()=>Basic().Casts[^1];
string Resources(){var r=host.Store.State.MobileMetricRecords[character].Resources;return JsonSerializer.Serialize(new{r.Hp,r.MaxHp,r.Mp,r.MaxMp,r.Third,r.MaxThird});}
try
{
 Check(!new MobileBootstrapOptions(projection).EnableCombatBasicAttack,"server capability default false");
 Check(!System.Text.Encoding.UTF8.GetString(WireJson.Encode(new AuthRequest())).Contains("CombatBasicAttack"),"old auth omits capability");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.CombatBasicAttackAccepted,"independent basic capability negotiated");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="空手甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual L1 selection");Enter();State();
 Check(host.Store.State.Gameplay.Actors[character].Level==1&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"actual innate L1 has no fake lesson35");
 Check(client.CombatPractice.Lesson is{Learned.Count:0,Combat:null,BasicAttack:{Innate:true,NextCastSequence:1}},"actual independent wire state without learned combat");
 Check(client.EquipmentState?.HasEquippedWeapon==false&&MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character) is null,"actual validated inventory is unarmed");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();State();
 Check(client.Presentation.Map!.InstanceGuid.MapId==8&&host.Store.State.Gameplay.Actors[character].Level==1,"actual L1 west map without261 completion");
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is not null,"actual target82");
 var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(ObjGuid.Create(28732,10))!;
 var p=target.Snapshot().Body.Locatable.Position;WalkTo(p.X,p.Z,1);State();
 Until(()=>client.CanCastCombatBasicAttack(target),"actual basic ready");string resources=Resources();int firstEvents=client.CombatPracticeEvents.Count;
 Check(client.TryCastCombatBasicAttack(target),"explicit once real187 display11001");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(firstEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"actual188193194");
 var first=Last();var stage=client.CombatPracticeEvents.Skip(firstEvents).ToArray();
 Check(stage.Select(e=>e.Kind).SequenceEqual(new[]{MobileCombatPracticeEventKind.Chant,MobileCombatPracticeEventKind.Channel}),"0ms193 plus667ms194 immediate exactly once");
 Check(stage.All(e=>e.SkillId==11001&&e.CastSerial!=0&&e.CastInstance!=0),"actual nonzero188 bound stages");
 Check(first.Impact is null&&first.ActivatedFrame is null&&first.Status=="pending","presentation cannot activate source or grant damage");
 Check(!client.TryCastCombatBasicAttack(target),"single pending refuses repeated local request");
 Console.WriteLine($"SOURCE_DISPATCH frame={first.DispatchFrame} observedAccepted={host.MobileBootstrapDiagnostics.Accepted}");
 while(host.MobileBootstrapDiagnostics.Accepted<first.DispatchFrame+5){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();}
 Check(Last().ActivatedFrame==first.DispatchFrame+5&&Last().Impact is null,"source actual frame5 activates without same-visit damage");
 while(host.MobileBootstrapDiagnostics.Accepted<first.DispatchFrame+6){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();}UntilFrozen(()=>client.CombatPracticeEvents.Skip(firstEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),"source6 actual176");
 var impact=Last().Impact!;
 Check(impact.Frame==first.DispatchFrame+6&&Last().Status=="pending","source6 actual collision independently precedes195");
 Check(client.CombatPracticeEvents.Skip(firstEvents).All(e=>e.Kind!=MobileCombatPracticeEventKind.Cast),"damage not delayed to mobile667");
 Check(impact.TargetBefore.TargetUid==28732&&impact.Trace.Damage?.Damage is null or >=0,"actual selected target and observed source outcome");
 int damage=impact.Trace.Damage?.Damage??0;int hpAfter=impact.Trace.Damage?.HpAfter??impact.TargetBefore.Hp;
 Check(host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==hpAfter&&impact.TargetBefore.Hp-damage==hpAfter,"actual committed then applied HP equation");
 Check(Resources()==resources&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"actual source MP Gas zero and no learned35 mutation");
 Console.WriteLine($"SOURCE_OUTCOME frame={impact.Frame} attack={impact.Trace.Sample?.Attack} externalDraws={impact.Trace.Sample?.ExternalDraws} damage={damage} outcome={impact.Trace.Outcome}");
 while(host.MobileBootstrapDiagnostics.Accepted<first.DispatchFrame+7){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();}Check(Last().RetiredFrame==first.DispatchFrame+7,"source next accepted visit retires one hit projectile");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(first.AcceptedMs+666));host.PollMobileBootstrapOnce();client.Pump();
 Check(client.CombatPracticeEvents.Skip(firstEvents).All(e=>e.Kind!=MobileCombatPracticeEventKind.Cast),"wall666 cannot publish195");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(first.AcceptedMs+667));UntilFrozen(()=>client.CombatPracticeEvents.Skip(firstEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"wall667 actual195");
 Check(Last().Status=="pending"&&client.CombatPracticeEvents.Skip(firstEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Chant)==1,"195 does not restart chant or free action early");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(first.AcceptedMs+1067));UntilFrozen(()=>Last().Status=="resolved"&&client.CombatPractice.Lesson?.BasicAttack?.PendingCastId=="","source retired plus actual1067 terminal");
 Check(client.CombatPracticeEvents.Skip(firstEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==1&&!client.CombatPracticeEvents.Skip(firstEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),"normal actual hurt terminal once without cancellation");
 // A second genuine root demonstrates movement cancellation with no clock/RNG edit.
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28733,10)) is not null,"second source target82");
 var second=scope.Registry.FindController(ObjGuid.Create(28733,10))!;p=second.Snapshot().Body.Locatable.Position;WalkTo(p.X,p.Z,1);State();
 Until(()=>client.CanCastCombatBasicAttack(second),"next actual basic ready");int cancelEvents=client.CombatPracticeEvents.Count;uint rng=Basic().ProbabilitySeed,arng=Basic().AttackSeed;
 Check(client.TryCastCombatBasicAttack(second),"second actual187");UntilFrozen(()=>client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"second real193194");
 long beforeHp=host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp;var here=client.RepeatedPath!.Motion.Position;
 Check(client.RequestRepeatedPath(new(here.X+.1f,0,here.Z)),"real47 cancels pending source");
 UntilFrozen(()=>Last().Status=="cancelled"&&client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),"actual movement cancellation state");
 Check(Last().Impact is null&&Basic().ProbabilitySeed==rng&&Basic().AttackSeed==arng&&host.CaptureOrdinaryCreature(8,28733).ResourceState.Hp==beforeHp,"movement grants no damage and no RNG consumption");
 Fence();Until(()=>{client.AdvanceRepeated(.056);return !client.RepeatedPath!.Motion.Moving;},"cancel movement arrival");
 Until(()=>client.CanCastCombatBasicAttack(second),"server naturally restores ready after stop without2430");
 Check(client.CombatPractice.Lesson!.BasicAttack is {Status:"ready",Available:true},"actual availability transition pushed once after movement");
 // The same authoritative finite inventory getter rejects every weapon category.
 var equipment=client.EquipmentState!;var weapon=equipment.Items.First(i=>i.EquipmentSlot==10&&i.Storage==1);
 Check(client.RequestEquipment(equipment,weapon),"actual98 old weapon equip");Until(()=>!equipment.Busy,"real10699 equip");Until(()=>client.CombatPractice.Lesson?.BasicAttack?.Status=="weapon_equipped","server publishes equipped status without2430");
 Check(MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character)?.TypeId==weapon.TypeId&&equipment.HasEquippedWeapon==true&&client.CombatPractice.Lesson!.BasicAttack is{Available:false,Status:"weapon_equipped"}&&!client.TryCastCombatBasicAttack(second),"actual equipped weapon blocks innate attack");
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.Guid==weapon.Guid)),"actual100 weapon unequip");Until(()=>!equipment.Busy,"real106101 unequip");Until(()=>client.CombatPractice.Lesson?.BasicAttack?.Status=="ready","server publishes unequipped readiness without2430");
 Check(equipment.HasEquippedWeapon==false&&MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character) is null,"actual weapon removed without appearance guess");
 Until(()=>client.CanCastCombatBasicAttack(second),"cold pending ready");int coldEvents=client.CombatPracticeEvents.Count;
 Check(client.TryCastCombatBasicAttack(second),"real pending root before disconnect");UntilFrozen(()=>client.CombatPracticeEvents.Skip(coldEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"pending193 before disconnect");
 long coldSequence=Last().Sequence;client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();client=NewClient(true);host=NewHost();
 Check(Last().Sequence==coldSequence&&Last().Status=="pending"&&Last().Impact is null,"cold stored root retains original pending evidence");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold actual TCP");
 Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).CombatBasicAttackAccepted,"cold capability");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold actual selection");Enter();State();
 Until(()=>Last().Status=="cancelled","cold owner cancels prior scope");
 Check(Last().CancelReason=="reload"&&Last().Impact is null&&!client.CombatPracticeEvents.Any(),"cold pending never replays stage or damage");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");client.Disconnect();client.Dispose();client=NewClient(false);
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old-cap actual TCP");
 Check(!Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).CombatBasicAttackAccepted,"old peer never gains new capability");
 Check(!Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success&&!client.ObservedOpcodes.Contains((ushort)82),"old peer cannot silently load innate save");
 Console.WriteLine($"FINALPASS {checks} actual finite unarmed basic attack checks");
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
