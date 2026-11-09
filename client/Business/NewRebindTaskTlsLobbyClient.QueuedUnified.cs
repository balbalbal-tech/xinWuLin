using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindTaskTlsLobbyClient
{
 // Only an actual, validated Select reply can populate this private witness.
 sealed record QueuedSelection(NewCharacterLobbySelectionResult Reply,string Unified,string Task,string Movement,string? NpcIdentity,bool Roles);
 QueuedSelection? queuedSelection;int queuedIssued;
 internal Task<QueuedUnifiedHandoff> BeginQueuedUnifiedAsync(Listing expected,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop,string? npcIdentity=null)
  =>BeginQueuedCoreAsync(expected,character,unifiedIdentity,taskIdentity,movementIdentity,stop,npcIdentity,false);
 internal Task<QueuedUnifiedHandoff> BeginQueuedRolesAsync(Listing expected,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop,string roleIdentity)
 {ArgumentException.ThrowIfNullOrWhiteSpace(roleIdentity);return BeginQueuedCoreAsync(expected,character,unifiedIdentity,taskIdentity,movementIdentity,stop,roleIdentity,true);}
 async Task<QueuedUnifiedHandoff> BeginQueuedCoreAsync(Listing expected,NewCharacterDirectoryRow character,string unifiedIdentity,string taskIdentity,string movementIdentity,CancellationToken stop,string? npcIdentity,bool roles)
 {
  await serial.WaitAsync(stop);QueuedUnifiedHandoff? handoff=null;bool transferred=false;
  try
  {
   Require(expected);if(!listing.Rows.Any(row=>ReferenceEquals(row,character)))throw new StaleListingException();
   using var deadline=Deadline(stop);
   var selected=await Round(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,NewCharacterLobbyOperation.Select,SessionId:session,DirectoryId:listing.DirectoryId,DirectoryRevision:listing.Revision,SlotId:character.SlotId),deadline.Token);
   if(!selected.Accepted||selected.Selection is not{} selection||selection.DirectoryId!=listing.DirectoryId||selection.DirectoryRevision!=listing.Revision||selection.Character!=character)throw new InvalidDataException("queued_unified_selection_mismatch");
   Ready();stop.ThrowIfCancellationRequested();
   queuedSelection=new(selection,unifiedIdentity,taskIdentity,movementIdentity,npcIdentity,roles);
   if(Interlocked.CompareExchange(ref state,2,0)!=0)throw new ObjectDisposedException(nameof(NewRebindTaskTlsLobbyClient));
   transferred=true;handoff=new(this,stop);await handoff.SendJoinAsync();return handoff;
  }
  catch(StaleListingException){throw;}
  catch{handoff?.Dispose();if(transferred)stream.Dispose();else Dispose();throw;}
  finally{serial.Release();}
 }
 // One queued receiver: reads plus explicit guide Begin/ACK/Cancel/Accept/Restore. Begin/Accept/Restore may
 // persist quest state; no Submit or automatic/default Main actions.
 internal sealed partial class QueuedUnifiedHandoff:IDisposable
 {
  internal sealed record ReadySnapshot(object Owner,string CharacterId,uint Map,long Epoch,long Connection,long StoreRevision,string RootSha256,long Sequence=0);
  readonly GameConnection connection=new();readonly Func<bool> active;readonly QueuedSelection selected;
  readonly int generation;readonly CancellationTokenSource deadline;readonly CancellationTokenRegistration cancellation;
  readonly TaskCompletionSource<ReadySnapshot> ready=new(TaskCreationOptions.RunContinuationsAsynchronously);
  readonly object stateGate=new();
  NewRebindGuideReply? taskReady;NewRebindMovementReply? movementReady;NewRebindMovementState? latestMovement;ReadySnapshot? snapshot;int closed,pumping,joinSent;long sequence;
  sealed record Pending(long Id,ReadySnapshot Before,bool Movement,TaskCompletionSource<object> Completion,NewRebindGuideOperation? Guide=null,int GuidePage=-1,NewRebindMovementOperation Move=NewRebindMovementOperation.Read);
  Pending? pending;int presentationClaimed;
  internal void ClaimPresentation()
  {lock(stateGate){_=CurrentObservation;if(presentationClaimed!=0)throw new InvalidOperationException("queued_presentation_already_owned");presentationClaimed=1;}}
  internal sealed record Inspection(ReadySnapshot Observation,NewRebindGuideCode Code,IReadOnlyList<NewRebindGuideTaskState> Tasks);
  internal sealed record MovementReading(ReadySnapshot Observation,NewRebindMovementCode Code,NewRebindMovementState State);
  internal async Task<Inspection> InspectTasksAsync(ReadySnapshot expected,CancellationToken stop)=>(Inspection)await ReadAsync(expected,false,stop);
  internal async Task<MovementReading> ReadMovementAsync(ReadySnapshot expected,CancellationToken stop)=>(MovementReading)await ReadAsync(expected,true,stop);
  // Explicit commands only. Advance may durably commit a new MapJournal position.
  // No automatic movement loop, retry, or NPC interaction is initiated here.
  internal async Task<MovementReading> MoveAsync(ReadySnapshot expected,NewRebindMovementOperation operation,double x,double z,CancellationToken stop)
  {
   if(operation is not (NewRebindMovementOperation.Destination or NewRebindMovementOperation.Advance or NewRebindMovementOperation.Stop))throw new ArgumentOutOfRangeException(nameof(operation));
   return (MovementReading)await ReadAsync(expected,true,stop,operation,x,z);
  }
  async Task<object> ReadAsync(ReadySnapshot expected,bool movement,CancellationToken stop,NewRebindMovementOperation operation=NewRebindMovementOperation.Read,double x=0,double z=0)
  {
   Pending request;byte[] bytes;
   lock(stateGate)
   {
    stop.ThrowIfCancellationRequested();
    if(!IsCurrent(expected)||pending is not null)throw new InvalidOperationException("queued_inspect_stale_or_busy_not_sent");
    if(taskReady is null||movementReady?.State is null)throw new InvalidOperationException("queued_inspect_not_ready");
    long id=checked(sequence+1);
    bytes=movement?NewRebindMovementProtocol.Encode(new NewRebindMovementRequest(1,NewRebindMovementProtocol.Mode,movementReady.Identity,movementReady.Nonce,id,operation,expected.StoreRevision,expected.RootSha256,x,z)):NewRebindGuideProtocol.Encode(new(7,NewRebindGuideProtocol.Mode,taskReady.SessionIdentity,taskReady.Nonce,id,NewRebindGuideOperation.InspectTasks,expected.StoreRevision,expected.RootSha256,0,0,0,0,""));
    RetireGuidePages();request=new(id,expected,movement,new(TaskCreationOptions.RunContinuationsAsynchronously),Move:operation);pending=request;sequence=id;
   }
   using var timeout=CancellationTokenSource.CreateLinkedTokenSource(stop,deadline.Token);timeout.CancelAfter(TimeSpan.FromSeconds(15));
   using var registration=timeout.Token.Register(()=>{lock(stateGate){if(ReferenceEquals(pending,request))Fail(new OperationCanceledException("queued_inspect_cancelled_or_timed_out"));}});
   try
   {
    await connection.SendPacketForGenerationAsync(generation,new(movement?NewRebindMovementProtocol.Request:NewRebindGuideProtocol.RequestOpcode,bytes),timeout.Token,outcome=>{if(outcome!=GameConnection.BinaryWriteOutcome.SocketWriteCompleted)Fail(new IOException("queued_inspect_write_not_confirmed:"+outcome));});
    return await request.Completion.Task;
   }
   catch(Exception e){Fail(e);throw;}
  }
  static bool MovementCodeMatches(NewRebindMovementOperation operation,NewRebindMovementCode code)=>code==NewRebindMovementCode.Rejected||(operation switch
  {
   NewRebindMovementOperation.Read=>code==NewRebindMovementCode.State,
   NewRebindMovementOperation.Destination=>code==NewRebindMovementCode.Planned,
   NewRebindMovementOperation.Advance=>code is NewRebindMovementCode.Advanced or NewRebindMovementCode.State,
   NewRebindMovementOperation.Stop=>code==NewRebindMovementCode.Stopped,
   _=>false
  });
  internal QueuedUnifiedHandoff(NewRebindTaskTlsLobbyClient issuer,CancellationToken stop)
  {
   if(Volatile.Read(ref issuer.state)!=2||issuer.queuedSelection is not{} witness||Interlocked.CompareExchange(ref issuer.queuedIssued,1,0)!=0)throw new InvalidOperationException("queued_unified_not_issued");
   selected=witness;active=issuer.active;
   if(!issuer.stream.IsAuthenticated||!issuer.stream.IsEncrypted||issuer.stream.IsServer||!active())throw new InvalidOperationException("queued_unified_tls_owner");
   NewRebindUnifiedSelectedClient.ClaimReader(issuer.stream);
   connection.AttachOwnedStream(issuer.stream);generation=connection.CaptureReceiveLease().Generation;
   deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   cancellation=deadline.Token.Register(()=>Fail(new OperationCanceledException("queued_unified_cancelled_or_timed_out")));
  }
  internal Task<ReadySnapshot> Ready=>ready.Task;
  internal bool IsRetired=>Volatile.Read(ref closed)!=0;
  internal ReadySnapshot CurrentObservation
  {
   get{lock(stateGate){if(snapshot is null||!IsCurrent(snapshot))throw new InvalidOperationException("queued_observation_not_current");return snapshot;}}
  }
  // Display-only last confirmed facts remain readable while an action waits.
  // This does not make the snapshot eligible to send another action.
  internal ReadySnapshot ConfirmedObservation
  {
   get{lock(stateGate){if(closed!=0||snapshot is null||!ReferenceEquals(snapshot.Owner,this)||!active()||!connection.Connected||!connection.IsReceiveGeneration(generation))throw new InvalidOperationException("queued_confirmed_observation_retired");return snapshot;}}
  }
  internal int BufferedPacketCount=>connection.Incoming.Count;
  internal async Task SendJoinAsync()
  {
   if(Interlocked.CompareExchange(ref joinSent,1,0)!=0)throw new InvalidOperationException("queued_unified_join_already_sent");
   try
   {
    var join=new NewRebindUnifiedJoin(1,NewRebindUnifiedProtocol.Mode,selected.Unified,selected.Reply.SelectionId,selected.NpcIdentity);
    await connection.SendPacketForGenerationAsync(generation,new(NewRebindUnifiedProtocol.Join,NewRebindUnifiedProtocol.Encode(join)),deadline.Token,outcome=>{if(outcome!=GameConnection.BinaryWriteOutcome.SocketWriteCompleted)Fail(new IOException("queued_unified_join_not_confirmed:"+outcome));});
   }
   catch(Exception e){Fail(e);throw;}
  }
  internal bool IsCurrent(ReadySnapshot value){lock(stateGate)return Volatile.Read(ref closed)==0&&pending is null&&ReferenceEquals(value,snapshot)&&ReferenceEquals(value.Owner,this)&&active()&&connection.Connected&&connection.IsReceiveGeneration(generation);}
  internal void Pump()
  {
   if(Volatile.Read(ref closed)!=0)return;
   if(Interlocked.CompareExchange(ref pumping,1,0)!=0){Fail(new InvalidOperationException("queued_unified_concurrent_dispatch"));return;}
   try
   {
    if(!active()||!connection.Connected||!connection.IsReceiveGeneration(generation)){Fail(new InvalidOperationException("queued_unified_owner_retired"));return;}
    ConnectionReceiveDispatcher.Drain(connection,()=>Volatile.Read(ref closed)==0&&active()&&connection.IsReceiveGeneration(generation),Receive,()=>Fail(new EndOfStreamException("queued_unified_closed")),4,e=>Fail(e),e=>e is InvalidDataException or InvalidOperationException or OperationCanceledException or System.Text.Json.JsonException or GuideOutcomeUnknownException);
   }
   catch(Exception e){Fail(e);throw;}
   finally{Volatile.Write(ref pumping,0);}
  }
  void Receive(Packet packet){lock(stateGate)ReceiveLocked(packet);}
  void ReceiveLocked(Packet packet)
  {
   if(!connection.WasReceivedInGeneration(packet,generation)||Volatile.Read(ref closed)!=0)throw new InvalidDataException("queued_unified_receive_provenance");
   if(snapshot is not null)
   {
    var request=pending??throw new InvalidDataException("queued_inspect_unsolicited_reply");
    if(request.Guide is not null){ReceiveGuideReply(packet,request);return;}
    if(request.Movement)
    {
     if(packet.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("queued_read_movement_opcode");
     var moveReply=NewRebindMovementProtocol.DecodeReply(packet.Payload);var current=moveReply.State;
     if(moveReply.Identity!=movementReady!.Identity||moveReply.Nonce!=movementReady.Nonce||moveReply.RequestId!=request.Id)throw new InvalidDataException("queued_movement_reply_identity_mismatch");
     if(moveReply.Code==NewRebindMovementCode.OutcomeUnknown)throw new InvalidDataException("queued_movement_outcome_unknown_no_retry");
     if(moveReply.Identity!=movementReady!.Identity||moveReply.Nonce!=movementReady.Nonce||moveReply.RequestId!=request.Id||!MovementCodeMatches(request.Move,moveReply.Code)||current is null||current.CharacterId!=snapshot.CharacterId||current.Connection!=snapshot.Connection||current.Map!=snapshot.Map||current.Epoch!=snapshot.Epoch||current.WorldRevision<latestMovement!.WorldRevision||current.StoreRevision<request.Before.StoreRevision||current.StoreRevision==request.Before.StoreRevision&&current.RootSha256!=request.Before.RootSha256)throw new InvalidDataException("queued_read_movement_reply_scope_or_outcome");
     if(request.Move!=NewRebindMovementOperation.Read&&moveReply.Code!=NewRebindMovementCode.Rejected)
     {
      bool advanced=moveReply.Code==NewRebindMovementCode.Advanced;
      if(advanced)
      {
       if(latestMovement.WorldRevision==long.MaxValue||request.Before.StoreRevision==long.MaxValue||current.WorldRevision!=latestMovement.WorldRevision+1||current.StoreRevision!=request.Before.StoreRevision+1||current.RootSha256==request.Before.RootSha256||current.Y!=latestMovement.Y||(current.X==latestMovement.X&&current.Z==latestMovement.Z))throw new InvalidDataException("queued_movement_advance_commit_mismatch");
      }
      else if(current.WorldRevision!=latestMovement.WorldRevision||current.StoreRevision!=request.Before.StoreRevision||current.RootSha256!=request.Before.RootSha256||current.X!=latestMovement.X||current.Y!=latestMovement.Y||current.Z!=latestMovement.Z)throw new InvalidDataException("queued_movement_noncommit_changed_root_or_pose");
      if(moveReply.Code==NewRebindMovementCode.Stopped&&current.Moving)throw new InvalidDataException("queued_movement_stop_still_moving");
     }
     if(!active())throw new InvalidOperationException("queued_read_movement_owner_retired");
     latestMovement=current;
     snapshot=request.Before with{Sequence=request.Id,StoreRevision=current.StoreRevision,RootSha256=current.RootSha256};pending=null;
     request.Completion.TrySetResult(new MovementReading(snapshot,moveReply.Code,current with{}));return;
    }
    if(packet.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("queued_inspect_opcode");
    var reply=NewRebindGuideProtocol.DecodeReply(packet.Payload);
    if(reply.SessionIdentity!=taskReady!.SessionIdentity||reply.Nonce!=taskReady.Nonce||reply.RequestId!=request.Id||reply.Code is not (NewRebindGuideCode.TaskState or NewRebindGuideCode.Rejected)||reply.Pages.Length!=0||reply.StoreRevision<request.Before.StoreRevision||reply.StoreRevision==request.Before.StoreRevision&&reply.RootSha256!=request.Before.RootSha256||reply.Code==NewRebindGuideCode.TaskState&&(reply.StoreRevision!=request.Before.StoreRevision||reply.RootSha256!=request.Before.RootSha256))throw new InvalidDataException("queued_inspect_reply_scope_or_outcome");
    if(!active())throw new InvalidOperationException("queued_inspect_owner_retired");
    snapshot=request.Before with{Sequence=request.Id,StoreRevision=reply.StoreRevision,RootSha256=reply.RootSha256};pending=null;
    request.Completion.TrySetResult(new Inspection(snapshot,reply.Code,Array.AsReadOnly((reply.Tasks??[]).Select(row=>row with{}).ToArray())));return;
   }
   if(taskReady is null)
   {
    if(packet.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("queued_unified_task_ready_order");
    var reply=NewRebindGuideProtocol.DecodeReply(packet.Payload);
    if(reply.Version!=7||reply.Mode!=NewRebindGuideProtocol.Mode||reply.SessionIdentity!=selected.Task||reply.RequestId!=0||reply.Code!=NewRebindGuideCode.Ready||reply.Pages.Length!=0)throw new InvalidDataException("queued_unified_task_ready_scope");
    taskReady=reply;return;
   }
   if(movementReady is not null){if(selected.Roles)ReceiveNpcRolesReady(packet);else ReceiveNpcReady(packet);return;}
   if(packet.Opcode!=NewRebindMovementProtocol.Reply)throw new InvalidDataException("queued_unified_movement_ready_order");
   var move=NewRebindMovementProtocol.DecodeReply(packet.Payload);var state=move.State;
   if(move.Version!=1||move.Mode!=NewRebindMovementProtocol.Mode||move.Identity!=selected.Movement||move.RequestId!=0||move.Code!=NewRebindMovementCode.Ready||state is null||state.CharacterId!=selected.Reply.Character.CharacterId||state.StoreRevision!=taskReady.StoreRevision||state.RootSha256!=taskReady.RootSha256)throw new InvalidDataException("queued_unified_ready_scope");
   if(!active())throw new InvalidOperationException("queued_unified_owner_retired");
   // Stop remains the owner lifetime cancellation; only the handshake timer ends.
   movementReady=move;latestMovement=state;
   if(selected.NpcIdentity is not null)return;
   CompleteReady(state);
  }
  void CompleteReady(NewRebindMovementState state)
  {
   snapshot=new(this,state.CharacterId,state.Map,state.Epoch,state.Connection,state.StoreRevision,state.RootSha256);
   deadline.CancelAfter(Timeout.InfiniteTimeSpan);ready.TrySetResult(snapshot);
  }
  void Fail(Exception error){lock(stateGate){if(Interlocked.Exchange(ref closed,1)!=0)return;RetireGuidePages();try{connection.Dispose();}finally{ready.TrySetException(error);pending?.Completion.TrySetException(error);pending=null;}}}
  public void Dispose(){try{Fail(new ObjectDisposedException(nameof(QueuedUnifiedHandoff)));}finally{try{cancellation.Dispose();}finally{deadline.Dispose();}}}
 }
}

// Borrows one queued owner. No reader, Pump, mutation methods or transport disposal.
internal sealed class NewRebindQueuedTaskReadSource:INewRebindTaskReadSource
{
 readonly NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff client;
 NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.ReadySnapshot? observation;
 NewRebindGuideSelectedClient.TaskSnapshot? snapshot;int reading;
 internal NewRebindQueuedTaskReadSource(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff client)
 {
  ArgumentNullException.ThrowIfNull(client);_=client.CurrentObservation;
  client.ClaimPresentation();
  this.client=client;
 }
 public async Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop)
 {
  if(Interlocked.CompareExchange(ref reading,1,0)!=0)throw new InvalidOperationException("queued_task_read_source_pending");
  try
  {
   var expected=client.CurrentObservation;var reply=await client.InspectTasksAsync(expected,stop);
   if(reply.Code!=NewRebindGuideCode.TaskState||!client.IsCurrent(reply.Observation))throw new InvalidOperationException("queued_task_read_not_confirmed");
   observation=reply.Observation;
   return snapshot=new(this,observation.StoreRevision,observation.RootSha256,Array.AsReadOnly(reply.Tasks.Select(row=>row with{}).ToArray()));
  }
  finally{Volatile.Write(ref reading,0);}
 }
 public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot value)=>Volatile.Read(ref reading)==0&&ReferenceEquals(value,snapshot)&&ReferenceEquals(value.Owner,this)&&observation is not null&&client.IsCurrent(observation);
}
