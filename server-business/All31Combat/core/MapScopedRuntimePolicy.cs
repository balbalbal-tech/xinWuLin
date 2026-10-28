using System.Collections.Immutable;
namespace XinWuLin.All31Combat;

// NEW server-owned, explicitly map-scoped full-source policy. This is NOT a network
// map grant: the trusted Host source-policy/catalog admission selects the pilot map.
// Existing v2/v3 factories and their exact map3 identity shapes remain unchanged.
public sealed partial class PrototypeRuntimePolicy
{
 public const string MapScopedFamily="NEW-map-scoped-full-roster-runtime-hit-v4";
 public const string MapScopedProfilePrefix="NEW-map-scoped-full-roster-field-fresh-v4:";
 public const int MapScopedMaximumEntities=256;
 public bool IsMapScopedV4{get;}
 public static bool IsMapScopedPolicyId(string? id)=>id is not null&&id.StartsWith(MapScopedFamily+":",StringComparison.Ordinal)&&Hex64(id[(MapScopedFamily.Length+1)..]);
 private PrototypeRuntimePolicy(All31Registry source,uint mapId,string sourceIdentity,ImmutableArray<FullRosterRuntimeRule> rules,
  ImmutableDictionary<uint,MonsterRow> canonical,ImmutableDictionary<uint,(MonsterRow Source,double Leash)> dynamic)
 {
  registry=source;MapId=mapId;SourcePolicyIdentity=sourceIdentity;IsMapScopedV4=true;FullRosterRules=rules;this.canonical=canonical;allowed=dynamic;
  Rules=rules.Where(r=>r.MotionKind==ChaseMotion).Select(r=>new PrototypeRuntimeRule(r.PrototypeId,r.ModelId,r.MaximumLeash)).ToImmutableArray();
  IdentitySha256=NewCombatPolicy.Hash(new{Version=4,Family=MapScopedFamily,MapId=mapId,RuntimeMapId=1_000_000u+mapId,MaximumEntities=MapScopedMaximumEntities,SourcePolicyIdentity=sourceIdentity,
   Rules=rules,SourceRows=SourceEntities,DynamicSourceRows=AllowedEntities,StaticSourceRows=StaticEntities});
 }
 public static PrototypeRuntimePolicy CreateMapScopedV4(All31Registry canonicalRegistry,uint mapId,string validatedConfigurationIdentity,IReadOnlyCollection<FullRosterRuntimeRule> rules)
 {
  ArgumentNullException.ThrowIfNull(canonicalRegistry);ArgumentNullException.ThrowIfNull(rules);
  var ownedRules=rules.ToArray();
  if(!All31Registry.AllowedMaps.Contains(mapId)||!Hex64(validatedConfigurationIdentity)||ownedRules.Length is <1 or >16||ownedRules.Any(r=>r is null)||ownedRules.Select(r=>r.PrototypeId).Distinct().Count()!=ownedRules.Length)
   throw new InvalidDataException("map_scoped_policy_shape");
  var rows=canonicalRegistry.ForMap(mapId).ToArray();
  if(rows.Length is <1 or >MapScopedMaximumEntities||rows.Any(r=>r.MapId!=mapId||r.RuntimeMapId!=1_000_000u+mapId||r.SourceMapType!=1||r.Role!="Monster"||r.SourceTable!="creature_spawn"||!r.SourceJoinCombat||r.SourceUndead||r.Placeholder))
   throw new InvalidDataException("map_scoped_source_shape");
  var canonical=rows.ToImmutableDictionary(r=>r.EntityId);var classified=new HashSet<uint>();var dynamic=ImmutableDictionary.CreateBuilder<uint,(MonsterRow Source,double Leash)>();
  foreach(var rule in ownedRules)
  {
   if(rule.PrototypeId==0||rule.ModelId==0||!double.IsFinite(rule.MaximumLeash)||
    (rule.MotionKind==StaticMotion?rule.StrikeEnabled||rule.MaximumLeash!=0:rule.MotionKind!=ChaseMotion||!rule.StrikeEnabled||rule.MaximumLeash is <2 or >MaximumLeash))
    throw new InvalidDataException("map_scoped_rule_shape");
   var selected=rows.Where(r=>r.PrototypeId==rule.PrototypeId&&r.ModelId==rule.ModelId).ToArray();if(selected.Length==0)throw new InvalidDataException("map_scoped_source_empty");
   foreach(var row in selected){if(!classified.Add(row.EntityId))throw new InvalidDataException("map_scoped_source_duplicate");if(rule.MotionKind==ChaseMotion)dynamic.Add(row.EntityId,(row,rule.MaximumLeash));}
  }
  if(classified.Count!=canonical.Count)throw new InvalidDataException("map_scoped_source_incomplete");
  return new(canonicalRegistry,mapId,validatedConfigurationIdentity,ownedRules.OrderBy(r=>r.PrototypeId).ToImmutableArray(),canonical,dynamic.ToImmutable());
 }
}
