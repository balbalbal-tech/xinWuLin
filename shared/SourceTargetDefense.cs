using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.Shared;

// Derived original-row proof for the already bound display adapter, not a new
// GS/world.bin mapping or authority to execute an unimplemented defense handler.
public sealed record SourceDefenseColumn(int Column,string Header,string Value,int Attribute);
public sealed record SourceTargetDefenseDescriptor(string SourceRevision,string SourcePath,string SourceSha256,int SourceBytes,
 string TemplateKey,int PhysicalLine,string RowSha256,uint DisplayPrototypeId,uint DisplayModelId,IReadOnlyList<SourceDefenseColumn> Columns);
public static class SourceTargetDefense
{
 public const string ResourceName="Jianxia2.SourceTargetDefense.v2";
 public const string ConfigurationSha256="9705a3a9f963e4093f74e9b547c51a1761d144496e8fc5f9745ff2a22eb06da1";
 public const int Version=2;
 public const int PrimarySnapshotVersion=3;
 public const string PrimaryPolicyId="gs-type1-target-defense-v3:"+ConfigurationSha256;
 public static bool IsPrimarySource(int? source)=>source is 35 or 36 or 38 or 39 or 41 or 46;
 public const string PolicyId="gs-source-defense-v2:"+ConfigurationSha256;
 private static readonly Lazy<SourceTargetDefenseDescriptor> current=new(Read);
 public static SourceTargetDefenseDescriptor Descriptor=>current.Value;
 public static IReadOnlyList<SourceNpcDefenseInitialWrites.Write> InitialWrites=>Project(Descriptor.Columns.Select(c=>ParseInteger(c.Value)).ToArray());
 public static IReadOnlyList<SourceNpcDefenseInitialWrites.Write> Project(IReadOnlyList<int> values)
 {
  if(values.Count!=4)throw new InvalidDataException("source_defense_four_columns");
  return SourceNpcDefenseInitialWrites.Project(values[0],values[1],values[2],values[3]);
 }
 public static int ParseInteger(string value)
 {
  if(!int.TryParse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int v)||v.ToString(CultureInfo.InvariantCulture)!=value)
   throw new InvalidDataException("source_defense_integer");
  return v;
 }
 private static SourceTargetDefenseDescriptor Read()
 {
  using var stream=typeof(SourceTargetDefense).Assembly.GetManifestResourceStream(ResourceName)??throw new InvalidDataException("source_defense_resource_missing");
  if(stream.Length is <1 or >8192)throw new InvalidDataException("source_defense_budget");
  var bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw new InvalidDataException("source_defense_budget");
  return Parse(bytes);
 }
 public static SourceTargetDefenseDescriptor Parse(byte[] bytes)
 {
  ArgumentNullException.ThrowIfNull(bytes);
  if(bytes.Length is <1 or >8192)throw new InvalidDataException("source_defense_budget");
  if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=ConfigurationSha256)throw new InvalidDataException("source_defense_identity");
  using var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=4});var e=doc.RootElement;
  static void Keys(JsonElement x,params string[] keys){if(x.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("source_defense_object");var actual=x.EnumerateObject().Select(p=>p.Name).ToArray();if(actual.Length!=keys.Length||actual.Distinct(StringComparer.Ordinal).Count()!=actual.Length||!actual.ToHashSet(StringComparer.Ordinal).SetEquals(keys))throw new InvalidDataException("source_defense_keys");}
  Keys(e,"schema","sourceRevision","sourcePath","sourceSha256","sourceBytes","templateKey","physicalLine","rowSha256","displayPrototypeId","displayModelId","columns");
  if(e.GetProperty("schema").GetString()!="gs-source-defense-v2")throw new InvalidDataException("source_defense_schema");
  string S(string key)=>e.GetProperty(key).GetString()??throw new InvalidDataException("source_defense_string");
  var a=e.GetProperty("columns");if(a.ValueKind!=JsonValueKind.Array||a.GetArrayLength()!=4)throw new InvalidDataException("source_defense_four_columns");
  var columns=new List<SourceDefenseColumn>();int i=0;int[] attributes=[0x1b,0x9e,0x1a,0x9d];
  foreach(var c in a.EnumerateArray())
  {
   Keys(c,"column","header","value","attribute");var v=c.GetProperty("value").GetString()??throw new InvalidDataException("source_defense_integer");_=ParseInteger(v);
   if(c.GetProperty("column").GetInt32()!=19+i||c.GetProperty("attribute").GetInt32()!=attributes[i])throw new InvalidDataException("source_defense_order");
   columns.Add(new(19+i,c.GetProperty("header").GetString()??throw new InvalidDataException("source_defense_header"),v,attributes[i]));i++;
  }
  return new(S("sourceRevision"),S("sourcePath"),S("sourceSha256"),e.GetProperty("sourceBytes").GetInt32(),S("templateKey"),e.GetProperty("physicalLine").GetInt32(),S("rowSha256"),e.GetProperty("displayPrototypeId").GetUInt32(),e.GetProperty("displayModelId").GetUInt32(),columns.AsReadOnly());
 }
}
