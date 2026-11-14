using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.FactionTravel;

internal sealed record ShaolinArrivalDescription(int GsMap, int ClientMap, AdventurePosition Position,
    Vec3 PresentationPosition, int SourceFightState, string ProfileId, int ProfileRevision, string SemanticSha256);

// Value-only input for the future cold loader, AFTER its ownership/schema/receipt checks.
// It is not a save schema, migration, authorization token or permission to call NewWorld.
internal sealed record ShaolinColdPosition(string ProfileId, int ProfileRevision, string SemanticSha256,
    AdventurePosition Position, int ActorMap, int ActorX, int ActorY);

// NEW finite GS/Unity coordinate binding. Source names/scripts establish semantic identity;
// neither npc_search hints nor the approximate 13-point comparison establish original
// coordinate equivalence. No host registration or 100-only save validator is changed.
internal sealed class ShaolinTravelProfile
{
    internal const string Id = "new-shaolin-gs204-unity10007-v1";
    internal const int Revision = 1, GsMap = 204, ClientMap = 10007;
    internal const long FixedOne = AdventurePosition.Scale;
    internal const double ScaleX = .32, ScaleY = -.16, ContactRadius = 1;
    internal const double AnchorX = 102.88800048828125, AnchorZ = 70.89469909667969;
    internal const int AnchorGsX = 1599, AnchorGsY = 3182;
    internal const int ArrivalGsX = 1501, ArrivalGsY = 3328, ArrivalFightState = 1;
    internal const string NavigationRelativePath = "FactionTravel/Resources/shaolin-navigation.json.gz";
    // Historical source metadata, not an exact-length or loaded-byte hash assertion.
    internal const int NavigationBytes = 175717;
    internal const string NavigationBinarySha256 = "f55e803a812f1482dfdb624461bbac72542724b37661b5af85592751c5a5a0be";
    internal const string NavigationSourceSha256 = "cad0fc46b8adf708fa070d53a937c891d7c84e3955ebbfaf2d522a564ff06b9f";
    internal const string OriginalClientCommit = "10997606fbcb870f23762487239e6a5fa9f7db72";
    internal const string OriginalGsCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    // Explicit canonical semantic string, independent of source text/JSON line endings,
    // current culture and gzip serialization. Historical source IDs do not attest current file bytes; parsed geometry is validated.
    internal const string Canonical = "new-shaolin-gs204-unity10007-v1|1|q16.16|gs204|client10007|anchor1599,3182=102.88800048828125,70.89469909667969|scale0.32,-0.16|arrival1501,3328|fight1|contact-xuanci:1252:15280:102.88800048828125,70.89469909667969:1:segment|round-away-from-zero|script-floor|native-nav-source:cad0fc46b8adf708fa070d53a937c891d7c84e3955ebbfaf2d522a564ff06b9f|path256:256|no-camp-no-teleport207";
    internal static readonly string SemanticSha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical))).ToLowerInvariant();
    internal static readonly AdventurePosition Arrival = new(GsMap, ArrivalGsX * FixedOne, ArrivalGsY * FixedOne);
    internal static readonly Vec3 Xuanci = new((float)AnchorX, 0, (float)AnchorZ);
    internal static readonly Vec3 QuanzhouGuide = new(77.80000305175781f, 0, 53.099998474121094f);
    private readonly NavigationMesh mesh;
    private ShaolinTravelProfile(NavigationMesh mesh) => this.mesh = mesh;

    internal static ShaolinTravelProfile Load(string path)
    {
        byte[] bytes = ResourceAssetBytes.ReadFile(path,64*1024*1024);
        using var document = ResourceAssetBytes.ParseJson(NavigationMesh.DecodePayload(bytes, true));
        var nav = document.RootElement.GetProperty("navigation");
        var source = nav.GetProperty("source");
        if (document.RootElement.GetProperty("schemaVersion").GetInt32() != 1 ||
            nav.GetProperty("kind").GetString() != "unity-native-navmesh-v16" ||
            source.GetProperty("commit").GetString() != OriginalClientCommit ||
            source.GetProperty("asset").GetString() != "Assets/NavMeshData/NavMesh_22.asset" ||
            source.GetProperty("scene").GetString() != "Assets/AssetUse/Scene/10007_shaolin.unity" ||
            source.GetProperty("guid").GetString() != "2869fcd7aac83ec45aa6a41537c2b0cc" ||
            nav.GetProperty("polygons").EnumerateArray().Any(p => (p.GetProperty("flags").GetInt32() & 1) == 0))
            throw new InvalidDataException("shaolin_navigation_provenance");
        var mesh = NavigationMesh.FromJson(nav);
        if (!mesh.IsNative || mesh.PolygonCount != 4649) throw new InvalidDataException("shaolin_navigation_domain");
        var profile = new ShaolinTravelProfile(mesh);
        if (!profile.Contains(Arrival) || !profile.CanContactXuanci(new(GsMap, AnchorGsX * FixedOne, AnchorGsY * FixedOne)) ||
            !profile.TryPlan(Arrival, Xuanci.X, Xuanci.Z, out _, out _))
            throw new InvalidDataException("shaolin_required_route_unavailable");
        return profile;
    }

    internal static bool ValidFixed(AdventurePosition p) => p.Map == GsMap &&
        p.XQ16 is >= FixedOne and <= 100000 * FixedOne && p.YQ16 is >= FixedOne and <= 100000 * FixedOne;

    internal static Vec3 Project(AdventurePosition p)
    {
        if (!ValidFixed(p)) throw new ArgumentOutOfRangeException(nameof(p), "shaolin_fixed_coordinate");
        return new((float)(AnchorX + ScaleX * ((double)p.XQ16 / FixedOne - AnchorGsX)), 0,
            (float)(AnchorZ + ScaleY * ((double)p.YQ16 / FixedOne - AnchorGsY)));
    }

    internal static bool TryQuantize(double x, double z, out AdventurePosition point)
    {
        point = default;
        if (!double.IsFinite(x) || !double.IsFinite(z) || Math.Abs(x) > 100000 || Math.Abs(z) > 100000) return false;
        double gx = AnchorGsX + (x - AnchorX) / ScaleX, gy = AnchorGsY + (z - AnchorZ) / ScaleY;
        if (gx is < 1 or > 100000 || gy is < 1 or > 100000) return false;
        var candidate = new AdventurePosition(GsMap, checked((long)Math.Round(gx * FixedOne, MidpointRounding.AwayFromZero)),
            checked((long)Math.Round(gy * FixedOne, MidpointRounding.AwayFromZero)));
        if (!ValidFixed(candidate)) return false;
        point = candidate; return true;
    }

    internal bool Contains(AdventurePosition point) => ValidFixed(point) && mesh.Contains(Project(point).X, Project(point).Z);
    internal bool ContainsSegment(AdventurePosition from, AdventurePosition to) =>
        ValidFixed(from) && ValidFixed(to) && mesh.ContainsSegment(Project(from), Project(to));

    internal bool TryPlan(AdventurePosition from, double x, double z, out AdventureNavigationPlan? plan, out string code)
    {
        plan = null;
        if (!Contains(from)) { code = "shaolin_origin_not_walkable"; return false; }
        if (!TryQuantize(x, z, out var target)) { code = "shaolin_invalid_destination"; return false; }
        Vec3 destination = Project(target);
        if (!mesh.Contains(destination.X, destination.Z)) { code = "shaolin_not_walkable"; return false; }
        var points = mesh.FindPath(Project(from), destination);
        if (points is null) { code = "shaolin_no_path"; return false; }
        if (points.Count > 256) { code = "shaolin_path_budget"; return false; }
        Vec3 current = Project(from); double length = 0;
        foreach (var p in points)
        {
            if (!p.IsFinite || p.Y != 0 || !mesh.ContainsSegment(current, p)) { code = "shaolin_path_segment_invalid"; return false; }
            length += AdventureNavigation.Distance(current, p);
            if (length > 256) { code = "shaolin_path_budget"; return false; }
            current = p;
        }
        plan = new(Array.AsReadOnly(points.ToArray()), destination, length); code = ""; return true;
    }

    internal bool CanContactHuogong(AdventurePosition position) => Contains(position) &&
        AdventureNavigation.Distance(Project(position),HuogongPresence.Visible.Position)<=ContactRadius &&
        mesh.ContainsSegment(Project(position),HuogongPresence.Visible.Position);

    internal bool CanContactXuanming(AdventurePosition position) => Contains(position) &&
        AdventureNavigation.Distance(Project(position),XuanmingPresence.Visible.Position)<=ContactRadius &&
        mesh.ContainsSegment(Project(position),XuanmingPresence.Visible.Position);

    internal bool CanContactXuanci(AdventurePosition position) => Contains(position) &&
        AdventureNavigation.Distance(Project(position), Xuanci) <= ContactRadius && mesh.ContainsSegment(Project(position), Xuanci);

    internal static bool CanContactQuanzhouGuide(AdventureNavigation quanzhou, AdventurePosition position) =>
        quanzhou.Contains(position) && AdventureNavigation.TryQuantize(QuanzhouGuide.X, QuanzhouGuide.Z, out var guide) &&
        AdventureNavigation.Distance(AdventureNavigation.Project(position), QuanzhouGuide) <= ContactRadius &&
        quanzhou.ContainsSegment(position, guide);

    internal ShaolinArrivalDescription DescribeArrival() => new(GsMap, ClientMap, Arrival, Project(Arrival),
        ArrivalFightState, Id, Revision, SemanticSha256);

    // Validates only the navigation portion of an already authenticated, schema-checked
    // cold state. Does not import a state, rewrite history, authorize travel, or restore
    // a live session. The existing BusinessStore still rejects map204 until separately integrated.
    internal bool ValidateColdPosition(ShaolinColdPosition? snapshot, out string code)
    {
        if (snapshot is null) { code = "shaolin_recovery_missing"; return false; }
        if (snapshot.ProfileId != Id || snapshot.ProfileRevision != Revision || snapshot.SemanticSha256 != SemanticSha256)
        { code = "shaolin_recovery_profile_mismatch"; return false; }
        if (!Contains(snapshot.Position)) { code = "shaolin_recovery_position_invalid"; return false; }
        if (snapshot.ActorMap != GsMap || snapshot.ActorX != snapshot.Position.ScriptX || snapshot.ActorY != snapshot.Position.ScriptY)
        { code = "shaolin_recovery_actor_projection_mismatch"; return false; }
        code = ""; return true;
    }
}
