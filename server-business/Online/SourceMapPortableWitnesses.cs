using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost;

/// <summary>NEW opt-in input carrier, not an original GS format or map admission.</summary>
public static class SourceMapPortableWitnesses
{
    public const string Kind = "NEW-source-map-portable-witnesses-v1";
    public const int MaximumManifestBytes = 16384;
    private sealed record Manifest(int Version, string? Kind, FilePin[]? Files);
    private sealed record FilePin(string? Path, string? Sha256, int Bytes);

    /// <summary>Only the selected original profile/navigation digests can be read.
    /// The existing Linux x64 no-follow regular-file reader is the filesystem boundary.</summary>
    public static IReadOnlyDictionary<string, ReadOnlyMemory<byte>> Load(
        SourceMapConfigurationSelection selected, ReadOnlyMemory<byte> manifest,
        string expectedManifestSha256, string resourceRoot)
    {
        ArgumentNullException.ThrowIfNull(selected);
        if (manifest.Length is < 1 or > MaximumManifestBytes)
            throw new InvalidDataException("map_portable_manifest_budget");
        byte[] snapshot = manifest.ToArray();
        if (expectedManifestSha256 is not { Length: 64 } ||
            expectedManifestSha256.Any(c => c is not (>= '0' and <= '9' or >= 'a' and <= 'f')) ||
            Hash(snapshot) != expectedManifestSha256)
            throw new InvalidDataException("map_portable_manifest_pin");
        if (!Path.IsPathFullyQualified(resourceRoot) || Path.GetFullPath(resourceRoot) != resourceRoot)
            throw new InvalidDataException("map_portable_canonical_absolute_root_required");
        Manifest configuration;
        try
        {
            using var document = JsonDocument.Parse(snapshot, new JsonDocumentOptions { MaxDepth = 8 });
            RequireUnique(document.RootElement);
            configuration = JsonSerializer.Deserialize<Manifest>(snapshot, new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                NumberHandling = JsonNumberHandling.Strict, MaxDepth = 8
            }) ?? throw new InvalidDataException("map_portable_manifest_null");
        }
        catch (JsonException error) { throw new InvalidDataException("map_portable_manifest_json", error); }
        if (configuration.Version != 1 || configuration.Kind != Kind || configuration.Files is not { Length: 2 })
            throw new InvalidDataException("map_portable_manifest_scope");
        var expected = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            [selected.ConfigurationSha256] = Jianxia2.Shared.SourceWorld.SourceSingleMapDisplayProfile.MaximumConfigurationBytes,
            [selected.NavigationSha256] = Jianxia2.Shared.SourceWorld.SourceSingleMapDisplayProfile.MaximumNavigationBytes
        };
        var digests = new HashSet<string>(StringComparer.Ordinal);
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var resolved = new List<(string Path, FilePin Pin)>();
        string prefix = resourceRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        foreach (var file in configuration.Files)
        {
            if (file is null || !SourceSingleMapPopulationPreparation.PortableRelativePath(file.Path) ||
                file.Sha256 is null || !expected.TryGetValue(file.Sha256, out int maximum) ||
                file.Bytes < 1 || file.Bytes > maximum || !digests.Add(file.Sha256) || !paths.Add(file.Path!))
                throw new InvalidDataException("map_portable_file_scope");
            string path = Path.GetFullPath(Path.Combine(resourceRoot, file.Path!.Replace('/', Path.DirectorySeparatorChar)));
            if (!path.StartsWith(prefix, StringComparison.Ordinal))
                throw new InvalidDataException("map_portable_root_escape");
            resolved.Add((path, file));
        }
        if (!digests.SetEquals(expected.Keys)) throw new InvalidDataException("map_portable_witness_set");
        // All metadata is checked before the first file open. No wildcard scans or inferred map names.
        var result = new Dictionary<string, ReadOnlyMemory<byte>>(StringComparer.Ordinal);
        foreach (var file in resolved)
        {
            byte[] bytes = SourceSingleMapPopulationPreparation.ReadPortableRegularFile(file.Path, file.Pin.Bytes);
            if (bytes.Length != file.Pin.Bytes || Hash(bytes) != file.Pin.Sha256)
                throw new InvalidDataException("map_portable_content_pin");
            result.Add(file.Pin.Sha256!, bytes);
        }
        return new System.Collections.ObjectModel.ReadOnlyDictionary<string, ReadOnlyMemory<byte>>(result);
    }

    private static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void RequireUnique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in value.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new InvalidDataException("map_portable_duplicate_property");
                RequireUnique(property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) RequireUnique(item);
    }
}
