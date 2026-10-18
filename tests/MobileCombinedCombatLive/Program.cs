using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,
 enableManualLevelUp:true,
 enableStarter261:true,
 enableCombatPractice:true,
 enableCombatDensity:true,
 enableCombatField:true,
 enableCombatRetaliation:true,
 enableCombatMedicine:true,
 enableCombatHpMedicine:true,
 enableCombatWander:true,
 enableCombatDensityWander:true,
 enableCombatFieldWander:true,
 enableCombatChase:true,
 enableCombatDensityChase:true,
 enableCombatMedicineShortcut:true,
 enableCombatHpMedicineShortcut:true,
 enableCombatWeituo:true,
 enableIronSpear:true,
 enableWeaponSupply:true,
 enableCombatFuhu:true,
 enableCombatFuhuTiming:true,
 enableCombatLuohanTiming:true,
 enableCombatSecond:true,
 enableCombatJiayeTiming:true,
 enableCombatDaxumi:true,
 enableWeaponInstance:true,
 enableCombatBasicAttack:true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,EnableCombatField:true,EnableCombatRetaliation:true,EnableCombatMedicine:true,EnableCombatHpMedicine:true,EnableCombatWander:true,EnableCombatDensityWander:true,EnableCombatFieldWander:true,EnableCombatChase:true,EnableCombatDensityChase:true,EnableCombatMedicineShortcut:true,EnableCombatHpMedicineShortcut:true,EnableCombatWeituo:true,EnableIronSpear:true,EnableWeaponSupply:true,EnableCombatFuhu:true,EnableCombatFuhuTiming:true,EnableCombatLuohanTiming:true,EnableCombatSecond:true,EnableCombatJiayeTiming:true,EnableCombatDaxumi:true,EnableWeaponInstance:true,EnableCombatBasicAttack:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){ms+=56;clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();client.OrdinaryScope?.AdvanceStopCorrections(.056f);if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Sleep(1);}}
