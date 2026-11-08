using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;

// Dedicated authenticated stream adapter. A trusted Host supplies the already
// decoded negotiation/selection fields and owns map/core lifetime. No listener,
// credential lookup, character-path lookup or default Host registration here.
internal sealed class MultiPartSelectedFrameRoute:IDisposable
{
 readonly Stream transport;readonly MultiPartEquipmentService service;int reading;volatile bool closed;
 MultiPartSelectedFrameRoute(Stream transport,MultiPartEquipmentService service){this.transport=transport;this.service=service;}
 internal static MultiPartSelectedFrameRoute Create(Stream transport,NewConfiguredManualLevelWorldSave save,
  NewOrdinaryCharacterSelectionAuthorization authorization,string selectionId,string negotiatedMode,object hostGate,
  Func<MapJournal> enterAuthenticatedMap,Func<TrustedCombatContext> liveContext,Func<bool> active,Func<long>? milliseconds=null)
 {
  ArgumentNullException.ThrowIfNull(transport);ArgumentNullException.ThrowIfNull(save);ArgumentNullException.ThrowIfNull(authorization);
  ArgumentNullException.ThrowIfNull(hostGate);ArgumentNullException.ThrowIfNull(enterAuthenticatedMap);ArgumentNullException.ThrowIfNull(liveContext);ArgumentNullException.ThrowIfNull(active);
  lock(hostGate)
  {
   if(negotiatedMode!=NewMultiPartEquipmentTransport.Mode||!save.Aggregate.IsMultiPartEquipmentProfile||!active())throw new InvalidOperationException("multipart_route_negotiation");
   if(!save.AuthorizeDirectorySelection(authorization,transport,selectionId,""))throw new InvalidOperationException("multipart_route_selection_authorization");
   var journal=enterAuthenticatedMap();
   var service=MultiPartEquipmentSessionFactory.Create(hostGate,save.Aggregate,save.OwnerLease!,journal,liveContext,active,MultiPartEquipmentSessionFactory.IdentitySha256,milliseconds);
   return new(transport,service);
  }
 }
 // Exactly one reader per stream. The caller must not multiplex another Host reader.
 internal async Task<bool> ProcessNextAsync(CancellationToken cancellation=default)
 {
  if(Interlocked.Exchange(ref reading,1)!=0)throw new InvalidOperationException("multipart_route_concurrent_reader");
  try
  {
   if(closed)throw new ObjectDisposedException(nameof(MultiPartSelectedFrameRoute));
   var packet=await FrameCodec.ReadAsync(transport,cancellation);
   if(packet is null){Dispose();return false;}
   if(packet.Opcode!=NewMultiPartEquipmentTransport.Request)throw new InvalidDataException("multipart_route_opcode");
   var bytes=service.HandleFrame(packet.Payload);
   await FrameCodec.WriteAsync(transport,NewMultiPartEquipmentTransport.Reply,bytes,cancellation);
   if(NewMultiPartEquipmentProtocol.DecodeReply(bytes).Code==NewMultiPartReplyCode.OutcomeUnknown){Dispose();return false;}
   return true;
  }
  catch{Dispose();throw;}
  finally{Volatile.Write(ref reading,0);}
 }
 public void Dispose(){closed=true;service.Dispose();}
}
