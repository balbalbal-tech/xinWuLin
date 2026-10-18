using System.Text.Json;
using System.Reflection;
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
MobileBootstrapClient NewClient(bool stop)=>new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatDensity:true,enableCombatSecond:true,enableCombatFuhu:true,enableCombatJiayeTiming:true,enableCombatFuhuTiming:true,enableCombatJiayeStop:stop,enableCombatFuhuStop:stop);
var client=NewClient(true);
BusinessServer NewHost()=>new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,EnableCombatSecond:true,EnableCombatFuhu:true,EnableCombatJiayeTiming:true,EnableCombatFuhuTiming:true,EnableCombatJiayeStop:true,EnableCombatFuhuStop:true)),clock);
var host=NewHost();
string username="practice"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Yield();}}
// Transport is allowed to drain without advancing the authoritative test clock.
// Each bounded skill keeps its existing166/300/600 or633 presentation/damage gates.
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
uint Pending()=>(uint)typeof(MobileBootstrapClient).GetField("_combatPendingSerial",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client)!;
New_OrdinaryObject Target(uint uid)
{
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(uid,10)) is not null,"actual selected target82");
 return client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(uid,10))!;
}
void Ready(New_OrdinaryObject target,int skill)
{
 WalkTo(35.7f,53.6f);ms+=5001;clock.Advance(2100);
 Until(()=>client.CanCastCombatPractice(target,skill),$"actual{skill} ready");
}
void Normal(int skill,uint uid,bool negotiated)
{
 var target=Target(uid);Ready(target,skill);int events=client.CombatPracticeEvents.Count,wireStart=client.ObservedOpcodes.Count;
 Check(client.TryCastCombatPractice(target,skill),$"actual{skill}187 normal");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==(skill==36?MobileCombatPracticeEventKind.Channel:MobileCombatPracticeEventKind.Chant)),"actual nonzero188 and initial stage");
 var chant=client.CombatPracticeEvents.Skip(events).Single(e=>e.Kind==MobileCombatPracticeEventKind.Chant);
 long accepted=Skill().Casts[^1].AcceptedMs;
 Check(chant.CastSerial!=0&&chant.CastInstance!=0&&Pending()==chant.CastSerial,$"{skill} captures exact accepted identity");
 if(skill==36)
 {
  clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+166));UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"36 existing166195");
  Check(Skill().Casts[^1].Impacts.Count==0,"36 presentation preserves300 first damage floor");
  clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+300));UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),"36 existing300 first176");
  if(Skill().Casts[^1].Status=="pending")
  {clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+600));UntilFrozen(()=>Skill().Casts[^1].Status!="pending","36 existing600 child resolution");}
 }
 else
 {
  clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+632));host.PollMobileBootstrapOnce();client.Pump();
  Check(Skill().Casts[^1].Impacts.Count==0&&client.CombatPracticeEvents.Skip(events).All(e=>e.Kind==MobileCombatPracticeEventKind.Chant),"46 at632 retains chant with no194195176197");
  clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+633));UntilFrozen(()=>Skill().Casts[^1].Status!="pending","46 existing633 resolution");
 }
 UntilFrozen(()=>Pending()==0&&client.CombatPractice.Lesson?.Combat?.PendingCastId==""&&
  (!negotiated||client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Stop)),"actual normal root end and following2435");
 var final=Skill().Casts[^1];var hurts=client.CombatPracticeEvents.Skip(events).Where(e=>e.Kind==MobileCombatPracticeEventKind.Hurt).ToArray();
 Check(final.Status is ("resolved" or "dead")&&hurts.Length==final.Impacts.Count&&hurts.Length>0&&
  hurts.Select(e=>(e.Damage,e.FinalHp)).SequenceEqual(final.Impacts.Select(i=>((long)i.Damage,(long)i.HpAfter))),$"{skill} all actual176 equal durable outcomes including legal miss");
 Check(skill==36?final.Impacts.Select((i,n)=>i.ResolvedMs==accepted+(n==0?300:600)).All(x=>x):final.Impacts.Count==1&&final.Impacts[0].ResolvedMs==accepted+633,$"{skill} existing damage timestamps retained");
 var wire=client.ObservedOpcodes.Skip(wireStart).ToArray();var stops=client.CombatPracticeEvents.Skip(events).Where(e=>e.Kind==MobileCombatPracticeEventKind.Stop).ToArray();
 if(negotiated)
 {
  Check(stops.Length==1&&!stops[0].IsCanceled&&stops[0].InterruptBy==0&&stops[0].CastSerial==chant.CastSerial&&stops[0].CastInstance==chant.CastInstance&&ReferenceEquals(stops[0].TargetCreation,target.CreationIdentity),$"{skill} one matching original197 normal end");
  int lastHurt=Array.LastIndexOf(wire,(ushort)176),stopAt=Array.IndexOf(wire,(ushort)197);
  Check(lastHurt>=0&&stopAt>lastHurt&&wire.Skip(stopAt+1).Contains(OrdinaryCombatOp.Changed),$"{skill} FIFO all176 before197 before2435");
 }
 else Check(stops.Length==0&&!wire.Contains((ushort)197),$"{skill} unnegotiated normal owner receives no197");
 Check(!client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),$"{skill} normal completion does not synthesize cancellation");
 Console.WriteLine($"SOURCE_RESULT root={skill} status={final.Status} impacts={final.Impacts.Count} damage={string.Join(',',final.Impacts.Select(i=>i.Damage))} stop={negotiated}");
}
void Cancel(int skill,uint uid,bool negotiated)
{
 var target=Target(uid);Ready(target,skill);int events=client.CombatPracticeEvents.Count,wireStart=client.ObservedOpcodes.Count;
 Check(client.TryCastCombatPractice(target,skill),$"actual{skill}187 cancel case");
 UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==(skill==36?MobileCombatPracticeEventKind.Channel:MobileCombatPracticeEventKind.Chant)),"accepted current cancellation root");
 var chant=client.CombatPracticeEvents.Skip(events).Single(e=>e.Kind==MobileCombatPracticeEventKind.Chant);long accepted=Skill().Casts[^1].AcceptedMs;
 if(skill==36)
 {clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+166));UntilFrozen(()=>client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==MobileCombatPracticeEventKind.Cast),"36 cancellation after195");}
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+(skill==36?200:100)));
 Check(client.RequestRepeatedPath(new(35.8f,0,53.6f)),$"actual47 cancels{skill} before first damage");
 UntilFrozen(()=>Skill().Casts[^1].Status=="cancelled"&&Pending()==0&&client.CombatPractice.Lesson?.Combat?.PendingCastId==""&&
  client.CombatPracticeEvents.Skip(events).Any(e=>e.Kind==(negotiated?MobileCombatPracticeEventKind.Stop:MobileCombatPracticeEventKind.ChantCancelled)),"actual cancel completion");
 var all=client.CombatPracticeEvents.Skip(events).ToArray();Check(Skill().Casts[^1].Impacts.Count==0&&!all.Any(e=>e.Kind==MobileCombatPracticeEventKind.Hurt),$"{skill} cancellation creates no damage or176");
 if(negotiated)
 {
  var stop=all.Single(e=>e.Kind==MobileCombatPracticeEventKind.Stop);
  Check(stop.IsCanceled&&stop.InterruptBy==0&&stop.CastSerial==chant.CastSerial&&stop.CastInstance==chant.CastInstance&&!all.Any(e=>e.Kind==MobileCombatPracticeEventKind.ChantCancelled),$"{skill} matching197 sole cancelled end with reason0");
 }
 else Check(!all.Any(e=>e.Kind==MobileCombatPracticeEventKind.Stop)&&!client.ObservedOpcodes.Skip(wireStart).Contains((ushort)197),$"{skill} old cap retains2435 cancellation");
 if(skill==46)Check(!all.Any(e=>e.Kind is MobileCombatPracticeEventKind.Channel or MobileCombatPracticeEventKind.Cast)&&!client.CombatFuhuCastbar.Active,"46 pre633 cancellation ends bar without194195");
 Fence();Until(()=>{client.AdvanceRepeated(.056);return !client.RepeatedPath!.Motion.Moving;},"actual cancel movement complete");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.CombatJiayeTimingAccepted&&auth.CombatFuhuTimingAccepted&&auth.CombatJiayeStopAccepted&&auth.CombatFuhuStopAccepted&&!auth.CombatLuohanStopAccepted&&!auth.RemoteCombatPreviewAccepted,"two independent owner197 capabilities without LuohanStop or Remote");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();Check(client.CanUseCombatJiayeStop&&client.CanUseCombatFuhuStop&&!client.CanUseCombatLuohanStop,"in-map independent36 and46 stop consumers");WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 foreach(int skill in new[]{36,46}){Practice(()=>client.TryOpenCombatPractice(skill),$"real{skill} open");Practice(()=>client.TryLearnCombatPractice(skill),$"real{skill} learn");}
 Check(client.CombatPractice.Lesson!.Learned.Select(x=>x.Id).Order().SequenceEqual(new[]{35,36,46}),"actual learned35/36/46 without missile skills");
 Check(client.Presentation.CurrentMp==100&&client.Presentation.CurrentMaxMp==100,"actual cold82 mana100");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");
 Practice(client.TryRequestCombatPracticeState,"west practice state");var guid=ObjGuid.Create(28732,10);Until(()=>client.OrdinaryScope?.Registry.FindController(guid) is not null,"actual target82");var scope=client.OrdinaryScope!;var target=scope.Registry.FindController(guid)!;
 var body=target.Snapshot().Body;Check(body.Unit.CharPrototypeId==1183&&body.Locatable.ModelId==4058&&body.Values64[3]==144&&body.Values64[4]==144,"actual target configuration and HP144");
 Normal(36,28732,true);
 Normal(46,28733,true);
 Cancel(36,28734,true);
 Cancel(46,28734,true);
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave before old-cap owner");
 client.Disconnect();client.Dispose();client=NewClient(false);
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old-cap real TCP");
 var oldAuth=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=auth.Token});
 Check(oldAuth.Success&&oldAuth.CombatJiayeTimingAccepted&&oldAuth.CombatFuhuTimingAccepted&&!oldAuth.CombatJiayeStopAccepted&&!oldAuth.CombatFuhuStopAccepted,"old peer keeps both timing capabilities and no new stop caps");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"old-cap same role selection");Enter();Practice(client.TryRequestCombatPracticeState,"old-cap real practice state");
 Cancel(36,28734,false);
 Normal(46,28734,false);
 Check(client.Connection.Connected,"finite normal/cancel/legacy chain remains connected");
 Console.WriteLine($"FINALPASS {checks} actual36/46 owner stop TCP checks; original RNG unchanged; no GUI");
}
finally{client.Disconnect();client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
