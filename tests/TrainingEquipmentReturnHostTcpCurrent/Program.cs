using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;

static class Program
{
    static int checks;
    static void Check(bool condition, string label)
    {
        if (!condition) throw new InvalidOperationException("ASSERT: " + label);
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
        string fresh = Path.GetFullPath(args[0]);
        if (Directory.Exists(fresh) || File.Exists(fresh)) throw new IOException("fixture parent must be fresh");
        Directory.CreateDirectory(fresh);
        string repo = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../.."));
        string config = Path.Combine(repo, "config/new-configured-world");
        string worldConfig = Path.Combine(repo, "config/configured-world/maps.NEW168-170.v1.json");
        var catalog = NewConfiguredWorldCatalog.Load(worldConfig, Path.Combine(repo, "client/assets/maps"),
            NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest, semanticIdentity: true);
        var population = NewConfiguredPopulationCatalog.Load(Path.Combine(config, "population.packed.v1.json"), semanticIdentity: true);
        var portals = Array.Empty<NewConfiguredPortal>();
        var travel = new NewConfiguredWorldTravel(catalog, portals, false);
        var startup = NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,
            Path.Combine(config, "npc-readonly-source.v1.json.gz"));
        var reviewed = NewGuide1267SourceBinding.Compile(
            File.ReadAllBytes(Path.Combine(repo, "config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),
            File.ReadAllBytes(Path.Combine(config, "npc-readonly-source.v1.json.gz")));
        var selection = new NewDefault1267WorldSelection(startup, reviewed);
        string policyFile = Path.Combine(config, "quest1201-new-policy.v1.json");
        string registryFile = Path.Combine(config, "all31-monster-registry.v1.json");
        var factory = new NewDefault1267CharacterWorldRootFactory(catalog, 25, policyFile, registryFile,
            population.IdentitySha256, startup.NpcSource.IdentitySha256, startup, selection);
        string directoryRoot = Path.Combine(fresh, "directory");
        string credential = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        using var directory = NewOrdinaryCharacterDirectory.CreateFresh(directoryRoot, factory, credential);
        using var stop = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        int port = Port();
        var host = NewOrdinaryCharacterLobbyHost.RunOwnedAsync(port, directory, catalog, population, travel,
            startup.NpcSource, stop.Token, inventoryReadEnabled: true);
        try
        {
            using var wire = await Wire.CreateAndJoin(port, credential, catalog, startup, policyFile, reviewed, stop.Token);
            Check(wire.Position?.ClientMapId == 25 && wire.TrainingEquipmentMode == NewTrainingEquipmentProtocol.Default1267Mode &&
                wire.Join?.InventoryReadMode == NewConfiguredInventoryRead.Mode,
                "real Host negotiates current schema22 training equipment on map25");

            var npc = population.AllEntities.Single(x => x.EntityId == NewTrainingEquipmentProtocol.TrainingNpcEntity);
            await wire.Move(npc.X, npc.Z, stop.Token);
            Check(Math.Pow(wire.Position!.X - npc.X, 2) + Math.Pow(wire.Position.Z - npc.Z, 2) <= 4,
                "real Host movement reaches the pinned training NPC contact radius");

            var owner = wire.Owner(1);
            var initial = await wire.EquipmentSend(wire.Request(owner, NewTrainingEquipmentOperation.Read), stop.Token);
            Check(initial.Accepted && initial.Code == "state" && initial.State is { Claimed: false, OwnedQuantity: 0, Equipped: false },
                "real TCP equipment Read returns the fresh server-owned snapshot");

            var claimPrepare = wire.Request(owner, NewTrainingEquipmentOperation.Prepare, NewTrainingEquipmentAction.Claim,
                initial.State!.StoreRevision, initial.State.AggregateSha256, npc: NewTrainingEquipmentProtocol.TrainingNpcEntity);
            var preparedClaim = await wire.EquipmentSend(claimPrepare, stop.Token);
            Check(preparedClaim.Accepted && preparedClaim.Code == "prepared" && preparedClaim.Prompt?.Action == NewTrainingEquipmentAction.Claim,
                "real TCP Claim Prepare issues the server capability after NPC contact");
            var claimConfirm = wire.Request(owner, NewTrainingEquipmentOperation.Confirm, NewTrainingEquipmentAction.Claim,
                preparedClaim.State!.StoreRevision, preparedClaim.State.AggregateSha256, preparedClaim.Prompt!.Ticket,
                NewTrainingEquipmentProtocol.TrainingNpcEntity);
            var claimed = await wire.EquipmentSend(claimConfirm, stop.Token);
            Check(claimed.Accepted && claimed.Code == "committed" && claimed.State is { Claimed: true, OwnedQuantity: 1, Equipped: false } &&
                NewTrainingEquipmentProtocol.Hex(claimed.State.LastOperationReceiptSha256),
                "real TCP Claim Confirm persists exactly one server receipt");
            var duplicateClaim = await wire.EquipmentSend(claimConfirm, stop.Token, resendSameId: true);
            Check(!duplicateClaim.Accepted && duplicateClaim.Code == "Rejected:request_replay" &&
                duplicateClaim.State?.StoreRevision == claimed.State!.StoreRevision &&
                duplicateClaim.State.LastOperationReceiptSha256 == claimed.State.LastOperationReceiptSha256,
                "real Host rejects an exact duplicate Confirm request without a second receipt");
            var duplicateClaimNewRequest = wire.Request(owner, NewTrainingEquipmentOperation.Confirm,
                NewTrainingEquipmentAction.Claim, claimed.State!.StoreRevision, claimed.State.AggregateSha256,
                preparedClaim.Prompt!.Ticket, NewTrainingEquipmentProtocol.TrainingNpcEntity);
            var duplicateClaimNewSequence = await wire.EquipmentSend(duplicateClaimNewRequest, stop.Token);
            Check(!duplicateClaimNewSequence.Accepted && duplicateClaimNewSequence.Code == "Rejected:not_ready_or_ineligible",
                "real Host rejects a fresh-sequence replay of the consumed Claim capability");
            var claimAfterReplayRead = await wire.EquipmentSend(wire.Request(owner, NewTrainingEquipmentOperation.Read), stop.Token);
            Check(claimAfterReplayRead.State is { } claimReplayState &&
                claimReplayState.StoreRevision == claimed.State.StoreRevision &&
                claimReplayState.LastOperationReceiptSha256 == claimed.State.LastOperationReceiptSha256,
                "Claim capability replay leaves the persisted revision and receipt unchanged");

            var equipPrepare = wire.Request(owner, NewTrainingEquipmentOperation.Prepare, NewTrainingEquipmentAction.Equip,
                claimed.State!.StoreRevision, claimed.State.AggregateSha256);
            var preparedEquip = await wire.EquipmentSend(equipPrepare, stop.Token);
            Check(preparedEquip.Accepted && preparedEquip.Code == "prepared" && preparedEquip.Prompt?.Action == NewTrainingEquipmentAction.Equip,
                "real TCP Equip Prepare issues a capability from the committed claim");
            var equipConfirm = wire.Request(owner, NewTrainingEquipmentOperation.Confirm, NewTrainingEquipmentAction.Equip,
                preparedEquip.State!.StoreRevision, preparedEquip.State.AggregateSha256, preparedEquip.Prompt!.Ticket);
            var equipped = await wire.EquipmentSend(equipConfirm, stop.Token);
            Check(equipped.Accepted && equipped.Code == "committed" && equipped.State is { Claimed: true, OwnedQuantity: 1, Equipped: true } &&
                NewTrainingEquipmentProtocol.Hex(equipped.State.LastOperationReceiptSha256) &&
                equipped.State.LastOperationReceiptSha256 != claimed.State.LastOperationReceiptSha256,
                "real TCP Equip Confirm persists one new receipt while conserving owned quantity");
            var duplicateEquip = await wire.EquipmentSend(equipConfirm, stop.Token, resendSameId: true);
            Check(!duplicateEquip.Accepted && duplicateEquip.Code == "Rejected:request_replay" &&
                duplicateEquip.State?.StoreRevision == equipped.State!.StoreRevision &&
                duplicateEquip.State.LastOperationReceiptSha256 == equipped.State.LastOperationReceiptSha256,
                "real Host rejects the repeated Equip Confirm without changing the committed receipt");
            var duplicateEquipNewRequest = wire.Request(owner, NewTrainingEquipmentOperation.Confirm,
                NewTrainingEquipmentAction.Equip, equipped.State!.StoreRevision, equipped.State.AggregateSha256,
                preparedEquip.Prompt!.Ticket);
            var duplicateEquipNewSequence = await wire.EquipmentSend(duplicateEquipNewRequest, stop.Token);
            Check(!duplicateEquipNewSequence.Accepted && duplicateEquipNewSequence.Code == "Rejected:not_ready_or_ineligible",
                "real Host rejects a fresh-sequence replay of the consumed Equip capability");
            var equipAfterReplayRead = await wire.EquipmentSend(wire.Request(owner, NewTrainingEquipmentOperation.Read), stop.Token);
            Check(equipAfterReplayRead.State is { } equipReplayState &&
                equipReplayState.StoreRevision == equipped.State.StoreRevision &&
                equipReplayState.LastOperationReceiptSha256 == equipped.State.LastOperationReceiptSha256,
                "Equip capability replay leaves the persisted revision and receipt unchanged");

            // Equivalent network step to the admitted manual return path: after the confirmed Equip,
            // open the read-only inventory with the same owner and request a fresh server snapshot.
            var readOwner = wire.InventoryOwner(owner);
            var inventoryState = new NewConfiguredInventoryReadClientState();
            inventoryState.Activate(readOwner, NewConfiguredInventoryRead.Mode);
            var readRequest = inventoryState.Refresh(readOwner) ?? throw new InvalidOperationException("fresh inventory read was not issued");
            var inventoryReply = await wire.InventorySend(readRequest, stop.Token);
            Check(inventoryReply.Status == "Page" && inventoryReply.RequestId == readRequest.RequestId &&
                inventoryReply.Scope is { } inventoryScope && inventoryScope.CharacterId == equipped.State!.Owner.CharacterId &&
                inventoryScope.ConnectionGeneration == equipped.State.Owner.Connection && inventoryScope.MapId == equipped.State.Owner.Map &&
                inventoryScope.MapEpoch == equipped.State.Owner.Epoch && inventoryScope.StoreRevision == equipped.State.StoreRevision &&
                inventoryScope.AggregateSha256 == equipped.State.AggregateSha256 && inventoryScope.InventorySha256 == equipped.State.InventorySha256,
                "same-owner fresh Host/TCP inventory read matches the confirmed equipment root");
            Check(inventoryState.Receive(new(readOwner.Transport, readOwner.LocalGeneration, readOwner.ReceiveGeneration), readOwner, true,
                    NewConfiguredInventoryRead.EncodeReply(inventoryReply)) && inventoryState.Status == "Confirmed" &&
                inventoryState.Display(readOwner)?.Scope.StoreRevision == equipped.State.StoreRevision,
                "current inventory client state accepts the real Host/TCP post-confirm snapshot");

            // A future-revision owner is deliberately invalid relative to the Host's live owner;
            // this covers rejection UI state, not an ordinary healthy-session read failure.
            var futureOwner = readOwner with { Source = readOwner.Source with { WorldRevision = checked(readOwner.Source.WorldRevision + 1) } };
            var rejectedState = new NewConfiguredInventoryReadClientState();
            rejectedState.Activate(futureOwner, NewConfiguredInventoryRead.Mode);
            var rejectedRequest = rejectedState.Refresh(futureOwner) ?? throw new InvalidOperationException("rejected-scope read was not issued");
            var rejectedReply = await wire.InventorySend(rejectedRequest, stop.Token);
            Check(rejectedReply.Status == "Rejected" && rejectedReply.Code == "request_scope" && rejectedReply.RequestOwner == rejectedRequest.Owner,
                "Host rejects inventory read scoped beyond its live world revision");
            Check(rejectedState.Receive(new(futureOwner.Transport, futureOwner.LocalGeneration, futureOwner.ReceiveGeneration), futureOwner, true,
                    NewConfiguredInventoryRead.EncodeReply(rejectedReply)) && rejectedState.Status == "Rejected" &&
                rejectedState.Display(futureOwner) is null,
                "current inventory client state consumes Host rejection without exposing a snapshot");
            Console.WriteLine($"TRAINING_EQUIPMENT_RETURN_HOST_TCP_CURRENT PASS {checks}");
            return 0;
        }
        finally
        {
            stop.Cancel();
            try { await host; } catch (OperationCanceledException) { }
        }
    }

    sealed class Wire : IDisposable
    {
        readonly TcpClient client;
        readonly NetworkStream stream;
        readonly NewConfiguredWorldCatalog catalog;
        readonly NewDefault1267Agreement agreement;
        readonly Dictionary<long, NewCharacterLobbyResult> lobby = [];
        readonly Dictionary<long, NewTrainingEquipmentReply> equipment = [];
        readonly Dictionary<long, NewInventoryReadReply> inventory = [];
        long lobbyId, equipmentId;
        public NewConfiguredWorldJoinResult? Join { get; private set; }
        public NewConfiguredWorldPosition? Position { get; private set; }
        public NewDefault1267RootScope? DefaultScope { get; private set; }
        public string? TrainingEquipmentMode => Join?.TrainingEquipmentMode;
        public object TransportIdentity => client;

        Wire(TcpClient client, NewConfiguredWorldCatalog catalog, NewDefault1267Agreement agreement)
        { this.client = client; stream = client.GetStream(); this.catalog = catalog; this.agreement = agreement; }

        public static async Task<Wire> CreateAndJoin(int port, string credential, NewConfiguredWorldCatalog catalog,
            NewDefaultGenericQuestStartup startup, string policyFile, NewGuide1267SourceBinding reviewed, CancellationToken ct)
        {
            var socket = new TcpClient { NoDelay = true };
            await socket.ConnectAsync(IPAddress.Loopback, port, ct);
            var agreement = NewDefault1267HostSession.Agreement(new NewDefault1267WorldSelection(startup, reviewed));
            var wire = new Wire(socket, catalog, agreement);
            var auth = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                NewCharacterLobbyOperation.Authenticate, Credential: credential), ct);
            Check(auth.Accepted && auth.Listing is not null, "actual TCP directory authentication");
            string directoryId = auth.Listing!.DirectoryId;
            string session = auth.SessionId!;
            var made = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                NewCharacterLobbyOperation.ConfirmCreate, SessionId: session, DirectoryId: directoryId,
                DirectoryRevision: auth.Listing.Revision, OperationId: Guid.NewGuid(), Name: "EquipTCP3", Career: 3), ct);
            Check(made.Accepted && made.Creation?.State == "Committed",
                $"actual TCP creates an isolated schema22 Career3 character (accepted={made.Accepted}, code={made.Code}, state={made.Creation?.State})");
            auth = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                NewCharacterLobbyOperation.List, SessionId: session, DirectoryId: directoryId), ct);
            var row = auth.Listing!.Rows.Single();
            var selected = await wire.LobbySend(new(1, NewOrdinaryCharacterLobbyProtocol.Mode, ++wire.lobbyId,
                NewCharacterLobbyOperation.Select, SessionId: session, DirectoryId: directoryId,
                DirectoryRevision: auth.Listing.Revision, SlotId: row.SlotId), ct);
            Check(selected.Accepted && selected.Selection is not null, "actual TCP selects the fresh isolated character");
            var join = new NewConfiguredWorldJoinRequest(1, NewConfiguredWorldContract.Profile,
                "tcp-training-equipment", "tcp-training-equipment", catalog.IdentitySha256, "",
                startup.NpcSource.IdentitySha256, XinWuLin.NewQuest1201.PinnedPolicy.Load(File.ReadAllBytes(policyFile)).Sha256,
                NewConfiguredAll31CombatProtocol.Mode, NewConfiguredAll31CombatProtocol.RegistrySha256,
                NewConfiguredGuide1203Protocol.Mode, NewConfiguredGuide1203Protocol.PolicyId,
                NewConfiguredManualLevelProtocol.Mode)
            {
                DirectorySelectionId = selected.Selection!.SelectionId,
                DefaultGenericBindingIdentity = startup.Identity,
                Default1267 = agreement,
                TrainingEquipmentMode = NewTrainingEquipmentProtocol.ModeFor(agreement),
                InventoryReadMode = NewConfiguredInventoryRead.Mode
            };
            await FrameCodec.WriteJsonAsync(wire.stream, NewConfiguredWorldContract.JoinRequest, join, ct);
            await wire.Until(() => wire.Join?.Accepted == true && wire.Position is not null &&
                wire.DefaultScope?.State == "Ready" && wire.Join.TrainingEquipmentMode == NewTrainingEquipmentProtocol.Default1267Mode, ct);
            return wire;
        }

        async Task<NewCharacterLobbyResult> LobbySend(NewCharacterLobbyRequest request, CancellationToken ct)
        {
            await FrameCodec.WriteJsonAsync(stream, NewOrdinaryCharacterLobbyProtocol.Request, request, ct);
            await Until(() => lobby.ContainsKey(request.RequestId), ct);
            return lobby[request.RequestId];
        }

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
                        Join = JsonSerializer.Deserialize<NewConfiguredWorldJoinResult>(packet.Payload, NewConfiguredWorldContract.Json)
                            ?? throw new InvalidDataException("empty join result");
                        if (!Join.Accepted) throw new InvalidOperationException("Join rejected: " + Join.Code);
                        Position = Join.Position; DefaultScope = Join.Default1267; break;
                    case NewConfiguredWorldContract.Roster:
                        var roster = JsonSerializer.Deserialize<NewConfiguredWorldRosterPage>(packet.Payload, NewConfiguredWorldContract.Json)
                            ?? throw new InvalidDataException("empty roster");
                        await FrameCodec.WriteJsonAsync(stream, NewConfiguredWorldEntryProtocol.RosterAck,
                            new NewConfiguredWorldRosterAck(roster.MapEpoch, roster.Page), ct);
                        break;
                    case NewConfiguredWorldContract.State:
                        var state = JsonSerializer.Deserialize<NewConfiguredWorldState>(packet.Payload, NewConfiguredWorldContract.Json)
                            ?? throw new InvalidDataException("empty world state");
                        Position = state.Position;
                        if (state.Default1267 is not null) DefaultScope = state.Default1267;
                        break;
                    case NewTrainingEquipmentProtocol.Reply:
                        var reply = NewTrainingEquipmentProtocol.DecodeReply(packet.Payload, agreement);
                        equipment[reply.RequestId] = reply; break;
                    case NewConfiguredInventoryRead.Reply:
                        var inventoryReply = NewConfiguredInventoryRead.DecodeReply(packet.Payload);
                        inventory[inventoryReply.RequestId] = inventoryReply; break;
                    case NewConfiguredWorldContract.Rejected:
                        var rejected = JsonSerializer.Deserialize<NewConfiguredWorldRejected>(packet.Payload, NewConfiguredWorldContract.Json);
                        throw new InvalidOperationException("Host rejected: " + rejected?.Code);
                }
            }
        }

        public async Task Move(double x, double z, CancellationToken ct)
        {
            var before = Position ?? throw new InvalidOperationException("world position unavailable");
            var route = catalog.FindAuthoritativePath(before.ClientMapId, before.X, before.Z, x, z)
                ?? throw new InvalidOperationException("no authoritative route to training NPC");
            var goal = route[^1];
            if (Math.Abs(before.X - goal.X) < .01 && Math.Abs(before.Z - goal.Z) < .01) return;
            await FrameCodec.WriteJsonAsync(stream, NewConfiguredWorldContract.MoveRequest,
                new NewConfiguredWorldMoveRequest(before.MapEpoch, before.Revision, x, z), ct);
            await Until(() => Position is { } p && p.Revision > before.Revision &&
                Math.Abs(p.X - goal.X) < .01 && Math.Abs(p.Z - goal.Z) < .01, ct);
        }

        public NewTrainingEquipmentOwner Owner(long lifeSequence)
        {
            var position = Position ?? throw new InvalidOperationException("world position unavailable");
            var negotiation = DefaultScope?.Negotiation ?? throw new InvalidOperationException("equipment negotiation unavailable");
            return new(negotiation.CharacterId, negotiation.ConnectionGeneration, position.ClientMapId,
                position.MapEpoch, position.Revision, lifeSequence);
        }

        public NewInventoryClientOwner InventoryOwner(NewTrainingEquipmentOwner owner) => new(client, 1, 1,
            new(owner.CharacterId, owner.Connection, owner.Map, owner.Epoch, owner.WorldRevision));

        public NewTrainingEquipmentRequest Request(NewTrainingEquipmentOwner owner, NewTrainingEquipmentOperation operation,
            NewTrainingEquipmentAction action = NewTrainingEquipmentAction.None, long revision = -1, string sha = "",
            Guid ticket = default, uint npc = 0) => new(1, NewTrainingEquipmentProtocol.Default1267Mode,
                checked(++equipmentId), owner, operation, action, revision, sha, ticket, npc)
            { Default1267 = agreement };

        public async Task<NewTrainingEquipmentReply> EquipmentSend(NewTrainingEquipmentRequest request,
            CancellationToken ct, bool resendSameId = false)
        {
            if (resendSameId) equipment.Remove(request.RequestId);
            if (!NewTrainingEquipmentProtocol.Shape(request, agreement))
                throw new InvalidDataException("fixture equipment request did not pass local wire-shape validation");
            byte[] payload = NewTrainingEquipmentProtocol.EncodeRequest(request, agreement);
            _ = NewTrainingEquipmentProtocol.DecodeRequest(payload, agreement);
            await FrameCodec.WriteAsync(stream, NewTrainingEquipmentProtocol.Request, payload, ct);
            await Until(() => equipment.ContainsKey(request.RequestId), ct);
            return equipment[request.RequestId];
        }

        public async Task<NewInventoryReadReply> InventorySend(NewInventoryReadRequest request, CancellationToken ct)
        {
            if (!NewConfiguredInventoryRead.RequestShape(request))
                throw new InvalidDataException("fixture inventory request did not pass local wire-shape validation");
            byte[] payload = NewConfiguredInventoryRead.EncodeRequest(request);
            _ = NewConfiguredInventoryRead.DecodeRequest(payload);
            inventory.Remove(request.RequestId);
            await FrameCodec.WriteAsync(stream, NewConfiguredInventoryRead.Request, payload, ct);
            await Until(() => inventory.ContainsKey(request.RequestId), ct);
            return inventory[request.RequestId];
        }

        public void Dispose() => client.Dispose();
    }
}
