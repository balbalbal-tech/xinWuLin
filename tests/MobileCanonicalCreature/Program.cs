using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

// Actual Host+TCP+production facade/registry; Godot renderer is a separate run.
bool pureOnly=args.Length==4&&args[3]=="--pure-only";
if(args.Length!=3&&!pureOnly)throw new ArgumentException("root maps fresh-output [--pure-only]");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh-output required");Directory.CreateDirectory(output);
long checks=0;var groups=new List<string>();var observations=new List<object>();
void Check(bool value,string label){Interlocked.Increment(ref checks);if(!value)throw new Exception("ASSERT:"+label);}
void Reject<T>(Action action,string label)where T:Exception{bool caught=false;try{action();}catch(T){caught=true;}Check(caught,label);}
object? Field(object owner,string name)=>owner.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(owner);
bool HostStopped(BusinessServer host)=>((CancellationTokenSource)Field(host,"_stop")!).IsCancellationRequested;
var guid=ObjGuid.Create(24849,10);var instance=InstGuid.Create(1,25,1);var hero=ObjGuid.Create(100,11);
string templatePath=Path.Combine(root,"server-business/Online/Adventure/Resources",New_CanonicalCreatureState.TemplateFile);
var template=New_CanonicalCreatureState.ReadTemplate(templatePath);
var pureClock=new TestClock();object region=new();var pure=new New_CanonicalCreatureState(template,instance,region,pureClock,1447,2800,0);
CreatureCreateBody Build(New_CanonicalCreatureState state,object owner)
{Check(state.TryBuildCreate(owner,instance,out var body,out _),"complete canonical state builds");return body!;}
var first=pure.Capture();var initial=Build(pure,region);
Check(first.Configuration.SourceSpawnLevel==0&&first.Configuration.SourceTemplateLevel==80&&initial.Values32[4]==80,"NEW instance template80 does not erase distinct spawn0");
int[] expected32=[0,0,0,0,80,1,0,0,0,0,0,0,0,0,0,0,0,0,-1,0,0,0,0,0,3035];
long[] expected64=[0,0,0,100,100,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0];
Check(initial.Values32.SequenceEqual(expected32)&&initial.Values64.SequenceEqual(expected64),"all49 explicit initial values match stored policy");
Check(initial.Locatable.SpawnElapsedMilliseconds==0&&initial.Locatable.LifeTimeMilliseconds==-1&&initial.Locatable.MasterGuid==default&&initial.Locatable.AttachGuid==default,"fresh actual age infinite lifetime and null relationships");
Check(initial.Locatable.Direction==new Vector3f(-1,0,0)&&initial.Creature.NameOverride==template.Name&&initial.Unit.CharPrototypeId==1116,"canonical named config and NEW fixed heading");
Check(!initial.Unit.Move.IsMoving&&!initial.Unit.Move.IsTurning&&!initial.Unit.IsInCombat&&initial.Unit.Buffs.Count==0&&initial.Unit.CooldownGroups.Groups.All(g=>g.Cooldowns.Count==0),"stored stationary noncombat unsupported feature contract");
var round=(CreatureCreateBody)MobileWorldCodec.DecodeCreateObject(MobileWorldCodec.EncodeCreateObject(new(guid,initial),hero),hero).Body;
Check(round.Values32.SequenceEqual(expected32)&&round.Values64.SequenceEqual(expected64)&&round.Locatable.LifeTimeMilliseconds==-1,"complete official82 wire roundtrip");
initial.Values64[3]=9;initial.Values32[4]=9;
Check(Build(pure,region).Values64[3]==100&&pure.Capture().Configuration.SourceTemplateLevel==80,"outgoing arrays never mutate canonical state");
Reject<InvalidDataException>(()=>new New_OrdinaryRenderScope(hero,instance,1).Receive(MobileWorldCodec.EncodeCreateObject(new(guid,round),hero)),"old preview lifetime0 admission stays unchanged");
Reject<InvalidDataException>(()=>MobileBootstrapPresentation.ProjectNpc(new(hero,instance,default,new(0,0,1)),new(guid,round)),"old bootstrap rejects new nonzero tuple");
pure.SetHealth(first.CreationIdentity,first.Revision,0,120);var changed=pure.Capture();var dead=Build(pure,region);
Check(changed.Revision==2&&changed.ResourceState.Hp==0&&changed.ResourceState.MaxHp==120&&dead.Unit.IsDead&&dead.Values64[3]==0&&dead.Values64[4]==120,"atomic HP0 and dead snapshot");
Check(first.ResourceState.Hp==100&&!first.IsDead,"prior immutable observation remains prior state");
Reject<InvalidOperationException>(()=>pure.SetHealth(new object(),2,1,120),"wrong creation rejected");
Reject<InvalidOperationException>(()=>pure.SetHealth(first.CreationIdentity,1,1,120),"stale revision rejected");
foreach(var pair in new(long hp,long max)[]{(-1,120),(121,120),(0,0),(1,1_000_001),(long.MinValue,100),(1,long.MaxValue)})
 Reject<ArgumentOutOfRangeException>(()=>pure.SetHealth(first.CreationIdentity,2,pair.hp,pair.max),"invalid HP transaction has no prefix");
