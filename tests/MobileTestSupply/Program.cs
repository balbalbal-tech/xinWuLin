using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using GsFoundation.PlayerBaseAttributes;
using GsFoundation.EquipmentAttackSource;
using GsFoundation.PlayerZeroAttackSource;
using Jianxia2.BusinessHost.ActiveSkills;
using SourceAttack=GsFoundation.PlayerZeroAttackSource.PlayerZeroAttackSource;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root ");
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
MobileBootstrapClient NewClient()=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatMedicine:true,enableCombatHpMedicine:true,enableIronSpear:true,enableWeaponSupply:true,enableWeaponInstance:true);
var client=NewClient();
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatMedicine:true,EnableCombatHpMedicine:true,EnableIronSpear:true,EnableWeaponSupply:true,EnableWeaponInstance:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Drain real TCP at the current controlled server time; do not advance gameplay merely to receive its packets.
void UntilTransport(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+client.CombatPractice.Error);Thread.Yield();}}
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

void RunPreparation()
{
 long end=Environment.TickCount64+15_000;
 while(client.TestPreparation.Status==MobileTestPreparationStatus.Running)
 {
  clock.Advance(56);ms+=56;host.PollMobileBootstrapOnce();client.Pump();client.AdvanceTestPreparation();
  if(Environment.TickCount64>end)throw new TimeoutException("preparation: "+client.TestPreparation.Step+":"+client.TestPreparation.Error);
  Thread.Sleep(1);
 }
 Console.WriteLine("PREPARATION "+JsonSerializer.Serialize(client.TestPreparation));
}

