using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Adventure;

// One explicitly NEW finite coordinate policy. Source NPC locations are presentation
// bindings, not proof that the GS and Unity coordinate systems are equivalent.
internal sealed record AdventureNavigationNpc(string Key, string Name, int GsHintX, int GsHintY,
    uint UnitySpawnId, uint UnityEntryId, string ModelResource, Vec3 Position, float Heading,
    double ProjectionError, string GsCoordinateEvidence);

internal sealed record AdventureNavigationPlan(IReadOnlyList<Vec3> Waypoints, Vec3 Destination, double Length);
internal readonly record struct AdventureNavigationStep(AdventurePosition Position, bool Changed, bool Reached, string Code);

internal sealed class AdventureNavigation
{
    internal const string PolicyId = "new-quanzhou-gs100-unity10025-v1";
    internal const int PolicyVersion = 1, GsMap = 100, ClientMap = 10025;
    internal const long FixedOne = 65536;
    internal const string NavigationSha256 = "ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293";
    internal const string UnitySourceCommit = "10997606fbcb870f23762487239e6a5fa9f7db72";
    internal const string ResourceRelativePath = "Adventure/Resources/quanzhou-navigation.json.gz";
    internal const int NavigationBytes = 77338;
    internal const double Speed = 4, TickSeconds = .1, MaximumPathLength = 256;
    internal const int MaximumWaypoints = 256;
    internal const int MaximumMovingActors = 32, MaximumTickWaypoints = 16;
    internal const double AnchorX = 125.55599975585938, AnchorZ = 52.40060043334961;
    internal const double ScaleX = .32, ScaleY = -.16, InteractionRadius = 1;
    internal static readonly AdventurePosition NewSpawn = new(GsMap, 1450 * FixedOne, 2805 * FixedOne);
    private const double QuantumReserve = .0001;
    private readonly NavigationMesh _mesh;

    // Original Unity points/model identities remain intact; GS source hints are not
    // used as exact runtime NPC spawn positions. Their semantic pairing is NEW.
    internal static IReadOnlyList<AdventureNavigationNpc> Npcs { get; } = Array.AsReadOnly(new[]
    {
        Npc("yesou", "野叟", 1447, 2800, 24849, 1116, "npc_10045", 74.41600036621094f, 79.4822998046875f, 270),
        Npc("weapons", "武器店老板", 1386, 3002, 24834, 1438, "npc_10069", 54.6072998046875f, 47.74769973754883f, 180),
        Npc("wang-ye-wei", "王业伟", 1569, 2972, 24859, 1461, "npc_10075", 113.73699951171875f, 52.42610168457031f, 180),
        Npc("xia-jie", "夏杰", 1332, 2927, 24836, 1464, "npc_10124", 38.144798278808594f, 59.57590103149414f, 180),
        Npc("li-feng-shou", "李丰收", 1607, 2970, 24860, 1449, "npc_10088", 125.55599975585938f, 52.40060043334961f, 270,
            "GS CreateNpc arguments; npc_search locator instead says 1606,2971")
    });

    private AdventureNavigation(NavigationMesh mesh) => _mesh = mesh;
    private static AdventureNavigationNpc Npc(string key, string name, int x, int y, uint spawn, uint entry,
        string model, float px, float pz, float heading, string evidence = "GS settings/npc_search.ini locator, not exact spawn proof")
    {
        var point = new Vec3(px, 0, pz);
        var projection = Project(new(GsMap, x * FixedOne, y * FixedOne));
        return new(key, name, x, y, spawn, entry, model, point, heading, Distance(point, projection), evidence);
    }

