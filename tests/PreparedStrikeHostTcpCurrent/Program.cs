using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;

static class Program
{
    static int checks;
    static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException("ASSERT: " + message);
        Console.WriteLine($"PASS {++checks} {message}");
    }

    static int Port()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    static async Task<int> Main(string[] args)
    {
        if (args.Length != 1 || !Path.IsPathFullyQualified(args[0]))
            throw new ArgumentException("Usage: Jianxia2.BusinessHost.Tests <fresh-absolute-fixture-parent>");

        string repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
        string fixture = Path.GetFullPath(args[0]);
        if (Directory.Exists(fixture) || File.Exists(fixture)) throw new IOException("fixture parent must be fresh");
        Directory.CreateDirectory(fixture);
        string config = Path.Combine(repo, "config/new-configured-world");
        string policy = Path.Combine(config, "quest1201-new-policy.v1.json");
        string registryFile = Path.Combine(config, "all31-monster-registry.v1.json");
        string sourceFile = Path.Combine(config, "npc-readonly-source.v1.json.gz");
        var startup = NewDefaultGenericQuestStartup.LoadGuides1206And1209(config, sourceFile);
        var catalog = NewConfiguredWorldCatalog.Load(
            Path.Combine(repo, "config/configured-world/maps.NEW168-170.v1.json"),
            Path.Combine(repo, "client/assets/maps"),
            NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,
            semanticIdentity: true);
        var population = NewConfiguredPopulationCatalog.Load(Path.Combine(config, "population.packed.v1.json"), semanticIdentity: true);
        var registry = All31Registry.LoadFile(registryFile);
        var portals = population.AllEntities.Where(e => e.IsPortal).Select(e => new NewConfiguredPortal(
            $"NEW-source-portal:{e.ClientMapId}:{e.SourceId}", e.ClientMapId, e.SourceId, e.PrototypeId, e.Name,
            e.X, e.Z, e.DestinationMapId ?? 0, e.ArrivalPointId ?? 0, e.ArrivalX ?? 0, e.ArrivalZ ?? 0,
            "NEW-worlddb-retained-portal-link-v1", e.SourceMapType, e.DestinationMapType ?? 1));
        var travel = new NewConfiguredWorldTravel(catalog, portals, true);
        var factory = new NewOrdinaryCharacterWorldRootFactory(catalog, 3, policy, registryFile,
            population.IdentitySha256, startup.NpcSource.IdentitySha256, startup);
        string root = Path.Combine(fixture, "directory");
        string managementCredential = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        using var directory = NewOrdinaryCharacterDirectory.CreateFresh(root, factory, managementCredential);
        using var suite = new CancellationTokenSource(TimeSpan.FromSeconds(180));

        // The same production lobby/Host path is exercised with its normal false default first.
        using (var serverStop = new CancellationTokenSource())
        {
            int port = Port();
            var host = NewOrdinaryCharacterLobbyHost.RunOwnedAsync(port, directory, catalog, population,
                travel, startup.NpcSource, serverStop.Token);
            try
            {
                using var wire = await Wire.CreateAndJoin(port, managementCredential, catalog, startup,
                    policy, create: true, suite.Token);
                var opened = await wire.Route(NewPreparedStrikeOperation.Open, suite.Token);
                Check(!opened.Accepted && opened.Code == "Rejected:server_disabled",
                    "normal Host default keeps prepared-strike server gate off");
            }
            finally
            {
                serverStop.Cancel();
                try { await host; } catch (OperationCanceledException) { }
            }
        }

        // Test-only explicit opt-in. All actions below use the actual TCP route and Host AI.
        using (var serverStop = new CancellationTokenSource())
        {
            int port = Port();
            var host = NewOrdinaryCharacterLobbyHost.RunOwnedAsync(port, directory, catalog, population,
                travel, startup.NpcSource, serverStop.Token, preparedStrikeEnabled: true);
            try
            {
                using var wire = await Wire.CreateAndJoin(port, managementCredential, catalog, startup,
                    policy, create: false, suite.Token);
                Check(wire.Join!.ManualLevelMode == NewConfiguredManualLevelProtocol.Mode,
                    "real selected schema14 gameplay Host joined");
                Check(wire.Join.ObservedPreparedStrikeMode is null && wire.Join.FieldAiMode is null,
                    "test uses only the prepared route, not observed or Field profiles");

                var opened = await wire.Route(NewPreparedStrikeOperation.Open, suite.Token);
                Check(opened.Accepted && opened.Scope is { MapId: 3 }, "explicit test Host opens after real roster ACK");
                var scope = opened.Scope!;

                // Source rows are from the checked-in map-3 All31 registry. Hit the first
                // source actor through ordinary combat, then move to its neighbor so that
                // actor chases while the other remains the prepared target.
                var moving = registry.Monsters[100013604];
                var selected = registry.Monsters[100013606];
                Check(moving.MapId == 3 && selected.MapId == 3 && moving.PrototypeId == 1183 && selected.PrototypeId == 1183,
                    "chosen map-3 source identities match the current registry");
                var movingApproach = Approach(moving, catalog);
                var selectedApproach = Approach(selected, catalog);
                Console.WriteLine($"MOVE start unrelated approach ({movingApproach.X:F2},{movingApproach.Z:F2}) from ({wire.Position!.X:F2},{wire.Position.Z:F2})");
                await wire.Move(movingApproach.X, movingApproach.Z, suite.Token);
                Console.WriteLine($"MOVE done unrelated approach revision={wire.Position!.Revision}");
                await wire.Until(() => wire.Health.ContainsKey(moving.EntityId) && wire.Poses.ContainsKey(moving.EntityId), suite.Token);
                var movingHit = await wire.Attack(1, moving.EntityId, suite.Token);
                Check(movingHit.Code == "Committed", "actual Host ordinary hit establishes only the unrelated actor retaliation");
                Console.WriteLine($"MOVE start selected approach ({selectedApproach.X:F2},{selectedApproach.Z:F2}) from ({wire.Position!.X:F2},{wire.Position.Z:F2})");
                await wire.Move(selectedApproach.X, selectedApproach.Z, suite.Token);
                Console.WriteLine($"MOVE done selected approach revision={wire.Position!.Revision}");
                using (var chaseWait = CancellationTokenSource.CreateLinkedTokenSource(suite.Token))
                {
                    chaseWait.CancelAfter(TimeSpan.FromSeconds(20));
                    try
                    {
                        await wire.Until(() => wire.Poses.TryGetValue(moving.EntityId, out var p) && p.Moving &&
                            wire.PoseTimes.TryGetValue(moving.EntityId, out var times) && times.Count >= 2, chaseWait.Token);
                    }
                    catch (OperationCanceledException) when (!suite.IsCancellationRequested)
                    {
                        throw new TimeoutException($"unrelated retaliation did not publish repeated moving pose deltas; poseRev={wire.PoseRevision}, worldRev={wire.PoseWorldRevision}, moving={wire.Poses.GetValueOrDefault(moving.EntityId)?.Moving}, observed={wire.PoseTimes.GetValueOrDefault(moving.EntityId)?.Count ?? 0}");
                    }
                }
                Check(wire.Poses[moving.EntityId].Moving && wire.Health.ContainsKey(selected.EntityId),
                    "real retaliation AI moves the unrelated source target in Host pose frames");

                // Align with the next ordinary chase batch so its real pose commit falls inside
                // the 300 ms preparation. Retry only when no pose update arrives before the
                // cancellation margin; every nonqualifying preparation is explicitly cancelled.
                bool unrelatedPassed = false;
                long attackSequence = 2;
                for (int attempt = 0; attempt < 8 && !unrelatedPassed; attempt++)
                {
                    await wire.AlignBeforeNextPose(moving.EntityId, 70, suite.Token);
                    var preparation = wire.Start(scope, attackSequence, selected.EntityId);
                    long preparationSequence = preparation.Start!.PreparationSequence;
                    var started = await wire.Route(preparation, suite.Token);
                    if (!started.Accepted && started.Code == "Rejected:target_pose")
                    {
                        Console.WriteLine($"RETRY unrelated admission after fresh pose fence (attempt {attempt + 1})");
                        continue;
                    }
                    Check(started.Accepted && started.State?.Phase == "Preparing",
                        $"unrelated movement attempt {attempt + 1} admitted ({started.Code})");
                    var previousPoseRevision = wire.PoseRevision;
                    int previousMovingRows = wire.PoseTimes.TryGetValue(moving.EntityId, out var movingTimes) ? movingTimes.Count : 0;
                    using var watch = CancellationTokenSource.CreateLinkedTokenSource(suite.Token);
                    watch.CancelAfter(TimeSpan.FromMilliseconds(235));
                    try
                    {
                        await wire.Until(() => wire.PoseRevision > previousPoseRevision &&
                            wire.Poses.ContainsKey(moving.EntityId), watch.Token);
                        // Require the intended unrelated actor to have moved, not merely any delta.
                        if (wire.PoseTimes.TryGetValue(moving.EntityId, out var afterMovingTimes) &&
                            afterMovingTimes.Count > previousMovingRows && wire.LastPoseChangedEntity == moving.EntityId)
                        {
                            var state = await wire.Route(NewPreparedStrikeOperation.Read, suite.Token,
                                new NewPreparedStrikeControl(1, NewConfiguredPreparedStrikeProtocol.Mode,
                                    preparationSequence, scope));
                            Check(state.State?.Phase == "Preparing",
                                "unrelated server pose commit leaves pending target preparation active (" +
                                (state.State?.Phase ?? state.Code) + ":" + (state.State?.Code ?? "no-state") + ")");
                            var ordinary = await wire.Attack(attackSequence + 1, selected.EntityId, suite.Token);
                            Check(ordinary.Code == "Rejected:prepared_strike_busy",
                                "real TCP ordinary-attack path remains locked during preparation");
                            var cancelled = await wire.Route(NewPreparedStrikeOperation.Cancel, suite.Token,
                                new NewPreparedStrikeControl(1, NewConfiguredPreparedStrikeProtocol.Mode,
                                    preparationSequence, scope));
                            Check(cancelled.State?.Code == "Cancelled:explicit",
                                "explicit cancel remains available after unrelated pose commit");
                            unrelatedPassed = true;
                        }
                        else
                        {
                            await wire.CancelIfPending(preparationSequence, scope, suite.Token);
                        }
                    }
                    catch (OperationCanceledException) when (!suite.IsCancellationRequested)
                    {
                        await wire.CancelIfPending(preparationSequence, scope, suite.Token);
                    }
                }
                Check(unrelatedPassed, "captured an unrelated real pose commit inside preparation window");

                // The actual TCP hit records the existing retaliation for the selected target.
                // Move the player a short distance away so server AI advances that target pose.
                // Sequence 3 was deliberately consumed by the busy-gate assertion above.
                long targetAttackSequence = attackSequence + 2;
                NewConfiguredAll31AttackResult targetHit;
                for (int attempt = 0; ; attempt++)
                {
                    targetHit = await wire.Attack(targetAttackSequence, selected.EntityId, suite.Token);
                    if (targetHit.Code is not ("Rejected:runtime_pose" or "Rejected:cooldown")) break;
                    if (attempt >= 4) throw new InvalidOperationException("ordinary attack admission never converged: " + targetHit.Code);
                    if (targetHit.Code == "Rejected:cooldown") await Task.Delay(800, suite.Token);
                    targetAttackSequence++;
                }
                Check(targetHit.Code == "Committed", "actual Host hit records the selected target retaliation (" + targetHit.Code + ")");
                await wire.Until(() => wire.Health.TryGetValue(selected.EntityId, out var row) && row.Hp < 100, suite.Token);
                attackSequence = targetAttackSequence + 1;
                await wire.Move(selectedApproach.X + 2.5, selectedApproach.Z, suite.Token);
                await wire.Until(() => wire.Poses.TryGetValue(selected.EntityId, out var p) && p.Moving &&
                    wire.PoseTimes.TryGetValue(selected.EntityId, out var times) && times.Count >= 2, suite.Token);
                bool targetCancelled = false;
                for (int attempt = 0; attempt < 8 && !targetCancelled; attempt++)
                {
                    await wire.AlignBeforeNextPose(selected.EntityId, 70, suite.Token);
                    attackSequence++;
                    var preparation = wire.Start(scope, attackSequence, selected.EntityId);
                    long preparationSequence = preparation.Start!.PreparationSequence;
                    var started = await wire.Route(preparation, suite.Token);
                    if (!started.Accepted && started.Code == "Rejected:target_pose")
                    {
                        Console.WriteLine($"RETRY target admission after fresh pose fence (attempt {attempt + 1})");
                        continue;
                    }
                    Check(started.Accepted && started.State?.Phase == "Preparing",
                        $"target-pose movement attempt {attempt + 1} admitted ({started.Code})");
                    using var watch = CancellationTokenSource.CreateLinkedTokenSource(suite.Token);
                    watch.CancelAfter(TimeSpan.FromMilliseconds(285));
                    try
                    {
                        await wire.Until(() => wire.RouteEvents.Any(e => e.RequestId == 0 &&
                            e.State?.PreparationSequence == preparationSequence && e.State.Code == "Cancelled:target_pose"), watch.Token);
                        Check(wire.RouteEvents.Any(e => e.RequestId == 0 && e.State?.PreparationSequence == preparationSequence &&
                            e.State.Code == "Cancelled:target_pose"), "actual target pose commit cancels with target_pose over TCP");
                        targetCancelled = true;
                    }
                    catch (OperationCanceledException) when (!suite.IsCancellationRequested)
                    {
                        await wire.CancelIfPending(preparationSequence, scope, suite.Token);
                    }
                }
                Check(targetCancelled, "captured a real target pose commit inside preparation window");
            }
            finally
            {
                serverStop.Cancel();
                try { await host; } catch (OperationCanceledException) { }
            }
        }

        Console.WriteLine($"PASS TOTAL {checks} CURRENT_SOURCE_SCHEMA14_PREPARED_STRIKE_HOST_TCP");
        return 0;
    }

    static double Distance(double x, double z, double a, double b)
    { double dx = x - a, dz = z - b; return Math.Sqrt(dx * dx + dz * dz); }

    static (double X, double Z) Approach(MonsterRow source, NewConfiguredWorldCatalog catalog)
    {
        for (int i = 0; i < 24; i++)
        {
            double angle = i * Math.PI / 12;
            double x = source.X + Math.Cos(angle) * .8, z = source.Z + Math.Sin(angle) * .8;
            if (catalog.ContainsSegment(source.MapId, source.X, source.Z, x, z) &&
                catalog.FindAuthoritativePath(source.MapId, catalog.Entry(source.MapId).X,
                    catalog.Entry(source.MapId).Z, x, z) is { Count: > 0 }) return (x, z);
        }
        throw new InvalidOperationException("no native navigable approach for source actor " + source.EntityId);
    }

    sealed class Wire : IDisposable
    {
        readonly TcpClient client;
        readonly NetworkStream stream;
        long lobbyRequest;
        long routeRequest;
        readonly Dictionary<long, NewCharacterLobbyResult> lobbyReplies = [];
        readonly Dictionary<long, NewPreparedStrikeRouteReply> routeReplies = [];
        readonly Dictionary<long, NewConfiguredAll31AttackResult> attacks = [];
        public readonly List<NewPreparedStrikeRouteReply> RouteEvents = [];
        public NewCharacterLobbyResult? Lobby;
        public NewConfiguredWorldJoinResult? Join;
        public NewConfiguredWorldPosition? Position;
        public readonly Dictionary<uint, NewConfiguredAll31HealthRow> Health = [];
        public readonly Dictionary<uint, NewOrdinaryMonsterPoseRow> Poses = [];
        public readonly Dictionary<uint, List<long>> PoseTimes = [];
        public long PoseRevision, PoseWorldRevision;
        public uint LastPoseChangedEntity;
        bool fullPose;

        Wire(TcpClient c) { client = c; stream = c.GetStream(); }

        public static async Task<Wire> CreateAndJoin(int port, string credential,
            NewConfiguredWorldCatalog catalog, NewDefaultGenericQuestStartup startup,
            string policyFile, bool create, CancellationToken ct)
        {
            var socket = new TcpClient { NoDelay = true };
            await socket.ConnectAsync(IPAddress.Loopback, port, ct);
            var wire = new Wire(socket);
            var auth = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyRequest,
                NewCharacterLobbyOperation.Authenticate, Credential: credential), ct);
            Check(auth.Accepted && auth.Listing is not null, "actual TCP directory Auth");
            string directoryId = auth.Listing!.DirectoryId;
            string sessionId = auth.SessionId!;
            if (create)
            {
                var made = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyRequest,
                    NewCharacterLobbyOperation.ConfirmCreate, SessionId: sessionId,
                    DirectoryId: directoryId, DirectoryRevision: auth.Listing.Revision,
                    OperationId: Guid.NewGuid(), Name: "Pose Tcp", Career: 2), ct);
                Check(made.Accepted && made.Creation?.State == "Committed", "actual TCP creates a fresh Career2 test character");
                auth = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyRequest,
                    NewCharacterLobbyOperation.List, SessionId: sessionId, DirectoryId: directoryId), ct);
            }
            var selected = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyRequest,
                NewCharacterLobbyOperation.Select, SessionId: auth.SessionId, DirectoryId: auth.Listing!.DirectoryId,
                DirectoryRevision: auth.Listing.Revision, SlotId: auth.Listing.Rows.Single().SlotId), ct);
            Check(selected.Accepted && selected.Selection is not null, "actual TCP selects the fresh schema14 root");
            var join = new NewConfiguredWorldJoinRequest(1, NewConfiguredWorldContract.Profile, "tcp-test", "tcp-test",
                catalog.IdentitySha256, "", startup.NpcSource.IdentitySha256,
                XinWuLin.NewQuest1201.PinnedPolicy.Load(File.ReadAllBytes(policyFile)).Sha256,
                NewConfiguredAll31CombatProtocol.Mode, NewConfiguredAll31CombatProtocol.RegistrySha256,
                NewConfiguredGuide1203Protocol.Mode, NewConfiguredGuide1203Protocol.PolicyId,
                NewConfiguredManualLevelProtocol.Mode)
            {
                DirectorySelectionId = selected.Selection!.SelectionId,
                DefaultGenericBindingIdentity = startup.Identity,
                TrainingEquipmentMode = NewTrainingEquipmentProtocol.Mode
            };
            await FrameCodec.WriteJsonAsync(wire.stream, NewConfiguredWorldContract.JoinRequest, join, ct);
            await wire.Until(() => wire.Join?.Accepted == true && wire.fullPose && wire.Position is not null, ct);
            return wire;
        }

        async Task<NewCharacterLobbyResult> LobbySend(NewCharacterLobbyRequest request, CancellationToken ct)
        {
            await FrameCodec.WriteJsonAsync(stream, NewOrdinaryCharacterLobbyProtocol.Request, request, ct);
            await Until(() => lobbyReplies.ContainsKey(request.RequestId), ct);
            var result = lobbyReplies[request.RequestId];
            Check(result.RequestId == request.RequestId && result.Operation == request.Operation, "lobby reply sequence matches request");
            return result;
        }

        static T Read<T>(Packet p) => JsonSerializer.Deserialize<T>(p.Payload, NewConfiguredWorldContract.Json)
            ?? throw new InvalidDataException("empty TCP frame");

        public async Task Until(Func<bool> done, CancellationToken ct)
        {
            while (!done())
            {
                var packet = await FrameCodec.ReadAsync(stream, ct) ?? throw new IOException("Host closed TCP session");
                switch (packet.Opcode)
                {
                    case NewOrdinaryCharacterLobbyProtocol.Result:
                    {
                        var result = NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet.Payload);
                        lobbyReplies[result.RequestId] = result;
                        if (result.SessionId is not null && result.Listing is not null) Lobby = result;
                        break;
                    }
                    case NewConfiguredWorldContract.JoinResult:
                        Join = Read<NewConfiguredWorldJoinResult>(packet);
                        if (!Join.Accepted) throw new InvalidOperationException("gameplay Join rejected: " + Join.Code);
                        Position = Join.Position;
                        break;
                    case NewConfiguredWorldContract.Roster:
                    {
                        var roster = Read<NewConfiguredWorldRosterPage>(packet);
                        await FrameCodec.WriteJsonAsync(stream, NewConfiguredWorldEntryProtocol.RosterAck,
                            new NewConfiguredWorldRosterAck(roster.MapEpoch, roster.Page), ct);
                        break;
                    }
                    case NewConfiguredWorldContract.State:
                        Position = Read<NewConfiguredWorldState>(packet).Position;
                        break;
                    case NewConfiguredAll31CombatProtocol.HealthPage:
                    {
                        var page = Read<NewConfiguredAll31HealthPage>(packet);
                        if (page.Page == 0) Health.Clear();
                        foreach (var row in page.Rows) Health[row.EntityId] = row;
                        break;
                    }
                    case NewConfiguredOrdinaryPoseProtocol.State:
                    {
                        var page = Read<NewOrdinaryMonsterPosePage>(packet);
                        NewConfiguredOrdinaryPoseProtocol.Validate(page);
                        if (page.Full && page.Page == 0) { Poses.Clear(); fullPose = false; }
                        foreach (var row in page.Rows)
                        {
                            if (Poses.TryGetValue(row.EntityId, out var old) && (old.X != row.X || old.Z != row.Z || old.Moving != row.Moving))
                            {
                                LastPoseChangedEntity = row.EntityId;
                                if (!PoseTimes.TryGetValue(row.EntityId, out var times)) PoseTimes[row.EntityId] = times = [];
                                times.Add(Stopwatch.GetTimestamp());
                            }
                            Poses[row.EntityId] = row;
                        }
                        if (page.Page == page.Pages - 1)
                        { PoseRevision = page.PoseRevision; PoseWorldRevision = page.WorldRevision; fullPose = true; }
                        break;
                    }
                    case NewConfiguredAll31CombatProtocol.Result:
                    {
                        var result = Read<NewConfiguredAll31AttackResult>(packet);
                        attacks[result.RequestSequence] = result;
                        break;
                    }
                    case NewConfiguredPreparedStrikeRouteProtocol.Reply:
                    {
                        var result = JsonSerializer.Deserialize<NewPreparedStrikeRouteReply>(packet.Payload,
                            NewConfiguredWorldContract.Json)
                            ?? throw new InvalidDataException("empty prepared route reply");
                        if (result.RequestId == 0) RouteEvents.Add(result);
                        else routeReplies[result.RequestId] = result;
                        break;
                    }
                    case NewConfiguredOrdinaryPlayerLifeProtocol.State:
                        _ = Read<NewOrdinaryPlayerLifeMessage>(packet);
                        break;
                    case NewConfiguredWorldContract.Rejected:
                        throw new InvalidOperationException("Host rejected TCP operation: " + Read<NewConfiguredWorldRejected>(packet).Code);
                }
            }
        }

        public async Task Move(double x, double z, CancellationToken ct)
        {
            var before = Position!;
            await FrameCodec.WriteJsonAsync(stream, NewConfiguredWorldContract.MoveRequest,
                new NewConfiguredWorldMoveRequest(before.MapEpoch, before.Revision, x, z), ct);
            await Until(() => Position!.Revision > before.Revision && Math.Abs(Position.X - x) < .01 &&
                Math.Abs(Position.Z - z) < .01 && fullPose && Poses.Count > 0 && PoseWorldRevision == Position.Revision, ct);
        }

        public async Task<NewConfiguredAll31AttackResult> Attack(long sequence, uint entityId, CancellationToken ct)
        {
            var position = Position!; var target = Health[entityId];
            var request = new NewConfiguredAll31Attack(1, sequence, position.ClientMapId, position.MapEpoch,
                position.Revision, entityId, target.Generation, target.TargetRevision) { RuntimePoseRevision = PoseRevision };
            await FrameCodec.WriteJsonAsync(stream, NewConfiguredAll31CombatProtocol.Attack, request, ct);
            await Until(() => attacks.ContainsKey(sequence), ct);
            return attacks[sequence];
        }

        public NewPreparedStrikeRouteRequest Start(NewPreparedStrikeScope scope, long attackSequence, uint entityId)
        {
            var p = Position!; var target = Health[entityId];
            var attack = new NewConfiguredAll31Attack(1, attackSequence, p.ClientMapId, p.MapEpoch, p.Revision,
                entityId, target.Generation, target.TargetRevision) { RuntimePoseRevision = PoseRevision };
            var start = new NewPreparedStrikeStart(1, NewConfiguredPreparedStrikeProtocol.Mode,
                NewConfiguredPreparedStrikeProtocol.Slot, attackSequence, scope, attack);
            return new(1, NewConfiguredPreparedStrikeProtocol.Mode, ++routeRequest,
                NewPreparedStrikeOperation.Prepare, start, null);
        }

        public async Task<NewPreparedStrikeRouteReply> Route(NewPreparedStrikeOperation operation,
            CancellationToken ct, NewPreparedStrikeControl? control = null)
        {
            var request = new NewPreparedStrikeRouteRequest(1, NewConfiguredPreparedStrikeProtocol.Mode,
                ++routeRequest, operation, null, control);
            return await Route(request, ct);
        }

        public async Task<NewPreparedStrikeRouteReply> Route(NewPreparedStrikeRouteRequest request, CancellationToken ct)
        {
            await FrameCodec.WriteJsonAsync(stream, NewConfiguredPreparedStrikeRouteProtocol.Request, request, ct);
            await Until(() => routeReplies.ContainsKey(request.RequestId), ct);
            return routeReplies[request.RequestId];
        }

        public async Task CancelIfPending(long sequence, NewPreparedStrikeScope scope, CancellationToken ct)
        {
            var terminal = RouteEvents.LastOrDefault(e => e.State?.PreparationSequence == sequence)?.State;
            if (terminal is { Phase: "Preparing" or "Settling" } || terminal is null)
            {
                var cancelled = await Route(NewPreparedStrikeOperation.Cancel, ct,
                    new NewPreparedStrikeControl(1, NewConfiguredPreparedStrikeProtocol.Mode, sequence, scope));
                if (cancelled.State is { Phase: "Cancelled" }) return;
            }
        }

        public async Task AlignBeforeNextPose(uint entityId, int leadMilliseconds, CancellationToken ct)
        {
            await Until(() => PoseTimes.TryGetValue(entityId, out var times) && times.Count >= 2 &&
                Poses.TryGetValue(entityId, out var p) && p.Moving, ct);
            var times = PoseTimes[entityId];
            double period = Math.Clamp(Stopwatch.GetElapsedTime(times[^2], times[^1]).TotalMilliseconds, 150, 300);
            double elapsed = Stopwatch.GetElapsedTime(times[^1]).TotalMilliseconds;
            double wait = period - leadMilliseconds - elapsed;
            if (wait > 0) await Task.Delay(TimeSpan.FromMilliseconds(wait), ct);
        }

        public void Dispose() => client.Dispose();
    }
}
