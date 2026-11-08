using System.Runtime.CompilerServices;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit existing-character entry for schema15, not the default lobby Host.
// Caller serializes directory sessions, owns the stream, and supplies the real
// authenticated map lifecycle to MultiPartSelectedFrameRoute after this returns.
internal sealed class NewMultiPartLobbySelection:IDisposable
{
 static readonly ConditionalWeakTable<Stream,object> claimed=new();
 internal INewCharacterRootSession Game{get;}
 internal NewOrdinaryCharacterSelectionAuthorization Authorization{get;}
 NewMultiPartLobbySelection(INewCharacterRootSession game,NewOrdinaryCharacterSelectionAuthorization authorization){Game=game;Authorization=authorization;}
 public void Dispose()=>Game.Dispose();
 internal static async Task<NewMultiPartLobbySelection?> AcceptAsync(Stream stream,NewOrdinaryCharacterDirectory directory,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(stream);ArgumentNullException.ThrowIfNull(directory);
  lock(claimed){if(claimed.TryGetValue(stream,out _))throw new InvalidOperationException("multipart_lobby_stream_already_claimed");claimed.Add(stream,new object());}
  NewCharacterManagementLease? owner=null;string? session=null;long last=0;
  async Task Reply(NewCharacterLobbyRequest r,bool accepted,string code,NewCharacterDirectoryListing? listing=null,NewCharacterLobbySelectionResult? selection=null)
   =>await FrameCodec.WriteJsonAsync(stream,NewOrdinaryCharacterLobbyProtocol.Result,new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,accepted,code,session,listing,Selection:selection),stop);
  for(int count=0;count<NewOrdinaryCharacterLobbyProtocol.MaximumRequestsPerSession;count++)
  {
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(owner is null?15:60));
   var packet=await FrameCodec.ReadAsync(stream,deadline.Token);if(packet is null)return null;
   if(packet.Opcode!=NewOrdinaryCharacterLobbyProtocol.Request)throw new InvalidDataException("multipart_lobby_request_required");
   var request=NewOrdinaryCharacterLobbyProtocol.Decode(packet.Payload);
   if(request.RequestId<=last){await Reply(request,false,"request_sequence");return null;}
   last=request.RequestId;
   if(owner is null)
   {
    if(request.Operation!=NewCharacterLobbyOperation.Authenticate){await Reply(request,false,"authentication_required");return null;}
    // No claimed recovery proof is fabricated by this bounded existing-character entry.
    if(request.RetireSelection is not null){await Reply(request,false,"authentication_rejected");return null;}
    try{owner=directory.Authenticate(request.Credential!);}catch(InvalidDataException){await Reply(request,false,"authentication_rejected");return null;}
    session=Guid.NewGuid().ToString("N");await Reply(request,true,"authenticated",directory.List(owner));continue;
   }
   if(request.Operation==NewCharacterLobbyOperation.Authenticate||request.SessionId!=session){await Reply(request,false,"session_rejected");return null;}
   var listing=directory.List(owner);
   if(request.DirectoryId!=listing.DirectoryId){await Reply(request,false,"directory_rejected");return null;}
   if(request.Operation==NewCharacterLobbyOperation.List){await Reply(request,true,"listed",listing);continue;}
   if(request.Operation!=NewCharacterLobbyOperation.Select)
   {await Reply(request,false,request.Operation==NewCharacterLobbyOperation.ConfirmCreate?"create_rejected":"session_rejected");return null;}
   INewCharacterRootSession? game=null;NewOrdinaryCharacterSelectionAuthorization authorization;
   try
   {
    var handle=directory.Select(owner,request.DirectoryRevision!.Value,request.SlotId!);game=directory.OpenGameplay(owner,handle);
    if(!game.WorldSave.Aggregate.IsMultiPartEquipmentProfile)throw new InvalidDataException("multipart_lobby_profile");
    authorization=new(directory,owner,game,stream,listing,handle.Character);
   }
   catch(Exception e)when(e is IOException or InvalidDataException or InvalidOperationException)
   {game?.Dispose();await Reply(request,false,"selection_rejected");return null;}
   try{await Reply(request,true,"selected_awaiting_gameplay_join",selection:authorization.Result);return new(game,authorization);}
   catch{game.Dispose();throw;}
  }
  return null;
 }
}
