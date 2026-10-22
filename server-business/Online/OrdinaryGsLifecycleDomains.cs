using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
// Immutable deployment catalog: source540 is consumed, NEW 1/3 is a bounded
// test adaptation, not recovered original gameplay. Archives are checked too.
internal sealed class OrdinaryGsLifecycleDomains
{
 private readonly IReadOnlyDictionary<string,MobileNpcLifecycleDomainV1> domains;
 internal bool Enabled{get;}
 internal MobileNpcLifecycleDomainV1 Active{get;}
 private OrdinaryGsLifecycleDomains(bool enabled,MobileNpcLifecycleDomainV1 active,Dictionary<string,MobileNpcLifecycleDomainV1> domains)
 {Enabled=enabled;Active=active;this.domains=new System.Collections.ObjectModel.ReadOnlyDictionary<string,MobileNpcLifecycleDomainV1>(domains);}
 private static readonly Lazy<OrdinaryGsLifecycleDomains> current=new(()=>Load(AppContext.BaseDirectory));
 internal static OrdinaryGsLifecycleDomains Current=>current.Value;
 internal MobileNpcLifecycleDomainV1? For(MobileNpcHealthDomainV2 health)
 {if(!Enabled)return null;return Require(Active,health);}
 internal MobileNpcLifecycleDomainV1 Require(MobileNpcLifecycleDomainV1 v,MobileNpcHealthDomainV2? health=null)
 {
  MobileNpcLifecycleDomainContract.ValidateDescriptor(v);
  if(!domains.TryGetValue(v.DomainId,out var trusted)||trusted!=v)throw new InvalidDataException("ordinary_gs_lifecycle_archive_unknown");
  if(health is not null)MobileNpcLifecycleDomainContract.RequireHealth(v,OrdinaryGsHealthDomains.Current.Require(health));
  return trusted;
 }
 internal static OrdinaryGsLifecycleDomains Load(string root)
 {
  var source=CombatTestMapCatalog.ReadVerified(Path.Combine(root,"CombatTestMap/Resources/npcs.original.txt"),699994,CombatTestMapCatalog.SourceNpcSha256);
  return Parse(Jianxia2.BusinessScripts.BoundedFile.Read(Path.Combine(root,"Adventure/Resources/ordinary-gs-lifecycle-v1.json"),16384),GsNpcTemplateCatalog.Parse(source),OrdinaryGsHealthDomains.Load(root));
 }
 internal static OrdinaryGsLifecycleDomains Parse(byte[] bytes,GsNpcTemplateCatalog source,OrdinaryGsHealthDomains health)
 {
  // Original one-based column10, zero-based index9. Adjacent index10 is NpcResType.
  if(source.Headers[9]!="重生时间(游戏桢数)")throw new InvalidDataException("ordinary_gs_lifecycle_source_header");
  if(bytes.Length is 0 or >16384)throw new InvalidDataException("ordinary_gs_lifecycle_config_budget");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=5});
  static void Keys(JsonElement e,params string[] keys)
  {
   if(e.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("ordinary_gs_lifecycle_config_object");
   var names=e.EnumerateObject().Select(x=>x.Name).ToArray();
   if(names.Length!=keys.Length||names.Distinct(StringComparer.Ordinal).Count()!=names.Length||!names.ToHashSet(StringComparer.Ordinal).SetEquals(keys))throw new InvalidDataException("ordinary_gs_lifecycle_config_keys");
  }
  var root=doc.RootElement;Keys(root,"schema","sourceSha256","enabled","current","domains");
  if(root.GetProperty("schema").GetString()!=MobileNpcLifecycleDomainContract.Schema||root.GetProperty("sourceSha256").GetString()!=MobileNpcHealthDomainContract.GsSourceSha256||root.GetProperty("enabled").ValueKind is not(JsonValueKind.True or JsonValueKind.False))throw new InvalidDataException("ordinary_gs_lifecycle_config_source");
  var list=root.GetProperty("domains");if(list.ValueKind!=JsonValueKind.Array||list.GetArrayLength() is <1 or >16)throw new InvalidDataException("ordinary_gs_lifecycle_config_count");
  var aliases=new Dictionary<string,MobileNpcLifecycleDomainV1>(StringComparer.Ordinal);var result=new Dictionary<string,MobileNpcLifecycleDomainV1>(StringComparer.Ordinal);
  foreach(var e in list.EnumerateArray())
  {
   Keys(e,"alias","gsTemplateKey","healthMultiplier","newScaleNumerator","newScaleDenominator");
   string? alias=e.GetProperty("alias").GetString(),key=e.GetProperty("gsTemplateKey").GetString();
   if(string.IsNullOrWhiteSpace(key)||!e.GetProperty("healthMultiplier").TryGetInt32(out int multiplier)||multiplier is <1 or >3||!e.GetProperty("newScaleNumerator").TryGetInt32(out int numerator)||numerator!=1||!e.GetProperty("newScaleDenominator").TryGetInt32(out int denominator)||denominator is not(1 or 3))throw new InvalidDataException("ordinary_gs_lifecycle_config_binding");
   var row=source.RequireUniqueSpawnTemplate(key);
   static int Int(string text,string error){if(!int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out int n)||n<1||n.ToString(CultureInfo.InvariantCulture)!=text)throw new InvalidDataException(error);return n;}
   int hp=Int(row.Cells[4],"ordinary_gs_lifecycle_source_hp"),frames=Int(row.Cells[9],"ordinary_gs_lifecycle_source_frames");
   if(hp>333333||frames>108000)throw new InvalidDataException("ordinary_gs_lifecycle_source_bounds");
   var h=new MobileNpcHealthDomainV2("",MobileNpcHealthDomainContract.GsSourceSha256,row.RawRowSha256,key,1183,4058,hp,multiplier,checked(hp*multiplier));h=h with{DomainId=MobileNpcHealthDomainContract.Digest(h)};health.Require(h);
   var value=new MobileNpcLifecycleDomainV1("",alias!,h.DomainId,h.GsSourceSha256,h.GsRowSha256,frames,numerator,denominator,frames/denominator);value=value with{DomainId=MobileNpcLifecycleDomainContract.Digest(value)};MobileNpcLifecycleDomainContract.RequireHealth(value,h);
   if(!aliases.TryAdd(value.Alias,value)||!result.TryAdd(value.DomainId,value))throw new InvalidDataException("ordinary_gs_lifecycle_duplicate_domain");
  }
  string? selected=root.GetProperty("current").GetString();if(selected is null||!aliases.TryGetValue(selected,out var active))throw new InvalidDataException("ordinary_gs_lifecycle_current_unknown");
  return new(root.GetProperty("enabled").GetBoolean(),active,result);
 }
}
