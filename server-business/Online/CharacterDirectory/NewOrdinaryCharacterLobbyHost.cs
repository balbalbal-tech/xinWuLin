using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit NEW local entry only; the normal server startup remains unchanged.
// Serialized directory sessions, followed by exactly one selected gameplay root.
internal static class NewOrdinaryCharacterLobbyHost
{
 internal static async Task RunAsync(int port,NewOrdinaryCharacterDirectory directory,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewConfiguredWorldTravel travel,NewConfiguredNpcSourceCatalog npcSource,CancellationToken stop)
 {await RunOwnedAsync(port,directory,catalog,population,travel,npcSource,stop);}
 internal static async Task<bool> RunOwnedAsync(int port,NewOrdinaryCharacterDirectory directory,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewConfiguredWorldTravel travel,NewConfiguredNpcSourceCatalog npcSource,CancellationToken stop,bool npcStatusEnabled=false,bool inventoryReadEnabled=false,bool preparedStrikeEnabled=false,bool observedPreparedStrikeEnabled=false,bool travelResultEnabled=false)
 {bool healthy=true;var retirements=new NewOrdinaryCharacterSelectionRetirements();
  var listener=new TcpListener(IPAddress.Loopback,port);listener.Start(1);
  try
  {
   while(!stop.IsCancellationRequested)
   {
    using var socket=await listener.AcceptTcpClientAsync(stop);socket.NoDelay=true;
    try{if(!await Serve(socket.GetStream(),directory,catalog,population,travel,npcSource,stop,npcStatusEnabled,inventoryReadEnabled,retirements,preparedStrikeEnabled,observedPreparedStrikeEnabled,travelResultEnabled)){healthy=false;break;}}
    catch(Exception e)when(e is IOException or SocketException or OperationCanceledException or InvalidDataException or InvalidOperationException or JsonException)
    {if(stop.IsCancellationRequested)break;/* Credentials, request bodies and exception details are never logged. */}
   }
  }
  catch(OperationCanceledException)when(stop.IsCancellationRequested){}
  finally{listener.Stop();}
  return healthy;
 }
 static async Task<bool> Serve(Stream stream,NewOrdinaryCharacterDirectory directory,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewConfiguredWorldTravel travel,NewConfiguredNpcSourceCatalog npcSource,CancellationToken stop,bool npcStatusEnabled,bool inventoryReadEnabled,NewOrdinaryCharacterSelectionRetirements retirements,bool preparedStrikeEnabled,bool observedPreparedStrikeEnabled,bool travelResultEnabled)
 {
  NewCharacterManagementLease? owner=null;string? sessionId=null;long lastRequest=0;
  async Task Reply(NewCharacterLobbyRequest r,bool accepted,string code,NewCharacterDirectoryListing? listing=null,NewCharacterCreationOutcome? creation=null,NewCharacterLobbySelectionResult? selection=null,NewCharacterSelectionRetirementProof? retired=null)
   =>await FrameCodec.WriteJsonAsync(stream,NewOrdinaryCharacterLobbyProtocol.Result,new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,accepted,code,sessionId,listing,creation,selection){RetiredSelection=retired},stop);
  for(int count=0;count<NewOrdinaryCharacterLobbyProtocol.MaximumRequestsPerSession;count++)
  {
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(owner is null?15:60));
   var packet=await FrameCodec.ReadAsync(stream,deadline.Token);if(packet is null)return true;
   if(packet.Opcode!=NewOrdinaryCharacterLobbyProtocol.Request)throw new InvalidDataException("lobby_request_required");
   var request=NewOrdinaryCharacterLobbyProtocol.Decode(packet.Payload);
   if(request.RequestId<=lastRequest){await Reply(request,false,"request_sequence");return true;}
   if(owner is null)
   {
    if(request.Operation!=NewCharacterLobbyOperation.Authenticate){await Reply(request,false,"authentication_required");return true;}
    try{owner=directory.Authenticate(request.Credential!);}catch(InvalidDataException){await Reply(request,false,"authentication_rejected");return true;}
    sessionId=Guid.NewGuid().ToString("N");lastRequest=request.RequestId;var listing=directory.List(owner);
    var proof=retirements.Prove(request.RetireSelection,sessionId,listing);
    await Reply(request,true,"authenticated",listing,retired:proof);continue;
   }
   if(request.Operation==NewCharacterLobbyOperation.Authenticate||request.SessionId!=sessionId){await Reply(request,false,"session_rejected");return true;}
   lastRequest=request.RequestId;
   var current=directory.List(owner);
   if(request.DirectoryId!=current.DirectoryId){await Reply(request,false,"directory_rejected");continue;}
   switch(request.Operation)
   {
    case NewCharacterLobbyOperation.List:await Reply(request,true,"listed",current);break;
    case NewCharacterLobbyOperation.Outcome:await Reply(request,true,"observed",creation:directory.Outcome(owner,request.OperationId!.Value));break;
    case NewCharacterLobbyOperation.ConfirmCreate:
    {
     NewCharacterCreationPermit permit;
     try
     {
      var existing=directory.Outcome(owner,request.OperationId!.Value);
      // A durable prior operation owns its original payload. Retry may carry the
      // original list revision; PrepareCreate still validates exact Name/Career.
      long revision=existing.State==NewOrdinaryCharacterDirectoryContract.NotFound?request.DirectoryRevision!.Value:current.Revision;
      permit=directory.PrepareCreate(owner,revision,request.OperationId.Value,request.Name!,request.Career!.Value);
     }
     catch(Exception e)when(e is InvalidDataException or ArgumentException or InvalidOperationException){await Reply(request,false,e.Message switch
      {"fresh_character_name_requires_nfc_no_automatic_rename"=>"name_requires_nfc", "fresh_character_name_whitespace"=>"name_invalid_whitespace", "fresh_character_name_text"=>"name_invalid_text", "fresh_character_name_scalar_length_1_16"=>"name_length_1_16", "fresh_character_name_letters_digits_internal_space_only"=>"name_letters_digits_space_only", "ordinary_fresh_creation_career"=>"career_not_supported", _=>"create_rejected"});break;}
     NewCharacterCreationOutcome outcome;
     try{outcome=directory.ConfirmCreate(owner,permit);}
     catch(Exception e)when(e is IOException or InvalidDataException or InvalidOperationException)
     {
      // A rename may have succeeded before an I/O failure. No in-memory outcome
      // can settle it: stop this explicit entry and require cold directory reopen.
      try{await Reply(request,false,"outcome_unknown");}catch(Exception write)when(write is IOException or OperationCanceledException){}
      return false;
     }
     await Reply(request,true,"created",creation:outcome);break;
    }
    case NewCharacterLobbyOperation.Select:
    {
     INewCharacterRootSession? game=null;NewOrdinaryCharacterSelectionAuthorization? handoff=null;
     try
     {
      var handle=directory.Select(owner,request.DirectoryRevision!.Value,request.SlotId!);game=directory.OpenGameplay(owner,handle);
      handoff=new(directory,owner,game,stream,current,handle.Character);
     }
     catch(Exception e)when(e is IOException or InvalidDataException or InvalidOperationException){game?.Dispose();await Reply(request,false,"selection_rejected");break;}
     try
     {
      await Reply(request,true,"selected_awaiting_gameplay_join",selection:handoff.Result);
      await NewConfiguredWorldHost.ServeSelected(stream,catalog,population,travel,game.WorldSave,handoff,stop,npcSource,npcStatusEnabled,inventoryReadEnabled,preparedStrikeEnabled:preparedStrikeEnabled,observedPreparedStrikeEnabled:observedPreparedStrikeEnabled,travelResultEnabled:travelResultEnabled);
     }
     finally
     {
      // Only successful disposal of the actual selected wrapper attests retirement.
      // This says nothing about whether its gameplay Join/actions already committed.
      retirements.DisposeAndRecord(game,new(1,NewOrdinaryCharacterLobbyProtocol.SelectionRetirementMode,current.DirectoryId,request.DirectoryRevision!.Value,sessionId!,request.RequestId,request.SlotId!));
     }
     return true;
    }
    default:throw new InvalidDataException("lobby_operation");
   }
  }
  return true;
 }
}
