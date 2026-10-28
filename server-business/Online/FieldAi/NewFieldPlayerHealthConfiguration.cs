using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Explicit temporary NEW balance. Current configured owner has no recovered source MaxHP formula.
internal sealed class NewFieldPlayerHealthConfiguration
{
 internal const int MaximumBytes=4096;
 internal bool Enabled{get;}
 internal bool IsMapOwned{get;}
 internal string Mode=>IsMapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode;
 private NewFieldPlayerHealthConfiguration(bool enabled,bool mapOwned){Enabled=enabled;IsMapOwned=mapOwned;}
 internal static NewFieldPlayerHealthConfiguration LoadFile(string path)
 {
  if(!Path.IsPathFullyQualified(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("player_health_regular_absolute_config");
  using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  if(f.Length is <1 or >MaximumBytes)throw new InvalidDataException("player_health_config_budget");
  var b=new byte[(int)f.Length];f.ReadExactly(b);if(f.ReadByte()!=-1)throw new InvalidDataException("player_health_config_changed");return Parse(b);
 }
 internal static NewFieldPlayerHealthConfiguration Parse(ReadOnlyMemory<byte> bytes)
 {
  if(bytes.Length is <1 or >MaximumBytes)throw new InvalidDataException("player_health_config_budget");
  if(bytes.Span.StartsWith(new byte[]{239,187,191}))bytes=bytes[3..];
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=4});var root=doc.RootElement;
  string[] keys=["version","profile","enabled","maximumHp","contactDamage","damageTiming","reconnect","revive"];
  if(root.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("player_health_config_object");var seen=new HashSet<string>(StringComparer.Ordinal);
  foreach(var p in root.EnumerateObject())if(!seen.Add(p.Name)||!keys.Contains(p.Name,StringComparer.Ordinal))throw new InvalidDataException("player_health_config_unknown_or_duplicate");
  bool mapOwned=root.TryGetProperty("profile",out var profile)&&profile.ValueKind==JsonValueKind.String&&profile.GetString()==NewConfiguredMapOwnedPlayerHealthProtocol.Mode;
  if(!seen.SetEquals(keys)||root.GetProperty("enabled").ValueKind is not (JsonValueKind.True or JsonValueKind.False)||root.GetProperty("version").GetInt32()!=(mapOwned?2:1)||root.GetProperty("profile").GetString()!=(mapOwned?NewConfiguredMapOwnedPlayerHealthProtocol.Mode:NewConfiguredPlayerHealthProtocol.Mode)||root.GetProperty("maximumHp").GetInt32()!=100||root.GetProperty("contactDamage").GetInt32()!=10||root.GetProperty("damageTiming").GetString()!="NEW-instant-current-contact-not-original-windup"||root.GetProperty("reconnect").GetString()!="NEW-full-health-no-XP-item-loss"||root.GetProperty("revive").GetString()!=(mapOwned?"NEW-explicit-current-death-owned-map-entry":"NEW-explicit-current-death-map3-entry"))throw new InvalidDataException("player_health_config_policy");
  return new(root.GetProperty("enabled").GetBoolean(),mapOwned);
 }
}
