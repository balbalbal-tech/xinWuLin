using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
// Passive observer helper. Never writes raw frames, owner identifiers or capabilities.
try
{
 using var input=Console.OpenStandardInput();using var buffer=new MemoryStream();var chunk=new byte[4096];
 while(true){int n=await input.ReadAsync(chunk);if(n==0)break;if(buffer.Length+n>17000)throw new InvalidDataException();buffer.Write(chunk,0,n);}
 var bytes=buffer.ToArray();if(bytes.Length<4)throw new InvalidDataException();
 string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();var before=Hash(bytes);
 using var stream=new MemoryStream(bytes,false);var packet=await FrameCodec.ReadAsync(stream,CancellationToken.None);
 if(packet is null||stream.Position!=bytes.Length)throw new InvalidDataException();object safe;
 if(packet.Opcode==NewTrainingEquipmentProtocol.Request)
 {
  var r=NewTrainingEquipmentProtocol.DecodeRequest(packet.Payload);
  safe=new{kind="request",requestId=r.RequestId,version=r.Version,mode=r.Mode,operation=(int)r.Operation,action=(int)r.Action,expectedStoreRevision=r.ExpectedStoreRevision,expectedAggregateSha=r.ExpectedAggregateSha,capabilityPresent=r.Ticket!=Guid.Empty,npcEntity=r.NpcEntity,ownerShapeValidated=true};
 }
 else if(packet.Opcode==NewTrainingEquipmentProtocol.Reply)
 {
  var r=NewTrainingEquipmentProtocol.DecodeReply(packet.Payload);var s=r.State;var p=r.Prompt;
  if(r.Code is not("state" or "prepared" or "committed" or "cancelled" or "Rejected:closed_or_unknown" or "Rejected:confirm_changed" or "Rejected:not_ready_or_ineligible" or "Rejected:outcome_unknown" or "Rejected:owner_scope" or "Rejected:player_dead" or "Rejected:pose_stale" or "Rejected:prepare_changed" or "Rejected:request_replay" or "Rejected:root_conflict" or "Rejected:root_or_pose_stale" or "Rejected:ticket_stale_or_expired"))throw new InvalidDataException();
  safe=new{kind="reply",requestId=r.RequestId,version=r.Version,mode=r.Mode,accepted=r.Accepted,code=r.Code,state=s is null?null:new{storageSchemaVersion=s.StorageSchemaVersion,storageProfile=s.StorageProfile,policySha256=s.PolicySha256,storeRevision=s.StoreRevision,aggregateSha256=s.AggregateSha256,inventorySha256=s.InventorySha256,rawKey=s.RawKey,displayItemType=s.DisplayItemType,ownedQuantity=s.OwnedQuantity,claimed=s.Claimed,equipped=s.Equipped,claimReceiptSha256=s.ClaimReceiptSha256,lastOperationReceiptSha256=s.LastOperationReceiptSha256,ownerShapeValidated=true},prompt=p is null?null:new{capabilityPresent=p.Ticket!=Guid.Empty,action=(int)p.Action,expiresAfterMilliseconds=p.ExpiresAfterMilliseconds,noticeMatchesPolicy=p.Notice==NewTrainingEquipmentProtocol.Notice}};
 }
 else throw new InvalidDataException();
 var assembly=typeof(NewTrainingEquipmentProtocol).Assembly.Location;
 Console.Write(JsonSerializer.Serialize(new{passed=true,opcode=packet.Opcode,frameBytes=bytes.Length,frameSha256=before,originalBytesUnchanged=before==Hash(bytes),codecAssemblySha256=Hash(File.ReadAllBytes(assembly)),decoded=safe}));return 0;
}
catch{Console.Write("{\"passed\":false,\"error\":\"production_codec_rejected_or_failed\"}");return 1;}
