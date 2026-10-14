using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
using Packet = Jianxia2.Shared.Packet;

if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
Directory.CreateDirectory(output);
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
object Field(object obj,string name)=>obj.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.Instance)!.GetValue(obj)!;
void Until(Func<bool> predicate,MobileBootstrapClient? client=null)
{
 long end=Environment.TickCount64+8000;
 while(true){client?.Pump();if(predicate())return;if(Environment.TickCount64>end)throw new TimeoutException("lifecycle condition: "+client?.Failure);Thread.Sleep(2);}
}
T Call<T>(MobileBootstrapClient c,ushort opcode,Versioned request) where T:Versioned
{
 string id=c.SendControl(opcode,request);T? answer=null;
 Until(()=>{while(c.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)answer=(T)reply.Value;return answer is not null;},c);
 return answer!;
}
int Pending(MobileBootstrapClient c)=>((IDictionary)Field(c,"_pending")).Count;
void EmptyClient(MobileBootstrapClient c,string stage)
{
 Check(c.Phase==MobileBootstrapPhase.Disconnected,stage+" disconnected");
 Check(Pending(c)==0&&c.ControlReplies.IsEmpty,stage+" clears control owners");
 Check(c.RepeatedPath is null&&c.LoadingMap is null&&c.EnteredMap is null&&c.Objects.Count==0,stage+" clears world");
}
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var nav=MobileOnePathState.LoadNavigation(navPath);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:navPath,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission));
await using var host=new BusinessServer(options);
await host.StartAsync();
// Keep facade/state access on this synchronous owner thread after setup.
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,monotonicMilliseconds:()=>0);
var credentials=new AuthRequest{Username="d"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")};
object gate=Field(host,"_gate");
int Selected(){lock(gate)return ((IDictionary)Field(host,"_selected")).Count;}
int Peers(){lock(gate)return ((IDictionary)Field(host,"_peers")).Count;}
long Owner(uint id){lock(gate)return (long)((IDictionary)Field(host,"_selected"))[id]!;}
NewMobileRuntimeRegistry registry=(NewMobileRuntimeRegistry)Field(host,"_mobileRegistry");
void Connect(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect real host");}
void Login(MobileBootstrapClient c){Connect(c);Check(Call<AuthResult>(c,Op.AuthLogin,credentials).Success,"relogin");}
void CloseRemote(MobileBootstrapClient c)
{
 var tcp=(TcpClient)Field(c.Connection,"_client");
 int port=((IPEndPoint)tcp.Client.LocalEndPoint!).Port;
 lock(gate)
 {
  foreach(object peer in ((IDictionary)Field(host,"_peers")).Values)
  {
   var serverTcp=(TcpClient)Field(peer,"Client");
   if(((IPEndPoint)serverTcp.Client.RemoteEndPoint!).Port==port)
   {serverTcp.Client.Shutdown(SocketShutdown.Both);return;}
  }
 }
 throw new Exception("matching peer absent");
}
Connect(client);Check(Call<AuthResult>(client,Op.AuthRegister,credentials).Success,"register");
var created=Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{
 CreationId=Guid.NewGuid().ToString("N"),Name="断线验证",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
Check(created.Accepted&&created.Saved,"create persisted character");uint character=created.CharacterId;
void Select(MobileBootstrapClient c,bool enter)
{
 var selectReply=Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
 Check(selectReply.Success,"select: "+selectReply.Error);
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,c);
 if(!enter)return;
 Check(c.CompleteMapLoad(c.ScopeEpoch),"load completion");
 Until(()=>c.RepeatedPath is not null,c);c.RepeatedPath!.SetNavigation(nav);
 Until(()=>c.RepeatedPath.CanClick,c);
}
// Real remote EOF while authenticated must retire facade and release host peer.
CloseRemote(client);Until(()=>client.Phase==MobileBootstrapPhase.Disconnected,client);
EmptyClient(client,"authenticated EOF");Until(()=>Peers()==0);
Login(client);Select(client,false);
var loadingHandle=host.MobileAdmissionDiagnostics.Handle!;
Check(Selected()==1&&registry.IsLive(loadingHandle),"loading owns character/runtime");
CloseRemote(client);Until(()=>client.Phase==MobileBootstrapPhase.Disconnected,client);
EmptyClient(client,"loading EOF");Until(()=>Peers()==0&&Selected()==0);
Check(!registry.IsLive(loadingHandle),"loading runtime retired");
// A locally cancelled selection may already have reached host, or may not yet.
// In either schedule EOF must settle all character reservations.
Login(client);
client.SendControl(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
client.Disconnect();EmptyClient(client,"selecting cancellation");
Until(()=>Peers()==0&&Selected()==0);
Login(client);Select(client,true);
var moving=client.RepeatedPath!;var liveHandle=host.MobileAdmissionDiagnostics.Handle!;
var p=moving.Motion.Position;Vector3f? target=null;
foreach(var delta in new[]{new Vector3f(2,0,0),new Vector3f(-2,0,0),new Vector3f(0,0,2),new Vector3f(0,0,-2)})
{
 var t=new Vector3f(p.X+delta.X,0,p.Z+delta.Z);
 if(nav.ContainsSegment(new(p.X,0,p.Z),new(t.X,0,t.Z))){target=t;break;}
}
Check(target is not null&&client.RequestRepeatedPath(target.Value),"start actual local movement");
var operation=moving.ActiveOperation!;
CloseRemote(client);Until(()=>client.Phase==MobileBootstrapPhase.Disconnected,client);
EmptyClient(client,"moving EOF");Until(()=>Peers()==0&&Selected()==0);
Check(moving.IsRetired&&!moving.TryComplete(operation)&&!registry.IsLive(liveHandle),"moving state callback/runtime retired");
Login(client);Select(client,true);
Check(!ReferenceEquals(moving,client.RepeatedPath)&&client.RepeatedPath!.CanClick,"fresh selection can move");
client.Disconnect();Until(()=>Peers()==0&&Selected()==0);

// Deliberately silent TCP endpoint leaves auth pending, then reconnect the SAME
// facade to the real host. This is a transport fixture, not an invented Host behavior.
var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
try
{
 Check(client.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"connect auth fixture");
 using var oldPeer=listener.AcceptTcpClient();
 client.SendControl(Op.AuthLogin,credentials);
 using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(5));
 Packet? authPacket=null;
 do {authPacket=FrameCodec.ReadAsync(oldPeer.GetStream(),timeout.Token).GetAwaiter().GetResult();}
 while(authPacket is not null&&authPacket.Opcode!=Op.AuthLogin);
 Check(authPacket?.Opcode==Op.AuthLogin&&Pending(client)==1,"real auth bytes pending");
 bool duplicateAuthRejected=false;
 try{client.SendControl(Op.AuthLogin,credentials);}catch(InvalidOperationException){duplicateAuthRejected=true;}
 Check(duplicateAuthRejected,"presentation facade rejects concurrent auth");
 long oldGeneration=client.ConnectionGeneration;
 client.Disconnect();EmptyClient(client,"auth pending cancel");
 Login(client);
 Check(client.ConnectionGeneration>oldGeneration&&Pending(client)==0,"new auth generation completes");
 oldPeer.Close(); // delayed old socket EOF cannot retire new login.
 client.Pump();Check(client.Phase==MobileBootstrapPhase.Authenticated,"old EOF cannot retire new auth");
}
finally{listener.Stop();}
// Repeated profile permits only one live runtime. A second selection must be
// rejected until the old owner leaves; its later EOF must not remove the new owner.
Select(client,true);var oldState=client.RepeatedPath!;
using var replacement=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,monotonicMilliseconds:()=>0);
Login(replacement);
var rejected=Call<ActionResult>(replacement,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=character});
Check(!rejected.Success&&rejected.Error=="mobile_bootstrap_character_unsupported","single runtime rejects concurrent selection");
Check(Call<ActionResult>(client,Op.CharacterLeave,new EmptyRequest()).Success,"old owner leaves but socket remains");
Select(replacement,true);
long newOwner=Owner(character);var replacementHandle=host.MobileAdmissionDiagnostics.Handle!;
client.Disconnect();Until(()=>Peers()==1);
Check(Selected()==1&&Owner(character)==newOwner&&registry.IsLive(replacementHandle),"old peer cleanup preserves new owner");
Check(oldState.IsRetired&&replacement.RepeatedPath!.CanClick,"replacement has fresh active state");
Check(Call<ActionResult>(replacement,Op.CharacterLeave,new EmptyRequest()).Success,"leave after replacement");
Check(Selected()==0,"leave frees reservation");
Check(Call<ActionResult>(replacement,Op.Logout,new EmptyRequest()).Success,"logout after leave");
Check(replacement.Phase==MobileBootstrapPhase.Connected&&Pending(replacement)==0,"logout clears auth pending");
Check(Call<AuthResult>(replacement,Op.AuthLogin,credentials).Success,"login again same socket");
Select(replacement,true);Check(replacement.RepeatedPath!.CanClick,"select after same-socket relogin");
// Existing writer boundary fault hook throws before Pong write. The separate
// writer suite owns actual partial-frame fault injection; this case establishes
// real Host role cleanup and subsequent login without another inbound packet.
var faultState=replacement.RepeatedPath!;
var faultHandle=host.MobileAdmissionDiagnostics.Handle!;
host.BeforeOutboundWriteForTest=(op,ct)=>op==Op.Pong
 ?Task.FromException(new IOException("injected_lifecycle_writer_fault")):Task.CompletedTask;
// Test-only direct transport probe: UI mode intentionally forbids manual Ping.
replacement.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();
Until(()=>replacement.Phase==MobileBootstrapPhase.Disconnected,replacement);
EmptyClient(replacement,"writer failure");
Until(()=>Peers()==0&&Selected()==0);
Check(faultState.IsRetired&&!registry.IsLive(faultHandle),"writer failure retires selected runtime");
host.BeforeOutboundWriteForTest=null;
Login(replacement);Select(replacement,true);
Check(replacement.RepeatedPath!.CanClick,"relogin after writer failure releases old character");
replacement.Disconnect();Until(()=>Peers()==0&&Selected()==0);
Console.WriteLine($"PASS {checks} real TCP lifecycle checks; no production changes; auth silence fixture explicitly synthetic.");
