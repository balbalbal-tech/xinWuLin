using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
async Task Bad(Func<Task> f,string n){try{await f();}catch(Exception e)when(e is IOException or InvalidOperationException or OperationCanceledException){Check(true,n);return;}throw new Exception("expected_rejection_"+n);}
async Task Until(Func<bool> test){for(int i=0;i<2000;i++){if(test())return;await Task.Delay(1);}throw new TimeoutException("test_wait");}
async Task<(TcpListener listener,TcpClient peer)> Open(GameConnection c){var l=new TcpListener(IPAddress.Loopback,0);l.Start();var accept=l.AcceptTcpClientAsync();Check(await c.ConnectAsync("127.0.0.1",((IPEndPoint)l.LocalEndpoint).Port),"actual_connection_open");return(l,await accept);}
string identity=new('a',64);NewMultiPartSelectionJoin Join()=>new(1,NewMultiPartEquipmentProtocol.Mode,identity,Guid.NewGuid().ToString("N"));
byte[] Joined()=>NewMultiPartEquipmentProtocol.EncodeJoinReply(new(1,NewMultiPartEquipmentProtocol.Mode,NewMultiPartJoinCode.Accepted,identity,new("owner",1,25,1,1,1,new string('c',64),null)));
NewMultiPartEquipmentRequest Cancel(long n)=>new(1,NewMultiPartEquipmentProtocol.Mode,n,NewMultiPartOperation.Cancel,NewMultiPartAction.None,-1,"","",0,Guid.Empty);
byte[] Cancelled(long n)=>NewMultiPartEquipmentProtocol.EncodeReply(new(1,NewMultiPartEquipmentProtocol.Mode,n,NewMultiPartReplyCode.Cancelled,Guid.Empty,0,null));
void Drain(GameConnection c,NewMultiPartConnectionDispatch d)=>ConnectionReceiveDispatcher.Drain(c,()=>true,p=>{Check(d.TryDispatch(p),"sole_drain_routes_received_packet");},()=>throw new IOException("unexpected_close"));
using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(15));
using var connection=new GameConnection();var(first,peer)=await Open(connection);using var peerScope=peer;using var listenerScope=first;
int firstGeneration=connection.CaptureReceiveLease().Generation;
using var dispatch=new NewMultiPartConnectionDispatch(connection,()=>true);
await Bad(()=>{using var duplicate=new NewMultiPartConnectionDispatch(connection,()=>true);return Task.CompletedTask;},"only_one_dispatch_owner_per_socket_generation");
var join=dispatch.JoinAsync(Join(),stop.Token);var onWire=await FrameCodec.ReadAsync(peer.GetStream(),stop.Token);Check(onWire?.Opcode==NewMultiPartEquipmentTransport.Join,"join_written_by_actual_connection");
await Bad(()=>dispatch.JoinAsync(Join(),stop.Token),"second_request_rejected");
Check(!dispatch.TryDispatch(new Packet(NewMultiPartEquipmentTransport.JoinReply,Joined())),"fabricated_packet_cannot_mint_receive_stamp");
await FrameCodec.WriteAsync(peer.GetStream(),NewMultiPartEquipmentTransport.JoinReply,Joined(),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);
Packet? captured=null;ConnectionReceiveDispatcher.Drain(connection,()=>true,p=>{captured=p;Check(dispatch.TryDispatch(p),"actual_join_stamp_admitted");},()=>throw new IOException());
Check(NewMultiPartEquipmentProtocol.DecodeJoinReply(await join).Code==NewMultiPartJoinCode.Accepted,"join_reply_delivered_without_second_reader");
var cancel=dispatch.RequestAsync(Cancel(1),stop.Token);var request=await FrameCodec.ReadAsync(peer.GetStream(),stop.Token);Check(NewMultiPartEquipmentProtocol.Decode(request!.Payload).RequestId==1,"strict_command_sent");
await FrameCodec.WriteAsync(peer.GetStream(),NewMultiPartEquipmentTransport.Reply,Cancelled(1),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,dispatch);Check(NewMultiPartEquipmentProtocol.DecodeReply(await cancel).RequestId==1,"matching_reply_delivered");
await Bad(()=>dispatch.RequestAsync(Cancel(1),stop.Token),"request_id_not_reused");
var wrong=dispatch.RequestAsync(Cancel(2),stop.Token);_=await FrameCodec.ReadAsync(peer.GetStream(),stop.Token);await FrameCodec.WriteAsync(peer.GetStream(),NewMultiPartEquipmentTransport.Reply,Cancelled(99),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,dispatch);await Bad(async()=>_=await wrong,"wrong_reply_retires_pending");Check(dispatch.IsClosed,"protocol_fault_closed");
var(second,peer2)=await Open(connection);using var listener2=second;using var scope2=peer2;
using var fresh=new NewMultiPartConnectionDispatch(connection,()=>true);
Check(!fresh.TryDispatch(captured!),"old_received_packet_cannot_cross_reconnect");
await Bad(()=>dispatch.RequestAsync(Cancel(3),stop.Token),"old_adapter_cannot_send_on_new_socket");Check(!peer2.GetStream().DataAvailable,"old_adapter_emitted_no_new_socket_bytes");
GameConnection.BinaryWriteOutcome? oldWrite=null;await connection.SendPacketForGenerationAsync(firstGeneration,new Packet(NewMultiPartEquipmentTransport.Request,NewMultiPartEquipmentProtocol.Encode(Cancel(3))),stop.Token,o=>oldWrite=o);
Check(oldWrite==GameConnection.BinaryWriteOutcome.NotConnected&&!peer2.GetStream().DataAvailable,"generation_check_and_write_admission_reject_old_owner");
var freshJoin=fresh.JoinAsync(Join(),stop.Token);_=await FrameCodec.ReadAsync(peer2.GetStream(),stop.Token);await FrameCodec.WriteAsync(peer2.GetStream(),NewMultiPartEquipmentTransport.JoinReply,Joined(),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,fresh);_=await freshJoin;
using var cancelToken=new CancellationTokenSource();var pending=fresh.RequestAsync(Cancel(1),cancelToken.Token);_=await FrameCodec.ReadAsync(peer2.GetStream(),stop.Token);cancelToken.Cancel();await Bad(async()=>_=await pending,"cancellation_retires_pending_no_retry");Check(fresh.IsClosed&&connection.Connected,"adapter_retirement_does_not_close_replacement_transport");
await FrameCodec.WriteAsync(peer2.GetStream(),NewMultiPartEquipmentTransport.Reply,Cancelled(1),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,fresh);Check(fresh.IsClosed,"late_reply_does_not_revive_adapter");
// The same client state machine must preserve explicit Unknown through a terminal dispatcher.
var(third,peer3)=await Open(connection);using var listener3=third;using var scope3=peer3;using var stateDispatch=new NewMultiPartConnectionDispatch(connection,()=>true);
var selection=new NewCharacterLobbySelectionResult(Guid.NewGuid().ToString("N"),Guid.NewGuid().ToString("N"),1,new(Guid.NewGuid().ToString("N"),"owner","角色",1,NewOrdinaryCharacterDirectoryContract.NamePolicyId));
var clientJoin=NewMultiPartSelectedClient.JoinDispatchedAsync(stateDispatch,selection,identity,stop.Token);
_=await FrameCodec.ReadAsync(peer3.GetStream(),stop.Token);await FrameCodec.WriteAsync(peer3.GetStream(),NewMultiPartEquipmentTransport.JoinReply,Joined(),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,stateDispatch);using var stateClient=await clientJoin;
Check(stateClient.State?.CharacterId=="owner"&&!stateClient.IsClosed,"shared_state_adopts_dispatched_join");
var unknown=stateClient.CancelAsync(stop.Token);_=await FrameCodec.ReadAsync(peer3.GetStream(),stop.Token);
await FrameCodec.WriteAsync(peer3.GetStream(),NewMultiPartEquipmentTransport.Reply,NewMultiPartEquipmentProtocol.EncodeReply(new(1,NewMultiPartEquipmentProtocol.Mode,1,NewMultiPartReplyCode.OutcomeUnknown,Guid.Empty,0,null)),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,stateDispatch);
Check(!await unknown&&stateClient.OutcomeUnknown&&stateClient.NeedsResync&&stateClient.State is null&&stateClient.IsClosed,"explicit_unknown_survives_terminal_dispatch_without_false_success");
Check(!stateClient.CanConfirm,"retired_dispatched_state_cannot_confirm");
Console.WriteLine($"MULTIPART_CONNECTION_DISPATCH {checks} PASS; real loopback GameConnection reader and dispatch, no Host/GameUi activation");
