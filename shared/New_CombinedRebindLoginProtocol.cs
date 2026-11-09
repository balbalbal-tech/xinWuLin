using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
// Credential-bearing request: only permitted inside an authenticated TLS stream.
// Do not log, persist or include this payload in diagnostic errors.
public sealed record NewCombinedRebindLoginRequest(int Version,string Mode,string Identity,string Credential,string CharacterId,string RootSha256);
public static class NewCombinedRebindLoginProtocol
{
 public const ushort Request=63140,Reply=63141;
 public const string Mode="NEW-combined-rebind-tls-read-selection-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=4};
 public static byte[] Encode(NewCombinedRebindLoginRequest r){Validate(r);return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewCombinedRebindLoginRequest Decode(ReadOnlySpan<byte> b)
 {
  if(b.IsEmpty||b.Length>2048)throw Bad();
  NewCombinedRebindLoginRequest r;
  try{r=JsonSerializer.Deserialize<NewCombinedRebindLoginRequest>(b,Json)??throw Bad();}catch(JsonException){throw Bad();}
  Validate(r);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;
 }
 static void Validate(NewCombinedRebindLoginRequest r)
 {if(r is null||r.Version!=1||r.Mode!=Mode||!Hex(r.Identity,64)||!Hex(r.Credential,64)||!Hex(r.CharacterId,32)||!Hex(r.RootSha256,64))throw Bad();}
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad()=>new("rebind_tls_login_request");
}
