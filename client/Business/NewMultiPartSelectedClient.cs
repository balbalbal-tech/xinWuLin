using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Opt-in protocol client only. No UI/default lobby registration and no local item
// grants. The caller retains stream lifetime; this client exclusively owns its reader.
public sealed class NewMultiPartSelectedClient:IDisposable
{
 readonly Stream stream;readonly Func<long> clock;readonly CancellationTokenSource lifetime=new();long sequence,lastClock;int busy;volatile bool closed,confirmInFlight;
 NewMultiPartEquipmentReply? prepared;NewMultiPartAction preparedAction;long expires;
 public NewMultiPartJoinState? State{get;private set;}
 public bool OutcomeUnknown{get;private set;}
 public bool NeedsResync{get;private set;}
 public bool IsClosed=>closed;
 public bool CanConfirm=>!closed&&!NeedsResync&&prepared is not null&&clock() is var now&&now>=lastClock&&now<expires;
 NewMultiPartSelectedClient(Stream stream,NewMultiPartJoinState state,Func<long> clock){this.stream=stream;State=state;this.clock=clock;}
 public static async Task<NewMultiPartSelectedClient> JoinAsync(Stream stream,NewCharacterLobbySelectionResult selection,string sessionIdentity,CancellationToken cancellation,Func<long>? milliseconds=null)
 {
  ArgumentNullException.ThrowIfNull(stream);ArgumentNullException.ThrowIfNull(selection);
  var request=new NewMultiPartSelectionJoin(1,NewMultiPartEquipmentProtocol.Mode,sessionIdentity,selection.SelectionId);
  await FrameCodec.WriteAsync(stream,NewMultiPartEquipmentTransport.Join,NewMultiPartEquipmentProtocol.EncodeJoin(request),cancellation);
  var packet=await FrameCodec.ReadAsync(stream,cancellation);
  if(packet?.Opcode!=NewMultiPartEquipmentTransport.JoinReply)throw new InvalidDataException("multipart_client_join_frame");
  var reply=NewMultiPartEquipmentProtocol.DecodeJoinReply(packet.Payload);
  if(reply.Code!=NewMultiPartJoinCode.Accepted||reply.SessionIdentity!=sessionIdentity||reply.State?.CharacterId!=selection.Character?.CharacterId)throw new InvalidDataException(reply.Code==NewMultiPartJoinCode.OutcomeUnknown?"multipart_client_join_outcome_unknown":"multipart_client_join_rejected_or_scope");
  return new(stream,reply.State!,milliseconds??(()=>Environment.TickCount64));
 }
 long Now(){long n=clock();if(n<0||n<lastClock)throw new InvalidOperationException("multipart_client_clock");lastClock=n;return n;}
 void Enter(){if(Interlocked.Exchange(ref busy,1)!=0)throw new InvalidOperationException("multipart_client_request_in_flight");}
 NewMultiPartJoinState Current()=>!closed&&!NeedsResync&&State is{} state?state:throw new InvalidOperationException("multipart_client_resync_required");
 async Task<NewMultiPartEquipmentReply> Exchange(NewMultiPartEquipmentRequest request,CancellationToken cancellation)
 {
  using var linked=CancellationTokenSource.CreateLinkedTokenSource(cancellation,lifetime.Token);cancellation=linked.Token;
  await FrameCodec.WriteAsync(stream,NewMultiPartEquipmentTransport.Request,NewMultiPartEquipmentProtocol.Encode(request),cancellation);
  var packet=await FrameCodec.ReadAsync(stream,cancellation);
  if(packet?.Opcode!=NewMultiPartEquipmentTransport.Reply)throw new InvalidDataException("multipart_client_reply_frame");
  var reply=NewMultiPartEquipmentProtocol.DecodeReply(packet.Payload);
  if(reply.RequestId!=request.RequestId)throw new InvalidDataException("multipart_client_reply_sequence");return reply;
 }
 bool Denied(NewMultiPartEquipmentReply reply)
 {
  if(reply.Code is not(NewMultiPartReplyCode.Rejected or NewMultiPartReplyCode.OutcomeUnknown))return false;
  prepared=null;State=null;NeedsResync=true;
  if(reply.Code==NewMultiPartReplyCode.OutcomeUnknown){OutcomeUnknown=true;closed=true;}return true;
 }
 void Failed(bool confirmSent){prepared=null;State=null;NeedsResync=true;closed=true;OutcomeUnknown|=confirmSent;}
 public async Task<bool> PrepareAsync(NewMultiPartAction action,CancellationToken cancellation)
 {
  Enter();bool sent=false;
  try
  {
   var state=Current();var item=state.Equipment??throw new InvalidOperationException("multipart_client_no_owned_item");
   if(action is not(NewMultiPartAction.Equip or NewMultiPartAction.Unequip)||item.Location!=(action==NewMultiPartAction.Equip?"bag:0":"worn:2"))throw new InvalidOperationException("multipart_client_action");
   prepared=null;var request=new NewMultiPartEquipmentRequest(1,NewMultiPartEquipmentProtocol.Mode,checked(++sequence),NewMultiPartOperation.Prepare,action,state.StoreRevision,state.AggregateSha256,item.InstanceId,item.Generation,Guid.Empty);
   sent=true;var reply=await Exchange(request,cancellation);if(closed)throw new ObjectDisposedException(nameof(NewMultiPartSelectedClient));if(Denied(reply))return false;
   if(reply.Code!=NewMultiPartReplyCode.Prepared||reply.State!=item)throw new InvalidDataException("multipart_client_prepare_scope");
   prepared=reply;preparedAction=action;expires=checked(Now()+reply.LifetimeMilliseconds);return true;
  }
  catch{if(sent)Failed(false);throw;}
  finally{Volatile.Write(ref busy,0);}
 }
 public async Task<bool> ConfirmAsync(CancellationToken cancellation)
 {
  Enter();bool sent=false;
  try
  {
   var state=Current();var cap=prepared??throw new InvalidOperationException("multipart_client_no_prompt");prepared=null;
   if(Now()>=expires)throw new InvalidOperationException("multipart_client_prompt_expired");
   var request=new NewMultiPartEquipmentRequest(1,NewMultiPartEquipmentProtocol.Mode,checked(++sequence),NewMultiPartOperation.Confirm,NewMultiPartAction.None,-1,"","",0,cap.Ticket);
   sent=true;confirmInFlight=true;var reply=await Exchange(request,cancellation);if(closed)throw new ObjectDisposedException(nameof(NewMultiPartSelectedClient));if(Denied(reply))return false;
   var after=reply.State;var before=state.Equipment!;
   if(reply.Code!=NewMultiPartReplyCode.Committed||after is null||after.StoreRevision!=checked(state.StoreRevision+1)||after.AggregateSha256==state.AggregateSha256||after.InstanceId!=before.InstanceId||after.Generation!=before.Generation||after.ReceiptSha256==before.ReceiptSha256||after.Location!=(preparedAction==NewMultiPartAction.Equip?"worn:2":"bag:0"))throw new InvalidDataException("multipart_client_commit_scope");
   State=state with{StoreRevision=after.StoreRevision,AggregateSha256=after.AggregateSha256,Equipment=after};return true;
  }
  catch{if(sent)Failed(true);throw;}
  finally{confirmInFlight=false;Volatile.Write(ref busy,0);}
 }
 public async Task<bool> CancelAsync(CancellationToken cancellation)
 {
  Enter();bool sent=false;
  try
  {
   _=Current();prepared=null;var request=new NewMultiPartEquipmentRequest(1,NewMultiPartEquipmentProtocol.Mode,checked(++sequence),NewMultiPartOperation.Cancel,NewMultiPartAction.None,-1,"","",0,Guid.Empty);
   sent=true;var reply=await Exchange(request,cancellation);if(closed)throw new ObjectDisposedException(nameof(NewMultiPartSelectedClient));if(Denied(reply))return false;
   if(reply.Code!=NewMultiPartReplyCode.Cancelled)throw new InvalidDataException("multipart_client_cancel_reply");return true;
  }
  catch{if(sent)Failed(false);throw;}
  finally{Volatile.Write(ref busy,0);}
 }
 public void Dispose(){closed=true;OutcomeUnknown|=confirmInFlight;prepared=null;State=null;lifetime.Cancel();}
}
