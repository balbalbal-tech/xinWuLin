using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// Reserved opt-in descriptor reads. No login, task or equipment opcode.
public sealed record NewCombinedRebindReadRequest(int Version,string Mode,string Identity,long RequestId,string CharacterId,long RootRevision,string RootSha256);
public sealed record NewCombinedRebindReadReply(int Version,string Mode,string Identity,long RequestId,string CharacterId,long RootRevision,string RootSha256,string Name,int Career,long TotalExperience,bool EquipmentEnabled,bool TaskExecutionEnabled);
public static class NewCombinedRebindReadProtocol
{
 public const ushort Request=63138,Reply=63139;
 public const string Mode="NEW-combined-rebind-descriptor-read-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false,MaxDepth=8};
 public static byte[] Encode(NewCombinedRebindReadRequest r){Validate(r);return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static byte[] Encode(NewCombinedRebindReadReply r){Validate(r);return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewCombinedRebindReadRequest DecodeRequest(ReadOnlySpan<byte> b){var r=Decode<NewCombinedRebindReadRequest>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 public static NewCombinedRebindReadReply DecodeReply(ReadOnlySpan<byte> b){var r=Decode<NewCombinedRebindReadReply>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 static T Decode<T>(ReadOnlySpan<byte> b){if(b.IsEmpty||b.Length>4096)throw Bad();try{return JsonSerializer.Deserialize<T>(b,Json)??throw Bad();}catch(JsonException){throw Bad();}}
 static void Common(int version,string mode,string identity,long id,string character,long revision,string hash)
 {if(version!=1||mode!=Mode||!Hex(identity,64)||id<=0||!Hex(character,32)||revision<0||!Hex(hash,64))throw Bad();}
 static void Validate(NewCombinedRebindReadRequest r){if(r is null)throw Bad();Common(r.Version,r.Mode,r.Identity,r.RequestId,r.CharacterId,r.RootRevision,r.RootSha256);}
 static void Validate(NewCombinedRebindReadReply r){if(r is null)throw Bad();Common(r.Version,r.Mode,r.Identity,r.RequestId,r.CharacterId,r.RootRevision,r.RootSha256);if(string.IsNullOrWhiteSpace(r.Name)||r.Name.Length>128||r.Career is not(1 or 2 or 3)||r.TotalExperience<0||r.EquipmentEnabled||r.TaskExecutionEnabled)throw Bad();}
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad()=>new("combined_rebind_read_protocol");
}