Check(pure.Capture()==changed,"all rejected mutations preserve complete snapshot");
pureClock.Advance(1000);Check(Build(pure,region).Locatable.SpawnElapsedMilliseconds==1000,"age from one real creation timestamp");
pureClock.Advance(-500);Check(!pure.TryBuildCreate(region,instance,out _,out var reversed)&&reversed=="ordinary_creature_clock_reversed","1000 to500 reversal rejected before emit");
Check(pure.Capture()==changed,"time observation guard does not mutate gameplay revision");
pureClock.Advance(1000);Check(Build(pure,region).Locatable.SpawnElapsedMilliseconds==1500,"clock1500 recovers past successful watermark");
Check(Build(pure,region).Locatable.SpawnElapsedMilliseconds==1500,"same timestamp multiple observers permitted");
Check(!pure.TryBuildCreate(new object(),instance,out _,out _)&&!pure.TryBuildCreate(region,InstGuid.Create(2,25,1),out _,out _),"exact region and instance reject");
var fractionClock=new TestClock();var fractionState=new New_CanonicalCreatureState(template,instance,region,fractionClock,1447,2800,0);
fractionClock.AdvanceTicks(5000);Check(Build(fractionState,region).Locatable.SpawnElapsedMilliseconds==0,"fractional age truncates in bounded uint wire domain");
fractionClock.AdvanceTicks(-1);Check(!fractionState.TryBuildCreate(region,instance,out _,out _),"submillisecond reversal is not hidden by equal uint age");
var ageClock=new TestClock();var ageState=new New_CanonicalCreatureState(template,instance,region,ageClock,1447,2800,0);
ageClock.Advance(uint.MaxValue);Check(Build(ageState,region).Locatable.SpawnElapsedMilliseconds==uint.MaxValue,"exact uint max is representable");
ageClock.Advance(1);Check(!ageState.TryBuildCreate(region,instance,out _,out var over)&&over=="ordinary_creature_age_outside_wire_domain","age overflow never wraps or clamps");
var negativeClock=new TestClock();var negativeState=new New_CanonicalCreatureState(template,instance,region,negativeClock,1447,2800,0);negativeClock.Advance(-1);
Check(!negativeState.TryBuildCreate(region,instance,out _,out _),"negative creation age rejected");
pure.Retire();pure.Retire();Check(!pure.Live&&!pure.TryBuildCreate(region,instance,out _,out _),"retirement idempotent and rejects serialization");
Reject<InvalidOperationException>(()=>pure.SetHealth(first.CreationIdentity,pure.Capture().Revision,10,100),"retired health transaction rejected");
string tampered=Path.Combine(output,"tampered-template.json");File.WriteAllText(tampered,File.ReadAllText(templatePath)+" ");
Reject<InvalidDataException>(()=>New_CanonicalCreatureState.ReadTemplate(tampered),"config exact byte provenance rejects tamper");
groups.Add("stored49 fields and guarded runtime state");
if(pureOnly){Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,groups=groups.Count,scope="pure canonical state only"}));return;}

