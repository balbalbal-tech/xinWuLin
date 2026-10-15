using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navPath,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),EnableBoundedPortalLifetimeTransfer:true)),clock);
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);
int checks=0;void Check(bool value,string name){if(!value)throw new Exception(name);checks++;}
object Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(o)!;
NewMobileRuntimeRegistry? registry=null;NewMobileRuntimeHandle? handle=null;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":host="+host.MobileAdmissionDiagnostics.LastFailure);Thread.Yield();}}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
void Fence(){int prior=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>prior,"fence");}
try
{
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"TCP connect");
 Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="s"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"auth");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="Suffix",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted,"create");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"select");
 Until(()=>client.Phase==MobileBootstrapPhase.Loading,"load");Check(client.CompleteMapLoad(client.ScopeEpoch),"map complete");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"ready");Fence();
 var r=registry!;var h=handle!;Check(r.HasQueuedSourceSuffixProvider,"actual Host factory bound source provider");
 var npc=(Recovered_NpcFreshConstruction)r.InspectPlayerBacking(h).NpcLifetime;
 // Flag80000 mutation is covered by MetricQueuedSuffix under the actual queue gate;
 // injecting it before asynchronous TCP admission races the unrelated finite heartbeat profile.
 var initial=r.CaptureMetric(h).State.Position;var nav=MetricNavigation.Load(navPath,MobileMapDefinition.Resolve(25,true));var target=new[]{new MetricPoint(initial.X+1,initial.Z),new MetricPoint(initial.X-1,initial.Z)}.First(p=>nav.ContainsSegment(initial,p));
 var walk=MobileWorldCodec.EncodeWalkRequest(new(1,new((float)initial.X,0,(float)initial.Z),new(1,0,0),new((float)target.X,0,(float)target.Z),0,0,Array.Empty<Vector3f>()));
 client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(walk.Opcode,walk.Payload)).GetAwaiter().GetResult();Fence();
 Check(r.InspectMetricQueue(h).LastToken==1,"actual47 reached real queue exactly once");
 uint first=npc.ReadKnownDword(0x18d8);Check(first>0&&npc.ReadKnownDword(0x18e4)==first,"actual source frame stamped twice");
 var core=Field(host,"_mobileCore");long actualFrame=(long)core.GetType().GetProperty("Frame")!.GetValue(core)!;Check(first<=actualFrame,"stamp bounded by actual Host core frame");
 var stop=MobileWorldCodec.EncodeStopRequest(new(1,new((float)initial.X,0,(float)initial.Z),new(1,0,0),false));client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(stop.Opcode,stop.Payload)).GetAwaiter().GetResult();Fence();
 Check(r.InspectMetricQueue(h).LastToken==2,"actual49 reached real queue exactly once");
 Check(npc.ReadKnownDword(0x18d8)>=first&&npc.ReadKnownDword(0x18e4)==npc.ReadKnownDword(0x18d8),"actual49 re-stamped same actual source clock");
 Until(()=>!r.CaptureMetric(h).State.Moving,"stopped");Check(client.Phase==MobileBootstrapPhase.InMap&&!host.UnpublishedRecoveryRequired,"real57/47/49 chain remains live");
}
finally{client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} actual TCP queued suffix checks");
