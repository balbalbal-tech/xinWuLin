using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Shared.SourceVisuals;

public sealed record SourceNpcPresentationInput(string Path, string Sha256, int Rows);
public sealed record SourceNpcPresentationChunk(string Path, string Sha256, int Bytes, int Rows, int FirstPhysicalLine);
public sealed record SourceNpcPresentationProvenance(string Repository, string RevisionSha1, string TablePath,
    string TableSha256, string InventoryManifestSha256, int PhysicalDataRows);
public sealed record SourceNpcPresentationFallback(string PolicyId, string EvidenceSha256, string EvidenceDescriptorId,
    string ResourceName, string Scene, string SceneGitBlob, string BufferPath, string BufferGitBlob, int BufferByteLength,
    string TexturePath, string TextureGitBlob, double ModelScale, string Animation, string Semantics);
public sealed record SourceNpcPresentationRow(string SourceRowId, int PhysicalLine, string RawRowSha256,
    string OriginalTemplateName, string RawNameGbkHex, uint NativeLookupHash, string OriginalNpcResType,
    string OriginalWeaponResource, string LookupState, string? SourceModelMapping, string FallbackPolicyId);

/// <summary>Complete source authoring catalog, not a world roster or a runtime mapping grant.
/// Row identity and the recovered lookup hash are distinct. Unknown Unity mappings remain null.
/// Existing explicit map-specific SourceVisualCatalog bindings are not replaced by this catalog.</summary>
public sealed class SourceNpcPresentationConfiguration
{
    public const string Profile = "NEW-all-source-npc-presentation-authoring-v1";
    public const string FallbackProfile = "NEW-generic-source-npc-placeholder-v1";
    public const string FallbackSemantics = "NEW-display-only-placeholder-not-original-source-mapping";
    public const int MaximumBytes = 16 * 1024 * 1024, MaximumRows = 10000;
    public string Sha256 { get; }
    public string? BundleManifestSha256 { get; private set; }
    public SourceNpcPresentationProvenance Source { get; }
    public SourceNpcPresentationFallback Fallback { get; }
    public IReadOnlyList<SourceNpcPresentationInput> Inputs { get; }
    public IReadOnlyList<SourceNpcPresentationRow> Rows { get; }
    public bool RuntimeActivationSupported => false;
    public int KnownGlobalUnityMappings => 0;
    private readonly Dictionary<string, SourceNpcPresentationRow> byRow;
    private readonly Dictionary<uint, SourceNpcPresentationRow[]> byHash;
    private static readonly Encoding Gbk = CreateEncoding();
    private static Encoding CreateEncoding()
    { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    private sealed record Document(int SchemaVersion, string Profile, bool RuntimeActivationSupported,
        SourceNpcPresentationProvenance Source, SourceNpcPresentationInput[] Inputs, SourceNpcPresentationFallback Fallback,
        SourceNpcPresentationRow[] Rows);
    private sealed record Bundle(int SchemaVersion, string Profile, bool RuntimeActivationSupported,
        SourceNpcPresentationProvenance Source, SourceNpcPresentationInput[] Inputs, SourceNpcPresentationFallback Fallback,
        SourceNpcPresentationChunk[] Chunks);
    private sealed record ChunkDocument(int SchemaVersion, string Profile, string SourceTableSha256, SourceNpcPresentationRow[] Rows);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    { PropertyNameCaseInsensitive = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        NumberHandling = JsonNumberHandling.Strict, MaxDepth = 8 };
    private SourceNpcPresentationConfiguration(Document value, string sha)
    {
        Sha256 = sha; Source = value.Source; Fallback = value.Fallback;
        Inputs = Array.AsReadOnly((SourceNpcPresentationInput[])value.Inputs.Clone());
        Rows = Array.AsReadOnly((SourceNpcPresentationRow[])value.Rows.Clone());
        byRow = Rows.ToDictionary(row => row.SourceRowId, StringComparer.Ordinal);
        byHash = Rows.GroupBy(row => row.NativeLookupHash).ToDictionary(group => group.Key, group => group.ToArray());
    }
    public SourceNpcPresentationRow? FindSourceRow(string sourceRowId) => byRow.GetValueOrDefault(sourceRowId);
    public IReadOnlyList<SourceNpcPresentationRow> FindHashCandidates(uint nativeLookupHash) =>
        byHash.TryGetValue(nativeLookupHash, out var rows) ? Array.AsReadOnly((SourceNpcPresentationRow[])rows.Clone()) : Array.Empty<SourceNpcPresentationRow>();
    public SourceNpcPresentationRow RequireUniqueSourceName(ReadOnlySpan<byte> originalGbkName)
    {
        if (originalGbkName.Length is < 1 or > 63) throw Bad("source_name_capacity");
        uint hash = NativeNameHash(originalGbkName);
        if (!byHash.TryGetValue(hash, out var rows) || rows.Length != 1 || rows[0].LookupState != "UniqueSourceName" ||
            !originalGbkName.SequenceEqual(Convert.FromHexString(rows[0].RawNameGbkHex))) throw Bad("source_name_ambiguous_or_absent");
        return rows[0];
    }
    public static SourceNpcPresentationConfiguration Decode(ReadOnlyMemory<byte> configuration, string expectedSha256)
    {
        Hash(expectedSha256, 64);
        if (configuration.Length is < 1 or > MaximumBytes) throw Bad("configuration_budget");
        byte[] raw = configuration.ToArray(); string sha = HashOf(raw);
        ReadOnlyMemory<byte> bytes = JsonBytes(raw);
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 8 });
            Unique(document.RootElement);
            Shape(document.RootElement, "schemaVersion", "profile", "runtimeActivationSupported", "source", "inputs", "fallback", "rows");
            Shape(document.RootElement.GetProperty("source"), "repository", "revisionSha1", "tablePath", "tableSha256", "inventoryManifestSha256", "physicalDataRows");
            Shape(document.RootElement.GetProperty("fallback"), "policyId", "evidenceSha256", "evidenceDescriptorId", "resourceName", "scene", "sceneGitBlob", "bufferPath", "bufferGitBlob", "bufferByteLength", "texturePath", "textureGitBlob", "modelScale", "animation", "semantics");
            foreach (var item in document.RootElement.GetProperty("inputs").EnumerateArray()) Shape(item, "path", "sha256", "rows");
            foreach (var row in document.RootElement.GetProperty("rows").EnumerateArray()) Shape(row, "sourceRowId", "physicalLine", "rawRowSha256", "originalTemplateName", "rawNameGbkHex", "nativeLookupHash", "originalNpcResType", "originalWeaponResource", "lookupState", "sourceModelMapping", "fallbackPolicyId");
            var value = JsonSerializer.Deserialize<Document>(bytes.Span, Json) ?? throw Bad("null");
            Validate(value); return new(value, sha);
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or OverflowException or DecoderFallbackException or EncoderFallbackException)
        { throw new InvalidDataException("source_npc_presentation_configuration", error); }
    }
    /// <summary>Read-only caller-supplied bounded chunk reader. Logical names are exact,
    /// never absolute paths. The caller owns filesystem containment; this layer verifies
    /// each retained chunk's actual byte budget/schema and all-row completeness before publishing.
    /// Declared byte counts and hashes are provenance, not file admission pins.</summary>
    public static SourceNpcPresentationConfiguration LoadBundle(ReadOnlyMemory<byte> manifest, string expectedManifestSha256,
        Func<SourceNpcPresentationChunk, ReadOnlyMemory<byte>> readChunk)
    {
        ArgumentNullException.ThrowIfNull(readChunk); Hash(expectedManifestSha256, 64);
        if (manifest.Length is < 1 or > 65536) throw Bad("bundle_manifest_budget");
        ReadOnlyMemory<byte> bytes = JsonBytes(manifest.ToArray());
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 8 }); Unique(document.RootElement);
            Shape(document.RootElement, "schemaVersion", "profile", "runtimeActivationSupported", "source", "inputs", "fallback", "chunks");
            foreach (var entry in document.RootElement.GetProperty("chunks").EnumerateArray()) Shape(entry, "path", "sha256", "bytes", "rows", "firstPhysicalLine");
            var bundle = JsonSerializer.Deserialize<Bundle>(bytes.Span, Json) ?? throw Bad("bundle_null");
            if (bundle.SchemaVersion != 1 || bundle.Profile != Profile || bundle.RuntimeActivationSupported || bundle.Source is null ||
                bundle.Chunks is null || bundle.Chunks.Length is < 1 or > 100 || bundle.Chunks.Any(c => c is null)) throw Bad("bundle_header");
            var rows = new List<SourceNpcPresentationRow>(); long total = 0;
            for (int i = 0; i < bundle.Chunks.Length; i++)
            {
                var entry = bundle.Chunks[i]; Hash(entry.Sha256, 64);
                if (entry.Path != $"presentation-{i:000}.json" || entry.Bytes is < 1 or > 200 * 1024 || entry.Rows is < 1 or > 128 ||
                    entry.FirstPhysicalLine != rows.Count + 2 || rows.Count + entry.Rows > MaximumRows) throw Bad("chunk_identity_or_budget");
                ReadOnlyMemory<byte> supplied = readChunk(entry);
                if (supplied.Length is < 1 or > 200 * 1024) throw Bad("chunk_budget");
                total = checked(total + supplied.Length); if (total > MaximumBytes) throw Bad("bundle_total_budget");
                ReadOnlyMemory<byte> chunkBytes = JsonBytes(supplied.ToArray());
                using var chunkJson = JsonDocument.Parse(chunkBytes, new JsonDocumentOptions { MaxDepth = 8 }); Unique(chunkJson.RootElement);
                Shape(chunkJson.RootElement, "schemaVersion", "profile", "sourceTableSha256", "rows");
                var chunk = JsonSerializer.Deserialize<ChunkDocument>(chunkBytes.Span, Json) ?? throw Bad("chunk_null");
                if (chunk.SchemaVersion != 1 || chunk.Profile != Profile || chunk.SourceTableSha256 != bundle.Source.TableSha256 ||
                    chunk.Rows is null || chunk.Rows.Length != entry.Rows) throw Bad("chunk_schema");
                // Decode below enforces every row field and physical source line,
                // including missing-vs-null and duplicate/case-aliased properties.
                foreach (var row in chunkJson.RootElement.GetProperty("rows").EnumerateArray()) Shape(row, "sourceRowId", "physicalLine", "rawRowSha256", "originalTemplateName", "rawNameGbkHex", "nativeLookupHash", "originalNpcResType", "originalWeaponResource", "lookupState", "sourceModelMapping", "fallbackPolicyId");
                rows.AddRange(chunk.Rows);
            }
            // Preserve the strict nested header shape, not serializer-filled defaults.
            Shape(document.RootElement.GetProperty("source"), "repository", "revisionSha1", "tablePath", "tableSha256", "inventoryManifestSha256", "physicalDataRows");
            Shape(document.RootElement.GetProperty("fallback"), "policyId", "evidenceSha256", "evidenceDescriptorId", "resourceName", "scene", "sceneGitBlob", "bufferPath", "bufferGitBlob", "bufferByteLength", "texturePath", "textureGitBlob", "modelScale", "animation", "semantics");
            foreach (var input in document.RootElement.GetProperty("inputs").EnumerateArray()) Shape(input, "path", "sha256", "rows");
            var combined = new Document(1, Profile, false, bundle.Source, bundle.Inputs, bundle.Fallback, rows.ToArray());
            Validate(combined); byte[] canonical = JsonSerializer.SerializeToUtf8Bytes(combined, Json);
            if (canonical.Length > MaximumBytes) throw Bad("configuration_budget");
            return new(combined, HashOf(canonical)) { BundleManifestSha256 = expectedManifestSha256 };
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or OverflowException or DecoderFallbackException or EncoderFallbackException)
        { throw new InvalidDataException("source_npc_presentation_bundle", error); }
    }

    public static byte[] Encode(SourceNpcPresentationConfiguration value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var document = new Document(1, Profile, false, value.Source, value.Inputs.ToArray(), value.Fallback, value.Rows.ToArray());
        Validate(document); byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(document, Json);
        if (bytes.Length > MaximumBytes) throw Bad("configuration_budget");
        return bytes;
    }
    private static void Validate(Document value)
    {
        if (value.SchemaVersion != 1 || value.Profile != Profile || value.RuntimeActivationSupported || value.Source is null || value.Fallback is null ||
            value.Inputs is null || value.Rows is null || value.Inputs.Any(input => input is null) || value.Rows.Any(row => row is null || row.OriginalTemplateName is null || row.RawNameGbkHex is null) || value.Rows.Length is < 1 or > MaximumRows) throw Bad("header");
        var source = value.Source;
        if (source.Repository != "balbalbal-tech/gs" || source.TablePath != "settings/npcs.txt" || source.PhysicalDataRows != value.Rows.Length) throw Bad("source");
        Hash(source.RevisionSha1, 40); Hash(source.TableSha256, 64); Hash(source.InventoryManifestSha256, 64);
        if (value.Inputs.Length is < 1 or > 100 || value.Inputs.Sum(input => input.Rows) != value.Rows.Length) throw Bad("input_coverage");
        var inputPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < value.Inputs.Length; i++)
        {
            var input = value.Inputs[i];
            if (input is null || input.Path != $"templates-{i:000}.json" || input.Rows is < 1 or > 128 || !inputPaths.Add(input.Path)) throw Bad("input_identity");
            Hash(input.Sha256, 64);
        }
        var fallback = value.Fallback;
        if (fallback.PolicyId != FallbackProfile || fallback.Semantics != FallbackSemantics || fallback.Animation != "idle" ||
            fallback.ResourceName is not { Length: > 4 and <= 100 } name || !name.StartsWith("npc_", StringComparison.Ordinal) ||
            !name.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') || fallback.Scene != "res://assets/characters/" + name + ".gltf" ||
            fallback.BufferPath != "res://assets/characters/" + name + ".bin" || fallback.BufferByteLength is < 1 or > 32 * 1024 * 1024 ||
            !double.IsFinite(fallback.ModelScale) || fallback.ModelScale <= 0 || fallback.ModelScale > 100 ||
            !System.Text.RegularExpressions.Regex.IsMatch(fallback.TexturePath ?? "", "^res://assets/characters/textures/[0-9a-f]{16}\\.png$")) throw Bad("fallback");
        Text(fallback.EvidenceDescriptorId, 160, false); Hash(fallback.EvidenceSha256, 64);
        Hash(fallback.SceneGitBlob, 40); Hash(fallback.BufferGitBlob, 40); Hash(fallback.TextureGitBlob, 40);
        var names = value.Rows.GroupBy(row => row.OriginalTemplateName, StringComparer.Ordinal).ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        var hashes = value.Rows.GroupBy(row => row.NativeLookupHash).ToDictionary(group => group.Key, group => group.Count());
        var ids = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < value.Rows.Length; i++)
        {
            var row = value.Rows[i];
            if (row is null || row.PhysicalLine != i + 2 || row.SourceRowId != $"npcs:{source.TableSha256}:{row.PhysicalLine}:{row.RawRowSha256}" ||
                !ids.Add(row.SourceRowId) || row.SourceModelMapping is not null || row.FallbackPolicyId != FallbackProfile) throw Bad("row_identity_or_mapping");
            Hash(row.RawRowSha256, 64); Text(row.OriginalTemplateName, 256, true); Text(row.OriginalNpcResType, 1024, true); Text(row.OriginalWeaponResource, 1024, true);
            if (row.RawNameGbkHex is null || row.RawNameGbkHex.Length > 512 || row.RawNameGbkHex.Length % 2 != 0 ||
                row.RawNameGbkHex.Any(c => !(c is >= '0' and <= '9' or >= 'a' and <= 'f'))) throw Bad("raw_name");
            byte[] originalName = Convert.FromHexString(row.RawNameGbkHex);
            if (!originalName.AsSpan().SequenceEqual(Gbk.GetBytes(row.OriginalTemplateName)) || originalName.Contains((byte)0) ||
                row.NativeLookupHash != NativeNameHash(originalName)) throw Bad("original_name_identity");
            string state = originalName.Length == 0 ? "EmptySourceName" : originalName.Length > 63 ? "OverlongSourceName" :
                names[row.OriginalTemplateName] > 1 ? "AmbiguousSourceName" : hashes[row.NativeLookupHash] > 1 ? "AmbiguousLookupHash" : "UniqueSourceName";
            if (row.LookupState != state) throw Bad("lookup_state");
        }
    }
    // Recovered 0x4b306a mode0: lower ASCII only, signed bytes, no slash normalization.
    public static uint NativeNameHash(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length == 0) return 0;
        if (bytes.Length > 256 || bytes.IndexOf((byte)0) >= 0) throw Bad("name_hash_input");
        uint hash = 0;
        unchecked { for (int i = 0; i < bytes.Length; i++) { byte b = bytes[i]; if (b is >= 65 and <= 90) b += 32;
            hash += (uint)((i + 1) * (sbyte)b); if (hash >= 0x8000000b) hash -= 0x8000000b; hash = 0u - 17u * hash; } }
        return hash ^ 0x12345678;
    }
    private static ReadOnlyMemory<byte> JsonBytes(byte[] bytes)
        => bytes.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf }) ? bytes.AsMemory(3) : bytes;
    private static string HashOf(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Hash(string? value, int size) { if (value is null || value.Length != size || value.Any(c => !(c is >= '0' and <= '9' or >= 'a' and <= 'f'))) throw Bad("hash"); }
    private static void Text(string? value, int maximum, bool empty) { if (value is null || value.Length > maximum || !empty && value.Length == 0 || value.Any(char.IsControl)) throw Bad("text"); }
    private static void Shape(JsonElement value, params string[] fields)
    { if (value.ValueKind != JsonValueKind.Object || !value.EnumerateObject().Select(p => p.Name).ToHashSet(StringComparer.Ordinal).SetEquals(fields)) throw Bad("shape"); }
    private static void Unique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object) { var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase); foreach (var property in value.EnumerateObject()) { if (!seen.Add(property.Name)) throw Bad("duplicate_field"); Unique(property.Value); } }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var item in value.EnumerateArray()) Unique(item);
    }
    private static InvalidDataException Bad(string reason) => new("source_npc_presentation_" + reason);
}
