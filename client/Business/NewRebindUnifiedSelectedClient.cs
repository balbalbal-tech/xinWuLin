using System.Net.Security;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// One receive gate for both negotiated handlers. This first client slice only
// exposes explicit v7 actions and movement; it never automatically ACKs or rewards.
internal sealed partial class NewRebindUnifiedSelectedClient:IDisposable
{
 const string MovementMode="NEW-rebind-explicit-source-movement-v1";
 const int TaskVersion=7;
 const string TaskMode="NEW-rebind-guide1267-1269-explicit-restore-v7";
 internal sealed record Observation(object Owner,long Sequence,long StoreRevision,string RootSha256);
 static readonly ConditionalWeakTable<Stream,object> readers=new();readonly SslStream stream;readonly Func<bool> active;readonly SemaphoreSlim serial=new(1,1);
 readonly string taskIdentity,taskNonce,moveIdentity,moveNonce;readonly NewRebindMovementState scope;Observation current;long sequence,worldRevision;int closed;NewRebindGuidePage[] pages=[];
 NewRebindUnifiedSelectedClient(SslStream stream,Func<bool> active,NewRebindGuideReply task,NewRebindMovementReply move)
 {this.stream=stream;this.active=active;taskIdentity=task.SessionIdentity;taskNonce=task.Nonce;moveIdentity=move.Identity;moveNonce=move.Nonce;scope=move.State!;worldRevision=scope.WorldRevision;current=new(this,0,scope.StoreRevision,scope.RootSha256);}
 internal static async Task<NewRebindUnifiedSelectedClient> OpenAsync(SslStream stream,string unifiedIdentity,string taskIdentity,string movementIdentity,string selectionId,Func<bool> active,CancellationToken stop,string? levelIdentity=null)
 {
  ArgumentNullException.ThrowIfNull(active);ClaimReader(stream);
  try
  {
   if(!stream.IsAuthenticated||!stream.IsEncrypted||stream.IsServer||!active())throw new InvalidOperationException("unified_tls_owner");
   using var deadline=Deadline(stop);await FrameCodec.WriteAsync(stream,levelIdentity is null?NewRebindUnifiedProtocol.Join:NewRebindUnifiedProtocol.LevelJoin,NewRebindUnifiedProtocol.Encode(new(1,levelIdentity is null?NewRebindUnifiedProtocol.Mode:NewRebindUnifiedProtocol.LevelMode,unifiedIdentity,selectionId)),deadline.Token);
   var first=await FrameCodec.ReadAsync(stream,deadline.Token);if(first?.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("unified_task_ready");var task=NewRebindGuideProtocol.DecodeReply(first.Payload);
   var second=await FrameCodec.ReadAsync(stream,deadline.Token);if(second?.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("unified_movement_ready");var move=NewRebindMovementProtocol.DecodeReply(second.Payload);
   if(!active()||task.Version!=TaskVersion||task.Mode!=TaskMode||task.SessionIdentity!=taskIdentity||task.Code!=NewRebindGuideCode.Ready||task.RequestId!=0||move.Version!=1||move.Mode!=MovementMode||move.Identity!=movementIdentity||move.Code!=NewRebindMovementCode.Ready||move.RequestId!=0||task.StoreRevision!=move.State!.StoreRevision||task.RootSha256!=move.State.RootSha256)throw new InvalidDataException("unified_ready_scope");var result=new NewRebindUnifiedSelectedClient(stream,active,task,move);if(levelIdentity is not null)await result.ReadLevelReady(levelIdentity,deadline.Token);return result;
  }
  catch{stream.Dispose();throw;}
 }
 internal static void ClaimReader(Stream stream){lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("unified_client_reader_claimed");readers.Add(stream,new());}}
 internal Observation Current{get{Require();return current;}}
 internal string SelectedCharacterId{get{Require();return scope.CharacterId;}}
 internal async Task<NewRebindGuideReply> TaskAsync(Observation expected,NewRebindGuideOperation operation,long entity,CancellationToken stop,int pageIndex=0)
 {
  if(operation is <NewRebindGuideOperation.Begin1267 or >NewRebindGuideOperation.Restore)throw new InvalidOperationException("unified_task_client_action_not_exposed");
  await serial.WaitAsync(stop);
  try
  {
   Require(expected);var before=current;
   bool contact=operation is NewRebindGuideOperation.Begin1267 or NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.Begin1269 or NewRebindGuideOperation.BeginSubmit1267 or NewRebindGuideOperation.BeginSubmit1268 or NewRebindGuideOperation.BeginSubmit1269;
   if(contact?entity<=0:entity!=0)throw new InvalidIntentException();
   NewRebindGuidePage? page=null;
   if(operation==NewRebindGuideOperation.Acknowledge){if(pageIndex<0||pageIndex>=pages.Length)throw new InvalidIntentException();page=pages[pageIndex];}
   else if(pageIndex!=0)throw new InvalidIntentException();
   long id=checked(++sequence);var r=new NewRebindGuideRequest(TaskVersion,TaskMode,taskIdentity,taskNonce,id,operation,current.StoreRevision,current.RootSha256,entity,pageIndex,page?.Group??0,page?.Dialogue??0,page?.TextSha256??"");
   var packet=await Exchange(NewRebindGuideProtocol.RequestOpcode,NewRebindGuideProtocol.Encode(r),stop);if(packet.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("unified_task_reply_opcode");var reply=NewRebindGuideProtocol.DecodeReply(packet.Payload);
   if(reply.Version!=TaskVersion||reply.Mode!=TaskMode||reply.SessionIdentity!=taskIdentity||reply.Nonce!=taskNonce||reply.RequestId!=id)throw new InvalidDataException("unified_task_reply_scope");
   if(reply.Code==NewRebindGuideCode.OutcomeUnknown){Dispose();return reply;}
   var code=operation switch{
    NewRebindGuideOperation.InspectTasks=>NewRebindGuideCode.TaskState,
    NewRebindGuideOperation.Cancel=>NewRebindGuideCode.Cancelled,
    NewRebindGuideOperation.Restore=>NewRebindGuideCode.Restored,
    NewRebindGuideOperation.Acknowledge=>NewRebindGuideCode.Acknowledged,
    NewRebindGuideOperation.Begin1267 or NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.Begin1269=>NewRebindGuideCode.Pages,
    NewRebindGuideOperation.Accept1267 or NewRebindGuideOperation.Accept1268 or NewRebindGuideOperation.Accept1269=>NewRebindGuideCode.Applied,
    NewRebindGuideOperation.Visit1267 or NewRebindGuideOperation.Visit1268 or NewRebindGuideOperation.Visit1269=>NewRebindGuideCode.Visited,
    NewRebindGuideOperation.BeginSubmit1267 or NewRebindGuideOperation.BeginSubmit1268 or NewRebindGuideOperation.BeginSubmit1269=>NewRebindGuideCode.SubmitReady,
    NewRebindGuideOperation.Submit1267 or NewRebindGuideOperation.Submit1268 or NewRebindGuideOperation.Submit1269=>NewRebindGuideCode.Submitted,
    _=>throw new InvalidDataException("unified_task_operation")};
   if(reply.Code!=code&&reply.Code!=NewRebindGuideCode.Rejected)throw new InvalidDataException("unified_task_reply_action");
   if(reply.Code==NewRebindGuideCode.Pages){if(reply.Pages.Length!=(operation switch{NewRebindGuideOperation.Begin1267=>4,NewRebindGuideOperation.Begin1268=>2,NewRebindGuideOperation.Begin1269=>1,_=>0})||reply.Pages.Any(p=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(p.Text))).ToLowerInvariant()!=p.TextSha256))throw new InvalidDataException("unified_source_pages");}
   else if(reply.Pages.Length!=0)throw new InvalidDataException("unified_unexpected_pages");
   if(reply.Code==NewRebindGuideCode.Submitted&&reply.StoreRevision<=before.StoreRevision)throw new InvalidDataException("unified_submit_without_commit");
   if(reply.Code==NewRebindGuideCode.Restored&&(reply.StoreRevision!=checked(before.StoreRevision+1)||reply.RootSha256==before.RootSha256))throw new InvalidDataException("unified_restore_without_single_commit");
   if(reply.Code==NewRebindGuideCode.Pages)pages=reply.Pages.ToArray();
   else if(contact||operation is NewRebindGuideOperation.Cancel or NewRebindGuideOperation.Restore or NewRebindGuideOperation.Accept1267 or NewRebindGuideOperation.Accept1268 or NewRebindGuideOperation.Accept1269)pages=[];
   Adopt(id,reply.StoreRevision,reply.RootSha256);return reply;
  }
  catch(StaleIntentException){throw;}catch(InvalidIntentException){throw;}catch{Dispose();throw;}finally{serial.Release();}
 }
 internal async Task<NewRebindMovementReply> MoveAsync(Observation expected,NewRebindMovementOperation operation,double x,double z,CancellationToken stop)
 {
  await serial.WaitAsync(stop);
  try
  {
   Require(expected);
   // Definitely-unsent caller mistakes must not retire the shared task receiver.
   if(!Enum.IsDefined(operation)||!double.IsFinite(x)||!double.IsFinite(z)||operation!=NewRebindMovementOperation.Destination&&(x!=0||z!=0))throw new InvalidIntentException();
   long id=checked(++sequence);var r=new NewRebindMovementRequest(1,MovementMode,moveIdentity,moveNonce,id,operation,current.StoreRevision,current.RootSha256,x,z);
   var packet=await Exchange(NewRebindMovementProtocol.Request,NewRebindMovementProtocol.Encode(r),stop);if(packet.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("unified_move_reply_opcode");var reply=NewRebindMovementProtocol.DecodeReply(packet.Payload);
   if(reply.Version!=1||reply.Mode!=MovementMode||reply.Identity!=moveIdentity||reply.Nonce!=moveNonce||reply.RequestId!=id)throw new InvalidDataException("unified_move_reply_scope");if(reply.Code==NewRebindMovementCode.OutcomeUnknown){Dispose();return reply;}
   var s=reply.State!;if(s.CharacterId!=scope.CharacterId||s.Connection!=scope.Connection||s.Map!=scope.Map||s.Epoch!=scope.Epoch||s.WorldRevision<worldRevision)throw new InvalidDataException("unified_move_owner");
   bool valid=reply.Code==NewRebindMovementCode.Rejected||(operation switch{NewRebindMovementOperation.Destination=>reply.Code==NewRebindMovementCode.Planned,NewRebindMovementOperation.Advance=>reply.Code is NewRebindMovementCode.Advanced or NewRebindMovementCode.State,NewRebindMovementOperation.Stop=>reply.Code==NewRebindMovementCode.Stopped,NewRebindMovementOperation.Read=>reply.Code==NewRebindMovementCode.State,_=>false});
   if(!valid||reply.Code==NewRebindMovementCode.Advanced&&(s.StoreRevision<=current.StoreRevision||s.WorldRevision<=worldRevision))throw new InvalidDataException("unified_move_reply_action");pages=[];Adopt(id,s.StoreRevision,s.RootSha256);worldRevision=s.WorldRevision;return reply;
  }
  catch(StaleIntentException){throw;}catch(InvalidIntentException){throw;}catch{Dispose();throw;}finally{serial.Release();}
 }
 async Task<Packet> Exchange(ushort opcode,byte[] bytes,CancellationToken stop)
 {using var deadline=Deadline(stop);await FrameCodec.WriteAsync(stream,opcode,bytes,deadline.Token);var packet=await FrameCodec.ReadAsync(stream,deadline.Token);Require();return packet??throw new EndOfStreamException();}
 void Adopt(long id,long revision,string hash){if(revision<current.StoreRevision||revision==current.StoreRevision&&hash!=current.RootSha256)throw new InvalidDataException("unified_root_regression");current=new(this,id,revision,hash);}
 void Require(){ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);if(!active())throw new InvalidOperationException("unified_owner_retired");}
 void Require(Observation expected){Require();if(!ReferenceEquals(expected,current)||!ReferenceEquals(expected.Owner,this))throw new StaleIntentException();}
 static CancellationTokenSource Deadline(CancellationToken stop){var c=CancellationTokenSource.CreateLinkedTokenSource(stop);c.CancelAfter(TimeSpan.FromSeconds(15));return c;}
 internal sealed class InvalidIntentException:InvalidOperationException{internal InvalidIntentException():base("unified_invalid_intent_not_sent"){} }
 internal sealed class StaleIntentException:InvalidOperationException{internal StaleIntentException():base("unified_stale_intent_not_sent"){} }
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0)stream.Dispose();}
}

