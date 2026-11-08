using System.Net.Security;using System.Runtime.CompilerServices;using System.Text.Json;using System.Security.Cryptography;
using Jianxia2.Shared;using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Explicit opt-in on an already authenticated TLS client stream. Owns the single
// lobby reader until a one-way handoff; never opens or reconnects a socket itself.
internal sealed partial class NewRebindTaskTlsLobbyClient:IDisposable
{
 internal sealed record Listing(object Owner,string DirectoryId,long Revision,IReadOnlyList<NewCharacterDirectoryRow> Rows);
 static readonly ConditionalWeakTable<Stream,object> readers=new();
 readonly SslStream stream;readonly SemaphoreSlim serial=new(1,1);readonly Func<bool> active;
 string session="";long sequence;int state;Listing listing=null!;
 NewRebindTaskTlsLobbyClient(SslStream stream,Func<bool> active){this.stream=stream;this.active=active;}
 internal Listing Current{get{Ready();return listing;}}
 internal static async Task<NewRebindTaskTlsLobbyClient> OpenAsync(SslStream stream,string factoryIdentity,string credential,Func<bool> active,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(stream);ArgumentNullException.ThrowIfNull(active);
  lock(readers){if(readers.TryGetValue(stream,out _))throw new InvalidOperationException("task_lobby_stream_claimed");readers.Add(stream,new());}
  var result=new NewRebindTaskTlsLobbyClient(stream,active);
  try
  {
   result.Ready();if(!stream.IsAuthenticated||!stream.IsEncrypted||stream.IsServer)throw new InvalidOperationException("task_lobby_client_tls_required");
   using var deadline=Deadline(stop);var intent=new NewRebindTaskSessionIntent(1,NewRebindTaskSessionIntentProtocol.Mode,factoryIdentity,NewRebindTaskSessionIntentProtocol.Capability,false);
   await FrameCodec.WriteAsync(stream,NewRebindTaskSessionIntentProtocol.Request,NewRebindTaskSessionIntentProtocol.Encode(intent),deadline.Token);
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);result.Ready();
   if(frame?.Opcode!=NewRebindTaskSessionIntentProtocol.Acknowledgement||NewRebindTaskSessionIntentProtocol.Decode(frame.Payload)!=intent)throw new InvalidDataException("task_lobby_intent_mismatch");
   var auth=await result.Round(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++result.sequence,NewCharacterLobbyOperation.Authenticate,Credential:credential),deadline.Token);
   if(!auth.Accepted||auth.Listing is null||auth.SessionId is null)throw new InvalidOperationException("task_lobby_auth_rejected");
   result.session=auth.SessionId;result.Adopt(auth.Listing);return result;
  }
  catch{result.Dispose();throw;}
 }
 internal async Task<Listing> CreateAsync(Listing expected,string name,int career,CancellationToken stop)
 {
  await serial.WaitAsync(stop);
  try
  {
   Require(expected);Guid operation=Guid.NewGuid();using var deadline=Deadline(stop);
   var created=await Round(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,NewCharacterLobbyOperation.ConfirmCreate,SessionId:session,DirectoryId:listing.DirectoryId,DirectoryRevision:listing.Revision,OperationId:operation,Name:name,Career:career),deadline.Token);
   // A failed/unknown response is never automatically retried or treated as no creation.
   if(!created.Accepted||created.Creation is not{State:"Committed"} receipt||receipt.OperationId!=operation||receipt.DirectoryId!=listing.DirectoryId||receipt.Revision<=listing.Revision||receipt.Character is not{} createdRow||createdRow.Name!=name||createdRow.Career!=career)throw new InvalidOperationException("task_lobby_creation_not_confirmed");
   var read=await Round(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,NewCharacterLobbyOperation.List,SessionId:session,DirectoryId:listing.DirectoryId),deadline.Token);
   if(!read.Accepted||read.Listing is null||read.Listing.DirectoryId!=listing.DirectoryId||read.Listing.Revision<receipt.Revision||!read.Listing.Rows.Contains(createdRow))throw new InvalidDataException("task_lobby_created_listing_mismatch");
   Adopt(read.Listing);return listing;
  }
  catch(StaleListingException){throw;}catch{Dispose();throw;}finally{serial.Release();}
 }
 internal async Task<NewRebindGuideSelectedClient> JoinAsync(Listing expected,NewCharacterDirectoryRow character,string mapIdentity,string taskIdentity,CancellationToken stop)
 {
  await serial.WaitAsync(stop);NewRebindGuideSelectedClient? client=null;
  try
  {
   Require(expected);if(!listing.Rows.Any(row=>ReferenceEquals(row,character)))throw new StaleListingException();using var deadline=Deadline(stop);
   var selected=await Round(new(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,NewCharacterLobbyOperation.Select,SessionId:session,DirectoryId:listing.DirectoryId,DirectoryRevision:listing.Revision,SlotId:character.SlotId),deadline.Token);
   if(!selected.Accepted||selected.Selection is not{} selection||selection.DirectoryId!=listing.DirectoryId||selection.DirectoryRevision!=listing.Revision||selection.Character!=character)throw new InvalidDataException("task_lobby_selection_mismatch");
   await FrameCodec.WriteAsync(stream,NewRebindTaskMapJoinProtocol.Request,NewRebindTaskMapJoinProtocol.Encode(new NewRebindTaskMapJoin(1,NewRebindTaskMapJoinProtocol.Mode,mapIdentity,selection.SelectionId)),deadline.Token);
   var frame=await FrameCodec.ReadAsync(stream,deadline.Token);Ready();if(frame?.Opcode!=NewRebindTaskMapJoinProtocol.Reply)throw new InvalidDataException("task_lobby_join_opcode");var joined=NewRebindTaskMapJoinProtocol.DecodeReply(frame.Payload);
   if(joined.Identity!=mapIdentity||joined.Code!=NewRebindTaskMapJoinCode.Accepted||joined.State is not{} root||root.CharacterId!=character.CharacterId||root.EquipmentEnabled||root.TaskRouteEnabled)throw new InvalidDataException("task_lobby_join_not_confirmed");
   await FrameCodec.WriteAsync(stream,NewRebindTaskChannelOpenProtocol.Request,NewRebindTaskChannelOpenProtocol.Encode(new(1,NewRebindTaskChannelOpenProtocol.Mode,taskIdentity)),deadline.Token);
   client=await NewRebindGuideSelectedClient.OpenAsync(stream,taskIdentity,active,deadline.Token);Ready();
   if(client.Current.StoreRevision!=root.StoreRevision||client.Current.RootSha256!=root.RootSha256)throw new InvalidDataException("task_lobby_ready_root_mismatch");
   if(Interlocked.CompareExchange(ref state,2,0)!=0)throw new ObjectDisposedException(nameof(NewRebindTaskTlsLobbyClient));return client;
  }
  catch(StaleListingException){throw;}catch{client?.Dispose();Dispose();throw;}finally{serial.Release();}
 }
 async Task<NewCharacterLobbyResult> Round(NewCharacterLobbyRequest request,CancellationToken stop)
 {
  Ready();if(!NewOrdinaryCharacterLobbyProtocol.Shape(request))throw new InvalidDataException("task_lobby_request_shape");
  byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(request,NewConfiguredWorldContract.Json);
  try{await FrameCodec.WriteAsync(stream,NewOrdinaryCharacterLobbyProtocol.Request,bytes,stop);}finally{CryptographicOperations.ZeroMemory(bytes);}
  var frame=await FrameCodec.ReadAsync(stream,stop);Ready();if(frame?.Opcode!=NewOrdinaryCharacterLobbyProtocol.Result)throw new InvalidDataException("task_lobby_reply_opcode");
  var reply=NewOrdinaryCharacterLobbyProtocol.DecodeResult(frame.Payload);
  if(reply.RequestId!=request.RequestId||reply.Operation!=request.Operation||request.Operation!=NewCharacterLobbyOperation.Authenticate&&reply.SessionId!=session)throw new InvalidDataException("task_lobby_reply_scope");return reply;
 }
 void Adopt(NewCharacterDirectoryListing value)=>listing=new(this,value.DirectoryId,value.Revision,Array.AsReadOnly(value.Rows.Select(row=>row with{}).ToArray()));
 void Require(Listing expected){Ready();if(!ReferenceEquals(listing,expected)||!ReferenceEquals(expected.Owner,this))throw new StaleListingException();}
 void Ready(){if(Volatile.Read(ref state)!=0)throw new ObjectDisposedException(nameof(NewRebindTaskTlsLobbyClient));if(!active())throw new InvalidOperationException("task_lobby_owner_retired");}
 static CancellationTokenSource Deadline(CancellationToken stop){var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));return deadline;}
 internal sealed class StaleListingException:InvalidOperationException{internal StaleListingException():base("task_lobby_stale_intent_not_sent"){} }
 public void Dispose(){if(Interlocked.CompareExchange(ref state,1,0)==0)stream.Dispose();}
}