    internal static AdventureNavigation Load(string path)
    {
        byte[] bytes = new byte[NavigationBytes];
        using (var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            if (input.Length != NavigationBytes) throw new InvalidDataException("adventure_navigation_length");
            input.ReadExactly(bytes);
            if (input.ReadByte() != -1) throw new InvalidDataException("adventure_navigation_changed");
        }
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != NavigationSha256)
            throw new InvalidDataException("adventure_navigation_hash");
        using var doc = JsonDocument.Parse(NavigationMesh.DecodePayload(bytes, true));
        var nav = doc.RootElement.GetProperty("navigation");
        var source = nav.GetProperty("source");
        if (doc.RootElement.GetProperty("schemaVersion").GetInt32() != 1 ||
            nav.GetProperty("kind").GetString() != "unity-native-navmesh-v16" ||
            source.GetProperty("commit").GetString() != UnitySourceCommit ||
            source.GetProperty("asset").GetString() != "Assets/NavMeshData/NavMesh_16.asset" ||
            source.GetProperty("scene").GetString() != "Assets/AssetUse/Scene/10025_quanzhou.unity")
            throw new InvalidDataException("adventure_navigation_provenance");
        var mesh = NavigationMesh.FromJson(nav);
        if (!mesh.IsNative || mesh.PolygonCount != 1806) throw new InvalidDataException("adventure_navigation_domain");
        var result = new AdventureNavigation(mesh);
        if (!result.Contains(NewSpawn) || Npcs.Any(n => !mesh.Contains(n.Position.X, n.Position.Z)))
            throw new InvalidDataException("adventure_navigation_required_anchor");
        return result;
    }

    internal static bool ValidFixed(AdventurePosition p) =>
        p.Map == GsMap && p.XQ16 >= -100000L * FixedOne && p.XQ16 <= 100000L * FixedOne &&
        p.YQ16 >= -100000L * FixedOne && p.YQ16 <= 100000L * FixedOne;

    internal static Vec3 Project(AdventurePosition p)
    {
        if (!ValidFixed(p)) throw new ArgumentOutOfRangeException(nameof(p), "adventure_fixed_coordinate");
        return new((float)(AnchorX + ScaleX * ((double)p.XQ16 / FixedOne - 1607)), 0,
            (float)(AnchorZ + ScaleY * ((double)p.YQ16 / FixedOne - 2970)));
    }
    internal static bool TryQuantize(double x, double z, out AdventurePosition point)
    {
        point = default;
        if (!double.IsFinite(x) || !double.IsFinite(z) || Math.Abs(x) > 100000 || Math.Abs(z) > 100000) return false;
        double gx = 1607 + (x - AnchorX) / ScaleX, gy = 2970 + (z - AnchorZ) / ScaleY;
        if (Math.Abs(gx) > 100000 || Math.Abs(gy) > 100000) return false;
        point = new(GsMap, checked((long)Math.Round(gx * FixedOne, MidpointRounding.AwayFromZero)),
            checked((long)Math.Round(gy * FixedOne, MidpointRounding.AwayFromZero)));
        return ValidFixed(point);
    }
    internal static int ScriptInteger(long value) => checked((int)Math.Floor((double)value / FixedOne));
    internal bool Contains(AdventurePosition point) =>
        ValidFixed(point) && _mesh.Contains(Project(point).X, Project(point).Z);
    internal bool ContainsSegment(AdventurePosition from, AdventurePosition to) =>
        ValidFixed(from) && ValidFixed(to) && _mesh.ContainsSegment(Project(from), Project(to));

    internal bool TryPlan(AdventurePosition from, double targetX, double targetZ,
        out AdventureNavigationPlan? plan, out string code)
    {
        plan = null;
        if (!Contains(from)) { code = "movement_origin_not_walkable"; return false; }
        if (!TryQuantize(targetX, targetZ, out var target)) { code = "invalid_destination"; return false; }
        Vec3 destination = Project(target);
        if (!_mesh.Contains(destination.X, destination.Z)) { code = "not_walkable"; return false; }
        var points = _mesh.FindPath(Project(from), destination);
        if (points is null) { code = "no_path"; return false; }
        if (points.Count > MaximumWaypoints) { code = "path_budget"; return false; }
        double length = 0;
        Vec3 current = Project(from);
        foreach (var p in points)
        {
            if (!p.IsFinite || !_mesh.ContainsSegment(current, p)) { code = "path_segment_invalid"; return false; }
            length += Distance(current, p);
            if (length > MaximumPathLength) { code = "path_budget"; return false; }
            current = p;
        }
        plan = new(Array.AsReadOnly(points.ToArray()), destination, length);
        code = ""; return true;
    }

    // Pure single-segment kernel. Budget is supplied by the trusted scheduler only.
    // Quantized final coordinates are checked again; no endpoint snapping crosses walls.
    internal AdventureNavigationStep TryAdvance(AdventurePosition from, Vec3 waypoint, double budget)
    {
        if (!Contains(from) || !waypoint.IsFinite || waypoint.Y != 0 || !double.IsFinite(budget) ||
            budget < 0 || budget > Speed * TickSeconds + 1e-9)
            return new(from, false, false, "invalid_movement_step");
        Vec3 origin = Project(from);
        double length = Distance(origin, waypoint);
        if (length < QuantumReserve) return new(from, false, true, "");
        if (budget <= QuantumReserve) return new(from, false, false, "");
        double permitted = Math.Min(length, budget - QuantumReserve), ratio = permitted / length;
        if (!TryQuantize(origin.X + (waypoint.X - origin.X) * ratio,
            origin.Z + (waypoint.Z - origin.Z) * ratio, out var next))
            return new(from, false, false, "invalid_movement_step");
        Vec3 projected = Project(next);
        if (!_mesh.ContainsSegment(origin, projected) || Distance(origin, projected) > budget + 1e-7)
            return new(from, false, false, "movement_segment_blocked");
        return new(next, next != from, Distance(projected, waypoint) <= QuantumReserve, "");
    }
    internal bool CanContact(AdventurePosition position, string npcKey)
    {
        var npc = Npcs.SingleOrDefault(n => n.Key == npcKey);
        if (npc is null || !Contains(position)) return false;
        Vec3 p = Project(position);
        return Distance(p, npc.Position) <= InteractionRadius && _mesh.ContainsSegment(p, npc.Position);
    }
    internal static double Distance(Vec3 a, Vec3 b) => Math.Sqrt((double)(a.X - b.X) * (a.X - b.X) + (double)(a.Z - b.Z) * (a.Z - b.Z));
}
