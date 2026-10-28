using System.Collections.ObjectModel;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Explicit temporary NEW balance. Source skill association is not a recovered damage formula.
// Range/cooldown remain exclusively owned by the existing per-prototype source policy/controller.
internal sealed class NewFieldPlayerHealthConfiguration
{
 internal const int MaximumBytes=4096;
 internal sealed record PrototypeDamage(uint PrototypeId,uint SourceModelId,int Damage);
 readonly IReadOnlyDictionary<uint,PrototypeDamage> damageRules;
 internal bool Enabled{get;}
 internal bool IsMapOwned{get;}
 internal string Mode=>IsMapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode;
 private NewFieldPlayerHealthConfiguration(bool enabled,bool mapOwned,Dictionary<uint,PrototypeDamage> rules)
 {Enabled=enabled;IsMapOwned=mapOwned;damageRules=new ReadOnlyDictionary<uint,PrototypeDamage>(new Dictionary<uint,PrototypeDamage>(rules));}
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
  Keys(root,mapOwned?[..common.Where(k=>k!="contactDamage"),"prototypeDamageRules"]:common);
  // Map-owned damage has exactly one configuration source: the complete table.
  // The separate map3 policy retains its own currently fixed contactDamage field.
  if(root.GetProperty("enabled").ValueKind is not (JsonValueKind.True or JsonValueKind.False)||root.GetProperty("version").GetInt32()!=(mapOwned?2:1)||root.GetProperty("profile").GetString()!=(mapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode)||root.GetProperty("maximumHp").GetInt32()!=100||!mapOwned&&root.GetProperty("contactDamage").GetInt32()!=10||root.GetProperty("damageTiming").GetString()!="NEW-instant-current-contact-not-original-windup"||root.GetProperty("reconnect").GetString()!="NEW-full-health-no-XP-item-loss"||root.GetProperty("revive").GetString()!=(mapOwned?"NEW-explicit-current-death-owned-map-entry":"NEW-explicit-current-death-map3-entry"))throw new InvalidDataException("player_health_config_policy");
  var rules=new Dictionary<uint,PrototypeDamage>();
  if(mapOwned)
  {
   var expected=NewMapScopedFieldPolicyBundle.RetainedHealthMap93Bindings().ToDictionary(x=>x.PrototypeId,x=>x.ModelId);
   var rows=root.GetProperty("prototypeDamageRules");
   if(rows.ValueKind!=JsonValueKind.Array||rows.GetArrayLength()!=expected.Count)throw new InvalidDataException("player_health_damage_source_closure");
   foreach(var row in rows.EnumerateArray())
   {
    Keys(row,["prototypeId","sourceModelId","damage"]);
    uint prototype=row.GetProperty("prototypeId").GetUInt32(),model=row.GetProperty("sourceModelId").GetUInt32();int damage=row.GetProperty("damage").GetInt32();
    if(!expected.TryGetValue(prototype,out var sourceModel)||sourceModel!=model||damage is <1 or >100||!rules.TryAdd(prototype,new(prototype,model,damage)))throw new InvalidDataException("player_health_damage_source_rule");
   }
   if(!rules.Keys.ToHashSet().SetEquals(expected.Keys))throw new InvalidDataException("player_health_damage_source_closure");
  }
  return new(root.GetProperty("enabled").GetBoolean(),mapOwned,rules);
 }
}
