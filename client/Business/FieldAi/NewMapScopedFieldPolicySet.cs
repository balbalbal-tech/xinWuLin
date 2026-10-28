using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business.FieldAi;

// NEW source association is not an original AI assignment, level, or damage formula.
internal sealed record NewMapScopedFieldAttackReference(uint DisplaySpellId,uint SourceLevelRecordId,string AnimationKey,string SourceAnimation);
internal sealed record NewMapScopedFieldSourceBinding(uint PrototypeId,uint ModelId,string Resource,uint SourceAiScriptId,int RawChant,int RawChannel,int RawCast,int RawCleanup,NewMapScopedFieldAttackReference? Attack,bool OriginalAnimationClosureAvailable);
internal sealed record NewMapScopedFieldAttackRule(
 [property:JsonRequired] double ContactRange,[property:JsonRequired] int WindupMilliseconds,
 [property:JsonRequired] int RecoveryMilliseconds,[property:JsonRequired] int CooldownMilliseconds);
internal sealed record NewMapScopedFieldPrototypeRule(
 [property:JsonRequired] uint PrototypeId,[property:JsonRequired] uint SourceModelId,
 [property:JsonRequired] string MotionKind,[property:JsonRequired] string PresentationKind,
 [property:JsonRequired] double MovementSpeed,[property:JsonRequired] double LeashRange,
 [property:JsonRequired] NewMapScopedFieldAttackRule? Attack);
