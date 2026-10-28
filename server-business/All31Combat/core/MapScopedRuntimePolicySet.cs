using System.Collections.Immutable;
namespace XinWuLin.All31Combat;

// Trusted-server collection, not a deserializable capability or a client map grant.
// Fresh root uses the existing V4 family, bound once to this entire immutable map set.
public sealed class MapScopedRuntimePolicySet
{
 public const int MaximumMaps=31;
 readonly All31Registry registry;
 public ImmutableDictionary<uint,PrototypeRuntimePolicy> Maps{get;}
 public string SourceBundleIdentity{get;}public string IdentitySha256{get;}
 public string SaveProfile=>PrototypeRuntimePolicy.MapScopedProfilePrefix+IdentitySha256;
 private MapScopedRuntimePolicySet(All31Registry registry,string sourceIdentity,ImmutableDictionary<uint,PrototypeRuntimePolicy> maps)
 {
  this.registry=registry;SourceBundleIdentity=sourceIdentity;Maps=maps;
  IdentitySha256=NewCombatPolicy.Hash(new{Version=4,Family=PrototypeRuntimePolicy.MapScopedFamily,MaximumMaps,MaximumEntities=PrototypeRuntimePolicy.MapScopedMaximumEntities,SourceBundleIdentity=sourceIdentity,
   Maps=maps.Values.OrderBy(p=>p.MapId).Select(p=>new{p.MapId,p.SourcePolicyIdentity,p.IdentitySha256,p.PolicyId})});
 }
 public static MapScopedRuntimePolicySet Create(All31Registry canonicalRegistry,string validatedSourceBundleIdentity,IReadOnlyCollection<PrototypeRuntimePolicy> policies)
 {
  ArgumentNullException.ThrowIfNull(canonicalRegistry);ArgumentNullException.ThrowIfNull(policies);
  var snapshot=policies.ToArray();
  if(validatedSourceBundleIdentity is not{Length:64}||!validatedSourceBundleIdentity.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||snapshot.Length is <1 or >MaximumMaps||
   snapshot.Any(p=>p is null||!p.IsMapScopedV4||!p.OwnsRegistry(canonicalRegistry)||p.SourceEntities.Length is <1 or >PrototypeRuntimePolicy.MapScopedMaximumEntities)||snapshot.Select(p=>p.MapId).Distinct().Count()!=snapshot.Length)
   throw new InvalidDataException("map_scoped_owned_policy_set");
  return new(canonicalRegistry,validatedSourceBundleIdentity,snapshot.ToImmutableDictionary(p=>p.MapId));
 }
 public bool OwnsRegistry(All31Registry candidate)=>ReferenceEquals(registry,candidate);
 public bool OwnsPolicy(PrototypeRuntimePolicy candidate)=>candidate is not null&&Maps.TryGetValue(candidate.MapId,out var owned)&&ReferenceEquals(candidate,owned);
 public PrototypeRuntimePolicy RequireMap(uint mapId)=>Maps.TryGetValue(mapId,out var policy)?policy:throw new InvalidDataException("map_scoped_map_not_configured");
}
