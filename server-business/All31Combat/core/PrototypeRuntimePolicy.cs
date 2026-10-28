using System.Collections.Immutable;
namespace XinWuLin.All31Combat;

// NEW explicitly configured field policy, not source GS AI or a client capability.
public sealed record PrototypeRuntimeRule(uint PrototypeId,uint ModelId,double MaximumLeash);
public sealed partial class PrototypeRuntimePolicy
{
 public const string Family="NEW-map3-canonical-prototype-runtime-hit-v2";
 public const string ProfilePrefix="NEW-map3-canonical-prototype-field-fresh-v2:";
 public const double MaximumLeash=12;
 private readonly All31Registry registry;
 private readonly ImmutableDictionary<uint,MonsterRow> canonical;
 private readonly ImmutableDictionary<uint,(MonsterRow Source,double Leash)> allowed;
 public string IdentitySha256{get;}public string SourcePolicyIdentity{get;}
 public uint MapId{get;}=3;
 public string PolicyId=>(IsMapScopedV4?MapScopedFamily:IsFullRosterV3?FullRosterFamily:Family)+":"+IdentitySha256;
 public string SaveProfile=>(IsMapScopedV4?MapScopedProfilePrefix:IsFullRosterV3?FullRosterProfilePrefix:ProfilePrefix)+IdentitySha256;
 public ImmutableArray<PrototypeRuntimeRule> Rules{get;}
 public ImmutableArray<MonsterRow> AllowedEntities=>allowed.Values.Select(x=>x.Source).OrderBy(x=>x.EntityId).ToImmutableArray();
 private PrototypeRuntimePolicy(All31Registry registry,string sourceIdentity,ImmutableArray<PrototypeRuntimeRule> rules,ImmutableDictionary<uint,(MonsterRow Source,double Leash)> allowed)
 {this.registry=registry;SourcePolicyIdentity=sourceIdentity;Rules=rules;this.allowed=allowed;canonical=registry.ForMap(3).ToImmutableDictionary(x=>x.EntityId);IdentitySha256=NewCombatPolicy.Hash(new{Version=2,Family,MapId=3u,SourcePolicyIdentity=sourceIdentity,Rules=rules,AllowedSourceRows=AllowedEntities});}
 public static PrototypeRuntimePolicy Create(All31Registry canonicalRegistry,string validatedConfigurationIdentity,IReadOnlyCollection<PrototypeRuntimeRule> rules)
 {
  ArgumentNullException.ThrowIfNull(canonicalRegistry);ArgumentNullException.ThrowIfNull(rules);
  var ownedRules=rules.ToArray();
  if(!Hex64(validatedConfigurationIdentity)||ownedRules.Length is <1 or >16||ownedRules.Any(r=>r is null)||ownedRules.Select(r=>r.PrototypeId).Distinct().Count()!=ownedRules.Length)throw new InvalidDataException("prototype_runtime_policy_shape");
  var selected=ImmutableDictionary.CreateBuilder<uint,(MonsterRow Source,double Leash)>();
  foreach(var rule in ownedRules)
  {
   if(rule.PrototypeId==0||rule.ModelId==0||!double.IsFinite(rule.MaximumLeash)||rule.MaximumLeash is <2 or >MaximumLeash)throw new InvalidDataException("prototype_runtime_policy_rule");
   var rows=canonicalRegistry.ForMap(3).Where(x=>x.PrototypeId==rule.PrototypeId&&x.ModelId==rule.ModelId&&x.MapId==3&&x.RuntimeMapId==1_000_003&&x.SourceMapType==1&&x.Role=="Monster"&&x.SourceTable=="creature_spawn"&&x.SourceJoinCombat&&!x.SourceUndead&&!x.Placeholder).ToArray();
   if(rows.Length==0)throw new InvalidDataException("prototype_runtime_source_empty");foreach(var row in rows)selected.Add(row.EntityId,(row,rule.MaximumLeash));
  }
  if(selected.Count is <1 or >96)throw new InvalidDataException("prototype_runtime_entity_budget");
  return new(canonicalRegistry,validatedConfigurationIdentity,ownedRules.OrderBy(r=>r.PrototypeId).ToImmutableArray(),selected.ToImmutable());
 }
 public bool OwnsRegistry(All31Registry candidate)=>ReferenceEquals(registry,candidate);
 public bool Allows(MonsterRow row)=>row is not null&&allowed.TryGetValue(row.EntityId,out var x)&&x.Source==row;
 public static bool IsPolicyId(string? id)=>IsMapScopedPolicyId(id)||IsFullRosterPolicyId(id)||id is not null&&id.StartsWith(Family+":",StringComparison.Ordinal)&&Hex64(id[(Family.Length+1)..]);
 private static bool Hex64(string? x)=>x is{Length:64}&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public bool PoseValid(RuntimeTargetPoseQuery q,RuntimeTargetPoseObservation? p)
 {
  var t=q.Target;var r=t.Identity;
  if(!canonical.TryGetValue(r.EntityId,out var source)||r!=source||p is null||q.MapId!=MapId||p.InstanceId!=q.InstanceId||p.MapId!=q.MapId||p.MapEpoch!=q.MapEpoch||p.EntityId!=r.EntityId||p.Generation!=t.Generation||p.TargetRevision!=t.Revision||p.PoseRevision<1||!FieldRuntimeCombatPolicy.Finite(p.X)||!FieldRuntimeCombatPolicy.Finite(p.Z))return false;
  if(!allowed.TryGetValue(r.EntityId,out var binding))return p.X==r.X&&p.Z==r.Z;
  double dx=p.X-r.X,dz=p.Z-r.Z;return dx*dx+dz*dz<=binding.Leash*binding.Leash;
 }
 public bool HitShapeValid(CombatMutation p)
 {
  if(p.After.PolicyId!=PolicyId)return false;if(p.Kind!="Damage")return p.RuntimeHit is null;
  var h=p.RuntimeHit;if(h is null||h.PolicyId!=PolicyId||h.OwnerWorldRevision<1||!FieldRuntimeCombatPolicy.Finite(h.OwnerX)||!FieldRuntimeCombatPolicy.Finite(h.OwnerZ)||p.EntityId is not uint id)return false;
  var t=p.After.Targets.SingleOrDefault(t=>t.Identity.EntityId==id);if(t is null||!PoseValid(new(null!,p.After.InstanceId,p.After.MapId,p.After.MapEpoch,t with{Revision=t.Revision-1}),h.Target))return false;
  double dx=h.OwnerX-h.Target.X,dz=h.OwnerZ-h.Target.Z;return dx*dx+dz*dz<=NewCombatPolicy.Range*NewCombatPolicy.Range;
 }
}
