using System.Collections.Immutable;
namespace XinWuLin.All31Combat;
/// <summary>Immutable source-pinned per-map policy admission. Read-only source entities are never HP targets.</summary>
public sealed class CombatMapRegistry
{
 public string PolicyId{get;}
 public PrototypeRuntimePolicy? PrototypePolicy{get;}
 public uint MapId{get;} public uint RuntimeMapId=>1_000_000+MapId;
 public string SubsetSha256{get;}
 public ImmutableDictionary<uint,MonsterRow> Monsters{get;}
 public ImmutableArray<MonsterRow> ReadOnlyMonsters{get;}
 public MapBudget Budget{get;}
 private CombatMapRegistry(All31Registry source,uint mapId,string policyId=NewCombatPolicy.Id,PrototypeRuntimePolicy? prototypePolicy=null)
 {
  PrototypePolicy=prototypePolicy;PolicyId=policyId;var rows=source.ForMap(mapId);MapId=mapId;Budget=source.Budgets[mapId];
  Monsters=rows.Where(x=>x.SourceJoinCombat&&!x.SourceUndead).ToImmutableDictionary(x=>x.EntityId);
  ReadOnlyMonsters=rows.Where(x=>!x.SourceJoinCombat||x.SourceUndead).ToImmutableArray();
  SubsetSha256=NewCombatPolicy.Hash(new{RegistrySha256=All31Registry.FileSha256,PolicyId,MapId,SourceRows=rows.OrderBy(x=>x.EntityId).ToArray()});
 }
 public static CombatMapRegistry ForMap(All31Registry source,uint mapId){ArgumentNullException.ThrowIfNull(source);return new(source,mapId);}
 public static CombatMapRegistry ForRuntimeFieldMap(All31Registry source,uint mapId)
 {ArgumentNullException.ThrowIfNull(source);if(mapId!=3)throw new InvalidDataException("field_profile_map3_only");return new(source,mapId,FieldRuntimeCombatPolicy.Id);}
 public static CombatMapRegistry ForRuntimePrototypeFieldMap(All31Registry source,PrototypeRuntimePolicy policy)
 {ArgumentNullException.ThrowIfNull(source);ArgumentNullException.ThrowIfNull(policy);if(!policy.OwnsRegistry(source))throw new InvalidDataException("prototype_registry_exact_owned_policy");return new(source,policy.MapId,policy.PolicyId,policy);}
 internal static bool Finite(double x)=>double.IsFinite(x)&&Math.Abs(x)<=1_000_000;
}
