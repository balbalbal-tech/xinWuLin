using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
// Explicit opt-in after map Join. Ready/nonce is returned by the task protocol.
public sealed record NewRebindTaskChannelOpen(int Version,string Mode,string Identity);
public static class NewRebindTaskChannelOpenProtocol
{
 public const ushort Request=63148;
 public const string Mode="NEW-rebind-reviewed-task-channel-open-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=3};
 public static byte[] Encode(NewRebindTaskChannelOpen r){if(r is null||r.Version!=1||r.Mode!=Mode||r.Identity is null||r.Identity.Length!=64||r.Identity.Any(c=>!char.IsAsciiHexDigitLower(c)))throw Bad();return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewRebindTaskChannelOpen Decode(ReadOnlySpan<byte> b){if(b.IsEmpty||b.Length>512)throw Bad();NewRebindTaskChannelOpen r;try{r=JsonSerializer.Deserialize<NewRebindTaskChannelOpen>(b,Json)??throw Bad();}catch(JsonException){throw Bad();}if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 static InvalidDataException Bad()=>new("rebind_task_channel_open");
}