string nav=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
BusinessServerOptions Options(string name)
{
 string save=Path.Combine(output,name);MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotCanonicalCreatureAdmission);
 return new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:nav,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotCanonicalCreatureAdmission));
}
string marker=Path.Combine(output,"profile-marker");MobileBootstrapLaunch.PrepareSaveDirectory(marker,MobileBootstrapAudience.GodotCanonicalCreatureAdmission);
MobileBootstrapLaunch.PrepareSaveDirectory(marker,MobileBootstrapAudience.GodotCanonicalCreatureAdmission);
foreach(var old in new[]{MobileBootstrapAudience.GodotStaticBootstrap,MobileBootstrapAudience.GodotSingleHeroIdleAdmission,MobileBootstrapAudience.GodotSingleHeroMetricAdmission,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission})
{
 Reject<InvalidDataException>(()=>MobileBootstrapLaunch.PrepareSaveDirectory(marker,old),"old profile cannot open ordinary marker");
 string path=Path.Combine(output,"old-marker-"+old);MobileBootstrapLaunch.PrepareSaveDirectory(path,old);
 Reject<InvalidDataException>(()=>MobileBootstrapLaunch.PrepareSaveDirectory(path,MobileBootstrapAudience.GodotCanonicalCreatureAdmission),"ordinary never adopts old marker");
}
groups.Add("dedicated profile marker no migration");