// Owned local semantic descriptor. Wire projection is deliberately separate from policy identity.
internal sealed record NewMapScopedFieldActor(uint EntityId,uint PrototypeId,uint SourceModelId,double SourceX,double SourceZ,bool SourceRespawn,string MotionKind,string PresentationKind,NewMapScopedFieldAttackReference? Attack);
internal sealed record NewMapScopedFieldPolicySelection(MonsterRow Identity,NewMapScopedFieldPrototypeRule Rule,NewMapScopedFieldSourceBinding Source,NewMapScopedFieldActor Presentation);
internal sealed class NewMapScopedFieldPolicySet
{
 internal const string Profile="NEW-map93-full-roster-field-policy-v4",Mode="NEW-map93-full-roster-field-presentation-v4";
 internal const uint PilotMapId=93;internal const int MaximumBytes=65536,MaximumActors=64,RequiredActors=55,RequiredRules=4;
 internal bool Enabled{get;}internal uint MapId{get;}internal string Identity{get;}internal IReadOnlyDictionary<uint,NewMapScopedFieldPolicySelection> Actors{get;}
 private sealed record Document([property:JsonRequired] int Version,[property:JsonRequired] string Profile,[property:JsonRequired] bool Enabled,[property:JsonRequired] uint MapId,[property:JsonRequired] NewMapScopedFieldPrototypeRule[] Rules);
 private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8};
 // Exact map93 associations from the retained five-table WorldDB decode + resource manifest.
 // No original converted closure has yet been loaded/animated for these four actors.
 private static readonly (uint Prototype,uint Model,string Resource,string Animation,uint Ai,int Channel,int Cast,int Count)[] Retained=
 [(2006,1536,"monster_10189","act_123",567,600,433,1),(2007,1537,"monster_10190","act_122",568,600,500,13),
  (2008,4177,"monster_10051","act_244",569,500,566,11),(2009,4343,"monster_10122","act_183",570,433,566,30)];
 internal static NewMapScopedFieldSourceBinding[] RetainedBindings()=>Retained.Select(x=>new NewMapScopedFieldSourceBinding(x.Prototype,x.Model,x.Resource,x.Ai,0,x.Channel,x.Cast,0,new(11971,11989,"act",x.Animation),false)).ToArray();
 private NewMapScopedFieldPolicySet(Document d,Dictionary<uint,NewMapScopedFieldPolicySelection> actors)
 {
  Enabled=d.Enabled;MapId=d.MapId;Actors=new ReadOnlyDictionary<uint,NewMapScopedFieldPolicySelection>(actors);
  var semantic=new{Version=4,Profile,Mode,MapId=d.MapId,MaximumActors,Rules=d.Rules.OrderBy(x=>x.PrototypeId),Actors=actors.Values.OrderBy(x=>x.Identity.EntityId).Select(x=>new{x.Identity,x.Source,x.Presentation})};
  Identity=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(semantic,Json))).ToLowerInvariant();
 }
 internal static NewMapScopedFieldPolicySet Parse(ReadOnlyMemory<byte> bytes,All31Registry registry,IReadOnlyCollection<NewMapScopedFieldSourceBinding> trustedBindings)
 {
  ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(trustedBindings);
  if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("map_scoped_source_policy_budget");
  if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);
  var d=doc.RootElement.Deserialize<Document>(Json)??throw new InvalidDataException("map_scoped_source_policy_null");
  if(d.Version!=4||d.Profile!=Profile||d.MapId!=PilotMapId||d.Rules is null||d.Rules.Length!=RequiredRules||d.Rules.Any(r=>r is null)||d.Rules.Select(r=>r.PrototypeId).Distinct().Count()!=RequiredRules)throw new InvalidDataException("map_scoped_source_policy_scope");
  var sources=RetainedBindings().ToDictionary(x=>x.PrototypeId);
  if(trustedBindings.Count!=RequiredRules||trustedBindings.Any(x=>x is null||!sources.TryGetValue(x.PrototypeId,out var expected)||x!=expected)||trustedBindings.Select(x=>x.PrototypeId).Distinct().Count()!=RequiredRules)throw new InvalidDataException("map_scoped_retained_source_binding");
  var full=registry.ForMap(d.MapId).OrderBy(x=>x.EntityId).ToArray();
  if(full.Length!=RequiredActors||full.Any(x=>x.MapId!=d.MapId||x.RuntimeMapId!=1000000+d.MapId||x.SourceMapType!=1||x.Role!="Monster"||x.SourceTable!="creature_spawn"||!x.SourceJoinCombat||x.SourceUndead||x.Placeholder||!x.Respawn))throw new InvalidDataException("map_scoped_canonical_full_roster");
  var selected=new Dictionary<uint,NewMapScopedFieldPolicySelection>();
  foreach(var rule in d.Rules)
  {
   if(!sources.TryGetValue(rule.PrototypeId,out var source)||rule.SourceModelId!=source.ModelId||rule.PresentationKind!="NEW-Wulai-placeholder")throw new InvalidDataException("map_scoped_rule_source_presentation");
   // Current pilot has no static source class. Do not turn absent configuration into AI.
   var a=rule.Attack;
   if(source.Attack is null||rule.MotionKind!="NEW-Chase"||a is null||!double.IsFinite(rule.MovementSpeed)||rule.MovementSpeed is <0.1 or >5||!double.IsFinite(rule.LeashRange)||rule.LeashRange is <2 or >12||!double.IsFinite(a.ContactRange)||a.ContactRange is <0.1 or >1.5||a.WindupMilliseconds is <0 or >10000||a.RecoveryMilliseconds is <0 or >10000||a.CooldownMilliseconds is <500 or >10000||a.CooldownMilliseconds<a.WindupMilliseconds+a.RecoveryMilliseconds)throw new InvalidDataException("map_scoped_new_motion_rule");
   var rows=full.Where(x=>x.PrototypeId==rule.PrototypeId&&x.ModelId==rule.SourceModelId).ToArray();if(rows.Length!=Retained.Single(x=>x.Prototype==rule.PrototypeId).Count)throw new InvalidDataException("map_scoped_rule_source_count");
   foreach(var row in rows)
   {
    var actor=new NewMapScopedFieldActor(row.EntityId,row.PrototypeId,row.ModelId,row.X,row.Z,row.Respawn,rule.MotionKind,rule.PresentationKind,source.Attack);
    selected.Add(row.EntityId,new(row,rule,source,actor));
   }
  }
  if(selected.Count!=RequiredActors||!selected.Keys.ToHashSet().SetEquals(full.Select(x=>x.EntityId)))throw new InvalidDataException("map_scoped_rule_full_closure");
  return new(d,selected);
 }
 // Source selection alone is not permission. Restored Core snapshots need canonical value
 // comparison followed by owned slot binding; only opaque permits may execute a cue.
 internal NewMapScopedFieldPolicySelection? Select(MonsterRow actualRegistryIdentity)=>Enabled&&actualRegistryIdentity is not null&&Actors.TryGetValue(actualRegistryIdentity.EntityId,out var s)&&ReferenceEquals(s.Identity,actualRegistryIdentity)?s:null;
 private static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("map_scoped_policy_duplicate");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
}
