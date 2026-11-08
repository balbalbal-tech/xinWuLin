using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewRebindTaskMapJoin(int Version,string Mode,string Identity,string SelectionId);
public enum NewRebindTaskMapJoinCode{Accepted,Rejected,OutcomeUnknown}
public sealed record NewRebindTaskMapState(string CharacterId,long Connection,uint Map,long Epoch,long WorldRevision,long StoreRevision,string RootSha256,bool EquipmentEnabled,bool TaskRouteEnabled);
public sealed record NewRebindTaskMapJoinReply(int Version,string Mode,string Identity,NewRebindTaskMapJoinCode Code,NewRebindTaskMapState? State);
public static class NewRebindTaskMapJoinProtocol
{
 public const ushort Request=63144,Reply=63145;
 public const string Mode="NEW-rebind-task-map-join-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=6};
 public static byte[] Encode(NewRebindTaskMapJoin r){if(r is null||r.Version!=1||r.Mode!=Mode||!Hex(r.Identity,64)||!Hex(r.SelectionId,32))throw Bad();return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static byte[] Encode(NewRebindTaskMapJoinReply r){if(r is null||r.Version!=1||r.Mode!=Mode||!Hex(r.Identity,64)||!Enum.IsDefined(r.Code))throw Bad();if(r.Code==NewRebindTaskMapJoinCode.Accepted){var s=r.State;if(s is null||!Hex(s.CharacterId,32)||s.Connection<1||s.Map<1||s.Epoch<1||s.WorldRevision<1||s.StoreRevision<1||!Hex(s.RootSha256,64)||s.EquipmentEnabled||s.TaskRouteEnabled)throw Bad();}else if(r.State is not null)throw Bad();return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewRebindTaskMapJoin DecodeRequest(ReadOnlySpan<byte> b){var r=Decode<NewRebindTaskMapJoin>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 public static NewRebindTaskMapJoinReply DecodeReply(ReadOnlySpan<byte> b){var r=Decode<NewRebindTaskMapJoinReply>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 static T Decode<T>(ReadOnlySpan<byte> b){if(b.IsEmpty||b.Length>2048)throw Bad();try{return JsonSerializer.Deserialize<T>(b,Json)??throw Bad();}catch(JsonException){throw Bad();}}
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad()=>new("rebind_task_map_join");
}
