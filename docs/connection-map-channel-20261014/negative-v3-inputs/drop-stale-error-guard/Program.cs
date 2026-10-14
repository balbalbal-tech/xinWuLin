using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
var passed=new List<string>();
void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);passed.Add(name);Console.WriteLine("PASS "+name);}
void Until(Func<bool> test,MobileBootstrapClient? c=null){long end=Environment.TickCount64+15000;while(true){c?.Pump();if(test())return;if(Environment.TickCount64>end)throw new TimeoutException(c?.Failure);Thread.Sleep(1);}}
object Field(object o,string n)=>o.GetType().GetField(n,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(o)!;
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},c);return value!;}
// Installed runtime check for the reader's dispose-before-notice window.
// These getters are diagnostic state only; cancellation remains authoritative.
for(int race=0;race<128;race++){
 using var tcp=new TcpClient();using var start=new ManualResetEventSlim(false);
 var disposer=Task.Run(()=>{start.Wait();tcp.Dispose();});start.Set();
 for(int read=0;read<1024;read++)_ = tcp.Connected;
 disposer.GetAwaiter().GetResult();Check(!tcp.Connected,"disposed TcpClient getter safe "+race);
}
File.WriteAllText(Path.Combine(output,"runtime-getters.json"),JsonSerializer.Serialize(new{
 runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
 assembly=typeof(TcpClient).Assembly.Location,
 tcpClientGetterIl=Convert.ToHexString(typeof(TcpClient).GetProperty("Client")!.GetMethod!.GetMethodBody()!.GetILAsByteArray()!),
 tcpConnectedGetterIl=Convert.ToHexString(typeof(TcpClient).GetProperty("Connected")!.GetMethod!.GetMethodBody()!.GetILAsByteArray()!),
 socketConnectedGetterIl=Convert.ToHexString(typeof(Socket).GetProperty("Connected")!.GetMethod!.GetMethodBody()!.GetILAsByteArray()!)}));
