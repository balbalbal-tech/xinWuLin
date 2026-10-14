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
string navPath=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
var nav=MobileOnePathState.LoadNavigation(navPath);
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string save=Path.Combine(output,"save");
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);
var clock=new TestClock();
var options=new BusinessServerOptions(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,
 AdventureNavigationPath:navPath,MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission));
await using var host=new BusinessServer(options,clock);
await host.StartAsync();
// Keep facade/state access on this synchronous owner thread after setup.
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,monotonicMilliseconds:()=>0);
var credentials=new AuthRequest{Username="d"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")};
object gate=Field(host,"_gate");
int Selected(){lock(gate)return ((IDictionary)Field(host,"_selected")).Count;}
int Peers(){lock(gate)return ((IDictionary)Field(host,"_peers")).Count;}
NewMobileRuntimeRegistry registry=(NewMobileRuntimeRegistry)Field(host,"_mobileRegistry");
void Connect(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect real host");}
void Login(MobileBootstrapClient c){Connect(c);Check(Call<AuthResult>(c,Op.AuthLogin,credentials).Success,"relogin");}
Connect(client);Check(Call<AuthResult>(client,Op.AuthRegister,credentials).Success,"register");
var created=Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{
 CreationId=Guid.NewGuid().ToString("N"),Name="接收压力",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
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
 Until(()=>{lock(gate)return (bool)Field(Field(CurrentPeer(),"MobileWorld"),"SpeedReady");});
}
object CurrentPeer(){lock(gate)return ((IDictionary)Field(host,"_peers")).Values.Cast<object>().Single();}
void ServerSend(ushort opcode,byte[] payload)
{
 lock(gate)
 {
  object peer=CurrentPeer();peer.GetType().GetMethod("Enqueue",BindingFlags.NonPublic|BindingFlags.Instance)!.Invoke(peer,[FrameCodec.Encode(opcode,payload),false,false,false]);
 }
}
// The real server's bounded serialized writer carries these explicitly synthetic
// application bytes. Pump is deliberately paused; the transport must bound all
// opcodes before any JSON/binary decoding and retire the scope before replaying them.
Select(client,true);var prior=client.RepeatedPath!;var priorHandle=host.MobileAdmissionDiagnostics.Handle!;
while(client.Connection.Incoming.TryDequeue(out _)){} // only setup leftovers; no pressure data yet
for(int i=0;i<512;i++)
{
 ushort op=i%2==0?Op.Pong:(ushort)49;
 byte[] payload=i%32==0?new byte[FrameCodec.MaxPayload]:[(byte)'{'];
 ServerSend(op,payload);
 int expected=i+1;Until(()=>client.Connection.Incoming.Count==expected);
}
Check(client.Connection.Connected&&client.Connection.Incoming.Count==512,"exact raw512 accepted regardless of JSON/binary syntax");
var retained=client.Connection.Incoming.ToArray();
Check(retained.Select((p,i)=>p.Opcode==(i%2==0?Op.Pong:(ushort)49)).All(v=>v),"mixed raw transport FIFO preserved");
Check(retained.Where((p,i)=>i%32==0).All(p=>p.Payload.Length==FrameCodec.MaxPayload),"maximum-sized frames share existing packet-count bound");
ServerSend(Op.Pong,[(byte)'{']);
Until(()=>!client.Connection.Connected&&client.Connection.CloseReason=="receive_queue_full"&&!client.Connection.Notices.IsEmpty);
Check(client.Connection.ReceiveQueuePeak==512&&client.Connection.Incoming.Count==512,"513th packet cannot increase raw bound");
client.Pump();
Check(client.Phase==MobileBootstrapPhase.Disconnected&&client.Failure.Length==0,"overflow notice wins over queued malformed application packets");
Check(prior.IsRetired&&client.RepeatedPath is null&&client.Objects.Count==0&&client.Connection.Incoming.IsEmpty&&client.ControlReplies.IsEmpty,"overflow pump clears raw/control/world ownership");
Until(()=>Peers()==0&&Selected()==0);Check(!registry.IsLive(priorHandle),"overflow remote EOF retires server runtime");

// Existing 60-per-1000ms host admission is shared by binary and JSON input. Use
// valid duplicate45 (existing no-republish policy), not new gameplay commands.
foreach(string mode in new[]{"json","binary","mixed"})
{
 Login(client);Select(client,true);var handle=host.MobileAdmissionDiagnostics.Handle!;
 var seen=new System.Collections.Concurrent.ConcurrentQueue<ushort>();
 host.BeforeHandle=p=>seen.Enqueue(p.Opcode);clock.Advance(1000);
 for(int i=0;i<60;i++)
 {
  bool binary=mode=="binary"||mode=="mixed"&&i%2==0;
  if(binary)client.Connection.SendPacketAsync(new(45,[])).GetAwaiter().GetResult();
  else client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();
 }
 Until(()=>seen.Count==60);lock(gate){Check(Selected()==1&&registry.IsLive(handle),mode+" exact60 leaves live authority");}
 Check(seen.ToArray().Select((op,i)=>op==((mode=="binary"||mode=="mixed"&&i%2==0)?45:Op.Ping)).All(v=>v),mode+" host dispatch FIFO");
 clock.Advance(999);
 // The rejected 61st frame is deliberately malformed binary/JSON. It must not
 // reach either decoder or BeforeHandle, and must retire the selected lifetime.
 client.Connection.SendPacketAsync(mode=="binary"?new(Op.Ping,[(byte)'{']):new(45,[1])).GetAwaiter().GetResult();
 Until(()=>Peers()==0&&Selected()==0);
 Check(seen.Count==60&&!registry.IsLive(handle),mode+" 61st bypasses both parsers and retires runtime");
 Until(()=>client.Phase==MobileBootstrapPhase.Disconnected,client);Check(client.Phase==MobileBootstrapPhase.Disconnected,mode+" client observes server rate closure");host.BeforeHandle=null;
}
// Exact window boundary resets, rather than permanently poisoning a peer.
Login(client);Select(client,true);clock.Advance(1000);
var resetSeen=new System.Collections.Concurrent.ConcurrentQueue<ushort>();host.BeforeHandle=p=>resetSeen.Enqueue(p.Opcode);
for(int i=0;i<60;i++)client.Connection.SendPacketAsync(new(45,[])).GetAwaiter().GetResult();
Until(()=>resetSeen.Count==60);clock.Advance(999);
// No new packet at999: advance to the exact1000 boundary and accept a fresh60.
clock.Advance(1);
for(int i=0;i<60;i++)client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();
Until(()=>resetSeen.Count==120);lock(gate){Check(Selected()==1,"exact1000ms resets shared receive admission");}
host.BeforeHandle=null;client.Disconnect();Until(()=>Peers()==0&&Selected()==0);

// Correlated replies can drain the raw queue indefinitely without a consumer of
// ControlReplies. Its separate existing64 cap must still fail closed on65.
Login(client);clock.Advance(1000);
for(int i=0;i<64;i++)
{
 if(i==32)clock.Advance(1000);
 client.SendControl(Op.CharacterList,new EmptyRequest());
 int expected=i+1;Until(()=>client.ControlReplies.Count==expected,client);
}
Check(client.ControlReplies.Count==64&&client.Phase==MobileBootstrapPhase.Authenticated,"typed reply64 accepted");
client.SendControl(Op.CharacterList,new EmptyRequest());Until(()=>client.Phase==MobileBootstrapPhase.Failed,client);
Check(client.Failure=="mobile_control_reply_capacity"&&client.ControlReplies.IsEmpty&&client.Connection.Incoming.IsEmpty,"typed reply65 fails closed and clears queues");
Until(()=>Peers()==0&&Selected()==0);
Console.WriteLine($"PASS ReceivePressure: {checks} checks; real Host/TCP mixed receive pressure, existing bounds unchanged; no GS executable run");
