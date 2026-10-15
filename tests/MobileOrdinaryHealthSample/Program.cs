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
var pure=new New_CanonicalCreatureState(template,InstGuid.Create(1,25,1),new object(),new TestClock(),projection.NativeX,projection.NativeY,projection.NativeDirection64);
foreach(var (hp,max,percent) in new(long,long,byte)[]{(0,1,0),(1,1,100),(73,120,60),(9999,10000,99),(10000,10001,100),(999999,1000000,99)})
{var s=pure.Capture();pure.SetHealth(s.CreationIdentity,s.Revision,hp,max);Check(pure.ReadSamplingState().Sample.HpRatio8==percent,"source percent branches "+hp+"/"+max);}
foreach(bool repeated in new[]{false,true})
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
  Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"Hero admission");
  Frame();Check(Updates()==0&&client.OrdinaryScope!.Registry.Count==0,"cursor0 no eager85");Frame();
  Check(client.OrdinaryScope!.Registry.Count==1&&Updates()==0,"unknown receiver gets82 only");var entry=Entry();var initial=host.CaptureOrdinaryCreature();int creates=client.ObservedOpcodes.Count(x=>x==82);
  host.SetOrdinaryCreatureHealth(initial.CreationIdentity,initial.Revision,73,120);Fence();Check(Updates()==0&&Body().Values64[3]==100,"mutation alone does not send");
  for(int i=0;i<3;i++)Frame();Check(Updates()==0,"other subject and noncandidate cursors do not send85");Frame();
  Check(Updates()==1&&Body().Values64[3]==73&&Body().Values64[4]==120,"qualified sample sends same canonical fullHP snapshot");
  Check(ReferenceEquals(entry,Entry())&&entry.RefreshCount==0&&!Body().Unit.IsDead&&client.ObservedOpcodes.Count(x=>x==82)==creates,"85 preserves creation and explicit dead field without82");
  for(int i=0;i<4;i++)Frame();Check(Updates()==2,"unchanged HP still emits at next source opportunity, no invented dirty gate");
  Check(!client.ObservedOpcodes.Any(x=>x==84),"no generic84");
  Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"real leave");int updates=Updates();Frame();Check(Updates()==updates&&!entry.Alive,"retired receiver has no85");
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"reselect");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"new44");for(int i=0;i<2;i++)Frame();Check(Updates()==updates&&client.OrdinaryScope!.Registry.Count==0,"residual activation cannot send before new45");
  Check(client.CompleteMapLoad(client.ScopeEpoch),"new45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"newHero");for(int i=0;i<6&&client.OrdinaryScope!.Registry.Count==0;i++)Frame();Check(Body().Values64[3]==73&&Body().Values64[4]==120,"new discovery uses same state");
  host.RetireMobileBootstrapObject();Fence();updates=Updates();for(int i=0;i<4;i++)Frame();Check(client.OrdinaryScope!.Registry.Count==0&&Updates()==updates,"actual83 removes source and suppresses future85");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="actual TCP, two ordinary profiles, controlled qualified source samples; no rendering claim"}));
