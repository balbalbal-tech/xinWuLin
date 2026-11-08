using System.Net;
using System.Text.Json;
using System.Net.Sockets;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}
async Task Bad(Func<Task> f,string n){try{await f();}catch(Exception e)when(e is IOException or InvalidDataException or InvalidOperationException or OperationCanceledException){Check(true,n);return;}throw new Exception("expected_rejection_"+n);}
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
// Formal client lobby state hands the single real socket to the equipment state once.
async Task<(NewNamedLobbyWireClient lobby,object lease,NewNamedLobbyHandoff handoff)> LobbySelected(TcpClient server)
{
 object lease=new();var writes=new List<Task>();var lobby=new NewNamedLobbyWireClient((owner,r)=>{Check(ReferenceEquals(owner,lease),"lobby_write_bound_to_owner");writes.Add(connection.SendPacketAsync(new Packet(NewOrdinaryCharacterLobbyProtocol.Request,JsonSerializer.SerializeToUtf8Bytes(r,NewConfiguredWorldContract.Json)),stop.Token));});
 string session=Guid.NewGuid().ToString("N");var listing=new NewCharacterDirectoryListing(selection.DirectoryId,1,[selection.Character]);
 async Task Admit(NewCharacterLobbyResult result)
 {
  await FrameCodec.WriteJsonAsync(server.GetStream(),NewOrdinaryCharacterLobbyProtocol.Result,result,stop.Token);await Until(()=>!connection.Incoming.IsEmpty);
  ConnectionReceiveDispatcher.Drain(connection,()=>true,p=>Check(p.Opcode==NewOrdinaryCharacterLobbyProtocol.Result&&lobby.Admit(lease,p.Payload),"actual_lobby_reply_admitted_on_single_reader"),()=>throw new IOException());
 }
 lobby.Authenticate(lease,new string('f',64));await Task.WhenAll(writes);var authPacket=await FrameCodec.ReadAsync(server.GetStream(),stop.Token);var auth=NewOrdinaryCharacterLobbyProtocol.Decode(authPacket!.Payload);
 await Admit(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,auth.RequestId,auth.Operation,true,"authenticated",session,listing));
 lobby.State.Selector.RequestSelect(lobby.State.Selector.Current!,selection.Character.SlotId);await Task.WhenAll(writes);var selectPacket=await FrameCodec.ReadAsync(server.GetStream(),stop.Token);var select=NewOrdinaryCharacterLobbyProtocol.Decode(selectPacket!.Payload);
 await Admit(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,select.RequestId,select.Operation,true,"selected_awaiting_gameplay_join",session,Selection:selection));
 return(lobby,lease,lobby.AwaitingGameplay!);
}
var(fourth,peer4)=await Open(connection);using var listener4=fourth;using var scope4=peer4;var(lobby,owner,handoff)=await LobbySelected(peer4);using var bridgeDispatch=new NewMultiPartConnectionDispatch(connection,()=>true,owner);
await Bad(()=>NewMultiPartSelectedClient.JoinLobbyDispatchedAsync(lobby,new object(),handoff,bridgeDispatch,identity,stop.Token),"bridge_rejects_foreign_transport_binding_before_consuming");
var bridge=NewMultiPartSelectedClient.JoinLobbyDispatchedAsync(lobby,owner,handoff,bridgeDispatch,identity,stop.Token);
var bridgePacket=await FrameCodec.ReadAsync(peer4.GetStream(),stop.Token);Check(bridgePacket?.Opcode==NewMultiPartEquipmentTransport.Join&&NewMultiPartEquipmentProtocol.DecodeJoin(bridgePacket.Payload).SelectionId==handoff.SelectionId,"bridge_sends_exact_handoff_join_once");
await Bad(()=>NewMultiPartSelectedClient.JoinLobbyDispatchedAsync(lobby,owner,handoff,bridgeDispatch,identity,stop.Token),"duplicate_bridge_call_cannot_resend_or_retire_first");
Check(!peer4.GetStream().DataAvailable&&!bridgeDispatch.IsClosed,"duplicate_bridge_has_no_network_or_retirement_effect");
await FrameCodec.WriteAsync(peer4.GetStream(),NewMultiPartEquipmentTransport.JoinReply,Joined(),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,bridgeDispatch);using var bridgeClient=await bridge;
Check(lobby.EnteredMultiPart&&!lobby.EnteredWorld&&bridgeClient.State?.CharacterId==handoff.Character.CharacterId,"lobby_and_state_admitted_once_without_normal_world_capabilities");
Check(!peer4.GetStream().DataAvailable,"state_creation_does_not_issue_second_join");
await Bad(()=>NewMultiPartSelectedClient.JoinLobbyDispatchedAsync(lobby,owner,handoff,bridgeDispatch,identity,stop.Token),"consumed_handoff_cannot_create_second_state");Check(!bridgeClient.IsClosed&&!peer4.GetStream().DataAvailable,"duplicate_after_success_does_not_retire_live_client");
lobby.Disconnect(owner);bridgeClient.Dispose();Check(bridgeDispatch.IsClosed,"bridge_client_disposal_retires_transport_adapter");
// A newer lobby retirement between send and reply must not publish a new client.
var(fifth,peer5)=await Open(connection);using var listener5=fifth;using var scope5=peer5;var(lateLobby,lateOwner,lateHandoff)=await LobbySelected(peer5);using var lateDispatch=new NewMultiPartConnectionDispatch(connection,()=>true,lateOwner);
var lateBridge=NewMultiPartSelectedClient.JoinLobbyDispatchedAsync(lateLobby,lateOwner,lateHandoff,lateDispatch,identity,stop.Token);_=await FrameCodec.ReadAsync(peer5.GetStream(),stop.Token);lateLobby.Disconnect(lateOwner);
await FrameCodec.WriteAsync(peer5.GetStream(),NewMultiPartEquipmentTransport.JoinReply,Joined(),stop.Token);await Until(()=>!connection.Incoming.IsEmpty);Drain(connection,lateDispatch);
await Bad(async()=>_=await lateBridge,"late_join_after_lobby_retirement_cannot_publish_state");Check(lateDispatch.IsClosed&&!lateLobby.EnteredMultiPart,"late_bridge_retires_only_old_owner");
Console.WriteLine($"MULTIPART_CONNECTION_DISPATCH {checks} PASS; real loopback GameConnection reader and dispatch, no Host/GameUi activation");
