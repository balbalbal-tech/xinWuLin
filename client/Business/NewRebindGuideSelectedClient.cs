using System.Net.Security;
using System.Runtime.CompilerServices;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Optional dedicated task-channel client, started only after the TLS lobby and
// map/channel handoffs finish. Never attach beside GameConnection's receiver.
internal sealed class NewRebindGuideSelectedClient:IDisposable
{
 internal const int ProtocolVersion=2;
 internal const string ProtocolMode="NEW-rebind-guide1267-source-contact-visit-v2";
 static readonly ConditionalWeakTable<Stream,object> readers=new();
 readonly Stream stream;readonly string identity,nonce;readonly Func<bool> active;
 readonly SemaphoreSlim serial=new(1,1);long sequence;int closed;
 NewRebindGuideReply current;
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
 async Task<NewRebindGuideReply> Request(NewRebindGuideOperation operation,CancellationToken stop)
 {
  await serial.WaitAsync(stop);
  try
  {
   Ready();var before=current;long id=checked(++sequence);
   var request=new NewRebindGuideRequest(ProtocolVersion,ProtocolMode,identity,nonce,id,operation,before.StoreRevision,before.RootSha256,0,0,0,0,"");
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   await FrameCodec.WriteAsync(stream,NewRebindGuideProtocol.RequestOpcode,NewRebindGuideProtocol.Encode(request),deadline.Token);
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);Ready();
   if(frame is null||frame.Opcode!=NewRebindGuideProtocol.ReplyOpcode)throw new InvalidDataException("rebind_client_reply_opcode");
   var reply=NewRebindGuideProtocol.DecodeReply(frame.Payload);
   var expected=operation==NewRebindGuideOperation.Cancel?NewRebindGuideCode.Cancelled:NewRebindGuideCode.Visited;
   if(reply.Version!=ProtocolVersion||reply.Mode!=ProtocolMode||reply.SessionIdentity!=identity||reply.Nonce!=nonce||reply.RequestId!=id||reply.Pages.Length!=0||reply.Code!=expected&&reply.Code is not(NewRebindGuideCode.Rejected or NewRebindGuideCode.OutcomeUnknown))throw new InvalidDataException("rebind_client_reply_scope");
   if(reply.Code==NewRebindGuideCode.OutcomeUnknown){Dispose();return reply;}
   if(reply.StoreRevision<before.StoreRevision||reply.StoreRevision==before.StoreRevision&&reply.RootSha256!=before.RootSha256)throw new InvalidDataException("rebind_client_root_regression");
   Volatile.Write(ref current,reply);return reply;
  }
  catch{Dispose();throw;}finally{serial.Release();}
 }
 void Ready(){ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);if(!active())throw new InvalidOperationException("rebind_client_selection_retired");}
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)==0)stream.Dispose();}
}
