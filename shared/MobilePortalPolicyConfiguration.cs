using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Shared;

/// <summary>Exact existing NEW legacy transfer data. This is not recovered GS transfer logic.</summary>
internal static class MobilePortalPolicyConfiguration
{
    private const string ResourceName = "MobilePortalPolicy.Legacy25To8";
    private const string ExpectedSha256 = "5a9a8f448aebaeb4f57f960b4d547efd2cb9c0f686646fd7c460fe66c2f1449c";
    private const int MaximumBytes = 16384;
    private sealed record Configuration(int Version, string? Profile, string? ActivationPolicy,
        bool? OriginalGsTransferRecovered, PortalRow[]? Portals);
    private sealed record PortalRow(uint SourceMapId, uint SpawnId, uint PrototypeId, string? Name,
        double X, double Z, uint TargetMapId, uint TeleportPointId, double TargetX, double TargetZ);
    private static readonly Lazy<IReadOnlyDictionary<uint, MobileWalkPortal>> Catalog = new(Load);

    internal static MobileWalkPortal Require(uint mapId) => Catalog.Value[mapId];

    private static IReadOnlyDictionary<uint, MobileWalkPortal> Load()
    {
        using var stream = typeof(MobilePortalPolicyConfiguration).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("mobile_portal_policy_resource_missing");
        using var output = new MemoryStream();
        byte[] buffer = new byte[4096];
        int count;
        while ((count = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, MaximumBytes + 1L - output.Length))) > 0)
        {
            output.Write(buffer, 0, count);
            if (output.Length > MaximumBytes) throw new InvalidDataException("mobile_portal_policy_budget");
        }
        byte[] bytes = output.ToArray();
        if (bytes.Length == 0 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != ExpectedSha256)
            throw new InvalidDataException("mobile_portal_policy_pin");
        Configuration configuration;
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 8 });
            Unique(document.RootElement);
            configuration = JsonSerializer.Deserialize<Configuration>(bytes, new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                NumberHandling = JsonNumberHandling.Strict, MaxDepth = 8
            }) ?? throw new InvalidDataException("mobile_portal_policy_null");
        }
        catch (JsonException error) { throw new InvalidDataException("mobile_portal_policy_json", error); }
        if (configuration.Version != 1 || configuration.Profile != "NEW-existing-mobile-portal25-8-data-v1" ||
            configuration.ActivationPolicy != "NEW-existing-radius2-movement-arrival-v1" ||
            configuration.OriginalGsTransferRecovered != false || configuration.Portals is not { Length: 2 })
            throw new InvalidDataException("mobile_portal_policy_scope");
        var rows = new Dictionary<uint, MobileWalkPortal>();
        foreach (var row in configuration.Portals)
        {
            if (row is null || row.SourceMapId is not (25 or 8) || row.TargetMapId is not (25 or 8) ||
                row.SourceMapId == row.TargetMapId || row.SpawnId == 0 || row.PrototypeId == 0 || row.TeleportPointId == 0 ||
                row.Name is not { Length: > 0 and <= 100 } || row.Name.Any(char.IsControl) ||
                !double.IsFinite(row.X) || !double.IsFinite(row.Z) || !double.IsFinite(row.TargetX) || !double.IsFinite(row.TargetZ) ||
                !rows.TryAdd(row.SourceMapId, new(row.SourceMapId, row.SpawnId, row.PrototypeId, row.Name,
                    row.X, row.Z, row.TargetMapId, row.TeleportPointId, row.TargetX, row.TargetZ)))
                throw new InvalidDataException("mobile_portal_policy_row");
        }
        return new ReadOnlyDictionary<uint, MobileWalkPortal>(rows);
    }

    private static void Unique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in value.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new InvalidDataException("mobile_portal_policy_duplicate_property");
                Unique(property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) Unique(item);
    }
}
