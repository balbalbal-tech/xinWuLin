using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed record ConfiguredWeaponRegisteredSource(
 [property:JsonRequired]string SourceSha256,[property:JsonRequired]string DerivedFromSha256,
 [property:JsonRequired]string Provenance,[property:JsonRequired]string Path,
 [property:JsonRequired]bool GrantEnabled,[property:JsonRequired]ConfiguredWeaponTemplate[] Templates);
internal sealed record ConfiguredWeaponSourceRegistryDocument([property:JsonRequired]int Version,[property:JsonRequired]ConfiguredWeaponRegisteredSource[] Sources);
// Trusted deployment configuration, never client JSON. Parsed once per process;
// changing permission/data requires restart, not a recompile. History resolves even
// when a registered entry is disabled for future grants.
internal sealed class ConfiguredWeaponSourceRegistry
{
 internal const string ResourceRoot="CombatTestItems/Resources/configured-sources-v3";
 private static readonly Lazy<ConfiguredWeaponSourceRegistry> shipping=new(()=>Load(Path.Combine(AppContext.BaseDirectory,ResourceRoot)));
 internal static ConfiguredWeaponSourceRegistry Shipping=>shipping.Value;
 private readonly Dictionary<string,(ConfiguredWeaponCatalog Catalog,bool GrantEnabled)> entries=new(StringComparer.Ordinal);
 internal IReadOnlyList<string> EnabledSources=>Array.AsReadOnly(entries.Where(p=>p.Value.GrantEnabled).Select(p=>p.Key).Order(StringComparer.Ordinal).ToArray());
 internal ConfiguredWeaponSourceOfferV3 Offer{get;private set;}=ConfiguredWeaponSourceOffers.Create([]);
 private ConfiguredWeaponSourceRegistry(){}
 internal static bool Hash(string? s)=>s is{Length:64}&&s.All(c=>c is>='0' and<='9' or>='a' and<='f');
 private static void NoLinks(string path)
 {
  var file=new FileInfo(path);if(file.LinkTarget is not null)throw new InvalidDataException("configured_source_symlink");
  for(var d=file.Directory;d is not null;d=d.Parent)if(d.LinkTarget is not null)throw new InvalidDataException("configured_source_symlink");
 }
 private static void NoDuplicates(JsonElement e)
 {
  if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("configured_source_duplicate_field");NoDuplicates(p.Value);}}
  else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())NoDuplicates(v);
 }
 internal static ConfiguredWeaponSourceRegistry Load(string directory)
 {
  var result=new ConfiguredWeaponSourceRegistry();string root=Path.GetFullPath(directory),path=Path.Combine(root,"registry.json");
  NoLinks(path);if(!File.Exists(path))return result;
  if(new FileInfo(path).Length is<1 or>65536)throw new InvalidDataException("configured_source_registry_budget");
  var bytes=File.ReadAllBytes(path);if(bytes.Length>65536)throw new InvalidDataException("configured_source_registry_budget");
  using(var json=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=6}))NoDuplicates(json.RootElement);
  var options=new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
  var doc=JsonSerializer.Deserialize<ConfiguredWeaponSourceRegistryDocument>(bytes,options)??throw new InvalidDataException("configured_source_registry_null");
  if(doc.Version!=3||doc.Sources is not{Length:<=16}||doc.Sources.Any(e=>e is null)||doc.Sources.Select(e=>e.SourceSha256).Distinct(StringComparer.Ordinal).Count()!=doc.Sources.Length)throw new InvalidDataException("configured_source_registry_shape");
  foreach(var e in doc.Sources)
  {
   if(!Hash(e.SourceSha256)||e.SourceSha256==MobileWeaponSourceTemplates.SourceSha256||e.DerivedFromSha256!=MobileWeaponSourceTemplates.SourceSha256||e.Provenance!="NEW-full-GS-physical-cell9-derivative"||e.Path!="tables/"+e.SourceSha256+".txt"||e.Templates is not{Length:>0 and<=128})throw new InvalidDataException("configured_source_registry_identity");
   string table=Path.Combine(root,e.Path);NoLinks(table);var full=GsWeaponSourceCatalog.Load(table,e.SourceSha256);
   var catalog=ConfiguredWeaponCatalog.ParseRegistered(JsonSerializer.Serialize(new ConfiguredWeaponManifest(2,e.SourceSha256,e.Templates),options),full,e.SourceSha256);
   var changedLines=new HashSet<int>();
   foreach(var d in e.Templates)
   {
    var original=ConfiguredWeaponCatalog.Shipping.Require(d.Key);
    if(d!=(original with{RowSha256=d.RowSha256}))throw new InvalidDataException("configured_source_mapping_changed");
    var old=GsWeaponSourceCatalog.Shipping.Require(d.Genre,d.Detail,d.Particular);var row=full.Require(d.Genre,d.Detail,d.Particular);
    if(row.PhysicalLine!=old.PhysicalLine||row.Cells.Where((v,i)=>i!=9&&v!=old.Cells[i]).Any())throw new InvalidDataException("configured_source_column_domain");
    if(row.RawRowSha256!=old.RawRowSha256)changedLines.Add(row.PhysicalLine);
   }
   var oldRows=GsWeaponSourceCatalog.Shipping.Rows;
   if(changedLines.Count==0||full.Rows.Count!=oldRows.Count)throw new InvalidDataException("configured_source_full_table_domain");
   for(int i=0;i<oldRows.Count;i++)if(full.Rows[i].PhysicalLine!=oldRows[i].PhysicalLine||!changedLines.Contains(oldRows[i].PhysicalLine)&&full.Rows[i].RawRowSha256!=oldRows[i].RawRowSha256)throw new InvalidDataException("configured_source_unmapped_row_changed");
   result.entries.Add(e.SourceSha256,(catalog,e.GrantEnabled));
  }
  result.Offer=ConfiguredWeaponSourceOffers.Create(result.entries.SelectMany(e=>e.Value.Catalog.Keys.Select(key=>new ConfiguredWeaponSourceDescriptorV3(key,new(3,e.Key,e.Value.Catalog.Require(key).RowSha256),e.Value.Catalog.DefinitionHash(key)))));
  return result;
 }
 internal ConfiguredWeaponCatalog RequireSource(string sha)=>sha==MobileWeaponSourceTemplates.SourceSha256?ConfiguredWeaponCatalog.Shipping:entries.TryGetValue(sha,out var entry)?entry.Catalog:throw new InvalidDataException("configured_source_unknown");
 internal ConfiguredWeaponSourceBindingV3 GrantBinding(string sha,string key)
 {
  if(!entries.TryGetValue(sha,out var entry)||!entry.GrantEnabled)throw new InvalidOperationException("configured_source_grant_disabled_or_unknown");
  return new(3,sha,entry.Catalog.Require(key).RowSha256);
 }
 internal ConfiguredWeaponCatalog Resolve(ConfiguredWeaponSourceBindingV3? binding,string key)
 {
  if(binding is null)return ConfiguredWeaponCatalog.Shipping;
  if(binding.Version!=3||!Hash(binding.SourceSha256)||!Hash(binding.RowSha256)||!entries.TryGetValue(binding.SourceSha256,out var entry)||entry.Catalog.Require(key).RowSha256!=binding.RowSha256)throw new InvalidDataException("configured_source_binding_unregistered");
  return entry.Catalog;
 }
 internal void RequireGrant(ConfiguredWeaponSourceBindingV3? binding,string key)
 {if(binding is not null&&GrantBinding(binding.SourceSha256,key)!=binding)throw new InvalidOperationException("configured_source_grant_binding");}
 internal static ConfiguredWeaponCatalog Catalog(ConfiguredWeaponReceiptV2 receipt)=>Shipping.Resolve(receipt.SourceBinding,receipt.TemplateKey);
}
