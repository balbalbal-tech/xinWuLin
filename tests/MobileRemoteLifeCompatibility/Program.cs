using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
int totalChecks=0;
void Scenario(bool serverRemoteLife,bool remoteLife)
{
if(args.Length!=6)throw new ArgumentException("source maps fresh-output growth-root experience-root starter-root");
string root=Path.GetFullPath(args[0]),output=Path.Combine(Path.GetFullPath(args[2]),serverRemoteLife?(remoteLife?"server-on-new-observer":"server-on-old-observer"):"server-off-old-observer");
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
int checks=0;long ms=0;uint character=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;totalChecks++;Console.WriteLine("PASS "+label);}
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
using var primary=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatRetaliation:true,enableCombatDensity:true,enableCombatField:true,enableCombatRevive:true);
using var witness=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,
 enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>ms,enableManualLevelUp:true,enableStarter261:true,enableCombatPractice:true,enableCombatRetaliation:true,enableCombatRevive:true,enableCombatRemoteLife:remoteLife);
MobileBootstrapClient client=primary;
string username="death"+Guid.NewGuid().ToString("N")[..12],password=Guid.NewGuid().ToString("N");
BusinessServerOptions Options()=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:east,OrdinaryGrowthRoot:args[3],OrdinaryGrowthExperienceRoot:args[4],StarterStoryRoot:args[5],
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,
 EnableBoundedPortalLifetimeTransfer:true,EnableManualLevelUp:true,EnableStarter261:true,EnableCombatPractice:true,EnableCombatRetaliation:true,EnableCombatDensity:true,EnableCombatField:true,EnableCombatRevive:true,EnableCombatRemoteLife:serverRemoteLife));
