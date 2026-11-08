using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindUnifiedSelectedClient
{
 const string LevelMode="NEW-rebind-manual-level-source-cas-quote-v2";
 string? levelIdentity,levelNonce;NewRebindLevelReply? levelIntent;
 async Task ReadLevelReady(string identity,CancellationToken stop)
 {
  var packet=await FrameCodec.ReadAsync(stream,stop);if(packet?.Opcode!=NewRebindLevelProtocol.Reply)throw new InvalidDataException("level_ready_opcode");var r=NewRebindLevelProtocol.DecodeReply(packet.Payload);
  Require();if(r.Mode!=LevelMode||r.Version!=2||r.Identity!=identity||r.Code!=NewRebindLevelCode.Ready||r.StoreRevision!=current.StoreRevision||r.RootSha256!=current.RootSha256)throw new InvalidDataException("level_ready_scope");levelIdentity=identity;levelNonce=r.Nonce;
 }
 internal async Task<NewRebindLevelReply> LevelAsync(Observation expected,NewRebindLevelOperation operation,CancellationToken stop)
 {
  await serial.WaitAsync(stop);
  try{
   Require(expected);if(levelIdentity is null||!Enum.IsDefined(operation))throw new InvalidIntentException();
   if(operation==NewRebindLevelOperation.Confirm&&(levelIntent is null||levelIntent.RequestId!=current.Sequence))throw new InvalidIntentException();
   var before=current;var prepared=levelIntent;levelIntent=null;pages=[];long id=checked(++sequence);
   var r=new NewRebindLevelRequest(2,LevelMode,levelIdentity,levelNonce!,id,operation,current.StoreRevision,current.RootSha256,operation==NewRebindLevelOperation.Confirm?prepared!.Intent:"");
   var packet=await Exchange(NewRebindLevelProtocol.Request,NewRebindLevelProtocol.Encode(r),stop);if(packet.Opcode!=NewRebindLevelProtocol.Reply)throw new InvalidDataException("level_reply_opcode");var reply=NewRebindLevelProtocol.DecodeReply(packet.Payload);
   if(reply.Mode!=LevelMode||reply.Version!=2||reply.Identity!=levelIdentity||reply.Nonce!=levelNonce||reply.RequestId!=id)throw new InvalidDataException("level_reply_scope");
   if(reply.Code==NewRebindLevelCode.OutcomeUnknown){Dispose();return reply;}
   var expectedCode=operation switch{NewRebindLevelOperation.Prepare=>NewRebindLevelCode.Prepared,NewRebindLevelOperation.Confirm=>NewRebindLevelCode.Confirmed,_=>NewRebindLevelCode.Cancelled};
   if(reply.Code!=expectedCode&&reply.Code!=NewRebindLevelCode.Rejected)throw new InvalidDataException("level_reply_action");
   if(reply.Code==NewRebindLevelCode.Confirmed&&(reply.StoreRevision!=before.StoreRevision+1||reply.RootSha256==before.RootSha256||reply.Level!=prepared!.Level+1))throw new InvalidDataException("level_commit_scope");
   if(reply.Code is NewRebindLevelCode.Prepared or NewRebindLevelCode.Cancelled&&(reply.StoreRevision!=before.StoreRevision||reply.RootSha256!=before.RootSha256))throw new InvalidDataException("level_preparation_mutated_root");
   Adopt(id,reply.StoreRevision,reply.RootSha256);if(reply.Code==NewRebindLevelCode.Prepared)levelIntent=reply;return reply;
  }catch(StaleIntentException){throw;}catch(InvalidIntentException){throw;}catch{Dispose();throw;}finally{serial.Release();}
 }
}
