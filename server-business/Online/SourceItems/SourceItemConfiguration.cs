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
 private readonly Lazy<SourceItemRestrictionConfiguration> restrictions;
 internal SourceItemRestrictionConfiguration Restrictions => restrictions.Value;
 private readonly Lazy<SourcePetSummonConfiguration> petSummon;
 internal SourcePetSummonConfiguration PetSummon => petSummon.Value;
 private SourceItemConfiguration(JsonElement document,Dictionary<string,JsonElement> origins,Dictionary<SourceItemKey,List<ConfiguredSourceItemDescriptor>> keys)
 {Document=document;restrictions=new(() => new SourceItemRestrictionConfiguration(this));petSummon=new(() => SourcePetSummonConfiguration.Load(this));this.origins=new ReadOnlyDictionary<string,JsonElement>(origins);this.keys=new ReadOnlyDictionary<SourceItemKey,IReadOnlyList<ConfiguredSourceItemDescriptor>>(keys.ToDictionary(p=>p.Key,p=>(IReadOnlyList<ConfiguredSourceItemDescriptor>)Array.AsReadOnly(p.Value.ToArray())));NumericDescriptorRows=keys.Values.Sum(x=>x.Count);}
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

// Typed configuration only. Particular is a table-local key, NOT a complete item tuple.
// No template resolution, stage selection, summoning, or capability admission is implied.
internal sealed record SourcePetSummonStage(int Ordinal, int? Level, int? Ability, string? Template);
internal sealed record SourcePetSummonOrigin(string Repository, string Commit, string SourcePath,
    int SourceBytes, string SourceSha256, string GitBlob, int PhysicalLine, string RawRowSha256);
internal sealed record SourcePetSummonDefinition(int Particular, string DefaultTemplate,
    IReadOnlyList<SourcePetSummonStage> Stages, SourcePetSummonOrigin Origin, JsonElement RawConfiguration)
{
    internal bool UnsupportedRuntime => true;
    internal string RuntimeStatus => "unsupported-pet-summon-runtime";
}

internal sealed class SourcePetSummonConfiguration
{
    internal const string SourcePath = "settings/item/pet_summon.txt";
    internal const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string SourceSha256 = "9242ba5fce1245b7b0dfe32a96328bcf43aed9e9251e0fee562497c5cc2bc5e8";
    internal const string SourceGitBlob = "0592b5900113290a74d67b4ebd1177e622e98c78";
    private static readonly string[] Headers = ["Particular", "defaultTemplate",
        "Level_1", "Ability_1", "Template_1", "Level_2", "Ability_2", "Template_2",
        "Level_3", "Ability_3", "Template_3", "Level_4", "Ability_4", "Template_4"];
    private readonly IReadOnlyDictionary<int, IReadOnlyList<SourcePetSummonDefinition>> particulars;
    internal IReadOnlyList<SourcePetSummonDefinition> Rows { get; }
    private SourcePetSummonConfiguration(List<SourcePetSummonDefinition> rows)
    {
        Rows = Array.AsReadOnly(rows.ToArray());
        particulars = new ReadOnlyDictionary<int, IReadOnlyList<SourcePetSummonDefinition>>(
            rows.GroupBy(row => row.Particular).ToDictionary(group => group.Key,
                group => (IReadOnlyList<SourcePetSummonDefinition>)Array.AsReadOnly(group.ToArray())));
    }
    // Duplicates remain observable; no first/last-row-wins lookup.
    internal IReadOnlyList<SourcePetSummonDefinition> FindAll(int particular) =>
        particulars.TryGetValue(particular, out var matches) ? matches : Array.Empty<SourcePetSummonDefinition>();
    internal SourcePetSummonDefinition RequireUnique(int particular)
    {
        var matches = FindAll(particular);
        return matches.Count == 1 ? matches[0] : throw new InvalidDataException(matches.Count == 0
            ? "pet_summon_particular_missing" : "pet_summon_particular_ambiguous");
    }
    internal static SourcePetSummonConfiguration Load(SourceItemConfiguration configuration)
    {
        var document = configuration.Document;
        if (document.GetProperty("repository").GetString() != "balbalbal-tech/gs" ||
            document.GetProperty("commit").GetString() != SourceCommit)
            throw new InvalidDataException("pet_summon_source_authority");
        var tables = document.GetProperty("tables").EnumerateArray()
            .Where(table => table.GetProperty("sourcePath").GetString() == SourcePath).ToArray();
        if (tables.Length != 1) throw new InvalidDataException("pet_summon_source_missing_or_ambiguous");
        var table = tables[0];
        if (table.GetProperty("status").GetString() != "raw-configuration-imported-no-capabilities" ||
            table.GetProperty("encoding").GetString() != "gb18030" ||
            table.GetProperty("sha256").GetString() != SourceSha256 ||
            table.GetProperty("gitBlob").GetString() != SourceGitBlob ||
            table.GetProperty("bytes").GetInt32() != 1198 ||
            !table.GetProperty("columns").EnumerateArray().Select(cell => cell.GetString()).SequenceEqual(Headers))
            throw new InvalidDataException("pet_summon_source_schema");
        var physicalRows = table.GetProperty("rows");
        if (physicalRows.GetArrayLength() != 30) throw new InvalidDataException("pet_summon_row_count");
        var rows = new List<SourcePetSummonDefinition>();
        int line = 0;
        foreach (var raw in physicalRows.EnumerateArray())
        {
            line++;
            string[] cells = raw.GetProperty("cells").EnumerateArray().Select(cell => cell.GetString()!).ToArray();
            if (cells.Length != Headers.Length || raw.GetProperty("physicalLine").GetInt32() != line ||
                raw.GetProperty("sourceKey").ValueKind != JsonValueKind.Null)
                throw new InvalidDataException("pet_summon_row_schema");
            if (line == 1)
            {
                if (!cells.SequenceEqual(Headers)) throw new InvalidDataException("pet_summon_header");
                continue;
            }
            int particular = RequiredNumber(cells[0]);
            if (string.IsNullOrEmpty(cells[1])) throw new InvalidDataException("pet_summon_default_template");
            var stages = new List<SourcePetSummonStage>();
            for (int ordinal = 1; ordinal <= 4; ordinal++)
            {
                int offset = 2 + (ordinal - 1) * 3;
                int? level = OptionalNumber(cells[offset]);
                int? ability = OptionalNumber(cells[offset + 1]);
                string? template = cells[offset + 2].Length == 0 ? null : cells[offset + 2];
                // Fully blank stages remain explicit and ordered. Blank Ability is not zero.
                stages.Add(new(ordinal, level, ability, template));
            }
            var origin = new SourcePetSummonOrigin("balbalbal-tech/gs", SourceCommit, SourcePath,
                1198, SourceSha256, SourceGitBlob, line, raw.GetProperty("rawRowSha256").GetString()!);
            rows.Add(new(particular, cells[1], Array.AsReadOnly(stages.ToArray()), origin, raw));
        }
        return new(rows);
    }
    private static int? OptionalNumber(string value) => value.Length == 0 ? null : RequiredNumber(value);
    private static int RequiredNumber(string value) =>
        int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number >= 0
            ? number : throw new InvalidDataException("pet_summon_numeric_cell");
}
