using Jianxia2.Shared.ConfiguredWorld;
using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

namespace Jianxia2.BusinessHost;

/// <summary>Bounded source catalog selection, never map or gameplay admission.</summary>
public sealed class SourceMapConfigurationSelection
{
    public const string CatalogSha256 = "cfe12c12aaf22273f53cfca03dc042b0bfaa38b4f0d9ad18364e5cef4e2c94da";
    public const string SourceRevision = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const int MaximumCatalogBytes = 2 * 1024 * 1024;
    public string SourceKey { get; }
    public int SourceGsMapId { get; }
    public string SourceDefinitionIdentitySha256 { get; }
    public string DefinitionPlanIdentitySha256 { get; }
    public string ConfigurationSha256 { get; }
    public string NavigationSha256 { get; }
    public string DomainPlanSha256 { get; }
    public bool ActivatesMap => false;

    private SourceMapConfigurationSelection(JsonElement row, string definitionIdentity)
    {
        SourceKey = row.GetProperty("key").GetString()!;
        SourceGsMapId = row.GetProperty("sourceGsMapId").GetInt32();
        SourceDefinitionIdentitySha256 = row.GetProperty("sourceDefinitionIdentitySha256").GetString()!;
        DefinitionPlanIdentitySha256 = definitionIdentity;
        var binding = row.GetProperty("clientBinding");
        ConfigurationSha256 = binding.GetProperty("configurationSha256").GetString()!;
        NavigationSha256 = binding.GetProperty("navigationSha256").GetString()!;
        DomainPlanSha256 = binding.GetProperty("domainPlanIdentity").GetProperty("planSha256").GetString()!;
    }

    /// <summary>Select an existing explicit NEW association by full GS source key.
    /// Name/numeric-ID candidates, worldset selection and unknown rows cannot create a binding.</summary>
    public static SourceMapConfigurationSelection Select(ReadOnlyMemory<byte> catalog, string sourceKey)
    {
        if (catalog.Length is < 1 or > MaximumCatalogBytes)
            throw new InvalidDataException("map_configuration_catalog_budget");
        if (sourceKey is null || !sourceKey.StartsWith(SourceRevision + ":", StringComparison.Ordinal) ||
            !int.TryParse(sourceKey.AsSpan(SourceRevision.Length + 1), NumberStyles.None, CultureInfo.InvariantCulture, out int id) ||
            id <= 0 || sourceKey != SourceRevision + ":" + id.ToString(CultureInfo.InvariantCulture))
            throw new InvalidDataException("map_configuration_full_source_key_required");
        byte[] snapshot = catalog.ToArray();
        using var packed = new MemoryStream(snapshot, false);
        using var gzip = new GZipStream(packed, CompressionMode.Decompress);
        using var decoded = new MemoryStream();
        byte[] buffer = new byte[65536];
        int count;
        const int maximumDecoded = 16 * 1024 * 1024;
        while ((count = gzip.Read(buffer, 0, (int)Math.Min(buffer.Length, maximumDecoded + 1L - decoded.Length))) > 0)
        {
            decoded.Write(buffer, 0, count);
            if (decoded.Length > maximumDecoded) throw new InvalidDataException("map_configuration_decoded_budget");
        }
        using var document = JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(decoded.ToArray()), new JsonDocumentOptions { MaxDepth = 64 });
        var root = document.RootElement;NewConfiguredWorldNavigationPolicy.RejectDuplicateProperties(root);
        if (root.GetProperty("version").GetInt32()!=1||root.GetProperty("profile").GetString()!="NEW-all-source-map-authoring-catalog-v1"||
            root.GetProperty("stage").GetString()!="configuration-only-no-runtime-activation"||
            root.GetProperty("allOriginalRegionPayloadsVerified").GetBoolean()||root.GetProperty("allClientResourcesVerified").GetBoolean()||
            root.GetProperty("runtimeActivation").GetBoolean() || root.GetProperty("sourceRevisionSha1").GetString() != SourceRevision)
            throw new InvalidDataException("map_configuration_source_scope");
        var maps=root.GetProperty("maps");
        if(maps.ValueKind!=JsonValueKind.Array||maps.GetArrayLength() is <1 or >10000)throw new InvalidDataException("map_configuration_map_budget");
        if(root.GetProperty("mapCount").GetInt32()!=maps.GetArrayLength())throw new InvalidDataException("map_configuration_map_count");
        var keys=new HashSet<string>(StringComparer.Ordinal);var ids=new HashSet<int>();
        foreach(var row in maps.EnumerateArray())
        {
            int map=row.GetProperty("sourceGsMapId").GetInt32();string? key=row.GetProperty("key").GetString();
            if(map<=0||key!=SourceRevision+":"+map.ToString(CultureInfo.InvariantCulture)||!keys.Add(key)||!ids.Add(map))throw new InvalidDataException("map_configuration_map_identity");
        }
        foreach (var row in maps.EnumerateArray())
        {
            if (row.GetProperty("key").GetString() != sourceKey) continue;
            var binding = row.GetProperty("clientBinding");
            if (binding.ValueKind == JsonValueKind.Null)
                throw new InvalidDataException("map_configuration_client_binding_unknown:" + sourceKey);
            if (binding.GetProperty("status").GetString() != "ExplicitNewSemanticAssociation" ||
                binding.GetProperty("originalForeignKey").GetString() != "Unknown" || binding.GetProperty("runtimeActivation").GetBoolean())
                throw new InvalidDataException("map_configuration_binding_scope");
            return new(row, root.GetProperty("definitionPlanIdentitySha256").GetString()!);
        }
        throw new InvalidDataException("map_configuration_source_key_not_found:" + sourceKey);
    }

    /// <summary>Byte witnesses are indexed by digest, not a per-map registration or inferred path.
    /// Return owned snapshots: changing caller memory cannot change subsequent preparation.</summary>
    public (byte[] Configuration, byte[] Navigation) ResolveSnapshots(
        IReadOnlyDictionary<string, ReadOnlyMemory<byte>> witnesses, int maximumConfigurationBytes, int maximumNavigationBytes)
    {
        ArgumentNullException.ThrowIfNull(witnesses);
        byte[] Resolve(string digest, int maximum)
        {
            if (!witnesses.TryGetValue(digest, out var memory))
                throw new InvalidDataException("map_configuration_witness_missing:" + digest);
            if (memory.Length < 1 || memory.Length > maximum)
                throw new InvalidDataException("map_configuration_witness_budget");
            byte[] snapshot = memory.ToArray();
            // Digest-shaped dictionary keys are explicit locator labels, not byte proofs.
            // The complete parsed configuration/navigation semantics enter the resulting plan.
            return snapshot;
        }
        return (Resolve(ConfigurationSha256, maximumConfigurationBytes), Resolve(NavigationSha256, maximumNavigationBytes));
    }
    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
