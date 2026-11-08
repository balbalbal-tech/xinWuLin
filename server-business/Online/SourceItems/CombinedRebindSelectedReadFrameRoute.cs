using System.Runtime.CompilerServices;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.SourceItems;

// A dedicated already-authenticated transport, never a second reader on the
// ordinary game connection. The caller transfers ownership of stream and gate.
internal sealed class CombinedRebindSelectedReadFrameRoute : IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> claimed=new();
 readonly Stream stream;readonly CombinedRebindAuthenticatedReadGate gate;
 readonly CombinedRebindAuthenticatedReadGate.Selection selection;
 int reading,closed;long lastRequest;
 internal CombinedRebindSelectedReadFrameRoute(Stream stream,CombinedRebindAuthenticatedReadGate gate,CombinedRebindAuthenticatedReadGate.Selection selection)
 {
  gate.ValidateSelection(selection,stream);
  lock(claimed){if(claimed.TryGetValue(stream,out _))throw new InvalidOperationException("rebind_read_stream_already_claimed");claimed.Add(stream,new object());}
  this.stream=stream;this.gate=gate;this.selection=selection;
 }
 internal async Task<bool> ProcessNextAsync(CancellationToken stop)
 {
  if(Interlocked.Exchange(ref reading,1)!=0)throw new InvalidOperationException("rebind_read_concurrent_reader");
  try
  {
   ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);
   gate.ValidateSelection(selection,stream);
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   var packet=await FrameCodec.ReadAsync(stream,deadline.Token);
   if(packet is null){Dispose();return false;}
   if(packet.Opcode!=NewCombinedRebindReadProtocol.Request)throw new InvalidDataException("rebind_read_opcode");
   var request=NewCombinedRebindReadProtocol.DecodeRequest(packet.Payload);
   if(request.RequestId<=lastRequest)throw new InvalidDataException("rebind_read_request_order");
   var d=gate.Read(selection,stream);
   if(request.Identity!=d.SessionIdentity||request.CharacterId!=d.CharacterId||request.RootRevision!=d.StoreRevision||request.RootSha256!=d.RootSha256)throw new InvalidDataException("rebind_read_root_scope");
   var reply=NewCombinedRebindReadProtocol.Encode(new NewCombinedRebindReadReply(1,NewCombinedRebindReadProtocol.Mode,d.SessionIdentity,request.RequestId,d.CharacterId,d.StoreRevision,d.RootSha256,d.Name,d.Career,d.TotalExperience,false,false));
   lastRequest=request.RequestId;
   await FrameCodec.WriteAsync(stream,NewCombinedRebindReadProtocol.Reply,reply,deadline.Token);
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
