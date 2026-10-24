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

if(args.Length==3&&args[0]=="--probe-persistent-lease"){Environment.ExitCode=PersistenceLeaseProbe.Run(args[1],args[2]=="busy");return;}

// No await in the owner thread: the real repeated predictor, Pump, requests and retirement stay on one thread.
if (args.Length != 9) throw new ArgumentException("definitions config navigation maps script-data projection scratch result envelope");
string clockMode = Environment.GetEnvironmentVariable("E2_COMPONENT_CLOCK") ?? "wallclock";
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
var identity = SourceSingleMapPlayerContract.CreatePersistent(startup.Plan.Identity, population.Identity.PreparationSha256);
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
foreach(var diagnosticIdentity in new[]{SourceSingleMapPlayerContract.Create(startup.Plan.Identity,population.Identity.PreparationSha256),identity})
{
    var diagnosticOptions=Options(Fresh("diagnostic-profile"));
    diagnosticOptions=diagnosticOptions with{MobileBootstrap=diagnosticOptions.MobileBootstrap! with{SingleMapPlayer=diagnosticIdentity}};
    using var diagnosticStartup=BusinessServer.CreateUninitialized(diagnosticOptions,hostClock);
    var diagnosticHost=diagnosticStartup.Initialize();
    try{
        var inspection=JsonSerializer.SerializeToElement(diagnosticHost.InspectSingleMapPlayerComponent());
        Check(inspection.GetProperty("profile").GetString()==diagnosticIdentity.Profile&&inspection.GetProperty("identity").Deserialize<SourceSingleMapPlayerIdentity>()==diagnosticIdentity,"review_diagnostic_profile_matches_actual_identity_"+diagnosticIdentity.Profile);
    }finally{diagnosticHost.DisposeAsync().AsTask().GetAwaiter().GetResult();}
}
string emptyReopenSave=Fresh("review-empty-reopen");
using(var emptyScope=BusinessServer.CreateUninitialized(Options(emptyReopenSave),hostClock))
{var emptyHost=emptyScope.Initialize();emptyHost.DisposeAsync().AsTask().GetAwaiter().GetResult();}
byte[] emptyBefore=File.ReadAllBytes(Path.Combine(emptyReopenSave,"business-world.json"));
using(var emptyScope=BusinessServer.CreateUninitialized(Options(emptyReopenSave),hostClock))
{var emptyHost=emptyScope.Initialize();Check(emptyHost.Store.State.Characters.Count==0&&emptyHost.Store.State.MobileMetricRecords.Count==0,"review_empty_persistent_world_reopens");emptyHost.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Check(emptyBefore.SequenceEqual(File.ReadAllBytes(Path.Combine(emptyReopenSave,"business-world.json"))),"review_empty_reopen_preserves_bytes");
string abandonedSave=Fresh("persistent-abandoned");
using(var abandoned=BusinessServer.CreateUninitialized(Options(abandonedSave),hostClock)){}
Check(!Directory.EnumerateFiles(abandonedSave).Any(),"new_persistent_abandoned_scope_removes_only_its_created_files");
string failedNewSave=Fresh("persistent-new-init-fault");
using(var failedNew=BusinessServer.CreateUninitialized(Options(failedNewSave),hostClock))
{
    var failedNewHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(failedNew)!;
    failedNewHost.SharedProfileFaultForTest=stage=>{if(stage=="after-bootstrap")throw new IOException("new_persistent_initialization_fault");};
    Reject(()=>failedNew.Initialize(),"new_persistent_mid_initialize_fault");failedNewHost.SharedProfileFaultForTest=null;failedNew.RetryCleanup();
}
Check(!Directory.EnumerateFiles(failedNewSave).Any(),"new_persistent_failed_initialize_removes_owned_files_and_exclusive_lock");
string save = Fresh("component"); var startupScope = BusinessServer.CreateUninitialized(Options(save),hostClock);
var host = startupScope.Initialize();
NewMobileMetricSnapshot? restoredFactorySnapshot=null;bool captureRestoredSelection=false;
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
foreach(int unsupported in new[]{0,1,3})
{
    var pair=BoundedDuplex.Pair();Task session=host.AttachOwnedStreamAsync(pair.A);using var raw=new GameConnection();raw.AttachOwnedStream(pair.B);
    int beforeAccounts=host.Store.State.Accounts.Count;
    var denied=RawCall<AuthResult>(raw,Op.AuthRegister,new AuthRequest{Username="ver"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N"),SingleMapPlayer=identity,SourceOwnerMotionVersion=unsupported},Op.AuthResult);
    Check(!denied.Success&&denied.SourceOwnerMotionVersionAccepted==0&&host.Store.State.Accounts.Count==beforeAccounts,"progress_auth_wrong_version_"+unsupported+"_has_no_authority");
    raw.Disconnect();FinishSession(session);
}
byte[] clientNavigationSource = (byte[])navigationBytes.Clone();
using var clientOwner = new MobileBootstrapClient(monotonicMilliseconds:clientMonotonic,unixMilliseconds:clientUnix,singleMapPlan: startup.Plan, singleMapPlayerIdentity: identity, singleMapNavigation: clientNavigationSource);
Array.Fill(clientNavigationSource, (byte)0); // Actual entry/movement below must use the retained validated snapshot.
MobileBootstrapClient client = clientOwner;
Task? connectedSession = null; (BoundedDuplex A, BoundedDuplex B) connection = default;
var ownerCommands = new System.Collections.Concurrent.ConcurrentQueue<SourceOwnerMotionCommand>();
int terminalWrites=0,progressWrites=0;
host.BeforeHandle=packet=>{if(packet.Opcode==SourceOwnerMotionWire.Command)ownerCommands.Enqueue(SourceOwnerMotionCodec.Decode(packet.Payload));};
host.AfterOutboundCheckForTest=(opcode,ct)=>{if(opcode==SourceOwnerMotionWire.Terminal)Interlocked.Increment(ref terminalWrites);if(opcode==SourceOwnerProgressCodec.Opcode)Interlocked.Increment(ref progressWrites);return Task.CompletedTask;};
SourceOwnerMotionScope OwnerScope()=>(SourceOwnerMotionScope)typeof(MobileRepeatedPathState).GetField("_ownerScope",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client.RepeatedPath!)!;
ulong NextOwnerOperation(){var scope=OwnerScope();return ownerCommands.Where(c=>c.Scope==scope).Select(c=>c.Operation).DefaultIfEmpty(0UL).Max()+1;}
void SendEnvelope(SourceOwnerMotionCommand command)=>client.Connection.SendPacketAsync(new LegacyPacket(SourceOwnerMotionWire.Command,SourceOwnerMotionCodec.Encode(command))).GetAwaiter().GetResult();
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
    long allocatedBefore=GC.GetAllocatedBytesForCurrentThread();long pollStarted=Stopwatch.GetTimestamp();
    PollHost();long pollFinished=Stopwatch.GetTimestamp();long pollAllocated=GC.GetAllocatedBytesForCurrentThread()-allocatedBefore; client.Pump();
    long now = Stopwatch.GetTimestamp(); double seconds = controlledClock is null ? Stopwatch.GetElapsedTime(lastPump, now).TotalSeconds : .056; lastPump = now;
    if (client.Phase == MobileBootstrapPhase.InMap) client.AdvanceRepeated(seconds);
    if(traceMovement) { var actual=Actual(); movementTrace.Add(new{clockMode,simulatedMilliseconds=controlledClock?.Milliseconds,wallElapsed=Stopwatch.GetElapsedTime(movementTraceOrigin,now).TotalSeconds,pollMilliseconds=Stopwatch.GetElapsedTime(pollStarted,pollFinished).TotalMilliseconds,pollAllocatedBytes=pollAllocated,sourceNpcUpdates=host.MobileBootstrapDiagnostics.NpcUpdates,renderDelta=seconds,frameBefore,frameAfter=CoreFrame(),server=actual.Snapshot.State.Position,serverMoving=actual.Snapshot.State.Moving,queue=actual.Queue,client=client.RepeatedPath!.Motion}); }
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
    if(captureRestoredSelection){lock(Gate())restoredFactorySnapshot=owners[character].Registry.CaptureMetric(owners[character].Handle);captureRestoredSelection=false;}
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
    SendEnvelope(new SourceOwnerMotionCommand(OwnerScope(),NextOwnerOperation(),SourceOwnerMotionKind.Start,packet.Payload));
}
string username = "e1" + Guid.NewGuid().ToString("N")[..12];
var credentials = new AuthRequest { Username = username, Password = Guid.NewGuid().ToString("N") };
try
{
    Attach(); Reject(() => client.SendControl(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 }), "facade_selection_before_auth_refused");
    var registered = Call<AuthResult>(Op.AuthRegister, credentials);
    Check(registered.Success && registered.SingleMapPlayerAccepted == identity && client.SingleMapPlayerAccepted && registered.SourceOwnerMotionVersionAccepted==2, "real_registration_exact_negotiated_identity");
    foreach(int unsupported in new[]{0,1,3})
    {
        var pair=BoundedDuplex.Pair();Task session=host.AttachOwnedStreamAsync(pair.A);using var raw=new GameConnection();raw.AttachOwnedStream(pair.B);
        var denied=RawCall<AuthResult>(raw,Op.AuthResume,new ResumeRequest{Token=registered.Token,SingleMapPlayer=identity,SourceOwnerMotionVersion=unsupported},Op.AuthResult);
        Check(!denied.Success&&denied.SourceOwnerMotionVersionAccepted==0,"progress_resume_wrong_version_"+unsupported+"_has_no_authority");raw.Disconnect();FinishSession(session);
    }
    Disconnect();Attach();
    var resumed=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=registered.Token});
    Check(resumed.Success&&resumed.SingleMapPlayerAccepted==identity&&resumed.SourceOwnerMotionVersionAccepted==2,"actual_resume_revalidates_exact_progress_profile_and_version");
    var catalog = Call<AdventureCreationCatalog>(AdventureOp.CreationCatalogRequest, new EmptyRequest());
    Check(catalog.Enabled && catalog.CanCreate && catalog.Choices.Any(c => c.AppearanceId == 1011 && c.Gender == "male"), "real_creation_catalog");
    var choice = catalog.Choices.Single(c => c.AppearanceId == 1011 && c.Gender == "male");
    var creation = new AdventureCreateRequest { CreationId = Guid.NewGuid().ToString("N"), Name = "单图行者", AppearanceId = choice.AppearanceId, Gender = choice.Gender, PolicyId = catalog.PolicyId, PolicyVersion = catalog.PolicyVersion };
    var created = Call<AdventureCreateResult>(AdventureOp.Create, creation); character = created.CharacterId;
    Check(created.Accepted && created.Saved && character > 0, "actual_fresh_character_created");
    var replay = Call<AdventureCreateResult>(AdventureOp.Create, creation);
    Check(replay.Accepted && replay.Saved && replay.WasReplay && replay.CharacterId == character && host.Store.State.Characters.Count == 1, "creation_nonce_replay_no_duplicate_actor");
    Check(host.Store.State.MobileMetricRecords.ContainsKey(character)&&owners.Count==0,"review_creation_durably_has_metric_before_any_selection");
    Disconnect();
    byte[] beforeUnselectedClose=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
    host.DisposeAsync().AsTask().GetAwaiter().GetResult();startupScope.Dispose();client.Dispose();client=NewClient();
    startupScope=BusinessServer.CreateUninitialized(Options(save),hostClock);host=startupScope.Initialize();
    Check(File.ReadAllBytes(Path.Combine(save,"business-world.json")).SequenceEqual(beforeUnselectedClose)&&host.Store.State.MobileMetricRecords.ContainsKey(character),"review_close_before_select_reopens_durable_metric_without_rewrite");
    host.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);
    host.BeforeHandle=packet=>{if(packet.Opcode==SourceOwnerMotionWire.Command)ownerCommands.Enqueue(SourceOwnerMotionCodec.Decode(packet.Payload));};
    host.AfterOutboundCheckForTest=(opcode,ct)=>{if(opcode==SourceOwnerMotionWire.Terminal)Interlocked.Increment(ref terminalWrites);if(opcode==SourceOwnerProgressCodec.Opcode)Interlocked.Increment(ref progressWrites);return Task.CompletedTask;};
    Attach();Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"review_unselected_restart_real_login");
    Enter();Check(client.RepeatedPath!.SourceOwnerMotionEnabled,"exact_E2_owner_motion_installed_before_speed");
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
    var clientNav=(NavigationMesh)typeof(MobileRepeatedPathState).GetField("_navigation",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(client.RepeatedPath!)!;
    ProgressChecks.Run(client.RepeatedPath!,clientNav,Speed(),OwnerScope(),target,Check,Reject);
    ReviewProgressChecks.Run(client.RepeatedPath!,clientNav,Speed(),OwnerScope(),target,Check,Reject);
    Check(!RequestTarget(wall), "actual_client_pinned_nav_rejects_wall");
    var before = Actual(); long walkStart=Stopwatch.GetTimestamp();
    long frameStart=JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent()).GetProperty("coreFrame").GetInt64();
    traceMovement=true; movementTraceOrigin=Stopwatch.GetTimestamp();
    Check(RequestTarget(target), "actual_facade_legal47");
    Until(() => Actual().Queue.LastToken > before.Queue.LastToken, "real_server_47_admission");
    Until(() => client.RepeatedPath!.SourceOwnerGoalSettled && client.RepeatedPath.SourceOwnerPresentationSettled && client.MovementWritesCompleted && !Actual().Snapshot.State.Moving && Actual().Queue.PendingCount == 0 && Actual().Queue.RouteToken is null, "real_source_movement_and_authoritative_terminal", seconds: 90);
    Check(ownerCommands.All(c=>c.Kind!=SourceOwnerMotionKind.Stop),"predicted_arrival_emitted_no49");
    Check(Volatile.Read(ref terminalWrites)>=1,"actual_durable_terminal_written");
    traceMovement=false; File.WriteAllText(Path.ChangeExtension(args[7],"movement-trace.json"),JsonSerializer.Serialize(movementTrace,new JsonSerializerOptions{WriteIndented=true}));
    var moved = Actual();
    CheckSourceRoundTrip(initial:false);
    Console.WriteLine("MOVEMENT_DIAGNOSTIC " + JsonSerializer.Serialize(new{before=before.Snapshot.State.Position,after=moved.Snapshot.State.Position,target,queue=moved.Queue,client=client.RepeatedPath!.Motion,elapsed=Stopwatch.GetElapsedTime(walkStart).TotalSeconds,frameStart,frameEnd=JsonSerializer.SerializeToElement(host.InspectSingleMapPlayerComponent()).GetProperty("coreFrame").GetInt64()}));
    Check(MetricPoint.Distance(moved.Snapshot.State.Position, before.Snapshot.State.Position) > .01, "canonical_real_player_position_changed_by_actual_source_frames");
    if(MetricPoint.Distance(moved.Snapshot.State.Position,new(target.X,target.Z)) < .001) Check(true,"canonical_real_player_endpoint_matches_authority_terminal");
    else { findings.Add(clockMode+"_predictor_terminal_precedes_authoritative_target");Console.WriteLine("FAIL "+clockMode+"_predictor_terminal_precedes_authoritative_target"); }
    observations.Add(new { stage = "moved", before = before.Snapshot.State.Position, after = moved.Snapshot.State.Position, queue = moved.Queue });
    var completedCommand=ownerCommands.Last(c=>c.Kind==SourceOwnerMotionKind.Start);var beforeReplay=Actual();
    SendEnvelope(completedCommand);for(int i=0;i<6;i++){Step();Thread.Sleep(1);}
    Check(client.Connection.Connected&&Actual().Queue.LastToken==beforeReplay.Queue.LastToken&&Actual().Snapshot.State.Position==beforeReplay.Snapshot.State.Position,"completed_operation_replay_enqueues_no_motion");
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
    var activeTarget=FindTarget(true);var replacementOrigin=Actual().Snapshot.State.Position;
    double firstDx=activeTarget.X-replacementOrigin.X,firstDz=activeTarget.Z-replacementOrigin.Z,firstLength=Math.Sqrt(firstDx*firstDx+firstDz*firstDz);
    var originWire=new Vector3f((float)replacementOrigin.X,0,(float)replacementOrigin.Z);
    var firstEnd=new Vector3f((float)(replacementOrigin.X+firstDx/firstLength*Math.Min(2,firstLength)),0,(float)(replacementOrigin.Z+firstDz/firstLength*Math.Min(2,firstLength)));
    Vector3f replacement=default;bool turnFound=false;
    for(int angleIndex=1;angleIndex<64&&!turnFound;angleIndex++)
    {
        double angle=angleIndex*Math.PI/32;
        var candidate=new Vector3f((float)(replacementOrigin.X+3*Math.Cos(angle)),0,(float)(replacementOrigin.Z+3*Math.Sin(angle)));
        if(Math.Abs((candidate.X-replacementOrigin.X)*firstDz-(candidate.Z-replacementOrigin.Z)*firstDx)<.5)continue;
        if(prepared.Navigation.ContainsSegment(new(originWire.X,originWire.Z),new(candidate.X,candidate.Z))&&Clear(originWire,candidate)&&
           prepared.Navigation.ContainsSegment(new(firstEnd.X,firstEnd.Z),new(candidate.X,candidate.Z))&&Clear(firstEnd,candidate))
        {replacement=candidate;turnFound=true;}
    }
    Check(turnFound,"continuous_click_turn_has_real_nav_and_live_root_clear_segments");
    observations.Add(new{stage="continuous_turn",origin=originWire,firstEnd,activeTarget,replacement});
    movementTrace.Clear();traceMovement=true;movementTraceOrigin=Stopwatch.GetTimestamp();
    var replacementBefore=Actual();int stoppedBefore=ownerCommands.Count(c=>c.Kind==SourceOwnerMotionKind.Stop);
    Check(RequestTarget(activeTarget),"owner_facade_first_goal");
    Check(RequestTarget(replacement),"owner_facade_accepts_continuous_pending_goal");
    Check(RequestTarget(activeTarget),"owner_facade_replaces_pending_goal_again");
    Check(RequestTarget(replacement),"owner_facade_latest_goal_wins");
    Until(()=>client.RepeatedPath!.SourceOwnerGoalSettled && client.RepeatedPath.SourceOwnerPresentationSettled,"continuous_goal_authority_settled",seconds:90);
    Check(client.Connection.Connected&&TypedLeases()==1&&MetricPoint.Distance(Actual().Snapshot.State.Position,new(replacement.X,replacement.Z))<.001,"continuous_clicks_end_at_latest_goal_without_disconnect");
    Check(ownerCommands.Count(c=>c.Kind==SourceOwnerMotionKind.Stop)==stoppedBefore,"continuous_click_replacement_emits_no49");
    traceMovement=false;File.WriteAllText(Path.ChangeExtension(args[7],"continuous-trace.json"),JsonSerializer.Serialize(movementTrace,new JsonSerializerOptions{WriteIndented=true}));
    var beforeStop=Actual();var stopTarget=FindTarget(true);int terminalBeforeStop=Volatile.Read(ref terminalWrites);
    Check(RequestTarget(stopTarget),"explicit_stop_path_started");
    Until(()=>Actual().Queue.LastToken>beforeStop.Queue.LastToken&&Actual().Snapshot.State.Moving,"explicit_stop_actual_walk_admitted");
    var predictedBeforeStop=client.RepeatedPath!.Motion.Position;var actualBeforeStop=Actual().Snapshot.State.Position;
    Check(client.RequestRepeatedStop(),"explicit_stop49_requested_by_user_action");
    Check(client.RepeatedPath!.Motion.Moving,"render_consumer_not_idle_while_stop_pending");
    Until(()=>client.RepeatedPath!.SourceOwnerGoalSettled && client.RepeatedPath.SourceOwnerPresentationSettled,"explicit_stop_actual_terminal_received",seconds:90);
    var actualAfterStop=Actual();
    Check(!client.RepeatedPath!.Motion.Moving&&client.RepeatedPath.SourceOwnerPresentationSettled,"render_consumer_idle_after_actual_terminal_and_buffer");
    Check(client.Connection.Connected&&!actualAfterStop.Snapshot.State.Moving&&actualAfterStop.Queue.PendingCount==0&&Volatile.Read(ref terminalWrites)>terminalBeforeStop,"explicit_stop_waits_for_actual_idle_durable_terminal");
    Check(MetricPoint.Distance(actualAfterStop.Snapshot.State.Position,new(client.RepeatedPath!.Motion.Position.X,client.RepeatedPath.Motion.Position.Z))<.001,"explicit_stop_client_equals_actual_terminal");
    double sx=stopTarget.X-beforeStop.Snapshot.State.Position.X,sz=stopTarget.Z-beforeStop.Snapshot.State.Position.Z;
    double rollback=(predictedBeforeStop.X-actualAfterStop.Snapshot.State.Position.X)*sx+(predictedBeforeStop.Z-actualAfterStop.Snapshot.State.Position.Z)*sz;
    if(rollback>.001){findings.Add("explicit_stop_prediction_rollback");Console.WriteLine("FAIL explicit_stop_prediction_rollback");}
    observations.Add(new{stage="explicit_stop",predictedBeforeStop,actualBeforeStop,after=actualAfterStop.Snapshot.State.Position,rollback});
    var from = client.RepeatedPath!.Motion.Position;
    var occupied = Occupied().Where(point => MetricPoint.Distance(new(from.X,from.Z),new(point.X,point.Z)) <= 256 && prepared.Navigation.ContainsSegment(new(from.X,from.Z),new(point.X,point.Z))).OrderBy(point => MetricPoint.Distance(new(from.X,from.Z),new(point.X,point.Z))).ToArray();
    Check(occupied.Length > 0,"real_live_stationary_root_target_available");
    var priorReviewPath=client.RepeatedPath!;var priorReviewProgress=priorReviewPath.LastConfirmedProgress;
    var occupiedOwner = owners[character]; Check(RequestTarget(occupied[0]),"actual_facade_sends_native_clear_occupied_target");
    Until(() => !client.Connection.Connected && !Live(occupiedOwner) && TypedLeases() == 0,"real_server_occupied_segment_refusal",allowClosed:true);
    FinishSession(connectedSession!);
    client.Disconnect(); Attach(); Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"real_login_after_occupancy_refusal"); Enter();
    Check(!ReferenceEquals(priorReviewPath,client.RepeatedPath)&&priorReviewPath.IsRetired&&client.RepeatedPath!.LastConfirmedProgress is null,"review_reconnect_creates_fresh_progress_scope");
    Check(priorReviewProgress is not null&&!client.RepeatedPath!.ApplySourceOwnerProgress(priorReviewProgress),"review_actual_reconnected_facade_rejects_old_scope_progress");
    Check(RequestTarget(FindTarget(true)),"review_actual_reconnect_new_walk_accepted");
    Until(()=>ownerCommands.Any(c=>c.Scope==OwnerScope()),"review_actual_reconnect_start_reached_server");
    Check(ownerCommands.First(c=>c.Scope==OwnerScope()).Operation==1,"review_actual_reconnect_operation_restarts_at_one");
    Until(()=>client.RepeatedPath!.SourceOwnerGoalSettled&&client.RepeatedPath.SourceOwnerPresentationSettled,"review_actual_reconnect_new_scope_motion_completes",seconds:90);
    Check(client.RepeatedPath!.LastConfirmedProgress is{} reviewReconnectedSample&&reviewReconnectedSample.Scope==OwnerScope()&&reviewReconnectedSample.Operation>=1&&client.Connection.Connected,"review_actual_reconnect_progress_restarts_without_closed_op_contamination");
    var restoreProjection=TypedSourcePoint().ComputedPoint.Projection;
    var occupiedRestore=Occupied().Select(p=>new MetricPoint(p.X,p.Z)).First(p=>prepared.Navigation.Contains(p));
    MetricPoint? outsideWorldRestore=null;
    using(var navStream=new System.IO.Compression.GZipStream(new MemoryStream(navigationBytes),System.IO.Compression.CompressionMode.Decompress))
    using(var navDocument=JsonDocument.Parse(navStream))
    {
        var vertices=navDocument.RootElement.GetProperty("navigation").GetProperty("vertices");
        for(int index=0;index<vertices.GetArrayLength()&&outsideWorldRestore is null;index+=2)
        {
            var candidate=new MetricPoint(vertices[index].GetDouble(),vertices[index+1].GetDouble());
            if(prepared.Navigation.Contains(candidate)&&restoreProjection.Classify(prepared.Navigation,candidate) is null)outsideWorldRestore=candidate;
        }
    }
    observations.Add(new{kind="pinned_nav_outside_WOR_search",found=outsideWorldRestore is not null,point=outsideWorldRestore});
    var finalOwner=owners[character]; Disconnect(); Check(!Live(finalOwner),"disconnect_retires_real_registered_player");
    // Persistent-only test files below were created by this invocation. No user save is opened.
    var durableRecord=host.Store.State.MobileMetricRecords[character];
    var priorRuntime=finalOwner;var priorPlan=startup.Plan;var oldCommand=ownerCommands.Last();
    string persistentWorld=Path.Combine(save,"business-world.json"),persistentLock=Path.Combine(save,"business-world.lock");
    byte[] ReadOwnedLock()
    {
        lock(Gate()){var lease=(FileStream)typeof(BusinessStore).GetField("_lease",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(host.Store)!;
        long position=lease.Position;try{lease.Position=0;byte[] value=new byte[16];lease.ReadExactly(value);return value;}finally{lease.Position=position;}}
    }
    void ChildLease(bool busy)
    {
        var start=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
        start.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);start.ArgumentList.Add("--probe-persistent-lease");start.ArgumentList.Add(persistentLock);start.ArgumentList.Add(busy?"busy":"available");
        using var child=Process.Start(start)!;if(!child.WaitForExit(10000)){child.Kill();throw new TimeoutException("child_lease_probe");}
        Check(child.ExitCode==0,"separate_process_lease_"+(busy?"refuses_second_writer":"released_after_shutdown"));
    }
    byte[] liveBytes=File.ReadAllBytes(persistentWorld),liveLock=ReadOwnedLock();
    ChildLease(true);
    Reject(()=>{using var competing=BusinessServer.CreateUninitialized(Options(save),hostClock);},"persistent_concurrent_writer_lease_refused");
    Check(File.ReadAllBytes(persistentWorld).SequenceEqual(liveBytes)&&ReadOwnedLock().SequenceEqual(liveLock),"lock_contention_changes_no_existing_bytes");
    host.DisposeAsync().AsTask().GetAwaiter().GetResult();startupScope.Dispose();
    byte[] closedWorld=File.ReadAllBytes(persistentWorld),closedLock=File.ReadAllBytes(persistentLock);
    ChildLease(false);
    Check(closedWorld.SequenceEqual(liveBytes)&&closedLock.SequenceEqual(liveLock),"normal_shutdown_preserves_durable_world_and_schema");
    Check(!priorRuntime.Registry.IsLive(priorRuntime.Handle),"normal_shutdown_retires_old_real_player_lease");
    string CopySaved(string label)
    {
        string path=Fresh(label);Directory.CreateDirectory(path);File.WriteAllBytes(Path.Combine(path,"business-world.json"),closedWorld);File.WriteAllBytes(Path.Combine(path,"business-world.lock"),closedLock);return path;
    }
    foreach(string fault in new[]{"missing-metric-record","missing-metric-section","metric-wrong-character","metric-extra-record","nested-duplicate","actual-unknown-field","schema","missing-schema","domain-config","domain-nav","domain-plan","population","player-policy","metric-scalar","metric-migration","extra-character","injected-map","injected-record-map","duplicate-field","corrupt-json","unknown-field"})
    {
        string path=CopySaved("invalid-"+fault),file=Path.Combine(path,"business-world.json");
        var node=System.Text.Json.Nodes.JsonNode.Parse(fault is "missing-metric-record" or "missing-metric-section"?beforeUnselectedClose:closedWorld)!;
        switch(fault)
        {
            case "missing-metric-record": case "missing-metric-section":
                if(fault=="missing-metric-record")node["MobileMetricRecords"]!.AsObject().Clear();else node.AsObject().Remove("MobileMetricRecords");
                break;
            case "metric-wrong-character":node["MobileMetricRecords"]![character.ToString()]!["CharacterId"]=character+1;break;
            case "metric-extra-record":node["MobileMetricRecords"]![(character+1).ToString()]=node["MobileMetricRecords"]![character.ToString()]!.DeepClone();break;
            case "actual-unknown-field":node["NotAWorldField"]=true;break;
            case "schema":node["SingleMapPersistenceSchema"]="NEW-unknown-save-v99";break;
            case "missing-schema":node.AsObject().Remove("SingleMapPersistenceSchema");break;
            case "domain-config":node["SingleMapIdentity"]!["ConfigurationSha256"]=new string('0',64);break;
            case "domain-nav":node["SingleMapIdentity"]!["NavigationSha256"]=new string('0',64);break;
            case "domain-plan":node["SingleMapIdentity"]!["PlanSha256"]=new string('0',64);break;
            case "population":node["SingleMapPopulationIdentity"]!["PreparationSha256"]=new string('0',64);break;
            case "player-policy":node["SingleMapPlayerIdentity"]!["PolicySha256"]=new string('0',64);break;
            case "metric-scalar":node["MobileMetricRecords"]![character.ToString()]!["Resources"]!["Hp"]=-1;break;
            case "metric-migration":node["MobileMetricRecords"]![character.ToString()]!["Migration"]=SingleMapPlayerStorePolicy.Migration;break;
            case "extra-character":node["Characters"]!["2"]=node["Characters"]![character.ToString()]!.DeepClone();break;
            case "injected-map":node["SingleMapPlayerMap"]=new System.Text.Json.Nodes.JsonObject{["MobileMapId"]=8};break;
            case "injected-record-map":node["MobileMetricRecords"]![character.ToString()]!["PreparedSingleMap"]=new System.Text.Json.Nodes.JsonObject{["MobileMapId"]=8};break;
            case "unknown-field":node["PreparedSingleMap"]=new System.Text.Json.Nodes.JsonObject{["MobileMapId"]=25};break;
        }
        File.WriteAllBytes(file,fault=="nested-duplicate"?System.Text.Encoding.UTF8.GetBytes(node.ToJsonString().Replace("\"MaxHp\":100", "\"MaxHp\":100,\"MaxHp\":100")):fault=="corrupt-json"?new byte[]{123,0}:fault=="duplicate-field"?System.Text.Encoding.UTF8.GetBytes("{\"NextCharacterId\":2,"+node.ToJsonString()[1..]):JsonSerializer.SerializeToUtf8Bytes(node));
        byte[] beforeInvalid=File.ReadAllBytes(file),beforeInvalidLock=File.ReadAllBytes(Path.Combine(path,"business-world.lock"));
        bool refused=false;try{using var rejected=BusinessServer.CreateUninitialized(Options(path),hostClock);}
        catch(Exception error) when(error is InvalidDataException or System.Text.Json.JsonException or IOException or ArgumentException){refused=true;}
        Check(refused,"persistent_reopen_rejects_"+fault);
        Check(File.ReadAllBytes(file).SequenceEqual(beforeInvalid)&&File.ReadAllBytes(Path.Combine(path,"business-world.lock")).SequenceEqual(beforeInvalidLock),"persistent_refusal_preserves_"+fault+"_bytes");
    }
    foreach(var invalidEntry in new[]{(Label:"actual-NPC-occupied",Point:(MetricPoint?)occupiedRestore),(Label:"nav-inside-WOR-outside",Point:outsideWorldRestore)}.Where(x=>x.Point is not null))
    {
        var point=invalidEntry.Point!.Value;string path=CopySaved("invalid-entry-"+invalidEntry.Label),file=Path.Combine(path,"business-world.json");
        var node=System.Text.Json.Nodes.JsonNode.Parse(closedWorld)!;var mirror=MobileMetricStorePolicy.Mirror(point,startup.Plan.Definition);
        node["MobileMetricRecords"]![character.ToString()]!["XBits"]=MobileMetricStorePolicy.Bits(point.X);
        node["MobileMetricRecords"]![character.ToString()]!["ZBits"]=MobileMetricStorePolicy.Bits(point.Z);
        node["AdventurePlayers"]![character.ToString()]!["Position"]=JsonSerializer.SerializeToNode(mirror);
        var actor=node["Gameplay"]!["Actors"]![character.ToString()]!;actor["Map"]=mirror.Map;actor["X"]=mirror.ScriptX;actor["Y"]=mirror.ScriptY;
        File.WriteAllBytes(file,JsonSerializer.SerializeToUtf8Bytes(node));byte[] beforeInvalidEntry=File.ReadAllBytes(file);
        using var rejected=BusinessServer.CreateUninitialized(Options(path),hostClock);
        Check(prepared.Navigation.Contains(point),"persistent_constructor_only_nav_preflight_"+invalidEntry.Label);
        var rejectedHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(rejected)!;
        SourceWorldPopulation? allocated=null;
        rejectedHost.SharedProfileFaultForTest=stage=>{if(stage=="single-map-after-population")allocated=(SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(rejectedHost)!;};
        Reject(()=>rejected.Initialize(),"persistent_initialize_refuses_"+invalidEntry.Label);rejected.RetryCleanup();
        Check(allocated is not null&&allocated.Entries.All(e=>!e.Creature.Live),"persistent_invalid_entry_retires_NPC_roots_"+invalidEntry.Label);
        Check(File.ReadAllBytes(file).SequenceEqual(beforeInvalidEntry)&&File.ReadAllBytes(Path.Combine(path,"business-world.lock")).SequenceEqual(closedLock),"persistent_invalid_entry_preserves_save_"+invalidEntry.Label);
    }
    {
        string path=CopySaved("reopen-init-fault");using var failed=BusinessServer.CreateUninitialized(Options(path),hostClock);
        var failedHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(failed)!;
        SourceWorldPopulation? allocated=null;
        failedHost.SharedProfileFaultForTest=stage=>{if(stage=="after-bootstrap"){allocated=(SourceWorldPopulation)typeof(BusinessServer).GetField("_sourceWorldPopulation",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(failedHost)!;throw new IOException("persistent_reopen_initialize_fault");}};
        Reject(()=>failed.Initialize(),"persistent_reopen_initialization_fault");failedHost.SharedProfileFaultForTest=null;failed.RetryCleanup();failed.RetryCleanup();
        Check(allocated is not null&&allocated.Entries.All(e=>!e.Creature.Live),"persistent_reopen_failure_retires_allocated_npc_roots");
        Check(File.ReadAllBytes(Path.Combine(path,"business-world.json")).SequenceEqual(closedWorld)&&File.ReadAllBytes(Path.Combine(path,"business-world.lock")).SequenceEqual(closedLock),"persistent_failed_initialization_never_deletes_or_rewrites_existing_save");
        using var released=new FileStream(Path.Combine(path,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None);
        Check(released.Length==16,"persistent_failed_initialization_releases_store_lease");
    }
    {
        string path=CopySaved("held-lock-replacement");using var held=BusinessServer.CreateUninitialized(Options(path),hostClock);
        var heldHost=(BusinessServer)typeof(BusinessServer.StartupScope).GetField("server",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(held)!;
        string replacementLock=Path.Combine(path,"replacement.lock");File.WriteAllBytes(replacementLock,closedLock);File.Move(replacementLock,Path.Combine(path,"business-world.lock"),true);
        Reject(()=>heldHost.Store.Save(),"persistent_same_byte_lock_replacement_refused");held.RetryCleanup();
        Check(File.ReadAllBytes(Path.Combine(path,"business-world.json")).SequenceEqual(closedWorld)&&File.ReadAllBytes(Path.Combine(path,"business-world.lock")).SequenceEqual(closedLock),"persistent_replaced_lock_is_not_deleted_or_used_to_write_world");
    }
    prepared=SourceSingleMapStartup.Prepare(config,Sha(config),definitions,navigationBytes,maps);
    population=SourceSingleMapPopulationPreparation.Prepare(prepared,definitions,args[8],Sha(Read(args[8],65536)));
    startup=SourceSingleMapStartup.Load(prepared,prepared.Plan.Identity,population,population.Identity);
    Check(!ReferenceEquals(priorPlan.Definition,startup.Plan.Definition)&&startup.Plan.Identity==identity.Domain,"restart_recompiles_equal_identity_not_deserialized_map_DTO");
    client.Dispose();client=NewClient();
    startupScope=BusinessServer.CreateUninitialized(Options(save),hostClock);host=startupScope.Initialize();
    Check(File.ReadAllBytes(persistentWorld).SequenceEqual(closedWorld),"valid_reopen_initialization_is_read_only");
    Check(ReferenceEquals(host.Store.State.SingleMapPlayerMap,startup.Plan.Definition)&&host.Store.State.MobileMetricRecords.Values.All(v=>ReferenceEquals(v.PreparedSingleMap,startup.Plan.Definition)),"reopen_rebinds_every_metric_to_exact_current_prepared_definition");
    Check(host.Store.State.Characters.Count==1&&host.Store.State.Accounts.ContainsKey(username)&&host.Store.State.MobileMetricRecords[character].Resources==durableRecord.Resources,"reopen_preserves_account_character_and_all_durable_resources");
    host.BeforeMobilePlayerPublishForTest=(registry,handle)=>owners[uint.Parse(handle.Input.CharacterId)]=(registry,handle);captureRestoredSelection=true;
    host.BeforeHandle=packet=>{if(packet.Opcode==SourceOwnerMotionWire.Command)ownerCommands.Enqueue(SourceOwnerMotionCodec.Decode(packet.Payload));};
    host.AfterOutboundCheckForTest=(opcode,ct)=>{if(opcode==SourceOwnerMotionWire.Terminal)Interlocked.Increment(ref terminalWrites);if(opcode==SourceOwnerProgressCodec.Opcode)Interlocked.Increment(ref progressWrites);return Task.CompletedTask;};
    Reject(()=>host.StartAsync().GetAwaiter().GetResult(),"persistent_component_still_cannot_start_listener");
    Attach();var oldTicket=Call<AuthResult>(Op.AuthResume,new ResumeRequest{Token=resumed.Token});
    Check(!oldTicket.Success&&!client.SingleMapPlayerAccepted,"restart_never_restores_old_login_ticket");
    Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"restart_real_login_with_preserved_credentials");
    var createdReplay=Call<AdventureCreateResult>(AdventureOp.Create,creation);
    Check(createdReplay.Accepted&&createdReplay.WasReplay&&createdReplay.CharacterId==character&&host.Store.State.Characters.Count==1,"restart_preserves_creation_idempotency_without_duplicate_character");
    Enter();
    var restored=Actual();
    Check(restoredFactorySnapshot is not null&&restoredFactorySnapshot.State.Position==MobileMetricStorePolicy.Point(durableRecord)&&StoredMobileMetricResources.From(restoredFactorySnapshot.Resources)==durableRecord.Resources,"real_player_factory_restores_last_durable_position_and_all_resources");
    Check(restored.Queue.LastToken==0&&restored.Queue.PendingCount==0&&restored.Queue.RouteToken is null&&!restored.Snapshot.State.Moving&&!ReferenceEquals(priorRuntime.Handle,owners[character].Handle),"restart_player_has_fresh_empty_native_FIFO_and_lifetime");
    Check(OwnerScope()!=oldCommand.Scope&&client.RepeatedPath!.LastConfirmedProgress is null,"restart_progress_epoch_and_operation_scope_are_new");
    Check(RequestTarget(FindTarget(true)),"persistent_restarted_player_real_v2_walk");
    Until(()=>client.RepeatedPath!.SourceOwnerGoalSettled&&client.RepeatedPath.SourceOwnerPresentationSettled,"persistent_restarted_v2_walk_completed",seconds:90);
    Check(ownerCommands.First(c=>c.Scope==OwnerScope()).Operation==1&&client.RepeatedPath!.LastConfirmedProgress is not null,"persistent_new_scope_starts_op1_and_emits_v2_progress");
    var oldReplayOwner=owners[character];SendEnvelope(oldCommand);
    Until(()=>!client.Connection.Connected&&!Live(oldReplayOwner)&&TypedLeases()==0,"old_process_command_cannot_reanimate_new_root",allowClosed:true);FinishSession(connectedSession!);client.Disconnect();
    observations.Add(new{stage="durable_restart",position=MobileMetricStorePolicy.Point(durableRecord),resources=durableRecord.Resources,newScopeUsesProgress=true,schema=host.Store.State.SingleMapPersistenceSchema});
    if(Environment.GetEnvironmentVariable("E2_SAVE_FAILURE_ONLY")=="1")
    {
    Attach();Check(Call<AuthResult>(Op.AuthLogin,credentials).Success,"movement_save_fault_real_login");Enter();
    var saveFaultOwner=owners[character];var saveFaultPath=client.RepeatedPath!;var saveFaultTarget=FindTarget(true);
    int beforeProgressFailure=Volatile.Read(ref progressWrites),beforeTerminalFailure=Volatile.Read(ref terminalWrites),saveFaultCalls=0;
    byte[]? durableBeforeFailure=null;var beforeFaultMotion=Actual();bool actualMovingAtFault=false;
    host.Store.BeforeReplace=()=>
    {
        var current=Actual();
        if(!current.Snapshot.State.Moving||current.Queue.LastToken<=beforeFaultMotion.Queue.LastToken)return;
        actualMovingAtFault=true;durableBeforeFailure=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
        observations.Add(new{stage="actual_moving_commit_fault",before=beforeFaultMotion.Snapshot.State.Position,atFailure=current.Snapshot.State.Position,current.Queue});
        Interlocked.Increment(ref saveFaultCalls);throw new IOException("e2_injected_movement_save_failure");
    };
    Check(RequestTarget(saveFaultTarget),"movement_save_fault_actual_goal_sent");
    Until(()=>!client.Connection.Connected&&!Live(saveFaultOwner)&&TypedLeases()==0,"movement_save_fault_retires_actual_root",allowClosed:true);
    host.Store.BeforeReplace=null;FinishSession(connectedSession!);
    Check(actualMovingAtFault&&durableBeforeFailure is not null&&saveFaultCalls>0&&Volatile.Read(ref progressWrites)==beforeProgressFailure&&Volatile.Read(ref terminalWrites)==beforeTerminalFailure,"failed_commit_publishes_neither_progress_nor_terminal");
    Check(File.ReadAllBytes(Path.Combine(save,"business-world.json")).SequenceEqual(durableBeforeFailure!),"failed_motion_commit_preserves_previous_world_bytes");
    Check(saveFaultPath.IsRetired&&saveFaultPath.ConfirmedSampleCount==0&&saveFaultPath.LastConfirmedProgress is null,"failed_commit_retires_confirmed_client_samples");
    client.Disconnect();
    bool recoveryShutdown=false;
    try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
    catch(InvalidOperationException e) when(e.Message=="ordinary_unpublished_snapshot_shutdown"){recoveryShutdown=true;}
    Check(recoveryShutdown,"failed_commit_shutdown_explicitly_requires_recovery");
    using(var releasedLock=new FileStream(Path.Combine(save,"business-world.lock"),FileMode.Open,FileAccess.ReadWrite,FileShare.None))
        Check(releasedLock.Length>0,"failed_commit_shutdown_releases_run_owned_store_lease");
    Check(!Live(saveFaultOwner)&&!Directory.EnumerateFiles(save,"*.tmp").Any()&&File.ReadAllBytes(Path.Combine(save,"business-world.json")).SequenceEqual(durableBeforeFailure!),"failed_commit_shutdown_releases_runtime_and_preserves_prior_durable_world");
        goto Result;
    }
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
    Result:
    var result=new{saveFailureScenario=Environment.GetEnvironmentVariable("E2_SAVE_FAILURE_ONLY")=="1",status=findings.Count==0?"passed":"failed",evidenceScope="persistent-confirmed-progress-component-slice",componentSynchronizationChecksPassed=findings.Count==0,fullMovementAcceptance=false,continuousClickReplacementSupported=true,instantRouteBending=false,performance18HzProven=false,clockMode,checks,findings,refusals,identity,map=startup.Plan.Definition.MobileMapId,sourceMap=startup.Plan.Definition.SourceGsMapId,
        realClient=true,realAuthentication=true,realCreation=true,realPlayerRoot=true,realTypedMembership=true,realMovement=true,listenerOpened=false,guiActivated=false,observations};
    File.WriteAllText(args[7],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");Console.WriteLine(JsonSerializer.Serialize(result));
    if(findings.Count>0)Environment.ExitCode=1;
}
finally
{
    client.Disconnect(); if(connectedSession is not null) FinishSession(connectedSession);
    host.DisposeAsync().AsTask().GetAwaiter().GetResult();startupScope.Dispose();client.Dispose();
}
