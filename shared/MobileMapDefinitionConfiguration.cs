using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Shared;

// A pinned carrier for existing bundles, not a registry or recovered GS foreign key.
internal static class MobileMapDefinitionConfiguration
{
    internal sealed record Row(uint Id, int Gs, uint Resource, string Name, string WorldPolicy,
        bool Ordinary, double X, double Z, int GsX, int GsY);
    private sealed record Configuration(int Version, string Profile, bool? OriginalGsPairingRecovered, Row[] Maps);
    private static readonly Lazy<IReadOnlyDictionary<uint, Row>> Rows = new(Load);
    internal static Row Require(uint id) => Rows.Value[id];
    private static IReadOnlyDictionary<uint, Row> Load()
    {
        using var stream = typeof(MobileMapDefinitionConfiguration).Assembly.GetManifestResourceStream("MobileMapPolicy.ExistingBundles")
            ?? throw new InvalidDataException("mobile_map_policy_resource_missing");
        using var output = new MemoryStream();
        byte[] buffer = new byte[4096];
        int count;
        while ((count = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, 16385L - output.Length))) > 0)
        {
            output.Write(buffer, 0, count);
            if (output.Length > 16384) throw new InvalidDataException("mobile_map_policy_budget");
        }
        byte[] bytes = output.ToArray();
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != "3b617374b18c967cb4ff99d7dcb0e4a7297e06b56071945abe69d85fe593697d")
            throw new InvalidDataException("mobile_map_policy_pin");
        Configuration configuration;
        try
        {
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 8 });
            Unique(document.RootElement);
            configuration = JsonSerializer.Deserialize<Configuration>(bytes, new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                NumberHandling = JsonNumberHandling.Strict, MaxDepth = 8
            }) ?? throw new InvalidDataException("mobile_map_policy_null");
        }
        catch (JsonException error) { throw new InvalidDataException("mobile_map_policy_json", error); }
        if (configuration.Version != 1 || configuration.Profile != "NEW-existing-mobile-map-bundles-v1" ||
            configuration.OriginalGsPairingRecovered != false || configuration.Maps is not { Length: 3 })
            throw new InvalidDataException("mobile_map_policy_scope");
        var rows = new Dictionary<uint, Row>();
        foreach (var row in configuration.Maps)
        {
            if (row is null || row.Id is not (25 or 8 or 9) || row.Gs <= 0 || row.Resource == 0 ||
                row.Name is not { Length: > 0 and <= 100 } || row.Name.Any(c => !(char.IsAsciiLetterOrDigit(c) || c == '_')) ||
                row.WorldPolicy is not { Length: > 0 and <= 200 } || row.WorldPolicy.Any(char.IsControl) ||
                !double.IsFinite(row.X) || !double.IsFinite(row.Z) || !rows.TryAdd(row.Id, row))
                throw new InvalidDataException("mobile_map_policy_row");
        }
        return new ReadOnlyDictionary<uint, Row>(rows);
    }
    private static void Unique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in value.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw new InvalidDataException("mobile_map_policy_duplicate_property");
                Unique(property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
            foreach (var item in value.EnumerateArray()) Unique(item);
    }
}
