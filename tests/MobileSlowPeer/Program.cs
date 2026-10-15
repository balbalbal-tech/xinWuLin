using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;

if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
void Step(){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();Thread.Yield();}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(!done()){Step();if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));}}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"healthy pong");}
uint Admit(MobileBootstrapClient c,string name)
{
 Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect "+name);
 Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"auth "+name);
 var made=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(made.Accepted&&made.Saved,"create "+name);
 Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=made.CharacterId}).Success,"select "+name);Ready(c);return made.CharacterId;
}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var roots=new Dictionary<uint,object>();var epochs=new Dictionary<uint,uint>();uint epoch=0;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);var runtime=r.Inspect(h);if(roots.TryGetValue(id,out var old))Check(ReferenceEquals(old,runtime.RootLifetime),"healthy root retained across portal");roots[id]=runtime.RootLifetime;handles[id]=(r,h);epochs[id]=++epoch;};
void SendPoint(MobileBootstrapClient c,uint id,Vector3f point)
{
 var h=handles[id];var p=h.Registry.CaptureMetric(h.Handle).State.Position;
 var packet=MobileWorldCodec.EncodeWalkRequest(new(epochs[id],new((float)p.X,0,(float)p.Z),new(0,0,1),point,0,0,Array.Empty<Vector3f>()));
 c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();Fence(c);
}
void Travel(MobileBootstrapClient c,uint id)
{
 uint from=c.Presentation.Map!.InstanceGuid.MapId;var portal=MobileWalkPortal.ForMap(from);var nav=NavigationMesh.Load(from==8?west:navigation);
 var h=handles[id];var p=h.Registry.CaptureMetric(h.Handle).State.Position;
 var route=nav.FindPath(new((float)p.X,0,(float)p.Z),nav.Closest(new((float)portal.X,0,(float)portal.Z)))??throw new Exception("route missing");
 foreach(var point in route)
 {
  if(!h.Registry.IsLive(h.Handle))break;SendPoint(c,id,new(point.X,0,point.Z));
  for(int i=0;i<2000;i++){Step();if(!h.Registry.IsLive(h.Handle))break;var current=h.Registry.CaptureMetric(h.Handle).State.Position;if(MetricPoint.Distance(current,new(point.X,point.Z))<.001)break;if(i==1999)throw new TimeoutException("route step");}
 }
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,"portal44");Check(!h.Registry.IsLive(h.Handle),"old healthy scope revoked");Check(c.Presentation.Map!.InstanceGuid.MapId==portal.TargetMapId,"healthy target map");Ready(c);
}
var originalError=Console.Error;var diagnostics=new StringWriter();Console.SetError(TextWriter.Synchronized(diagnostics));
try
{
 host.StartAsync().GetAwaiter().GetResult();var slow=NewClient();uint slowId=Admit(slow,"SlowPeer");var healthy=NewClient();uint healthyId=Admit(healthy,"HealthyPeer");
 Until(()=>slow.RemotePlayerScope!.Registry.Count==1&&healthy.RemotePlayerScope!.Registry.Count==1,"mutual players");
 var slowHandle=handles[slowId];var healthyHandle=handles[healthyId];var before=healthyHandle.Registry.CaptureMetric(healthyHandle.Handle).State.Position;
 int stalled=0,slowRequests=0;var held=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
 host.BeforeOutboundWriteForTest=async(op,ct)=>{if(op==Op.Pong&&Interlocked.CompareExchange(ref stalled,1,0)==0){held.TrySetResult();await Task.Delay(Timeout.Infinite,ct);}};
 host.BeforeHandle=p=>{if(p.Opcode==Op.Ping&&WireJson.Decode<EmptyRequest>(p.Payload).RequestId.StartsWith("slowprobe",StringComparison.Ordinal))Interlocked.Increment(ref slowRequests);};
 slow.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId="slowprobe0"}).GetAwaiter().GetResult();
 Until(()=>held.Task.IsCompleted,"one slow writer held");
 // While the first writer is still held, a second peer receives network acks
 // and advances through the real world heartbeat, without forcing state.
 var nav=NavigationMesh.Load(navigation);var destination=nav.Closest(new((float)before.X+1,0,(float)before.Z));
 SendPoint(healthy,healthyId,new(destination.X,0,destination.Z));
 Until(()=>MetricPoint.Distance(healthyHandle.Registry.CaptureMetric(healthyHandle.Handle).State.Position,before)>.05,"healthy movement under slow writer");
 Check(host.MobilePlayerLinkCount==2&&slowHandle.Registry.IsLive(slowHandle.Handle),"slow writer held before capacity closure");
 Check(healthy.Phase==MobileBootstrapPhase.InMap,"healthy still ready during backpressure");
 int sent=1;
 for(;sent<90&&slowHandle.Registry.IsLive(slowHandle.Handle);sent++)
 {
  int target=slowRequests+1;
  slow.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId="slowprobe"+sent}).GetAwaiter().GetResult();
  Until(()=>slowRequests>=target||!slowHandle.Registry.IsLive(slowHandle.Handle),"slow request dispatch");
  Fence(healthy);
 }
 Until(()=>!slowHandle.Registry.IsLive(slowHandle.Handle)&&host.MobilePlayerLinkCount==1,"only slow selection cleaned");
 Until(()=>healthy.RemotePlayerScope!.Registry.Count==0,"healthy observes departure");
 Check(sent<90&&slowRequests>1,"bounded queue reached by finite real traffic");
 Check(diagnostics.ToString().Contains("reason=OutboundCapacity",StringComparison.Ordinal),"actual capacity close diagnostic");
 Check(healthyHandle.Registry.IsLive(healthyHandle.Handle)&&healthy.Phase==MobileBootstrapPhase.InMap,"healthy authority unaffected");
 Check(!host.UnpublishedRecoveryRequired,"no global recovery latch from slow transport");
 host.BeforeOutboundWriteForTest=null;host.BeforeHandle=null;
 Travel(healthy,healthyId);Check(healthy.Presentation.Map!.InstanceGuid.MapId==8,"healthy natural portal still completes");
 Fence(healthy);Check(host.MobilePlayerLinkCount==1&&!host.UnpublishedRecoveryRequired,"only healthy connection after portal");
}
finally
{
 host.BeforeOutboundWriteForTest=null;host.BeforeHandle=null;
 foreach(var c in clients)c.Dispose();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}finally{Console.SetError(originalError);Console.Error.Write(diagnostics.ToString());}
}
Console.WriteLine($"PASS {checks} slow-peer isolation actual TCP assertions");
