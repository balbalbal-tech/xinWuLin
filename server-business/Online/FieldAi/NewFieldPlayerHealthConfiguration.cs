using System.Collections.ObjectModel;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Explicit temporary NEW balance. Source skill association is not a recovered damage formula.
// Range/cooldown remain exclusively owned by the existing per-prototype source policy/controller.
internal sealed class NewFieldPlayerHealthConfiguration
{
 internal const int MaximumBytes=4096;
 internal const string InstantTiming="NEW-instant-current-contact-not-original-windup",WindupTiming="NEW-source-policy-windup-current-contact-impact";
 internal const string InterruptTiming="NEW-source-policy-windup-hit-interrupt-protect-next";
 internal bool HitInterruptEnabled{get;}
 internal bool WindupImpactEnabled{get;}
 internal string ContactTimingNotice=>HitInterruptEnabled?"NEW positive hit interrupts pending windup; next windup protected, not original GS timing":WindupImpactEnabled?"NEW source-policy windup start cue; delayed impact rechecks current owner/life/range, not original GS timing":"immediate current-contact damage, not an original formula or windup";
 internal sealed record PrototypeDamage(uint PrototypeId,uint SourceModelId,int Damage);
 readonly IReadOnlyDictionary<uint,PrototypeDamage> damageRules;
 NewMapScopedFieldPolicyBundle? ownedBundle;
 internal bool TransferEnabled=>IsMapOwned;
 internal void BindBundle(NewMapScopedFieldPolicyBundle bundle)
 {
  if(!Enabled||!IsMapOwned||!bundle.Enabled||ownedBundle is not null)throw new InvalidDataException("player_health_owned_bundle_bind_once");
  var expected=bundle.Maps.Values.SelectMany(m=>m.Actors.Values).Where(a=>a.Rule.Attack is not null).Select(a=>(a.Identity.PrototypeId,a.Identity.ModelId)).Distinct().ToArray();
  if(expected.Length!=damageRules.Count||expected.Any(x=>!damageRules.TryGetValue(x.PrototypeId,out var r)||r.SourceModelId!=x.ModelId))throw new InvalidDataException("player_health_damage_exact_bundle_closure");
  ownedBundle=bundle;
 }
 internal void RequireBundle(NewMapScopedFieldPolicyBundle bundle)
 {if(!ReferenceEquals(ownedBundle,bundle)||!Enabled||!bundle.Enabled)throw new InvalidOperationException("player_health_exact_owned_bundle_required");}
 internal void RequireMember(NewMapScopedFieldPolicySet member)
 {if(ownedBundle is null||!ReferenceEquals(ownedBundle.RequireMap(member.MapId),member)||!Enabled)throw new InvalidOperationException("player_health_exact_owned_member_required");}
 internal bool Enabled{get;}
 internal bool IsMapOwned{get;}
 internal string Mode=>IsMapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode;
 private NewFieldPlayerHealthConfiguration(bool enabled,bool mapOwned,Dictionary<uint,PrototypeDamage> rules,bool windupImpact,bool hitInterrupt=false)
 {Enabled=enabled;IsMapOwned=mapOwned;WindupImpactEnabled=windupImpact;HitInterruptEnabled=hitInterrupt;damageRules=new ReadOnlyDictionary<uint,PrototypeDamage>(new Dictionary<uint,PrototypeDamage>(rules));}
 // Numeric lookup only; execution authority still requires this controller's exact slot-owned permit.
 internal int MapOwnedDamage(uint prototypeId,uint sourceModelId)
 {
  if(!IsMapOwned||!damageRules.TryGetValue(prototypeId,out var r)||r.SourceModelId!=sourceModelId)
   throw new InvalidOperationException("player_health_source_damage_rule");
  return r.Damage;
 }
 internal static NewFieldPlayerHealthConfiguration LoadFile(string path)
 {
  if(!Path.IsPathFullyQualified(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("player_health_regular_absolute_config");
  using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  if(f.Length is <1 or >MaximumBytes)throw new InvalidDataException("player_health_config_budget");
  var b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("player_health_config_changed");return Parse(b);
 }
 static void Keys(JsonElement value,IReadOnlyCollection<string> keys)
 {
  if(value.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("player_health_config_object");
  var seen=new HashSet<string>(StringComparer.Ordinal);
  foreach(var p in value.EnumerateObject())if(!seen.Add(p.Name)||!keys.Contains(p.Name,StringComparer.Ordinal))throw new InvalidDataException("player_health_config_unknown_or_duplicate");
  if(!seen.SetEquals(keys))throw new InvalidDataException("player_health_config_missing");
 }
 internal static NewFieldPlayerHealthConfiguration Parse(ReadOnlyMemory<byte> bytes)
 {
  if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("player_health_config_budget");
  if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=5});var root=doc.RootElement;
  if(root.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("player_health_config_object");
  bool mapOwned=root.TryGetProperty("profile",out var profile)&&profile.ValueKind==JsonValueKind.String&&profile.GetString()==NewConfiguredMapOwnedPlayerHealthProtocol.Mode;
  string[] common=["version","profile","enabled","maximumHp","contactDamage","damageTiming","reconnect","revive"];
  Keys(root,mapOwned?[..common.Where(k=>k!="contactDamage"),"prototypeDamageRules","travel"]:common);
  // Map-owned damage has exactly one configuration source: the complete table.
  // The separate map3 policy retains its own currently fixed contactDamage field.
  if(root.GetProperty("enabled").ValueKind is not (JsonValueKind.True or JsonValueKind.False)||root.GetProperty("version").GetInt32()!=(mapOwned?2:1)||root.GetProperty("profile").GetString()!=(mapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode)||root.GetProperty("maximumHp").GetInt32()!=100||mapOwned&&root.GetProperty("travel").GetString()!="NEW-preserve-health-owned-map-transfer"||!mapOwned&&root.GetProperty("contactDamage").GetInt32()!=10||!(root.GetProperty("damageTiming").GetString()==InstantTiming||mapOwned&&(root.GetProperty("damageTiming").GetString()==WindupTiming||root.GetProperty("damageTiming").GetString()==InterruptTiming))||root.GetProperty("reconnect").GetString()!="NEW-full-health-no-XP-item-loss"||root.GetProperty("revive").GetString()!=(mapOwned?"NEW-explicit-current-death-owned-map-entry":"NEW-explicit-current-death-map3-entry"))throw new InvalidDataException("player_health_config_policy");
  var rules=new Dictionary<uint,PrototypeDamage>();
  if(mapOwned)
  {
   var expected=NewMapScopedFieldPolicyBundle.RetainedAttackBindings().ToDictionary(x=>x.PrototypeId,x=>x.ModelId);
   var rows=root.GetProperty("prototypeDamageRules");
   if(rows.ValueKind!=JsonValueKind.Array||rows.GetArrayLength() is <1||rows.GetArrayLength()>expected.Count)throw new InvalidDataException("player_health_damage_source_closure");
   foreach(var row in rows.EnumerateArray())
   {
    Keys(row,["prototypeId","sourceModelId","damage"]);
    uint prototype=row.GetProperty("prototypeId").GetUInt32(),model=row.GetProperty("sourceModelId").GetUInt32();int damage=row.GetProperty("damage").GetInt32();
    if(!expected.TryGetValue(prototype,out var sourceModel)||sourceModel!=model||damage is <1 or >100||!rules.TryAdd(prototype,new(prototype,model,damage)))throw new InvalidDataException("player_health_damage_source_rule");
   }
   // Exact selected-bundle closure is checked against the canonical registry-bound policy
   // before creating a directory/lease/token. Parsing alone grants no map or damage authority.
  }
  return new(root.GetProperty("enabled").GetBoolean(),mapOwned,rules,root.GetProperty("damageTiming").GetString() is WindupTiming or InterruptTiming,root.GetProperty("damageTiming").GetString()==InterruptTiming);
 }
}