// Synchronous Pump ownership intentionally stays on this single thread.
void Until(MobileBootstrapClient client,Func<bool> condition,string label)
{
 long deadline=Environment.TickCount64+8000;
 while(true){client.Pump();if(condition())return;if(Environment.TickCount64>deadline)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}
}
T Call<T>(MobileBootstrapClient client,ushort op,Versioned request)where T:Versioned
{
 string id=client.SendControl(op,request);T? answer=null;
 Until(client,()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)answer=(T)reply.Value;return answer is not null;},"control"+op);return answer!;
}
uint Register(MobileBootstrapClient client,BusinessServer host,string name)
{
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP connect");
 var auth=Call<AuthResult>(client,Op.AuthRegister,new AuthRequest{Username="c"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});
 Check(auth.Success&&auth.RuntimeMode==MobileBootstrapLaunch.OrdinaryCreatureProfile,"exact ordinary auth");
 var made=Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(made.Accepted&&made.Saved,"real durable Hero creation");return made.CharacterId;
}
void Select(MobileBootstrapClient client,uint id)
{Check(Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"actual selection");Until(client,()=>client.Phase==MobileBootstrapPhase.Loading,"load44");}
void Ready(MobileBootstrapClient client)
{
 Check(client.CompleteMapLoad(client.ScopeEpoch),"actual empty45 sent through facade");
 Until(client,()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"42 and Hero82");
}
void Fence(MobileBootstrapClient client)
{
 int before=client.ObservedOpcodes.Count(x=>x==Op.Pong);
 client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId="f"+Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();
 Until(client,()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>before,"FIFO diagnostic Ping fence");
}
New_OrdinaryObject Entry(MobileBootstrapClient c)=>c.OrdinaryScope!.Registry.FindController(guid)!;
CreatureCreateBody Body(MobileBootstrapClient c)=>(CreatureCreateBody)Entry(c).Snapshot().Body;
void Frame(TestClock clock,BusinessServer host,MobileBootstrapClient client)
{clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();Check(!HostStopped(host)&&host.MobileAdmissionDiagnostics.LastFailure is null,"actual accepted Host tick survives");}
void Discover(TestClock clock,BusinessServer host,MobileBootstrapClient client)
{
 for(int i=0;i<8&&client.OrdinaryScope!.Registry.Count==0;i++){Frame(clock,host,client);Fence(client);}
 Check(client.OrdinaryScope!.Registry.Count==1,"actual sampler discovered canonical creature over TCP");
}
{
 var clock=new TestClock();var host=new BusinessServer(Options("live-main"),clock);
 using var a=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableOrdinaryCreature:true);
 using var b=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableOrdinaryCreature:true);
 try
 {
 host.StartAsync().GetAwaiter().GetResult();var origin=host.CaptureOrdinaryCreature();uint ai=Register(a,host,"甲观察者");Select(a,ai);
 Check(ReferenceEquals(host.CaptureOrdinaryCreature().CreationIdentity,origin.CreationIdentity)&&host.CaptureOrdinaryCreature().CreatedTimestamp==origin.CreatedTimestamp,"real selection retains Host canonical creation and age origin");
 for(int i=0;i<3;i++)Frame(clock,host,a);
 Check(a.Phase==MobileBootstrapPhase.Loading&&a.OrdinaryScope!.Registry.Count==0&&!a.ObservedOpcodes.Contains((ushort)82),"unready selection emits no Hero or Creature82");
 Ready(a);Discover(clock,host,a);var abody=Body(a);var aentry=Entry(a);var oldScope=a.OrdinaryScope!;var lease=host.CaptureMobilePlayerSender(ai);
 Check(abody.Values32.SequenceEqual(expected32)&&abody.Values64.SequenceEqual(expected64)&&abody.Locatable.LifeTimeMilliseconds==-1,"real first82 contains all canonical fields");
 Check(abody.Creature.NameOverride==template.Name&&abody.Locatable.SpawnElapsedMilliseconds>0&&abody.Locatable.Direction==new Vector3f(-1,0,0),"real age full source name and direction");
 Check(a.Objects.Count==1&&a.Presentation.Npcs.Count==0&&oldScope.Registry.Count==1,"ordinary registry sole Creature owner not duplicate bootstrap state");
 Check(!a.ObservedOpcodes.Contains((ushort)56)&&a.OnePath is null&&a.RepeatedPath is null,"NEW static Hero capability emits no56");
 int creates=a.ObservedOpcodes.Count(x=>x==82);a.Connection.SendPacketAsync(new(45,[])).GetAwaiter().GetResult();Fence(a);
 Check(a.ObservedOpcodes.Count(x=>x==82)==creates&&ReferenceEquals(host.CaptureOrdinaryCreature().CreationIdentity,origin.CreationIdentity),"duplicate45 neither recreates nor republishes Creature");
 host.SetOrdinaryCreatureHealth(origin.CreationIdentity,origin.Revision,73,120);var revised=host.CaptureOrdinaryCreature();
 Reject<InvalidOperationException>(()=>host.SetOrdinaryCreatureHealth(origin.CreationIdentity,origin.Revision,99,120),"stale real Host transaction rejects");
 for(int i=0;i<12;i++)Frame(clock,host,a);Fence(a);
 Check(a.ObservedOpcodes.Count(x=>x==82)==creates&&!a.ObservedOpcodes.Any(x=>x==84)&&a.ObservedOpcodes.Any(x=>x==85)&&Body(a).Values64[3]==73&&Body(a).Values64[4]==120,"qualified samples update known health without new82 or generic84");
 Check(ReferenceEquals(aentry,Entry(a))&&host.CaptureOrdinaryCreature()==revised,"known observer and canonical state retain identity");
 uint bi=Register(b,host,"乙观察者");
 Check(!Call<ActionResult>(b,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=bi}).Success,"second concurrent Hero still rejected");
 Check(!lease.Retired&&host.MobilePlayerLinkCount==1&&host.CaptureOrdinaryCreature()==revised&&ReferenceEquals(aentry,Entry(a)),"concurrent rejection leaves actual owner state unchanged");
 Check(Call<ActionResult>(a,Op.CharacterLeave,new EmptyRequest()).Success,"A actual leave");
 Check(lease.Retired&&!oldScope.Registry.Active&&!aentry.Alive,"A registry and exact sender retire");
 Reject<InvalidOperationException>(()=>host.SendMobilePlayerPacket(lease,MobileWorldCodec.EncodeRemoveObject(guid)),"old sender cannot hit new peer");
 Select(b,bi);long beats=host.MobileAdmissionDiagnostics.Heartbeats;
 for(int i=0;i<18;i++)Frame(clock,host,b);
 Check(host.MobileAdmissionDiagnostics.Heartbeats==beats&&b.OrdinaryScope!.Registry.Count==0&&b.Phase==MobileBootstrapPhase.Loading,"residual18 visits do not advance pending Player or emit Creature");
 Ready(b);Discover(clock,host,b);var bbody=Body(b);
 Check(bbody.Values64[3]==73&&bbody.Values64[4]==120&&bbody.Locatable.SpawnElapsedMilliseconds>abody.Locatable.SpawnElapsedMilliseconds,"B discovers changed HP and continued age");
 Check(ReferenceEquals(host.CaptureOrdinaryCreature().CreationIdentity,origin.CreationIdentity)&&host.CaptureOrdinaryCreature().CreatedTimestamp==origin.CreatedTimestamp,"crossPeer canonical creation stays same");
 Check(Call<ActionResult>(b,Op.CharacterLeave,new EmptyRequest()).Success,"B actual leave");
 Select(a,ai);Ready(a);Discover(clock,host,a);var secondA=Body(a);
 Check(secondA.Values64[3]==73&&secondA.Locatable.SpawnElapsedMilliseconds>bbody.Locatable.SpawnElapsedMilliseconds&&!ReferenceEquals(Entry(a).CreationIdentity,aentry.CreationIdentity),"A reselect has new client creation but same older server instance");
 host.RetireMobileBootstrapObject();Fence(a);
 Check(a.OrdinaryScope!.Registry.Count==0&&!host.CaptureOrdinaryCreature().Live,"explicit runtime retirement83 reaches same registry");
 for(int i=0;i<6;i++)Frame(clock,host,a);Fence(a);Check(a.OrdinaryScope.Registry.Count==0,"retired Creature is not rediscovered");
 Check(!HostStopped(host),"object retirement preserves server");
 observations.Add(new{firstAge=abody.Locatable.SpawnElapsedMilliseconds,bAge=bbody.Locatable.SpawnElapsedMilliseconds,aReselectAge=secondA.Locatable.SpawnElapsedMilliseconds,hp=bbody.Values64[3],maxHp=bbody.Values64[4],serverCreationPreserved=true});
 groups.Add("actual Host TCP A to B to A canonical discovery");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 Reject<ObjectDisposedException>(()=>host.CaptureOrdinaryCreature(),"disposed Host denies canonical read");
}
// Unlike the controlled Breathe scenarios above, this case executes the actual
// production PeriodicTimer on System time with a one-off test offset before Init.
// The age producer's rejection must not escape and terminate the shared loop.
{
 var clock=new RunningAgeClock();var host=new BusinessServer(Options("age-refusal"),clock);
 using var a=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableOrdinaryCreature:true);
 using var b=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableOrdinaryCreature:true);
 try
 {
 // Creature construction precedes Core.Init. Advancing only here isolates its
 // wire domain while preserving the CoreGate's separately bounded elapsed range.
 clock.Advance((long)uint.MaxValue+1);
 host.StartAsync().GetAwaiter().GetResult();var before=host.CaptureOrdinaryCreature();uint id=Register(a,host,"年龄边界");Select(a,id);
 MobilePlayerSenderLease? lease=null;int sampled=0;
 host.BeforeMobilePlayerSampleValidationForTest=()=>
 {
  lease=host.CaptureMobilePlayerSender(id);
  Check(Monitor.IsEntered(Field(host,"_gate")!)&&(bool)Field(lease.Selection,"Ready")!&&!(bool)Field(lease.Selection,"CreatureKnown")!,"actual periodic age refusal reaches live Ready unknown recipient");
  host.BeforeMobilePlayerSampleValidationForTest=null;sampled++;
 };
 Check(a.CompleteMapLoad(a.ScopeEpoch),"age case sends actual45 without requiring delivery before closure");
 Until(a,()=>{lock(Field(host,"_gate")!)return lease is{Retired:true}&&a.OrdinaryScope is null;},"periodic age refusal actual retirement and client scope cleanup");
 var loop=(Task)Field(host,"_mobileLoop")!;long afterRetirement=host.MobileBootstrapDiagnostics.Accepted;
 Until(a,()=>loop.IsCompleted||host.MobileBootstrapDiagnostics.Accepted>afterRetirement,"actual periodic loop reaches a terminal state or later tick");
 if(HostStopped(host))Console.WriteLine("FAIL_TARGET:age refusal must not cancel shared periodic loop");
 Check(!HostStopped(host)&&!loop.IsCompleted,"age refusal must not cancel shared periodic loop");
 Check(sampled==1&&host.CaptureOrdinaryCreature()==before,"age refusal retires recipient without resetting canonical instance");
 Check(!(bool)Field(lease!.Selection,"CreatureKnown")!,"periodic age rejection not marked known");
 _=Register(b,host,"仍可连接");long frames=host.MobileBootstrapDiagnostics.Accepted;
 Until(b,()=>host.MobileBootstrapDiagnostics.Accepted>frames,"later accepted periodic tick after second peer authentication");
 Check(!HostStopped(host),"another actual peer and later periodic tick survive age refusal");
 groups.Add("actual PeriodicTimer age refusal isolation");
 }
 finally{host.BeforeMobilePlayerSampleValidationForTest=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
// Deliberate NEW static-Hero capability is enforced on the actual network path.
foreach(ushort opcode in new ushort[]{47,49,57})
{
 var clock=new TestClock();var host=new BusinessServer(Options("forbidden-"+opcode),clock);
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableOrdinaryCreature:true);
 try
 {
 host.StartAsync().GetAwaiter().GetResult();uint id=Register(client,host,"静止规则"+opcode);Select(client,id);Ready(client);
 var lease=host.CaptureMobilePlayerSender(id);var before=host.CaptureOrdinaryCreature();
 // The capability gate rejects these opcodes before their movement-body parser.
 client.Connection.SendPacketAsync(new(opcode,[])).GetAwaiter().GetResult();
 Until(client,()=>lease.Retired&&client.OrdinaryScope is null,"forbidden motion capability closes exact peer");
 Check(host.CaptureOrdinaryCreature()==before&&!HostStopped(host)&&host.MobilePlayerLinkCount==0,"forbidden motion leaves canonical state and shared Host intact");
 groups.Add("actual opcode"+opcode+" static capability refusal");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
// Deterministic cancellation inside an accepted source visit. The actual Host
// sample owns its gate while another thread cancels the exact current Peer.
{
 var clock=new TestClock();var host=new BusinessServer(Options("stopped-sample"),clock);
 using var closing=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableOrdinaryCreature:true);
 using var survivor=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableOrdinaryCreature:true);
 Task? cancellation=null;int hookCount=0;
 try
 {
 host.StartAsync().GetAwaiter().GetResult();uint id=Register(closing,host,"关闭窗口");Select(closing,id);Ready(closing);
 var lease=host.CaptureMobilePlayerSender(id);var before=host.CaptureOrdinaryCreature();
 host.BeforeMobilePlayerSampleValidationForTest=()=>
 {
  Check(Monitor.IsEntered(Field(host,"_gate")!),"actual sample holds Host gate");
  Check(!lease.Retired&&!(bool)Field(lease.Selection,"CreatureKnown")!,"closing sample has live unknown recipient");
  host.BeforeMobilePlayerSampleValidationForTest=null;
  var stop=(CancellationTokenSource)Field(lease.Peer,"Stop")!;cancellation=Task.Run(()=>stop.Cancel());
  Check(SpinWait.SpinUntil(()=>stop.IsCancellationRequested,TimeSpan.FromSeconds(2)),"offgate Stop observed before finally retirement");
  Check(!lease.Retired,"actual gate blocks Unselect during cancellation window");
  hookCount++;
 };
 for(int i=0;i<8&&hookCount==0;i++)Frame(clock,host,closing);
 Check(hookCount==1,"real accepted sample hits Stop window exactly once");
 cancellation!.WaitAsync(TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();
 Until(closing,()=>lease.Retired&&closing.OrdinaryScope is null,"stopped sample actual retirement");
 Check(!(bool)Field(lease.Selection,"CreatureKnown")!&&host.CaptureOrdinaryCreature()==before&&!HostStopped(host),"stopped sample skips82 without mutating same canonical state");
 uint next=Register(survivor,host,"继续运行");Select(survivor,next);Ready(survivor);Discover(clock,host,survivor);
 Check(Body(survivor).Values64[3]==100&&ReferenceEquals(host.CaptureOrdinaryCreature().CreationIdentity,before.CreationIdentity),"next actual peer discovers same state after Stop");
 groups.Add("actual accepted sample Stop isolation");
 }
 finally
 {
  host.BeforeMobilePlayerSampleValidationForTest=null;
  try{cancellation?.WaitAsync(TimeSpan.FromSeconds(2)).GetAwaiter().GetResult();}
  finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 }
}
File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status="PASS",checks,groups,observations,scope="actual Host TCP facade/ordinary registry; no Godot rendering or live HP update claim"},new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,groups=groups.Count}));
