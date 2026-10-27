using Jianxia2.Shared.ConfiguredWorld;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.SourceSpawnCatalog;

namespace Jianxia2.BusinessHost;

public sealed record SourcePopulationCatalogReference(string ConfigurationPath, string ConfigurationSha256);

/// <summary>One configured GS map. Source records and blockers are not runtime object identities.</summary>
public sealed class SourcePopulationMap
{
    private readonly JsonElement data;
    public int SourceGsMapId => data.GetProperty("gsMapId").GetInt32();
    public string SourceStem => Source.GetProperty("stem").GetString()!;
    public bool SelectedByServer1 => Source.GetProperty("selectedByServer1").GetBoolean();
    public int ReportedFixedRecords => Source.GetProperty("fixedRecordsDecoded").GetInt32();
    public int MaterializedFixedRecords => data.GetProperty("fixedRecords").GetArrayLength();
    public string FixedRecordsInputStatus => data.GetProperty("fixedRecordsInputStatus").GetString()!;
    public bool ActivatesWorld => false;
    public SourcePopulationRuntimePolicy RuntimePolicy { get; }
    internal JsonElement Source => data.GetProperty("sourceEntry");
    public IReadOnlyList<string> ActivationBlockers { get; }
    public IReadOnlyList<JsonElement> DynamicDeclarations { get; }
    public IReadOnlyList<JsonElement> DynamicRecords { get; }
    public IReadOnlyList<JsonElement> FixedRecords { get; }
    internal SourcePopulationMap(JsonElement value)
    {
        data = value.Clone();
        if (SourceGsMapId <= 0 || Source.GetProperty("mapId").GetInt32() != SourceGsMapId ||
            string.IsNullOrWhiteSpace(SourceStem) || data.GetProperty("activatesWorld").GetBoolean()) throw Bad("map_identity");
        DynamicDeclarations = Array.AsReadOnly(data.GetProperty("dynamicDeclarations").EnumerateArray().ToArray());
        DynamicRecords = Array.AsReadOnly(data.GetProperty("dynamicRecords").EnumerateArray().ToArray());
        FixedRecords = Array.AsReadOnly(data.GetProperty("fixedRecords").EnumerateArray().ToArray());
        ActivationBlockers = Array.AsReadOnly(data.GetProperty("activationBlockers").EnumerateArray().Select(x => x.GetString() ?? throw Bad("blocker_null")).ToArray());
        data.TryGetProperty("importedFixedInput", out var imported);
        if (DynamicRecords.Count != Source.GetProperty("dynamicSortRecords").GetInt32() ||
            (imported.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null ?
                FixedRecords.Count > ReportedFixedRecords : imported.GetProperty("fixedRecords").GetInt32() != FixedRecords.Count) || ActivationBlockers.Count == 0) throw Bad("map_coverage");
        if (imported.ValueKind == JsonValueKind.Object &&
            (imported.GetProperty("gsMapId").GetInt32() != SourceGsMapId || imported.GetProperty("sourceStem").GetString() != SourceStem))
            throw Bad("imported_fixed_identity");
        var sorts = new HashSet<int>();
        foreach (var record in DynamicRecords)
            if (!sorts.Add(record.GetProperty("sort").GetInt32()) ||
                record.GetProperty("pointCount").GetInt32() != record.GetProperty("points").GetArrayLength()) throw Bad("dat_shape");
        var declarations = new HashSet<int>();
        foreach (var row in DynamicDeclarations)
            if (row.GetProperty("mapId").GetInt32() != SourceGsMapId || !declarations.Add(row.GetProperty("iniSort").GetInt32()))
                throw Bad("declaration_identity");
        RuntimePolicy = SourcePopulationRuntimePolicy.Read(data.GetProperty("runtimePolicy"), declarations);
    }
    internal void RequireBinding(SourceRuntimeMapBinding binding)
    {
        var row = data.GetProperty("runtimeBinding");
        if (row.ValueKind != JsonValueKind.Object || binding.SourceGsMapId != SourceGsMapId ||
            row.GetProperty("key").GetString() != binding.Key || row.GetProperty("mobileMapId").GetUInt32() != binding.MobileMapId ||
            row.GetProperty("resourceMapId").GetUInt32() != binding.ResourceMapId ||
            row.GetProperty("sourceDefinitionIdentitySha256").GetString() != binding.SourceDefinition.IdentitySha256 ||
            row.GetProperty("admission").GetString() != binding.Admission.ToString()) throw Bad("runtime_binding_mismatch");
    }
    /// <summary>The real startup reader must agree with every configured record, not only an aggregate count.</summary>
    internal void RequireOriginalCatalog(New_GsSpawnCatalog original)
    {
        if(original.ReadCompatibilityProfile is not null)throw Bad("reader_compatibility_requires_identity");
        if (original.MapId != SourceGsMapId || original.MapStem != SourceStem ||
            original.Sorts.Count != DynamicDeclarations.Count || original.DynamicRecords.Count != DynamicRecords.Count)
            throw Bad("original_catalog_identity");
        foreach (var source in Source.GetProperty("sources").EnumerateObject())
        {
            if (source.Value.ValueKind == JsonValueKind.Null) continue;
            string path = source.Value.GetProperty("path").GetString()!;
            var actual = original.Sources.SingleOrDefault(s => s.VirtualPath == path);
            if (actual is null || actual.ContentSha256 != source.Value.GetProperty("sha256").GetString()) throw Bad("original_source_bytes");
        }
        foreach (var configured in DynamicDeclarations)
        {
            int index = configured.GetProperty("iniSort").GetInt32();
            var row = original.Sorts.SingleOrDefault(s => s.IniIndex == index) ?? throw Bad("original_sort_missing");
            int? joined = configured.GetProperty("selectedDatSort").ValueKind == JsonValueKind.Null ? null : configured.GetProperty("selectedDatSort").GetInt32();
            if (row.Name != configured.GetProperty("name").GetString() || row.InitialCreationAttempts != configured.GetProperty("initialAttemptLimit").GetInt32() ||
                row.NativeJoinedDatIndex != joined || !row.MatchingDatIndices.SequenceEqual(configured.GetProperty("matchingDatSorts").EnumerateArray().Select(x => x.GetInt32())))
                throw Bad("original_sort_mismatch");
        }
        foreach (var configured in DynamicRecords)
        {
            var row = original.DynamicRecords.SingleOrDefault(r => r.Index == configured.GetProperty("sort").GetInt32()) ?? throw Bad("original_dat_missing");
            if (row.FileOffset != configured.GetProperty("offset").GetInt32() || row.RecordSha256 != configured.GetProperty("recordSha256").GetString() ||
                row.Template.RawKey != configured.GetProperty("templateKey").GetString() || row.DisplayName != configured.GetProperty("name").GetString() ||
                row.Script != configured.GetProperty("script").GetString() || row.CandidateAnchors.Count != configured.GetProperty("points").GetArrayLength())
                throw Bad("original_dat_mismatch");
            int i = 0;
            foreach (var point in configured.GetProperty("points").EnumerateArray())
            {
                var actual = row.CandidateAnchors[i++];
                if (actual.Index != point.GetProperty("index").GetInt32() || actual.FileOffset != point.GetProperty("offset").GetInt32() ||
                    actual.X != point.GetProperty("x").GetInt32() || actual.Y != point.GetProperty("y").GetInt32()) throw Bad("original_anchor_mismatch");
            }
        }
        foreach (var configured in FixedRecords)
        {
            var pin = configured.GetProperty("regionSource"); var record = configured.GetProperty("record");
            var region = original.Regions.SingleOrDefault(r => r.VirtualPath == pin.GetProperty("path").GetString()) ?? throw Bad("original_region_missing");
            if (region.Source?.ContentSha256 != pin.GetProperty("sha256").GetString()) throw Bad("original_region_bytes");
            var actual = region.FixedNpcs.SingleOrDefault(r => r.Index == record.GetProperty("index").GetInt32()) ?? throw Bad("original_fixed_missing");
            if (actual.FileOffset != record.GetProperty("offset").GetInt32() || actual.RecordSha256 != record.GetProperty("recordSha256").GetString() ||
                actual.Template.RawKey != record.GetProperty("templateKey").GetString() || actual.DisplayName != record.GetProperty("name").GetString() ||
                actual.X != record.GetProperty("x").GetInt32() || actual.Y != record.GetProperty("y").GetInt32() || actual.Script != record.GetProperty("script").GetString())
                throw Bad("original_fixed_mismatch");
        }
    }
    private static InvalidDataException Bad(string code) => SourcePopulationCatalog.Bad(code);
}