void RunSupply()
{
 long end=Environment.TickCount64+15_000;
 while(client.TestSupply.Status==MobileTestPreparationStatus.Running)
 {
  clock.Advance(56);ms+=56;host.PollMobileBootstrapOnce();client.Pump();client.AdvanceTestSupply();
  if(Environment.TickCount64>end)throw new TimeoutException("supply: "+client.TestSupply.Step+":"+client.TestSupply.Error);
  Thread.Sleep(1);
 }
 Console.WriteLine("SUPPLY "+JsonSerializer.Serialize(client.TestSupply));
}
void Story(Func<bool> submit,string label)
{
 Check(submit(),label+" submitted");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,label);
 Check(client.Starter261 is {State:MobileStarter261LoadState.Ready,Reply:{Accepted:true,Saved:true}},label+" accepted saved");
}
string SupplyLedger()
{
 var s=host.Store.State;var m=s.MobileMetricRecords[character];
 return JsonSerializer.Serialize(new{m.Medicine,m.HpMedicine,s.MobileIronSpears,s.MobileWeaponSupplies,s.MobileWeaponInstances},BusinessStore.Json);
}
try
{
 Check(MobileBootstrapClient.TestSupplyPlan(false,false,false,false).Count==0,"no negotiated grants means empty plan");
 Check(MobileBootstrapClient.TestSupplyPlan(true,true,true,true).SequenceEqual(new[]{MobileTestSupplyKind.HpMedicine,MobileTestSupplyKind.MpMedicine,MobileTestSupplyKind.IronSpear,MobileTestSupplyKind.BambooBow,MobileTestSupplyKind.WaterFireStick,MobileTestSupplyKind.JudgePen,MobileTestSupplyKind.WillowDualBlade,MobileTestSupplyKind.FlyingFishHand,MobileTestSupplyKind.WillowDart,MobileTestSupplyKind.BlackIronClaw,MobileTestSupplyKind.NoviceDagger}),"bounded eleven current supplies in order");
 Check(MobileBootstrapClient.TestSupplyPlan(false,true,false,true).Count==0,"dependent capability cannot enter plan alone");
 Check(MobileBootstrapClient.TestSupplyPlan(false,false,true,true).SequenceEqual(new[]{MobileTestSupplyKind.IronSpear,MobileTestSupplyKind.BambooBow,MobileTestSupplyKind.WaterFireStick,MobileTestSupplyKind.JudgePen,MobileTestSupplyKind.WillowDualBlade,MobileTestSupplyKind.FlyingFishHand,MobileTestSupplyKind.WillowDart,MobileTestSupplyKind.BlackIronClaw,MobileTestSupplyKind.NoviceDagger}),"weapon-only plan has no medicine level2 prerequisite");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 Check(auth.Success&&auth.WeaponInstanceAccepted&&auth.WeaponSupplyAcceptedVersion==MobileWeaponSupplyCatalog.Version,"real medicine supply instance capability auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="独立补给测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"fresh role saved");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"real select");Enter();
 Check(client.EquipmentState!.Items.Select(i=>i.TypeId).OrderBy(x=>x).SequenceEqual(new uint[]{1001,1010,2171,2177,2249,7595}),"original six already created and received in82");
 string legacy=JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items,BusinessStore.Json);
 WalkTo(74.4160003662f,79.4822998047f);
 string empty=SupplyLedger();
 Check(client.TryBeginTestSupply()&&client.TestSupply.Status==MobileTestPreparationStatus.Stopped&&client.TestSupply.Error.Contains("真实2级"),"level1 medicine prerequisite reports without implicit growth");
 Check(host.Store.State.Gameplay.Actors[character].Level==1&&SupplyLedger()==empty&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"no upgrade learning grant or seed created by failed prerequisite");
 // Exercise the existing normal services, then inspect the real level2-but-unlearned35 gate.
 Story(client.TryRequestStarter261State,"state261");Story(client.TryOpenStarter261,"open261");Story(client.TryAcceptStarter261,"accept261");
 Story(client.TryFinishStarter261,"finish261");Story(client.TryCloseStarter261,"close261");
 Check(client.TryRequestManualLevelUp(),"actual622 sent explicitly by fixture");Until(()=>client.Presentation.CurrentLevel==2,"actual84 level2");
 Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth?.Receipts.Single().Timer.Completed==true,"actual source growth timer completion");
 Check(client.TryBeginTestSupply(),"level2 supply begins real prerequisite read");RunSupply();
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Stopped&&client.TestSupply.Error.Contains("罗汉拳1级")&&SupplyLedger()==empty&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null,"server-unlearned35 stops before every grant");
 Check(client.TryBeginTestPreparation(),"explicit separate person preparation");RunPreparation();
 Check(client.TestPreparation.Status==MobileTestPreparationStatus.Completed&&client.CombatPractice.Lesson!.Learned.Single().Id==35,"existing person flow saves only negotiated35");
 Check(client.TryBeginTestSupply(),"cancel case begins real read");client.CancelTestSupply();
 UntilTransport(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"cancelled practice read");client.AdvanceTestSupply();
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Stopped&&SupplyLedger()==empty,"cancel and late read cannot grant");
 // Match the real UI handoff: an actual NPC menu exists and must be closed before grant admission.
 Story(client.TryRequestStarter261State,"supply menu state");Story(client.TryOpenStarter261,"supply menu open");
 Check(client.TryBeginTestSupply(),"independent supply coordinator started");
 Check(!client.TryBeginTestSupply()&&!client.TryBeginTestPreparation(),"duplicate and competing person coordinator refused");RunSupply();
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Completed,"eleven grants completed: "+client.TestSupply.Error);
 Check(client.Medicine is {Item:{Count:99},HpItem:{Count:99},Value:{Claimed:true,HpClaimed:true}},"actual HP and MP99 each with original wire inventory");
 Check(client.EquipmentState!.Items.Count==15&&client.IronSpear.Value is {Claimed:true} spear&&new uint[]{1008,1009,1011,1002,1005,1007,1013,1015}.All(type=>spear.Supplies!.Single(s=>s.Type==type).Claimed),"actual spear bow stick and pen saved and received");
 Check(host.Store.State.MobileWeaponInstances is {Count:9},"nine existing instance records own server seed and time");
 MobileWeaponInstancePolicy.Validate(host.Store.State);Check(true,"actual saved instance cold arithmetic remains valid");
 Check(JsonSerializer.Serialize(host.Store.State.MobileEquipmentPreviews[character].Items,BusinessStore.Json)==legacy,"original six instances unchanged");
 Check(client.TestSupply.Confirmed.Count==11&&host.Store.State.MobileMetricRecords[character].PracticeSkill!.Casts.Count==0,"eleven server confirmations and no casts");
 string granted=SupplyLedger();int creates=client.ObservedOpcodes.Count(x=>x==102);
 Check(client.TryBeginTestSupply(),"explicit rerun reads grant ledgers");RunSupply();
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Completed&&client.TestSupply.Confirmed.Count(s=>s.Contains("已领，跳过"))==11,"all eleven already-claimed entries skipped");
 Check(SupplyLedger()==granted&&client.ObservedOpcodes.Count(x=>x==102)==creates,"rerun sends no new item and never rerolls seed/time or refills medicine");
 Check(client.TryBeginTestSupply(),"leave case begins read");Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");client.AdvanceTestSupply();
 Check(client.TestSupply.Status==MobileTestPreparationStatus.Stopped&&SupplyLedger()==granted,"scope retirement stops continuation and preserves prior grants");
 Console.WriteLine($"FINALPASS {checks} bounded supply checks; eleven existing grant services and no extra ledger, implicit leveling or teleport");
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
