using System.Runtime.CompilerServices;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.StarterStory;

// A dedicated already-authenticated transport, never a second reader on the
// ordinary game connection. The caller transfers ownership of stream and gate.
internal sealed class GsSelectedReadFrameRoute : IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> claimed=new();
 readonly Stream stream;readonly GsAuthenticatedReadGate gate;
 readonly GsAuthenticatedReadGate.Selection selection;
 int reading,closed;long lastRequest;
 internal GsSelectedReadFrameRoute(Stream stream,GsAuthenticatedReadGate gate,GsAuthenticatedReadGate.Selection selection)
 {
  gate.ValidateSelection(selection,stream);
  lock(claimed){if(claimed.TryGetValue(stream,out _))throw new InvalidOperationException("gs_read_stream_already_claimed");claimed.Add(stream,new object());}
  this.stream=stream;this.gate=gate;this.selection=selection;
 }
 internal async Task<bool> ProcessNextAsync(CancellationToken stop)
 {
  if(Interlocked.Exchange(ref reading,1)!=0)throw new InvalidOperationException("gs_read_concurrent_reader");
  try
  {
   ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);
   gate.ValidateSelection(selection,stream);
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   var packet=await FrameCodec.ReadAsync(stream,deadline.Token);
   if(packet is null){Dispose();return false;}
   if(packet.Opcode!=NewGsReadTransport.Request)throw new InvalidDataException("gs_read_opcode");
   var request=NewGsPrerequisiteReadProtocol.DecodeRequest(packet.Payload);
   if(request.RequestId<=lastRequest)throw new InvalidDataException("gs_read_request_order");
   var reply=gate.Query(selection,stream,packet.Payload);
   lastRequest=request.RequestId;
   await FrameCodec.WriteAsync(stream,NewGsReadTransport.Reply,reply,deadline.Token);
   return true;
  }
  catch{Dispose();throw;}
  finally{Volatile.Write(ref reading,0);}
 }
 public void Dispose()
 {
  if(Interlocked.Exchange(ref closed,1)!=0)return;
  try{stream.Dispose();}finally{gate.Dispose();}
 }
}
