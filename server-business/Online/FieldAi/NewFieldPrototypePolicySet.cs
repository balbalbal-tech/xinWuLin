using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Retained table+resource relationship supplied by a trusted source-catalog adapter, NOT network input.
internal sealed record NewFieldSourceBinding(uint PrototypeId,uint ModelId,string Resource,uint DisplaySpellId,uint SourceLevelRecordId,string SourceAnimation,string OriginalConvertedAttack,bool OriginalAnimationClosureAvailable);
internal sealed record NewFieldPrototypeRule(uint PrototypeId,uint SourceModelId,string PresentationKind,double ContactRange,int WindupMilliseconds,int RecoveryMilliseconds,int CooldownMilliseconds,double MovementSpeed,double LeashRange);
internal sealed record NewFieldPolicySelection(MonsterRow Identity,NewFieldPrototypeRule Rule,NewFieldSourceBinding Source,NewFieldV2Actor Presentation);
// Inactive candidate. An immutable source selector/config set, never a controller permit or HP writer.
internal sealed class NewFieldPrototypePolicySet
{
 internal const string Profile="NEW-configured-field-prototype-policy-v2";internal const int MaximumBytes=65536,MaximumRules=16;
 internal bool Enabled{get;}internal uint MapId{get;}internal string Identity{get;}internal IReadOnlyDictionary<uint,NewFieldPolicySelection> Actors{get;}
 private sealed record Document(int Version,string Profile,bool Enabled,uint MapId,NewFieldPrototypeRule[] Rules);
 private static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8};
 private NewFieldPrototypePolicySet(Document d,Dictionary<uint,NewFieldPolicySelection> selected)
 {Enabled=d.Enabled;MapId=d.MapId;Actors=new ReadOnlyDictionary<uint,NewFieldPolicySelection>(selected);var semantic=new{Version=2,Profile,MapId=d.MapId,Rules=d.Rules.OrderBy(x=>x.PrototypeId),Actors=selected.Values.OrderBy(x=>x.Identity.EntityId).Select(x=>new{x.Identity.EntityId,x.Identity.SpawnId,x.Identity.PrototypeId,x.Identity.ModelId,x.Identity.BinarySpawnRowSha256,x.Identity.CanonicalDecodedSpawnSha256,x.Identity.BinaryPrototypeRowSha256,x.Identity.CanonicalDecodedPrototypeSha256,x.Source,x.Presentation})};Identity=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(semantic,Json))).ToLowerInvariant();}
 internal static NewFieldPrototypePolicySet Parse(ReadOnlyMemory<byte> bytes,All31Registry registry,IReadOnlyCollection<NewFieldSourceBinding> trustedBindings)
 {
  ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(trustedBindings);if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("field_policy_budget");if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8});Unique(doc.RootElement);var d=doc.RootElement.Deserialize<Document>(Json)??throw new InvalidDataException("field_policy_null");
  if(d.Version!=2||d.Profile!=Profile||!All31Registry.AllowedMaps.Contains(d.MapId)||d.Rules is null||d.Rules.Length is <1 or >MaximumRules||d.Rules.Any(x=>x is null)||d.Rules.Select(x=>x.PrototypeId).Distinct().Count()!=d.Rules.Length)throw new InvalidDataException("field_policy_scope");
  if(trustedBindings.Any(x=>x is null||x.PrototypeId==0||x.ModelId==0||x.DisplaySpellId==0||x.SourceLevelRecordId==0||x.SourceAnimation!="act"||!Identifier(x.Resource)||!Identifier(x.OriginalConvertedAttack))||trustedBindings.Select(x=>(x.PrototypeId,x.ModelId)).Distinct().Count()!=trustedBindings.Count)throw new InvalidDataException("field_policy_trusted_source_shape");var bindings=trustedBindings.ToDictionary(x=>(x.PrototypeId,x.ModelId));var selected=new Dictionary<uint,NewFieldPolicySelection>();
  foreach(var r in d.Rules)
  {
   if(!bindings.TryGetValue((r.PrototypeId,r.SourceModelId),out var source)||!NewConfiguredFieldPresentationV2.Kind(r.PresentationKind)||r.PresentationKind=="SourceBoundOriginal"&&!source.OriginalAnimationClosureAvailable||!double.IsFinite(r.ContactRange)||r.ContactRange is <0.1 or >1.5||!double.IsFinite(r.MovementSpeed)||r.MovementSpeed is <0.1 or >5||!double.IsFinite(r.LeashRange)||r.LeashRange is <1 or >12||r.WindupMilliseconds is <0 or >10000||r.RecoveryMilliseconds is <0 or >10000||r.CooldownMilliseconds is <100 or >60000||r.CooldownMilliseconds<r.WindupMilliseconds+r.RecoveryMilliseconds)throw new InvalidDataException("field_policy_rule");
   var rows=registry.ForMap(d.MapId).Where(x=>x.PrototypeId==r.PrototypeId&&x.ModelId==r.SourceModelId&&x.SourceMapType==1&&x.RuntimeMapId==1_000_000UL+d.MapId&&x.Role=="Monster"&&x.SourceTable=="creature_spawn"&&x.SourceJoinCombat&&!x.SourceUndead&&!x.Placeholder).ToArray();if(rows.Length==0)throw new InvalidDataException("field_policy_empty_source_rule");
   foreach(var row in rows){var p=new NewFieldV2Actor(row.EntityId,row.PrototypeId,row.ModelId,source.DisplaySpellId,source.SourceLevelRecordId,source.SourceAnimation,r.PresentationKind);selected.Add(row.EntityId,new(row,r,source,p));}
  }
  if(selected.Count is <1 or >NewConfiguredFieldPresentationV2.MaximumActors)throw new InvalidDataException("field_policy_actor_budget");return new(d,selected);
 }
 // Exact registry-owned object only. This remains selection, not auth: controller must consume
 // its own current owner/epoch/life/pose permit and bind each rule's consumption-time cooldown.
 internal NewFieldPolicySelection? Select(MonsterRow actualCoreIdentity)=>Enabled&&actualCoreIdentity is not null&&Actors.TryGetValue(actualCoreIdentity.EntityId,out var s)&&ReferenceEquals(s.Identity,actualCoreIdentity)?s:null;
 private static bool Identifier(string? s)=>s is{Length:>0 and <=64}&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c=='_');
 private static void Unique(JsonElement e){if(e.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("field_policy_duplicate");Unique(p.Value);}}else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);}
}
