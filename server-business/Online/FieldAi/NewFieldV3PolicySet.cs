using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

internal sealed record NewFieldV3SourceBinding(uint PrototypeId,uint ModelId,string Resource,NewFieldV3AttackReference? Attack,bool OriginalAnimationClosureAvailable);
internal sealed record NewFieldV3AttackRule(double ContactRange,int WindupMilliseconds,int RecoveryMilliseconds,int CooldownMilliseconds);
internal sealed record NewFieldV3PrototypeRule(uint PrototypeId,uint SourceModelId,string MotionKind,string PresentationKind,double MovementSpeed,double LeashRange,NewFieldV3AttackRule? Attack);
internal sealed record NewFieldV3PolicySelection(MonsterRow Identity,NewFieldV3PrototypeRule Rule,NewFieldV3SourceBinding Source,NewFieldV3Actor Presentation);
// Source classification is a retained, verified adapter, not caller/network permission.
// All 164 identities are selected. Static/no-cover rows are never given a fabricated spell.
internal sealed class NewFieldV3PolicySet
{
 internal const string Profile="NEW-map3-full-roster-field-policy-v3";internal const int MaximumBytes=65536,RequiredRules=8;
 internal bool Enabled{get;}internal uint MapId{get;}internal string Identity{get;}internal IReadOnlyDictionary<uint,NewFieldV3PolicySelection> Actors{get;}
 private sealed record Document(int Version,string Profile,bool Enabled,uint MapId,NewFieldV3PrototypeRule[] Rules);
 private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8};
 private static readonly (uint Prototype,uint Model,string Resource,string? Attack,int Count)[] Retained=[(1180,4099,"monster_10025","act_268",24),(1181,4100,"monster_10026","act_267",19),(1182,4052,"monster_10013",null,8),(1183,4058,"monster_10019","act_274",40),(1184,4050,"monster_10011","act_280",47),(1185,4060,"monster_10021","act_272",24),(1186,4061,"monster_10022","act_271",1),(1187,4101,"monster_10027","act_266",1)];
 // These values come from direct per-prototype WorldDB cover joins and resource manifest;
 // only 1183's original converted animation closure has actually been materialized/tested.
 internal static NewFieldV3SourceBinding[] RetainedBindings()=>Retained.Select(x=>new NewFieldV3SourceBinding(x.Prototype,x.Model,x.Resource,x.Attack is null?null:new(11971,11989,"act",x.Attack),x.Prototype==1183)).ToArray();
 private NewFieldV3PolicySet(Document d,Dictionary<uint,NewFieldV3PolicySelection> actors)
 {Enabled=d.Enabled;MapId=d.MapId;Actors=new ReadOnlyDictionary<uint,NewFieldV3PolicySelection>(actors);var semantic=new{Version=3,Profile,Mode=NewConfiguredFieldPresentationV3.Mode,MapId=d.MapId,Rules=d.Rules.OrderBy(x=>x.PrototypeId),Actors=actors.Values.OrderBy(x=>x.Identity.EntityId).Select(x=>new{x.Identity,x.Source,x.Presentation})};Identity=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(semantic,Json))).ToLowerInvariant();}
 internal static NewFieldV3PolicySet Parse(ReadOnlyMemory<byte> bytes,All31Registry registry,IReadOnlyCollection<NewFieldV3SourceBinding> trustedBindings)
 {
  ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(trustedBindings);if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("field_v3_policy_budget");if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);var d=doc.RootElement.Deserialize<Document>(Json)??throw new InvalidDataException("field_v3_policy_null");
  if(d.Version!=3||d.Profile!=Profile||d.MapId!=3||d.Rules is null||d.Rules.Length!=RequiredRules||d.Rules.Any(r=>r is null)||d.Rules.Select(r=>r.PrototypeId).Distinct().Count()!=RequiredRules)throw new InvalidDataException("field_v3_policy_scope");
  // Do not accept fake cover data or a caller relabeling the source wooden dummy as an attacker.
  var canonicalBindings=RetainedBindings().ToDictionary(x=>x.PrototypeId);if(trustedBindings.Count!=RequiredRules||trustedBindings.Any(x=>x is null||!canonicalBindings.TryGetValue(x.PrototypeId,out var actual)||x!=actual)||trustedBindings.Select(x=>x.PrototypeId).Distinct().Count()!=RequiredRules)throw new InvalidDataException("field_v3_retained_binding_mismatch");
  var full=registry.ForMap(3).OrderBy(x=>x.EntityId).ToArray();if(full.Length!=NewConfiguredFieldPresentationV3.RequiredActors||full.Any(x=>x.SourceMapType!=1||x.RuntimeMapId!=1000003||x.Role!="Monster"||x.SourceTable!="creature_spawn"||!x.SourceJoinCombat||x.SourceUndead||x.Placeholder))throw new InvalidDataException("field_v3_canonical_full_roster");var selected=new Dictionary<uint,NewFieldV3PolicySelection>();
  foreach(var rule in d.Rules)
  {
   if(!canonicalBindings.TryGetValue(rule.PrototypeId,out var source)||rule.SourceModelId!=source.ModelId||!NewConfiguredFieldPresentationV3.Presentation(rule.PresentationKind)||rule.PresentationKind=="SourceBoundOriginal"&&!source.OriginalAnimationClosureAvailable)throw new InvalidDataException("field_v3_rule_source");
   bool staticSource=source.Attack is null;
   if(staticSource){if(rule.MotionKind!="Static"||rule.Attack is not null||rule.MovementSpeed!=0||rule.LeashRange!=0)throw new InvalidDataException("field_v3_static_has_no_motion_or_attack");}
   else
   {var a=rule.Attack;if(rule.MotionKind!="NEW-Chase"||a is null||!double.IsFinite(rule.MovementSpeed)||rule.MovementSpeed is <0.1 or >5||!double.IsFinite(rule.LeashRange)||rule.LeashRange is <2 or >12||!double.IsFinite(a.ContactRange)||a.ContactRange is <0.1 or >1.5||a.WindupMilliseconds is <0 or >10000||a.RecoveryMilliseconds is <0 or >10000||a.CooldownMilliseconds is <500 or >10000||a.CooldownMilliseconds<a.WindupMilliseconds+a.RecoveryMilliseconds)throw new InvalidDataException("field_v3_dynamic_rule");}
   var rows=full.Where(x=>x.PrototypeId==rule.PrototypeId&&x.ModelId==rule.SourceModelId).ToArray();if(rows.Length!=Retained.Single(x=>x.Prototype==rule.PrototypeId).Count)throw new InvalidDataException("field_v3_rule_source_count");
   foreach(var row in rows){var actor=new NewFieldV3Actor(row.EntityId,row.PrototypeId,row.ModelId,row.X,row.Z,row.Respawn,rule.MotionKind,rule.PresentationKind,source.Attack);NewConfiguredFieldPresentationV3.Validate(actor);selected.Add(row.EntityId,new(row,rule,source,actor));}
  }
  if(selected.Count!=164||!selected.Keys.ToHashSet().SetEquals(full.Select(x=>x.EntityId))||selected.Values.Count(x=>x.Rule.MotionKind=="Static")!=8||selected.Values.Count(x=>x.Rule.Attack is not null)!=156)throw new InvalidDataException("field_v3_rule_full_closure");return new(d,selected);
 }
 // Selection only, not auth. Core restores need canonical value comparison followed by owned-slot
 // binding; a network DTO or cloned identity does not gain a permit from this selector.
 internal NewFieldV3PolicySelection? Select(MonsterRow actualRegistryIdentity)=>Enabled&&actualRegistryIdentity is not null&&Actors.TryGetValue(actualRegistryIdentity.EntityId,out var s)&&ReferenceEquals(s.Identity,actualRegistryIdentity)?s:null;
 private static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("field_v3_policy_duplicate");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
}
