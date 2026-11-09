using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Opt-in protocol client only. No UI/default lobby registration and no local item
// grants. Stream entry owns its reader; dispatched entry uses the existing sole receiver.
public sealed partial class NewCombinedSelectedClient:IDisposable
{
 readonly Func<NewCombinedEquipmentRequest,CancellationToken,Task<byte[]>> exchange;readonly Action? retire;readonly Func<bool>? retired;readonly Func<long> clock;readonly CancellationTokenSource lifetime=new();long sequence,lastClock;int busy;volatile bool closed,confirmInFlight;
 NewCombinedEquipmentReply? prepared;NewCombinedAction preparedAction;long expires;
 public NewCombinedJoinState? State{get;private set;}
 public bool OutcomeUnknown{get;private set;}
 public bool NeedsResync{get;private set;}
 public bool IsClosed=>closed||retired?.Invoke()==true;
 public bool CanConfirm=>!IsClosed&&!NeedsResync&&prepared is not null&&clock() is var now&&now>=lastClock&&now<expires;
 NewCombinedSelectedClient(NewCombinedJoinState state,Func<long> clock,Func<NewCombinedEquipmentRequest,CancellationToken,Task<byte[]>> exchange,Action? retire=null,Func<bool>? retired=null)
 {State=state;this.clock=clock;this.exchange=exchange;this.retire=retire;this.retired=retired;}
 static NewCombinedJoinState AdmitJoin(ReadOnlySpan<byte> bytes,NewCharacterLobbySelectionResult selection,string identity)
 {
  var reply=NewCombinedEquipmentProtocol.DecodeJoinReply(bytes);
  if(reply.Code!=NewCombinedJoinCode.Accepted||reply.SessionIdentity!=identity||reply.State?.CharacterId!=selection.Character?.CharacterId)throw new InvalidDataException(reply.Code==NewCombinedJoinCode.OutcomeUnknown?"combined_client_join_outcome_unknown":"combined_client_join_rejected_or_scope");
  return reply.State!;
 }
 static async Task<byte[]> ExchangeStream(Stream stream,NewCombinedEquipmentRequest request,CancellationToken cancellation)
 {
  await FrameCodec.WriteAsync(stream,NewCombinedEquipmentTransport.Request,NewCombinedEquipmentProtocol.Encode(request),cancellation);
  var packet=await FrameCodec.ReadAsync(stream,cancellation);
  if(packet?.Opcode!=NewCombinedEquipmentTransport.Reply)throw new InvalidDataException("combined_client_reply_frame");
  return packet.Payload.ToArray();
 }
 public static async Task<NewCombinedSelectedClient> JoinAsync(Stream stream,NewCharacterLobbySelectionResult selection,string sessionIdentity,CancellationToken cancellation,Func<long>? milliseconds=null)
 {
  ArgumentNullException.ThrowIfNull(stream);ArgumentNullException.ThrowIfNull(selection);
  var request=new NewCombinedSelectionJoin(1,NewCombinedEquipmentProtocol.Mode,sessionIdentity,selection.SelectionId);
  await FrameCodec.WriteAsync(stream,NewCombinedEquipmentTransport.Join,NewCombinedEquipmentProtocol.EncodeJoin(request),cancellation);
  var packet=await FrameCodec.ReadAsync(stream,cancellation);
  if(packet?.Opcode!=NewCombinedEquipmentTransport.JoinReply)throw new InvalidDataException("combined_client_join_frame");
  return new(AdmitJoin(packet.Payload,selection,sessionIdentity),milliseconds??(()=>Environment.TickCount64),(request,stop)=>ExchangeStream(stream,request,stop));
 }
 long Now(){long n=clock();if(n<0||n<lastClock)throw new InvalidOperationException("combined_client_clock");lastClock=n;return n;}
 void Enter(){if(Interlocked.Exchange(ref busy,1)!=0)throw new InvalidOperationException("combined_client_request_in_flight");}
 NewCombinedJoinState Current()=>!IsClosed&&!NeedsResync&&State is{} state?state:throw new InvalidOperationException("combined_client_resync_required");
 async Task<NewCombinedEquipmentReply> Exchange(NewCombinedEquipmentRequest request,CancellationToken cancellation)
 {
  using var linked=CancellationTokenSource.CreateLinkedTokenSource(cancellation,lifetime.Token);cancellation=linked.Token;
  var reply=NewCombinedEquipmentProtocol.DecodeReply(await exchange(request,cancellation));
  if(reply.RequestId!=request.RequestId)throw new InvalidDataException("combined_client_reply_sequence");return reply;
 }
 bool Denied(NewCombinedEquipmentReply reply)
 {
  if(reply.Code is not(NewCombinedReplyCode.Rejected or NewCombinedReplyCode.OutcomeUnknown))return false;
  prepared=null;State=null;NeedsResync=true;retire?.Invoke();
  if(reply.Code==NewCombinedReplyCode.OutcomeUnknown){OutcomeUnknown=true;closed=true;}return true;
 }
 void Failed(bool confirmSent){prepared=null;State=null;NeedsResync=true;closed=true;OutcomeUnknown|=confirmSent;retire?.Invoke();}
 public async Task<bool> PrepareAsync(NewCombinedAction action,CancellationToken cancellation)
 {
  Enter();bool sent=false;
  try
  {
   var state=Current();var item=state.Equipment;
   if(action==NewCombinedAction.Claim?item is not null:action is not(NewCombinedAction.Equip or NewCombinedAction.Unequip)||item is null||item.Location!=(action==NewCombinedAction.Equip?"bag:0":"worn:2"))throw new InvalidOperationException("combined_client_action");
   prepared=null;var request=new NewCombinedEquipmentRequest(1,NewCombinedEquipmentProtocol.Mode,checked(++sequence),NewCombinedOperation.Prepare,action,state.StoreRevision,state.AggregateSha256,item?.InstanceId??"",item?.Generation??0,Guid.Empty);
   sent=true;var reply=await Exchange(request,cancellation);if(Denied(reply))return false;if(IsClosed)throw new ObjectDisposedException(nameof(NewCombinedSelectedClient));
   if(reply.Code!=NewCombinedReplyCode.Prepared||reply.State!=item)throw new InvalidDataException("combined_client_prepare_scope");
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
   var state=Current();var cap=prepared??throw new InvalidOperationException("combined_client_no_prompt");prepared=null;
   if(Now()>=expires)throw new InvalidOperationException("combined_client_prompt_expired");
   var request=new NewCombinedEquipmentRequest(1,NewCombinedEquipmentProtocol.Mode,checked(++sequence),NewCombinedOperation.Confirm,NewCombinedAction.None,-1,"","",0,cap.Ticket);
   sent=true;confirmInFlight=true;var reply=await Exchange(request,cancellation);if(Denied(reply))return false;if(IsClosed)throw new ObjectDisposedException(nameof(NewCombinedSelectedClient));
   var after=reply.State;var before=state.Equipment;
   if(reply.Code!=NewCombinedReplyCode.Committed||after is null||after.StoreRevision!=checked(state.StoreRevision+1)||after.AggregateSha256==state.AggregateSha256||(preparedAction==NewCombinedAction.Claim?before is not null:before is null||after.InstanceId!=before.InstanceId||after.Generation!=before.Generation||after.ReceiptSha256==before.ReceiptSha256)||after.Location!=(preparedAction==NewCombinedAction.Equip?"worn:2":"bag:0"))throw new InvalidDataException("combined_client_commit_scope");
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
   _=Current();prepared=null;var request=new NewCombinedEquipmentRequest(1,NewCombinedEquipmentProtocol.Mode,checked(++sequence),NewCombinedOperation.Cancel,NewCombinedAction.None,-1,"","",0,Guid.Empty);
   sent=true;var reply=await Exchange(request,cancellation);if(Denied(reply))return false;if(IsClosed)throw new ObjectDisposedException(nameof(NewCombinedSelectedClient));
   if(reply.Code!=NewCombinedReplyCode.Cancelled)throw new InvalidDataException("combined_client_cancel_reply");return true;
  }
  catch{if(sent)Failed(false);throw;}
  finally{Volatile.Write(ref busy,0);}
 }
 public void Dispose(){closed=true;OutcomeUnknown|=confirmInFlight;prepared=null;State=null;lifetime.Cancel();retire?.Invoke();}
}
