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
  while(host.InspectOrdinaryNpcRuntime().Idle18C4<181)Frame();
  var beforeIdle=host.CaptureOrdinaryCreature();Check(beforeIdle.ResourceState.Hp==73,"no early idle regeneration");
  Frame();var afterIdle=host.CaptureOrdinaryCreature();
  Check(afterIdle.ResourceState.Hp==74&&afterIdle.Revision==beforeIdle.Revision+1&&host.InspectOrdinaryNpcRuntime().Idle18C4==0,"recovered idle182 commits HP to same backing");
  for(int i=0;i<4;i++)Frame();Check(Body().Values64[3]==74,"next qualified85 reads heartbeat-written HP");
  var c=host.CaptureOrdinaryCreature();host.SetOrdinaryCreatureHealth(c.CreationIdentity,c.Revision,0,120);
  var prior=host.InspectOrdinaryNpcRuntime();Frame();var boundary=host.InspectOrdinaryNpcRuntime();
  Check(boundary.LastResult is{FullHeartbeatCompleted:false,BoundaryPc:0x5aa992}&&boundary.Counter18B0==prior.Counter18B0+1,"HP0 preserves source prefix then explicit per-NPC unsupported");
  long accepted=host.MobileBootstrapDiagnostics.Accepted;for(int i=0;i<8;i++)Frame();
  var paused=host.InspectOrdinaryNpcRuntime();
  Check(paused.Counter18B0==boundary.Counter18B0&&paused.LastFrame==boundary.LastFrame,"unsupported NPC is contained without replaying prefix");
  Check(host.MobileBootstrapDiagnostics.Accepted>accepted&&client.Phase==MobileBootstrapPhase.InMap&&Body().Values64[3]==0,"shared loop/Hero/HP85 remain live");
  Check(!client.ObservedOpcodes.Any(x=>x is 171 or 172),"no fabricated death/revive producer");
  c=host.CaptureOrdinaryCreature();host.SetOrdinaryCreatureHealth(c.CreationIdentity,c.Revision,20,120);Frame();
  var resumed=host.InspectOrdinaryNpcRuntime();Check(resumed.Completed==paused.Completed+1&&resumed.LastResult!.FullHeartbeatCompleted&&ReferenceEquals(resumed.RootLifetime,original.RootLifetime)&&ReferenceEquals(resumed.FifoLifetime,original.FifoLifetime),"controlled positiveHP transaction resumes same root/FIFO");
  for(int i=0;i<4;i++)Frame();Check(Body().Values64[3]==20,"resumed backing remains network source");
  Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real reselect");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"new44");
  Check(ReferenceEquals(original.RootLifetime,host.InspectOrdinaryNpcRuntime().RootLifetime),"root persists across Hero selection");
  Check(client.CompleteMapLoad(client.ScopeEpoch),"new45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"newHero");for(int i=0;i<6&&client.OrdinaryScope!.Registry.Count==0;i++)Frame();Check(Body().Values64[3]==20,"rediscovery82 reads same resumed backing");
  host.RetireMobileBootstrapObject();host.RetireMobileBootstrapObject();Fence();int updates=Updates();for(int i=0;i<4;i++)Frame();Check(client.OrdinaryScope!.Registry.Count==0&&Updates()==updates,"actual83 removes source and suppresses future85");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="actual TCP, one repeated ordinary profile, actual TCP/controlled source visits, finite NPC heartbeat/HP0 containment; no rendering or death producer claim"}));
