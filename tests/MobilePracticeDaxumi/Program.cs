using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWeituo:true,enableCombatDaxumi:true,enableCombatDensity:true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatWeituo:true,EnableCombatDaxumi:true,EnableCombatDensity:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Sleep(1);}}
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
 Practice(()=>client.TryOpenCombatPractice(38),"real open38");Practice(()=>client.TryLearnCombatPractice(38),"real learn38");
 Practice(()=>client.TryOpenCombatPractice(41),"real open41");Practice(()=>client.TryLearnCombatPractice(41),"real learn41");
 Check(Skill().DaxumiLearning is {SkillId:41,SkillLevel:1}&&Skill().WeituoLearning is not null,"durable distinct41 after38 learning");
 Check(client.CanUseCombatDaxumi&&client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,38,41}),"actual41 capability and learned state");
 Check(client.CombatPractice.Lesson!.DaxumiAvailableUntilUnixMs==0,"learning alone leaves server window closed");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west state");
 var scope=client.OrdinaryScope!;
 Until(()=>new uint[]{28732,28733,28734}.All(id=>scope.Registry.FindController(ObjGuid.Create(id,10)) is not null),"three actual82 roots");
 var targets=new uint[]{28732,28733,28734}.Select(id=>scope.Registry.FindController(ObjGuid.Create(id,10))!).ToArray();
 WalkTo(35.7f,53.6f);Fence();
 Check(targets.All(t=>{var p=t.Snapshot().Body.Locatable.Position;var q=client.RepeatedPath!.Motion.Position;return Math.Pow(p.X-q.X,2)+Math.Pow(p.Z-q.Z,2)<=9;}),"actual shared position within original96/32 range of each root");
 var speed=(uint)(typeof(MobileBootstrapClient).GetField("_combatSpeedEpoch",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(client)!);
 void Raw41(uint serial,New_OrdinaryObject target)
 {
  var motion=client.RepeatedPath!.Motion;
  var packet=MobileWorldCodec.EncodeSpellCastRequest(new(11075,serial,target.Guid,target.Snapshot().Body.Locatable.Position,speed,motion.Position,motion.Direction));
  client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();
 }
 int deniedAnnouncements=client.SystemAnnouncements.Count;
 Raw41(900,targets[2]);Until(()=>client.SystemAnnouncements.Count>deniedAnnouncements,"real187 before-window rejection");
 Check(Skill().Casts.Count==0&&Skill().Gas==10&&client.CombatPracticeEvents.All(e=>e.SkillId!=11075),"learned41 raw187 cannot cast without actual38 resolution");
 MobilePracticeRootReceipt Resolve38(New_OrdinaryObject target)
 {
  ms+=2100;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,38),"actual38 ready");int count=Skill().Casts.Count;
  Check(client.TryCastCombatPractice(target,38),"actual187 root38");Until(()=>Skill().Casts.Count==count+1&&Skill().Casts[^1].Status!="pending","actual38 retirement");
  var cast=Skill().Casts[^1];Check(cast.Status=="resolved","38 normally resolved before any window");
  Until(()=>client.CombatPractice.Lesson?.DaxumiAvailableUntilUnixMs>0,"full changed opens authoritative window");
  Check(client.CombatPractice.Lesson!.DaxumiAvailableUntilUnixMs==MobilePracticeSkillPolicy.DaxumiResolvedAt(cast)+4000&&client.CombatDaxumiWindow is {Known:true,RemainingMs:>0},"actual38 terminal time plus explicit NEW4000ms window");return cast;
 }
 var first=Resolve38(targets[0]);long revision=client.CombatPractice.Lesson!.Combat!.Revision;
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(MobilePracticeSkillPolicy.DaxumiResolvedAt(first)+4000));
 Until(()=>client.CombatPractice.Lesson?.DaxumiAvailableUntilUnixMs==0,"expiry actual Changed closes window");
 Console.WriteLine("EXPIRY revisionBefore="+revision+" revisionAfter="+client.CombatPractice.Lesson!.Combat!.Revision+" known="+client.CombatDaxumiWindow.Known+" remaining="+client.CombatDaxumiWindow.RemainingMs+" deadline="+client.CombatPractice.Lesson.DaxumiAvailableUntilUnixMs+" serverTime="+client.CombatPractice.Lesson.Combat.ServerTimeMs);
 Check(client.CombatPractice.Lesson!.Combat!.Revision>=revision&&client.CombatPractice.Lesson.Combat.ServerTimeMs>=MobilePracticeSkillPolicy.DaxumiResolvedAt(first)+4000&&client.CombatDaxumiWindow is {Known:true,RemainingMs:0},"expiry closes while real Player heartbeat revisions advance");
 Check(!client.CanCastCombatPractice(targets[2],41),"client cannot cast expired41");
 var source=Resolve38(targets[1]);
 Check(!targets[2].Snapshot().Body.Unit.IsDead,"different target remains alive for41");
 ms+=2001;clock.Advance(Math.Max(0,source.CooldownUntilMs-clock.GetUtcNow().ToUnixTimeMilliseconds()));
 Until(()=>client.CanCastCombatPractice(targets[2],41),"actual41 ready within granted window");
 int castCount=Skill().Casts.Count,eventCount=client.CombatPracticeEvents.Count,gas=Skill().Gas;
 Check(client.TryCastCombatPractice(targets[2],41),"actual187 root41 display11075");
 Until(()=>Skill().Casts.Count==castCount+1&&Skill().Casts[^1].Status!="pending","actual48 retirement");
 var result=Skill().Casts[^1];var ledger=result.MissileLedger!.Events;var impacts=MobilePracticeSkillPolicy.DamageImpacts(result);
 Check(result.RootSkill==41&&result.DaxumiSourceSequence==source.Sequence&&result.Target.TargetUid==28734,"actual41 binds latest resolved38 and separately selected real target");
 Check(result.GasCost==2&&Skill().Gas==gas-2,"one durable41 Gas2 debit");
 Check(result.Status=="resolved"&&ledger.Count(e=>e.Kind=="dispatch")==1&&ledger.Single(e=>e.Kind=="dispatch").Allocations!.Single() is {Prototype:48,DelayFrames:9,LifeFrames:15},"actual single48 source clock no child or invented Next");
 Check(impacts.Count>0&&impacts.All(i=>i.Daxumi is not null),"actual collision owns separate ID4 amplifier trace");
 Until(()=>client.CombatPracticeEvents.Skip(eventCount).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==impacts.Count,"all authorized actual176 for41");
 Until(()=>client.CombatPractice.Lesson?.DaxumiAvailableUntilUnixMs==0,"successful commit consumed authoritative window");
 var events=client.CombatPracticeEvents.Skip(eventCount).ToArray();var casts=events.Where(e=>e.Kind==MobileCombatPracticeEventKind.Cast).ToArray();var hurts=events.Where(e=>e.Kind==MobileCombatPracticeEventKind.Hurt).ToArray();
 Check(casts.Length==1&&casts[0] is {SkillId:11075,CastSerial:>0,CastInstance:>0},"one188-confirmed root19511075");
 for(int i=0;i<impacts.Count;i++)Check(hurts[i].SkillId==11075&&hurts[i].Target.Guid.Uid==impacts[i].TargetBefore.TargetUid&&hurts[i].Damage==impacts[i].Damage&&hurts[i].FinalHp==impacts[i].HpAfter&&hurts[i].ImpactOrdinal==i+1,"actual authorized176 agrees with committed source impact");
 Console.WriteLine("SOURCE_OUTCOME41 status="+result.Status+" impacts="+impacts.Count+" damage="+impacts.Sum(i=>i.Damage)+" target="+result.Target.TargetUid);
 Check(!client.CanCastCombatPractice(targets[2],41),"consumed window never enables a second41");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retired");
 string saved=JsonSerializer.Serialize(Skill());client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=NewHost();
 Check(JsonSerializer.Serialize(Skill())==saved,"cold replay preserves actual41 and source38 receipts");
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"cold actual TCP");Check(Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}).Success,"cold auth");Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"cold selection");Enter();Practice(client.TryRequestCombatPracticeState,"cold41 state");
 Check(client.CombatPractice.Lesson!.DaxumiAvailableUntilUnixMs==0&&client.CombatPractice.Lesson.Learned.Any(s=>s.Id==41),"cold history cannot re-open live41 window");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"cold leave");client.Disconnect();
 using var legacy=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatWeituo:true,enableCombatDensity:true);
 void LegacyUntil(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(!done()){clock.Advance(56);host.PollMobileBootstrapOnce();legacy.Pump();if(Environment.TickCount64>end)throw new TimeoutException(label+":"+legacy.Failure);Thread.Sleep(1);}}
 T LegacyCall<T>(ushort op,Versioned request)where T:Versioned{string id=legacy.SendControl(op,request);T? value=null;LegacyUntil(()=>{while(legacy.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"legacy control");return value!;}
 Check(legacy.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual old-cap TCP");Check(LegacyCall<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password}) is {Success:true,CombatDaxumiAccepted:false,CombatWeituoAccepted:true},"old38 peer does not gain41 capability");
 Check(LegacyCall<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"old-cap selection");LegacyUntil(()=>legacy.Phase==MobileBootstrapPhase.Loading,"legacy44");Check(legacy.CompleteMapLoad(legacy.ScopeEpoch),"legacy45");LegacyUntil(()=>legacy.Phase==MobileBootstrapPhase.InMap,"legacy82/56");Check(legacy.TryRequestCombatPracticeState(),"old-cap state");LegacyUntil(()=>legacy.CombatPractice.State==MobileCombatPracticeLoadState.Ready,"legacy state");
 Check(legacy.CombatPractice.Lesson!.DaxumiAvailableUntilUnixMs is null&&!legacy.CombatPractice.Lesson.Learned.Any(s=>s.Id==41)&&!legacy.CanUseCombatDaxumi,"old-cap wire omits41 and window");
 int before=Skill().Casts.Count;var forbidden=MobileWorldCodec.EncodeSpellCastRequest(new(11075,901,ObjGuid.Create(28734,10),new(37,0,55),0,new(35,0,53),new(1,0,0)));legacy.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(forbidden.Opcode,forbidden.Payload)).GetAwaiter().GetResult();LegacyUntil(()=>legacy.SystemAnnouncements.Any(x=>x.Contains("mobile_practice_skill_not_enabled",StringComparison.Ordinal)),"old-cap forged187 rejected");Check(Skill().Casts.Count==before&&legacy.CombatPracticeEvents.All(e=>e.SkillId!=11075),"old-cap creates no unknown41 root or confirmation");Check(LegacyCall<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"old-cap leave");
 Console.WriteLine($"FINALPASS {checks} actual Daxumi TCP checks; NEW chain rule, no original232 claim");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
