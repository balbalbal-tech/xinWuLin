using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int checks=0;long ms=0;uint character=0,observerCharacter=0;string observerToken="";bool holdClock=false;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
MobileBootstrapClient Client(bool owner)=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,
 enableCombatPractice:true,enableCombatDensity:true,enableCombatLuohanTiming:owner,enableRemoteCombatPreview:!owner);
using var client=Client(true);var witness=Client(false);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,
 EnableCombatLuohanTiming:true,EnableRemoteCombatPreview:true)),clock);
void Until(Func<bool> done,string label,bool frozen=false)
{
 long end=Environment.TickCount64+15000;
 while(true)
 {
  if(!frozen&&!holdClock)clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();witness.Pump();
  if(done())return;
  if(Environment.TickCount64>end)throw new TimeoutException(label+":owner="+client.Phase+":"+client.Failure+":observer="+witness.Phase+":"+witness.Failure+":host="+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault());
  Thread.Yield();
 }
}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
void Fence(MobileBootstrapClient c){Until(()=>!c.NativeClock.Pending,"clock idle");long count=c.NativeClock.PongCount;ms+=1001;Until(()=>c.NativeClock.PongCount>count,"native3/4 FIFO");}
void Enter(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"actual45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"82/56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:east));Fence(c);}
uint Create(MobileBootstrapClient c,string name,bool remote)
{
 Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual local TCP");
 var auth=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="remote"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")});
 Check(auth.Success&&auth.RemoteCombatPreviewAccepted==remote&&auth.CombatLuohanTimingAccepted!=remote,"independent remote/timing actual authentication");
 if(remote)observerToken=auth.Token;
 var created=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"actual fresh role");Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual selection");Enter(c);return created.CharacterId;
}
void Walk(MobileBootstrapClient c,float x,float z,double trim=0)
{
 var path=c.RepeatedPath!;var nav=NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:east);var start=path.Motion.Position;
 var route=(nav.FindPath(new(start.X,0,start.Z),nav.Closest(new(x,0,z)))??throw new Exception("actual route missing")).ToList();
 double remaining=trim;
 while(remaining>0&&route.Count>0){var b=route[^1];var a=route.Count>1?route[^2]:new Vec3(start.X,0,start.Z);double n=Math.Sqrt(Math.Pow(b.X-a.X,2)+Math.Pow(b.Z-a.Z,2));if(n<=remaining){remaining-=n;route.RemoveAt(route.Count-1);continue;}float f=(float)((n-remaining)/n);route[^1]=new(a.X+(b.X-a.X)*f,0,a.Z+(b.Z-a.Z)*f);break;}
 foreach(var point in route){var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;Check(c.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 route segment");Until(()=>c.MovementWritesCompleted,"47 writer");Fence(c);Until(()=>{c.AdvanceRepeated(.056);return !path.Motion.Moving&&c.MovementWritesCompleted;},"49 arrival");Fence(c);}
}
void Portal(MobileBootstrapClient c){var p=MobileWalkPortal.ForMap(25);Walk(c,(float)p.X,(float)p.Z,3);Check(c.RequestRepeatedPath(new((float)p.X,0,(float)p.Z)),"real portal47");Until(()=>{c.AdvanceRepeated(.056);return c.Phase==MobileBootstrapPhase.Loading;},"portal44");Enter(c);Check(c.Presentation.Map!.InstanceGuid.MapId==8,"actual map8");}
void Story(Func<bool> request){Check(request(),"actual261 request");Until(()=>client.Starter261.State is MobileStarter261LoadState.Ready or MobileStarter261LoadState.Error,"2107");Check(client.Starter261.Reply is{Accepted:true,Saved:true},"actual261 saved");}
void Practice(Func<bool> request){Check(request(),"actual practice intent");Until(()=>client.CombatPractice.State is MobileCombatPracticeLoadState.Ready or MobileCombatPracticeLoadState.Error,"practice response");Check(client.CombatPractice.Lesson is{Saved:true},"actual practice saved");}
StoredMobilePracticeSkill Skill()=>host.Store.State.MobileMetricRecords[character].PracticeSkill??throw new Exception("actual35 learning missing");
var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int intercepted=0,faults=0;
try
{
 host.StartAsync().GetAwaiter().GetResult();character=Create(client,"施招甲",false);Walk(client,74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State);Story(client.TryOpenStarter261);Story(client.TryAcceptStarter261);Story(client.TryFinishStarter261);Story(client.TryCloseStarter261);
 Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"actuallevel2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var growthDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<growthDue)clock.SetUtc(growthDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState);Practice(client.TryOpenCombatPractice);Practice(client.TryLearnCombatPractice);
 observerCharacter=Create(witness,"旁观乙",true);Check(!witness.CanUseRemoteCombatPreview&&!witness.CanUseCombatLuohanTiming,"remote capability remains inactive before map8");
 Portal(client);Portal(witness);Check(witness.CanUseRemoteCombatPreview&&!witness.CanUseCombatLuohanTiming,"observer map8 remote capability without own timing");Walk(witness,35.5f,53.5f);Practice(client.TryRequestCombatPracticeState);
 var casterGuid=ObjGuid.Create(character,11);Until(()=>witness.RemotePlayerScope?.Registry.FindController(casterGuid) is not null&&witness.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is not null,"observer actual known caster/target82");
 var remoteCaster=witness.RemotePlayerScope!.Registry.FindController(casterGuid)!;var casterCreation=remoteCaster.CreationIdentity;
 Check(host.Store.State.Gameplay.Actors[observerCharacter].Level==1&&host.Store.State.MobileMetricRecords[observerCharacter].PracticeSkill is null,"observer remains L1 with no learned35 owner");
 Walk(client,35.7f,53.6f);Fence(witness);
 var target=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))!;
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,35),"actual35 ready");
 int publicStart=witness.ObservedOpcodes.Count,remoteStart=witness.RemoteCombatEvents.Count,ownerStart=client.CombatPracticeEvents.Count;
 // Only the observer can receive197 in this admitted pair. Pause first so
 // both actual176 packets are observed, then fail the real writer callback.
 // This is a controlled IOException before197 write, not a kernel partial-write
 // claim and not an ambiguous owner/observer176 hook based on call count.
 host.BeforeOutboundWriteForTest=async(op,ct)=>
 {
  if(op!=197)return;
  Interlocked.Increment(ref intercepted);blocked.TrySetResult();await release.Task.WaitAsync(ct);
  Interlocked.Increment(ref faults);throw new IOException("focused_observer197_writer_failure_after_two_committed_hits");
 };
 Check(client.TryCastCombatPractice(target,35),"owner actual187");
 Until(()=>witness.RemoteCombatEvents.Skip(remoteStart).Any(e=>e.Kind==MobileRemoteCombatEventKind.Channel),"observer actual193194 without188",true);
 var start=witness.RemoteCombatEvents.Skip(remoteStart).Single(e=>e.Kind==MobileRemoteCombatEventKind.Chant);long accepted=Skill().Casts[^1].AcceptedMs;
 Check(start.CastInstance!=0&&start.CastSerial!=0&&start.Caster.Guid==casterGuid&&ReferenceEquals(start.CasterCreation,casterCreation),"remote193 binds actual known caster creation and cast identity");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+166));Until(()=>witness.RemoteCombatEvents.Skip(remoteStart).Any(e=>e.Kind==MobileRemoteCombatEventKind.Cast),"actual166 remote195",true);
 Check(Skill().Casts[^1].Impacts.Count==0,"remote195 grants no early source damage");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+400));Until(()=>witness.RemoteCombatEvents.Skip(remoteStart).Count(e=>e.Kind==MobileRemoteCombatEventKind.Hurt)==1,"actual400 remote176",true);
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+900));Until(()=>blocked.Task.IsCompleted&&Skill().Casts[^1].Status!="pending"&&witness.RemoteCombatEvents.Skip(remoteStart).Count(e=>e.Kind==MobileRemoteCombatEventKind.Hurt)==Skill().Casts[^1].Impacts.Count,"terminal197 pauses after real final176",true);
 var resolved=Skill().Casts[^1];var observed=witness.RemoteCombatEvents.Skip(remoteStart).Where(e=>e.Kind==MobileRemoteCombatEventKind.Hurt).ToArray();
 Check(observed.Length==resolved.Impacts.Count&&observed.Select(e=>(e.Damage,e.FinalHp)).SequenceEqual(resolved.Impacts.Select(e=>((long)e.Damage,(long)e.HpAfter))),"each remote176 equals actual durable damage/HP, no guessed timing");
 Check(!witness.RemoteCombatEvents.Skip(remoteStart).Any(e=>e.Kind==MobileRemoteCombatEventKind.Stop)&&witness.RemoteCombatContextCount==1,"no guessed completion while real197 is blocked");
 Check(resolved.Impacts.Count==2&&resolved.Status=="dead"&&resolved.Impacts[1].HpAfter==0,
  "both actual35 impacts are durably committed before writer fault");
 Until(()=>client.CombatPracticeEvents.Skip(ownerStart).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==2,
  "owner received each actual176 once",true);
 string committed=JsonSerializer.Serialize(resolved);int castCount=Skill().Casts.Count;
 int ownerHurts=client.CombatPracticeEvents.Skip(ownerStart).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt);
 Check(ownerHurts==2&&!witness.ObservedOpcodes.Skip(publicStart).Any(op=>op is 188 or OrdinaryCombatOp.Changed),
  "completed prefix contains two public hurts without private owner state");
 // Original176 presents hurt; independent source85/171 own held HP/death.
 // This writer-boundary fixture freezes at impact time and does not promise
 // a later source sample has already reached the owner registry.
 var ownerImpacts=client.CombatPracticeEvents.Skip(ownerStart).Where(e=>e.Kind==MobileCombatPracticeEventKind.Hurt).ToArray();
 Check(ownerImpacts.Select(e=>(e.Damage,e.FinalHp)).SequenceEqual(resolved.Impacts.Select(e=>((long)e.Damage,(long)e.HpAfter)))&&ownerImpacts[^1].FinalHp==0,
  "owner actual176 exactly matches both durable impacts ending at zeroHP");
 holdClock=true;release.TrySetResult();
 Until(()=>faults==1&&!witness.Connection.Connected&&client.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(observerCharacter,11)) is null,
  "writer IOException closes actual observer transport and publishes83",true);
 Check(client.Phase==MobileBootstrapPhase.InMap&&client.Connection.Connected&&!host.Store.WholeTransitionUnpublished,
  "observer writer fault leaves owner connected with no unpublished whole transition");
 Practice(client.TryRequestCombatPracticeState);
 Check(JsonSerializer.Serialize(Skill().Casts[^1])==committed&&Skill().Casts.Count==castCount,
  "observer failure neither cancels nor rewrites committed source root");
 Check(witness.RemoteCombatContextCount==0&&!witness.RemoteCombatEvents.Any(),"failed observer retires its public receipt scope");
 clock.Advance(2000);host.PollMobileBootstrapOnce();client.Pump();witness.Pump();Fence(client);
 Check(JsonSerializer.Serialize(Skill().Casts[^1])==committed&&Skill().Casts.Count==castCount&&
  client.CombatPracticeEvents.Skip(ownerStart).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==ownerHurts,
  "later accepted source visit cannot repeat either damage or owner176");
 Check(intercepted==1&&faults==1,"failed197 suffix is attempted once without writer retry");
 // A real new socket and AuthResume use the same observer identity. No new
 // cast request is sent; an old public prefix or terminal must not replay.
 witness.Dispose();witness=Client(false);
 Check(witness.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"observer reconnect after writer failure");
 var resumed=Call<AuthResult>(witness,Op.AuthResume,new ResumeRequest{Token=observerToken});
 Check(resumed.Success&&resumed.RemoteCombatPreviewAccepted,"same observer token resumes original public capability");
 Check(Call<ActionResult>(witness,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=observerCharacter}).Success,"observer reselects actual character");Enter(witness);
 Until(()=>witness.RemotePlayerScope?.Registry.FindController(casterGuid) is not null,"new socket receives current caster82",true);Fence(witness);
 Check(!witness.ObservedOpcodes.Any(op=>op is 193 or 194 or 195 or 176 or 197)&&!witness.RemoteCombatEvents.Any(),
  "new observer socket receives no replay of old stages, hurts or failed197");
 Check(JsonSerializer.Serialize(Skill().Casts[^1])==committed&&Skill().Casts.Count==castCount&&
  client.CombatPracticeEvents.Skip(ownerStart).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)==2&&faults==1,
  "resume leaves exact two source impacts and two owner hurts unchanged");
 Console.WriteLine($"SOURCE_RESULT root={resolved.Status} impacts={resolved.Impacts.Count} damage={string.Join(',',resolved.Impacts.Select(i=>i.Damage))}; injectedWriter197={faults}; reconnectReplay=0");
 Console.WriteLine($"FINALPASS {checks} actual dual-client writer-boundary checks; controlled IOException after two committed hits, no GUI");
}
finally{release.TrySetResult();client.Disconnect();witness.Disconnect();witness.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
