using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

// Actual TCP and production Breathe with a controlled clock. No injected packet sender.
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool ok,string message){checks++;if(!ok)throw new Exception("ASSERT:"+message);}
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json");
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
string[] Launch(string profile,string? steps=null,string map="25")=>new[]{"--mobile-bootstrap-profile",profile,"--mobile-bootstrap-projection",projectionPath,"--business-data","data","--maps",maps,"--data-dir",output,"--adventure-navigation","nav","--mobile-map",map}.Concat(steps is null?Array.Empty<string>():new[]{"--mobile-npc-stop-after-steps",steps}).ToArray();
Check(MobileBootstrapLaunch.Parse(Launch(MobileBootstrapLaunch.NpcWalkDemoProfile))!.NpcStopAfterSteps is null,"default launch retains full-route scenario");
Check(MobileBootstrapLaunch.Parse(Launch(MobileBootstrapLaunch.NpcWalkDemoProfile,"2"))!.NpcStopAfterSteps==2,"explicit same-profile steps2 option");
foreach(var invalid in new[]{Launch(MobileBootstrapLaunch.NpcWalkDemoProfile,"0"),Launch(MobileBootstrapLaunch.NpcWalkDemoProfile,"3"),Launch(MobileBootstrapLaunch.NpcWalkDemoProfile,"2","8"),Launch(MobileBootstrapLaunch.OrdinaryCreatureRepeatedProfile,"2")})
{bool rejected=false;try{MobileBootstrapLaunch.Parse(invalid);}catch(ArgumentException){rejected=true;}Check(rejected,"invalid step/profile/map rejected");}
var withFace=Launch(MobileBootstrapLaunch.NpcWalkDemoProfile,"2").Concat(new[]{"--mobile-npc-face-owner-after-stop","true"}).ToArray();
Check(MobileBootstrapLaunch.Parse(withFace)!.NpcFaceOwnerAfterStop,"explicit face flag requires source stop scenario");
foreach(var bad in new[]{Launch(MobileBootstrapLaunch.NpcWalkDemoProfile).Concat(new[]{"--mobile-npc-face-owner-after-stop","true"}).ToArray(),Launch(MobileBootstrapLaunch.NpcWalkDemoProfile,"2").Concat(new[]{"--mobile-npc-face-owner-after-stop","false"}).ToArray()})
{bool rejected=false;try{MobileBootstrapLaunch.Parse(bad);}catch(ArgumentException){rejected=true;}Check(rejected,"invalid face policy rejected");}
foreach(bool faceOwner in new[]{true,false})
{
 string save=Path.Combine(output,faceOwner?"face-owner":"stop-only");
 var audience=MobileBootstrapAudience.GodotCanonicalCreatureWalkDemoAdmission;MobileBootstrapLaunch.PrepareSaveDirectory(save,audience);
 var clock=new TestClock();await using var host=new BusinessServer(new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,
  AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:audience,NpcStopAfterSteps:2,NpcFaceOwnerAfterStop:faceOwner)),clock);
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableNpcWalk:true,monotonicMilliseconds:()=>0);
 void Until(Func<bool> predicate,string name){long deadline=Environment.TickCount64+8000;while(true){client.Pump();if(predicate())return;if(client.Phase==MobileBootstrapPhase.Failed)throw new Exception(client.Failure);if(Environment.TickCount64>deadline)throw new TimeoutException(name);Thread.Yield();}}
 T Call<T>(ushort opcode,Versioned request)where T:Versioned
 {string id=client.SendControl(opcode,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)value=(T)reply.Value;return value is not null;},"control");return value!;}
 int Count(ushort opcode)=>client.ObservedOpcodes.Count(x=>x==opcode);
 void Fence(){int n=Count(Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>Count(Op.Pong)>n,"FIFO fence");}
 void Frame(){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
 var guid=ObjGuid.Create(24849,10);New_OrdinaryObject Entry()=>client.OrdinaryScope!.Registry.FindController(guid)!;
 await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="t"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"existing exact walk-profile authentication");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="真实停步",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"real character");
 void Select(){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"real select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null,"Hero ready");}
 Select();var origin=host.CaptureOrdinaryCreature().Position;
 Frame();Check(Count(217)==0&&host.InspectOrdinaryNpcRuntime().QueueCount==0,"idle callback is not a movement step or stop trigger");
 Frame();var entry=Entry();var identity=entry.CreationIdentity;
 Check(Count(215)==1&&Count(217)==0&&entry.PathMoving&&host.InspectOrdinaryNpcRuntime().QueueCount==0,"first actual movement does not queue/send stop");
 Frame();var beforeStop=host.CaptureOrdinaryCreature();
 Check(beforeStop.Move.IsMoving&&Math.Abs(origin.X-beforeStop.Position.X-8d/18)<.00002,"two actual committed metric steps");
 Check(host.InspectOrdinaryNpcRuntime().QueueCount==1&&Count(217)==0&&entry.PathMoving,"second committed step only queues command1, does not send217");
 Frame();var stopped=host.CaptureOrdinaryCreature();var actual=host.InspectOrdinaryNpcRuntime();
 Check(actual.LastResult!.FullHeartbeatCompleted&&actual.Action==0&&actual.QueueCount==0&&!stopped.Move.IsMoving&&stopped.Position==beforeStop.Position,"next real FIFO dispatch commits stop without another movement step");
 var trace=actual.LastResult.Prefix!.Command!.Preparation.DispatchVisit!.Trace.ToList();
 int stop=trace.FindIndex(x=>x.Stage=="NEW.metric.stop"),success=trace.FindIndex(x=>x.Stage=="SuccessfulCopy"),notice=trace.FindIndex(x=>x.Stage=="CommandNotificationRequested"),callback=trace.FindIndex(x=>x.Stage=="ActionInvocation");
 Check(stop>=0&&stop<success&&success<notice&&notice<callback&&trace[success].Snapshot.S.Value.KindAt0x00==1,"actual command1 stop then SuccessfulCopy then original notification before callback");
 Check(!trace.Any(x=>x.Stage=="OrdinaryCommandSpeedPacked")&&actual.Idle18C4==1,"command1 has no A99 packing; post-notice idle callback still executes");
 Check(Count(217)==1&&ReferenceEquals(entry,Entry())&&ReferenceEquals(identity,Entry().CreationIdentity)&&!entry.PathMoving,"actual217 retains Entry before optional face");
 if(faceOwner)
 {
  Check(Count(64)==1&&client.ObservedOpcodes.ToList().IndexOf(217)<client.ObservedOpcodes.ToList().IndexOf(64),"real successful stop217 precedes changed-only immediate face64");
  var hero=client.Presentation.Hero!.Position;double dx=hero.X-stopped.Position.X,dz=hero.Z-stopped.Position.Z,length=Math.Sqrt(dx*dx+dz*dz);
  Check(stopped.Position==beforeStop.Position&&(stopped.Direction.X*dx+stopped.Direction.Z*dz)/length>.995,"same actual metric state faces current real Hero within64-way quantization without position change");
  Check(entry.Snapshot().Body.Locatable.Position==stopped.Position&&entry.Snapshot().Body.Locatable.Direction==stopped.Direction&&!entry.StopCorrectionActive,"idle64 consumer commits authoritative face to same Entry");
 }
 else
 {
  Check(Count(64)==0&&stopped.Direction==new Vector3f(-1,0,0)&&entry.StopCorrectionActive,"default stop-only scenario retains west facing and original217 correction");
  client.OrdinaryScope!.AdvanceStopCorrections(.3f);
 }
 for(int i=0;i<6;i++)Frame();Check(Count(217)==1&&Count(64)==(faceOwner?1:0)&&Count(215)==1&&Count(216)==0,"no periodic face/turn/stop emission after idle event");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave stopped instance");Select();for(int i=0;i<4&&client.OrdinaryScope!.Registry.Count==0;i++)Frame();
 Check(!ReferenceEquals(entry,Entry())&&!entry.Alive&&!Entry().PathMoving&&Entry().Snapshot().Body.Locatable.Position==stopped.Position&&Entry().Snapshot().Body.Locatable.Direction==stopped.Direction&&Count(217)==1,"unknown reselected observer receives current idle82 direction without historical event replay");
 host.RetireMobileBootstrapObject();Fence();Frame();Check(client.OrdinaryScope!.Registry.Count==0&&Count(217)==1,"retirement prevents later command output");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="actual TCP optional idle face-target PC27-to64 bridge after real queued217; stop-only default preserved; controlled Breathe"}));
