using System.Collections.Immutable;
namespace XinWuLin.All31Combat;

// NEW trusted-server policy, not a network DTO and not a reconstruction of GS AI.
// The source-policy loader validates source motion/attack evidence. This factory owns
// canonical identities and binds the complete classification into the durable profile.
public sealed record FullRosterRuntimeRule(uint PrototypeId,uint ModelId,string MotionKind,bool StrikeEnabled,double MaximumLeash);
public sealed partial class PrototypeRuntimePolicy
{
 public const string FullRosterFamily="NEW-map3-full-roster-runtime-hit-v3";
 public const string FullRosterProfilePrefix="NEW-map3-full-roster-field-fresh-v3:";
 public const string StaticMotion="Static",ChaseMotion="NEW-Chase";
 public const int FullRosterMaximumEntities=164;
 public bool IsFullRosterV3{get;}
 public ImmutableArray<FullRosterRuntimeRule> FullRosterRules{get;}=ImmutableArray<FullRosterRuntimeRule>.Empty;
 public ImmutableArray<MonsterRow> SourceEntities=>canonical.Values.OrderBy(x=>x.EntityId).ToImmutableArray();
 public ImmutableArray<MonsterRow> StaticEntities=>SourceEntities.Where(x=>!allowed.ContainsKey(x.EntityId)).ToImmutableArray();
 public bool CanStrike(MonsterRow row)=>Allows(row);
 public static bool IsFullRosterPolicyId(string? id)=>id is not null&&id.StartsWith(FullRosterFamily+":",StringComparison.Ordinal)&&Hex64(id[(FullRosterFamily.Length+1)..]);
 private PrototypeRuntimePolicy(All31Registry source,string sourceIdentity,ImmutableArray<FullRosterRuntimeRule> rules,
  ImmutableDictionary<uint,MonsterRow> canonical,ImmutableDictionary<uint,(MonsterRow Source,double Leash)> dynamic)
 {
  registry=source;SourcePolicyIdentity=sourceIdentity;IsFullRosterV3=true;FullRosterRules=rules;this.canonical=canonical;allowed=dynamic;
  Rules=rules.Where(r=>r.MotionKind==ChaseMotion).Select(r=>new PrototypeRuntimeRule(r.PrototypeId,r.ModelId,r.MaximumLeash)).ToImmutableArray();
  IdentitySha256=NewCombatPolicy.Hash(new{Version=3,Family=FullRosterFamily,MapId=3u,SourcePolicyIdentity=sourceIdentity,
   Rules=rules,SourceRows=SourceEntities,DynamicSourceRows=AllowedEntities,StaticSourceRows=StaticEntities});
 }
 public static PrototypeRuntimePolicy CreateFullRosterV3(All31Registry canonicalRegistry,string validatedConfigurationIdentity,IReadOnlyCollection<FullRosterRuntimeRule> rules)
 {
  ArgumentNullException.ThrowIfNull(canonicalRegistry);ArgumentNullException.ThrowIfNull(rules);
  var ownedRules=rules.ToArray();var rows=canonicalRegistry.ForMap(3).ToArray();
  if(!Hex64(validatedConfigurationIdentity)||ownedRules.Length is <1 or >16||ownedRules.Any(r=>r is null)||ownedRules.Select(r=>r.PrototypeId).Distinct().Count()!=ownedRules.Length)
   throw new InvalidDataException("full_roster_policy_shape");
  if(rows.Length is <1 or >FullRosterMaximumEntities||rows.Any(r=>r.MapId!=3||r.RuntimeMapId!=1_000_003||r.SourceMapType!=1||r.Role!="Monster"||r.SourceTable!="creature_spawn"||!r.SourceJoinCombat||r.SourceUndead||r.Placeholder))
   throw new InvalidDataException("full_roster_source_shape");
  var canonical=rows.ToImmutableDictionary(r=>r.EntityId);var classified=new HashSet<uint>();
  var dynamic=ImmutableDictionary.CreateBuilder<uint,(MonsterRow Source,double Leash)>();
  foreach(var rule in ownedRules)
  {
   if(rule.PrototypeId==0||rule.ModelId==0||!double.IsFinite(rule.MaximumLeash)||
    (rule.MotionKind==StaticMotion?rule.StrikeEnabled||rule.MaximumLeash!=0:
     rule.MotionKind!=ChaseMotion||!rule.StrikeEnabled||rule.MaximumLeash is <2 or >MaximumLeash))
    throw new InvalidDataException("full_roster_rule_shape");
   var selected=rows.Where(r=>r.PrototypeId==rule.PrototypeId&&r.ModelId==rule.ModelId).ToArray();
   if(selected.Length==0)throw new InvalidDataException("full_roster_source_empty");
   foreach(var row in selected){if(!classified.Add(row.EntityId))throw new InvalidDataException("full_roster_source_duplicate");if(rule.MotionKind==ChaseMotion)dynamic.Add(row.EntityId,(row,rule.MaximumLeash));}
  }
  if(classified.Count!=canonical.Count)throw new InvalidDataException("full_roster_source_incomplete");
  return new(canonicalRegistry,validatedConfigurationIdentity,ownedRules.OrderBy(r=>r.PrototypeId).ToImmutableArray(),canonical,dynamic.ToImmutable());
 }
}
