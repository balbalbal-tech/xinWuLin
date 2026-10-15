using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

// Real Host/TCP/facade. One owner thread, controlled TestClock invokes production
// Poll/Breathe; this suite does not claim a real PeriodicTimer or Godot renderer.
if(args.Length!=3)throw new ArgumentException("root maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
long checks=0;var trace=new List<object>();
void Check(bool value,string label){checks++;if(!value)throw new Exception("ASSERT:"+label);}
void Reject<T>(Action action,string label)where T:Exception
{bool caught=false;try{action();}catch(T){caught=true;}Check(caught,label);}
object? Field(object owner,string name)=>owner.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(owner);
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json");
var navigation=MobileOnePathState.LoadNavigation(navPath);var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);
var audience=MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission;
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,audience);
byte[] marker=File.ReadAllBytes(Path.Combine(save,MobileBootstrapLaunch.SaveMarker));
foreach(var old in new[]{MobileBootstrapAudience.GodotStaticBootstrap,MobileBootstrapAudience.GodotSingleHeroIdleAdmission,MobileBootstrapAudience.GodotSingleHeroMetricAdmission,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission,MobileBootstrapAudience.GodotCanonicalCreatureAdmission})
{
 Reject<InvalidDataException>(()=>MobileBootstrapLaunch.PrepareSaveDirectory(save,old),"old profile rejects combined marker:"+old);
 string path=Path.Combine(output,"old-"+old);MobileBootstrapLaunch.PrepareSaveDirectory(path,old);
 byte[] oldMarker=File.ReadAllBytes(Path.Combine(path,MobileBootstrapLaunch.SaveMarker));
 Reject<InvalidDataException>(()=>MobileBootstrapLaunch.PrepareSaveDirectory(path,audience),"combined profile rejects old marker:"+old);
 Check(File.ReadAllBytes(Path.Combine(path,MobileBootstrapLaunch.SaveMarker)).SequenceEqual(oldMarker),"refused old marker is not migrated");
}
Check(File.ReadAllBytes(Path.Combine(save,MobileBootstrapLaunch.SaveMarker)).SequenceEqual(marker),"combined marker unchanged by cross-profile refusals");
var parsed=MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.OrdinaryCreatureRepeatedProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",Path.Combine(root,"server-business/ModernLua/data/npc-learning"),"--maps",maps,"--data-dir",save,"--adventure-navigation",navPath]);
Check(parsed is {Audience:MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission,EnableOwnerHpAdmission:false},"exact production CLI maps only new combined audience");
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:navPath,MobileBootstrap:new(projection,Audience:audience));
var clock=new TestClock();var host=new BusinessServer(options,clock);
var credentials=new AuthRequest{Username="m"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")};
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,monotonicMilliseconds:()=>0);
var creature=ObjGuid.Create(24849,10);
void Until(Func<bool> condition,string label="wait")
{long deadline=Environment.TickCount64+8000;while(true){client.Pump();if(condition())return;if(Environment.TickCount64>deadline)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
T Call<T>(ushort op,Versioned request)where T:Versioned
{string id=client.SendControl(op,request);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control"+op);return result!;}
void Fence()
{int before=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId="f"+Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>before,"TCP FIFO fence");}
NewMobileRuntimeRegistry Registry()=>(NewMobileRuntimeRegistry)Field(host,"_mobileRegistry")!;
New_OrdinaryObject Entry()=>client.OrdinaryScope!.Registry.FindController(creature)!;
CreatureCreateBody Body()=>(CreatureCreateBody)Entry().Snapshot().Body;
void Frame()
{clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();Check(!((CancellationTokenSource)Field(host,"_stop")!).IsCancellationRequested&&!host.UnpublishedRecoveryRequired&&host.MobileAdmissionDiagnostics.LastFailure is null,"accepted combined heartbeat:"+host.MobileAdmissionDiagnostics.LastFailure);}
void Discover()
{for(int i=0;i<8&&client.OrdinaryScope!.Registry.Count==0;i++){Frame();Fence();}Check(client.OrdinaryScope!.Registry.Count==1,"accepted source sample discovers ordinary Creature");}
void Select(uint id,bool ready=true)
{
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"real select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");
 if(!ready)return;
 Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.RepeatedPath is not null&&client.Presentation.Hero is not null,"42 Hero82 and56");
 client.RepeatedPath!.SetNavigation(navigation);Until(()=>client.RepeatedPath.CanClick,"57 enqueued and local path ready");
}
try
{
 host.StartAsync().GetAwaiter().GetResult();var original=host.CaptureOrdinaryCreature();
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"real TCP connect");
 var auth=Call<AuthResult>(Op.AuthRegister,credentials);
 Check(auth.Success&&auth.RuntimeMode==MobileBootstrapLaunch.OrdinaryCreatureRepeatedProfile,"exact combined auth, not old static identity");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="行走与静止实体",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(created.Accepted&&created.Saved,"real durable Hero creation");uint id=created.CharacterId;
 Select(id,false);long beats=host.MobileAdmissionDiagnostics.Heartbeats;
 for(int i=0;i<3;i++)Frame();Fence();
 Check(host.MobileAdmissionDiagnostics.Heartbeats==beats&&client.OrdinaryScope!.Registry.Count==0&&!client.ObservedOpcodes.Any(x=>x is 56 or 82),"unready combined selection neither moves nor discovers");
 Check(client.CompleteMapLoad(client.ScopeEpoch),"initial real45");Until(()=>client.RepeatedPath is not null,"initial56");
 var state=client.RepeatedPath!;state.SetNavigation(navigation);Until(()=>state.CanClick,"initial speed readiness");
 var registry=Registry();var handle=host.MobileAdmissionDiagnostics.Handle!;var lease=host.CaptureMobilePlayerSender(id);
 Check(registry.Mode==NewMobileAdmissionMode.MetricRepeatedV1&&registry.CaptureMetric(handle).PolicyId==NewMobileRepeatedMetricProfile.PolicyId,"combined profile uses existing repeated authority");
 Check(host.Store.State.MobileMetricRecords[id].PolicySha256==NewMobileRepeatedMetricProfile.Hash,"combined durable Hero uses exact repeated policy hash");
 Reject<InvalidDataException>(()=>host.Store.EnrollMobileMetric(id,false),"ordinary MetricV1 cannot adopt combined repeated record");
 var start=state.Motion.Position;Vector3f target=default;bool found=false;
 foreach(var d in new[]{new Vector3f(4,0,0),new Vector3f(0,0,4),new Vector3f(-4,0,0)})
 {var t=new Vector3f(start.X+d.X,0,start.Z+d.Z);if(navigation.ContainsSegment(new(start.X,0,start.Z),new(t.X,0,t.Z))){target=t;found=true;break;}}
 Check(found,"existing native navmesh clear segment available");
 var initialAuthorityPosition=registry.CaptureMetric(handle).State.Position;
 Check(client.RequestRepeatedPath(target),"47 after same-tail57");var operationA=state.ActiveOperation!;
 Until(()=>registry.Capture(handle).Root.QueueCount==1,"actual47 in source FIFO");
 Frame();Fence();var beforeSample=registry.CaptureMetric(handle).State.Position;
 Check(beforeSample!=initialAuthorityPosition&&client.OrdinaryScope!.Registry.Count==0,"first accepted Player step does not force eager Creature82");
 int sampleHooks=0;MetricPoint? sampledHeroPosition=null;
 host.BeforeMobilePlayerSampleValidationForTest=()=>{sampleHooks++;sampledHeroPosition=registry.CaptureMetric(handle).State.Position;};
 Frame();host.BeforeMobilePlayerSampleValidationForTest=null;Fence();
 Check(sampleHooks==1&&sampledHeroPosition==beforeSample&&registry.CaptureMetric(handle).State.Position!=beforeSample,"NPC accepted sample precedes same-visit Hero callback without consuming its FIFO step");
 Check(client.OrdinaryScope!.Registry.Count==1,"real NPC82 is independently discovered during Hero movement");
 var firstBody=Body();var entry=Entry();var oldScope=client.OrdinaryScope!;
 Check(firstBody.Values64[3]==100&&firstBody.Values64[4]==100&&firstBody.Locatable.Direction==new Vector3f(-1,0,0)&&!firstBody.Unit.Move.IsMoving,"full canonical Creature stays stationary beside moving Hero");
 Check(host.CaptureOrdinaryCreature()==original,"Hero movement leaves whole canonical Creature snapshot unchanged");
 Check(client.ObservedOpcodes.Count(x=>x==56)==1&&client.Objects.Count==1&&client.Presentation.Npcs.Count==0,"one speed install and sole ordinary Creature registry");
 int creates=client.ObservedOpcodes.Count(x=>x==82);client.Connection.SendPacketAsync(new(45,[])).GetAwaiter().GetResult();Fence();
 Check(client.ObservedOpcodes.Count(x=>x==56)==1&&client.ObservedOpcodes.Count(x=>x==82)==creates&&ReferenceEquals(state,client.RepeatedPath),"duplicate45 neither reinstalls speed nor resets movement or NPC");
 client.AdvanceRepeated(1d/18);Check(client.RequestRepeatedPath(start),"replace path while NPC is known");
 Check(!state.TryComplete(operationA),"obsolete path completion cannot stop replacement");Until(()=>registry.Capture(handle).Root.QueueCount==1,"replacement47 only");Frame();
 client.AdvanceRepeated(1);Check(!state.Motion.Moving,"replacement finishes locally");
 Check(client.RequestRepeatedPath(target),"new47 follows committed local49");Until(()=>registry.Capture(handle).Root.QueueCount==2,"actual49 then47 FIFO");
 Frame();Check(!registry.CaptureMetric(handle).State.Moving&&registry.Capture(handle).Root.QueueCount==1,"source command1 retains following walk with Creature present");
 Frame();Check(registry.CaptureMetric(handle).State.Moving,"following47 dispatches normally");
 host.SetOrdinaryCreatureHealth(original.CreationIdentity,original.Revision,0,120);var changed=host.CaptureOrdinaryCreature();
 for(int i=0;i<4;i++)Frame();Fence();
 Check(client.ObservedOpcodes.Count(x=>x==82)==creates&&!client.ObservedOpcodes.Any(x=>x==84)&&client.ObservedOpcodes.Any(x=>x==85)&&Body().Values64[3]==0&&Body().Values64[4]==120&&!Body().Unit.IsDead,"qualified samples carry health without inventing82 or death-state inference");
 Check(ReferenceEquals(entry,Entry())&&host.CaptureOrdinaryCreature()==changed,"path callbacks preserve canonical NPC identity and health transaction");
 Check(!client.ObservedOpcodes.Any(x=>x is 47 or 48 or 49 or 54 or 64),"no new owner correction, proof or ACK packets");
 var durable=registry.CaptureMetric(handle);var oldMotion=state;
 Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"actual leave while moving");
 Check(lease.Retired&&!registry.IsLive(handle)&&oldMotion.IsRetired&&!oldScope.Registry.Active,"one selection retires movement, ordinary scope and exact lease");
 Reject<InvalidOperationException>(()=>host.SendMobilePlayerPacket(lease,MobileWorldCodec.EncodeRemoveObject(creature)),"retired sender cannot hit reselect");
 Select(id,false);beats=host.MobileAdmissionDiagnostics.Heartbeats;
 for(int i=0;i<18;i++)Frame();Fence();
 Check(host.MobileAdmissionDiagnostics.Heartbeats==beats&&client.OrdinaryScope!.Registry.Count==0,"residual18 visits do not admit unready replacement Player");
 Check(client.CompleteMapLoad(client.ScopeEpoch),"reselect45");Until(()=>client.RepeatedPath is not null,"reselect56");state=client.RepeatedPath!;state.SetNavigation(navigation);Until(()=>state.CanClick);
 handle=host.MobileAdmissionDiagnostics.Handle!;
 Check(registry.CaptureMetric(handle).State.Position==durable.State.Position&&!registry.CaptureMetric(handle).State.Moving&&registry.Capture(handle).Root.QueueCount==0,"reselect restores durable Hero position with idle fresh FIFO");
 Check(!ReferenceEquals(oldMotion,state)&&!oldMotion.TryComplete(operationA),"old movement callback cannot affect new selection");
 Discover();var secondBody=Body();
 Check(secondBody.Values64[3]==0&&secondBody.Values64[4]==120&&secondBody.Unit.IsDead&&secondBody.Locatable.SpawnElapsedMilliseconds>firstBody.Locatable.SpawnElapsedMilliseconds,"reselect discovery reads same NPC changed HP and continued age");
 Check(host.CaptureOrdinaryCreature()==changed&&secondBody.Locatable.Position==firstBody.Locatable.Position&&secondBody.Locatable.Direction==firstBody.Locatable.Direction,"NPC instance never follows Hero or resets with observer");
 trace.Add(new{firstAge=firstBody.Locatable.SpawnElapsedMilliseconds,secondAge=secondBody.Locatable.SpawnElapsedMilliseconds,durableHero=durable.State.Position,npc=secondBody.Locatable.Position});
 host.RetireMobileBootstrapObject();Fence();Check(client.OrdinaryScope!.Registry.Count==0,"explicit actual83 removes stationary NPC independently of movement");
 var beforeRetiredNpcWalk=registry.CaptureMetric(handle).State.Position;
 Check(client.RequestRepeatedPath(state.Motion.Position==target?start:target),"Hero can request path after NPC retirement");
 Until(()=>registry.Capture(handle).Root.QueueCount==1);Frame();Fence();
 Check(registry.IsLive(handle)&&registry.CaptureMetric(handle).State.Position!=beforeRetiredNpcWalk&&client.OrdinaryScope.Registry.Count==0,"NPC retirement neither freezes Hero nor rediscovers removed instance");
 File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{status="PASS",checks,trace,scope="actual Host/TCP/production facade; controlled Breathe; no Godot renderer or convergence claim"},new JsonSerializerOptions{WriteIndented=true}));
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks}));
}
finally{host.BeforeMobilePlayerSampleValidationForTest=null;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
