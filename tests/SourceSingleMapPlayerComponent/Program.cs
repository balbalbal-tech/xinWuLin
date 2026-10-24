using System.Collections;
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Client.Networking;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using Jianxia2.SourceMapDefinitions;
using LegacyPacket = Jianxia2.Shared.Packet;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

// No await in the owner thread: the real repeated predictor, Pump, requests and retirement stay on one thread.
if (args.Length != 9) throw new ArgumentException("definitions config navigation maps script-data projection scratch result envelope");
string clockMode = Environment.GetEnvironmentVariable("E1_COMPONENT_CLOCK") ?? "wallclock";
if(clockMode is not ("wallclock" or "fixed-dt-56ms"))throw new ArgumentException("unsupported_component_clock");
var controlledClock = clockMode=="fixed-dt-56ms" ? new ComponentClock() : null;
TimeProvider hostClock = controlledClock ?? (TimeProvider)TimeProvider.System;
Func<long>? clientMonotonic = controlledClock is null ? null : () => controlledClock.Milliseconds;
Func<long>? clientUnix = controlledClock is null ? null : () => controlledClock.GetUtcNow().ToUnixTimeMilliseconds();
int checks = 0; var findings = new List<string>(); var refusals = new List<string>(); var observations = new List<object>();
void Check(bool value, string label) { if (!value) throw new InvalidDataException("failed:" + label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string label)
{
    try { action(); }
    catch (Exception e) when (e is InvalidDataException or ArgumentException or InvalidOperationException or IOException)
    { refusals.Add(label); Check(true, label); return; }
    throw new InvalidDataException("accepted:" + label);
}
string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
byte[] Read(string path, int maximum)
{
    using var file = File.OpenRead(path);
    if (file.Length is < 1 || file.Length > maximum) throw new InvalidDataException("input_budget");
    byte[] bytes = new byte[(int)file.Length]; file.ReadExactly(bytes);
    if (file.ReadByte() != -1) throw new InvalidDataException("input_changed"); return bytes;
}
var definitions = SourceMapDefinitionCompiler.Compile(new(
    Read(Path.Combine(args[0], "raw/maps__map_list.ini"), 16000000), Read(Path.Combine(args[0], "raw/servercfg.ini"), 16000000),
    Read(Path.Combine(args[0], "raw/maps__worldset_1.ini"), 16000000), Read(Path.Combine(args[0], "effective-map-catalog.json"), 16000000)));
byte[] config = Read(args[1], 32768), navigationBytes = Read(args[2], 64 * 1024 * 1024), maps = Read(args[3], 27162910);
var prepared = SourceSingleMapStartup.Prepare(config, Sha(config), definitions, navigationBytes, maps);
var population = SourceSingleMapPopulationPreparation.Prepare(prepared, definitions, args[8], Sha(Read(args[8], 65536)));
var startup = SourceSingleMapStartup.Load(prepared, prepared.Plan.Identity, population, population.Identity);
var identity = SourceSingleMapPlayerContract.Create(startup.Plan.Identity, population.Identity.PreparationSha256);
using var projectionDocument = JsonDocument.Parse(Read(args[5], 32768));
var projection = projectionDocument.RootElement.GetProperty("projection").Deserialize<MobileBootstrapProjection>(new JsonSerializerOptions(JsonSerializerDefaults.Web))
    ?? throw new InvalidDataException("projection");
string scratch = Path.GetFullPath(args[6]); Directory.CreateDirectory(scratch);
string Fresh(string label) => Path.Combine(scratch, label + "-" + Guid.NewGuid().ToString("N"));
BusinessServerOptions Options(string save, bool component = true) => new(args[4], save, args[3], Port: 0,
    MobileBootstrap: new(projection, MobileMapId: startup.Plan.Definition.MobileMapId, SingleMap: startup, SingleMapPlayer: component ? identity : null));
MobileBootstrapClient NewClient(SourceSingleMapPlayerIdentity? peerIdentity = null) => new(monotonicMilliseconds:clientMonotonic,unixMilliseconds:clientUnix,singleMapPlan: startup.Plan,
    singleMapPlayerIdentity: peerIdentity ?? identity, singleMapNavigation: navigationBytes);
Check(startup.Plan.Definition.MobileMapId is 9 or 25, "one_real_reviewed_map");
Check(startup.Plan.Definition.IsSingleMapDomain && !MobileMapDefinition.Default.IsSingleMapDomain && !MobileMapDefinition.Resolve(8).IsSingleMapDomain && !MobileMapDefinition.Resolve(25,true).IsSingleMapDomain && !MobileMapDefinition.ResolveOfflineCandidate(9).IsSingleMapDomain,"strict_compiler_marker_does_not_widen_old_definitions");

Reject(() => MobileMapDefinition.Resolve(9), "old_global_registry_still_refuses_map9");
Reject(() => { using var client = new MobileBootstrapClient(singleMapPlan: startup.Plan); }, "partial_prepared_profile_refused");
Reject(() => { using var client = new MobileBootstrapClient(singleMapPlan: startup.Plan, singleMapPlayerIdentity: identity with { Domain = identity.Domain with { PlanSha256 = new string('0',64) } }, singleMapNavigation: navigationBytes); }, "client_domain_mismatch_refused");
byte[] badNav = (byte[])navigationBytes.Clone(); badNav[0] ^= 1;
Reject(() => { using var client = new MobileBootstrapClient(singleMapPlan: startup.Plan, singleMapPlayerIdentity: identity, singleMapNavigation: badNav); }, "client_navigation_pin_mismatch_refused");
Reject(() => { using var client = new MobileBootstrapClient(singleMapPlan: startup.Plan, singleMapPlayerIdentity: identity, singleMapNavigation: navigationBytes, enableMultiCornerPath: true); }, "client_multicorner_mix_refused");
Reject(() => { using var client = new MobileBootstrapClient(singleMapPlan: startup.Plan, singleMapPlayerIdentity: identity, singleMapNavigation: navigationBytes, fixedTaskAdapter: new SourceFixedTaskAdapterIdentity(1, "isolated-negative", "", "", null!, null!)); }, "client_fixed_task_mix_refused");
using (var connectionProbe = NewClient()) Reject(() => connectionProbe.ConnectAsync("127.0.0.1", 1).GetAwaiter().GetResult(), "component_cannot_open_tcp");
var missingStartupOptions = Options(Fresh("missing-single-map"));
missingStartupOptions = missingStartupOptions with { MobileBootstrap = missingStartupOptions.MobileBootstrap! with { SingleMap = null } };
Reject(() => { using var invalid = BusinessServer.CreateUninitialized(missingStartupOptions,hostClock); }, "player_identity_without_single_map_startup_refused");
Check(!Directory.Exists(missingStartupOptions.SaveDirectory), "missing_startup_refusal_precedes_save_side_effect");
// Initialization-only remains a separate profile and cannot acquire a stream.
using (var initialization = BusinessServer.CreateUninitialized(Options(Fresh("initialization-only"), false),hostClock))
{
    var initHost = initialization.Initialize(); var denied = BoundedDuplex.Pair();
    try { Reject(() => initHost.AttachOwnedStreamAsync(denied.A).WaitAsync(TimeSpan.FromSeconds(5)).GetAwaiter().GetResult(), "integrated_initialization_profile_transport_throws"); Check(denied.A.Closed, "initialization_profile_transport_refused"); }
    finally { denied.A.Dispose(); denied.B.Dispose(); initHost.DisposeAsync().AsTask().GetAwaiter().GetResult(); }
}
string save = Fresh("component"); using var startupScope = BusinessServer.CreateUninitialized(Options(save),hostClock);
var host = startupScope.Initialize();
Reject(() => host.StartAsync().GetAwaiter().GetResult(), "component_listener_start_refused");
var owners = new Dictionary<uint, (NewMobileRuntimeRegistry Registry, NewMobileRuntimeHandle Handle)>();
host.BeforeMobilePlayerPublishForTest = (registry, handle) => owners[uint.Parse(handle.Input.CharacterId)] = (registry, handle);
void PollHost() { controlledClock?.Advance(); host.PollMobileBootstrapOnce(); }
object Gate() => typeof(BusinessServer).GetField("_gate", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(host)!;
int TypedLeases()
{
    lock (Gate())
    {
        var states = (IDictionary)typeof(BusinessServer).GetField("_mobileTypedStates", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(host)!;
        return states.Values.Cast<object>().Count(state => state.GetType().GetField("Lease", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(state) is not null);
    }
}
void FinishSession(Task task)
{
    long limit=Environment.TickCount64+15000;
    while(!task.IsCompleted && Environment.TickCount64<limit) { PollHost(); Thread.Sleep(1); }
    task.WaitAsync(TimeSpan.FromSeconds(1)).GetAwaiter().GetResult();
}
T RawCall<T>(GameConnection raw, ushort opcode, Versioned request, ushort response) where T : Versioned
{
    string id = Guid.NewGuid().ToString("N"); raw.SendAsync(opcode, request with { RequestId = id }).GetAwaiter().GetResult();
    long limit = Environment.TickCount64 + 20000;
    while (Environment.TickCount64 < limit)
    {
        PollHost();
        while (raw.TakeIncoming(out var packet) == ReceiveQueueStatus.Packet)
            if (packet!.Opcode == response) { var value = WireJson.Decode<T>(packet.Payload); if (value.RequestId == id) return value; }
        if (!raw.Connected) throw new InvalidDataException("raw_connection_closed:" + raw.CloseReason); Thread.Sleep(1);
    }
    throw new TimeoutException("raw_control_timeout:" + opcode);
}
// This raw negative probe injects no identity. Positive lifecycle below uses the actual facade exclusively.
{
    var pair = BoundedDuplex.Pair(); Task session = host.AttachOwnedStreamAsync(pair.A); using var raw = new GameConnection(); raw.AttachOwnedStream(pair.B);
    var unauthenticated = RawCall<ActionResult>(raw, Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }, Op.Result);
    Check(!unauthenticated.Success && unauthenticated.Error == "authentication_required", "transport_grants_no_authentication");
    raw.Disconnect(); FinishSession(session);
}
byte[] clientNavigationSource = (byte[])navigationBytes.Clone();
using var clientOwner = new MobileBootstrapClient(monotonicMilliseconds:clientMonotonic,unixMilliseconds:clientUnix,singleMapPlan: startup.Plan, singleMapPlayerIdentity: identity, singleMapNavigation: clientNavigationSource);
Array.Fill(clientNavigationSource, (byte)0); // Actual entry/movement below must use the retained validated snapshot.
MobileBootstrapClient client = clientOwner;
Task? connectedSession = null; (BoundedDuplex A, BoundedDuplex B) connection = default;
uint character = 0; long lastPump = Stopwatch.GetTimestamp(); bool entryVerified = false;
bool traceMovement = false; var movementTrace = new List<object>(); long movementTraceOrigin=0;
long CoreFrame() { var core=typeof(BusinessServer).GetField("_mobileCore", BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host)!;return (long)core.GetType().GetProperty("Frame")!.GetValue(core)!; }
void Attach()
{
    connection = BoundedDuplex.Pair(); connectedSession = host.AttachOwnedStreamAsync(connection.A); client.AttachOwnedStream(connection.B);
    lastPump = Stopwatch.GetTimestamp(); Check(client.Phase == MobileBootstrapPhase.Connected && !client.SingleMapPlayerAccepted, "fresh_owned_stream_is_unauthenticated");
}
void Step(bool allowClosed = false)
{
    long frameBefore=traceMovement?CoreFrame():0;
    PollHost(); client.Pump();
    long now = Stopwatch.GetTimestamp(); double seconds = controlledClock is null ? Stopwatch.GetElapsedTime(lastPump, now).TotalSeconds : .056; lastPump = now;
    if (client.Phase == MobileBootstrapPhase.InMap) client.AdvanceRepeated(seconds);
    if(traceMovement) { var actual=Actual(); movementTrace.Add(new{clockMode,simulatedMilliseconds=controlledClock?.Milliseconds,wallElapsed=Stopwatch.GetElapsedTime(movementTraceOrigin,now).TotalSeconds,renderDelta=seconds,frameBefore,frameAfter=CoreFrame(),server=actual.Snapshot.State.Position,serverMoving=actual.Snapshot.State.Moving,queue=actual.Queue,client=client.RepeatedPath!.Motion}); }
    if (!allowClosed && client.Phase is MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected)
        throw new InvalidDataException("client_failed:" + client.Phase + ":" + client.Failure + ":" + host.MobileAdmissionDiagnostics);
}
void Until(Func<bool> ready, string label, bool allowClosed = false, int seconds = 20)
{
    long limit = Environment.TickCount64 + seconds * 1000;
    while (true)
    {
        Step(allowClosed); if (ready()) return;
        if (Environment.TickCount64 >= limit) throw new TimeoutException(label + ":" + client.Phase + ":" + client.Failure + ":" + host.MobileAdmissionDiagnostics);
        Thread.Sleep(1);
    }
}
T Call<T>(ushort opcode, Versioned request) where T : Versioned
{
    string id = client.SendControl(opcode, request); T? value = null;
    Until(() => { while (client.ControlReplies.TryDequeue(out var reply)) if (reply.RequestId == id) value = (T)reply.Value; return value is not null; }, "control:" + opcode);
    return value!;
}
(NewMobileMetricSnapshot Snapshot, NewMobileMetricQueueInspection Queue, NewMobilePlayerBackingInspection Backing) Actual()
{
    lock (Gate()) { var held = owners[character]; return (held.Registry.CaptureMetric(held.Handle), held.Registry.InspectMetricQueue(held.Handle), held.Registry.InspectPlayerBacking(held.Handle)); }
}
NewMobileCurrentSourcePoint TypedSourcePoint()
{
    lock (Gate())
    {
        var states = (IDictionary)typeof(BusinessServer).GetField("_mobileTypedStates", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(host)!;
        var lease = states.Values.Cast<object>().Select(state => state.GetType().GetField("Lease", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(state)).Single(value => value is not null)!;
        var reader = (NewMobileRuntimeRegistry.SourcePointReader)lease.GetType().GetField("Reader", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(lease)!;
        return reader.Capture();
    }
}
void CheckSourceRoundTrip(bool initial)
{
    var point = TypedSourcePoint(); var map = startup.Plan.Definition; var source = point.ComputedPoint;
    Check(ReferenceEquals(source.Projection.World.Map,map) && ReferenceEquals(source.Projection.World.Navigation,prepared.Navigation), "typed_reader_exact_prepared_world_and_navigation");
    Check(source.Projection.AnchorScriptX==map.BusinessAnchorGsX && source.Projection.AnchorScriptY==map.BusinessAnchorGsY && source.Projection.MetricAnchor==new MetricPoint(map.BusinessAnchorX,map.BusinessAnchorZ), "source_point_uses_compiled_fresh_entry_not_legacy_anchor");
    var roundTrip = new MetricPoint(map.BusinessAnchorX+(source.ClassifiedNativeX-map.BusinessAnchorGsX*32)/32d*MetricProjection.MetricUnitsPerScriptX,
        map.BusinessAnchorZ+(source.ClassifiedNativeY-map.BusinessAnchorGsY*32)/32d*MetricProjection.MetricUnitsPerScriptY);
    Check(MetricPoint.Distance(roundTrip,point.Metric.State.Position)<.0112, "actual_native_metric_roundtrip_quantization_bound");
    if(initial)
    {
        if (!entryVerified) Check(Math.Abs(source.ClassifiedNativeX-map.BusinessAnchorGsX*32)<=1 && Math.Abs(source.ClassifiedNativeY-map.BusinessAnchorGsY*32)<=1,"actual_initial_native_at_compiled_fresh_entry");
        var hero=client.Presentation.Hero!.Position;
        Check((entryVerified || Math.Abs(hero.X-map.SpawnX)<.0001 && Math.Abs(hero.Z-map.SpawnZ)<.0001) && MetricPoint.Distance(new(hero.X,hero.Z),point.Metric.State.Position)<.0001,"actual_Hero82_at_fresh_or_persisted_authoritative_entry");
        entryVerified = true;
        if(map.MobileMapId==25)Check(map.BusinessAnchorGsX==1450 && map.BusinessAnchorGsY==2805,"map25_fresh1450_2805_not_legacy1607_2970");
    }
    observations.Add(new{stage=initial?"entry_source_point":"moved_source_point",nativeX=source.ClassifiedNativeX,nativeY=source.ClassifiedNativeY,metric=point.Metric.State.Position,roundTrip});
}
bool Live((NewMobileRuntimeRegistry Registry, NewMobileRuntimeHandle Handle) held) { lock (Gate()) return held.Registry.IsLive(held.Handle); }
MobileSpeedSettings Speed() => (MobileSpeedSettings)typeof(MobileRepeatedPathState).GetField("_settings", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(client.RepeatedPath!)!;
void Enter()
{
    Check(Call<ActionResult>(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = character }).Success, "actual_character_selection");
    Until(() => client.Phase == MobileBootstrapPhase.Loading, "Load44");
    Check(client.Presentation.Hero is null && client.LoadingMap is not null && TypedLeases() == 0, "no_hero_or_typed_membership_before_ready");
    long scope = client.ScopeEpoch;
    Check(client.Presentation.Map?.SingleMapDomainIdentity == identity.Domain && ReferenceEquals(client.Presentation.Map.Definition, startup.Plan.Definition), "exact_prepared_definition_not_global_alias");
    Check(!client.CompleteMapLoad(scope - 1), "stale_local_ready_epoch_refused");
    Check(client.CompleteMapLoad(scope), "actual_Ready45_queued");
    Until(() => client.Phase == MobileBootstrapPhase.InMap && client.Presentation.Hero is not null && client.RepeatedPath?.CanClick == true && client.MovementWritesCompleted, "Enter42_Hero82_Speed56_Ack57");
    var actual = Actual();
    CheckSourceRoundTrip(initial:true);
    Check(client.Objects.Count == 1 && client.HeroGuid == ObjGuid.Create(character, 11) && client.ObservedOpcodes.Contains((ushort)44) && client.ObservedOpcodes.Contains((ushort)42) && client.ObservedOpcodes.Contains((ushort)82) && client.ObservedOpcodes.Contains((ushort)56), "authentic_facade_lifecycle_complete");
    Check(actual.Backing.PlayerPoolIndex >= 0 && actual.Backing.NpcPoolIndex >= 0 && actual.Backing.ConnectionRegistered && TypedLeases() == 1, "real_player_pool_connection_and_typed_member");
    var inspection = JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent());
    Check(inspection.GetProperty("livePlayers").GetInt32()==1 && inspection.GetProperty("readyPlayers").GetInt32()==1 && inspection.GetProperty("typedPlayerMembers").GetInt32()==1 && !inspection.GetProperty("listenerOpened").GetBoolean(), "host_component_actual_membership_snapshot");
    Check(actual.Snapshot.WorldPolicy == startup.Plan.Definition.WorldPolicy && Speed().Speed == 4f, "exact_new_domain_and_existing_speed4");
    observations.Add(new { stage = "entered", map = startup.Plan.Definition.MobileMapId, player = actual.Backing.PlayerPoolIndex, npc = actual.Backing.NpcPoolIndex, epoch = Speed().SpeedEpoch, position = actual.Snapshot.State.Position });
}
void Disconnect()
{
    client.Disconnect(); FinishSession(connectedSession!);
    Check(connection.A!.Closed && connection.B!.Closed && TypedLeases() == 0, "disconnect_retires_transport_and_typed_membership");
}
Vector3f[] Occupied()
{
    lock (Gate())
    {
        var source = (SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(host)!;
        return source.Entries.Where(entry => entry.Creature.Live).Select(entry => entry.Creature.Capture().Position).ToArray();
    }
}
bool RequestTarget(Vector3f target) { lastPump = Stopwatch.GetTimestamp(); return client.RequestRepeatedPath(target); }
bool Clear(Vector3f from, Vector3f to)
{
    foreach (var npc in Occupied())
    {
        double dx = to.X - from.X, dz = to.Z - from.Z, length = dx * dx + dz * dz;
        double fraction = length == 0 ? 0 : Math.Clamp(((npc.X - from.X) * dx + (npc.Z - from.Z) * dz) / length, 0, 1);
        double x = from.X + fraction * dx - npc.X, z = from.Z + fraction * dz - npc.Z;
        if (x*x + z*z < SourceSingleMapPlayerContract.StationaryExclusionRadius * SourceSingleMapPlayerContract.StationaryExclusionRadius) return false;
    }
    return true;
}
Vector3f FindTarget(bool walkable)
{
    var from = client.RepeatedPath!.Motion.Position;
    foreach (double radius in walkable ? new[] { 4d, 2d, 1d, .5 } : new[] { 1d, 2d, 4d, 8d, 16d, 32d, 64d, 128d })
        for (int n = 0; n < 64; n++)
        {
            double angle = n * Math.PI / 32; var to = new Vector3f((float)(from.X + Math.Cos(angle)*radius), 0, (float)(from.Z + Math.Sin(angle)*radius));
            bool nativeClear = prepared.Navigation.ContainsSegment(new(from.X, from.Z), new(to.X, to.Z));
            if (nativeClear == walkable && (!walkable || Clear(from,to))) return to;
        }
    throw new InvalidDataException(walkable ? "no_legal_target_without_entry_mutation" : "no_wall_target_within256");
}
void SendNegativeWalk(uint speedEpoch, Vector3f target)
{
    var motion = client.RepeatedPath!.Motion;
    var packet = MobileWorldCodec.EncodeWalkRequest(new(speedEpoch, motion.Position, motion.Direction, target, 0, 0, [target]));
    client.Connection.SendPacketAsync(new LegacyPacket(packet.Opcode, packet.Payload)).GetAwaiter().GetResult();
}
string username = "e1" + Guid.NewGuid().ToString("N")[..12];
var credentials = new AuthRequest { Username = username, Password = Guid.NewGuid().ToString("N") };
try
{
    Attach(); Reject(() => client.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }), "facade_selection_before_auth_refused");
    var registered = Call<AuthResult>(Op.AuthRegister, credentials);
    Check(registered.Success && registered.SingleMapPlayerAccepted == identity && client.SingleMapPlayerAccepted, "real_registration_exact_negotiated_identity");
    var catalog = Call<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest, new EmptyRequest());
    Check(catalog.Enabled && catalog.CanCreate && catalog.Choices.Any(c => c.AppearanceId == 1011 && c.Gender == "male"), "real_creation_catalog");
    var choice = catalog.Choices.Single(c => c.AppearanceId == 1011 && c.Gender == "male");
    var creation = new AdventureCreateRequest { CreationId = Guid.NewGuid().ToString("N"), Name = "单图行者", AppearanceId = choice.AppearanceId, Gender = choice.Gender, PolicyId = catalog.PolicyId, PolicyVersion = catalog.PolicyVersion };
    var created = Call<AdventureCreateResult>(AdventureOp.Create, creation); character = created.CharacterId;
    Check(created.Accepted && created.Saved && character > 0, "actual_fresh_character_created");
    var replay = Call<AdventureCreateResult>(AdventureOp.Create, creation);
    Check(replay.Accepted && replay.Saved && replay.WasReplay && replay.CharacterId == character && host.Store.State.Characters.Count == 1, "creation_nonce_replay_no_duplicate_actor");
    Enter();
    var compiledMap=startup.Plan.Definition;
    var forged=(MobileMapDefinition)Activator.CreateInstance(typeof(MobileMapDefinition),BindingFlags.Instance|BindingFlags.NonPublic,null,
        new object[]{compiledMap.MobileMapId,compiledMap.SourceGsMapId,compiledMap.ResourceMapId,compiledMap.ResourceDirectory.Split('_').Last(),compiledMap.WorldPolicy,false,compiledMap.BusinessAnchorX,compiledMap.BusinessAnchorZ,compiledMap.BusinessAnchorGsX,compiledMap.BusinessAnchorGsY,false},null)!;
    Check(!forged.IsSingleMapDomain,"forged_prefix_has_no_compiler_marker");
    var forgedNav=MetricNavigation.LoadSnapshot(navigationBytes,true,forged);
    using(var forgedWorlds=New_MobileWorldRegionSet.LoadSingleMap(prepared.MapList,prepared.Worldset,forgedNav,prepared.Wor,prepared.WorSha256,prepared.Stem))
    {
        var forgedWorld=forgedWorlds.FindBySourceMapId(compiledMap.SourceGsMapId)!;
        Reject(()=>New_MobileSourcePointProjection.CreateFiniteNewPolicy(forgedWorld),"legacy_definition_prefix_spoof_refused");
        Reject(()=>owners[character].Registry.CreateSourcePointReader(owners[character].Handle,forgedWorld),"cross_definition_same_id_source_reader_refused");
    }
    var separatelyParsedNav=MetricNavigation.LoadSnapshot(navigationBytes,true,compiledMap);
    Reject(()=>TypedSourcePoint().ComputedPoint.Projection.Classify(separatelyParsedNav,Actual().Snapshot.State.Position),"same_definition_foreign_navigation_source_projection_refused");
    var firstOwner = owners[character]; uint firstSpeed = Speed().SpeedEpoch; long firstScope = client.ScopeEpoch;
    long createCount = client.CreateCount; var ready = MobileWorldCodec.EncodeLoadMapFinish();
    client.Connection.SendPacketAsync(new LegacyPacket(ready.Opcode,ready.Payload)).GetAwaiter().GetResult();
    for (int i=0;i<30;i++) { Step(); Thread.Sleep(1); }
    Check(client.CreateCount == createCount && TypedLeases() == 1 && ReferenceEquals(owners[character].Handle, firstOwner.Handle), "duplicate_ready_does_not_republish");
    Vector3f target = FindTarget(true), wall = FindTarget(false);
    Check(!RequestTarget(wall), "actual_client_pinned_nav_rejects_wall");
    var before = Actual(); long walkStart=Stopwatch.GetTimestamp();
    long frameStart=JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent()).GetProperty("coreFrame").GetInt64();
    traceMovement=true; movementTraceOrigin=Stopwatch.GetTimestamp();
    Check(RequestTarget(target), "actual_facade_legal47");
    Until(() => Actual().Queue.LastToken > before.Queue.LastToken, "real_server_47_admission");
    Until(() => client.RepeatedPath!.ActiveOperation is null && client.MovementWritesCompleted && !Actual().Snapshot.State.Moving && Actual().Queue.PendingCount == 0 && Actual().Queue.RouteToken is null && Actual().Queue.LastToken >= before.Queue.LastToken+2 && Actual().Queue.ExecutionSequence >= before.Queue.ExecutionSequence+2, "real_source_movement_and_terminal49", seconds: 30);
    traceMovement=false; File.WriteAllText(Path.ChangeExtension(args[7],"movement-trace.json"),JsonSerializer.Serialize(movementTrace,new JsonSerializerOptions{WriteIndented=true}));
    var moved = Actual();
    CheckSourceRoundTrip(initial:false);
    Console.WriteLine("MOVEMENT_DIAGNOSTIC " + JsonSerializer.Serialize(new{before=before.Snapshot.State.Position,after=moved.Snapshot.State.Position,target,queue=moved.Queue,client=client.RepeatedPath!.Motion,elapsed=Stopwatch.GetElapsedTime(walkStart).TotalSeconds,frameStart,frameEnd=JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent()).GetProperty("coreFrame").GetInt64()}));
    Check(MetricPoint.Distance(moved.Snapshot.State.Position, before.Snapshot.State.Position) > .01, "canonical_real_player_position_changed_by_actual_source_frames");
    if(MetricPoint.Distance(moved.Snapshot.State.Position,new(target.X,target.Z)) < .35) Check(true,"canonical_real_player_endpoint_within_existing_tick_bound");
    else { findings.Add(clockMode+"_predictor_terminal_precedes_authoritative_target");Console.WriteLine("FAIL "+clockMode+"_predictor_terminal_precedes_authoritative_target"); }
    observations.Add(new { stage = "moved", before = before.Snapshot.State.Position, after = moved.Snapshot.State.Position, queue = moved.Queue });
    var retiredPath = client.RepeatedPath!;
    Check(Call<ActionResult>(Op.CharacterLeave, new EmptyRequest()).Success, "actual_character_leave");
    Check(!Live(firstOwner) && TypedLeases() == 0 && retiredPath.IsRetired && retiredPath.TryWalk(target) is null && !client.CompleteMapLoad(firstScope), "leave_retires_actual_root_path_and_ready_epoch");
    Enter(); Check(Speed().SpeedEpoch != firstSpeed && !ReferenceEquals(owners[character].Handle,firstOwner.Handle), "reselection_issues_fresh_actual_lifetimes");
    var staleOwner = owners[character]; SendNegativeWalk(firstSpeed, FindTarget(true));
    Until(() => !client.Connection.Connected && !Live(staleOwner) && TypedLeases() == 0, "old_speed_epoch_frame_retires_selection", allowClosed: true);
    FinishSession(connectedSession!);
    client.Disconnect(); Attach();
    Check(Call<AuthResult>(Op.AuthLogin, credentials).Success, "real_login_after_stale_epoch_retirement"); Enter();
    var wallOwner = owners[character]; SendNegativeWalk(Speed().SpeedEpoch,FindTarget(false));
    Until(() => !client.Connection.Connected && !Live(wallOwner) && TypedLeases() == 0, "real_server_wall_refusal_and_retirement", allowClosed: true);
    FinishSession(connectedSession!);
    client.Disconnect(); Attach(); Check(Call<AuthResult>(Op.AuthLogin, credentials).Success,"real_login_after_wall_refusal"); Enter();
    var activeOwner = owners[character]; var activeTarget = FindTarget(true); var activePredictor = client.RepeatedPath!;
    var beforeFirstTarget = Actual();
    Check(RequestTarget(activeTarget), "actual_facade_first_serial_target");
    Check(!RequestTarget(activeTarget), "client_refuses_obviously_active_second_target");
    Until(() => client.MovementWritesCompleted && Actual().Queue.LastToken > beforeFirstTarget.Queue.LastToken, "first_serial47_admitted");
    NewMobileMetricSnapshot? beforeRejectedTarget = null, afterRejectedTarget = null;
    NewMobileMetricQueueInspection? beforeRejectedQueue = null, afterRejectedQueue = null;
    long beforeRejectedFrame = -1, afterRejectedFrame = -2;
    // Both callbacks execute within the same actual Host receive gate and before retirement.
    // Any legitimate earlier source tick is therefore excluded from the rejected action comparison.
    host.BeforeHandle = packet =>
    {
        if (packet.Opcode != 47) return;
        var actual = Actual(); beforeRejectedTarget = actual.Snapshot; beforeRejectedQueue = actual.Queue;
        beforeRejectedFrame = JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent()).GetProperty("coreFrame").GetInt64();
    };
    host.SingleMapRejectedInputForTest = (snapshot, queue) =>
    {
        afterRejectedTarget = snapshot; afterRejectedQueue = queue;
        afterRejectedFrame = JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent()).GetProperty("coreFrame").GetInt64();
    };
    SendNegativeWalk(Speed().SpeedEpoch, activeTarget);
    Until(() => !client.Connection.Connected && !Live(activeOwner) && TypedLeases()==0, "host_refuses_active_or_queued_second47", allowClosed:true);
    FinishSession(connectedSession!);
    host.BeforeHandle = null; host.SingleMapRejectedInputForTest = null;
    Check(beforeRejectedTarget is not null && afterRejectedTarget == beforeRejectedTarget && beforeRejectedQueue == afterRejectedQueue && beforeRejectedFrame == afterRejectedFrame, "rejected_second47_changes_no_actual_coordinate_route_or_queue_in_same_frame");
    Check(activePredictor.IsRetired && activePredictor.TryWalk(activeTarget) is null && client.RepeatedPath is null && client.Presentation.Hero is null, "rejected_second47_client_prediction_retired_consistently");
    observations.Add(new { stage="second47_refused_before_retirement", before = beforeRejectedTarget!.State.Position, after = afterRejectedTarget!.State.Position, beforeQueue=beforeRejectedQueue, afterQueue=afterRejectedQueue, beforeFrame=beforeRejectedFrame, afterFrame=afterRejectedFrame });
    client.Disconnect(); Attach(); Check(Call<AuthResult>(Op.AuthLogin, credentials).Success,"real_login_after_active47_refusal"); Enter();
    var from = client.RepeatedPath!.Motion.Position;
    var occupied = Occupied().Where(point => MetricPoint.Distance(new(from.X,from.Z),new(point.X,point.Z)) <= 256 && prepared.Navigation.ContainsSegment(new(from.X,from.Z),new(point.X,point.Z))).OrderBy(point => MetricPoint.Distance(new(from.X,from.Z),new(point.X,point.Z))).ToArray();
    Check(occupied.Length > 0,"real_live_stationary_root_target_available");
    var occupiedOwner = owners[character]; Check(RequestTarget(occupied[0]),"actual_facade_sends_native_clear_occupied_target");
    Until(() => !client.Connection.Connected && !Live(occupiedOwner) && TypedLeases() == 0,"real_server_occupied_segment_refusal",allowClosed:true);
    FinishSession(connectedSession!);
    client.Disconnect(); Attach(); Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"real_login_after_occupancy_refusal"); Enter();
    var finalOwner=owners[character]; Disconnect(); Check(!Live(finalOwner),"disconnect_retires_real_registered_player");
    int accounts=host.Store.State.Accounts.Count;
    using(var wrong = NewClient(identity with {PopulationPreparationSha256=new string('0',64)}))
    {
        var bad=BoundedDuplex.Pair();Task task=host.AttachOwnedStreamAsync(bad.A);wrong.AttachOwnedStream(bad.B);
        string request=wrong.SendControl(Op.AuthRegister,new AuthRequest{Username="bad"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")});
        AuthResult? reply=null;long limit=Environment.TickCount64+15000;
        while(Environment.TickCount64<limit&&wrong.Connection.Connected&&reply is null)
        {PollHost();wrong.Pump();while(wrong.ControlReplies.TryDequeue(out var wrongReply))if(wrongReply.RequestId==request)reply=(AuthResult)wrongReply.Value;Thread.Sleep(1);}
        Check(reply is{Success:false}||!wrong.Connection.Connected,"server_rejects_wrong_population_identity");
        Check(!wrong.SingleMapPlayerAccepted&&host.Store.State.Accounts.Count==accounts&&TypedLeases()==0,"rejected_identity_grants_no_account_or_runtime_authority");
        wrong.Disconnect();FinishSession(task);
    }
    // Failure probes use existing production hooks and the real peer/root pipeline.
    foreach (string failure in new[] { "ready-subject", "hero-write" })
    {
        Attach(); Check(Call<AuthResult>(Op.AuthLogin, credentials).Success, failure + "_real_login");
        Check(Call<ActionResult>(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = character }).Success, failure + "_real_selection");
        Until(() => client.Phase == MobileBootstrapPhase.Loading, failure + "_Load44");
        var failedOwner = owners[character];
        if (failure == "ready-subject") host.AfterMobileReadySubjectAdmissionForTest = () => throw new IOException("e1_injected_ready_subject_failure");
        else host.BeforeOutboundWriteForTest = (opcode, cancellation) => opcode == 82 ? Task.FromException(new IOException("e1_injected_hero_write_failure")) : Task.CompletedTask;
        Check(client.CompleteMapLoad(client.ScopeEpoch), failure + "_real_Ready45");
        Until(() => !client.Connection.Connected && !Live(failedOwner) && TypedLeases() == 0, failure + "_retired", allowClosed: true);
        FinishSession(connectedSession!);
        host.AfterMobileReadySubjectAdmissionForTest = null; host.BeforeOutboundWriteForTest = null;
        Check(client.Presentation.Hero is null, failure + "_no_surviving_hero_projection");
        var inspection = JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent());
        Check(inspection.GetProperty("livePlayers").GetInt32() == 0 && inspection.GetProperty("readyPlayers").GetInt32() == 0 && host.MobileBootstrapDiagnostics.Receivers == 0, failure + "_actual_subject_receiver_player_cleanup");
        client.Disconnect();
    }
    Attach(); Check(Call<AuthResult>(Op.AuthLogin, credentials).Success, "factory_fault_real_login");
    NewMobileRuntimeHandle? failedFactoryRoot = null; NewMobileRuntimeRegistry? failedFactoryRegistry = null;
    host.BeforeMobilePlayerPublishForTest = (registry, handle) =>
    {
        failedFactoryRoot = handle; failedFactoryRegistry = registry;
        throw new IOException("e1_injected_player_factory_publish_failure");
    };
    var factoryRefusal=Call<ActionResult>(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = character });
    Check(!factoryRefusal.Success && client.Phase==MobileBootstrapPhase.Authenticated,"factory_fault_selection_refused_without_world_authority");
    Check(failedFactoryRoot is not null && failedFactoryRegistry is not null && !failedFactoryRegistry.IsLive(failedFactoryRoot) && TypedLeases() == 0, "factory_fault_actual_root_retired");
    Reject(() => failedFactoryRegistry!.InspectPlayerBacking(failedFactoryRoot!), "factory_fault_player_backing_lease_retired");
    host.BeforeMobilePlayerPublishForTest = (registry, handle) => owners[uint.Parse(handle.Input.CharacterId)] = (registry, handle);
    Disconnect();
    // A same-byte external replacement is not this run-owned world's inode. It cannot authorize another save.
    string worldPath = Path.Combine(save, "business-world.json"), replacementPath = Path.Combine(save, "foreign-replacement.json");
    byte[] priorWorld = File.ReadAllBytes(worldPath); File.WriteAllBytes(replacementPath, priorWorld); File.Move(replacementPath, worldPath, true);
    int accountsBeforeForeignReplacement = host.Store.State.Accounts.Count;
    Attach(); string failedSaveRequest = client.SendControl(Op.AuthRegister, new AuthRequest { Username = "save" + Guid.NewGuid().ToString("N")[..12], Password = Guid.NewGuid().ToString("N") });
    AuthResult? failedSaveReply = null;
    Until(() =>
    {
        while (client.ControlReplies.TryDequeue(out var reply)) if (reply.RequestId == failedSaveRequest) failedSaveReply = (AuthResult)reply.Value;
        return failedSaveReply is not null || !client.Connection.Connected;
    }, "foreign_world_save_denied", allowClosed: true);
    Check(failedSaveReply is not { Success: true } && host.Store.State.Accounts.Count == accountsBeforeForeignReplacement && File.ReadAllBytes(worldPath).SequenceEqual(priorWorld), "foreign_world_save_denial_has_no_account_or_file_mutation");
    client.Disconnect(); FinishSession(connectedSession!);
    Check(host.Port==0,"no_listener_was_opened");
    var result=new{status=findings.Count==0?"passed":"failed",evidenceScope="entry-collision-component-slice",movementSynchronizationComplete=false,continuousClickReplacementSupported=false,clockMode,checks,findings,refusals,identity,map=startup.Plan.Definition.MobileMapId,sourceMap=startup.Plan.Definition.SourceGsMapId,
        realClient=true,realAuthentication=true,realCreation=true,realPlayerRoot=true,realTypedMembership=true,realMovement=true,listenerOpened=false,guiActivated=false,observations};
    File.WriteAllText(args[7],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(result));
    if(findings.Count>0)Environment.ExitCode=1;
}
finally
{
    client.Disconnect(); if(connectedSession is not null) FinishSession(connectedSession);
    host.DisposeAsync().AsTask().GetAwaiter().GetResult();
}