string nav=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotStaticBootstrap);
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:nav,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotStaticBootstrap,EnableOwnerHpAdmission:true));
var host=new BusinessServer(options);host.StartAsync().GetAwaiter().GetResult();
object gate=Field(host,"_gate");
int Peers(){lock(gate)return ((IDictionary)Field(host,"_peers")).Count;}
TcpClient Peer(){lock(gate)return (TcpClient)Field(((IDictionary)Field(host,"_peers")).Values.Cast<object>().Single(),"Client");}
uint Enter(MobileBootstrapClient c,bool ready=true){
 Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"real host connect");
 Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="rx"+Guid.NewGuid().ToString("N")[..14],Password=Guid.NewGuid().ToString("N")}).Success,"real registration");
 var made=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="通道测试"+Guid.NewGuid().ToString("N")[..6],AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(made.Accepted&&made.Saved,"real fixture creation");
 Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=made.CharacterId}).Success,"real selection");
 Until(()=>c.Phase==MobileBootstrapPhase.Loading,c);if(!ready)return made.CharacterId;Check(c.CompleteMapLoad(c.ScopeEpoch),"real45 load finish");Until(()=>c.HeroAttributes is not null&&c.Objects.Count==2,c);return made.CharacterId;
}
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true)){
 Enter(c,ready:false);long retiredScope=c.ScopeEpoch;
 Check(c.Phase==MobileBootstrapPhase.Loading&&c.LoadingMap is not null,"loading owner established before45");
 Peer().Client.Shutdown(SocketShutdown.Both);Until(()=>!c.Connection.Notices.IsEmpty);c.Pump();
 Check(c.Phase==MobileBootstrapPhase.Disconnected&&c.LoadingMap is null&&c.Presentation.Map is null,"loading EOF retires map before presentation callback");
 Check(!c.CompleteMapLoad(retiredScope),"retired loading completion cannot send45");
 Until(()=>Peers()==0);
}
foreach(string fault in new[]{"eof","invalid-header","truncated-body"})
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true)){
 uint id=Enter(c);var attr=c.HeroAttributes!;var peer=Peer();int callbacks=0;
 c.Pump();Check(c.Phase==MobileBootstrapPhase.InMap&&attr.Active,"idle live queue retains map "+fault);
 host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(id),75);
 host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(id),66);
 Until(()=>c.Connection.Incoming.Count>=2);Check(attr.AppliedMessages==0,"two complete real85 frames await Pump "+fault);
 attr.PropertyChanged+=_=>{
  callbacks++;
  if(callbacks!=1)return;
  Check(attr.ReadRaw(3)==75,"first admitted write prefix "+fault);
  // Test-only transport faults, after both Host85 writes completed. No new wire
  // command, production test hook or concurrent frame writer is introduced.
  if(fault=="invalid-header")peer.GetStream().Write(Convert.FromHexString("00000000"));
  if(fault=="truncated-body")peer.GetStream().Write(Convert.FromHexString("0800550001"));
  if(fault!="invalid-header")peer.Client.Shutdown(SocketShutdown.Both);
  Until(()=>!c.Connection.Notices.IsEmpty);
  Check(!c.Connection.Connected,"transport cancellation precedes next dispatch "+fault);
 };
 c.Pump();
 Check(callbacks==1&&attr.AppliedMessages==1,"closed transport forbids second queued packet "+fault);
 Check(c.Phase==MobileBootstrapPhase.Disconnected&&!attr.Active&&c.HeroAttributes is null&&c.Presentation.Hero is null,"same Pump retires old map "+fault);
 Check(c.Connection.Incoming.IsEmpty&&c.ControlReplies.IsEmpty,"retirement clears remaining packets and replies "+fault);
 Until(()=>Peers()==0);
}
foreach(string replacementError in new[]{"none","invalid-operation","invalid-data"})
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true)){
 uint id=Enter(c);var attr=c.HeroAttributes!;long oldGeneration=c.ConnectionGeneration;ulong oldPrefix=0;
 using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();TcpClient? replacement=null;
 attr.PropertyChanged+=_=>{
  oldPrefix=attr.ReadRaw(3);
  var accept=listener.AcceptTcpClientAsync();
  Check(c.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"callback replacement connects");
  replacement=accept.GetAwaiter().GetResult();
  FrameCodec.WriteAsync(replacement.GetStream(),65000,Array.Empty<byte>()).GetAwaiter().GetResult();
  Until(()=>c.Connection.Incoming.Count==1);
  if(replacementError=="invalid-operation")throw new InvalidOperationException("retired_callback_error");
  if(replacementError=="invalid-data")throw new InvalidDataException("retired_callback_error");
 };
 host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(id),75);Until(()=>c.Connection.Incoming.Count==1);c.Pump();
 Check(c.ConnectionGeneration>oldGeneration&&c.Phase==MobileBootstrapPhase.Connected&&c.Connection.Connected,"old Pump does not retire replacement "+replacementError);
 Check(oldPrefix==75&&attr.AppliedMessages==(replacementError=="none"?1:0),"replacement callback prefix and normal-count boundary "+replacementError);
 Check(c.Connection.Incoming.Count==1&&!c.ObservedOpcodes.Contains((ushort)65000),"old Pump does not consume replacement queue");
 Check(!attr.Active&&c.Presentation.Hero is null,"replacement keeps old creation retired");
 c.Pump();Check(c.Phase==MobileBootstrapPhase.Failed&&c.Failure=="mobile_profile_forbids_world_opcode","next Pump still rejects unknown packet");
 replacement!.Dispose();Until(()=>Peers()==0);
}
foreach(string sameError in new[]{"invalid-operation","invalid-data"})
using(var c=new MobileBootstrapClient(requireGodotPresentation:true,enableOwnerHpAdmission:true)){
 uint id=Enter(c);var attr=c.HeroAttributes!;ulong prefix=0;
 attr.PropertyChanged+=_=>{prefix=attr.ReadRaw(3);if(sameError=="invalid-operation")throw new InvalidOperationException("current_callback_error");throw new InvalidDataException("current_callback_error");};
 host.RunOwnerHpAdmissionFixture(host.CaptureOwnerHpAdmission(id),75);Until(()=>c.Connection.Incoming.Count==1);c.Pump();
 Check(prefix==75&&attr.AppliedMessages==0,"same-owner exception preserves prefix without success count "+sameError);
 Check(c.Phase==MobileBootstrapPhase.Failed&&c.Failure=="current_callback_error"&&!c.Connection.Connected&&!attr.Active,"same-owner callback exception still fails closed "+sameError);
 Until(()=>Peers()==0);
}
host.DisposeAsync().AsTask().GetAwaiter().GetResult();
// Transport packet-boundary checks use real loopback sockets and no facade mutation.
using(var listener=new TcpListener(IPAddress.Loopback,0)){
 listener.Start();using var c=new GameConnection();var accept=listener.AcceptTcpClientAsync();
 Check(c.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(),"raw boundary connect");using var peer=accept.GetAwaiter().GetResult();
 Check(c.TakeIncoming(out var empty)==ReceiveQueueStatus.Empty&&empty is null,"empty live transport is not closed");
 byte[] frame=FrameCodec.Encode(44,new byte[]{1,2,3,4});peer.GetStream().Write(frame.AsSpan(0,3));
 Check(c.TakeIncoming(out empty)==ReceiveQueueStatus.Empty,"partial header never dispatches");
 peer.GetStream().Write(frame.AsSpan(3,2));Check(c.TakeIncoming(out empty)==ReceiveQueueStatus.Empty,"partial payload never dispatches");
 peer.GetStream().Write(frame.AsSpan(5));peer.GetStream().Write(FrameCodec.Encode(42,new byte[]{5,6}));Until(()=>c.Incoming.Count==2);
 Check(c.TakeIncoming(out var first)==ReceiveQueueStatus.Packet&&first!.Opcode==44&&first.Payload.SequenceEqual(new byte[]{1,2,3,4}),"fragmented frame reassembles exactly");
 Check(c.TakeIncoming(out var second)==ReceiveQueueStatus.Packet&&second!.Opcode==42&&second.Payload.SequenceEqual(new byte[]{5,6}),"following frame remains FIFO");
 peer.Client.Shutdown(SocketShutdown.Both);Until(()=>!c.Notices.IsEmpty);
 Check(c.TakeIncoming(out empty)==ReceiveQueueStatus.Closed&&empty is null,"EOF makes packet admission closed");
 c.Disconnect(false);Check(c.TakeIncoming(out empty)==ReceiveQueueStatus.Closed,"local retirement remains closed");
}
File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks=passed.Count,passed},new JsonSerializerOptions{WriteIndented=true}));
