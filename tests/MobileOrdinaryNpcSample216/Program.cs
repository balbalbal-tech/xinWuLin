using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

// Tiny actual TCP check. Controlled clock invokes the real qualified sampler.
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),save=Path.GetFullPath(args[2]);
if(Directory.Exists(save))throw new IOException("fresh output required");
int checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new Exception("ASSERT:"+message);}
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var audience=MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission;MobileBootstrapLaunch.PrepareSaveDirectory(save,audience);
var clock=new TestClock();await using var host=new BusinessServer(new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
 AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:audience)),clock);
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableNpcWalk:true,monotonicMilliseconds:()=>0);
void Until(Func<bool> predicate,string name){long deadline=Environment.TickCount64+8000;while(true){client.Pump();if(predicate())return;if(client.Phase==MobileBootstrapPhase.Failed)throw new Exception(client.Failure);if(Environment.TickCount64>deadline)throw new TimeoutException(name);Thread.Yield();}}
T Call<T>(ushort opcode,Versioned request)where T:Versioned
{string id=client.SendControl(opcode,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control");return value!;}
int Count(ushort opcode)=>client.ObservedOpcodes.Count(x=>x==opcode);
void Fence(){int n=Count(Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>Count(Op.Pong)>n,"FIFO fence");}
void Frame(){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
var guid=ObjGuid.Create(24849,10);New_OrdinaryObject Entry()=>client.OrdinaryScope!.Registry.FindController(guid)!;
await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="s"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"exact profile authentication");
var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="路径同步",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"real character");
Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");
Frame();Check(Count(216)==0,"no preReady path sample");
Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"Hero ready");
Frame();Frame();var entry=Entry();var creation=entry.CreationIdentity;var origin=entry.Snapshot().Body.Locatable.Position;
Check(Count(215)==1&&Count(216)==0&&entry.PathMoving,"unknown gets82 then accepted215, no fictitious216");
for(int i=0;i<3;i++){Frame();Check(Count(216)==0,"nonqualifying visit emits no216");}
var beforeSample=host.CaptureOrdinaryCreature();Check(beforeSample.Move.IsMoving,"source snapshot is still moving before qualified sample");
Frame();Check(Count(216)==1&&ReferenceEquals(entry,Entry())&&ReferenceEquals(creation,Entry().CreationIdentity),"qualified216 keeps same registry entry/creation");
Check(entry.Snapshot().Body.Locatable.Position==origin,"216 source consumer adjusts time scale without position snap");
Check(entry.PathCount==beforeSample.Move.MovePathIndex,"actual path cursor consumed");
float selfDistance=origin.X-beforeSample.Move.Points[^1].X,netDistance=beforeSample.Position.X-beforeSample.Move.Points[^1].X;
float duration=Math.Clamp(netDistance/4,.3f,1),scale=Math.Clamp(1+(selfDistance-netDistance)/(duration*4),.5f,1.5f);
client.OrdinaryScope!.AdvanceStopCorrections(.1f);var advanced=entry.Snapshot().Body.Locatable.Position;
Check(Math.Abs(advanced.X-(origin.X-4*.1f*scale))<0.0001f&&origin.X-advanced.X>.4f,"actual216 changes the following client path integration budget");
Check(!host.CaptureOrdinaryCreature().Move.IsMoving,"server naturally reached target in same accepted update");
for(int i=0;i<8;i++)Frame();Check(Count(216)==1&&Count(215)==1&&Count(217)==0,"idle samples add no216/restart/invented217");
host.RetireMobileBootstrapObject();Fence();for(int i=0;i<4;i++)Frame();Check(client.OrdinaryScope.Registry.Count==0&&Count(216)==1,"retired owner has no path packets");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="actual TCP qualified-sample216, sameEntry correction, no idle/retired output; controlled clock"}));
