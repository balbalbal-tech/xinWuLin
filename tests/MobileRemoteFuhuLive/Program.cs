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
int checks=0;long ms=0;uint character=0,observerCharacter=0;string observerToken="";
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
MobileBootstrapClient Client(bool owner,bool fuhu=true)=>new(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,
 enableCombatPractice:true,enableCombatDensity:true,enableCombatFuhu:owner,enableCombatFuhuTiming:owner,enableRemoteCombatPreview:!owner,enableRemoteCombatFuhuPreview:!owner&&fuhu);
using var client=Client(true);var witness=Client(false);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatDensity:true,
 EnableCombatFuhu:true,EnableCombatFuhuTiming:true,EnableRemoteCombatPreview:true,EnableRemoteCombatFuhuPreview:true)),clock);
void Until(Func<bool> done,string label,bool frozen=false)
{
 long end=Environment.TickCount64+15000;
 while(true)
 {
  if(!frozen)clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();witness.Pump();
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
 Check(auth.Success&&auth.RemoteCombatPreviewAccepted==remote&&auth.RemoteCombatFuhuPreviewAccepted==remote&&auth.CombatFuhuTimingAccepted!=remote,"independent remote46/timing actual authentication");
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
var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int intercepted=0;
try
{
 // The codec preserves the original twelve-field payload, including nonzero bool decoding.
 var stop=new MobileSpellStop(ObjGuid.Create(1,11),new(1,0,2),new(1,0,0),5,11046,1,ObjGuid.Create(28732,10),new(3,0,4),7,0,true,0);
 var encoded=MobileWorldCodec.EncodeSpellStop(stop);Check(encoded.Opcode==197&&MobileWorldCodec.DecodeSpellStop(encoded)==stop,"original197 twelve-field round trip");
 bool bad=false;try{MobileWorldCodec.EncodeSpellStop(stop with{InterruptBy=6});}catch(ProtocolException){bad=true;}Check(bad,"unknown197 interruption reason refused");
 host.StartAsync().GetAwaiter().GetResult();character=Create(client,"施招甲",false);Walk(client,74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State);Story(client.TryOpenStarter261);Story(client.TryAcceptStarter261);Story(client.TryFinishStarter261);Story(client.TryCloseStarter261);
 Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"actuallevel2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var growthDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<growthDue)clock.SetUtc(growthDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState);Practice(client.TryOpenCombatPractice);Practice(client.TryLearnCombatPractice);
 Practice(()=>client.TryOpenCombatPractice(46));Practice(()=>client.TryLearnCombatPractice(46));
 Check(Skill().FuhuLearning is {SkillId:46,SkillLevel:1},"actual learned46 durable source");
 observerCharacter=Create(witness,"旁观乙",true);Check(!witness.CanUseRemoteCombatFuhuPreview&&!witness.CanUseCombatFuhuTiming,"remote capability remains inactive before map8");
 Portal(client);Portal(witness);Check(witness.CanUseRemoteCombatFuhuPreview&&!witness.CanUseCombatFuhuTiming,"observer map8 remote capability without own timing");Walk(witness,35.5f,53.5f);Practice(client.TryRequestCombatPracticeState);
 var casterGuid=ObjGuid.Create(character,11);Until(()=>witness.RemotePlayerScope?.Registry.FindController(casterGuid) is not null&&witness.OrdinaryScope?.Registry.FindController(ObjGuid.Create(28732,10)) is not null,"observer actual known caster/target82");
 var remoteCaster=witness.RemotePlayerScope!.Registry.FindController(casterGuid)!;var casterCreation=remoteCaster.CreationIdentity;
 Check(host.Store.State.Gameplay.Actors[observerCharacter].Level==1&&host.Store.State.MobileMetricRecords[observerCharacter].PracticeSkill is null,"observer remains L1 with no learned35 owner");
 Walk(client,35.7f,53.6f);Fence(witness);
 var target=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28732,10))!;
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target,46),"actual46 ready");
 int publicStart=witness.ObservedOpcodes.Count,remoteStart=witness.RemoteCombatEvents.Count,ownerStart=client.CombatPracticeEvents.Count;
 var ownHero=witness.HeroGuid;long? ownHp=witness.Presentation.CurrentHp;string privateBefore=JsonSerializer.Serialize(witness.CombatPractice);
 host.BeforeOutboundWriteForTest=async(op,ct)=>{if(op==197&&Interlocked.CompareExchange(ref intercepted,1,0)==0){blocked.TrySetResult();await release.Task.WaitAsync(ct);}};
 Check(client.TryCastCombatPractice(target,46),"owner actual187");
 Until(()=>witness.RemoteCombatEvents.Skip(remoteStart).Any(e=>e.Kind==MobileRemoteCombatEventKind.Chant),"observer actual193 without188",true);
 var start=witness.RemoteCombatEvents.Skip(remoteStart).Single(e=>e.Kind==MobileRemoteCombatEventKind.Chant);long accepted=Skill().Casts[^1].AcceptedMs;
 Check(start.DisplaySkillId==11046&&start.CastInstance!=0&&start.CastSerial!=0&&start.Caster.Guid==casterGuid&&ReferenceEquals(start.CasterCreation,casterCreation),"remote193 binds actual known caster creation and cast identity");
 Check(Skill().Casts[^1].Mana is {Cost:8},"existing46 actual MP8 debit receipt");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+632));host.PollMobileBootstrapOnce();client.Pump();witness.Pump();
 Check(Skill().Casts[^1].Impacts.Count==0&&witness.RemoteCombatEvents.Skip(remoteStart).All(e=>e.Kind==MobileRemoteCombatEventKind.Chant),"632 has only193 and no early settlement");
 clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(accepted+633));Until(()=>blocked.Task.IsCompleted&&Skill().Casts[^1].Status!="pending"&&witness.RemoteCombatEvents.Skip(remoteStart).Count(e=>e.Kind==MobileRemoteCombatEventKind.Hurt)==1,"633 actual194195176 with terminal197 blocked",true);
 Check(witness.RemoteCombatEvents.Skip(remoteStart).Select(e=>e.Kind).SequenceEqual(new[]{MobileRemoteCombatEventKind.Chant,MobileRemoteCombatEventKind.Channel,MobileRemoteCombatEventKind.Cast,MobileRemoteCombatEventKind.Hurt}),"actual633 public194195 precede single176");
 var resolved=Skill().Casts[^1];var observed=witness.RemoteCombatEvents.Skip(remoteStart).Where(e=>e.Kind==MobileRemoteCombatEventKind.Hurt).ToArray();
 Check(observed.Length==1&&observed.Length==resolved.Impacts.Count&&observed.Select(e=>(e.Damage,e.FinalHp)).SequenceEqual(resolved.Impacts.Select(e=>((long)e.Damage,(long)e.HpAfter))),"each remote176 equals actual durable damage/HP, no guessed timing");
 Check(!witness.RemoteCombatEvents.Skip(remoteStart).Any(e=>e.Kind==MobileRemoteCombatEventKind.Stop)&&witness.RemoteCombatContextCount==1,"no guessed completion while real197 is blocked");
 var next=client.OrdinaryScope.Registry.FindController(ObjGuid.Create(28733,10))!;
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(next,46),"next actual46 ready",true);
 int ownerNext=client.CombatPracticeEvents.Count;
 Check(client.TryCastCombatPractice(next,46),"next root accepted while observer old197 is queued");
 Until(()=>client.CombatPracticeEvents.Skip(ownerNext).Any(e=>e.Kind==MobileCombatPracticeEventKind.Chant),"new owner193",true);
 Check(witness.RemoteCombatEvents.Skip(remoteStart).Count(e=>e.Kind==MobileRemoteCombatEventKind.Chant)==1,"new observer193 cannot overtake blocked old197");
 release.TrySetResult();
 Until(()=>witness.RemoteCombatEvents.Skip(remoteStart).Count(e=>e.Kind==MobileRemoteCombatEventKind.Chant)==2,"ordered old197 then new193",true);
 var sequence=witness.RemoteCombatEvents.Skip(remoteStart).ToArray();int stopIndex=Array.FindIndex(sequence,e=>e.Kind==MobileRemoteCombatEventKind.Stop);
 Check(stopIndex>=0&&!sequence[stopIndex].IsCanceled&&sequence[stopIndex+1].Kind==MobileRemoteCombatEventKind.Chant&&sequence[stopIndex].CastInstance==start.CastInstance&&sequence[stopIndex+1].CastInstance!=start.CastInstance,"old197 exact root closes before next193");
 var nextRoot=Skill().Casts[^1];clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(nextRoot.AcceptedMs+100));
 Check(client.RequestRepeatedPath(new(35.8f,0,53.6f)),"actual47 cancels during193 before633");
 Until(()=>Skill().Casts[^1].Status=="cancelled"&&witness.RemoteCombatEvents.Any(e=>e.Kind==MobileRemoteCombatEventKind.Stop&&e.IsCanceled),"actual cancelled root197true",true);
 Check(Skill().Casts[^1].Impacts.Count==0&&witness.RemoteCombatContextCount==0,"zero-hit cancellation ends by197, no synthetic176");
 Check(!witness.ObservedOpcodes.Skip(publicStart).Any(op=>op is 188 or OrdinaryCombatOp.Changed),"observer received neither owner188 nor private2435");
 Check(witness.HeroGuid==ownHero&&witness.Presentation.CurrentHp==ownHp&&JsonSerializer.Serialize(witness.CombatPractice)==privateBefore&&host.Store.State.MobileMetricRecords[observerCharacter].PracticeSkill is null,"observer Hero/private practice state unchanged");
 Check(!client.RemoteCombatEvents.Any()&&!client.ObservedOpcodes.Contains((ushort)197)&&client.CombatPracticeEvents.Skip(ownerStart).Count(e=>e.Kind==MobileCombatPracticeEventKind.Chant)==2,"non-remote owner retains188-gated path and receives no197 or remote duplicates");
 Fence(client);Until(()=>{client.AdvanceRepeated(.056);return !client.RepeatedPath!.Motion.Moving;},"cancel route ends");
 // Reconnect only the observer without the new child capability. The existing
 // remote35 capability remains accepted, so an accidental11046 would be observable.
 witness.Disconnect();witness.Dispose();witness=Client(false,false);
 Until(()=>client.RemotePlayerScope!.Registry.FindController(ObjGuid.Create(observerCharacter,11)) is null,"observer disconnect83");
 Check(witness.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"old-cap observer actual reconnect");
 var oldAuth=Call<AuthResult>(witness,Op.AuthResume,new ResumeRequest{Token=observerToken});
 Check(oldAuth.Success&&oldAuth.RemoteCombatPreviewAccepted&&!oldAuth.RemoteCombatFuhuPreviewAccepted&&!oldAuth.CombatFuhuAccepted,"old35 observer retains parent but no46 capability");
 Check(Call<ActionResult>(witness,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=observerCharacter}).Success,"old-cap observer selection");Enter(witness);
 Until(()=>witness.RemotePlayerScope?.Registry.FindController(casterGuid) is not null,"old-cap known source82");
 Check(witness.CanUseRemoteCombatPreview&&!witness.CanUseRemoteCombatFuhuPreview,"old35 remote consumer active without46");
 Walk(client,35.7f,53.6f);Practice(client.TryRequestCombatPracticeState);
 var legacyTarget=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(28734,10))!;
 ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(legacyTarget,46),"owner46 ready for old observer");
 int oldObserved=witness.ObservedOpcodes.Count;
 Check(client.TryCastCombatPractice(legacyTarget,46),"real46 against old observer");
 Until(()=>Skill().Casts[^1].Target.TargetUid==28734&&Skill().Casts[^1].Status!="pending","old-cap actual46 completed");Fence(witness);
 Check(Skill().Casts[^1].Impacts.Count>0,"old observer does not disable owner source damage");
 Check(!witness.ObservedOpcodes.Skip(oldObserved).Any(op=>op is 193 or 194 or 195 or 176 or 197)&&!witness.RemoteCombatEvents.Any(),"old35-only observer receives no46 public events");
 Console.WriteLine($"SOURCE_RESULT first={resolved.Status} impacts={resolved.Impacts.Count} damage={string.Join(',',resolved.Impacts.Select(i=>i.Damage))}; second=cancelled_during_chant; original46 audience remains NEW exact-known");
 Console.WriteLine($"FINALPASS {checks} actual dual-client remote46 public sequence checks; no visual rendering");
}
finally{release.TrySetResult();client.Disconnect();witness.Disconnect();witness.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
