using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

// Synchronous owner thread is intentional: production state forbids thread-hopping.
// Actual TCP + actual Host + actual facade, controlled TimeProvider drives real Breathe.
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
long checks=0;var trace=new List<object>();
void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
void Reject(Action action,string name){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,name);}
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var nav=MobileOnePathState.LoadNavigation(navPath);
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);
Reject(()=>MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotSingleHeroMetricAdmission),"repeated marker cannot reopen as onepath");
string oldSave=Path.Combine(output,"old-save");MobileBootstrapLaunch.PrepareSaveDirectory(oldSave,MobileBootstrapAudience.GodotSingleHeroMetricAdmission);
Reject(()=>MobileBootstrapLaunch.PrepareSaveDirectory(oldSave,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission),"onepath marker cannot become repeated");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:navPath,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission));
var clock=new TestClock();var host=new BusinessServer(options,clock);
var credentials=new AuthRequest{Username="r"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")};
using var client=new MobileBootstrapClient(enableRepeatedPath:true,monotonicMilliseconds:()=>0);
void Until(Func<bool> condition){long deadline=Environment.TickCount64+5000;while(true){client.Pump();if(condition())return;if(Environment.TickCount64>deadline)throw new TimeoutException(client.Failure);Thread.Sleep(2);}}
T Call<T>(ushort opcode,Versioned value) where T:Versioned
{
 string id=client.SendControl(opcode,value);T? result=null;
 Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;});return result!;
}
NewMobileRuntimeRegistry Registry()=>(NewMobileRuntimeRegistry)typeof(BusinessServer).GetField("_mobileRegistry",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(host)!;
void Frame(){clock.Advance(56);host.PollMobileBootstrapOnce();Check(host.MobileAdmissionDiagnostics.LastFailure is null,"heartbeat success:"+host.MobileAdmissionDiagnostics.LastFailure);client.Pump();}
try
{
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"TCP connect");
 var auth=Call<AuthResult>(Op.AuthRegister,credentials);
 Check(auth.Success&&auth.RuntimeMode==MobileBootstrapLaunch.RepeatedProfile,"exact repeated auth profile");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="连续验证",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"actual durable character");uint id=created.CharacterId;
 void Select()
 {
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"select");Until(()=>client.Phase==MobileBootstrapPhase.Loading);
  Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45");Until(()=>client.RepeatedPath is not null);
  client.RepeatedPath!.SetNavigation(nav);Until(()=>client.RepeatedPath.CanClick);
 }
 Select();var reg=Registry();var h=host.MobileAdmissionDiagnostics.Handle!;var state=client.RepeatedPath!;
 Check(reg.Mode==NewMobileAdmissionMode.MetricRepeatedV1,"explicit core repeated mode");
 Check(reg.CaptureMetric(h).PolicyId==NewMobileRepeatedMetricProfile.PolicyId,"exact canonical profile");
 Check(host.Store.State.MobileMetricRecords[id].PolicySha256==NewMobileRepeatedMetricProfile.Hash,"exact durable hash");
 Reject(()=>host.Store.EnrollMobileMetric(id),"onepath cannot adopt repeated record");
 var speed=(MobileSpeedSettings)typeof(MobileRepeatedPathState).GetField("_settings",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(state)!;
 var idleStop=MobileWorldCodec.EncodeStopRequest(new(speed.SpeedEpoch,new(999,0,999),new(0,0,1),false));
 client.Connection.SendPacketAsync(new(49,idleStop.Payload)).GetAwaiter().GetResult();
 client.Connection.SendPacketAsync(new(49,idleStop.Payload)).GetAwaiter().GetResult();
 Until(()=>reg.Capture(h).Root.QueueCount==2);
 var canonicalBeforeStops=reg.CaptureMetric(h).State.Position;
 Frame();Check(reg.Capture(h).Root.QueueCount==1&&!reg.CaptureMetric(h).State.Moving,"first idle49 cmd1 preserves second");
 Frame();Check(reg.Capture(h).Root.QueueCount==0&&reg.CaptureMetric(h).State.Position==canonicalBeforeStops,"second idle49 not deduplicated; report P ignored");
 var p=state.Motion.Position;Vector3f a=default,b=default;bool found=false;
 foreach(var d in new[]{new Vector3f(2,0,0),new Vector3f(0,0,2),new Vector3f(-2,0,0)})
 {var target=new Vector3f(p.X+d.X,0,p.Z+d.Z);if(nav.ContainsSegment(new(p.X,0,p.Z),new(target.X,0,target.Z))){a=target;b=p;found=true;break;}}
 Check(found,"clear segment");
 Check(client.RequestRepeatedPath(a),"click A");var operationA=state.ActiveOperation!;
 Until(()=>reg.Capture(h).Root.QueueCount==1);Frame();client.AdvanceRepeated(1d/18);
 Check(client.RequestRepeatedPath(b),"replace B while active");
 Check(!state.TryComplete(operationA),"stale A callback isolated");
 Until(()=>reg.Capture(h).Root.QueueCount==1);Frame();
 trace.Add(new{phase="replace",display=state.Motion.Position,authority=reg.CaptureMetric(h).State.Position});
 // Natural finish commits49 before later47, including when the server has no frame yet.
 client.AdvanceRepeated(1);Check(!state.Motion.Moving,"natural local completion");
 Check(client.RequestRepeatedPath(a),"click after local completion");Until(()=>reg.Capture(h).Root.QueueCount==2);
 Frame();Check(!reg.CaptureMetric(h).State.Moving&&reg.Capture(h).Root.QueueCount==1,"49 cmd1 before next47; FIFO retained");
 trace.Add(new{phase="local49",display=state.Motion.Position,authority=reg.CaptureMetric(h).State.Position});
 Frame();Check(reg.CaptureMetric(h).State.Moving,"next47 establishes after stop");
 // Deliberately let render completion run ahead of accepted authority frames.
 // Its real49 is then consumed as cmd1, exposing final residual without correction.
 for(int frame=0;frame<60;frame++)client.AdvanceRepeated(1d/60);
 Check(!state.Motion.Moving,"render completes before server catches up");Until(()=>reg.Capture(h).Root.QueueCount==1);
 Frame();Check(!reg.CaptureMetric(h).State.Moving&&reg.Capture(h).Root.QueueCount==0,"natural49 actual cmd1 final stop");
 var finalDisplay=state.Motion.Position;var finalCanonical=reg.CaptureMetric(h).State.Position;
 double residual=Math.Sqrt(Math.Pow((double)finalDisplay.X-finalCanonical.X,2)+Math.Pow((double)finalDisplay.Z-finalCanonical.Z,2));
 trace.Add(new{phase="natural49-final-cmd1-dispatched",display=finalDisplay,authority=finalCanonical,residualDistance=residual,acceptedFrame=host.MobileAdmissionDiagnostics.LastFrame});
 Check(client.NoPendingProofBarriers>=4,"explicit no-pending-proof barriers");
 Check(!client.ObservedOpcodes.Any(x=>x is 47 or 48 or 49 or 54 or 64),"no fabricated owner movement correction or proof");
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave");Check(state.IsRetired&&!reg.IsLive(h),"scope retired");
 Select();Check(!ReferenceEquals(state,client.RepeatedPath)&&!state.TryComplete(operationA),"reselect fresh callback owner");
 h=host.MobileAdmissionDiagnostics.Handle!;state=client.RepeatedPath!;
 // Inject the receive queue boundary deliberately: this is a facade integration
 // assertion, not a claim that the configured Host generates correction49.
 long barriers=client.NoPendingProofBarriers;
 var unsupported=MobileWorldCodec.EncodeStopNotification(new(client.HeroGuid,0,state.Motion.Position,state.Motion.Direction));
 client.Connection.Incoming.Enqueue(new(unsupported.Opcode,unsupported.Payload));client.Pump();
 Check(client.Phase==MobileBootstrapPhase.Failed&&client.Failure=="repeated_unexpected_owner_stop"&&state.IsRetired,"unsupported correction49 fails and retires");
 Check(client.NoPendingProofBarriers==barriers,"incoming49 produces no echo49");
 Until(()=>!reg.IsLive(h));
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"reconnect after bounded failure");
 Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"relogin");Select();
 h=host.MobileAdmissionDiagnostics.Handle!;state=client.RepeatedPath!;
 // Feed five valid nonzero47 on actual writer, no server frames; sixth rejects closed.
 p=state.Motion.Position;Vector3f burst=a;if(burst==p)burst=b;
 for(int n=0;n<5;n++)Check(client.RequestRepeatedPath(burst),"burst admitted locally "+n);
 Until(()=>reg.Capture(h).Root.QueueCount==5);Check(client.RequestRepeatedPath(burst),"sixth local accepted is not server admission");
 Until(()=>!reg.IsLive(h));Check(host.MobileAdmissionDiagnostics.LastFailure?.Contains("admission") == true,"capacity diagnostic surfaced");
 Check(!reg.IsLive(h),"capacity refuses and retires synchronously");
 // Reopen the actual dedicated save, then fail a canonical replacement after source callback.
 host.DisposeAsync().AsTask().GetAwaiter().GetResult();clock=new TestClock();host=new BusinessServer(options,clock);
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"durable reopen TCP");
 Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"durable reopen auth");Select();reg=Registry();h=host.MobileAdmissionDiagnostics.Handle!;state=client.RepeatedPath!;
 var durableStart=reg.CaptureMetric(h);Check(!durableStart.State.Moving&&reg.Capture(h).Root.QueueCount==0,"reopen idle fresh FIFO");
 var failureTarget=state.Motion.Position==a?b:a;Check(client.RequestRepeatedPath(failureTarget),"failure-case actual47");Until(()=>reg.Capture(h).Root.QueueCount==1);
 string disk=Path.Combine(save,"business-world.json");byte[] beforeDisk=File.ReadAllBytes(disk);int before49=client.ObservedOpcodes.Count(x=>x==49);
 host.Store.BeforeReplace=()=>throw new IOException("injected_repeated_save_failure");clock.Advance(56);host.PollMobileBootstrapOnce();host.Store.BeforeReplace=null;
 Check(host.MobileLastMetricHeartbeatResult is { } failureResult&&failureResult.Snapshot.State.Position!=durableStart.State.Position,"source callback happened before failed save");
 Check(!reg.IsLive(h)&&host.MobileAdmissionDiagnostics.LastFailure=="injected_repeated_save_failure","save failure retires with exact diagnostic");
 Check(host.UnpublishedRecoveryRequired,"save failure recovery latch sticky");
 Check(File.ReadAllBytes(disk).SequenceEqual(beforeDisk),"save failure preserves old durable bytes");
 long callbacks=host.MobileAdmissionDiagnostics.Heartbeats;clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();
 Check(host.MobileAdmissionDiagnostics.Heartbeats==callbacks,"save failure prevents next callback");
 Check(client.ObservedOpcodes.Count(x=>x==49)==before49,"save failure publishes no owner49");
 bool frozenShutdown=false;
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}catch(InvalidOperationException e)when(e.Message=="ordinary_unpublished_snapshot_shutdown"){frozenShutdown=true;}
 Check(frozenShutdown,"frozen shutdown refuses ordinary save");
 clock=new TestClock();host=new BusinessServer(options,clock);host.StartAsync().GetAwaiter().GetResult();
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"postfailure reopen TCP");
 Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"postfailure login");Select();reg=Registry();h=host.MobileAdmissionDiagnostics.Handle!;
 var recovered=reg.CaptureMetric(h);
 Check(recovered.State.Position==durableStart.State.Position&&recovered.State.Facing==durableStart.State.Facing&&recovered.Resources==durableStart.Resources,"postfailure exact canonical durable reopen");
 Check(!recovered.State.Moving&&reg.Capture(h).Root.QueueCount==0,"postfailure idle no replay");
 File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status="PASS",checks,trace,scope="actual Host TCP facade; display-authority drift recorded, not asserted zero; no Godot renderer claim"},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks}));
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
