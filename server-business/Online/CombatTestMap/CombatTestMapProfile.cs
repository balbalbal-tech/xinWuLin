using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CombatTestMap;

// Explicit NEW test coordinate space. Original GS raw spawn coordinates are
// retained by the catalog, never divided by 32 or represented as this transform.
internal sealed class CombatTestMapProfile
{
    internal const int GsMap = 105, ClientMap = 10008, Revision = 1;
    internal const string Id = "new-combat-test-gs105-unity10008-v1";
    internal const string NavigationRelativePath = "CombatTestMap/Resources/quanzhou-west-navigation.json.gz";
    internal const string NavigationBinarySha256 = "554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47";
    internal const string NavigationSourceSha256 = "2bc433a68442d2728a5932544bdff8cd08014555c4b111b12986e465730b37a4";
    internal const double AnchorX = 43.047934, AnchorZ = 50.666993, ScaleX = .32, ScaleY = -.16;
    internal const int AnchorGsX = 1000, AnchorGsY = 1000;
    internal const string Canonical = "new-combat-test-gs105-unity10008-v1|1|NEW-q16-coordinates-not-source-raw|anchor1000,1000=43.047934,50.666993|scale.32,-.16|native1225|round-away|path256:256|test-only-no-source-coordinate-equivalence";
    internal static readonly string SemanticSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical))).ToLowerInvariant();
    internal static readonly AdventurePosition Arrival = new(GsMap, AnchorGsX * AdventurePosition.Scale, AnchorGsY * AdventurePosition.Scale);
    internal static readonly AdventurePosition ReturnAnchor = AdventureNavigation.NewSpawn;
    private readonly NavigationMesh mesh;
    private CombatTestMapProfile(NavigationMesh mesh) => this.mesh = mesh;

    internal static CombatTestMapProfile Load(string path)
    {
        byte[] data = CombatTestMapCatalog.ReadVerified(path, 48208, NavigationBinarySha256);
        using var doc = JsonDocument.Parse(NavigationMesh.DecodePayload(data, true));
        var nav = doc.RootElement.GetProperty("navigation"); var source = nav.GetProperty("source");
        if (doc.RootElement.GetProperty("schemaVersion").GetInt32() != 1 ||
            nav.GetProperty("kind").GetString() != "unity-native-navmesh-v16" ||
            source.GetProperty("commit").GetString() != "10997606fbcb870f23762487239e6a5fa9f7db72" ||
            source.GetProperty("scene").GetString() != "Assets/AssetUse/Scene/10008_quanzhoufuxi.unity" ||
            source.GetProperty("asset").GetString() != "Assets/NavMeshData/NavMesh_21.asset" ||
            source.GetProperty("sha256").GetString() != NavigationSourceSha256 ||
            nav.GetProperty("polygons").EnumerateArray().Any(p => p.GetProperty("flags").GetInt32() != 1))
            throw new InvalidDataException("combat_test_navigation_provenance");
        var mesh = NavigationMesh.FromJson(nav);
        var result = new CombatTestMapProfile(mesh);
        if (!mesh.IsNative || mesh.PolygonCount != 1225 || !result.Contains(Arrival))
            throw new InvalidDataException("combat_test_navigation_arrival");
        return result;
    }

    internal static bool ValidFixed(AdventurePosition p) => p.Map == GsMap &&
        p.XQ16 is >= AdventurePosition.Scale and <= 100000 * AdventurePosition.Scale &&
        p.YQ16 is >= AdventurePosition.Scale and <= 100000 * AdventurePosition.Scale;
    internal static Vec3 Project(AdventurePosition p)
    {
        if (!ValidFixed(p)) throw new ArgumentOutOfRangeException(nameof(p), "combat_test_coordinate");
        return new((float)(AnchorX + ScaleX * (p.XQ16 / (double)AdventurePosition.Scale - AnchorGsX)), 0,
            (float)(AnchorZ + ScaleY * (p.YQ16 / (double)AdventurePosition.Scale - AnchorGsY)));
    }
    internal static bool TryQuantize(double x, double z, out AdventurePosition p)
    {
        p = default;
        if (!double.IsFinite(x) || !double.IsFinite(z) || Math.Abs(x) > 100000 || Math.Abs(z) > 100000) return false;
        double gx = AnchorGsX + (x - AnchorX) / ScaleX, gy = AnchorGsY + (z - AnchorZ) / ScaleY;
        if (gx is < 1 or > 100000 || gy is < 1 or > 100000) return false;
        p = new(GsMap, checked((long)Math.Round(gx * AdventurePosition.Scale, MidpointRounding.AwayFromZero)),
            checked((long)Math.Round(gy * AdventurePosition.Scale, MidpointRounding.AwayFromZero)));
        return ValidFixed(p);
    }
    internal bool Contains(AdventurePosition p) => ValidFixed(p) && mesh.Contains(Project(p).X, Project(p).Z);
    internal bool ContainsSegment(AdventurePosition from, AdventurePosition to) =>
        ValidFixed(from) && ValidFixed(to) && mesh.ContainsSegment(Project(from), Project(to));
    internal bool TryPlan(AdventurePosition from, double x, double z, out AdventureNavigationPlan? plan, out string code)
    {
        plan = null;
        if (!Contains(from)) { code = "combat_test_origin_not_walkable"; return false; }
        if (!TryQuantize(x, z, out var target) || !Contains(target)) { code = "combat_test_destination_not_walkable"; return false; }
        var destination = Project(target); var points = mesh.FindPath(Project(from), destination);
        if (points is null) { code = "combat_test_no_path"; return false; }
        if (points.Count > 256) { code = "combat_test_path_budget"; return false; }
        Vec3 current = Project(from); double length = 0;
        foreach (var point in points)
        {
            if (!point.IsFinite || point.Y != 0 || !mesh.ContainsSegment(current, point)) { code = "combat_test_path_segment"; return false; }
            length += AdventureNavigation.Distance(current, point);
            if (length > 256) { code = "combat_test_path_budget"; return false; }
            current = point;
        }
        plan = new(Array.AsReadOnly(points.ToArray()), destination, length); code = ""; return true;
    }
}
