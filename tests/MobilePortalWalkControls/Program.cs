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
    var control = new MobilePortalWalkControl();
    Check(control.Read(client, map).Status == MobilePortalWalkStatus.Ready, $"map{mapId} initially idle without movement");
    Check(!control.TryStart(client, map) && control.Read(client, map).Status == MobilePortalWalkStatus.Rejected,
        "missing negotiation shows failed attempt with retry");
    Field("_multiCornerPathAccepted", true);
    Check(control.TryStart(client, map), "explicit retry starts actual nav route");
    var first = path.ActiveOperation!;
    Check(control.Read(client, map) is { Status: MobilePortalWalkStatus.Walking, CanStart: false } walking && ReferenceEquals(walking.Operation, first),
        "walking state carries exact existing operation and disables redundant start");
    long queued = client.NoPendingProofBarriers;
    Check(control.TryStart(client, map) && ReferenceEquals(path.ActiveOperation, first) && client.NoPendingProofBarriers == queued,
        "duplicate start does not replace operation or queue movement");
    for (int i = 0; i < 20; i++) control.Read(client, map);
    Check(ReferenceEquals(path.ActiveOperation, first) && client.NoPendingProofBarriers == queued,
        "status polling never sends or advances movement");
    Check(control.TryCancel(client, map, first) && path.ActiveOperation is null && control.Read(client, map).Status == MobilePortalWalkStatus.Cancelled,
        "explicit cancel stops exact owned route and exposes retry");
    long stopped = client.NoPendingProofBarriers;
    Check(!control.TryCancel(client, map, first) && stopped == client.NoPendingProofBarriers,
        "duplicate cancel never queues another stop");
    Check(control.TryStart(client, map) && path.ActiveOperation is { } next && !ReferenceEquals(next, first),
        "retry only after explicit new start creates fresh operation");
    var second = path.ActiveOperation!;
    Check(!control.TryCancel(client, map, first) && ReferenceEquals(path.ActiveOperation, second),
        "stale cancel token cannot stop new portal retry");
    Check(client.RequestRepeatedPath(new(origin.X + .5f, 0, origin.Z)), "manual route replaces portal route");
    var manual = path.ActiveOperation;
    Check(manual is not null && control.Read(client, map).Status == MobilePortalWalkStatus.Interrupted,
        "replacement movement is not reported as portal walking");
    queued = client.NoPendingProofBarriers;
    Check(!control.TryCancel(client, map, second) && ReferenceEquals(path.ActiveOperation, manual) && client.NoPendingProofBarriers == queued,
        "stale cancellation leaves replacement ground or NPC operation untouched");
    Check(control.TryStart(client, map), "explicit portal retry may replace manual route");
    var third = path.ActiveOperation!;
    Check(!control.TryCancel(client, map with { ScopeEpoch = 999 }, third) && ReferenceEquals(path.ActiveOperation, third),
        "stale map cancellation cannot stop current operation");
    Field("<Phase>k__BackingField", MobileBootstrapPhase.AwaitingEnter);
    Check(control.Read(client, map).Status == MobilePortalWalkStatus.Unavailable && !control.TryCancel(client, map, third),
        "map transition makes controls unavailable without stopping another owner");
    Field("<Phase>k__BackingField", MobileBootstrapPhase.InMap);
    path.StopForDeath();
    Check(control.Read(client, map).Status == MobilePortalWalkStatus.Interrupted && !control.TryCancel(client, map, third),
        "death invalidates active operation and old cancel token");
    Check(control.TryStart(client, map), "explicit live synthetic retry after interruption");
    for (int i = 0; i < 2048 && path.ActiveOperation is not null; i++) client.AdvanceRepeated(.125);
    var arrived = control.Read(client, map);
    Check(arrived.Status == MobilePortalWalkStatus.Arrived && arrived.Operation is null && arrived.CanStart,
        "natural local endpoint shows arrival without claiming server transfer");
    Check(path.Motion.Position == new Vector3f((float)portal.X, 0, (float)portal.Z), "arrival remains exact source portal not destination spawn");
    queued = client.NoPendingProofBarriers;
    for (int i = 0; i < 20; i++) control.Read(client, map);
    Check(path.ActiveOperation is null && client.NoPendingProofBarriers == queued, "arrival observations never auto-chain or retry");
    Check(control.TryStart(client, map) && control.Read(client, map).Status == MobilePortalWalkStatus.Arrived,
        "zero-length explicit retry remains completed, never exposes invalid cancel token");
    var replacement = new MobileRepeatedPathState(hero, origin, new(0, 0, 1), enableMultiCornerPath: true);
    replacement.SetNavigation(MobileOnePathState.LoadNavigation(Path.Combine(root, map.Definition.NavigationRelativePath), map.Definition));
    replacement.Install(new(2, 2, 4)); replacement.DrainActions(); replacement.AcknowledgmentQueued();
    Field("<RepeatedPath>k__BackingField", replacement);
    Check(control.Read(client, map).Status == MobilePortalWalkStatus.Ready && !control.TryCancel(client, map, third),
        "replaced predictor is never mistaken for old route");
    Check(control.TryStart(client, map), "fresh path accepts only explicit new start");
    var final = replacement.ActiveOperation!;
    Field("_worldOwner", null);
    Check(control.Read(client, map).Status == MobilePortalWalkStatus.Unavailable && !control.TryCancel(client, map, final),
        "retired world owner rejects retained guide cancellation");
    replacement.Retire();
    Check(!control.TryStart(client, map) && !control.TryCancel(client, map, final), "retired owner never resumes or cancels");
}
Console.WriteLine($"PORTAL_WALK_CONTROLS_FINALPASS {checks}; synthetic facade and loopback writes, real navigation assets; no live Host or Godot UI claim.");
