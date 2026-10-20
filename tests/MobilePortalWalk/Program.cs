using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;

int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
string root = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();
foreach (uint mapId in new uint[] {25, 8})
{
    using var client = new MobileBootstrapClient(requireGodotPresentation: true, enableRepeatedPath: true,
        enableNativeClock: true, enableOrdinaryCreature: true, enableEquipmentCrossMap: true, enableMultiCornerPath: true);
    using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
    var accepted = listener.AcceptTcpClientAsync();
    Check(client.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port).GetAwaiter().GetResult(), "loopback connected");
    using var peer = accepted.GetAwaiter().GetResult();
    void Field(string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(client, value);
    var hero = ObjGuid.Create(42, 11); var instance = InstGuid.Create(1, checked((ushort)mapId), 1);
    var portal = MobileWalkPortal.ForMap(mapId);
    var opposite = MobileWalkPortal.ForMap(portal.TargetMapId);
    var origin = new Vector3f((float)opposite.TargetX, 0, (float)opposite.TargetZ);
    var map = new MobileMapPresentation(client.InstanceId, client.ConnectionGeneration, client.ScopeEpoch, hero, instance, origin) { PortalTravel = true };
    Field("<Phase>k__BackingField", MobileBootstrapPhase.InMap);
    Field("<EnteredMap>k__BackingField", new PlayerEnterMap(hero, instance, origin, new(0, 0, 1)));
    Field("<Presentation>k__BackingField", new MobileBootstrapSnapshot(map, true, new MobileHeroPresentation(hero, instance, origin, 1011, "fixture", 1, 100, 100, 0, false), new Dictionary<ObjGuid, MobileNpcPresentation>()));
    var ownerType = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
    Field("_worldOwner", Activator.CreateInstance(ownerType, client.InstanceId, 0L, 0L, hero));
    var body = new HeroCreateBody();
    ((Dictionary<ObjGuid, CreateObjectMessage>)typeof(MobileBootstrapClient).GetField("_objects", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(client)!).Add(hero, new(hero, body));
    var path = new MobileRepeatedPathState(hero, origin, new(0, 0, 1), enableMultiCornerPath: true);
    path.SetNavigation(MobileOnePathState.LoadNavigation(Path.Combine(root, map.Definition.NavigationRelativePath), map.Definition));
    path.Install(new(1, 1, 4)); path.DrainActions(); path.AcknowledgmentQueued();
    Field("<RepeatedPath>k__BackingField", path);
    Check(!client.RequestWalkToCurrentPortal(map), $"map{mapId} rejects missing negotiated multicorner");
    Field("_multiCornerPathAccepted", true);
    body.Unit.IsDead = true;
    Check(!client.RequestWalkToCurrentPortal(map), "dead hero rejects explicit portal command");
    body.Unit.IsDead = false;
    Field("<Phase>k__BackingField", MobileBootstrapPhase.AwaitingEnter);
    Check(!client.RequestWalkToCurrentPortal(map), "transition phase rejects portal command");
    Field("<Phase>k__BackingField", MobileBootstrapPhase.InMap);
    Check(!client.RequestWalkToCurrentPortal(map with { ScopeEpoch = 999 }), $"map{mapId} rejects stale guide owner");
    Check(client.RequestWalkToCurrentPortal(map), $"map{mapId} exact source portal actual nav route accepted");
    var old = path.ActiveOperation;
    Check(old is not null, "one active path operation");
    Check(!client.RequestRepeatedPath(new(-99999, 0, -99999)) && ReferenceEquals(old, path.ActiveOperation), "unreachable request never fakes route or replaces valid operation");
    Check(client.RequestRepeatedPath(origin) && !ReferenceEquals(old, path.ActiveOperation), "explicit manual path replaces portal ownership");
    Check(client.RequestWalkToCurrentPortal(map), "new explicit click admits another one-shot path");
    old = path.ActiveOperation;
    path.StopForDeath();
    Check(path.ActiveOperation is null && !path.TryComplete(old!), "death cancels operation and late completion cannot restart");
    Check(client.RequestWalkToCurrentPortal(map), "explicit request in live synthetic owner uses fresh operation");
    for (int i=0; i<2048 && path.ActiveOperation is not null; i++) client.AdvanceRepeated(.125);
    Check(path.ActiveOperation is null && path.Motion.Position == new Vector3f((float)portal.X, 0, (float)portal.Z), "natural completion reaches exact source endpoint without teleporting to target spawn");
    client.AdvanceRepeated(.125);
    Check(path.ActiveOperation is null, "no chained travel after arrival");
    Field("_worldOwner", null);
    Check(!client.RequestWalkToCurrentPortal(map), "retired owner rejects retained guide click");
    path.Retire();
    Check(!client.RequestWalkToCurrentPortal(map), "retired path cannot resume");
}
Console.WriteLine($"PORTAL_WALK_FINALPASS {checks}; synthetic facade and loopback writes, real navigation assets; no live Host or Godot UI claim.");
