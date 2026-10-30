using System.Text.Json;
using XinWuLin.All31ManualLevel.Persistence;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;

// QA-only existing friend-assembly startup: legitimate internal fresh Career1 factory; public Host loop, no synthetic peer/client frames.
// Client/Main owner alone starts this process and its one real Main, under the runtime lock.
if (args.Length != 5) throw new ArgumentException("stage maps fresh-save port duration-seconds");
string stage = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), fresh = Path.GetFullPath(args[2]);
int port = int.Parse(args[3]), duration = int.Parse(args[4]);
if (port < 1024 || port > 65535 || duration < 10 || duration > 300) throw new ArgumentException("bounded port/duration required");
if (Directory.Exists(fresh) || File.Exists(fresh)) throw new InvalidOperationException("fresh_path_required_no_reset_or_open");
var catalog = NewConfiguredWorldCatalog.Load(Path.Combine(stage, "config/configured-world/maps.NEW168-170.v1.json"), maps,
    NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest, true);
if (catalog.PlayableMaps.Count != 31) throw new InvalidDataException("actual_31_map_catalog_required");
catalog.RequirePlayable(1);
var population = NewConfiguredPopulationCatalog.Load(Path.Combine(stage, "config/new-configured-world/population.packed.v1.json"), true);
var startup=NewDefaultGenericQuestStartup.Load(Path.Combine(stage,"config/new-configured-world"),Path.Combine(stage,"config/new-configured-world/npc-readonly-source.v1.json.gz"));
var npcs=startup.NpcSource;
File.WriteAllText(Path.Combine(Path.GetDirectoryName(fresh)!,"client/retaliation-observer-policy.json"),JsonSerializer.Serialize(new{NewConfiguredOrdinaryRetaliationPolicy.Current.CooldownMilliseconds,NewConfiguredOrdinaryRetaliationPolicy.Current.MaximumRange}));
if(startup.Identity==startup.Binding.Identity||startup.Identity!=startup.KillBinding.Identity)throw new InvalidDataException("full_composite_not_child_identity_required");
_ = startup.KillBinding.Get(1205);
if(!ReferenceEquals(startup.Binding.Deployment,startup.KillBinding.Deployment))throw new InvalidDataException("full_deployment_shared_instance_required");
File.WriteAllText(Path.Combine(Path.GetDirectoryName(fresh)!,"composite-identity.json"),JsonSerializer.Serialize(new{full=startup.Identity,talk=startup.Binding.Identity,kill=startup.KillBinding.Identity,sharedDeployment=true}));
var originals = population.AllEntities.Where(e => e.IsPortal).Select(e => new NewConfiguredPortal(
    "NEW-source-portal:" + e.ClientMapId + ":" + e.SourceId, e.ClientMapId, e.SourceId, e.PrototypeId, e.Name,
    e.X, e.Z, e.DestinationMapId ?? 0, e.ArrivalPointId ?? 0, e.ArrivalX ?? 0, e.ArrivalZ ?? 0,
    "NEW-worlddb-retained-portal-link-v1", e.SourceMapType, e.DestinationMapType ?? 1));
var travel = new NewConfiguredWorldTravel(catalog, originals, true);
using var save = new NewConfiguredManualLevelWorldSave(fresh, catalog, 1,
    Path.Combine(stage, "config/new-configured-world/quest1201-new-policy.v1.json"),
    Path.Combine(stage, "config/new-configured-world/all31-monster-registry.v1.json"), population.IdentitySha256, npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(1));
using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(duration));
Console.CancelKeyPress += (_, e) => { e.Cancel = true; stop.Cancel(); };
string stopFile = Path.Combine(fresh, "host.stop");
var host = NewConfiguredWorldHost.RunAsync(port, catalog, population, travel, save, stop.Token, npcs, false, true);
// RunAsync binds/listens synchronously before its first incomplete accept await. Never probe the socket:
// a probe would create another peer/session and pollute this single-Main experiment.
if (host.IsCompleted) { await host; throw new InvalidOperationException("host_stopped_before_ready"); }
string ready = JsonSerializer.Serialize(new {
    mode = "QA-public-host-api-fresh-normal-schema12-Career1-map1-real31", address = "127.0.0.1", port, map = 1, freshSave = fresh,
    aggregateDirectory = Path.Combine(fresh, "aggregate"),
    tokenPath = Path.Combine(fresh, NewConfiguredManualLevelWorldSave.TokenFile), stopFile,
    catalogSha256 = catalog.IdentitySha256, populationSha256 = population.IdentitySha256,
    npcSha256 = npcs.IdentitySha256, policySha256 = save.Policy.Sha256,
    fullCompositeIdentity=startup.Identity,talkChildIdentity=startup.Binding.Identity,killChildIdentity=startup.KillBinding.Identity,
    inventoryRead = true, fieldMode = false, durationSeconds = duration
});
File.WriteAllText(Path.Combine(fresh, "host-ready.json"), ready);
Console.WriteLine("MAIN_HOST_READY " + ready); Console.Out.Flush();
try {
    while (!host.IsCompleted && !stop.IsCancellationRequested && !File.Exists(stopFile))
        await Task.Delay(100);
} finally {
    stop.Cancel();
    await host;
}
Console.WriteLine("MAIN_HOST_STOPPED root_preserved_for_read_only_audit");
