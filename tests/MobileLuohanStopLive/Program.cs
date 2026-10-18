using System.Text.Json;
using System.Reflection;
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
MobileBootstrapClient NewClient(bool stop)=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true,enableCombatLuohanTiming:true,enableCombatLuohanStop:stop);
var client=NewClient(true);
var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
int intercepted=0;
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,EnableCombatLuohanTiming:true,EnableCombatLuohanStop:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Transport is allowed to drain without advancing the authoritative test clock.
// This proves193/194 now and no195 before the exact166ms presentation gate.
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
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.CombatLuohanTimingAccepted&&auth.CombatLuohanStopAccepted,"actual independent owner197 capability accepted");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();Check(client.CanUseCombatLuohanTiming&&client.CanUseCombatLuohanStop,"in-map negotiated owner197 consumer");WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 Check(client.Presentation.CurrentMp==100&&client.Presentation.CurrentMaxMp==100,"actual cold82 mana100");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 uint Pending()=>(uint)typeof(MobileBootstrapClient).GetField("_combatPendingSerial",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client)!;
 WalkTo(35.7f,53.6f);ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,35),"actual near target input ready");
 int events=client.CombatPracticeEvents.Count,wireStart=client.ObservedOpcodes.Count;
 host.BeforeOutboundWriteForTest=async(op,ct)=>{if(op==197&&Interlocked.CompareExchange(ref intercepted,1,0)==0){blocked.TrySetResult();await release.Task.WaitAsync(ct);}};
 Check(client.TryCastCombatPractice(target,35),"actual187 accepts normal owner root");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"actual188193194");
 var chant=client.CombatPracticeEvents.Skip(events).Single(e=>e.Kind==MobileCombatPracticeEventKind.Chant);long accepted=Skill().Casts[^1].AcceptedMs;
 Check(chant.CastSerial!=0&&chant.CastInstance!=0,"accepted nonzero root identity");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+166));UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"existing166 actual195");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+400));UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==1,"existing400 first176");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+900));UntilFrozen(()=>blocked.Task.IsCompleted&&client.CombatPracticeEvents.Skip(events).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==2,"existing900 second176 before blocked197");
 var final=Skill().Casts[^1];var hurts=client.CombatPracticeEvents.Skip(events).Where(e=>e.Kind==MobileCombatPracticeEventKind.Hurt).ToArray();
 Check(final.Impacts.Count==2&&final.Status is ("resolved" or "dead")&&hurts.Select(e=>(e.Damage,e.FinalHp)).SequenceEqual(final.Impacts.Select(e=>((long)e.Damage,(long)e.HpAfter))),"both actual176 equal committed source results, including legal misses");
 Check(Pending()==chant.CastSerial&&!client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Stop)&&client.CombatPractice.Lesson!.Combat!.PendingCastId.Length>0,"blocked197 retains accepted wait and following2435 cannot overtake it");
 release.TrySetResult();UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Stop)&&Pending()==0&&client.CombatPractice.Lesson!.Combat!.PendingCastId=="","normal actual197 then terminal2435");
 var stop=client.CombatPracticeEvents.Skip(events).Single(e=>e.Kind==MobileCombatPracticeEventKind.Stop);
 Check(!stop.IsCanceled&&stop.InterruptBy==0&&stop.CastSerial==chant.CastSerial&&stop.CastInstance==chant.CastInstance&&stop.Target==target,"normal197 retains captured target accepted root identity");
 var sequence=client.ObservedOpcodes.Skip(wireStart).ToArray();int stopAt=Array.IndexOf(sequence,(ushort)197),lastHurt=Array.LastIndexOf(sequence,(ushort)176);
 Check(lastHurt>=0&&stopAt>lastHurt&&sequence.Skip(stopAt+1).Contains(OrdinaryCombatOp.Changed),"actual FIFO final176 before197 before2435");
 Check(!client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),"normal terminal2435 does not synthesize cancellation after197");
 var next=scope.Registry.FindController(ObjGuid.Create(28733,10))!;ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(next,35),"second actual target ready");
 int cancelEvents=client.CombatPracticeEvents.Count;
 Check(client.TryCastCombatPractice(next,35),"actual187 next root");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"next actual188193194");
 var cancelChant=client.CombatPracticeEvents.Skip(cancelEvents).Single(e=>e.Kind==MobileCombatPracticeEventKind.Chant);var pending=Skill().Casts[^1];
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(pending.AcceptedMs+166));UntilFrozen(()=>client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"next actual195");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(pending.AcceptedMs+200));
 Check(client.RequestRepeatedPath(new(35.8f,0,53.6f)),"actual47 after195 before first400 hit");
 UntilFrozen(()=>Skill().Casts[^1].Status=="cancelled"&&client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Stop)&&Pending()==0&&client.CombatPractice.Lesson!.Combat!.PendingCastId=="","actual movement cancellation197 then2435");
 var cancel=client.CombatPracticeEvents.Skip(cancelEvents).Single(e=>e.Kind==MobileCombatPracticeEventKind.Stop);
 Check(cancel.IsCanceled&&cancel.InterruptBy==0&&cancel.CastSerial==cancelChant.CastSerial&&cancel.CastInstance==cancelChant.CastInstance&&Skill().Casts[^1].Impacts.Count==0,"actual cancelled root sends197true without invented original Move reason or damage");
 Check(!client.CombatPracticeEvents.Skip(cancelEvents).Any(e=>e.Kind is MobileCombatPracticeEventKind.Hurt or MobileCombatPracticeEventKind.ChantCancelled),"197 is sole cancellation event, no2435 duplicate");
 Fence();Until(()=>{client.AdvanceRepeated(.056);return !client.RepeatedPath!.Motion.Moving;},"actual cancellation movement completed");
 // One old-capability owner on the same durable role. No extra skill matrix.
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual old scope leave before legacy owner");
 client.Disconnect();client.Dispose();client=NewClient(false);
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old-cap owner real connection");
 var resumed=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=auth.Token});
 Check(resumed.Success&&resumed.CombatLuohanTimingAccepted&&!resumed.CombatLuohanStopAccepted,"old peer keeps Timing but no owner197 capability");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"old-cap same role selection");Enter();
 Practice(client.TryRequestCombatPracticeState,"old-cap practice state");
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28733,10)) is not null,"old-cap actual target82");
 var oldTarget=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28733,10))!;
 WalkTo(35.7f,53.6f);ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(oldTarget,35),"old-cap original35 ready");
 int legacyEvents=client.CombatPracticeEvents.Count,legacyWire=client.ObservedOpcodes.Count;
 Check(client.TryCastCombatPractice(oldTarget,35),"old-cap actual187");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(legacyEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Channel),"old-cap accepted188193194");
 var legacyRoot=Skill().Casts[^1];clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(legacyRoot.AcceptedMs+200));
 Check(client.RequestRepeatedPath(new(35.8f,0,53.6f)),"old-cap actual cancellation47");
 UntilFrozen(()=>Skill().Casts[^1].Status=="cancelled"&&Pending()==0&&client.CombatPracticeEvents.Skip(legacyEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),"old-cap empty2435 adapter still completes");
 Check(!client.ObservedOpcodes.Skip(legacyWire).Contains((ushort)197)&&!client.CombatPracticeEvents.Skip(legacyEvents).Any(e=>e.Kind==MobileCombatPracticeEventKind.Stop)&&client.Connection.Connected,"unnegotiated owner receives no197 and keeps legacy completion");
 Console.WriteLine($"SOURCE_RESULT normal={final.Status} impacts={final.Impacts.Count} damage={string.Join(',',final.Impacts.Select(i=>i.Damage))}; cancel=actual47_after195; legacy=no197");
 Console.WriteLine($"FINALPASS {checks} actual owner35 stop/legacy TCP checks; late-stop consumer tested separately; no GUI");
}
finally{release.TrySetResult();client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
