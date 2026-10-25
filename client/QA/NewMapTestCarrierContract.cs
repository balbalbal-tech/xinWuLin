using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;

// NEW local diagnostic policy only: not a MobileMapDefinition or network capability.
public static class NewMapTestCarrierContract
{
    public const string Argument = "--new-local-map105-test";
    public const string ConfigurationPath = "res://assets/config/new-map-test-carrier-v1.json";
    public const string ConfigurationSha256 = "eae8dcfbb1bb81f6f10d23ea2244b834a7f41e6c33dd08bae914a96ace870667";
    public const int MaximumConfigurationBytes = 32768, MaximumFileBytes = 8 * 1024 * 1024;
    public const long MaximumTotalBytes = 15 * 1024 * 1024;
    public sealed record FilePin(string Path, int Bytes, string Sha256);
    public sealed record Configuration(int Version, string Profile, bool EnabledByDefault, string RequiredArgument,
        bool OriginalGsPairingRecovered, string MapPath, string Scene, uint ResourceMapId, FilePin[] Files);
    public sealed record Prepared(string MapPath, float X, float Z, float GroundY, int GroundShapes, int GroundSurfaces);
    public static Configuration Authorize(byte[] bytes, IReadOnlyList<string> arguments)
    {
        // An exact one-time CLI opt-in selects this diagnostic, never enabling the default scene.
        if (arguments.Count != 1 || arguments[0] != Argument) throw new InvalidDataException("local_map_explicit_opt_in_required");
        if (bytes.Length is < 1 or > MaximumConfigurationBytes || Sha(bytes) != ConfigurationSha256)
            throw new InvalidDataException("local_map_configuration_pin");
        var c = JsonSerializer.Deserialize<Configuration>(bytes, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 8 })
            ?? throw new InvalidDataException("local_map_configuration_null");
        if (c.Version != 1 || c.Profile != "NEW-local-geometry-test-map105-v1" || c.EnabledByDefault ||
            c.RequiredArgument != Argument || c.OriginalGsPairingRecovered || c.ResourceMapId != 10105 ||
            c.Scene != "Assets/AssetUse/Scene/10105_huashan.unity" || c.MapPath != "res://assets/maps/10105_huashan/map.json" || c.Files.Length != 117)
            throw new InvalidDataException("local_map_scope");
        long total = 0; var paths = new HashSet<string>(StringComparer.Ordinal);
        foreach (var f in c.Files)
        {
            if (f.Bytes is < 1 or > MaximumFileBytes || !paths.Add(f.Path) || f.Path.Contains("..", StringComparison.Ordinal) ||
                f.Path.Contains('\\') || !(f.Path.StartsWith("res://assets/maps/10105_huashan/", StringComparison.Ordinal) ||
                f.Path.StartsWith("res://assets/maps/textures/", StringComparison.Ordinal)) ||
                f.Sha256.Length != 64 || f.Sha256.Any(c => !char.IsAsciiHexDigit(c))) throw new InvalidDataException("local_map_file_pin");
            total += f.Bytes;
        }
        if (total > MaximumTotalBytes) throw new InvalidDataException("local_map_total_budget");
        return c;
    }
    // readExact must enforce the declared byte limit before allocation. No networking or save API.
    public static Prepared Verify(Configuration c, Func<string, int, byte[]> readExact)
    {
        var documents = new Dictionary<string, JsonDocument>(StringComparer.Ordinal);
        try
        {
            foreach (var pin in c.Files)
            {
                byte[] bytes = readExact(pin.Path, pin.Bytes);
                if (bytes.Length != pin.Bytes || Sha(bytes) != pin.Sha256) throw new InvalidDataException("local_map_asset_pin:" + pin.Path);
                if (!pin.Path.EndsWith(".png", StringComparison.Ordinal)) documents.Add(pin.Path,
                    pin.Path.EndsWith(".gz", StringComparison.Ordinal) ? NewMapBundleIdentityContract.ParseSidecar(bytes) :
                    JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 64 }));
            }
            string dir = "res://assets/maps/10105_huashan/";
            var map = documents[c.MapPath].RootElement; var navDoc = documents[dir + "navigation.json.gz"].RootElement;
            var groundDoc = documents[dir + "ground.json.gz"].RootElement;
            NewMapBundleIdentityContract.Validate(map, navDoc, groundDoc, documents[dir + "rendering.json.gz"].RootElement, c.Scene, c.ResourceMapId);
            var nav = navDoc.GetProperty("navigation"); var spawn = nav.GetProperty("spawn");
            float x = spawn[0].GetSingle(), z = spawn[1].GetSingle();
            var mesh = NavigationMesh.FromJson(nav); var ground = SourceGroundSampler.FromJson(groundDoc);
            if (!mesh.IsNative || !mesh.Contains(x, z) || !mesh.ContainsSegment(new(x, 0, z), new(x, 0, z)) ||
                !ground.TrySampleActorGround(new(x, 0, z), out float y)) throw new InvalidDataException("local_map_entry_geometry");
            return new(c.MapPath, x, z, y, ground.ShapeCount, ground.SurfaceCount);
        }
        finally { foreach (var doc in documents.Values) doc.Dispose(); }
    }
    private static string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
