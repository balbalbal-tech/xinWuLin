using System.Net.Security;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// One receive gate for both negotiated handlers. This first client slice only
// exposes task inspection/cancel/contact and movement; no automatic ACK/reward.
internal sealed class NewRebindUnifiedSelectedClient:IDisposable
{
 const string MovementMode="NEW-rebind-explicit-source-movement-v1";
 const int TaskVersion=7;
 const string TaskMode="NEW-rebind-guide1267-1269-explicit-restore-v7";
 internal sealed record Observation(object Owner,long Sequence,long StoreRevision,string RootSha256);
 static readonly ConditionalWeakTable<Stream,object> readers=new();readonly SslStream stream;readonly Func<bool> active;readonly SemaphoreSlim serial=new(1,1);
 readonly string taskIdentity,taskNonce,moveIdentity,moveNonce;readonly NewRebindMovementState scope;Observation current;long sequence,worldRevision;int closed;
 NewRebindUnifiedSelectedClient(SslStream stream,Func<bool> active,NewRebindGuideReply task,NewRebindMovementReply move)
 {this.stream=stream;this.active=active;taskIdentity=task.SessionIdentity;taskNonce=task.Nonce;moveIdentity=move.Identity;moveNonce=move.Nonce;scope=move.State!;worldRevision=scope.WorldRevision;current=new(this,0,scope.StoreRevision,scope.RootSha256);}
 internal static async Task<NewRebindUnifiedSelectedClient> OpenAsync(SslStream stream,string unifiedIdentity,string taskIdentity,string movementIdentity,string selectionId,Func<bool> active,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(active);lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("unified_client_reader_claimed");readers.Add(stream,new());}
  try
  {
   if(!stream.IsAuthenticated||!stream.IsEncrypted||stream.IsServer||!active())throw new InvalidOperationException("unified_tls_owner");
   using var deadline=Deadline(stop);await FrameCodec.WriteAsync(stream,NewRebindUnifiedProtocol.Join,NewRebindUnifiedProtocol.Encode(new(1,NewRebindUnifiedProtocol.Mode,unifiedIdentity,selectionId)),deadline.Token);
   var first=await FrameCodec.ReadAsync(stream,deadline.Token);if(first?.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("unified_task_ready");var task=NewRebindGuideProtocol.DecodeReply(first.Payload);
   var second=await FrameCodec.ReadAsync(stream,deadline.Token);if(second?.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("unified_movement_ready");var move=NewRebindMovementProtocol.DecodeReply(second.Payload);
   if(!active()||task.Version!=TaskVersion||task.Mode!=TaskMode||task.SessionIdentity!=taskIdentity||task.Code!=NewRebindGuideCode.Ready||task.RequestId!=0||move.Version!=1||move.Mode!=MovementMode||move.Identity!=movementIdentity||move.Code!=NewRebindMovementCode.Ready||move.RequestId!=0||task.StoreRevision!=move.State!.StoreRevision||task.RootSha256!=move.State.RootSha256)throw new InvalidDataException("unified_ready_scope");return new(stream,active,task,move);
  }
  catch{stream.Dispose();throw;}
 }
 internal Observation Current{get{Require();return current;}}
 internal async Task<NewRebindGuideReply> TaskAsync(Observation expected,NewRebindGuideOperation operation,long entity,CancellationToken stop)
 {
  if(operation is not(NewRebindGuideOperation.InspectTasks or NewRebindGuideOperation.Cancel or NewRebindGuideOperation.Begin1267))throw new InvalidOperationException("unified_task_client_action_not_exposed");
  await serial.WaitAsync(stop);
  try
  {
   Require(expected);long id=checked(++sequence);var r=new NewRebindGuideRequest(TaskVersion,TaskMode,taskIdentity,taskNonce,id,operation,current.StoreRevision,current.RootSha256,entity,0,0,0,"");
   var packet=await Exchange(NewRebindGuideProtocol.RequestOpcode,NewRebindGuideProtocol.Encode(r),stop);if(packet.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("unified_task_reply_opcode");var reply=NewRebindGuideProtocol.DecodeReply(packet.Payload);
   if(reply.Version!=TaskVersion||reply.Mode!=TaskMode||reply.SessionIdentity!=taskIdentity||reply.Nonce!=taskNonce||reply.RequestId!=id)throw new InvalidDataException("unified_task_reply_scope");
   if(reply.Code==NewRebindGuideCode.OutcomeUnknown){Dispose();return reply;}
   var code=operation==NewRebindGuideOperation.InspectTasks?NewRebindGuideCode.TaskState:operation==NewRebindGuideOperation.Cancel?NewRebindGuideCode.Cancelled:NewRebindGuideCode.Pages;
   if(reply.Code!=code&&reply.Code!=NewRebindGuideCode.Rejected)throw new InvalidDataException("unified_task_reply_action");Adopt(id,reply.StoreRevision,reply.RootSha256);return reply;
  }
  catch(StaleIntentException){throw;}catch{Dispose();throw;}finally{serial.Release();}
 }
 internal async Task<NewRebindMovementReply> MoveAsync(Observation expected,NewRebindMovementOperation operation,double x,double z,CancellationToken stop)
 {
  await serial.WaitAsync(stop);
  try
  {
   Require(expected);long id=checked(++sequence);var r=new NewRebindMovementRequest(1,MovementMode,moveIdentity,moveNonce,id,operation,current.StoreRevision,current.RootSha256,x,z);
   var packet=await Exchange(NewRebindMovementProtocol.Request,NewRebindMovementProtocol.Encode(r),stop);if(packet.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("unified_move_reply_opcode");var reply=NewRebindMovementProtocol.DecodeReply(packet.Payload);
   if(reply.Version!=1||reply.Mode!=MovementMode||reply.Identity!=moveIdentity||reply.Nonce!=moveNonce||reply.RequestId!=id)throw new InvalidDataException("unified_move_reply_scope");if(reply.Code==NewRebindMovementCode.OutcomeUnknown){Dispose();return reply;}
   var s=reply.State!;if(s.CharacterId!=scope.CharacterId||s.Connection!=scope.Connection||s.Map!=scope.Map||s.Epoch!=scope.Epoch||s.WorldRevision<worldRevision)throw new InvalidDataException("unified_move_owner");
   bool valid=reply.Code==NewRebindMovementCode.Rejected||(operation switch{NewRebindMovementOperation.Destination=>reply.Code==NewRebindMovementCode.Planned,NewRebindMovementOperation.Advance=>reply.Code is NewRebindMovementCode.Advanced or NewRebindMovementCode.State,NewRebindMovementOperation.Stop=>reply.Code==NewRebindMovementCode.Stopped,NewRebindMovementOperation.Read=>reply.Code==NewRebindMovementCode.State,_=>false});
   if(!valid||reply.Code==NewRebindMovementCode.Advanced&&(s.StoreRevision<=current.StoreRevision||s.WorldRevision<=worldRevision))throw new InvalidDataException("unified_move_reply_action");Adopt(id,s.StoreRevision,s.RootSha256);worldRevision=s.WorldRevision;return reply;
  }
  catch(StaleIntentException){throw;}catch{Dispose();throw;}finally{serial.Release();}
 }
 async Task<Packet> Exchange(ushort opcode,byte[] bytes,CancellationToken stop)
 {using var deadline=Deadline(stop);await FrameCodec.WriteAsync(stream,opcode,bytes,deadline.Token);var packet=await FrameCodec.ReadAsync(stream,deadline.Token);Require();return packet??throw new EndOfStreamException();}
 void Adopt(long id,long revision,string hash){if(revision<current.StoreRevision||revision==current.StoreRevision&&hash!=current.RootSha256)throw new InvalidDataException("unified_root_regression");current=new(this,id,revision,hash);}
 void Require(){ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);if(!active())throw new InvalidOperationException("unified_owner_retired");}
 void Require(Observation expected){Require();if(!ReferenceEquals(expected,current)||!ReferenceEquals(expected.Owner,this))throw new StaleIntentException();}
 static CancellationTokenSource Deadline(CancellationToken stop){var c=CancellationTokenSource.CreateLinkedTokenSource(stop);c.CancelAfter(TimeSpan.FromSeconds(15));return c;}
 internal sealed class StaleIntentException:InvalidOperationException{internal StaleIntentException():base("unified_stale_intent_not_sent"){} }
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0)stream.Dispose();}
}
