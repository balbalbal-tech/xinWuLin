using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.BusinessHost.SourceItems;
internal sealed record ConfiguredSourceItemDescriptor(SourceItemKey Key,string SourcePath,int PhysicalLine,string SourceSha256,string GitBlob,string RawRowSha256,JsonElement RawConfiguration);
// Complete source inventory/configuration view, not the grant/equipment policy catalog.
internal sealed class SourceItemConfiguration
{
 internal const string ResourceName="SourceItems.FullConfiguration";
 internal const string TrustedRawSha256="a4f4073cfd22aee0d745783259a505680ece0322a80fe8c52d5c3d2a92c7bed7";
 private static readonly Lazy<SourceItemConfiguration> current=new(LoadEmbedded);
 internal static SourceItemConfiguration Current=>current.Value;
 internal JsonElement Document{get;}
 private readonly IReadOnlyDictionary<string,JsonElement> origins;
 private readonly IReadOnlyDictionary<SourceItemKey,IReadOnlyList<ConfiguredSourceItemDescriptor>> keys;
 internal int NumericDescriptorRows{get;}
 private SourceItemConfiguration(JsonElement document,Dictionary<string,JsonElement> origins,Dictionary<SourceItemKey,List<ConfiguredSourceItemDescriptor>> keys)
 {Document=document;this.origins=new ReadOnlyDictionary<string,JsonElement>(origins);this.keys=new ReadOnlyDictionary<SourceItemKey,IReadOnlyList<ConfiguredSourceItemDescriptor>>(keys.ToDictionary(p=>p.Key,p=>(IReadOnlyList<ConfiguredSourceItemDescriptor>)Array.AsReadOnly(p.Value.ToArray())));NumericDescriptorRows=keys.Values.Sum(x=>x.Count);}
 internal IReadOnlyList<ConfiguredSourceItemDescriptor> FindAll(SourceItemKey key)=>keys.TryGetValue(key,out var rows)?rows:Array.Empty<ConfiguredSourceItemDescriptor>();
 internal ConfiguredSourceItemDescriptor RequireUnique(SourceItemKey key){var rows=FindAll(key);return rows.Count==1?rows[0]:throw new InvalidDataException(rows.Count==0?"item_configuration_key_missing":"item_configuration_key_ambiguous");}
 internal JsonElement RequireOrigin(string path,int physicalLine)=>origins.TryGetValue(path+"\n"+physicalLine.ToString(CultureInfo.InvariantCulture),out var row)?row:throw new InvalidDataException("item_configuration_origin_missing_or_unsupported");
 internal static SourceItemConfiguration LoadEmbedded()
 {
  var assembly=typeof(SourceItemConfiguration).Assembly;
  using var manifest=assembly.GetManifestResourceStream(ResourceName+".Manifest")??throw new InvalidDataException("item_configuration_manifest_missing");
  if(!manifest.CanSeek||manifest.Length is <1 or >65536)throw new InvalidDataException("item_configuration_manifest_budget");
  byte[] manifestBytes=new byte[(int)manifest.Length];manifest.ReadExactly(manifestBytes);
  if(Convert.ToHexString(SHA256.HashData(manifestBytes)).ToLowerInvariant()!="c15d2af720c5aad5af93bd374f32f0538cbe29e40801f0e15ae28fdbc218efed")throw new InvalidDataException("item_configuration_manifest_pin");
  using var parsed=JsonDocument.Parse(manifestBytes);var m=parsed.RootElement;
  int compressedSize=m.GetProperty("compressedBytes").GetInt32();
  if(m.GetProperty("schemaVersion").GetInt32()!=1||compressedSize is <18 or >8*1024*1024||m.GetProperty("expandedBytes").GetInt32() is <1 or >128*1024*1024||m.GetProperty("expandedSha256").GetString()!=TrustedRawSha256||m.GetProperty("parts").GetArrayLength() is <1 or >64)throw new InvalidDataException("item_configuration_manifest_schema");
  using var compressed=new MemoryStream(compressedSize);int index=0;
  foreach(var part in m.GetProperty("parts").EnumerateArray())
  {
   string name="part-"+index.ToString("D3",CultureInfo.InvariantCulture);int size=part.GetProperty("bytes").GetInt32();
   if(part.GetProperty("index").GetInt32()!=index++||part.GetProperty("name").GetString()!=name||size is <1 or >200*1024||compressed.Length+size>compressedSize)throw new InvalidDataException("item_configuration_part_schema");
   using var stream=assembly.GetManifestResourceStream(ResourceName+"."+name)??throw new InvalidDataException("item_configuration_part_missing");
   if(!stream.CanSeek||stream.Length!=size)throw new InvalidDataException("item_configuration_part_length");byte[] bytes=new byte[size];stream.ReadExactly(bytes);
   if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=part.GetProperty("sha256").GetString())throw new InvalidDataException("item_configuration_part_hash");compressed.Write(bytes);
  }
  if(compressed.Length!=compressedSize||Convert.ToHexString(SHA256.HashData(compressed.GetBuffer().AsSpan(0,compressedSize))).ToLowerInvariant()!=m.GetProperty("compressedSha256").GetString())throw new InvalidDataException("item_configuration_aggregate_hash");
  compressed.Position=0;using var gzip=new System.IO.Compression.GZipStream(compressed,System.IO.Compression.CompressionMode.Decompress);return Load(gzip,Convert.FromHexString(TrustedRawSha256));
 }
 internal static SourceItemConfiguration Load(Stream stream,ReadOnlySpan<byte> trustedSha)
 {
  if(trustedSha.Length!=32)throw new InvalidDataException("item_configuration_trusted_pin");
  using var memory=new MemoryStream();byte[] buffer=new byte[65536];int n;while((n=stream.Read(buffer))>0){if(memory.Length+n>128*1024*1024)throw new InvalidDataException("item_configuration_expanded_budget");memory.Write(buffer,0,n);}byte[] bytes=memory.ToArray();
  if(!CryptographicOperations.FixedTimeEquals(SHA256.HashData(bytes),trustedSha))throw new InvalidDataException("item_configuration_hash");
  using var parsed=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=24});var d=parsed.RootElement.Clone();
  if(d.GetProperty("schemaVersion").GetInt32()!=1||d.GetProperty("authority").GetString()!="full-item-source-configuration-not-capability"||d.GetProperty("runtimeAdmissionChanged").GetBoolean()||d.GetProperty("issuancePlanChanged").GetBoolean())throw new InvalidDataException("item_configuration_authority");
  var origins=new Dictionary<string,JsonElement>(StringComparer.Ordinal);var keys=new Dictionary<SourceItemKey,List<ConfiguredSourceItemDescriptor>>();var paths=new HashSet<string>(StringComparer.Ordinal);int imported=0,opaque=0,missing=0,rows=0;
  foreach(var table in d.GetProperty("tables").EnumerateArray())
  {
   string path=table.GetProperty("sourcePath").GetString()??"";if(!path.StartsWith("settings/item/",StringComparison.Ordinal)||path.Contains('\\')||path.Split('/').Any(p=>p is "" or "." or "..")||!paths.Add(path)||!Hex(table.GetProperty("gitBlob").GetString(),40))throw new InvalidDataException("item_configuration_table_identity");
   var list=table.GetProperty("rows");string state=table.GetProperty("status").GetString()??"";
   if(state=="unsupported-source-bytes-unavailable"){missing++;if(list.GetArrayLength()!=0||table.GetProperty("sha256").ValueKind!=JsonValueKind.Null)throw new InvalidDataException("item_configuration_missing_bytes");continue;}
   if(!Hex(table.GetProperty("sha256").GetString(),64))throw new InvalidDataException("item_configuration_source_hash");
   if(state=="unsupported-text-encoding-bytes-retained")
   {opaque++;byte[] retained=Convert.FromBase64String(table.GetProperty("opaqueBase64").GetString()!);if(retained.Length!=table.GetProperty("bytes").GetInt32()||Convert.ToHexString(SHA256.HashData(retained)).ToLowerInvariant()!=table.GetProperty("sha256").GetString()||list.GetArrayLength()!=0)throw new InvalidDataException("item_configuration_opaque_integrity");continue;}
   if(state!="raw-configuration-imported-no-capabilities")throw new InvalidDataException("item_configuration_status");imported++;
   var columns=table.GetProperty("columns").EnumerateArray().Select(x=>x.GetString()!).ToArray();var indices=new[]{Array.IndexOf(columns,"大类型"),Array.IndexOf(columns,"副类型"),Array.IndexOf(columns,"详细类别")};int line=0;
   foreach(var row in list.EnumerateArray())
   {
    rows++;if(row.GetProperty("physicalLine").GetInt32()!=++line||!Hex(row.GetProperty("rawRowSha256").GetString(),64)||!origins.TryAdd(path+"\n"+line.ToString(CultureInfo.InvariantCulture),row))throw new InvalidDataException("item_configuration_row_identity");
    var cells=row.GetProperty("cells").EnumerateArray().Select(x=>x.GetString()??throw new InvalidDataException("item_configuration_cell")).ToArray();SourceItemKey? expected=null;
    if(line>1&&cells.Length==columns.Length&&indices.All(i=>i>=0)&&Number(cells[indices[0]],out int genre)&&Number(cells[indices[1]],out int detail)&&Number(cells[indices[2]],out int particular))expected=new(genre,detail,particular);
    var k=row.GetProperty("sourceKey");if(k.ValueKind==JsonValueKind.Null){if(expected.HasValue)throw new InvalidDataException("item_configuration_lost_tuple");continue;}
    var actual=new SourceItemKey(k.GetProperty("genre").GetInt32(),k.GetProperty("detail").GetInt32(),k.GetProperty("particular").GetInt32());if(expected!=actual)throw new InvalidDataException("item_configuration_tuple_binding");
    if(!keys.TryGetValue(actual,out var matches))keys.Add(actual,matches=[]);matches.Add(new(actual,path,line,table.GetProperty("sha256").GetString()!,table.GetProperty("gitBlob").GetString()!,row.GetProperty("rawRowSha256").GetString()!,row));
    foreach(var link in row.GetProperty("presentation").EnumerateObject())if(link.Value.GetProperty("resolvedClientAsset").ValueKind!=JsonValueKind.Null)throw new InvalidDataException("item_configuration_unproved_asset_binding");
   }
  }
  var coverage=d.GetProperty("coverage");if(paths.Count!=coverage.GetProperty("inventoriedFiles").GetInt32()||imported!=coverage.GetProperty("decodedFiles").GetInt32()||opaque!=coverage.GetProperty("opaqueByteFiles").GetInt32()||missing!=coverage.GetProperty("unavailableFiles").GetInt32()||rows!=coverage.GetProperty("physicalRowsIncludingHeaders").GetInt32()||keys.Values.Sum(v=>v.Count)!=coverage.GetProperty("numericDescriptorRows").GetInt32())throw new InvalidDataException("item_configuration_coverage");
  return new(d,origins,keys);
 }
 private static bool Number(string s,out int n)=>int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out n)&&n>=0;
 private static bool Hex(string? s,int length)=>s?.Length==length&&s.All(char.IsAsciiHexDigit);
}