// No stream or ReadAsync exists here. Presentation delegates to the one unified
// coordinator; movement observations invalidate task controls even at same root.
internal sealed class NewRebindUnifiedGuideExchange:INewRebindGuideExchange
{
 static readonly ConditionalWeakTable<NewRebindUnifiedSelectedClient,object> owners=new();
 readonly NewRebindUnifiedSelectedClient client;int closed;
 NewRebindGuideSelectedClient.TaskSnapshot? snapshot;long snapshotSequence;
 internal NewRebindUnifiedGuideExchange(NewRebindUnifiedSelectedClient client)
 {ArgumentNullException.ThrowIfNull(client);lock(owners){if(owners.TryGetValue(client,out _))throw new InvalidOperationException("unified_presentation_already_owned");owners.Add(client,new());}this.client=client;}
 public NewRebindGuideObservation Current{get{Require();var o=client.Current;return new(o.Sequence,o.StoreRevision,o.RootSha256);}}
 void Require()=>ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);
 async Task<NewRebindGuideReply> Send(NewRebindGuideOperation op,long expected,CancellationToken stop,long entity=0,int page=0)
 {
  Require();var observation=client.Current;if(observation.Sequence!=expected)throw new NewRebindGuideStaleIntentException();
  try{return await client.TaskAsync(observation,op,entity,stop,page);}
  catch(NewRebindUnifiedSelectedClient.StaleIntentException){throw new NewRebindGuideStaleIntentException();}
 }
 public Task<NewRebindGuideReply> BeginBoundAsync(uint q,long entity,long expected,CancellationToken stop)=>Send(q switch{1267=>NewRebindGuideOperation.Begin1267,1268=>NewRebindGuideOperation.Begin1268,1269=>NewRebindGuideOperation.Begin1269,_=>throw new ArgumentOutOfRangeException(nameof(q))},expected,stop,entity);
 public Task<NewRebindGuideReply> AcknowledgeBoundAsync(int page,long expected,CancellationToken stop)=>Send(NewRebindGuideOperation.Acknowledge,expected,stop,page:page);
 public Task<NewRebindGuideReply> AcceptBoundAsync(uint q,long expected,CancellationToken stop)=>Send(q switch{1267=>NewRebindGuideOperation.Accept1267,1268=>NewRebindGuideOperation.Accept1268,1269=>NewRebindGuideOperation.Accept1269,_=>throw new ArgumentOutOfRangeException(nameof(q))},expected,stop);
 public Task<NewRebindGuideReply> CancelBoundAsync(long expected,CancellationToken stop)=>Send(NewRebindGuideOperation.Cancel,expected,stop);
 public Task<NewRebindGuideReply> RestoreBoundAsync(long expected,CancellationToken stop)=>Send(NewRebindGuideOperation.Restore,expected,stop);
 public async Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop)
 {
  var reply=await Send(NewRebindGuideOperation.InspectTasks,Current.RequestId,stop);
  if(reply.Code!=NewRebindGuideCode.TaskState||reply.Tasks is null)throw new InvalidOperationException("unified_task_read_not_confirmed");
  snapshotSequence=reply.RequestId;
  return snapshot=new(this,reply.StoreRevision,reply.RootSha256,Array.AsReadOnly(reply.Tasks.Select(r=>r with{}).ToArray()));
 }
 public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)
 {try{var o=Current;return ReferenceEquals(value,snapshot)&&ReferenceEquals(value.Owner,this)&&o.RequestId==snapshotSequence&&o.StoreRevision==value.StoreRevision&&o.RootSha256==value.RootSha256;}catch(ObjectDisposedException){return false;}catch(InvalidOperationException){return false;}}
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0)client.Dispose();}
}
