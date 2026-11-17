using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;

static class Program
{
    static int checks;
    static string checkpointPhase = "";
    static int checkpointProgress;
    static long checkpointExperience;
    static string checkpointReceipt = "";
    static string checkpointOperation = "";
    static long checkpointEntity;
    static string checkpointToken = "";
    static long checkpointRevision;
    static string checkpointHash = "";
    static long coldRevision;
    static string coldHash = "";
    static void Check(bool ok, string label)
    {
        if (!ok) throw new InvalidOperationException("ASSERT: " + label);
        Console.WriteLine($"PASS {++checks} {label}");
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
        string fresh = Path.GetFullPath(args[0]);
        if (Directory.Exists(fresh) || File.Exists(fresh)) throw new IOException("fixture parent must be fresh");
        Directory.CreateDirectory(fresh);
        string config = Path.Combine(repo, "config/new-configured-world");
        string policyFile = Path.Combine(config, "quest1201-new-policy.v1.json");
        string registryFile = Path.Combine(config, "all31-monster-registry.v1.json");
        var startup = NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,
            Path.Combine(config, "npc-readonly-source.v1.json.gz"));
        var reviewed = NewGuide1267SourceBinding.Compile(
            File.ReadAllBytes(Path.Combine(repo, "config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),
            File.ReadAllBytes(Path.Combine(config, "npc-readonly-source.v1.json.gz")));
        var selector = new NewDefault1267WorldSelection(startup, reviewed);
        var catalog = NewConfiguredWorldCatalog.Load(
            Path.Combine(repo, "config/configured-world/maps.NEW168-170.v1.json"),
            Path.Combine(repo, "client/assets/maps"),
            NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest, semanticIdentity: true);
        var population = NewConfiguredPopulationCatalog.Load(Path.Combine(config, "population.packed.v1.json"), semanticIdentity: true);
        var registry = XinWuLin.All31SourceMonsters.All31Registry.LoadFile(registryFile);
        var portals = population.AllEntities.Where(e => e.IsPortal).Select(e => new NewConfiguredPortal(
            $"NEW-source-portal:{e.ClientMapId}:{e.SourceId}", e.ClientMapId, e.SourceId, e.PrototypeId, e.Name,
            e.X, e.Z, e.DestinationMapId ?? 0, e.ArrivalPointId ?? 0, e.ArrivalX ?? 0, e.ArrivalZ ?? 0,
            "NEW-worlddb-retained-portal-link-v1", e.SourceMapType, e.DestinationMapType ?? 1));
        var travel = new NewConfiguredWorldTravel(catalog, portals, true);
        var factory = new NewDefault1267CharacterWorldRootFactory(catalog, 1, policyFile, registryFile,
            population.IdentitySha256, startup.NpcSource.IdentitySha256, startup, selector);
        using var suite = new CancellationTokenSource(TimeSpan.FromMinutes(20));
        foreach (string phase in new[] { "Active", "Ready", "Completed" })
        {
            checkpointPhase = phase;
            checkpointProgress = phase == "Active" ? 0 : 1;
            checkpointExperience = phase == "Completed" ? 720 : 70;
            checkpointReceipt = "";
            checkpointOperation = "";
            checkpointEntity = 0;
            checkpointToken = "";
            checkpointRevision = 0;
            checkpointHash = "";
            coldRevision = 0;
            coldHash = "";

            string root = Path.Combine(fresh, "directory-" + phase.ToLowerInvariant());
            string credential = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
            var directory = NewOrdinaryCharacterDirectory.CreateFresh(root, factory, credential);
            await RunWorld(directory, credential, factory, catalog, population, travel, startup,
                policyFile, registry, reviewed, suite.Token, create: true, cold: false, coldPhase: phase);
            directory.Dispose();

            // Reopen the actual directory/store at the selected committed task phase.
            using (var coldDirectory = NewOrdinaryCharacterDirectory.Open(root, factory))
                await RunWorld(coldDirectory, credential, factory, catalog, population, travel, startup,
                    policyFile, registry, reviewed, suite.Token, create: false, cold: true, coldPhase: phase);

            var creation = factory.CreatePolicy("1267 TCP Career3", 3);
            string characterRoot = Directory.GetDirectories(Path.Combine(root, "characters")).Single();
            using var coldStore = FreshCombatQuestStore.OpenDefault1267Fresh(Path.Combine(characterRoot, "aggregate"),
                XinWuLin.NewQuest1201.PinnedPolicy.Load(File.ReadAllBytes(policyFile)), registry,
                startup.GuideBinding!.Deployment, reviewed.Deployment, creation);
            var final = coldStore.Read();
            var state = final.ReviewedGuides1267!.Transactions.Last().Transaction.After;
            var task = state.Quests.Single(x => x.QuestId == 1267);
            var rewards = state.Rewards.Where(x => x.QuestId == 1267).ToArray();
            Check(final.StoreRevision == coldRevision && final.AggregateSha256 == coldHash,
                phase + " cold Store reopen preserves exact root revision and hash");
            Check(task.Phase.ToString() == phase && task.Progress == checkpointProgress &&
                state.TotalEarned == (phase == "Completed" ? 650 : 0),
                phase + " cold Store reopen preserves task progress and quest-earned XP");
            Check(final.TotalExperience == checkpointExperience && rewards.Length == (phase == "Completed" ? 1 : 0) &&
                (phase == "Completed" ? rewards[0].ReceiptId == checkpointReceipt : state.Rewards.IsEmpty),
                phase + " cold Store reopen preserves XP and exact reward receipt count");
        }
        Console.WriteLine($"PASS TOTAL {checks} CURRENT_SOURCE_DEFAULT1267_REAL_HOST_TCP");
        return 0;
    }

    static async Task RunWorld(NewOrdinaryCharacterDirectory directory, string credential,
        NewDefault1267CharacterWorldRootFactory factory, NewConfiguredWorldCatalog catalog,
        NewConfiguredPopulationCatalog population, NewConfiguredWorldTravel travel,
        NewDefaultGenericQuestStartup startup, string policyFile,
        XinWuLin.All31SourceMonsters.All31Registry registry, NewGuide1267SourceBinding reviewed,
        CancellationToken ct, bool create, bool cold, string coldPhase)
    {
        using var serverStop = new CancellationTokenSource();
        int port = Port();
        var host = NewOrdinaryCharacterLobbyHost.RunOwnedAsync(port, directory, catalog, population,
            travel, startup.NpcSource, serverStop.Token);
        try
        {
            using var wire = await Wire.CreateAndJoin(port, credential, catalog, startup,
                policyFile, factory, reviewed, create, cold, ct);
            if (cold)
            {
                Check(wire.DefaultScope?.State == "ReadOnly", "cold task-bearing Host rejoins read-only");
                var source = reviewed.Require(1267).Verifier.Identity;
                var snapshot = await wire.Default("Inspect", source.EntityId, ct);
                Check(snapshot.Status == "Rejected" && snapshot.Phase == checkpointPhase &&
                    snapshot.Progress == checkpointProgress && snapshot.TotalExperience == checkpointExperience &&
                    snapshot.ReceiptId == checkpointReceipt,
                    coldPhase + " cold Host exposes persisted task state only through a rejected read-only result");
                coldRevision = snapshot.RootRevision;
                coldHash = snapshot.RootSha256;
                Check(coldRevision >= checkpointRevision && coldHash.Length == 64,
                    coldPhase + " cold Host exposes a canonical post-reconnect root");
                var replay = await wire.Default(checkpointOperation, checkpointEntity, ct, token: checkpointToken);
                Check(replay.Status == "Rejected" && replay.Phase == checkpointPhase &&
                    replay.RootRevision == coldRevision && replay.RootSha256 == coldHash &&
                    replay.ReceiptId == checkpointReceipt,
                    coldPhase + " cold Host rejects the pre-reconnect capability without mutation");
                var reply = await wire.Default("BeginSubmit", source.EntityId, ct);
                Check(reply.Status == "Rejected" && reply.Phase == checkpointPhase &&
                    reply.RootRevision == coldRevision && reply.RootSha256 == coldHash &&
                    reply.ReceiptId == checkpointReceipt,
                    coldPhase + " cold Host refuses a new Submit without changing committed root");
                return;
            }

            Check(wire.DefaultScope?.State == "Ready" && wire.Join?.Position?.ClientMapId == 1,
                "real selected schema22 Host joins map1 with ready 1267 scope");

            var task = reviewed.Require(1267);
            await wire.Move(task.Publisher.X, task.Publisher.Z, ct);
            var rootBeforeGate = wire.DefaultScope!;
            var tooLow = await wire.Default("BeginAccept", task.Publisher.Identity.EntityId, ct);
            Check(tooLow.Status == "Rejected" && tooLow.Phase == "NotAccepted" &&
                tooLow.TotalExperience == 0 && tooLow.ReceiptId == "" &&
                tooLow.RootRevision == rootBeforeGate.RootRevision && tooLow.RootSha256 == rootBeforeGate.RootSha256,
                "real Host enforces 1267 minimum level 3 at publisher with no root mutation");

            // The actual normal 1207 route provides the level condition using source dialogue.
            var ordinary = startup.Binding.Get(1207);
            await wire.Move(ordinary.Publisher.X, ordinary.Publisher.Z, ct);
            var accepted1207 = await wire.TalkInspect(1207, ordinary.Publisher, startup.Binding.Identity, ct);
            Check(accepted1207.Capability?.Action == "Accept" &&
                (await wire.TalkExecute(accepted1207, startup.Binding.Identity, ct)).Status == "Committed",
                "actual Host 1207 publisher Accept commits");
            await wire.Move(ordinary.Verifier.X, ordinary.Verifier.Z, ct);
            var dialogue = await wire.TalkInspect(1207, ordinary.Verifier, startup.Binding.Identity, ct);
            dialogue = await wire.TalkExecute(dialogue, startup.Binding.Identity, ct);
            int pages = 0;
            while (dialogue.Status == "Page")
            {
                dialogue = await wire.TalkAck(dialogue, startup.Binding.Identity, ct);
                pages++;
            }
            Check(pages > 0 && dialogue.Status == "Committed" && dialogue.Snapshot?.RootExperience == 0,
                "actual Host 1207 dialogue pages ACK without XP");
            var submit1207 = await wire.TalkInspect(1207, ordinary.Verifier, startup.Binding.Identity, ct);
            Check(submit1207.Capability?.Action == "Submit" &&
                (await wire.TalkExecute(submit1207, startup.Binding.Identity, ct)).Status == "Committed",
                "actual Host 1207 Submit commits the current 70 XP rule");
            Check(wire.Join?.Default1267?.Negotiation.Schema == 22,
                "schema22 profile remains selected through task progression");

            for (int level = 2; level <= 3; level++)
            {
                var opened = await wire.Manual(NewManualLevelOperation.Open, ct);
                Check(opened.Accepted && opened.Prompt is not null, "manual level prompt " + level);
                var leveled = await wire.Manual(NewManualLevelOperation.Confirm, ct, opened.Prompt!.Capability);
                Check(leveled.Accepted && leveled.Receipt?.ToLevel == level, "manual level receipt " + level);
            }
            Check(wire.Join?.Default1267 is not null, "Host keeps default 1267 agreement after manual levels");

            // Level 1 rejection is checked on a separate fresh schema22 character by the
            // component test. This Host session is now level 3, satisfying the pinned source gate.
            await wire.Move(task.Publisher.X, task.Publisher.Z, ct);
            var begin = await wire.Default("BeginAccept", task.Publisher.Identity.EntityId, ct);
            Check(begin.Status == "Page" && begin.Page is { Index: 0, Count: 4 },
                "real Host 1267 begins four source acceptance pages at publisher");
            var replayToken = begin.Page!.AcknowledgeToken;
            var pageReply = begin;
            for (int page = 0; page < 4; page++)
            {
                Check(pageReply.Page?.Index == page, "source acceptance page order " + page);
                pageReply = await wire.Default("Acknowledge", task.Publisher.Identity.EntityId, ct,
                    token: pageReply.Page!.AcknowledgeToken, pageIndex: page);
            }
            Check(pageReply.Status == "Capability" && pageReply.Code == "explicit_accept_required",
                "fourth source ACK requires explicit Accept");
            var active = await wire.Default("ExecuteAccept", task.Publisher.Identity.EntityId, ct,
                token: pageReply.CapabilityToken);
            Check(active.Status == "Committed" && active.Phase == "Active" && active.Progress == 0 &&
                active.TotalExperience == 70 && active.ReceiptId == "",
                "accepted task is Active without 1267 reward");
            var afterActive = active;
            var replayPage = await wire.Default("Acknowledge", task.Publisher.Identity.EntityId, ct,
                token: replayToken, pageIndex: 0);
            Check(replayPage.Status == "Rejected" && replayPage.RootRevision == afterActive.RootRevision,
                "old acceptance page token replay rejected without changing root");
            var replayAccept = await wire.Default("ExecuteAccept", task.Publisher.Identity.EntityId, ct,
                token: pageReply.CapabilityToken);
            Check(replayAccept.Status == "Rejected" && replayAccept.RootRevision == afterActive.RootRevision,
                "consumed Accept capability replay rejected without a second commit");

            if (coldPhase == "Active")
            {
                checkpointRevision = active.RootRevision;
                checkpointHash = active.RootSha256;
                checkpointOperation = "ExecuteAccept";
                checkpointEntity = task.Publisher.Identity.EntityId;
                checkpointToken = pageReply.CapabilityToken;
                return;
            }

            var target = task.Quest.Guide!;
            await wire.Move(target.X, target.Z, ct);
            await wire.Move(task.Publisher.X, task.Publisher.Z, ct);
            var ready = await wire.Default("Inspect", task.Publisher.Identity.EntityId, ct);
            Check(ready.Status == "Snapshot" && ready.Phase == "Ready" && ready.Progress == 1 &&
                ready.TotalExperience == 70,
                "real committed arrival at original landmark completes Guide condition without reward");
            await wire.Move(task.Verifier.X, task.Verifier.Z, ct);
            var submit = await wire.Default("BeginSubmit", task.Verifier.Identity.EntityId, ct);
            Check(submit.Status == "Capability" && submit.Code == "explicit_submit_required",
                "real verifier contact issues explicit Submit capability");
            if (coldPhase == "Ready")
            {
                checkpointRevision = submit.RootRevision;
                checkpointHash = submit.RootSha256;
                checkpointOperation = "ExecuteSubmit";
                checkpointEntity = task.Verifier.Identity.EntityId;
                checkpointToken = submit.CapabilityToken;
                return;
            }
            var completed = await wire.Default("ExecuteSubmit", task.Verifier.Identity.EntityId, ct,
                token: submit.CapabilityToken);
            Check(completed.Status == "Committed" && completed.Phase == "Completed" &&
                completed.Progress == 1 && completed.TotalExperience == 720 && completed.ReceiptId.Length == 64,
                "Submit commits one completion receipt under current NEW deterministic policy");
            checkpointRevision = completed.RootRevision;
            checkpointHash = completed.RootSha256;
            checkpointReceipt = completed.ReceiptId;
            checkpointOperation = "ExecuteSubmit";
            checkpointEntity = task.Verifier.Identity.EntityId;
            checkpointToken = submit.CapabilityToken;
            var oldSubmit = await wire.Default("ExecuteSubmit", task.Verifier.Identity.EntityId, ct,
                token: submit.CapabilityToken);
            Check(oldSubmit.Status == "Rejected" && oldSubmit.ReceiptId == completed.ReceiptId &&
                oldSubmit.RootRevision == completed.RootRevision,
                "consumed Submit capability replay cannot add another reward");
            var repeat = await wire.Default("BeginSubmit", task.Verifier.Identity.EntityId, ct);
            Check(repeat.Status == "Rejected" && repeat.ReceiptId == completed.ReceiptId &&
                repeat.RootRevision == completed.RootRevision,
                "completed task rejects a second Submit with receipt and root unchanged");
        }
        finally
        {
            serverStop.Cancel();
            try { await host; } catch (OperationCanceledException) { }
        }
    }

    sealed class Wire : IDisposable
    {
        readonly TcpClient client;
        readonly NetworkStream stream;
        readonly NewConfiguredWorldCatalog catalog;
        readonly Dictionary<long, NewCharacterLobbyResult> lobby = [];
        readonly Dictionary<long, NewTalkFamilyReply> talk = [];
        readonly Dictionary<long, NewManualLevelReply> manual = [];
        readonly Dictionary<long, NewDefault1267Reply> guide = [];
        long lobbyId, talkId, manualId, guideId, pendingGuideId;
        readonly Dictionary<uint, NewConfiguredEntityState> entities = [];
        public NewConfiguredWorldJoinResult? Join { get; private set; }
        public NewConfiguredWorldPosition? Position { get; private set; }
        public NewDefault1267RootScope? DefaultScope { get; private set; }
        Wire(TcpClient client, NewConfiguredWorldCatalog catalog)
        { this.client = client; stream = client.GetStream(); this.catalog = catalog; }

        public static async Task<Wire> CreateAndJoin(int port, string credential,
            NewConfiguredWorldCatalog catalog, NewDefaultGenericQuestStartup startup,
            string policyFile, NewDefault1267CharacterWorldRootFactory factory,
            NewGuide1267SourceBinding reviewed, bool create, bool cold, CancellationToken ct)
        {
            var socket = new TcpClient { NoDelay = true };
            await socket.ConnectAsync(IPAddress.Loopback, port, ct);
            var wire = new Wire(socket, catalog);
            var auth = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                NewCharacterLobbyOperation.Authenticate, Credential: credential), ct);
            Check(auth.Accepted && auth.Listing is not null, "actual TCP directory authentication");
            string directoryId = auth.Listing!.DirectoryId;
            string session = auth.SessionId!;
            if (create)
            {
                var made = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                    NewCharacterLobbyOperation.ConfirmCreate, SessionId: session, DirectoryId: directoryId,
                    DirectoryRevision: auth.Listing.Revision, OperationId: Guid.NewGuid(),
                    Name: "1267 TCP Career3", Career: 3), ct);
                Check(made.Accepted && made.Creation?.State == "Committed", "actual directory creates fresh Career3");
                auth = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                    NewCharacterLobbyOperation.List, SessionId: session, DirectoryId: directoryId), ct);
            }
            var row = auth.Listing!.Rows.Single();
            var selected = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                NewCharacterLobbyOperation.Select, SessionId: session, DirectoryId: directoryId,
                DirectoryRevision: auth.Listing.Revision, SlotId: row.SlotId), ct);
            Check(selected.Accepted && selected.Selection is not null, "actual TCP selects schema22 character");
            var agreement = NewDefault1267HostSession.Agreement(new NewDefault1267WorldSelection(startup, reviewed));
            var join = new NewConfiguredWorldJoinRequest(1, NewConfiguredWorldContract.Profile,
                "tcp-default1267", "tcp-default1267", catalog.IdentitySha256, "",
                startup.NpcSource.IdentitySha256, XinWuLin.NewQuest1201.PinnedPolicy.Load(
                    File.ReadAllBytes(policyFile)).Sha256, NewConfiguredAll31CombatProtocol.Mode,
                NewConfiguredAll31CombatProtocol.RegistrySha256, NewConfiguredGuide1203Protocol.Mode,
                NewConfiguredGuide1203Protocol.PolicyId, NewConfiguredManualLevelProtocol.Mode)
            {
                DirectorySelectionId = selected.Selection!.SelectionId,
                DefaultGenericBindingIdentity = startup.Identity,
                Default1267 = agreement,
                TrainingEquipmentMode = NewTrainingEquipmentProtocol.ModeFor(agreement)
            };
            await FrameCodec.WriteJsonAsync(wire.stream, NewConfiguredWorldContract.JoinRequest, join, ct);
            await wire.Until(() => wire.Join?.Accepted == true && wire.Position is not null &&
                wire.DefaultScope?.State == (cold ? "ReadOnly" : "Ready"), ct);
            return wire;
        }

        async Task<NewCharacterLobbyResult> LobbySend(NewCharacterLobbyRequest request, CancellationToken ct)
        {
            await FrameCodec.WriteJsonAsync(stream, NewOrdinaryCharacterLobbyProtocol.Request, request, ct);
            await Until(() => lobby.ContainsKey(request.RequestId), ct);
            return lobby[request.RequestId];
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
                        var lr = NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet.Payload); lobby[lr.RequestId] = lr; break;
                    case NewConfiguredWorldContract.JoinResult:
                        Join = Read<NewConfiguredWorldJoinResult>(packet);
                        if (!Join.Accepted) throw new InvalidOperationException("Join rejected: " + Join.Code);
                        Position = Join.Position; DefaultScope = Join.Default1267; break;
                    case NewConfiguredWorldContract.Roster:
                        var roster = Read<NewConfiguredWorldRosterPage>(packet);
                        if (roster.Page == 0) entities.Clear();
                        foreach (var entity in roster.Entities) entities[entity.Entity.EntityId] = entity;
                        await FrameCodec.WriteJsonAsync(stream, NewConfiguredWorldEntryProtocol.RosterAck,
                            new NewConfiguredWorldRosterAck(roster.MapEpoch, roster.Page), ct);
                        break;
                    case NewConfiguredWorldContract.State:
                        var state = Read<NewConfiguredWorldState>(packet); Position = state.Position;
                        if (state.Default1267 is not null) DefaultScope = state.Default1267;
                        break;
                    case NewConfiguredTalkFamily.Reply:
                        var tr = NewConfiguredTalkFamily.DecodeReply(packet.Payload); talk[tr.RequestId] = tr; break;
                    case NewConfiguredManualLevelProtocol.State:
                    case NewConfiguredManualLevelProtocol.Reply:
                        var mr = Read<NewManualLevelReply>(packet); manual[mr.RequestId] = mr; break;
                    case NewDefault1267Protocol.Response:
                        var dr = NewDefault1267ReplyCodec.Decode(packet.Payload,
                            DefaultScope!.Negotiation, pendingGuideId);
                        guide[dr.RequestId] = dr;
                        if (DefaultScope.State == "Ready")
                            DefaultScope = new(DefaultScope.Negotiation, "Ready", dr.RootRevision, dr.RootSha256);
                        break;
                    case NewConfiguredWorldContract.Rejected:
                        throw new InvalidOperationException("Host rejected: " + Read<NewConfiguredWorldRejected>(packet).Code);
                }
            }
        }
        public async Task Move(double x, double z, CancellationToken ct)
        {
            var before = Position!;
            var route = catalog.FindAuthoritativePath(before.ClientMapId, before.X, before.Z, x, z)
                ?? throw new InvalidOperationException("no authoritative route to source NPC");
            var goal = route[^1];
            if (Math.Abs(before.X - goal.X) < .01 && Math.Abs(before.Z - goal.Z) < .01) return;
            await FrameCodec.WriteJsonAsync(stream, NewConfiguredWorldContract.MoveRequest,
                new NewConfiguredWorldMoveRequest(before.MapEpoch, before.Revision, x, z), ct);
            await Until(() => Position!.Revision > before.Revision && Math.Abs(Position.X - goal.X) < .01 &&
                Math.Abs(Position.Z - goal.Z) < .01, ct);
        }
        NewTalkFamilyScope Scope(uint questId, NewTalkFamilyNpc npc)
        {
            var p = Position!; var id = npc.Identity;
            if (!entities.TryGetValue((uint)id.EntityId, out var entity)) throw new InvalidOperationException("source NPC absent from roster");
            return new(questId, Join!.Default1267!.Negotiation.CharacterId,
                Join.Default1267!.Negotiation.ConnectionGeneration, p.ClientMapId, p.MapEpoch, p.Revision,
                (uint)id.EntityId, id.SpawnId, id.PrototypeId, entity.Generation, id.SourceSha256, -1, "");
        }
        async Task<NewTalkFamilyReply> TalkSend(NewTalkFamilyRequest request, CancellationToken ct)
        {
            await FrameCodec.WriteJsonAsync(stream, NewConfiguredTalkFamily.Request, request, ct);
            await Until(() => talk.ContainsKey(request.RequestId), ct); return talk[request.RequestId];
        }
        public Task<NewTalkFamilyReply> TalkInspect(uint quest, NewTalkFamilyNpc npc, string binding, CancellationToken ct) =>
            TalkSend(new(1, NewConfiguredTalkFamily.Mode, binding, quest, ++talkId,
                NewTalkFamilyOperation.Inspect, Scope(quest, npc)), ct);
        public Task<NewTalkFamilyReply> TalkExecute(NewTalkFamilyReply r, string binding, CancellationToken ct) =>
            TalkSend(new(1, NewConfiguredTalkFamily.Mode, binding, r.QuestId, ++talkId,
                NewTalkFamilyOperation.Execute, r.Scope!, r.Capability!.Action, r.Capability.Token), ct);
        public Task<NewTalkFamilyReply> TalkAck(NewTalkFamilyReply r, string binding, CancellationToken ct)
        {
            var p = r.Page!;
            return TalkSend(new(1, NewConfiguredTalkFamily.Mode, binding, r.QuestId, ++talkId,
                NewTalkFamilyOperation.Acknowledge, r.Scope!, "Talk", DeliveryId: p.DeliveryId,
                ConditionIndex: p.ConditionIndex, GroupId: p.GroupId, DialogueId: p.DialogueId,
                PageIndex: p.Index, CompletionNonce: p.CompletionNonce), ct);
        }
        public async Task<NewManualLevelReply> Manual(NewManualLevelOperation op, CancellationToken ct, Guid cap = default)
        {
            var p = Position!; long id = ++manualId;
            await FrameCodec.WriteJsonAsync(stream, NewConfiguredManualLevelProtocol.Action,
                new NewManualLevelRequest(1, id, p.ClientMapId, p.MapEpoch, p.Revision, op, cap), ct);
            await Until(() => manual.ContainsKey(id), ct); return manual[id];
        }
        public async Task<NewDefault1267Reply> Default(string op, long entity, CancellationToken ct,
            string token = "", int pageIndex = -1)
        {
            var scope = DefaultScope!; long id = ++guideId;
            pendingGuideId = id;
            var n = scope.Negotiation;
            long rootRevision = scope.RootRevision ?? checkpointRevision;
            string rootHash = scope.RootSha256 ?? checkpointHash;
            var request = new NewDefault1267Request(1, n.Mode, 1267, n.ManifestIdentity, n.BindingIdentity,
                n.CharacterId, n.ConnectionGeneration, n.MapEpoch, id, rootRevision,
                rootHash, op, entity, token, pageIndex);
            await FrameCodec.WriteJsonAsync(stream, NewDefault1267Protocol.Request, request, ct);
            await Until(() => guide.ContainsKey(id), ct); return guide[id];
        }
        public void Dispose() => client.Dispose();
    }
}
