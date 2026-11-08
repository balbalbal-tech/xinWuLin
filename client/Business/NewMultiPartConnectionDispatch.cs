using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Optional adapter for the existing GameConnection reader. Never reads a Stream
// or dequeues Incoming itself; the sole frontend Drain calls TryDispatch.
public sealed class NewMultiPartConnectionDispatch:IDisposable
{
 sealed record Flight(ushort Reply,long Sequence,string? Identity,TaskCompletionSource<byte[]> Completion);
 readonly GameConnection connection;readonly object? lobbyOwner;readonly int generation;readonly Func<bool> active;readonly object gate=new();
 Flight? flight;bool closed,joined,terminal;long sequence;
 public bool IsClosed{get{lock(gate)return closed||terminal;}}
 public bool IsBoundToLobby(object owner)=>lobbyOwner is not null&&ReferenceEquals(lobbyOwner,owner);
 public bool IsCurrentSession{get{lock(gate)return Current()&&!terminal;}}
 public NewMultiPartConnectionDispatch(GameConnection connection,Func<bool> active,object? lobbyTransportLease=null)
 {
  ArgumentNullException.ThrowIfNull(connection);ArgumentNullException.ThrowIfNull(active);
  var lease=connection.CaptureReceiveLease();if(!lease.CanDrain||!connection.Connected||!active()||!connection.TryClaimMultiPartDispatch(lease.Generation))throw new InvalidOperationException("multipart_dispatch_live_connection_required");
  this.connection=connection;this.active=active;lobbyOwner=lobbyTransportLease;generation=lease.Generation;
 }
 bool Current()=>!closed&&active()&&connection.Connected&&connection.IsReceiveGeneration(generation);
 void Retire(){closed=true;flight?.Completion.TrySetException(new IOException("multipart_dispatch_retired_resync_required"));flight=null;}
 public Task<byte[]> JoinAsync(NewMultiPartSelectionJoin request,CancellationToken stop)
  =>Exchange(new(NewMultiPartEquipmentTransport.Join,NewMultiPartEquipmentProtocol.EncodeJoin(request)),NewMultiPartEquipmentTransport.JoinReply,0,request.SessionIdentity,stop);
 public Task<byte[]> RequestAsync(NewMultiPartEquipmentRequest request,CancellationToken stop)
  =>Exchange(new(NewMultiPartEquipmentTransport.Request,NewMultiPartEquipmentProtocol.Encode(request)),NewMultiPartEquipmentTransport.Reply,request.RequestId,null,stop);
 async Task<byte[]> Exchange(Packet packet,ushort reply,long id,string? identity,CancellationToken stop)
 {
  Flight own;
  lock(gate)
  {
   if(!Current()){Retire();throw new IOException("multipart_dispatch_not_current");}
   if(terminal)throw new IOException("multipart_dispatch_terminal_reply");
   if(flight is not null)throw new InvalidOperationException("multipart_dispatch_one_request");
   if(identity is not null?joined:!joined||id<=sequence)throw new InvalidOperationException("multipart_dispatch_phase_or_sequence");
   own=flight=new(reply,id,identity,new(TaskCreationOptions.RunContinuationsAsynchronously));if(identity is null)sequence=id;
  }
  try
  {
   int written=-1;
   await connection.SendPacketForGenerationAsync(generation,packet,stop,outcome=>Interlocked.Exchange(ref written,(int)outcome));
   if(Volatile.Read(ref written)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted)throw new IOException("multipart_dispatch_write_unconfirmed");
   var bytes=await own.Completion.Task.WaitAsync(TimeSpan.FromSeconds(15),stop);
   lock(gate){if(!Current())throw new IOException("multipart_dispatch_response_retired");}
   lock(gate)if(ReferenceEquals(flight,own))flight=null;
   return bytes;
  }
  catch{lock(gate)Retire();throw;}
 }
 public bool TryDispatch(Packet packet)
 {
  ArgumentNullException.ThrowIfNull(packet);
  if(packet.Opcode is not(NewMultiPartEquipmentTransport.JoinReply or NewMultiPartEquipmentTransport.Reply))return false;
  lock(gate)
  {
   // A public diagnostic queue insertion, replay or old socket cannot mint provenance.
   if(!connection.WasReceivedInGeneration(packet,generation))return false;
   if(!Current()){Retire();return true;}
   var pending=flight;
   try
   {
    if(pending is null||pending.Completion.Task.IsCompleted||pending.Reply!=packet.Opcode)throw new InvalidDataException("multipart_dispatch_unsolicited_reply");
    if(pending.Identity is{} identity)
    {
     var value=NewMultiPartEquipmentProtocol.DecodeJoinReply(packet.Payload);
     if(value.SessionIdentity!=identity)throw new InvalidDataException("multipart_dispatch_join_identity");
     // Negative replies are delivered for explicit caller handling, never admitted as joined.
     joined=value.Code==NewMultiPartJoinCode.Accepted;terminal=!joined;
    }
    else
    {
     var value=NewMultiPartEquipmentProtocol.DecodeReply(packet.Payload);
     if(value.RequestId!=pending.Sequence)throw new InvalidDataException("multipart_dispatch_reply_sequence");
     terminal=value.Code is NewMultiPartReplyCode.Rejected or NewMultiPartReplyCode.OutcomeUnknown;
    }
    pending.Completion.TrySetResult(packet.Payload.ToArray());return true;
   }
   catch{Retire();return true;}
  }
 }
 public void Dispose(){lock(gate)Retire();}
}