var host=new BusinessServer(Options(),clock);
void Until(Func<bool> done,string label){long end=Environment.TickCount64+15000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();primary.Pump();witness.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":announcement="+client.SystemAnnouncements.LastOrDefault()+":combat="+client.CombatPractice.Error);Thread.Sleep(1);}}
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
 host.StartAsync().GetAwaiter().GetResult();using var proxy=new AttributeCaptureProxy(host.Port);Check(client.ConnectAsync("127.0.0.1",proxy.Port).GetAwaiter().GetResult(),"actual local TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username=username,Password=password}).Success,"actual auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="练习甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role");character=created.CharacterId;
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character}).Success,"actual selection");Enter();WalkTo(74.4160003662f,79.4822998047f);
 Story(client.TryRequestStarter261State,StarterStoryOp.StateRequest);Story(client.TryOpenStarter261,StarterStoryOp.Open);Story(client.TryAcceptStarter261,StarterStoryOp.Accept);Story(client.TryFinishStarter261,StarterStoryOp.Finish);Story(client.TryCloseStarter261,StarterStoryOp.Close);
 Check(host.Store.State.AdventurePlayers[character].Experience==10,"earned original261 EXP10");Check(client.TryRequestManualLevelUp(),"actual622");Until(()=>client.Presentation.CurrentLevel==2,"level2");
 var growth=host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single();var timerDue=DateTimeOffset.FromUnixTimeMilliseconds(growth.Timer.DueUnixMs);if(clock.GetUtcNow()<timerDue)clock.SetUtc(timerDue);Until(()=>host.Store.State.AdventurePlayers[character].OrdinaryGrowth!.Receipts.Single().Timer.Completed,"original growth timer");
 Practice(client.TryRequestCombatPracticeState,"practice state");Practice(client.TryOpenCombatPractice,"practice open");Practice(client.TryLearnCombatPractice,"practice learn");Check(Skill().Learning.ActualLevel==2&&Skill().Learning.SkillId==35&&Skill().Learning.SkillLevel==1&&Skill().Gas==10,"actual level2 GS35L1 practice owner Gas10");
 var portal=MobileWalkPortal.ForMap(25);WalkTo((float)portal.X,(float)portal.Z,3);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual portal final47");Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"real portal transition");Enter();Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual west map");

 void Travel(uint destination)
 {
  var p=MobileWalkPortal.ForMap(client.Presentation.Map!.InstanceGuid.MapId);
  WalkTo((float)p.X,(float)p.Z,3);
  Check(client.RequestRepeatedPath(new((float)p.X,0,(float)p.Z)),"real portal47");
  Until(()=>{client.AdvanceRepeated(.056);return client.Phase==MobileBootstrapPhase.Loading;},"actual portal transition");Enter();
  Check(client.Presentation.Map!.InstanceGuid.MapId==destination,"actual destination");
 }
 void Supply()
 {
  Travel(25);WalkTo(74.4160003662f,79.4822998047f);
  Practice(client.TryRequestCombatPracticeState,"actual supply state");Practice(client.TryOpenCombatPractice,"actual teacher contact");
  Practice(client.TrySupplyCombatPractice,"actual2436 Gas supply");Check(Skill().Gas==10,"actual persisted refill10");Travel(8);
 }

 client=witness;using var observerProxy=new AttributeCaptureProxy(host.Port);
 Check(client.ConnectAsync("127.0.0.1",observerProxy.Port).GetAwaiter().GetResult(),"real observer TCP");
 var observerAuth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="observer"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")});
 Check(observerAuth.Success&&observerAuth.CombatRemoteLifeAccepted==(serverRemoteLife&&remoteLife),"real observer auth and exact life negotiation");
 var observed=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="观察乙",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(observed.Accepted&&observed.Saved,"real observer role");Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=observed.CharacterId}).Success,"observer select");Enter();Travel(8);
 client=primary;
 Until(()=>witness.RemotePlayerScope?.Registry.FindController(primary.HeroGuid)is not null,"observer actual known player82");
 var observerScope=witness.RemotePlayerScope!;var originalRemote=observerScope.Registry.FindController(primary.HeroGuid)!;
 bool IsSubject(Jianxia2.Shared.Packet p)=>new PacketReader(p.Payload).Guid()==primary.HeroGuid;
 var initialWireCount=observerProxy.Attributes.Count;
 var defs=MobileOrdinaryDefinitions.ForMap(8,true,true,true,true,true).Where(x=>MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,x.SpawnId,true,true)).ToArray();
 Check(defs.Length==29,"exact field29 definitions");
 var used=new HashSet<uint>();
 Jianxia2.Client.Networking.OrdinaryObjects.New_OrdinaryObject? lastTarget=null;
 while(!MobilePlayerDeathPolicy.IsDead(host.Store.State.MobileMetricRecords[character])&&Skill().Casts.Count<32)
 {
  if(Skill().Gas==0)Supply();
  Practice(client.TryRequestCombatPracticeState,"live combat snapshot");
  var pos=client.RepeatedPath!.Motion.Position;
  var available=defs.Where(x=>!used.Contains(x.SpawnId)&&!host.CaptureOrdinaryCreature(8,x.SpawnId).IsDead)
   .OrderBy(x=>Math.Pow(x.X-pos.X,2)+Math.Pow(x.Z-pos.Z,2)).ToArray();
  if(available.Length==0){used.Clear();available=defs.Where(x=>!host.CaptureOrdinaryCreature(8,x.SpawnId).IsDead).ToArray();}
  Check(available.Length>0,"actual live target available without changing HP");var d=available[0];used.Add(d.SpawnId);
  WalkTo(d.X,d.Z,1);
  var guid=ObjGuid.Create(d.SpawnId,10);Until(()=>client.OrdinaryScope!.Registry.FindController(guid)is not null,"known real target82");
  var target=client.OrdinaryScope!.Registry.FindController(guid)!;lastTarget=target;
  ms+=5001;clock.Advance(2100);Until(()=>client.CanCastCombatPractice(target),"actual cast admission");
  Until(()=>witness.RemotePlayerScope?.Registry.FindController(primary.HeroGuid)is not null,"observer current exact player before root");
  observerScope=witness.RemotePlayerScope!;originalRemote=observerScope.Registry.FindController(primary.HeroGuid)!;initialWireCount=observerProxy.Attributes.Count;
  int count=Skill().Casts.Count;Check(client.TryCastCombatPractice(target),"real187");
  Until(()=>Skill().Casts.Count==count+1,"persisted root");
  Until(()=>MobilePlayerDeathPolicy.IsDead(host.Store.State.MobileMetricRecords[character])||Skill().Casts[^1].Status!="pending","real phase completion or player death");
  for(int i=0;i<3;i++){clock.Advance(56);host.PollMobileBootstrapOnce();primary.Pump();}
  Console.WriteLine($"NATURAL root={Skill().Casts.Count} gas={Skill().Gas} hp={host.Store.State.AdventurePlayers[character].Hp} retaliation={host.Store.State.MobileMetricRecords[character].Retaliations?.Count??0}");
 }
 Check(MobilePlayerDeathPolicy.IsDead(host.Store.State.MobileMetricRecords[character]),"natural source damage reaches death within32 real roots");
 Until(()=>client.HeroLife.State==MobileHeroLifeState.Dead&&client.Presentation.CurrentHp==0,"actual171 and85 HP0");
 var dead=host.Store.State.MobileMetricRecords[character];var death=dead.PlayerDeath!.Deaths.Single();
 Check(dead.Resources.Hp==0&&host.Store.State.AdventurePlayers[character].Hp==0,"durable dead mirror0");
 Check(Skill().Casts.All(x=>x.Status!="pending"),"death cancels pending source phase in same proposal");
 Check(!client.RequestRepeatedPath(new(35,0,52)),"dead movement blocked");
 Check(lastTarget is not null&&!client.TryCastCombatPractice(lastTarget),"dead cast blocked");
 var equipment=client.EquipmentState!;Check(!client.RequestEquipment(equipment,equipment.Items[0]),"dead equipment blocked");
 Check(proxy.Attributes.Any(x=>x.Opcode==171&&new PacketReader(x.Payload).Guid()==client.HeroGuid),"actual self171 transported");
 Console.WriteLine($"DEATH_RUNTIME moving={client.RepeatedPath?.Motion.Moving} position={client.RepeatedPath?.Motion.Position}");
 Check(client.RepeatedPath is null||!client.RepeatedPath.Motion.Moving,"death retires local active movement");

 Until(()=>witness.RemotePlayerScope?.Registry.FindController(primary.HeroGuid)is {} e&&
  witness.RemotePlayerScope.Project(e) is {Dead:true,Health64:0},"observer actual dead HP0 projection");
 var deadRemote=witness.RemotePlayerScope!.Registry.FindController(primary.HeroGuid)!;
 var deadPackets=observerProxy.Attributes.ToArray().Skip(initialWireCount).Where(IsSubject).ToArray();
 if(remoteLife)
 {
  Check(ReferenceEquals(deadRemote.CreationIdentity,originalRemote.CreationIdentity)&&observerScope.Current(originalRemote),"new observer preserves exact creation on death");
  int at=Array.FindIndex(deadPackets,p=>p.Opcode==171);
  Check(at>=0&&deadPackets.Take(at).Any(p=>p.Opcode==85),"actual remote85 before171");
 }
 else
 {
  Check(!observerScope.Current(originalRemote)&&!ReferenceEquals(deadRemote.CreationIdentity,originalRemote.CreationIdentity),"old observer retires old wrapper on death");
  int remove=Array.FindIndex(deadPackets,p=>p.Opcode==83),create=Array.FindIndex(deadPackets,p=>p.Opcode==82);
  Check(remove>=0&&create>remove,"old observer actual83 before dead82");
  Check(!deadPackets.Any(p=>p.Opcode is 171 or 172),"old observer no unknown remote life notify");
 }
 int reviveWireCount=observerProxy.Attributes.Count;var before=host.Store.State.MobileMetricRecords[character];
 Check(client.TryRequestDefaultRevive(),"actual159 Default2");
 Until(()=>client.HeroLife.State==MobileHeroLifeState.Alive&&client.Presentation.CurrentHp==50,"actual owner50 alive");
 Until(()=>witness.RemotePlayerScope?.Registry.FindController(primary.HeroGuid)is {} e&&
  witness.RemotePlayerScope.Project(e) is {Dead:false,Health64:50},"observer actual revive HP50");
 var aliveRemote=witness.RemotePlayerScope!.Registry.FindController(primary.HeroGuid)!;
 var revivePackets=observerProxy.Attributes.ToArray().Skip(reviveWireCount).Where(IsSubject).ToArray();
 if(remoteLife)
 {
  Check(ReferenceEquals(aliveRemote.CreationIdentity,originalRemote.CreationIdentity),"new observer preserves exact creation on revive");
  int at=Array.FindIndex(revivePackets,p=>p.Opcode==172);
  Check(at>=0&&revivePackets.Take(at).Any(p=>p.Opcode==85),"actual remote85 before172");
 }
 else
 {
  Check(!observerScope.Current(deadRemote)&&!ReferenceEquals(aliveRemote.CreationIdentity,deadRemote.CreationIdentity),"old observer retires dead wrapper on revive");
  int remove=Array.FindIndex(revivePackets,p=>p.Opcode==83),create=Array.FindIndex(revivePackets,p=>p.Opcode==82);
  Check(remove>=0&&create>remove,"old observer actual83 before alive82");
  Check(!revivePackets.Any(p=>p.Opcode is 171 or 172),"old observer still no remote life notify");
 }
 Check(witness.Connection.Connected&&witness.Phase==MobileBootstrapPhase.InMap,"observer remains connected");
 Check(host.Store.State.AdventurePlayers[observed.CharacterId].Hp==100,"observer own actual HP remains100");
 var after=host.Store.State.MobileMetricRecords[character];
 Check(after.PlayerDeath!.Revives.Count==1&&after.Resources.Hp==50&&after.Resources.Mp==before.Resources.Mp&&after.Resources.Third==before.Resources.Third,"actual revive ledger and resources");
 Console.WriteLine($"SCENARIOPASS serverRemoteLife={serverRemoteLife} remoteLife={remoteLife} checks={checks}");

}
finally{primary.Disconnect();witness.Disconnect();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}

}
Scenario(false,false);Scenario(true,false);Scenario(true,true);Console.WriteLine($"FINALPASS {totalChecks} remote life compatibility checks across three actual scenarios");
