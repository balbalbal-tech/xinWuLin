using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed record ConfiguredCombatAdmissionDocument(int Version,bool Enabled,string SaveDirectory,string[] AllowedAccounts,uint[] AllowedCharacters,string[] AllowedTemplates,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]string[]? AllowedSources=null);
internal sealed class ConfiguredWeaponCombatAdmission
{
 internal string Sha256{get;} internal IReadOnlySet<string> Accounts{get;} internal IReadOnlySet<uint> Characters{get;} internal IReadOnlySet<string> Templates{get;} internal IReadOnlySet<string> Sources{get;}
 private ConfiguredWeaponCombatAdmission(ConfiguredCombatAdmissionDocument doc)
 {Accounts=doc.AllowedAccounts.ToHashSet(StringComparer.Ordinal);Characters=doc.AllowedCharacters.ToHashSet();Templates=doc.AllowedTemplates.ToHashSet(StringComparer.Ordinal);Sources=(doc.AllowedSources??[MobileWeaponSourceTemplates.SourceSha256]).ToHashSet(StringComparer.Ordinal);Sha256=ConfiguredWeaponCatalog.Hash(ConfiguredWeaponCombatContract.Sha256+"|"+JsonSerializer.Serialize(doc));}
 internal static ConfiguredWeaponCombatAdmission? Prepare(string? path,string saveDirectory)
 {
  _=ConfiguredWeaponSourceRegistry.Shipping;
  if(path is null)return null;
  string save=RealDirectory(saveDirectory),file=Path.GetFullPath(path);
  if(!Path.GetFileName(save).StartsWith("configured-equipment-combat-",StringComparison.Ordinal)||Path.GetDirectoryName(file)!=save||new FileInfo(file).LinkTarget is not null)
   throw new InvalidDataException("configured_combat_isolated_directory");
  if(new FileInfo(file).Length is<1 or>65536)throw new InvalidDataException("configured_combat_admission_size");
  byte[] bytes=File.ReadAllBytes(file);if(bytes.Length>65536)throw new InvalidDataException("configured_combat_admission_size");
  using(var json=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=3}))
  {if(json.RootElement.ValueKind!=JsonValueKind.Object||json.RootElement.EnumerateObject().Select(p=>p.Name).Distinct(StringComparer.Ordinal).Count()!=json.RootElement.EnumerateObject().Count())throw new InvalidDataException("configured_combat_admission_duplicate");}
  var doc=JsonSerializer.Deserialize<ConfiguredCombatAdmissionDocument>(bytes,new JsonSerializerOptions{UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException("configured_combat_admission_null");
  if(doc.Version!=1||!doc.Enabled||RealDirectory(doc.SaveDirectory)!=save||doc.AllowedAccounts is not{Length:>0 and<=64}||doc.AllowedCharacters is not{Length:>0 and<=64}||doc.AllowedTemplates is not{Length:>0 and<=64}||
   doc.AllowedAccounts.Any(a=>string.IsNullOrWhiteSpace(a)||a.Length>128)||doc.AllowedCharacters.Any(id=>id==0)||doc.AllowedTemplates.Any(string.IsNullOrWhiteSpace)||
   doc.AllowedAccounts.Distinct(StringComparer.Ordinal).Count()!=doc.AllowedAccounts.Length||doc.AllowedCharacters.Distinct().Count()!=doc.AllowedCharacters.Length||doc.AllowedTemplates.Distinct(StringComparer.Ordinal).Count()!=doc.AllowedTemplates.Length)
   throw new InvalidDataException("configured_combat_admission_domain");
  foreach(string key in doc.AllowedTemplates)_=ConfiguredWeaponCatalog.Shipping.Require(key);
  if(doc.AllowedSources is{} sources&&(sources.Length is<1 or>17||sources.Any(s=>!ConfiguredWeaponSourceRegistry.Hash(s))||sources.Distinct(StringComparer.Ordinal).Count()!=sources.Length))throw new InvalidDataException("configured_combat_source_allowlist");
  foreach(string sha in doc.AllowedSources??[MobileWeaponSourceTemplates.SourceSha256])_=ConfiguredWeaponSourceRegistry.Shipping.RequireSource(sha);
  string worldPath=Path.Combine(save,"business-world.json");if(!File.Exists(worldPath)||new FileInfo(worldPath).LinkTarget is not null||new FileInfo(worldPath).Length>8*1024*1024)throw new InvalidDataException("configured_combat_existing_root_save_required");
  // Pure read before BusinessStore can migrate/checkpoint anything. Normal complete Store validation still follows.
  var state=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(worldPath),BusinessStore.Json)??throw new InvalidDataException("configured_combat_existing_world_null");
  var result=new ConfiguredWeaponCombatAdmission(doc);result.ValidateState(state);return result;
 }
 private static string RealDirectory(string value)
 {
  string full=Path.TrimEndingDirectorySeparator(Path.GetFullPath(value));var info=new DirectoryInfo(full);
  if(!info.Exists)throw new InvalidDataException("configured_combat_directory_missing");
  for(var current=info;current is not null;current=current.Parent)if(current.LinkTarget is not null)throw new InvalidDataException("configured_combat_symlink_forbidden");
  return full;
 }
 internal void ValidateState(OnlineState state)
 {
  if(!MobileBladeRootCombatPolicy.WorldEnabled(state)||!ConfiguredWeaponCombatContract.CompatibleCatalog(MobileBladeRootCombatPolicy.CatalogVersion(state)))throw new InvalidDataException("configured_combat_catalog");
  foreach(string account in Accounts)if(!state.Accounts.ContainsKey(account))throw new InvalidDataException("configured_combat_unknown_account");
  foreach(uint id in Characters)if(!state.Characters.TryGetValue(id,out var c)||!Accounts.Contains(c.Account)||!state.AdventurePlayers.ContainsKey(id))throw new InvalidDataException("configured_combat_character_owner");
 }
}
