using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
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
 // One Join after a real lobby selection. No client credential/path or reconstruction
 // of authorization from the public selection ID is permitted.
 internal static async Task<MultiPartSelectedFrameRoute?> AcceptSelectedAsync(Stream transport,NewConfiguredManualLevelWorldSave save,
  NewOrdinaryCharacterSelectionAuthorization authorization,object hostGate,Func<MapJournal> enterAuthenticatedMap,
  Func<TrustedCombatContext> liveContext,Func<bool> active,CancellationToken cancellation,Func<long>? milliseconds=null)
 {
  var packet=await FrameCodec.ReadAsync(transport,cancellation);
  if(packet is null)return null;
  if(packet.Opcode!=NewMultiPartEquipmentTransport.Join)throw new InvalidDataException("multipart_join_opcode");
  var request=NewMultiPartEquipmentProtocol.DecodeJoin(packet.Payload);
  NewMultiPartSelectionJoinReply reply;MultiPartSelectedFrameRoute? route=null;bool entering=false;
  if(request.SessionIdentity!=MultiPartEquipmentSessionFactory.IdentitySha256)
   reply=new(1,NewMultiPartEquipmentProtocol.Mode,NewMultiPartJoinCode.Rejected,MultiPartEquipmentSessionFactory.IdentitySha256,null);
  else
  {
   try
   {
    lock(hostGate)
    {
     route=Create(transport,save,authorization,request.SelectionId,request.Mode,hostGate,()=>{entering=true;return enterAuthenticatedMap();},liveContext,active,milliseconds);
     var root=save.Aggregate.Read();var p=root.MultiEquipment!;NewMultiPartEquipmentView? item=null;
     if(p.Instance is{} instance)
     {
      var receipt=p.Moves is{} moves&&!moves.IsDefaultOrEmpty?moves[^1]:p.Claim!;
      item=new(root.StoreRevision,root.AggregateSha256,instance.InstanceId,instance.Generation,p.Locations[0],receipt.ReceiptSha256);
     }
     reply=new(1,NewMultiPartEquipmentProtocol.Mode,NewMultiPartJoinCode.Accepted,MultiPartEquipmentSessionFactory.IdentitySha256,new(root.CharacterId,root.ConnectionGeneration,(uint)root.Position.MapId,root.Position.MapEpoch,root.Position.Revision,root.StoreRevision,root.AggregateSha256,item));
    }
   }
   catch(Exception e) when(e is InvalidOperationException or QuestStoreConflictException or QuestStoreFaultedException or IOException)
   {
    route?.Dispose();route=null;
    reply=new(1,NewMultiPartEquipmentProtocol.Mode,entering||save.IsFaulted?NewMultiPartJoinCode.OutcomeUnknown:NewMultiPartJoinCode.Rejected,MultiPartEquipmentSessionFactory.IdentitySha256,null);
   }
  }
  // A failed write may already have reached the peer. Never attempt a second reply.
  try{await FrameCodec.WriteAsync(transport,NewMultiPartEquipmentTransport.JoinReply,NewMultiPartEquipmentProtocol.EncodeJoinReply(reply),cancellation);return route;}
  catch{route?.Dispose();throw;}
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
