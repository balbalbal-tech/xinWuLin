using System.Net.Security;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Optional dedicated task-channel client, started only after the TLS lobby and
// map/channel handoffs finish. Never attach beside GameConnection's receiver.
internal sealed class NewRebindGuideSelectedClient:INewRebindGuideExchange
{
 NewRebindGuideObservation INewRebindGuideExchange.Current {get{var r=Current;return new(r.RequestId,r.StoreRevision,r.RootSha256);}}
 Task<NewRebindGuideReply> INewRebindGuideExchange.BeginBoundAsync(uint q,long e,long x,CancellationToken s)=>BeginBoundAsync(q,e,x,s);
 Task<NewRebindGuideReply> INewRebindGuideExchange.AcknowledgeBoundAsync(int p,long x,CancellationToken s)=>AcknowledgeBoundAsync(p,x,s);
 Task<NewRebindGuideReply> INewRebindGuideExchange.AcceptBoundAsync(uint q,long x,CancellationToken s)=>AcceptBoundAsync(q,x,s);
 Task<NewRebindGuideReply> INewRebindGuideExchange.CancelBoundAsync(long x,CancellationToken s)=>CancelBoundAsync(x,s);
 Task<NewRebindGuideReply> INewRebindGuideExchange.RestoreBoundAsync(long x,CancellationToken s)=>RestoreBoundAsync(x,s);
 Task<TaskSnapshot> INewRebindTaskReadSource.ReadTasksAsync(CancellationToken s)=>ReadTasksAsync(s);
 bool INewRebindTaskReadSource.IsCurrent(TaskSnapshot s)=>IsCurrent(s);
 internal const int ProtocolVersion=7;
 internal const string ProtocolMode="NEW-rebind-guide1267-1269-explicit-restore-v7";
 static readonly ConditionalWeakTable<Stream,object> readers=new();
 readonly Stream stream;readonly string identity,nonce;readonly Func<bool> active;
 readonly SemaphoreSlim serial=new(1,1);long sequence;int closed;
 NewRebindGuideReply current;
 NewRebindGuidePage[] pages=[];
 NewRebindGuideSelectedClient(Stream stream,string identity,Func<bool> active,NewRebindGuideReply ready)
 {this.stream=stream;this.identity=identity;this.active=active;nonce=ready.Nonce;current=ready;}
 internal static async Task<NewRebindGuideSelectedClient> OpenAsync(Stream stream,string expectedIdentity,Func<bool> active,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(active);
  lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("rebind_client_stream_claimed");readers.Add(stream,new());}
  try
  {
   if(stream is not SslStream tls||!tls.IsAuthenticated||!tls.IsEncrypted||tls.IsServer)throw new InvalidOperationException("rebind_client_tls_required");
   if(!active())throw new InvalidOperationException("rebind_client_selection_retired");
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);
   if(frame is null||frame.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("rebind_client_ready_opcode");
   var ready=NewRebindGuideProtocol.DecodeReply(frame.Payload);
   if(!active()||ready.Version!=ProtocolVersion||ready.Mode!=ProtocolMode||ready.SessionIdentity!=expectedIdentity||ready.Code!=NewRebindGuideCode.Ready||ready.RequestId!=0||ready.Pages.Length!=0)throw new InvalidDataException("rebind_client_ready_scope");
   return new(stream,expectedIdentity,active,ready);
  }
  catch{stream.Dispose();throw;}
 }
 internal NewRebindGuideReply Current{get{Ready();return Volatile.Read(ref current);}}
 internal Task<NewRebindGuideReply> CancelAsync(CancellationToken stop)=>Request(NewRebindGuideOperation.Cancel,stop);
 internal Task<NewRebindGuideReply> VisitAsync(CancellationToken stop)=>Request(NewRebindGuideOperation.Visit1267,stop);
 internal Task<NewRebindGuideReply> BeginAsync(long entity,CancellationToken stop)=>Request(NewRebindGuideOperation.Begin1267,stop,entity);
 internal Task<NewRebindGuideReply> AcknowledgeAsync(int page,CancellationToken stop)=>Request(NewRebindGuideOperation.Acknowledge,stop,pageIndex:page);
 internal Task<NewRebindGuideReply> AcceptAsync(CancellationToken stop)=>Request(NewRebindGuideOperation.Accept1267,stop);
 internal Task<NewRebindGuideReply> BeginSubmitAsync(long entity,CancellationToken stop)=>Request(NewRebindGuideOperation.BeginSubmit1267,stop,entity);
 internal Task<NewRebindGuideReply> SubmitAsync(CancellationToken stop)=>Request(NewRebindGuideOperation.Submit1267,stop);
 internal Task<NewRebindGuideReply> Begin1268Async(long entity,CancellationToken stop)=>Request(NewRebindGuideOperation.Begin1268,stop,entity);
 internal Task<NewRebindGuideReply> Accept1268Async(CancellationToken stop)=>Request(NewRebindGuideOperation.Accept1268,stop);
 internal Task<NewRebindGuideReply> Visit1268Async(CancellationToken stop)=>Request(NewRebindGuideOperation.Visit1268,stop);
 internal Task<NewRebindGuideReply> BeginSubmit1268Async(long entity,CancellationToken stop)=>Request(NewRebindGuideOperation.BeginSubmit1268,stop,entity);
 internal Task<NewRebindGuideReply> Submit1268Async(CancellationToken stop)=>Request(NewRebindGuideOperation.Submit1268,stop);
 internal Task<NewRebindGuideReply> Begin1269Async(long entity,CancellationToken stop)=>Request(NewRebindGuideOperation.Begin1269,stop,entity);
 internal Task<NewRebindGuideReply> Accept1269Async(CancellationToken stop)=>Request(NewRebindGuideOperation.Accept1269,stop);
 internal Task<NewRebindGuideReply> Visit1269Async(CancellationToken stop)=>Request(NewRebindGuideOperation.Visit1269,stop);
 internal Task<NewRebindGuideReply> BeginSubmit1269Async(long entity,CancellationToken stop)=>Request(NewRebindGuideOperation.BeginSubmit1269,stop,entity);
 internal Task<NewRebindGuideReply> Submit1269Async(CancellationToken stop)=>Request(NewRebindGuideOperation.Submit1269,stop);
 // UI intents capture the last admitted reply before queueing. Recheck only
 // after acquiring the single-request gate; stale local intents send no frame.
 internal Task<NewRebindGuideReply> BeginBoundAsync(uint quest,long entity,long expected,CancellationToken stop)=>Request(quest switch{1267=>NewRebindGuideOperation.Begin1267,1268=>NewRebindGuideOperation.Begin1268,1269=>NewRebindGuideOperation.Begin1269,_=>throw new InvalidOperationException("rebind_client_quest")},stop,entity,expectedReply:expected);
 internal Task<NewRebindGuideReply> AcknowledgeBoundAsync(int page,long expected,CancellationToken stop)=>Request(NewRebindGuideOperation.Acknowledge,stop,pageIndex:page,expectedReply:expected);
 internal Task<NewRebindGuideReply> AcceptBoundAsync(uint quest,long expected,CancellationToken stop)=>Request(quest switch{1267=>NewRebindGuideOperation.Accept1267,1268=>NewRebindGuideOperation.Accept1268,1269=>NewRebindGuideOperation.Accept1269,_=>throw new InvalidOperationException("rebind_client_quest")},stop,expectedReply:expected);
 internal Task<NewRebindGuideReply> CancelBoundAsync(long expected,CancellationToken stop)=>Request(NewRebindGuideOperation.Cancel,stop,expectedReply:expected);
 // Recovery is an explicit UI/composition intent, never called by Open or retry.
 internal Task<NewRebindGuideReply> RestoreBoundAsync(long expected,CancellationToken stop)=>Request(NewRebindGuideOperation.Restore,stop,expectedReply:expected);
 internal sealed record TaskSnapshot(object Owner,long StoreRevision,string RootSha256,IReadOnlyList<NewRebindGuideTaskState> Rows);
 internal async Task<TaskSnapshot> ReadTasksAsync(CancellationToken stop)
 {
  var reply=await Request(NewRebindGuideOperation.InspectTasks,stop);
  if(reply.Code!=NewRebindGuideCode.TaskState||reply.Tasks is null)throw new InvalidOperationException("rebind_client_read_not_confirmed");
  return new(this,reply.StoreRevision,reply.RootSha256,Array.AsReadOnly(reply.Tasks.Select(r=>r with{}).ToArray()));
 }
 internal bool IsCurrent(TaskSnapshot snapshot)
 {
  try{Ready();return ReferenceEquals(snapshot.Owner,this)&&current.StoreRevision==snapshot.StoreRevision&&current.RootSha256==snapshot.RootSha256;}
  catch(ObjectDisposedException){return false;}catch(InvalidOperationException){return false;}
 }
 async Task<NewRebindGuideReply> Request(NewRebindGuideOperation operation,CancellationToken stop,long entity=0,int pageIndex=0,long? expectedReply=null)
 {
  await serial.WaitAsync(stop);
  try
  {
   Ready();var before=current;if(expectedReply is{} expectedId&&expectedId!=before.RequestId)throw new NewRebindGuideStaleIntentException();
   NewRebindGuidePage? page=null;
   if(operation==NewRebindGuideOperation.Acknowledge){if(pageIndex<0||pageIndex>=pages.Length)throw new InvalidOperationException("rebind_client_page_unavailable");page=pages[pageIndex];}
   long id=checked(++sequence);
   var request=new NewRebindGuideRequest(ProtocolVersion,ProtocolMode,identity,nonce,id,operation,before.StoreRevision,before.RootSha256,entity,pageIndex,page?.Group??0,page?.Dialogue??0,page?.TextSha256??"");
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   await FrameCodec.WriteAsync(stream,NewRebindGuideProtocol.RequestOpcode,NewRebindGuideProtocol.Encode(request),deadline.Token);
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);Ready();
   if(frame is null||frame.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("rebind_client_reply_opcode");
   var reply=NewRebindGuideProtocol.DecodeReply(frame.Payload);
   var expected=operation switch{
    NewRebindGuideOperation.Cancel=>NewRebindGuideCode.Cancelled,
    NewRebindGuideOperation.Restore=>NewRebindGuideCode.Restored,
    NewRebindGuideOperation.InspectTasks=>NewRebindGuideCode.TaskState,
    NewRebindGuideOperation.Visit1267 or NewRebindGuideOperation.Visit1268 or NewRebindGuideOperation.Visit1269=>NewRebindGuideCode.Visited,
    NewRebindGuideOperation.Begin1267 or NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.Begin1269=>NewRebindGuideCode.Pages,
    NewRebindGuideOperation.Acknowledge=>NewRebindGuideCode.Acknowledged,
    NewRebindGuideOperation.Accept1267 or NewRebindGuideOperation.Accept1268 or NewRebindGuideOperation.Accept1269=>NewRebindGuideCode.Applied,
    NewRebindGuideOperation.BeginSubmit1267 or NewRebindGuideOperation.BeginSubmit1268 or NewRebindGuideOperation.BeginSubmit1269=>NewRebindGuideCode.SubmitReady,
    NewRebindGuideOperation.Submit1267 or NewRebindGuideOperation.Submit1268 or NewRebindGuideOperation.Submit1269=>NewRebindGuideCode.Submitted,
    _=>throw new InvalidOperationException("rebind_client_operation")};
   if(reply.Version!=ProtocolVersion||reply.Mode!=ProtocolMode||reply.SessionIdentity!=identity||reply.Nonce!=nonce||reply.RequestId!=id||reply.Code!=expected&&reply.Code is not(NewRebindGuideCode.Rejected or NewRebindGuideCode.OutcomeUnknown))throw new InvalidDataException("rebind_client_reply_scope");
   if(reply.Code==NewRebindGuideCode.Pages){if(reply.Pages.Length!=(operation switch{NewRebindGuideOperation.Begin1267=>4,NewRebindGuideOperation.Begin1268=>2,NewRebindGuideOperation.Begin1269=>1,_=>0})||reply.Pages.Any(p=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(p.Text))).ToLowerInvariant()!=p.TextSha256))throw new InvalidDataException("rebind_client_source_pages");}
   else if(reply.Pages.Length!=0)throw new InvalidDataException("rebind_client_unexpected_pages");
   if(reply.Code==NewRebindGuideCode.OutcomeUnknown){Dispose();return reply;}
   if(reply.StoreRevision<before.StoreRevision||reply.StoreRevision==before.StoreRevision&&reply.RootSha256!=before.RootSha256)throw new InvalidDataException("rebind_client_root_regression");
   if(reply.Code==NewRebindGuideCode.Submitted&&reply.StoreRevision<=before.StoreRevision)throw new InvalidDataException("rebind_client_submit_without_commit");
   if(reply.Code==NewRebindGuideCode.Restored&&(reply.StoreRevision!=checked(before.StoreRevision+1)||reply.RootSha256==before.RootSha256))throw new InvalidDataException("rebind_client_restore_without_single_commit");
   // Only Submitted carries the durable receipt. SubmitReady is not a payout;
   // neither a rejected response nor an unknown outcome is retried here.
   if(reply.Code==NewRebindGuideCode.Pages)pages=reply.Pages.ToArray();
   else if(operation is NewRebindGuideOperation.Begin1267 or NewRebindGuideOperation.Begin1268 or NewRebindGuideOperation.Begin1269 or NewRebindGuideOperation.Cancel or NewRebindGuideOperation.Restore or NewRebindGuideOperation.Accept1267 or NewRebindGuideOperation.Accept1268 or NewRebindGuideOperation.Accept1269)pages=[];
   Volatile.Write(ref current,reply);return reply;
  }
  catch(NewRebindGuideStaleIntentException){throw;}
  catch{Dispose();throw;}finally{serial.Release();}
 }
 void Ready(){ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);if(!active())throw new InvalidOperationException("rebind_client_selection_retired");}
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0)stream.Dispose();}
}

// Definite local rejection: raised before sequence allocation or frame write.
internal sealed class NewRebindGuideStaleIntentException:InvalidOperationException
{internal NewRebindGuideStaleIntentException():base("rebind_client_stale_unsent_intent"){} }

// Presentation exchanges carry real observation fences, never a second receiver.
internal sealed record NewRebindGuideObservation(long RequestId,long StoreRevision,string RootSha256);
// Read-only presentation capability; it does not own or dispose the transport.
internal interface INewRebindTaskReadSource
{
 Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken stop);
 bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot snapshot);
}
internal interface INewRebindGuideExchange:INewRebindTaskReadSource,IDisposable
{
 NewRebindGuideObservation Current{get;}
 Task<NewRebindGuideReply> BeginBoundAsync(uint quest,long entity,long expected,CancellationToken stop);
 Task<NewRebindGuideReply> AcknowledgeBoundAsync(int page,long expected,CancellationToken stop);
 Task<NewRebindGuideReply> AcceptBoundAsync(uint quest,long expected,CancellationToken stop);
 Task<NewRebindGuideReply> CancelBoundAsync(long expected,CancellationToken stop);
 Task<NewRebindGuideReply> RestoreBoundAsync(long expected,CancellationToken stop);
}
