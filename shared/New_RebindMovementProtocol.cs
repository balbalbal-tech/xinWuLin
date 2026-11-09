using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public enum NewRebindMovementOperation{Destination,Advance,Stop,Read}
public enum NewRebindMovementCode{Ready,Planned,Advanced,Stopped,State,Rejected,OutcomeUnknown}
public sealed record NewRebindMovementJoin(int Version,string Mode,string Identity,string SelectionId);
public sealed record NewRebindMovementRequest(int Version,string Mode,string Identity,string Nonce,long RequestId,NewRebindMovementOperation Operation,long StoreRevision,string RootSha256,double DestinationX,double DestinationZ);
public sealed record NewRebindMovementState(string CharacterId,long Connection,uint Map,long Epoch,long WorldRevision,long StoreRevision,string RootSha256,double X,double Y,double Z,bool Moving);
public sealed record NewRebindMovementReply(int Version,string Mode,string Identity,string Nonce,long RequestId,NewRebindMovementCode Code,NewRebindMovementState? State);
public static class NewRebindMovementProtocol
{
 public const ushort Request=63150,Reply=63151,Join=63152;
 public const string Mode="NEW-rebind-explicit-source-movement-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=5};
 public static byte[] Encode(NewRebindMovementJoin r){if(r is null||r.Version!=1||r.Mode!=Mode||!Hex(r.Identity,64)||!Hex(r.SelectionId,32))throw Bad();return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static byte[] Encode(NewRebindMovementRequest r)
 {if(r is null||r.Version!=1||r.Mode!=Mode||!Hex(r.Identity,64)||!Hex(r.Nonce,64)||r.RequestId<1||!Enum.IsDefined(r.Operation)||r.StoreRevision<1||!Hex(r.RootSha256,64)||!double.IsFinite(r.DestinationX)||!double.IsFinite(r.DestinationZ)||r.Operation!=NewRebindMovementOperation.Destination&&(r.DestinationX!=0||r.DestinationZ!=0))throw Bad();return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static byte[] Encode(NewRebindMovementReply r)
 {
  if(r is null||r.Version!=1||r.Mode!=Mode||!Hex(r.Identity,64)||!Hex(r.Nonce,64)||r.RequestId<0||!Enum.IsDefined(r.Code)||(r.Code==NewRebindMovementCode.Ready)!=(r.RequestId==0))throw Bad();
  if(r.Code==NewRebindMovementCode.OutcomeUnknown){if(r.State is not null)throw Bad();}
  else{var s=r.State;if(s is null||!Hex(s.CharacterId,32)||s.Connection<1||s.Map<1||s.Epoch<1||s.WorldRevision<1||s.StoreRevision<1||!Hex(s.RootSha256,64)||!double.IsFinite(s.X)||!double.IsFinite(s.Y)||!double.IsFinite(s.Z))throw Bad();}
  return JsonSerializer.SerializeToUtf8Bytes(r,Json);
 }
 public static NewRebindMovementJoin DecodeJoin(ReadOnlySpan<byte>b){var r=Decode<NewRebindMovementJoin>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 public static NewRebindMovementRequest DecodeRequest(ReadOnlySpan<byte>b){var r=Decode<NewRebindMovementRequest>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 public static NewRebindMovementReply DecodeReply(ReadOnlySpan<byte>b){var r=Decode<NewRebindMovementReply>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 static T Decode<T>(ReadOnlySpan<byte>b){if(b.IsEmpty||b.Length>2048)throw Bad();try{return JsonSerializer.Deserialize<T>(b,Json)??throw Bad();}catch(JsonException){throw Bad();}}
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad()=>new("rebind_movement_wire");
}
