using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Current NEW config is upgraded in place. No V5, alternate profile, or old-file migration.
// This parser owns source classification; config cannot manufacture attacks for source-static rows.
internal sealed class NewMapScopedFieldPolicyBundle
{
 internal const int MaximumBytes=65536,ActorsPerPart=32,MaximumParts=8,MaximumPartBytes=32768,MaximumFrameBytes=MaximumParts*MaximumPartBytes;
 internal static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=10};
 private sealed record Document([property:JsonRequired] int Version,[property:JsonRequired] string Profile,[property:JsonRequired] bool Enabled,[property:JsonRequired] MapDocument[] Maps);
 private sealed record MapDocument([property:JsonRequired] uint MapId,[property:JsonRequired] NewMapScopedFieldPrototypeRule[] Rules);
 private sealed record SourceSpec(uint Map,uint Prototype,uint Model,int Count,bool Static,string Resource,uint Ai,int Chant,int Channel,int Cast,int Cleanup,NewMapScopedFieldAttackReference? Attack);
 // Derived from actual canonical Registry and retained WorldDB cover/resource evidence.
 // Raw source stages are provenance, not the NEW scheduler's timing or recovered original formula.
 private static readonly SourceSpec[] Retained=
 [
  new(9,1184,4050,60,false,"monster_10011",458,0,533,500,0,new(11971,11989,"act","act_280")),
  new(9,1185,4060,30,false,"monster_10021",459,0,500,566,0,new(11971,11989,"act","act_272")),
  new(9,1195,4054,55,false,"monster_10015",464,0,500,666,0,new(11971,11989,"act","act_277")),
  new(9,1214,4059,30,false,"monster_10020",469,0,466,600,0,new(11971,11989,"act","act_273")),
  new(9,1258,4052,4,true,"monster_10013",0,0,0,0,0,null),
  new(9,2044,1536,1,false,"monster_10189",605,0,600,433,0,new(11971,11989,"act","act_123")),
  new(9,2045,4359,1,false,"monster_10131",606,0,600,400,0,new(11971,11989,"act","act_174")),
  new(39,1180,4099,54,false,"monster_10025",455,0,700,333,0,new(11971,11989,"act","act_268")),
  new(39,1181,4100,86,false,"monster_10026",456,0,700,333,0,new(11971,11989,"act","act_267")),
  new(39,1183,4058,56,false,"monster_10019",457,0,500,500,0,new(11971,11989,"act","act_274")),
  new(39,1184,4050,43,false,"monster_10011",458,0,533,500,0,new(11971,11989,"act","act_280")),
  new(39,1187,4101,1,false,"monster_10027",461,0,700,333,0,new(11971,11989,"act","act_266")),
  new(39,1261,4052,3,true,"monster_10013",0,0,0,0,0,null),
  new(39,1262,4084,1,true,"monster_10078",0,0,0,0,0,null),
  new(39,2136,1537,10,false,"monster_10190",695,0,600,500,0,new(11971,11989,"act","act_122")),
  new(93,2006,1536,1,false,"monster_10189",567,0,600,433,0,new(11971,11989,"act","act_123")),
  new(93,2007,1537,13,false,"monster_10190",568,0,600,500,0,new(11971,11989,"act","act_122")),
  new(93,2008,4177,11,false,"monster_10051",569,0,500,566,0,new(11971,11989,"act","act_244")),
  new(93,2009,4343,30,false,"monster_10122",570,0,433,566,0,new(11971,11989,"act","act_183")),
 ];
 internal static NewMapScopedFieldSourceBinding[] RetainedAttackBindings()=>Retained.Where(s=>s.Attack is not null).DistinctBy(s=>(s.Prototype,s.Model)).Select(s=>new NewMapScopedFieldSourceBinding(s.Prototype,s.Model,s.Resource,s.Ai,s.Chant,s.Channel,s.Cast,s.Cleanup,s.Attack,false)).ToArray();
 readonly All31Registry registry;
 internal bool Enabled{get;}internal string Identity{get;}
 internal IReadOnlyDictionary<uint,NewMapScopedFieldPolicySet> Maps{get;}
 internal MapScopedRuntimePolicySet Domain{get;}
 private NewMapScopedFieldPolicyBundle(bool enabled,All31Registry registry,Dictionary<uint,NewMapScopedFieldPolicySet> maps)
 {
  this.registry=registry;Enabled=enabled;Maps=new ReadOnlyDictionary<uint,NewMapScopedFieldPolicySet>(new Dictionary<uint,NewMapScopedFieldPolicySet>(maps));
  Identity=NewMapScopedFieldPolicySet.Hash(new{Version=4,Profile=NewMapScopedFieldPolicySet.Profile,Mode=NewMapScopedFieldPolicySet.Mode,MaximumActors=NewMapScopedFieldPolicySet.MaximumActors,ActorsPerPart,MaximumParts,
   Maps=Maps.Values.OrderBy(x=>x.MapId).Select(x=>new{x.MapId,x.Identity})});
  var policies=Maps.Values.Select(x=>PrototypeRuntimePolicy.CreateMapScopedV4(registry,x.MapId,x.Identity,x.Actors.Values.Select(a=>a.Rule).Distinct().Select(r=>new FullRosterRuntimeRule(r.PrototypeId,r.SourceModelId,r.MotionKind,r.Attack is not null,r.LeashRange)).ToArray())).ToArray();
  Domain=MapScopedRuntimePolicySet.Create(registry,Identity,policies);
 }
 internal static NewMapScopedFieldPolicyBundle Parse(ReadOnlyMemory<byte> bytes,All31Registry registry)
 {
  ArgumentNullException.ThrowIfNull(registry);
  if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("map_scoped_bundle_budget");
  if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];using var parsed=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=10});Unique(parsed.RootElement);
  var d=parsed.RootElement.Deserialize<Document>(Json)??throw new InvalidDataException("map_scoped_bundle_null");
  if(d.Version!=4||d.Profile!=NewMapScopedFieldPolicySet.Profile||d.Maps is null||d.Maps.Length is <1 or >3||d.Maps.Any(x=>x is null)||!d.Maps.Any(x=>x.MapId==93)||d.Maps.Select(x=>x.MapId).Distinct().Count()!=d.Maps.Length)
   throw new InvalidDataException("map_scoped_bundle_scope");
  var maps=new Dictionary<uint,NewMapScopedFieldPolicySet>();
  foreach(var item in d.Maps)
  {
   var specs=Retained.Where(s=>s.Map==item.MapId).ToArray();
   if(specs.Length==0||item.Rules is null||item.Rules.Length!=specs.Length||item.Rules.Any(r=>r is null)||item.Rules.Select(r=>r.PrototypeId).Distinct().Count()!=specs.Length)throw new InvalidDataException("map_scoped_bundle_rules");
   var full=registry.ForMap(item.MapId).OrderBy(x=>x.EntityId).ToArray();
   if(full.Length!=specs.Sum(s=>s.Count)||full.Length>NewMapScopedFieldPolicySet.MaximumActors||full.Any(x=>x.MapId!=item.MapId||x.RuntimeMapId!=1_000_000+item.MapId||x.SourceMapType!=1||x.Role!="Monster"||x.SourceTable!="creature_spawn"||!x.SourceJoinCombat||x.SourceUndead||x.Placeholder||!x.Respawn))throw new InvalidDataException("map_scoped_bundle_canonical_source");
   var selected=new Dictionary<uint,NewMapScopedFieldPolicySelection>();
   foreach(var rule in item.Rules)
   {
    var spec=specs.SingleOrDefault(s=>s.Prototype==rule.PrototypeId);
    if(spec is null||rule.SourceModelId!=spec.Model||rule.PresentationKind!="NEW-Wulai-placeholder")throw new InvalidDataException("map_scoped_bundle_source_binding");
    if(spec.Static)
    {
     if(spec.Attack is not null||rule.MotionKind!="Static"||rule.Attack is not null||rule.MovementSpeed!=0||rule.LeashRange!=0)throw new InvalidDataException("map_scoped_source_static_cannot_attack_or_move");
    }
    else
    {
     var attack=rule.Attack;
     if(spec.Attack is null||rule.MotionKind!="NEW-Chase"||attack is null||!double.IsFinite(rule.MovementSpeed)||rule.MovementSpeed is <0.1 or >5||!double.IsFinite(rule.LeashRange)||rule.LeashRange is <2 or >12||!double.IsFinite(attack.ContactRange)||attack.ContactRange is <0.1 or >1.5||attack.WindupMilliseconds is <0 or >10000||attack.RecoveryMilliseconds is <0 or >10000||attack.CooldownMilliseconds is <500 or >10000||attack.CooldownMilliseconds<attack.WindupMilliseconds+attack.RecoveryMilliseconds)throw new InvalidDataException("map_scoped_bundle_new_rule");
    }
    var rows=full.Where(x=>x.PrototypeId==spec.Prototype&&x.ModelId==spec.Model).ToArray();if(rows.Length!=spec.Count)throw new InvalidDataException("map_scoped_bundle_source_count");
    var source=new NewMapScopedFieldSourceBinding(spec.Prototype,spec.Model,spec.Resource,spec.Ai,spec.Chant,spec.Channel,spec.Cast,spec.Cleanup,spec.Attack,false);
    foreach(var row in rows)
    {
     var actor=new NewMapScopedFieldActor(row.EntityId,row.PrototypeId,row.ModelId,row.X,row.Z,row.Respawn,rule.MotionKind,rule.PresentationKind,source.Attack);
     selected.Add(row.EntityId,new(row,rule,source,actor));
    }
   }
   if(!selected.Keys.ToHashSet().SetEquals(full.Select(x=>x.EntityId)))throw new InvalidDataException("map_scoped_bundle_full_closure");
   maps.Add(item.MapId,new(d.Enabled,item.MapId,selected,item.Rules));
  }
  return new(d.Enabled,registry,maps);
 }
 internal bool OwnsRegistry(All31Registry candidate)=>ReferenceEquals(registry,candidate);
 internal NewMapScopedFieldPolicySet RequireMap(uint mapId)=>Maps.TryGetValue(mapId,out var map)?map:throw new InvalidDataException("map_scoped_bundle_map_not_configured");
 internal int PartsFor(uint mapId)=>(RequireMap(mapId).Actors.Count+ActorsPerPart-1)/ActorsPerPart;
 private static void Unique(JsonElement e)
 {if(e.ValueKind==JsonValueKind.Object){var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!keys.Add(p.Name))throw new InvalidDataException("map_scoped_bundle_duplicate_property");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
}
