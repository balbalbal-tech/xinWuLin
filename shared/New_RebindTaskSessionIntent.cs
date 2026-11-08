using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
// Explicit request for a distinct task-session login; not an action grant.
public sealed record NewRebindTaskSessionIntent(int Version,string Mode,string FactoryIdentity,string RequestedCapability,bool EquipmentEnabled);
public static class NewRebindTaskSessionIntentProtocol
{
 public const ushort Request=63142,Acknowledgement=63143;
 public const string Mode="NEW-rebind-task-tls-session-intent-v1",Capability="reviewed-guide-task-session";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=4};
 public static byte[] Encode(NewRebindTaskSessionIntent r){Validate(r);return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewRebindTaskSessionIntent Decode(ReadOnlySpan<byte> b)
 {
  if(b.IsEmpty||b.Length>1024)throw Bad();NewRebindTaskSessionIntent r;
  try{r=JsonSerializer.Deserialize<NewRebindTaskSessionIntent>(b,Json)??throw Bad();}catch(JsonException){throw Bad();}
  Validate(r);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;
 }
 static void Validate(NewRebindTaskSessionIntent r)
 {if(r is null||r.Version!=1||r.Mode!=Mode||r.FactoryIdentity is null||r.FactoryIdentity.Length!=64||r.FactoryIdentity.Any(c=>!char.IsAsciiHexDigitLower(c))||r.RequestedCapability!=Capability||r.EquipmentEnabled)throw Bad();}
 static InvalidDataException Bad()=>new("rebind_task_session_intent");
}
