using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;
public sealed record ConfiguredWeaponSourceDescriptorV3(string TemplateKey,ConfiguredWeaponSourceBindingV3 Binding,string DefinitionSha256);
[JsonConverter(typeof(ConfiguredWeaponSourceOfferJsonConverter))]
public sealed record ConfiguredWeaponSourceOfferV3(int Version,string Sha256,IReadOnlyList<ConfiguredWeaponSourceDescriptorV3> Bindings);
// Current authenticated session's declared source set. This is interpretation
// support only, never account eligibility, a grant, or combat permission.
public static class ConfiguredWeaponSourceOffers
{
 private static string Key(ConfiguredWeaponSourceDescriptorV3 b)=>b.TemplateKey+"|"+b.Binding.SourceSha256;
 public static string Digest(IReadOnlyList<ConfiguredWeaponSourceDescriptorV3> values)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("NEW-source-offer-v3|"+ConfiguredWeaponCombatContract.Sha256+"\n"+string.Join("\n",values.Select(b=>Key(b)+"|"+b.Binding.RowSha256+"|"+b.DefinitionSha256))))).ToLowerInvariant();
 public static ConfiguredWeaponSourceOfferV3 Create(IEnumerable<ConfiguredWeaponSourceDescriptorV3> values)
 {var frozen=Array.AsReadOnly(values.OrderBy(Key,StringComparer.Ordinal).ToArray());return Validate(new(3,Digest(frozen),frozen));}
 public static ConfiguredWeaponSourceOfferV3 Validate(ConfiguredWeaponSourceOfferV3? offer)
 {
  if(offer is null||offer.Version!=3||offer.Bindings is not{Count:<=64}||offer.Bindings.Any(b=>b is null||b.Binding is null||b.TemplateKey is not{Length:>=1 and<=96}))throw new InvalidDataException("configured_source_offer_shape");
  string? prior=null;
  foreach(var b in offer.Bindings)
  {
   string key=Key(b);if(prior is not null&&StringComparer.Ordinal.Compare(prior,key)>=0||!ConfiguredWeaponDefinitions.Entries.Any(d=>d.Key==b.TemplateKey)||b.DefinitionSha256!=ConfiguredWeaponViewValidation.DefinitionHash(b.TemplateKey,b.Binding))throw new InvalidDataException("configured_source_offer_identity");prior=key;
  }
  if(offer.Sha256!=Digest(offer.Bindings))throw new InvalidDataException("configured_source_offer_sha");
  return offer with{Bindings=Array.AsReadOnly(offer.Bindings.ToArray())};
 }
 public static void ValidateView(ConfiguredWeaponSourceOfferV3? offer,ConfiguredWeaponViewV2 view)
 {
  if(view.Version!=3)return;
  if(offer is null)throw new InvalidDataException("configured_source_offer_missing");
  foreach(var item in view.Items)
   if(item.SourceBinding is{} b&&!offer.Bindings.Any(d=>d.TemplateKey==item.TemplateKey&&d.Binding==b&&d.DefinitionSha256==item.DefinitionSha256))throw new InvalidDataException("configured_view_outside_session_sources");
 }
}
public sealed class ConfiguredWeaponSourceOfferJsonConverter:JsonConverter<ConfiguredWeaponSourceOfferV3>
{
 private static string Text(JsonElement v)=>v.ValueKind==JsonValueKind.String?v.GetString()!:throw new JsonException("configured_source_offer_string");
 private static int Number(JsonElement v)=>v.ValueKind==JsonValueKind.Number&&v.TryGetInt32(out int n)?n:throw new JsonException("configured_source_offer_integer");
 private static bool Exact(JsonElement value,params string[] fields)
 {if(value.ValueKind!=JsonValueKind.Object)return false;var keys=new HashSet<string>(StringComparer.Ordinal);foreach(var p in value.EnumerateObject())if(!keys.Add(p.Name)||!fields.Contains(p.Name,StringComparer.Ordinal))return false;return keys.Count==fields.Length;}
 public override ConfiguredWeaponSourceOfferV3 Read(ref Utf8JsonReader reader,Type type,JsonSerializerOptions options)
 {
  long before=reader.BytesConsumed;using var document=JsonDocument.ParseValue(ref reader);var root=document.RootElement;
  if(reader.BytesConsumed-before+1>32768||!Exact(root,"version","sha256","bindings"))throw new JsonException("configured_source_offer_envelope");
  var list=root.GetProperty("bindings");if(list.ValueKind!=JsonValueKind.Array||list.GetArrayLength()>64)throw new JsonException("configured_source_offer_count");
  var items=new List<ConfiguredWeaponSourceDescriptorV3>();
  foreach(var item in list.EnumerateArray())
  {
   if(!Exact(item,"templateKey","binding","definitionSha256"))throw new JsonException("configured_source_offer_item");var b=item.GetProperty("binding");
   if(!Exact(b,"version","sourceSha256","rowSha256"))throw new JsonException("configured_source_offer_binding");
   items.Add(new(Text(item.GetProperty("templateKey")),new(Number(b.GetProperty("version")),Text(b.GetProperty("sourceSha256")),Text(b.GetProperty("rowSha256"))),Text(item.GetProperty("definitionSha256"))));
  }
  return new(Number(root.GetProperty("version")),Text(root.GetProperty("sha256")),Array.AsReadOnly(items.ToArray()));
 }
 public override void Write(Utf8JsonWriter writer,ConfiguredWeaponSourceOfferV3 value,JsonSerializerOptions options)
 {
  writer.WriteStartObject();writer.WriteNumber("version",value.Version);writer.WriteString("sha256",value.Sha256);writer.WriteStartArray("bindings");
  foreach(var b in value.Bindings){writer.WriteStartObject();writer.WriteString("templateKey",b.TemplateKey);writer.WriteStartObject("binding");writer.WriteNumber("version",b.Binding.Version);writer.WriteString("sourceSha256",b.Binding.SourceSha256);writer.WriteString("rowSha256",b.Binding.RowSha256);writer.WriteEndObject();writer.WriteString("definitionSha256",b.DefinitionSha256);writer.WriteEndObject();}
  writer.WriteEndArray();writer.WriteEndObject();
 }
}
