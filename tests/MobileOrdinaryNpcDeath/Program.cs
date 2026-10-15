using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

// Focused actual TCP + production sampler check; controlled clock, no renderer.
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
var root=Path.GetFullPath(args[0]);var maps=Path.GetFullPath(args[1]);var output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool value,string label){checks++;if(!value)throw new Exception("ASSERT:"+label);}
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var template=New_CanonicalCreatureState.ReadTemplate(Path.Combine(root,"server-business/Online/Adventure/Resources",New_CanonicalCreatureState.TemplateFile));
foreach(bool repeated in new[]{true})
{
 var audience=repeated?MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission:MobileBootstrapAudience.GodotCanonicalCreatureAdmission;
 string save=Path.Combine(output,repeated?"repeated":"static");MobileBootstrapLaunch.PrepareSaveDirectory(save,audience);
 var clock=new TestClock();var host=new BusinessServer(new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:audience)),clock);
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:repeated,enableOrdinaryCreature:true,monotonicMilliseconds:()=>0);
 var guid=ObjGuid.Create(24849,10);
 void Until(Func<bool> test,string name){long end=Environment.TickCount64+8000;while(true){client.Pump();if(test())return;if(Environment.TickCount64>end)throw new TimeoutException(name+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
 T Call<T>(ushort op,Versioned request)where T:Versioned
 {string id=client.SendControl(op,request);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control "+op);return result!;}
 void Fence(){int n=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"FIFO fence");}
 void Frame(){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
 int Updates()=>client.ObservedOpcodes.Count(x=>x==85);
 New_OrdinaryObject Entry()=>client.OrdinaryScope!.Registry.FindController(guid)!;
 CreatureCreateBody Body()=>(CreatureCreateBody)Entry().Snapshot().Body;
 try
 {
  host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"TCP connect");
  Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="h"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"real authentication");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="属性采样",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"real character creation");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real selection");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");
  Frame();Check(Updates()==0&&client.OrdinaryScope!.Registry.Count==0,"unready has no85 or82");
  Check(host.InspectOrdinaryNpcRuntime().Completed==0,"no activation means no NPC heartbeat");
  Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"Hero admission");
  Frame();Check(Updates()==0&&client.OrdinaryScope!.Registry.Count==0,"cursor0 no eager85");Frame();
  Check(client.OrdinaryScope!.Registry.Count==1&&Updates()==0,"unknown receiver gets82 only");var entry=Entry();var initial=host.CaptureOrdinaryCreature();int creates=client.ObservedOpcodes.Count(x=>x==82);
  host.SetOrdinaryCreatureHealth(initial.CreationIdentity,initial.Revision,73,120);Fence();Check(Updates()==0&&Body().Values64[3]==100,"mutation alone does not send");
  for(int i=0;i<3;i++)Frame();Check(Updates()==0,"other subject and noncandidate cursors do not send85");Frame();
  Check(Updates()==1&&Body().Values64[3]==73&&Body().Values64[4]==120,"qualified sample sends same canonical fullHP snapshot");
  Check(ReferenceEquals(entry,Entry())&&entry.RefreshCount==0&&!Body().Unit.IsDead&&client.ObservedOpcodes.Count(x=>x==82)==creates,"85 preserves creation and explicit dead field without82");
  for(int i=0;i<4;i++)Frame();Check(Updates()==2,"unchanged HP still emits at next source opportunity, no invented dirty gate");
  Check(!client.ObservedOpcodes.Any(x=>x==84),"no generic84");
  var original=host.InspectOrdinaryNpcRuntime();
  Check(original.PoolResolvesSame&&original.SameFifo&&original.AttributeOwnerIsSelf&&original.Kind==0&&original.Flags==0&&original.QueueCount==0,"actual constructor root/FIFO/nonPlayer ownership");
  Check(original.Completed>0&&original.LastResult!.FullHeartbeatCompleted,"real NPC callback reaches source return");
  var c=host.CaptureOrdinaryCreature();host.SetOrdinaryCreatureHealth(c.CreationIdentity,c.Revision,0,120);
  Check(!host.CaptureOrdinaryCreature().IsDead,"HP0 setter alone does not commit original dead flag");
  Frame();var death=host.InspectOrdinaryNpcRuntime();var dead=host.CaptureOrdinaryCreature();
  Check(death.LastResult!.FullHeartbeatCompleted&&death.Action==5&&death.Counter18B0==0&&death.Duration==54,"actual command8 then first action5 callback at counter0");
  Check(dead.ResourceState.Hp==1&&dead.IsDead&&death.IsDead&&death.Flags==2&&!death.OwnsOccupancy,"source HP1 retains dead flag and removes actual owned overlay");
  var held=(Jianxia2.Server.GS.Actors.Recovered_NpcFreshConstruction)death.RootLifetime;
  Check(held.ReadKnownDword(0x18e4)==death.LastFrame&&held.ReadKnownDword(0x18d8)==death.LastFrame,"actual command8 readiness stamps precede dispatch");
  Check(death.DeathNotifications==1&&death.QueueCount==0&&ReferenceEquals(death.FifoLifetime,original.FifoLifetime),"same FIFO dispatch success records one command8 event");
  for(int i=1;i<=53;i++) {Frame();var progressing=host.InspectOrdinaryNpcRuntime();Check(progressing.Action==5&&progressing.Counter18B0==i&&progressing.LastResult!.FullHeartbeatCompleted,"action5 exact counter "+i);}
  Frame();var waiting=host.InspectOrdinaryNpcRuntime();
  Check(waiting.Action==6&&waiting.Counter18B0==0&&waiting.Duration==waiting.LastFrame&&waiting.LastResult!.FullHeartbeatCompleted,"counter54 direct command9 installs action6 at source frame deadline");
  Check(waiting.DeathNotifications==1&&host.CaptureOrdinaryCreature().IsDead,"command9 adds no notification or false revive");
  Frame();var boundary=host.InspectOrdinaryNpcRuntime();
  Check(boundary.LastResult is{FullHeartbeatCompleted:false,BoundaryPc:0x5bf215}&&boundary.Action==6&&boundary.Counter18B0==1,"action6 strict deadline pauses before respawn writes");
  long accepted=host.MobileBootstrapDiagnostics.Accepted;for(int i=0;i<8;i++)Frame();
  var paused=host.InspectOrdinaryNpcRuntime();
  Check(paused.Counter18B0==boundary.Counter18B0&&paused.LastFrame==boundary.LastFrame&&!paused.OwnsOccupancy,"terminal pause does not replay prefix or remove occupancy twice");
  Check(host.MobileBootstrapDiagnostics.Accepted>accepted&&client.Phase==MobileBootstrapPhase.InMap&&Body().Values64[3]==1,"shared loop/Hero/HP85 remain live after source death");
  Check(client.ObservedOpcodes.Count(x=>x==171)==1&&!client.ObservedOpcodes.Contains((ushort)172),"successful command8 sends one171 and no invented172");
  c=host.CaptureOrdinaryCreature();bool refused=false;try{host.SetOrdinaryCreatureHealth(c.CreationIdentity,c.Revision,20,120);}catch(InvalidOperationException){refused=true;}
  Check(refused&&host.CaptureOrdinaryCreature()==c,"positiveHP cannot silently revive a committed dead action");
  Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real reselect");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"new44");
  Check(ReferenceEquals(original.RootLifetime,host.InspectOrdinaryNpcRuntime().RootLifetime),"root persists across Hero selection");
  Check(client.CompleteMapLoad(client.ScopeEpoch),"new45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"newHero");for(int i=0;i<6&&client.OrdinaryScope!.Registry.Count==0;i++)Frame();Check(Body().Values64[3]==1&&Body().Unit.IsDead,"rediscovery82 reads HP1 with actual committed dead flag");
  host.RetireMobileBootstrapObject();host.RetireMobileBootstrapObject();Fence();int updates=Updates();for(int i=0;i<4;i++)Frame();Check(client.OrdinaryScope!.Registry.Count==0&&Updates()==updates,"actual83 removes source and suppresses future85");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="actual TCP, one repeated ordinary profile, actual TCP/controlled source visits, finite command8/action5/direct command9/action6 safe terminal; one171 success notification; no rendering or172 producer"}));
