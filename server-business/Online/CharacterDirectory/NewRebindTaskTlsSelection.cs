using System.Net.Security;
using System.Security.Cryptography;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit schema18 task-session request on TLS, never a read-session upgrade.
// Uses the actual independent directory credential and Factory identity. Caller
// owns the directory and must close it at connection teardown. A selected result
// still requires the separate one-use map/Join authorization; no task executes here.
internal sealed class NewRebindTaskTlsSelection:IDisposable
{
 internal INewCharacterRootSession Game{get;}
 internal NewOrdinaryCharacterSelectionAuthorization Authorization{get;}
 NewRebindTaskTlsSelection(INewCharacterRootSession game,NewOrdinaryCharacterSelectionAuthorization authorization){Game=game;Authorization=authorization;}
 public void Dispose()=>Game.Dispose();
 internal static async Task<NewRebindTaskTlsSelection?> AcceptAsync(Stream stream,NewOrdinaryCharacterDirectory directory,NewRebindCharacterWorldRootFactory expectedFactory,CancellationToken stop)
 {
  try{var selected=await AcceptOwnedAsync(stream,directory,expectedFactory,stop);if(selected is null)stream.Dispose();return selected;}
  catch{stream.Dispose();throw;}
 }
 static async Task<NewRebindTaskTlsSelection?> AcceptOwnedAsync(Stream stream,NewOrdinaryCharacterDirectory directory,NewRebindCharacterWorldRootFactory expectedFactory,CancellationToken stop)
 {
  ArgumentNullException.ThrowIfNull(stream);ArgumentNullException.ThrowIfNull(directory);ArgumentNullException.ThrowIfNull(expectedFactory);
  if(directory.FactoryIdentity!=expectedFactory.Identity)throw new InvalidDataException("rebind_task_lobby_factory_identity");
  if(directory.RequiresColdReopen)throw new IOException("rebind_task_lobby_directory_cold_reopen_required");
  if(stream is not SslStream tls||!tls.IsAuthenticated||!tls.IsEncrypted||!tls.IsServer)throw new InvalidDataException("rebind_task_tls_required");
  NewNamedLobbyStreamClaims.Claim(stream);
  using(var intentDeadline=CancellationTokenSource.CreateLinkedTokenSource(stop))
  {
   intentDeadline.CancelAfter(TimeSpan.FromSeconds(15));
   var intentFrame=await FrameCodec.ReadAsync(stream,intentDeadline.Token);
   if(intentFrame is null||intentFrame.Opcode!=NewRebindTaskSessionIntentProtocol.Request)throw new InvalidDataException("rebind_task_explicit_intent_required");
   var intent=NewRebindTaskSessionIntentProtocol.Decode(intentFrame.Payload);
   if(intent.FactoryIdentity!=expectedFactory.Identity)throw new InvalidDataException("rebind_task_intent_factory");
   await FrameCodec.WriteAsync(stream,NewRebindTaskSessionIntentProtocol.Acknowledgement,NewRebindTaskSessionIntentProtocol.Encode(intent),intentDeadline.Token);
  }
  NewCharacterManagementLease? owner=null;string? session=null;long last=0;
  async Task Reply(NewCharacterLobbyRequest r,bool accepted,string code,NewCharacterDirectoryListing? listing=null,NewCharacterLobbySelectionResult? selection=null,NewCharacterCreationOutcome? creation=null)
   =>await FrameCodec.WriteJsonAsync(stream,NewOrdinaryCharacterLobbyProtocol.Result,new NewCharacterLobbyResult(1,NewOrdinaryCharacterLobbyProtocol.Mode,r.RequestId,r.Operation,accepted,code,session,listing,Creation:creation,Selection:selection),stop);
  for(int count=0;count<NewOrdinaryCharacterLobbyProtocol.MaximumRequestsPerSession;count++)
  {
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(owner is null?15:60));
   var packet=await FrameCodec.ReadAsync(stream,deadline.Token);if(packet is null)return null;
   if(packet.Opcode!=NewOrdinaryCharacterLobbyProtocol.Request)throw new InvalidDataException("rebind_task_lobby_request_required");
   NewCharacterLobbyRequest request;
   try{request=NewOrdinaryCharacterLobbyProtocol.Decode(packet.Payload);}finally{CryptographicOperations.ZeroMemory(packet.Payload);}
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
   if(request.Operation==NewCharacterLobbyOperation.Outcome)
   {await Reply(request,true,"observed",creation:directory.Outcome(owner,request.OperationId!.Value));continue;}
   if(request.Operation==NewCharacterLobbyOperation.ConfirmCreate)
   {
    NewCharacterCreationPermit permit;
    try
    {
     var existing=directory.Outcome(owner,request.OperationId!.Value);
     long revision=existing.State==NewOrdinaryCharacterDirectoryContract.NotFound?request.DirectoryRevision!.Value:listing.Revision;
     permit=directory.PrepareCreate(owner,revision,request.OperationId.Value,request.Name!,request.Career!.Value);
    }
    catch(Exception e)when(e is InvalidDataException or ArgumentException or InvalidOperationException)
    {await Reply(request,false,"create_rejected");continue;}
    NewCharacterCreationOutcome outcome;
    try{outcome=directory.ConfirmCreate(owner,permit);}
    catch(Exception e)when(e is IOException or InvalidDataException or InvalidOperationException)
    {
     // A durable rename may already exist. No more directory requests in this run.
     try{await Reply(request,false,"outcome_unknown");}catch(Exception write)when(write is IOException or OperationCanceledException){}
     throw new IOException("rebind_task_lobby_directory_cold_reopen_required",e);
    }
    await Reply(request,true,"created",creation:outcome);continue;
   }
   if(request.Operation!=NewCharacterLobbyOperation.Select){await Reply(request,false,"session_rejected");return null;}
   INewCharacterRootSession? game=null;NewOrdinaryCharacterSelectionAuthorization authorization;
   try
   {
    var handle=directory.Select(owner,request.DirectoryRevision!.Value,request.SlotId!);game=directory.OpenGameplay(owner,handle);
    if(!game.WorldSave.Aggregate.IsCombinedGuideRebindProfile)throw new InvalidDataException("rebind_task_lobby_profile");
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
