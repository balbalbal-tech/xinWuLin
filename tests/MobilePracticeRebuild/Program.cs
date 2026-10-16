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
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true)),clock);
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
 WalkTo(34.0999984741f,52.2999992371f,1);
 int casts=0;while(!host.CaptureOrdinaryCreature(8,28732).IsDead&&Skill().Gas>0)
 {
  Check(casts++<10,"finite actual Gas budget");ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target),"actual cast ready");int beforeCount=Skill().Casts.Count;long beforeHp=host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp;int beforeEvents=client.CombatPracticeEvents.Count;
  var storedMetric=host.Store.State.MobileMetricRecords[character];Console.WriteLine($"CAST_DIAGNOSTIC motion={client.RepeatedPath!.Motion.Position} facing={client.RepeatedPath.Motion.Direction} target={target.Snapshot().Body.Locatable.Position} storedPoint={MobileMetricStorePolicy.Point(storedMetric)} storedFacing={MobileMetricStorePolicy.Facing(storedMetric)}");
  Check(client.TryCastCombatPractice(target),"actual187 submitted");Until(()=>Skill().Casts.Count==beforeCount+1&&Skill().Casts[^1].Status!="pending","actual source resolution");var receipt=Skill().Casts[^1];Check(receipt.Impacts.Count>0&&receipt.GasAfter==receipt.GasBefore-1,"actual source impact receipt and Gas debit");
  Until(()=>client.CombatPracticeEvents.Skip(beforeEvents).Count(e=>e.Kind==MobileCombatPracticeEventKind.Hurt)>=receipt.Impacts.Count,"actual hurt wire");Check(ReferenceEquals(identity,target.CreationIdentity)&&scope.Current(target),"same actual target creation");
  var last=receipt.Impacts[^1];Check(last.HpAfter==beforeHp-receipt.Impacts.Sum(i=>i.Damage),"actual source receipt HP reduction");
  if(last.HpAfter==0){Until(()=>host.CaptureOrdinaryCreature(8,28732).IsDead&&target.Snapshot().Body.Unit.IsDead,"actual source death171");Check(host.CaptureOrdinaryCreature(8,28732).ResourceState.Hp==1,"source command8 HP1 while dead");break;}
  Until(()=>target.Snapshot().Body.Values64[3]==last.HpAfter,"natural sampled85 HP");
 }
 bool dead=host.CaptureOrdinaryCreature(8,28732).IsDead;
 if(dead)
 {
  Check(client.ObservedOpcodes.Count(x=>x==171)==1&&!client.CanCastCombatPractice(target),"one death171 and corpse rejects cast");
  // Real accepted Core frames pass both action5 duration and the known action6
  // terminal. The corpse remains isolated while this actual peer stays live.
  long pongs=client.NativeClock.PongCount;for(int i=0;i<100;i++){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();}Fence();
  Check(client.Connection.Connected&&client.NativeClock.PongCount>pongs&&target.Snapshot().Body.Unit.IsDead,"corpse long residency preserves actual Core and socket");
  Practice(client.TryRequestCombatPracticeState,"dead target generation state");var oldLesson=client.CombatPractice.Lesson!;long oldGeneration=oldLesson.TargetCreationGeneration??throw new Exception("actual target generation missing");
  int opcodeStart=client.ObservedOpcodes.Count;int removed=client.ObservedOpcodes.Count(x=>x==83),createdCount=client.ObservedOpcodes.Count(x=>x==82);int gasBeforeRebuild=Skill().Gas;
  Check(client.CanRebuildCombatPractice(target),"actual dead creation rebuild admitted");Practice(()=>client.TryRebuildCombatPractice(target),"actual2437 rebuild");
  Until(()=>!scope.Current(target)&&scope.Registry.FindController(guid) is {} fresh&&!ReferenceEquals(fresh.CreationIdentity,identity),"actual83 then new82");
  var replacement=scope.Registry.FindController(guid)!;var replacementIdentity=replacement.CreationIdentity;var replacementBody=replacement.Snapshot().Body;
  Check(client.ObservedOpcodes.Count(x=>x==83)==removed+1&&client.ObservedOpcodes.Count(x=>x==82)==createdCount+1,"one actual remove and one natural discovery");
  var replacementOpcodes=client.ObservedOpcodes.Skip(opcodeStart).ToArray();Check(Array.IndexOf(replacementOpcodes,(ushort)83)<Array.IndexOf(replacementOpcodes,(ushort)82),"wire83 precedes new82");
  Check(!scope.Current(target)&&!client.CanCastCombatPractice(target)&&!client.CanRebuildCombatPractice(target),"old creation cannot cast or rebuild");
  Check(scope.Current(replacement)&&!replacementBody.Unit.IsDead&&replacementBody.Values64[3]==144&&replacementBody.Values64[4]==144,"fresh root live HP144");
  Check(Skill().Gas==gasBeforeRebuild,"rebuild does not refill Gas");
  Practice(client.TryRequestCombatPracticeState,"new target generation state");var newLesson=client.CombatPractice.Lesson!;
  Check(newLesson.TargetCreationGeneration is {} newGeneration&&newGeneration!=oldGeneration,"server generation changes with actual creation");
  string staleId="stale-rebuild-"+Guid.NewGuid().ToString("N");
  client.Connection.SendAsync(OrdinaryCombatOp.Rebuild,new OrdinaryCombatRebuildRequest{RequestId=staleId,Generation=newLesson.Generation,MovementSession=newLesson.MovementSession,TargetCreationGeneration=oldGeneration}).GetAwaiter().GetResult();
  OrdinaryCombatReply? staleReply=null;long staleDeadline=Environment.TickCount64+15000;
  while(staleReply is null)
  {
   clock.Advance(56);host.PollMobileBootstrapOnce();
   foreach(var packet in client.Connection.Incoming.ToArray())if(packet.Opcode==OrdinaryCombatOp.Reply){var reply=packet.Json<OrdinaryCombatReply>();if(reply.RequestId==staleId)staleReply=reply;}
   if(Environment.TickCount64>staleDeadline)throw new TimeoutException("actual stale generation reply");Thread.Sleep(1);
  }
  client.Pump();Fence();
  Check(!staleReply.Accepted&&staleReply.Code=="mobile_practice_rebuild_receipt_stale"&&scope.Current(replacement)&&ReferenceEquals(replacementIdentity,replacement.CreationIdentity),"old server generation rejects without touching fresh owner");
  Check(!client.CanRebuildCombatPractice(replacement),"alive replacement not rebuildable");
  if(Skill().Gas>0)
  {
   ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(replacement),"new target cast ready");int count=Skill().Casts.Count;
   Check(client.TryCastCombatPractice(replacement),"actual187 against fresh creation");Until(()=>Skill().Casts.Count==count+1&&Skill().Casts[^1].Status!="pending","new creation source outcome");
   var newCast=Skill().Casts[^1];Check(newCast.Impacts.Count>0&&newCast.Target.CreationGeneration==newLesson.TargetCreationGeneration&&newCast.Target.CreationGeneration!=oldGeneration,"actual outcome binds only new generation");
   Check(newCast.Impacts[^1].HpAfter==144-newCast.Impacts.Sum(i=>i.Damage),"fresh target source damage equation");
   if(newCast.Impacts.All(i=>i.Damage==0))Console.WriteLine("BOUNDARY rebuilt-target cast naturally missed; no forced damage");
  }
  else Console.WriteLine("BOUNDARY first target exhausted real Gas; no extra cast or refill");
 }

 else {Check(Skill().Gas==0,"actual random misses exhausted finite Gas");Console.WriteLine("BOUNDARY natural RNG did not exercise death; no health or seed override");}
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave");Until(()=>!scope.Registry.Active,"actual scope retirement");Check(!scope.Current(target),"old creation retired");
 Console.WriteLine($"FINALPASS {checks} actual rebuild checks; naturalDeath={dead}");
}
finally{client.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
