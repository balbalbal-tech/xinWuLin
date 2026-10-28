using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business.FieldAi;

// Pure client display admission identity, not a runtime pose/strike authority. No Core reference.
// Input policy is already canonical-classified; never construct rules from a packet.
internal sealed record NewFieldMapScopedClientMapIdentity(string DomainIdentity,string PolicyId,string SubsetSha256,int SourceActors,int DynamicActors,int StaticActors)
{
 private sealed record Rule(uint PrototypeId,uint ModelId,string MotionKind,bool StrikeEnabled,double MaximumLeash);
 internal static NewFieldMapScopedClientMapIdentity Create(All31Registry registry,NewMapScopedFieldPolicySet policy)
 {
  ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(policy);if(policy.MapId!=93||!NewConfiguredMapScopedFieldPresentation.Hex(policy.Identity,64))throw new InvalidDataException("field_map_scoped_client_policy");
  var source=registry.ForMap(93).OrderBy(x=>x.EntityId).ToArray();if(source.Length!=55||policy.Actors.Count!=55||source.Any(row=>!policy.Actors.TryGetValue(row.EntityId,out var selected)||row!=selected.Identity))throw new InvalidDataException("field_map_scoped_client_policy_source_mismatch");
  var rules=policy.Actors.Values.Select(x=>x.Rule).Distinct().OrderBy(x=>x.PrototypeId).Select(x=>new Rule(x.PrototypeId,x.SourceModelId,x.MotionKind,x.Attack is not null,x.LeashRange)).ToArray();
  var dynamic=source.Where(x=>policy.Actors[x.EntityId].Rule.MotionKind=="NEW-Chase").ToArray();var statics=source.Where(x=>policy.Actors[x.EntityId].Rule.MotionKind=="Static").ToArray();if(dynamic.Length!=55||statics.Length!=0||rules.Length!=4)throw new InvalidDataException("field_map_scoped_client_classification");
  static string Hash<T>(T value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value))).ToLowerInvariant();
  const string Family="NEW-map-scoped-full-roster-runtime-hit-v4";
  string identity=Hash(new{Version=4,Family,MapId=93u,RuntimeMapId=1000093u,MaximumEntities=64,SourcePolicyIdentity=policy.Identity,Rules=rules,SourceRows=source,DynamicSourceRows=dynamic,StaticSourceRows=statics});string policyId=Family+":"+identity;
  // FileSha256 is the published compatibility registry ID, not an actual-file verification claim.
  // Complete current canonical rows participate in the semantic identity and subset below.
  string subset=Hash(new{RegistrySha256=All31Registry.FileSha256,PolicyId=policyId,MapId=93u,SourceRows=source});return new(identity,policyId,subset,55,55,0);
 }
}