// Transport is allowed to drain without advancing the authoritative test clock.
// This proves193/194 now and no195 before the exact667ms presentation gate.
void UntilFrozen(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+client.CombatPractice.Error);Thread.Sleep(1);}}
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
StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("practice owner missing");
void Story(Func<bool> request,ushort op){Check(request(),"real261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107");Check(client.Starter261.Reply is{Accepted:true,Saved:true} r&&r.RequestOpcode==op,"real261 saved");}
void Practice(Func<bool> request,string label){Check(request(),label+" request");Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice");Check(client.CombatPractice.State==MobileCombatPracticeLoadState.Ready&&client.CombatPractice.Lesson is{Saved:true},label+" saved:"+client.CombatPractice.Error);}
void Spear(Func<bool> request,string label){Check(request(),label+" request");Until(()=>client.IronSpear.State is MobileIronSpearLoadState.Ready or MobileIronSpearLoadState.Error,"spear");Check(client.IronSpear.State==MobileIronSpearLoadState.Ready&&client.IronSpear.Value is{Saved:true},label+" saved:"+client.IronSpear.Error);}
var fieldIds=MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true).Where(d=>d.PrototypeId==1183).Select(d=>d.SpawnId).ToArray();
New_OrdinaryObject Target(uint uid)=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(uid,10))??throw new Exception("current target absent "+uid);
double DistanceSquared(New_OrdinaryObject t){var p=t.Snapshot().Body.Locatable.Position;var q=client.RepeatedPath!.Motion.Position;return Math.Pow(p.X-q.X,2)+Math.Pow(p.Z-q.Z,2);}
void Approach(uint uid,Func<New_OrdinaryObject,bool> ready)
{
 long end=Environment.TickCount64+15000;
 while(DistanceSquared(Target(uid))>1||!ready(Target(uid)))
 {
  var target=Target(uid);var p=target.Snapshot().Body.Locatable.Position;
  if(DistanceSquared(target)>1)WalkTo(p.X,p.Z,.5);
  long frame=host.MobileBootstrapDiagnostics.Accepted;
  Until(()=>DistanceSquared(Target(uid))<=1&&ready(Target(uid))||host.MobileBootstrapDiagnostics.Accepted-frame>=8,"current moving target admission");
  if(Environment.TickCount64>end)throw new TimeoutException("current target admission "+uid+" "+host.CaptureOrdinaryCreature(8,uid).Position+" "+client.CombatPractice.Lesson?.BasicAttack?.Status);
 }
}
try
{
 Check(fieldIds.Length==29&&fieldIds.Distinct().Count()==29,"existing29 exact unique field identities");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual combined TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});
 string[] acceptedNames={"ManualLevelUpAccepted","Starter261Accepted","CombatPracticeAccepted","CombatDensityAccepted","CombatFieldAccepted","CombatRetaliationAccepted","CombatMedicineAccepted","CombatHpMedicineAccepted","CombatWanderAccepted","CombatDensityWanderAccepted","CombatFieldWanderAccepted","CombatChaseAccepted","CombatDensityChaseAccepted","CombatMedicineShortcutAccepted","CombatHpMedicineShortcutAccepted","CombatWeituoAccepted","IronSpearAccepted","CombatFuhuAccepted","CombatFuhuTimingAccepted","CombatLuohanTimingAccepted","CombatSecondAccepted","CombatJiayeTimingAccepted","CombatDaxumiAccepted","WeaponInstanceAccepted","CombatBasicAttackAccepted"};
 Check(auth.Success&&acceptedNames.Length+1==26&&acceptedNames.All(n=>(bool)typeof(AuthResult).GetProperty(n)!.GetValue(auth)!)&&auth.WeaponSupplyAcceptedVersion==MobileWeaponSupplyCatalog.Version,"all exact26 capabilities actually negotiated");
 Check(!auth.CombatWenshuAccepted&&!auth.CombatReviveAccepted&&!auth.CombatRemoteLifeAccepted,"unrequested spell and revive capabilities remain absent");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="综合试炼甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"actual fresh combined role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();State();
 Check(host.Store.State.Gameplay.Actors[character].Level==1&&host.Store.State.MobileMetricRecords[character].PracticeSkill is null&&client.CombatPractice.Lesson?.BasicAttack?.Innate==true,"Basic innate coexists before any lesson");
 WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();long wait=Math.Max(0,growth.Timer.DueUnixMs-clock.GetUtcNow().ToUnixTimeMilliseconds());clock.Advance(wait);ms+=wait;
 Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"lesson state");Practice(client.TryOpenCombatPractice,"open35");Practice(client.TryLearnCombatPractice,"learn35");
 foreach(int skill in new[]{38,41}){Practice(()=>client.TryOpenCombatPractice(skill),"open"+skill);Practice(()=>client.TryLearnCombatPractice(skill),"learn"+skill);}
 Check(client.CombatPractice.Lesson!.Learned.Select(s=>s.Id).Order().SequenceEqual(new[]{35,38,41})&&client.CombatPractice.Lesson.DaxumiAvailableUntilUnixMs==0,"only requested lessons learned and no window from learning");
 Spear(client.TryRequestIronSpearState,"supply state");Spear(client.TryOpenIronSpear,"real elder contact");Spear(client.TryClaimIronSpear,"real1006 claim");
 var spear=MobileIronSpearPolicy.Find(host.Store.State,character)!;
 Check(host.Store.State.MobileWeaponInstances?.ContainsKey(spear.Guid)==true,"actual claimed spear has persisted source instance");
 var equipment=client.EquipmentState!;Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==1006)),"real98 equip spear");Until(()=>!equipment.Busy,"10699 spear equip");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"real portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal");Enter();State();
 Until(()=>fieldIds.All(uid=>client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(uid,10)) is not null),"all29 real82 admissions");
 Check(client.Presentation.Map!.InstanceGuid.MapId==8&&fieldIds.All(uid=>host.CaptureOrdinaryCreature(8,uid).Live),"actual map8 existing29 live roots");
 equipment=client.EquipmentState!;Check(equipment.HasEquippedWeapon==true&&MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character)?.TypeId==1006,"real spear carried across map with authoritative getter");
 Check(client.CombatPractice.Lesson?.BasicAttack is{Status:"weapon_equipped",Available:false}&&!client.TryCastCombatBasicAttack(Target(28735)),"equipped spear visibly refuses Basic");
 Check(client.RequestEquipment(equipment,equipment.Items.Single(i=>i.TypeId==1006)),"real100 unequip spear");Until(()=>!equipment.Busy,"106101 unequip");
 Until(()=>client.CombatPractice.Lesson?.BasicAttack?.Status=="ready","actual pushed ready after unequip");
 Check(equipment.HasEquippedWeapon==false&&MobileEquipmentExchangePolicy.CurrentWeapon(host.Store.State,character) is null,"actual empty weapon owner");
 Approach(28735,client.CanCastCombatBasicAttack);var basicTarget=Target(28735);int events=client.CombatPracticeEvents.Count,skillCount=Skill().Casts.Count;
 Check(client.TryCastCombatBasicAttack(basicTarget),"actual187 Basic on current field target");UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"real Basic188193194");
 Check(Last().Status=="pending"&&!client.TryCastCombatPractice(basicTarget,38)&&Skill().Casts.Count==skillCount,"Basic pending rejects skill request without second durable root");
 Until(()=>Last().Status!="pending"&&client.CombatPractice.Lesson?.BasicAttack?.PendingCastId=="","actual Basic natural terminal");
 Check(Last().Status=="resolved"&&client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==(Last().Impact is null?0:1),"natural Basic terminal and exactly its source-authorized hurt count");
 Check(client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Cast)==1,"normal Basic publishes195 once even when moving target leaves source cell");
 var basicImpact=Last().Impact;
 Console.WriteLine($"COMBINED_BASIC uid=28735 dispatch={Last().DispatchFrame} impact={Last().Impact?.Frame} damage={Last().Impact?.Trace.Damage?.Damage} outcome={(basicImpact is null?"no_collision":basicImpact.Trace.Outcome)} accepted={host.MobileBootstrapDiagnostics.Accepted}");
 // Reuse one existing normal missile chain. Never freeze the moving targets or
 // widen its range/window; select a currently alive receiver in actual range.
 Approach(28736,t=>client.CanCastCombatPractice(t,38));var sourceTarget=Target(28736);events=client.CombatPracticeEvents.Count;long basicSequence=Last().Sequence;
 Check(client.TryCastCombatPractice(sourceTarget,38),"actual187 learned38 after Basic");UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"actual38 confirmed195");
 Check(Skill().Casts[^1].Status=="pending"&&!client.TryCastCombatBasicAttack(sourceTarget)&&Last().Sequence==basicSequence,"skill pending rejects Basic without second durable root");
 Until(()=>Skill().Casts[^1].Status!="pending"&&client.CombatPractice.Lesson?.DaxumiAvailableUntilUnixMs>0,"normal38 source retirement opens window");
 var source=Skill().Casts[^1];Check(source.Status=="resolved"&&MobilePracticeSkillPolicy.RootSkill(source)==38&&client.CombatPractice.Lesson!.DaxumiAvailableUntilUnixMs==MobilePracticeSkillPolicy.DaxumiResolvedAt(source)+4000,"actual38 owns explicit NEW4s one-use41 gate");
 New_OrdinaryObject? next=null;
 Until(()=>{next=fieldIds.Select(Target).Where(t=>!t.Snapshot().Body.Unit.IsDead&&DistanceSquared(t)<=Math.Pow(DaxumiSource.Row(41,1).UseRange/32d,2)&&client.CanCastCombatPractice(t,41)).OrderBy(DistanceSquared).FirstOrDefault();return next is not null;},"actual41 ready in existing range and window");
 Check(client.TryCastCombatPractice(next!,41),"actual187 chained41");
 Until(()=>MobilePracticeSkillPolicy.RootSkill(Skill().Casts[^1])==41&&Skill().Casts[^1].Status!="pending","actual41 retirement");
 var end=Skill().Casts[^1];Until(()=>client.CombatPractice.Lesson?.DaxumiAvailableUntilUnixMs==0,"consumed41 window push");
 Check(end.Status=="resolved"&&end.DaxumiSourceSequence==source.Sequence&&Last().Sequence==basicSequence,"one normal41 chain preserves disjoint innate history");
 Check(!host.Store.State.MobileMetricRecords[character].PracticeSkill!.Casts.Any(c=>c.Status=="pending")&&Last().Status!="pending","no overlapping pending roots after finite chain");
 Console.WriteLine($"COMBINED_CHAIN source38={source.Sequence} root41={end.Sequence} uid={end.Target.TargetUid} impacts={MobilePracticeSkillPolicy.DamageImpacts(end).Count}; 29 field roots enabled, no all-skill matrix");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual clean leave");
 Console.WriteLine($"FINALPASS {checks} actual26-cap finite combined play checks");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
