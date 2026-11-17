using Jianxia2.MobileMetric;
using Jianxia2.Shared;

if (args.Length != 1) throw new ArgumentException("repository root required");
string root = Path.GetFullPath(args[0]);
int checks = 0;
void Check(bool value, string label)
{
    if (!value) throw new InvalidDataException("portal_component_" + label);
    checks++;
    Console.WriteLine("PASS " + label);
}
void Reject(string label, Action action)
{
    try { action(); }
    catch (InvalidDataException) { Check(true, label); return; }
    throw new InvalidDataException("portal_component_expected_rejection_" + label);
}

var eastMap = MobileMapDefinition.Resolve(25, portalTravel: true);
var westMap = MobileMapDefinition.Resolve(8, portalTravel: true);
var eastPortal = MobileWalkPortal.ForMap(25);
var westPortal = MobileWalkPortal.ForMap(8);
Check(eastPortal.SourceMapId == 25 && eastPortal.TargetMapId == 8 && eastPortal.SpawnId == 283 &&
      eastPortal.PrototypeId == 1165 && eastPortal.TeleportPointId == 115 &&
      eastPortal.X == 30.767099380493164 && eastPortal.Z == 79.61900329589844 &&
      eastPortal.TargetX == 67.41000366210938 && eastPortal.TargetZ == 7.599999904632568,
    "map25_to_map8_pinned_portal_and_arrival");
Check(westPortal.SourceMapId == 8 && westPortal.TargetMapId == 25 && westPortal.SpawnId == 234 &&
      westPortal.PrototypeId == 1117 && westPortal.TeleportPointId == 163 &&
      westPortal.X == 71.30400085449219 && westPortal.Z == 4.706500053405762 &&
      westPortal.TargetX == 32.959999084472656 && westPortal.TargetZ == 75.0199966430664,
    "map8_to_map25_pinned_portal_and_arrival");
Check(eastPortal.TargetMapId == westPortal.SourceMapId && westPortal.TargetMapId == eastPortal.SourceMapId,
    "reciprocal_map_pair");
Check(eastMap.ResourceMapId == 10025 && eastMap.SceneIdentity == "Assets/AssetUse/Scene/10025_quanzhou.unity" &&
      westMap.ResourceMapId == 10008 && westMap.SceneIdentity == "Assets/AssetUse/Scene/10008_quanzhoufuxi.unity",
    "distinct_destination_scene_identities");

string eastPath = Path.Combine(root, "client/assets/maps/10025_quanzhou/navigation.json.gz");
string westPath = Path.Combine(root, "client/assets/maps/10008_quanzhoufuxi/navigation.json.gz");
var eastNavigation = MetricNavigation.Load(eastPath, eastMap);
var westNavigation = MetricNavigation.Load(westPath, westMap);
Check(eastNavigation.Map == eastMap && westNavigation.Map == westMap, "both_map_navigation_payloads_load");
Check(eastNavigation.Contains(new(eastPortal.X, eastPortal.Z)) && westNavigation.Contains(new(eastPortal.TargetX, eastPortal.TargetZ)),
    "map25_exit_and_map8_arrival_are_navigable");
Check(westNavigation.Contains(new(westPortal.X, westPortal.Z)) && eastNavigation.Contains(new(westPortal.TargetX, westPortal.TargetZ)),
    "map8_exit_and_map25_arrival_are_navigable");

bool RouteExists(MetricNavigation navigation, MobileMapDefinition map, MobileWalkPortal portal)
    => navigation.TryPlan(new(map.SpawnX, map.SpawnZ), new(portal.X, portal.Z), out var route, out _) &&
       route is not null && route.Destination == new MetricPoint((float)portal.X, (float)portal.Z);
Check(RouteExists(eastNavigation, eastMap, eastPortal), "map25_spawn_to_exit_route");
Check(RouteExists(westNavigation, westMap, westPortal), "map8_spawn_to_exit_route");

byte[] westPayload = File.ReadAllBytes(westPath);
Reject("wrong_map_navigation_is_rejected", () => MetricNavigation.LoadSnapshot(westPayload, compressed: true, eastMap));
byte[] eastPayload = File.ReadAllBytes(eastPath);
Reject("wrong_map_navigation_is_rejected_in_reverse", () => MetricNavigation.LoadSnapshot(eastPayload, compressed: true, westMap));
Reject("malformed_navigation_is_rejected", () => MetricNavigation.LoadSnapshot(new byte[] { 0x1f, 0x8b, 0, 1 }, compressed: true, westMap));
Check(eastNavigation.Map.MobileMapId == 25 && westNavigation.Map.MobileMapId == 8,
    "failed_load_does_not_mutate_admitted_navigation");

Console.WriteLine($"PASS MOBILE_PORTAL_ROUTE_COMPONENTS {checks}");