/// <summary>Bounded configuration ingress used by SourceWorldStartup. Does not allocate a UID, execute Lua or bypass map admission.</summary>
public sealed class SourcePopulationCatalog
{
    public const int MaximumManifestBytes = 256 * 1024;
    public const int MaximumDecodedBytes = 64 * 1024 * 1024;
    private readonly IReadOnlyDictionary<int, SourcePopulationMap> maps;
    public string ConfigurationSha256 { get; }
    public string RuntimeBindingConfigurationSha256 { get; }
    public IReadOnlyCollection<int> SourceMapIds => Array.AsReadOnly(maps.Keys.Order().ToArray());
    public JsonElement Coverage { get; }
    public JsonElement TemplateCatalog { get; }
    private SourcePopulationCatalog(string hash, JsonElement root)
    {
        if (root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("sourceRevisionSha1").GetString() != New_GsSpawnCatalogReader.EvidenceRevision ||
            root.GetProperty("policyId").GetString() != "NEW-all-map-source-population-config-v1") throw Bad("version");
        var rows = root.GetProperty("maps");
        if (rows.GetArrayLength() is < 1 or > 10000) throw Bad("map_budget");
        var index = new Dictionary<int, SourcePopulationMap>();
        foreach (var row in rows.EnumerateArray())
        {
            var map = new SourcePopulationMap(row);
            if (!index.TryAdd(map.SourceGsMapId, map)) throw Bad("duplicate_map");
        }
        maps = new ReadOnlyDictionary<int, SourcePopulationMap>(index); ConfigurationSha256 = hash;
        RuntimeBindingConfigurationSha256 = root.GetProperty("runtimeBindingConfigurationSha256").GetString() ?? throw Bad("binding_digest");
        Coverage = root.GetProperty("coverage").Clone(); TemplateCatalog = root.GetProperty("sourceTemplateCatalog").Clone();
        if (Coverage.GetProperty("mapsConfigured").GetInt32() != maps.Count || Coverage.GetProperty("runtimeMapsActivatedByCompiler").GetInt32() != 0 ||
            Coverage.GetProperty("fixedRecordsMaterialized").GetInt32() != maps.Values.Sum(m => m.MaterializedFixedRecords) ||
            Coverage.GetProperty("dynamicDeclarations").GetInt32() != maps.Values.Sum(m => m.DynamicDeclarations.Count) ||
            Coverage.GetProperty("dynamicRecords").GetInt32() != maps.Values.Sum(m => m.DynamicRecords.Count)) throw Bad("coverage");
    }
    public SourcePopulationMap RequireMap(int sourceGsMapId) => maps.GetValueOrDefault(sourceGsMapId) ?? throw Bad("map_not_configured:" + sourceGsMapId);
    public static SourcePopulationCatalog Load(SourcePopulationCatalogReference? reference)
    {
        if (reference is null) throw Bad("launch_reference_required");
        if (!Path.IsPathFullyQualified(reference.ConfigurationPath)) throw Bad("absolute_path_required");
        byte[] manifestBytes = SourceWorldStartup.ReadBounded(reference.ConfigurationPath, MaximumManifestBytes);
        // The reference hash is historical metadata. Identity is derived from all loaded content below.
        try
        {
            using var manifest = JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(manifestBytes), new JsonDocumentOptions { MaxDepth = 32 });
            RequireUnique(manifest.RootElement); var root = manifest.RootElement;
            int manifestVersion = root.GetProperty("schemaVersion").GetInt32();
            bool v2 = manifestVersion == 2 && root.GetProperty("format").GetString() == "NEW-source-population-text-shards-v2";
            if (!v2 && (manifestVersion != 1 || root.GetProperty("format").GetString() != "NEW-source-population-text-shards-v1"))
                throw Bad("manifest_version");
            string directory = Path.GetDirectoryName(Path.GetFullPath(reference.ConfigurationPath))!;
            var seen = new HashSet<string>(StringComparer.Ordinal); long total = 0;
            bool legacyMetadataMatches=true;
            var observed=new List<(string Path,int Bytes,string Sha256)>();
            void Observe(JsonElement metadata,string name,byte[] bytes)
            {
                string actual=RawHash(bytes);observed.Add((name,bytes.Length,actual));
                // Compatibility choice only, never a resource admission gate. Previously valid
                // unknown profiles keep their old manifest raw ID. New mismatching resources
                // are still accepted and get an identity covering their actual raw content.
                if(!metadata.TryGetProperty("bytes",out var length)||length.ValueKind!=JsonValueKind.Number||!length.TryGetInt32(out int count)||count!=bytes.Length||
                    !metadata.TryGetProperty("sha256",out var hash)||hash.ValueKind!=JsonValueKind.String||hash.GetString()!=actual)
                    legacyMetadataMatches=false;
            }

            JsonElement[] ReadShards(string group, string prefix)
            {
                var references = root.GetProperty(group);
                if (references.GetArrayLength() > 1024 || references.GetArrayLength() == 0 && !(v2 && group == "mapShards")) throw Bad("shard_count_budget");
                var result = new List<JsonElement>();
                foreach (var row in references.EnumerateArray())
                {
                    string name = row.GetProperty("path").GetString() ?? throw Bad("shard_path");
                    if (!System.Text.RegularExpressions.Regex.IsMatch(name, "\\A" + prefix + "-[0-9]{3}\\.json\\z") || !seen.Add(name)) throw Bad("shard_path");
                    string path = Path.Combine(directory, name);
                    if (new FileInfo(path).LinkTarget is not null) throw Bad("shard_symlink");
                    byte[] bytes = SourceWorldStartup.ReadBounded(path, 128 * 1024);
                    total += bytes.Length; if (total > MaximumDecodedBytes) throw Bad("decoded_budget");
                    Observe(row,name,bytes);
                    using var doc = JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(bytes), new JsonDocumentOptions { MaxDepth = 32 });
                    RequireUnique(doc.RootElement);
                    if (doc.RootElement.GetArrayLength() != row.GetProperty("records").GetInt32()) throw Bad("shard_records");
                    result.AddRange(doc.RootElement.EnumerateArray().Select(value => value.Clone()));
                }
                return result.ToArray();
            }
            var mapRows = ReadShards("mapShards", "maps").ToList(); var templateRows = ReadShards("templateShards", "templates");
            if (v2)
            {
                JsonElement ReadFragment(JsonElement reference, string pattern)
                {
                    string name = reference.GetProperty("path").GetString() ?? throw Bad("fragment_path");
                    if (!System.Text.RegularExpressions.Regex.IsMatch(name, pattern) || !seen.Add(name)) throw Bad("fragment_path");
                    string path = Path.Combine(directory, name);
                    if (new FileInfo(path).LinkTarget is not null) throw Bad("fragment_symlink");
                    byte[] bytes = SourceWorldStartup.ReadBounded(path, 128 * 1024);
                    total += bytes.Length; if (total > MaximumDecodedBytes) throw Bad("decoded_budget");
                    Observe(reference,name,bytes);
                    using var doc = JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(bytes), new JsonDocumentOptions { MaxDepth = 32 });
                    RequireUnique(doc.RootElement); return doc.RootElement.Clone();
                }
                var largeMaps = root.GetProperty("largeMaps");
                if (mapRows.Count + largeMaps.GetArrayLength() > 10000) throw Bad("map_budget");
                var ids = new HashSet<int>();
                foreach (var row in mapRows) if (!ids.Add(row.GetProperty("gsMapId").GetInt32())) throw Bad("duplicate_map");
                foreach (var entry in largeMaps.EnumerateArray())
                {
                    int mid = entry.GetProperty("gsMapId").GetInt32(), count = entry.GetProperty("fixedRecordCount").GetInt32();
                    var parts = entry.GetProperty("parts");
                    if (mid <= 0 || !ids.Add(mid) || count < 1 || count > MaximumDecodedBytes || parts.GetArrayLength() is < 1 or > 1024) throw Bad("large_map_identity");
                    string mapId = mid.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    var headerReference = entry.GetProperty("header");
                    var header = ReadFragment(headerReference, @"\Amap-" + mapId + @"-header\.json\z");
                    if (header.GetProperty("gsMapId").GetInt32() != mid || header.TryGetProperty("fixedRecords", out _)) throw Bad("large_map_header");
                    var records = new List<JsonElement>(); int index = 0;
                    foreach (var partReference in parts.EnumerateArray())
                    {
                        var part = ReadFragment(partReference, @"\Amap-" + mapId + "-fixed-" + index.ToString("D4", System.Globalization.CultureInfo.InvariantCulture) + @"\.json\z");
                        var values = part.GetProperty("records");
                        if (part.GetProperty("gsMapId").GetInt32() != mid || part.GetProperty("partIndex").GetInt32() != index ||
                            part.GetProperty("partCount").GetInt32() != parts.GetArrayLength() || part.GetProperty("recordOffset").GetInt32() != records.Count ||
                            part.GetProperty("totalRecords").GetInt32() != count || values.GetArrayLength() == 0 || values.GetArrayLength() > count - records.Count)
                            throw Bad("large_map_sequence");
                        records.AddRange(values.EnumerateArray().Select(x => x.Clone())); index++;
                    }
                    if (records.Count != count) throw Bad("large_map_record_count");
                    if(legacyMetadataMatches)
                    {
                        var legacy=new System.Text.StringBuilder("NEW-population-map-fragments-v2\n").Append(mapId).Append('\n')
                            .Append(headerReference.GetProperty("sha256").GetString()).Append('\n').Append(count.ToString(System.Globalization.CultureInfo.InvariantCulture)).Append('\n');
                        foreach(var part in parts.EnumerateArray())legacy.Append(part.GetProperty("sha256").GetString()).Append('\n');
                        if(!entry.TryGetProperty("mapSha256",out var expected)||expected.ValueKind!=JsonValueKind.String||
                            expected.GetString()!=RawHash(System.Text.Encoding.ASCII.GetBytes(legacy.ToString())))legacyMetadataMatches=false;
                    }

                    using var mapOutput = new BoundedPopulationStream();
                    using (var writer = new Utf8JsonWriter(mapOutput))
                    {
                        writer.WriteStartObject(); foreach (var property in header.EnumerateObject()) property.WriteTo(writer);
                        writer.WritePropertyName("fixedRecords"); writer.WriteStartArray(); foreach (var record in records) record.WriteTo(writer);
                        writer.WriteEndArray(); writer.WriteEndObject();
                    }
                    using var mapDocument = JsonDocument.Parse(mapOutput.ToArray(), new JsonDocumentOptions { MaxDepth = 32 });
                    mapRows.Add(mapDocument.RootElement.Clone());
                }
                mapRows.Sort((a,b) => a.GetProperty("gsMapId").GetInt32().CompareTo(b.GetProperty("gsMapId").GetInt32()));
            }
            using var output = new BoundedPopulationStream();
            using (var writer = new Utf8JsonWriter(output))
            {
                writer.WriteStartObject();
                foreach (var property in root.GetProperty("metadata").EnumerateObject())
                { if (property.Name is "maps" or "sourceTemplateCatalog") throw Bad("reserved_metadata_key"); property.WriteTo(writer); }
                writer.WritePropertyName("maps"); writer.WriteStartArray(); foreach (var row in mapRows) row.WriteTo(writer); writer.WriteEndArray();
                writer.WritePropertyName("sourceTemplateCatalog"); writer.WriteStartObject();
                foreach (var property in root.GetProperty("templateMetadata").EnumerateObject())
                { if (property.Name == "templates") throw Bad("reserved_template_key"); property.WriteTo(writer); }
                writer.WritePropertyName("templates"); writer.WriteStartArray(); foreach (var row in templateRows) row.WriteTo(writer); writer.WriteEndArray();
                writer.WriteEndObject(); writer.WriteEndObject();
            }
            using var document = JsonDocument.Parse(output.ToArray(), new JsonDocumentOptions { MaxDepth = 32 });
            // Full assembled metadata/maps/templates are identity-bearing. Keeping an old
            // manifest unchanged cannot hide different valid shard or fragment content.
            string semantic=NewConfiguredJsonInput.SemanticIdentity(output.ToArray(),32);
            string manifestSemantic=NewConfiguredJsonInput.SemanticIdentity(NewConfiguredJsonInput.Snapshot(manifestBytes),32);
            bool knownOriginal=manifestSemantic=="a17c42258fb24556ffd191d063e31e3246b86d198ee6d6df7f5b17fafa1dd8aa"&&
                semantic=="3fe90ecaad499cffa6c3cbbf596022d6c8e7772b1be97df89cb2bdfe7ae3dc99";
            string rawManifestIdentity=RawHash(manifestBytes);
            bool selectPublishedCompatibility=reference.ConfigurationSha256=="4bb777e83005f23b111945040520c7d5a61298d512fca49bf9c0b87e61cc0424";
            string identity=knownOriginal&&selectPublishedCompatibility?"4bb777e83005f23b111945040520c7d5a61298d512fca49bf9c0b87e61cc0424":
                legacyMetadataMatches?RawHash(manifestBytes):SourceRuntimeMapBindingCompiler.Digest("NEW-source-population-observed-raw-v1",RawHash(manifestBytes),
                    string.Join("\n",observed.OrderBy(x=>x.Path,StringComparer.Ordinal).Select(x=>x.Path+"\0"+x.Bytes.ToString(System.Globalization.CultureInfo.InvariantCulture)+"\0"+x.Sha256)));
            return new(identity, document.RootElement);
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or OverflowException)
        { throw new InvalidDataException("source_population_configuration_shape", error); }
    }
    private static string RawHash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private sealed class BoundedPopulationStream : MemoryStream
    {
        public override void Write(ReadOnlySpan<byte> buffer)
        { if (Length + buffer.Length > MaximumDecodedBytes) throw Bad("decoded_budget"); base.Write(buffer); }
        public override void Write(byte[] buffer, int offset, int count)
        { if (Length + count > MaximumDecodedBytes) throw Bad("decoded_budget"); base.Write(buffer, offset, count); }
    }
    private static void RequireUnique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var property in value.EnumerateObject())
            { if (!seen.Add(property.Name)) throw Bad("duplicate_json_property"); RequireUnique(property.Value); }
        }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var item in value.EnumerateArray()) RequireUnique(item);
    }
    internal static InvalidDataException Bad(string code) => new("source_population_" + code);
}
