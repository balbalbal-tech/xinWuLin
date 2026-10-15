using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

// Actual TCP / production sampler with an explicitly controlled clock, no renderer.
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("ASSERT:"+why);}
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
foreach(bool moving in new[]{true,false})
{
 var audience=moving?MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission:MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission;
 string save=Path.Combine(output,moving?"walk":"static");MobileBootstrapLaunch.PrepareSaveDirectory(save,audience);
 if(moving)
 {
  bool refused=false;try{MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission);}catch(InvalidDataException){refused=true;}
  Check(refused,"walk marker cannot be adopted by old profile");
  refused=false;try{MobileBootstrapLaunch.PrepareSaveDirectory(Path.Combine(output,"map8"),audience,8);}catch(ArgumentException){refused=true;}
  Check(refused,"walk demo rejects map8");
 }
 var clock=new TestClock();await using var host=new BusinessServer(new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
  AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:audience)),clock);
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableNpcWalk:moving,monotonicMilliseconds:()=>0);
 var guid=ObjGuid.Create(24849,10);
 void Until(Func<bool> condition,string why){long end=Environment.TickCount64+8000;while(true){client.Pump();if(condition())return;if(client.Phase==MobileBootstrapPhase.Failed)throw new Exception(client.Failure);if(Environment.TickCount64>end)throw new TimeoutException(why+":"+client.Phase);Thread.Yield();}}
 T Call<T>(ushort op,Versioned request)where T:Versioned
 {string id=client.SendControl(op,request);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control "+op);return result!;}
 void Fence(){int n=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"FIFO fence");}
 void Frame(){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
 New_OrdinaryObject Entry()=>client.OrdinaryScope!.Registry.FindController(guid)!;
 CreatureCreateBody Body()=>(CreatureCreateBody)Entry().Snapshot().Body;
 int Starts()=>client.ObservedOpcodes.Count(x=>x==215);
 await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="w"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"exact profile auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="真实步行",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"fresh real character");
 void Select(){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"Hero ready");}
 Select();var before=host.CaptureOrdinaryCreature();var identity=host.InspectOrdinaryNpcRuntime();
 Check(before.Position==new Vector3f(74.41600036621094f,0,79.4822998046875f),"exact fractional spawn preserved");
 Check(!before.Move.IsMoving&&Starts()==0&&identity.QueueCount==0,"no fake start at construction/Ready");
 Frame();Check(Starts()==0&&client.OrdinaryScope!.Registry.Count==0,"source cursor first visit has no discovery");
 Frame();Check(client.OrdinaryScope!.Registry.Count==1,"normal second source visit discovers82");
 var first=host.CaptureOrdinaryCreature();var actual=host.InspectOrdinaryNpcRuntime();
 Check(actual.LastResult!.FullHeartbeatCompleted&&actual.PoolResolvesSame&&actual.SameFifo&&ReferenceEquals(identity.RootLifetime,actual.RootLifetime),"actual root/FIFO heartbeat");
 Check(Body().Values64[3]==100&&!Body().Unit.IsDead,"same living HP snapshot");
 if(!moving)
 {
  Check(Starts()==0&&!first.Move.IsMoving&&first.Position==before.Position&&BitConverter.Int32BitsToSingle(Body().Values32[9])==0,"old default remains stationary");
  host.SetOrdinaryCreatureHealth(before.CreationIdentity,before.Revision,99,100);Check(host.CaptureOrdinaryCreature().ResourceState.Hp==99,"old stationary HP transaction remains enabled");
  continue;
 }
 Check(Starts()==1&&Entry().PathMoving&&Entry().PathCount==0,"accepted source command delivered215 to same registry creation");
 Check(Math.Abs(first.Position.X-(before.Position.X-4d/18))<0.00001&&first.Move.IsMoving,"first real accepted callback advances4/18");
 Check(!actual.OwnsOccupancy&&!actual.LastResult.Snapshot.Root.Location.IsKnown&&!actual.LastResult.Snapshot.Root.Context.IsKnown,"metric ownership does not fake native occupancy/current bytes");
 var trace=actual.LastResult.Prefix!.Command!.Preparation.DispatchVisit!.Trace.ToList();
 int success=trace.FindIndex(x=>x.Stage=="SuccessfulCopy"),packed=trace.FindIndex(x=>x.Stage=="OrdinaryCommandSpeedPacked"),notice=trace.FindIndex(x=>x.Stage=="CommandNotificationRequested"),callback=trace.FindIndex(x=>x.Stage=="ActionInvocation");
 Check(success>=0&&success<packed&&packed<notice&&notice<callback,"C to S then packed speed then source event before action callback");
 Check(trace[success].Snapshot.S.Value.OperandAt0x0c==0&&trace[packed].Snapshot.C.Value.OperandAt0x0c==65536,"S not rewritten by later C speed metadata");
 Check(!trace.Any(x=>x.Stage=="ClearEFC"),"ordinary branch skips Player Ac1/EFC/companion");
 bool fixedHealth=false;try{host.SetOrdinaryCreatureHealth(first.CreationIdentity,first.Revision,0,100);}catch(InvalidOperationException e)when(e.Message=="ordinary_walk_demo_health_fixed"){fixedHealth=true;}
 Check(fixedHealth&&host.CaptureOrdinaryCreature().ResourceState.Hp==100,"explicit demo rejects HP mutation without partial write");
 var oldEntry=Entry();Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave during actual walk");Select();
 Check(!oldEntry.Alive&&client.OrdinaryScope!.Registry.Count==0,"new scope knows no Creature");
 Frame();var beforeJoin=host.CaptureOrdinaryCreature();Check(beforeJoin.Move.IsMoving&&client.OrdinaryScope!.Registry.Count==0,"normal cursor unchanged after reselect");
 Frame();var joined=Body();
 Check(joined.Unit.Move.IsMoving&&joined.Unit.Move.Points.Count==1&&joined.Unit.Move.MovePathIndex==0&&Entry().PathMoving,"unknown observer receives truthful moving82 without215 prerequisite");
 Check(joined.Locatable.Position==beforeJoin.Position&&joined.Unit.Move.Points[0]==new Vector3f(before.Position.X-1,0,before.Position.Z),"moving82 same current-position and remaining-route snapshot");
 Check(Starts()==1&&ReferenceEquals(identity.RootLifetime,host.InspectOrdinaryNpcRuntime().RootLifetime),"same root, no replayed215 for reselect");
 for(int i=0;i<5;i++)Frame();var end=host.CaptureOrdinaryCreature();
 Check(!end.Move.IsMoving&&end.Position==new Vector3f(before.Position.X-1,0,before.Position.Z),"actual path ends at validated one-metre target");
 Check(Starts()==1&&!client.ObservedOpcodes.Contains((ushort)217),"natural endpoint invents no stop broadcast or repeated start");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave after endpoint");Select();for(int i=0;i<4&&client.OrdinaryScope!.Registry.Count==0;i++)Frame();
 Check(!Body().Unit.Move.IsMoving&&Body().Locatable.Position==end.Position,"later82 retains final canonical position");
 host.RetireMobileBootstrapObject();Fence();Check(client.OrdinaryScope!.Registry.Count==0,"existing83 retires moving-profile instance");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="actual TCP and controlled production Breathe: FIFO/215, moving82 rediscovery, fixed HP opt-in, static isolation"}));
