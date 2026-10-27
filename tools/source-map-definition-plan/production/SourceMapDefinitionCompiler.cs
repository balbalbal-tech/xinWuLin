using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.SourceMapDefinitions;

/// <summary>
/// Bounded data planner. Three caller-supplied GS files are independently decoded and cross-checked
/// against one derived directory. That directory does not authenticate unseen region payloads,
/// assign client identity/projection, or establish any live-map or all-region completeness claim.
/// </summary>
public static class SourceMapDefinitionCompiler
{
    public const string SourceRevisionSha1 = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string DerivedCatalogSha256 = "9c5780cdadd60d61f1ae73d0e45e06e809a4cbe7f066dc7a131711295c6bec25";
    public const int MaximumIniBytes=2*1024*1024;
    public const int MaximumServerConfigBytes=65536;
    public const int MaximumCatalogBytes=16*1024*1024;
    // Complete published 693-model semantics, not a required artifact digest. It selects
    // the historical identity only; other schema-valid resources receive observed identities.
    private const string PublishedModelSemantics="2a4dc61a9575483d24360058c744b56bb72b4a1b0b63aa7bdc3a2f8a40121b1f";
    private static readonly SourceMapInputWitness[] pins = [
        new("maps/map_list.ini", SourceMapInputKind.OriginalGsBytes, 44072,
            "495d259e88e587948297674aaa9bb00052351a06458aafaf5d7b57cd07148afb", "b612c51096205c04cbd99cb9f3e9b87c0335b0cb"),
        new("servercfg.ini", SourceMapInputKind.OriginalGsBytes, 424,
            "8546c40e0c831407ad6cf0cb3d680c33ddce038189a0898d936160b12f34a40e", "a8507773f55d0ee9de33b3a6931e5787b150df3e"),
        new("maps/worldset_1.ini", SourceMapInputKind.OriginalGsBytes, 4216,
            "85273441da2d1a156de82d7869e1a054258ae4831d8163df25ba8c0c7850435d", "aa59b5ebd5c501ebdef643bef57364d8aabe4fed"),
        new("effective-map-catalog.json", SourceMapInputKind.DerivedOfflineCatalog, 1374099, DerivedCatalogSha256, null)
    ];
    // Historical locator/provenance metadata, retained for existing callers. Not an admission allowlist.
    public static IReadOnlyList<SourceMapInputWitness> RequiredInputs => Array.AsReadOnly(pins);
    public static SourceMapDefinitionPlan Compile(SourceMapDefinitionInputs inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var mapBytes = Snapshot(inputs.MapList, MaximumIniBytes,pins[0].LogicalName);
        var serverBytes = Snapshot(inputs.ServerConfig, MaximumServerConfigBytes,pins[1].LogicalName);
        var worldBytes = Snapshot(inputs.WorldSet, MaximumIniBytes,pins[2].LogicalName);
        var catalogBytes = Snapshot(inputs.EffectiveCatalog, MaximumCatalogBytes,pins[3].LogicalName);
        var observed=new[]{Witness(mapBytes,pins[0]),Witness(serverBytes,pins[1]),Witness(worldBytes,pins[2]),Witness(catalogBytes,pins[3])};
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var mapIni = ParseOriginalIni(mapBytes, encoding);
        var serverIni = ParseOriginalIni(serverBytes, encoding);
        var worldIni = ParseOriginalIni(worldBytes, encoding);
        int serverCount = RequiredPrefix(serverIni, "Server", "ServerCount");
        int serverIndex = RequiredPrefix(serverIni, "Server", "ServerIndex");
        // This supported routing format supplies one server/worldset; no multi-server routing is inferred.
        Require(serverCount == 1 && serverIndex == 1, "unsupported_server_profile");
        var sourceMaps = mapIni.Where(p => p.Key.Section == "List" && IsAsciiDigits(p.Key.Key))
            .ToDictionary(p => ParseMapId(p.Key.Key), p => p.Value);
        Require(sourceMaps.Count is > 0 and <= 10000, "map_count_budget");
        using var document = JsonDocument.Parse(JsonBytes(catalogBytes), new JsonDocumentOptions { MaxDepth = 32 });
        RequireUniqueJsonProperties(document.RootElement);
        Require(document.RootElement.ValueKind == JsonValueKind.Object, "catalog_root");
        var maps = document.RootElement.GetProperty("maps");
        Require(maps.ValueKind == JsonValueKind.Array && maps.GetArrayLength() == sourceMaps.Count, "catalog_map_count");
        var definitions = new List<SourceMapDefinition>(sourceMaps.Count);
        var seen = new HashSet<int>();
        foreach (var row in maps.EnumerateArray())
        {
            Require(row.ValueKind == JsonValueKind.Object, "catalog_map_shape");
            int id = Nonnegative(row, "mapId");
            Require(seen.Add(id) && sourceMaps.ContainsKey(id), "catalog_map_membership");
            var original = sourceMaps[id];
            string stem = String(row, "stem"); ValidateStem(stem);
            Require(stem == original.Value && Nonnegative(row, "mapListLine") == original.Line, "map_list_crosscheck");
            string worldKey = "World_" + id.ToString(CultureInfo.InvariantCulture);
            IniValue? world = worldIni.TryGetValue(("WorldList", worldKey), out var found) ? found : null;
            var selection = new SourceMapWorldsetSelection(serverCount, serverIndex, world);
            Require(String(row, "worldAssignment") == (world?.Value ?? ""), "world_assignment_crosscheck");
            Require(Nonnegative(row, "worldSetLine") == (world?.Line ?? 0), "world_line_crosscheck");
            Require(row.GetProperty("selectedByServer1").GetBoolean() == selection.SelectedCandidate, "world_selection_crosscheck");
            string prefix = "\\maps\\" + stem;
            var sources = row.GetProperty("sources"); Require(sources.ValueKind == JsonValueKind.Object, "source_bindings_shape");
            var wor = BindFile(sources, "wor", prefix + ".wor");
            var ini = BindFile(sources, "ini", prefix + ".ini");
            var dat = BindFile(sources, "dynamicSpawn", prefix + "Npc_S.dat");
            int? declared = OptionalNonnegative(row, "npcSortsDeclared");
            var rect = ParseRect(row); int? expected = OptionalNonnegative(row, "expectedRegionFiles");
            Require((rect is null) == (expected is null), "region_rect_expected_presence");
            Require(rect is null || rect.CandidatePathCount == expected, "region_rect_count");
            int present = Nonnegative(row, "regionFilesPresent"), missing = Nonnegative(row, "regionFilesMissing");
            int unresolved = Nonnegative(row, "regionFilesUnresolved");
            Require(expected is null || checked((long)present + missing) == expected, "region_observation_counts");
            Require(expected is null || unresolved <= expected, "region_unresolved_bound");
            var fixedRegions = new SourceMapFixedRegionBinding(prefix, rect, OptionalNonnegative(row, "rectLine"), expected,
                present, missing, unresolved, Nonnegative(row, "fixedRecordsDecoded"));
            var diagnosticRows = row.GetProperty("diagnostics");
            Require(diagnosticRows.ValueKind == JsonValueKind.Array && diagnosticRows.GetArrayLength() <= 10000, "diagnostics_budget");
            var diagnostics = diagnosticRows.EnumerateArray().Select(x => x.GetString() ?? throw Bad("diagnostic_null")).ToArray();
            definitions.Add(new(id, stem, original.Line, original.RawLine, selection, wor, ini, dat, declared,
                Nonnegative(row, "dynamicSortRecords"), Nonnegative(row, "dynamicCandidatePoints"), fixedRegions, diagnostics, DerivedCatalogSha256));
        }
        Require(seen.Count == sourceMaps.Count, "catalog_missing_map");
        bool compatible=ModelSemantics(definitions)==PublishedModelSemantics;
        if(!compatible)
            definitions=definitions.Select(m=>new SourceMapDefinition(m.SourceGsMapId,m.SourceStem,m.MapListSourceLine,m.MapListRawLine,
                m.WorldsetSelection,m.Wor,m.Ini,m.DynamicDat,m.DeclaredNpcSorts,m.CatalogDecodedDynamicSorts,
                m.CatalogDynamicCandidateAnchors,m.FixedRegions,m.CatalogDiagnostics,observed[3].Sha256)).ToList();
        // Unrecognized inputs retain the old observed-raw identity default. No silent migration.
        return new(definitions,observed,compatible?pins.Select(p=>p.Sha256):null);
    }
    private static byte[] Snapshot(ReadOnlyMemory<byte> input,int maximum,string name)
    {
        Require(input.Length is >0&&input.Length<=maximum,"input_budget:"+name);
        return input.ToArray();
    }
    private static SourceMapInputWitness Witness(byte[] bytes,SourceMapInputWitness metadata)
    {
        string? blob=null;
        if(metadata.OriginalGitBlob is not null){using var sha=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            sha.AppendData(Encoding.ASCII.GetBytes("blob "+bytes.Length.ToString(CultureInfo.InvariantCulture)+"\0"));sha.AppendData(bytes);
            blob=Convert.ToHexString(sha.GetHashAndReset()).ToLowerInvariant();}
        return new(metadata.LogicalName,metadata.Kind,bytes.Length,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),blob);
    }
    private static ReadOnlyMemory<byte> JsonBytes(byte[] bytes)=>bytes.AsSpan().StartsWith(new byte[]{239,187,191})?bytes.AsMemory(3):bytes;
    private static string ModelSemantics(IEnumerable<SourceMapDefinition> definitions)
    {
        using var output=new MemoryStream();
        using(var writer=new Utf8JsonWriter(output))WriteCanonical(writer,JsonSerializer.SerializeToElement(definitions.OrderBy(m=>m.SourceGsMapId)));
        return Convert.ToHexString(SHA256.HashData(output.GetBuffer().AsSpan(0,checked((int)output.Length)))).ToLowerInvariant();
    }
    private static void WriteCanonical(Utf8JsonWriter writer,JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object){writer.WriteStartObject();foreach(var p in value.EnumerateObject().OrderBy(p=>p.Name,StringComparer.Ordinal))
            {writer.WritePropertyName(p.Name);WriteCanonical(writer,p.Value);}writer.WriteEndObject();}
        else if(value.ValueKind==JsonValueKind.Array){writer.WriteStartArray();foreach(var item in value.EnumerateArray())WriteCanonical(writer,item);writer.WriteEndArray();}
        else value.WriteTo(writer);
    }
    internal static Dictionary<(string Section, string Key), IniValue> ParseOriginalIni(byte[] bytes, Encoding encoding)
    {
        // Exact original worldset has UTF-8 comments among GBK active lines. Inspect comment markers
        // as ASCII bytes before decoding; preserve physical line numbers. Never lossy decode.
        if(bytes.AsSpan().StartsWith(new byte[]{239,187,191}))bytes=bytes.AsSpan(3).ToArray();
        Require(!bytes.Contains((byte)0), "original_nul");
        var decoded = new StringBuilder(bytes.Length); int start = 0;
        for (int i = 0; i <= bytes.Length; i++)
        {
            if (i < bytes.Length && bytes[i] != (byte)'\n') continue;
            int length = i - start;
            if (length > 0 && bytes[start + length - 1] == (byte)'\r') length--;
            int first = start;
            while (first < start + length && bytes[first] is (byte)' ' or (byte)'\t') first++;
            bool comment = first < start + length && bytes[first] == (byte)';';
            if (!comment)
            {
                var lineBytes = bytes.AsSpan(start, length); string line = encoding.GetString(lineBytes);
                Require(encoding.GetBytes(line).AsSpan().SequenceEqual(lineBytes), "original_active_line_gbk_roundtrip"); decoded.Append(line);
            }
            if (i < bytes.Length) decoded.Append('\n'); start = i + 1;
        }
        return ParseIni(decoded.ToString());
    }
    internal readonly record struct IniValue(string Value, int Line, string RawLine, string RawValue);
    internal static Dictionary<(string Section, string Key), IniValue> ParseIni(string text)
    {
        Require(text.Length <= 2000000, "ini_size");
        var result = new Dictionary<(string Section, string Key), IniValue>(); string section = "";
        string[] lines = text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string raw = lines[i].EndsWith('\r') ? lines[i][..^1] : lines[i]; string trimmed = raw.Trim();
            if (trimmed.Length == 0 || trimmed.StartsWith(';')) continue;
            if (trimmed.StartsWith('['))
            { Require(trimmed.EndsWith(']') && trimmed.Length > 2, "ini_section"); section = trimmed[1..^1]; continue; }
            int equals = raw.IndexOf('='); Require(equals > 0 && section.Length > 0, "ini_entry");
            string key = raw[..equals].Trim(), value = raw[(equals + 1)..]; Require(key.Length > 0, "ini_empty_key");
            Require(result.TryAdd((section, key), new(value.Trim(), i + 1, raw, value)), "ini_duplicate_key");
        }
        return result;
    }
    internal static int? DecimalPrefix(string text)
    {
        int i = 0; while (i < text.Length && text[i] is ' ' or '\t' or '\r' or '\n' or '\v' or '\f') i++;
        bool negative = i < text.Length && text[i] == '-'; if (i < text.Length && text[i] is '+' or '-') i++;
        int start = i; long value = 0;
        while (i < text.Length && text[i] is >= '0' and <= '9')
        {
            value = checked(value * 10 + text[i] - '0'); i++;
            if (value > (negative ? 2147483648L : int.MaxValue)) throw Bad("decimal_prefix_overflow");
        }
        return i == start ? null : checked((int)(negative ? -value : value));
    }
    private static int RequiredPrefix(Dictionary<(string Section, string Key), IniValue> values, string section, string key)
    {
        Require(values.TryGetValue((section, key), out var found), "missing_server_value:" + key);
        return DecimalPrefix(found.Value) ?? throw Bad("invalid_server_value:" + key);
    }
    private static bool IsAsciiDigits(string value) => value.Length > 0 && value.All(c => c is >= '0' and <= '9');
    private static int ParseMapId(string value) => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int id)
        && id >= 0 ? id : throw Bad("map_id");
    internal static void ValidateStem(string stem)
    {
        Require(stem.Length is > 0 and <= 1024 && !stem.StartsWith('\\') && !stem.Contains('/') && !stem.Contains(':')
            && !stem.Any(char.IsControl), "invalid_map_stem");
        Require(stem.Split('\\').All(c => c.Length > 0 && c is not "." and not ".." && c == c.Trim()), "unsafe_map_stem_component");
    }
    private static SourceMapFileBinding BindFile(JsonElement sources, string role, string expectedPath)
    {
        if (!sources.TryGetProperty(role, out var value) || value.ValueKind == JsonValueKind.Null)
            return new(role, expectedPath, SourceMapFileObservation.NotLocatedByPinnedDerivedCatalog, null, null, null, null, null);
        Require(value.ValueKind == JsonValueKind.Object, "file_binding_shape");
        string path = String(value, "path"), origin = String(value, "origin"), normalized = path.Replace('/', '\\');
        if (!normalized.StartsWith('\\')) normalized = "\\" + normalized;
        Require(normalized == expectedPath, "file_binding_path"); Require(origin is "loose" or "data/maps_s.pak", "file_binding_origin");
        string sha = String(value, "sha256"); Require(IsLowerHex(sha, 64), "file_binding_sha");
        string blob = String(value, origin == "loose" ? "blob" : "gitBlob"); Require(IsLowerHex(blob, 40), "file_binding_blob");
        int count = Nonnegative(value, origin == "loose" ? "bytes" : "decodedSize");
        return new(role, expectedPath, SourceMapFileObservation.LocatedByPinnedDerivedCatalog, path, origin, sha, blob, count);
    }
    private static SourceMapRegionRect? ParseRect(JsonElement row)
    {
        if (!row.TryGetProperty("rect", out var value) || value.ValueKind == JsonValueKind.Null) return null;
        string[] cells = (value.GetString() ?? throw Bad("rect_null")).Split(','); Require(cells.Length == 4, "rect_shape");
        int[] numbers = cells.Select(x => int.TryParse(x, NumberStyles.Integer, CultureInfo.InvariantCulture, out int n)
            ? n : throw Bad("rect_integer")).ToArray(); return new(numbers[0], numbers[1], numbers[2], numbers[3]);
    }
    internal static void RequireUniqueJsonProperties(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in value.EnumerateObject())
            { Require(seen.Add(property.Name), "json_duplicate_property"); RequireUniqueJsonProperties(property.Value); }
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var child in value.EnumerateArray()) RequireUniqueJsonProperties(child);
    }
    private static string String(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw Bad("null:" + key);
    private static int Nonnegative(JsonElement row, string key)
    { int n = row.GetProperty(key).GetInt32(); Require(n >= 0, "negative:" + key); return n; }
    private static int? OptionalNonnegative(JsonElement row, string key) => row.TryGetProperty(key, out var value)
        && value.ValueKind != JsonValueKind.Null ? Nonnegative(row, key) : null;
    private static bool IsLowerHex(string text, int length) => text.Length == length && text.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static string Digest(params string[] values)
    {
        using var buffer = new MemoryStream();
        using (var writer = new BinaryWriter(buffer, new UTF8Encoding(false, true), leaveOpen: true))
            foreach (string value in values) writer.Write(value);
        return Convert.ToHexString(SHA256.HashData(buffer.GetBuffer().AsSpan(0, checked((int)buffer.Length)))).ToLowerInvariant();
    }
    private static void Require(bool condition, string code) { if (!condition) throw Bad(code); }
    private static SourceMapDefinitionException Bad(string code) => new("source_map_definition_" + code);
}
