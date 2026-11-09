using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public enum NewRebindNpcRole { Publisher=1,Verifier=2 }
public sealed record NewRebindNpcRoleCandidate(uint Quest,NewRebindNpcRole Role,NewConfiguredEntity Entity);
public sealed record NewRebindNpcRoles(int Version,string Mode,string Identity,string SelectionId,string PopulationIdentity,string BindingIdentity,string CharacterId,long Connection,uint Map,long Epoch,long StoreRevision,string RootSha256,NewRebindNpcRoleCandidate[] Rows);
public static class NewRebindNpcRolesProtocol
{
 public const int MaximumBytes=60*1024,MaximumRows=6,MaximumEntities=4;
 public const string Mode="NEW-rebind-guide-role-candidates-v2";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=5};
 public static string Identity(string population,string binding)
 {
  _=NewRebindNpcCandidatesProtocol.Identity(population,binding);
  return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{Version=2,Mode,Population=population,Binding=binding,Roles=new[]{"Publisher","Verifier"},MaximumRows,MaximumEntities,MaximumBytes}))).ToLowerInvariant();
 }
 public static byte[] Encode(NewRebindNpcRoles value)
 {
  if(value is null||value.Version!=2||value.Mode!=Mode||value.Identity!=Identity(value.PopulationIdentity,value.BindingIdentity)||value.Rows is null||value.Rows.Length>MaximumRows)throw Bad();
  // Keep the existing complete entity/scope validation unchanged. This is a
  // new role envelope, not a relaxation of the v1 unique-quest/entity codec.
  NewRebindNpcCandidates Envelope(NewRebindNpcCandidate[] rows)=>new(1,NewRebindNpcCandidatesProtocol.Mode,NewRebindNpcCandidatesProtocol.Identity(value.PopulationIdentity,value.BindingIdentity),value.SelectionId,value.PopulationIdentity,value.BindingIdentity,value.CharacterId,value.Connection,value.Map,value.Epoch,value.StoreRevision,value.RootSha256,rows);
  _=NewRebindNpcCandidatesProtocol.Encode(Envelope([]));
  var pairs=new HashSet<(uint,NewRebindNpcRole)>();var entities=new Dictionary<uint,NewConfiguredEntity>();
  foreach(var row in value.Rows)
  {
   if(row is null||!Enum.IsDefined(row.Role)||!pairs.Add((row.Quest,row.Role))||row.Entity is null)throw Bad();
   _=NewRebindNpcCandidatesProtocol.Encode(Envelope([new(row.Quest,row.Entity)]));
   if(entities.TryGetValue(row.Entity.EntityId,out var previous)&&previous!=row.Entity)throw Bad();
   entities[row.Entity.EntityId]=row.Entity;
  }
  if(entities.Count>MaximumEntities||!value.Rows.Select(r=>(r.Quest,r.Role)).SequenceEqual(value.Rows.OrderBy(r=>r.Quest).ThenBy(r=>r.Role).Select(r=>(r.Quest,r.Role))))throw Bad();
  var bytes=JsonSerializer.SerializeToUtf8Bytes(value,Json);if(bytes.Length>MaximumBytes)throw Bad();return bytes;
 }
 public static NewRebindNpcRoles Decode(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is <1 or >MaximumBytes)throw Bad();
  try{var value=JsonSerializer.Deserialize<NewRebindNpcRoles>(bytes,Json)??throw Bad();if(!bytes.SequenceEqual(Encode(value)))throw Bad();return value;}catch(JsonException){throw Bad();}
 }
 static InvalidDataException Bad()=>new("rebind_npc_roles_invalid");
}
