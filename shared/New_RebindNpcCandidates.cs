using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewRebindNpcCandidate(uint Quest,NewConfiguredEntity Entity);
public sealed record NewRebindNpcCandidates(int Version,string Mode,string Identity,string SelectionId,string PopulationIdentity,string BindingIdentity,string CharacterId,long Connection,uint Map,long Epoch,long StoreRevision,string RootSha256,NewRebindNpcCandidate[] Rows);
public static class NewRebindNpcCandidatesProtocol
{
 public const ushort Ready=63154;public const int MaximumBytes=60*1024,MaximumRows=3;
 public const string Mode="NEW-rebind-guide-publisher-candidates-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=5};
 public static string Identity(string population,string binding){if(!Hex(population,64)||!Hex(binding,64))throw Bad();return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{Mode,Population=population,Binding=binding,MaximumRows,MaximumBytes}))).ToLowerInvariant();}
 public static byte[] Encode(NewRebindNpcCandidates r)
 {
  if(r is null||r.Version!=1||r.Mode!=Mode||!Hex(r.SelectionId,32)||!Hex(r.CharacterId,32)||r.Identity!=Identity(r.PopulationIdentity,r.BindingIdentity)||r.Connection<1||r.Map<1||r.Epoch<1||r.StoreRevision<1||!Hex(r.RootSha256,64)||r.Rows is null||r.Rows.Length>MaximumRows)throw Bad();
  var quests=new HashSet<uint>();var entities=new HashSet<uint>();
  foreach(var row in r.Rows){var e=row?.Entity;if(row is null||row.Quest is <1267 or >1269||!quests.Add(row.Quest)||e is null||!entities.Add(e.EntityId)||e.EntityId==0||e.SourceId==0||e.PrototypeId==0||e.ModelId==0||e.ClientMapId!=r.Map||e.Role!="Npc"||!Hex(e.SourceRecordSha256,64)||!Text(e.Name,256)||!Text(e.SourceTable,64)||!Text(e.Provenance,512)||!Text(e.PlacementPolicy,128)||e.ModelSfx is null||e.ModelSfx.Length>128||!double.IsFinite(e.X)||!double.IsFinite(e.Y)||!double.IsFinite(e.Z)||!double.IsFinite(e.Heading)||e.DestinationMapId is not null||e.ArrivalPointId is not null||e.ArrivalX is not null||e.ArrivalZ is not null)throw Bad();}
  if(!r.Rows.Select(x=>x.Quest).SequenceEqual(r.Rows.Select(x=>x.Quest).Order()))throw Bad();var bytes=JsonSerializer.SerializeToUtf8Bytes(r,Json);if(bytes.Length>MaximumBytes)throw Bad();return bytes;
 }
 public static NewRebindNpcCandidates Decode(ReadOnlySpan<byte> bytes){if(bytes.Length is <1 or >MaximumBytes)throw Bad();try{var r=JsonSerializer.Deserialize<NewRebindNpcCandidates>(bytes,Json)??throw Bad();if(!bytes.SequenceEqual(Encode(r)))throw Bad();return r;}catch(JsonException){throw Bad();}}
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static bool Text(string? s,int n)=>!string.IsNullOrWhiteSpace(s)&&s.Length<=n;
 static InvalidDataException Bad()=>new("rebind_npc_candidates_invalid");
}
