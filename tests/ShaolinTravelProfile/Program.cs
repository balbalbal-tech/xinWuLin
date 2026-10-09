using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("usage: ShaolinTravelProfile.Tests ROOT SOURCE_MAPS_PAK FRESH_REPORT");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[2]);
if (File.Exists(report)) throw new InvalidOperationException("fresh_report_required");
int checks = 0;
void Check(bool condition, string name) { checks++; if (!condition) throw new InvalidOperationException("FAIL " + name); }
void Reject(Action action, string name)
{
    try { action(); } catch (InvalidDataException) { Check(true, name); return; }
    throw new InvalidOperationException("FAIL " + name + ": not rejected");
}
string navPath = Path.Combine(root, "server-business/Online", ShaolinTravelProfile.NavigationRelativePath);
var profile = ShaolinTravelProfile.Load(navPath);
var quanzhou = AdventureNavigation.Load(Path.Combine(root, "server-business/Online", AdventureNavigation.ResourceRelativePath));
var arrival = profile.DescribeArrival();
Check(ShaolinTravelProfile.Load(Path.Combine(AppContext.BaseDirectory, ShaolinTravelProfile.NavigationRelativePath)).DescribeArrival() == arrival, "deployed content resource verified");
Check(arrival.GsMap == 204 && arrival.ClientMap == 10007 && arrival.Position.ScriptX == 1501 && arrival.Position.ScriptY == 3328, "original GS destination retained");
Check(arrival.SourceFightState == 1 && arrival.ProfileId == ShaolinTravelProfile.Id && arrival.ProfileRevision == 1, "declared finite profile");
Check(arrival.PresentationPosition.X == (float)71.52800048828125 && arrival.PresentationPosition.Z == (float)47.53469909667969, "NEW projected arrival");
Check(AdventureNavigation.Distance(arrival.PresentationPosition, new(76.06f, 0, 53.53f)) > 7, "not original client teleport207");
Check(AdventureNavigation.Distance(arrival.PresentationPosition, new(78.6f, 0, 54.9f)) > 10, "not converted camp");
Check(profile.Contains(arrival.Position), "NEW arrival inside actual native nav");
Check(!AdventureInitialPolicy.PositionDomain(arrival.Position), "existing map100 cold policy not widened");
Check(profile.TryPlan(arrival.Position, ShaolinTravelProfile.Xuanci.X, ShaolinTravelProfile.Xuanci.Z, out var route, out string code) && code == "" && route is not null, "actual native route to Xuanci");
Check(route!.Waypoints.Count > 0 && route.Length > 0 && route.Length <= 256, "bounded actual route");
AdventurePosition current = arrival.Position;
foreach (var waypoint in route.Waypoints)
{
    Check(ShaolinTravelProfile.TryQuantize(waypoint.X, waypoint.Z, out var next), "route point finite quantization");
    Check(profile.Contains(next), "quantized actual route point walkable");
    Check(profile.ContainsSegment(current, next), "quantized actual route segment walkable");
    current = next;
}
Check(profile.CanContactXuanci(current), "route ends at verified Xuanci contact");
Check(!profile.CanContactXuanci(arrival.Position), "arrival does not grant remote contact");
Check(!profile.CanContactXuanci(new(100, current.XQ16, current.YQ16)), "wrong-map contact denied");
Check(ShaolinTravelProfile.TryQuantize(ShaolinTravelProfile.Xuanci.X + 1.01, ShaolinTravelProfile.Xuanci.Z, out var outside), "range fixture quantized");
Check(!profile.CanContactXuanci(outside), "beyond actual 1m contact denied");
Check(AdventureNavigation.TryQuantize(ShaolinTravelProfile.QuanzhouGuide.X, ShaolinTravelProfile.QuanzhouGuide.Z, out var guide), "source guide quantization");
Check(ShaolinTravelProfile.CanContactQuanzhouGuide(quanzhou, guide), "actual map25 guide in GS100 profile contact");
Check(!ShaolinTravelProfile.CanContactQuanzhouGuide(quanzhou, arrival.Position), "guide cross-map denied");
Check(!ShaolinTravelProfile.CanContactQuanzhouGuide(quanzhou, AdventureNavigation.NewSpawn), "guide remote source denied");

