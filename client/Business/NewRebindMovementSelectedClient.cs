using System.Net.Security;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Movement-only reader after explicit directory selection. It never opens a
// socket, starts a task reader, predicts authoritative pose or retries a write.
internal sealed class NewRebindMovementSelectedClient:IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> readers=new();readonly SslStream stream;readonly Func<bool> active;readonly SemaphoreSlim serial=new(1,1);readonly string identity,nonce;
 NewRebindMovementReply current;long sequence;int closed;
 NewRebindMovementSelectedClient(SslStream stream,Func<bool> active,NewRebindMovementReply ready){this.stream=stream;this.active=active;identity=ready.Identity;nonce=ready.Nonce;current=ready;}
 internal static async Task<NewRebindMovementSelectedClient> OpenAsync(SslStream stream,string identity,string selectionId,Func<bool> active,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(active);lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("movement_client_reader_claimed");readers.Add(stream,new());}
  try
  {
   if(!stream.IsAuthenticated||!stream.IsEncrypted||stream.IsServer||!active())throw new InvalidOperationException("movement_client_tls_owner");
   using var deadline=Deadline(stop);await FrameCodec.WriteAsync(stream,NewRebindMovementProtocol.Join,NewRebindMovementProtocol.Encode(new NewRebindMovementJoin(1,NewRebindMovementProtocol.Mode,identity,selectionId)),deadline.Token);
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);if(!active()||frame?.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("movement_ready_opcode");
   var ready=NewRebindMovementProtocol.DecodeReply(frame.Payload);if(ready.Identity!=identity||ready.Code!=NewRebindMovementCode.Ready||ready.RequestId!=0)throw new InvalidDataException("movement_ready_scope");return new(stream,active,ready);
  }
  catch{stream.Dispose();throw;}
 }
 internal NewRebindMovementReply Current{get{Require();return current;}}
 internal Task<NewRebindMovementReply> DestinationAsync(NewRebindMovementReply expected,double x,double z,CancellationToken stop)=>Request(expected,NewRebindMovementOperation.Destination,x,z,stop);
 internal Task<NewRebindMovementReply> AdvanceAsync(NewRebindMovementReply expected,CancellationToken stop)=>Request(expected,NewRebindMovementOperation.Advance,0,0,stop);
 internal Task<NewRebindMovementReply> StopAsync(NewRebindMovementReply expected,CancellationToken stop)=>Request(expected,NewRebindMovementOperation.Stop,0,0,stop);
 internal Task<NewRebindMovementReply> ReadAsync(NewRebindMovementReply expected,CancellationToken stop)=>Request(expected,NewRebindMovementOperation.Read,0,0,stop);
 async Task<NewRebindMovementReply> Request(NewRebindMovementReply expected,NewRebindMovementOperation operation,double x,double z,CancellationToken stop)
 {
  await serial.WaitAsync(stop);
  try
  {
   Require();if(!ReferenceEquals(current,expected))throw new StaleIntentException();var before=current.State!;long id=checked(++sequence);
   var request=new NewRebindMovementRequest(1,NewRebindMovementProtocol.Mode,identity,nonce,id,operation,before.StoreRevision,before.RootSha256,x,z);
   using var deadline=Deadline(stop);await FrameCodec.WriteAsync(stream,NewRebindMovementProtocol.Request,NewRebindMovementProtocol.Encode(request),deadline.Token);
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);Require();if(frame?.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("movement_reply_opcode");
   var reply=NewRebindMovementProtocol.DecodeReply(frame.Payload);if(reply.Identity!=identity||reply.Nonce!=nonce||reply.RequestId!=id)throw new InvalidDataException("movement_reply_scope");
   if(reply.Code==NewRebindMovementCode.OutcomeUnknown){Dispose();return reply;}
   var after=reply.State!;if(after.CharacterId!=before.CharacterId||after.Connection!=before.Connection||after.Map!=before.Map||after.Epoch!=before.Epoch||after.StoreRevision<before.StoreRevision||after.WorldRevision<before.WorldRevision||after.StoreRevision==before.StoreRevision&&after.RootSha256!=before.RootSha256)throw new InvalidDataException("movement_reply_root");
   bool admitted=reply.Code==NewRebindMovementCode.Rejected||(operation switch{
    NewRebindMovementOperation.Destination=>reply.Code==NewRebindMovementCode.Planned,
    NewRebindMovementOperation.Advance=>reply.Code is NewRebindMovementCode.Advanced or NewRebindMovementCode.State,
    NewRebindMovementOperation.Stop=>reply.Code==NewRebindMovementCode.Stopped,
    NewRebindMovementOperation.Read=>reply.Code==NewRebindMovementCode.State,_=>false});
   if(!admitted||reply.Code==NewRebindMovementCode.Advanced&&(after.StoreRevision<=before.StoreRevision||after.WorldRevision<=before.WorldRevision))throw new InvalidDataException("movement_reply_operation");
   current=reply;return reply;
  }
  catch(StaleIntentException){throw;}catch{Dispose();throw;}finally{serial.Release();}
 }
 void Require(){ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);if(!active())throw new InvalidOperationException("movement_client_retired_owner");}
 static CancellationTokenSource Deadline(CancellationToken stop){var c=CancellationTokenSource.CreateLinkedTokenSource(stop);c.CancelAfter(TimeSpan.FromSeconds(15));return c;}
 internal sealed class StaleIntentException:InvalidOperationException{internal StaleIntentException():base("movement_stale_intent_not_sent"){} }
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0)stream.Dispose();}
}
