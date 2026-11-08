using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.SourceItems;
// Explicit alternative after the directory reader exits. Never run beside the
// task channel. This object owns selection, movement authority and TLS lifetime.
internal sealed class RebindMovementFrameRoute:IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> readers=new();
 internal static string IdentitySha256=>G.Policy.Hash(new{Version=1,Wire=NewRebindMovementProtocol.Mode,Movement=RebindMobileMapSession.IdentitySha256,Task=false,Equipment=false,Upgrade=false});
 readonly SslStream stream;readonly NewRebindTaskTlsSelection selection;readonly RebindMobileMapSession mobile;
 readonly string nonce=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();long watermark;int reading,closed;bool externalReader;
 RebindMovementFrameRoute(SslStream stream,NewRebindTaskTlsSelection selection,RebindMobileMapSession mobile){this.stream=stream;this.selection=selection;this.mobile=mobile;}
 internal static RebindMovementFrameRoute AttachDispatcher(SslStream stream,NewRebindTaskTlsSelection selection,RebindMobileMapSession mobile)
 {lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("movement_reader_claimed");readers.Add(stream,new());}return new(stream,selection,mobile){externalReader=true};}
 internal Task StartDispatcherAsync(CancellationToken stop)=>FrameCodec.WriteAsync(stream,NewRebindMovementProtocol.Reply,NewRebindMovementProtocol.Encode(Response(0,NewRebindMovementCode.Ready)),stop);
 internal static async Task<RebindMovementFrameRoute> AcceptAsync(SslStream stream,NewRebindTaskTlsSelection selection,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,CancellationToken stop)
 {
  lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("movement_reader_claimed");readers.Add(stream,new());}
  RebindMovementFrameRoute? result=null;
  try
  {
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);if(frame?.Opcode!=NewRebindMovementProtocol.Join)throw new InvalidDataException("movement_join_opcode");
   var join=NewRebindMovementProtocol.DecodeJoin(frame.Payload);if(join.Identity!=IdentitySha256)throw new InvalidDataException("movement_explicit_identity");
   var mobile=RebindMobileMapSession.Enter(stream,selection.Game.WorldSave,selection.Authorization,join.SelectionId,RebindMobileMapSession.IdentitySha256,catalog,population);
   result=new(stream,selection,mobile);await FrameCodec.WriteAsync(stream,NewRebindMovementProtocol.Reply,NewRebindMovementProtocol.Encode(result.Response(0,NewRebindMovementCode.Ready)),deadline.Token);return result;
  }
  catch{if(result is not null)result.Dispose();else{selection.Dispose();stream.Dispose();}throw;}
 }
 NewRebindMovementReply Response(long id,NewRebindMovementCode code)
 {
  var r=mobile.ReadCurrent();var p=r.Position;
  return new(1,NewRebindMovementProtocol.Mode,IdentitySha256,nonce,id,code,new(r.CharacterId,r.ConnectionGeneration,(uint)p.MapId,p.MapEpoch,p.Revision,r.StoreRevision,r.AggregateSha256,p.X,p.Y,p.Z,mobile.Moving));
 }
 internal Task<bool> ProcessNextAsync(CancellationToken stop)=>ProcessAsync(null,false,stop);
 internal Task<bool> ProcessFrameAsync(Packet frame,CancellationToken stop)=>ProcessAsync(frame,true,stop);
 async Task<bool> ProcessAsync(Packet? supplied,bool dispatched,CancellationToken stop)
 {
  if(dispatched!=externalReader)throw new InvalidOperationException("movement_reader_mode");
  if(Interlocked.Exchange(ref reading,1)!=0)throw new InvalidOperationException("movement_concurrent_reader");
  try
  {
   ObjectDisposedException.ThrowIf(Volatile.Read(ref closed)!=0,this);var frame=dispatched?supplied:await FrameCodec.ReadAsync(stream,stop);if(frame is null){Dispose();return false;}if(frame.Opcode!=NewRebindMovementProtocol.Request)throw new InvalidDataException("movement_opcode");
   var request=NewRebindMovementProtocol.DecodeRequest(frame.Payload);if(request.Identity!=IdentitySha256||request.Nonce!=nonce||request.RequestId<=watermark)throw new InvalidDataException("movement_scope_or_replay");watermark=request.RequestId;
   NewRebindMovementReply reply;bool uncertain=false;
   try
   {
    var root=mobile.ReadCurrent();var code=NewRebindMovementCode.Rejected;
    if(root.StoreRevision==request.StoreRevision&&root.AggregateSha256==request.RootSha256)
    {
     switch(request.Operation)
     {
      case NewRebindMovementOperation.Destination:code=mobile.RequestDestination(request.StoreRevision,request.RootSha256,request.DestinationX,request.DestinationZ)?NewRebindMovementCode.Planned:NewRebindMovementCode.Rejected;break;
      case NewRebindMovementOperation.Advance:code=mobile.Advance()?NewRebindMovementCode.Advanced:NewRebindMovementCode.State;break;
      case NewRebindMovementOperation.Stop:mobile.Stop();code=NewRebindMovementCode.Stopped;break;
      case NewRebindMovementOperation.Read:code=NewRebindMovementCode.State;break;
     }
    }
    reply=Response(request.RequestId,code);
   }
   catch{uncertain=true;reply=new(1,NewRebindMovementProtocol.Mode,IdentitySha256,nonce,request.RequestId,NewRebindMovementCode.OutcomeUnknown,null);}
   await FrameCodec.WriteAsync(stream,NewRebindMovementProtocol.Reply,NewRebindMovementProtocol.Encode(reply),stop);if(uncertain){Dispose();return false;}return true;
  }
  catch{Dispose();throw;}finally{Volatile.Write(ref reading,0);}
 }
 public void Dispose(){if(Interlocked.Exchange(ref closed,1)!=0)return;if(externalReader)return;try{mobile.Dispose();}finally{try{selection.Dispose();}finally{stream.Dispose();}}}
}