foreach (int wrongMap in new[] { -1, 0, 7, 100, 213, 214, 10007 })
{
    var wrong = arrival.Position with { Map = wrongMap };
    Check(!profile.Contains(wrong) && !profile.CanContactXuanci(wrong), "foreign map domain");
    Check(!profile.TryPlan(wrong, ShaolinTravelProfile.Xuanci.X, ShaolinTravelProfile.Xuanci.Z, out var badPlan, out _) && badPlan is null, "foreign map plan");
    Check(!profile.ContainsSegment(wrong, arrival.Position) && !profile.ContainsSegment(arrival.Position, wrong), "foreign map segment");
    try { ShaolinTravelProfile.Project(wrong); throw new InvalidOperationException("project accepted foreign map"); }
    catch (ArgumentOutOfRangeException) { Check(true, "projection foreign map"); }
}
foreach (long invalid in new[] { long.MinValue, -1, 0, 65535, 100000L * 65536 + 1, long.MaxValue })
{
    Check(!profile.Contains(arrival.Position with { XQ16 = invalid }), "fixed X bounds");
    Check(!profile.Contains(arrival.Position with { YQ16 = invalid }), "fixed Y bounds");
}
foreach (double invalid in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.MaxValue, -double.MaxValue, -100001, 100001 })
{
    Check(!ShaolinTravelProfile.TryQuantize(invalid, 0, out var point) && point == default, "nonfinite or oversized X denied without residue");
    Check(!ShaolinTravelProfile.TryQuantize(0, invalid, out point) && point == default, "nonfinite or oversized Z denied without residue");
    Check(!profile.TryPlan(arrival.Position, invalid, 0, out var plan, out _) && plan is null, "invalid destination denied");
}
Check(ShaolinTravelProfile.TryQuantize(0, 0, out var offMesh) && !profile.Contains(offMesh), "finite coordinate is not navigation permission");
Check(!profile.TryPlan(arrival.Position, 0, 0, out _, out _), "off-mesh endpoint denied");
for (int i = 0; i < 120; i++)
{
    var value = new AdventurePosition(204, 1501L * 65536 + i * 997, 3328L * 65536 + i * 389);
    Vec3 projected = ShaolinTravelProfile.Project(value);
    Check(ShaolinTravelProfile.TryQuantize(projected.X, projected.Z, out var back), "roundtrip quantization");
    Check(AdventureNavigation.Distance(projected, ShaolinTravelProfile.Project(back)) <= 0.00002, "bounded float/Q16 roundtrip");
}
var cold = new ShaolinColdPosition(ShaolinTravelProfile.Id, 1, ShaolinTravelProfile.SemanticSha256, current, 204, current.ScriptX, current.ScriptY);
Check(profile.ValidateColdPosition(cold, out code) && code == "", "value-only cold binding valid");
foreach (var bad in new ShaolinColdPosition?[] { null,
    cold with { ProfileId = "new-quanzhou-gs100-unity10025-v1" }, cold with { ProfileId = null! },
    cold with { ProfileRevision = 0 }, cold with { ProfileRevision = 2 },
    cold with { SemanticSha256 = new string('0', 64) }, cold with { SemanticSha256 = null! },
    cold with { Position = arrival.Position with { Map = 100 } }, cold with { Position = offMesh },
    cold with { ActorMap = 7 }, cold with { ActorX = current.ScriptX + 1 }, cold with { ActorY = current.ScriptY + 1 } })
    Check(!profile.ValidateColdPosition(bad, out code) && code.Length > 0, "cold version/map/derived coordinates fail closed");
string canonicalHash = ShaolinTravelProfile.SemanticSha256;
foreach (string culture in new[] { "en-US", "fr-FR", "tr-TR", "zh-CN" })
{
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
    string json = JsonSerializer.Serialize(cold, new JsonSerializerOptions { WriteIndented = true });
    foreach (string text in new[] { json.Replace("\r\n", "\n"), json.Replace("\r\n", "\n").Replace("\n", "\r\n") })
        Check(profile.ValidateColdPosition(JsonSerializer.Deserialize<ShaolinColdPosition>(text), out _) && ShaolinTravelProfile.SemanticSha256 == canonicalHash, "cold semantic binding independent of culture and line endings");
}
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string temp = Path.Combine(Path.GetTempPath(), "shaolin-profile-negative-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temp);
try
{
    byte[] nav = File.ReadAllBytes(navPath); string path = Path.Combine(temp, "nav.gz");
    File.WriteAllBytes(path, nav[..^1]); Reject(() => ShaolinTravelProfile.Load(path), "truncated binary rejected");
    File.WriteAllBytes(path, nav.Concat(new byte[] { 0 }).ToArray()); Reject(() => ShaolinTravelProfile.Load(path), "extra binary byte rejected");
    nav[nav.Length / 2] ^= 1; File.WriteAllBytes(path, nav); Reject(() => ShaolinTravelProfile.Load(path), "same-size binary tampering rejected");
}
finally { Directory.Delete(temp, true); }
using var catalog = TransferWorldCatalog.Load(Path.GetFullPath(args[1]), new[] { 204 });
var world = catalog.SnapshotAvailability().Single(x => x.Map == 204);
Check(world.Status == "held" && world.Stem == "中原一区\\少林" && world.Resource is not null, "original GS204 world held in exact maps_s package");
// Holding opaque regions does NOT enable a map, prove original collision, or authorize a transfer.
var result = new { passed = true, checks, originalGsExecuted = false, runtimeHostTransfer = false,
    quest283Registered = false, coldStoreMigrationImplemented = false, semanticProfile = ShaolinTravelProfile.Id,
    semanticSha256 = canonicalHash, binaryNavSha256 = ShaolinTravelProfile.NavigationBinarySha256,
    arrivalGs = new[] { 204, 1501, 3328 }, arrivalUnity = new[] { arrival.PresentationPosition.X, arrival.PresentationPosition.Z },
    nativeRouteWaypoints = route.Waypoints.Count, nativeRouteLength = route.Length, sourceGsWorld = world,
    assertionsScope = "Actual native navigation and value-only recovery contract; no owner/session authority, persistence or live travel" };
Directory.CreateDirectory(Path.GetDirectoryName(report)!);
File.WriteAllText(report, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n");
Console.WriteLine($"PASS: {checks} Shaolin profile/source/native-navigation/recovery-contract assertions; live transfer disabled");
