using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using HostMaps = Jianxia2.BusinessHost.FactionTravel.AdventureMapCatalog;

// QA-only adaptation of the R6 original in-process executor fixture.
// CreateFresh uses original creation/setup executors. OpenExistingCopy never opens
// the historical source for writing: it copies exact bytes into a fresh private
// directory, then opens that file through the original complete cold bridge.
// Accounts, selected callers and authentication tickets are explicit stand-ins.
// No actual authentication, TCP, BusinessServer dispatch or client is claimed.

internal sealed record HostFixtureOwner(CombatTestCaller Caller, string TestIdentityStandIn)
{
    internal uint Id => Caller.CharacterId;
}

internal sealed record HostFixtureCommand(CombatTestActionRequest Request, CombatTestResult Result);
internal sealed record HostFixtureSnapshot(byte[] Bytes, OnlineState State, bool MatchesLiveSnapshot);
internal sealed record HostFixtureStagedCommand(OnlineState Candidate, CombatTestActionRequest Request,
    StoredCombatTestReceipt Receipt, string SourceSha256);

internal sealed class HostFixture : IDisposable
{
    internal const string EvidenceScope = "original in-process executors and copied cold saves; caller/ticket stand-ins; no TCP/authentication proof";
    private readonly object gate = new();
    private readonly Dictionary<uint, HostFixtureOwner> selected = [];
    private readonly HashSet<uint> created = [];
    private long nextPeerId;
    private string requestedMovementSession = "";
    private bool disposed;

    internal string SaveDirectory { get; }
    internal string SaveFile => Path.Combine(SaveDirectory, "business-world.json");
    internal TimeProvider Time { get; }
    internal TransferWorldCatalog Worlds { get; }
    internal AdventureNavigation Navigation { get; }
    internal HostMaps Maps { get; }
    internal CombatTestMapCatalog CombatMap { get; }
    internal CombatTestCombatRules Rules { get; }
    internal BusinessStore Store { get; }
    internal NpcLearningService Npc { get; }
    internal AdventureCreationService Creation { get; }
    internal AdventureMovementService Movement { get; }
    internal CombatTestItemPolicy Items { get; }
    internal CombatTestCombatService CombatExecutor { get; }
    internal CombatTestService Commands { get; }
    // SelectionCandidate's originalNpc parameter means this actual service,
    // whose Open/View provide the original menu lease, not NpcLearningService.
    internal CombatTestService OriginalNpc => Commands;
    internal Capacity1228HostColdBridge ColdBridge { get; }

    internal static HostFixture CreateFresh(string sourceRoot, string mapsPackage,
        string freshSaveDirectory, TimeProvider? time = null) =>
        new(sourceRoot, mapsPackage, freshSaveDirectory, time ?? TimeProvider.System, existingCopy: false);

    internal static HostFixture OpenExistingCopy(string sourceRoot, string mapsPackage,
        string existingSaveFile, string freshSaveDirectory, TimeProvider? time = null)
    {
        string source = Path.GetFullPath(existingSaveFile), destination = Path.GetFullPath(freshSaveDirectory);
        if (Directory.Exists(destination) || File.Exists(destination))
            throw new InvalidOperationException("fixture_fresh_copy_directory_required");
        byte[] bytes = BoundedFile.Read(source, Capacity1228ByteBudget.WholeLimit);
        Directory.CreateDirectory(destination);
        File.WriteAllBytes(Path.Combine(destination, "business-world.json"), bytes);
        var opened = new HostFixture(sourceRoot, mapsPackage, destination, time ?? TimeProvider.System, existingCopy: true);
        try
        {
            Require(File.ReadAllBytes(source).AsSpan().SequenceEqual(bytes), "source_file_changed_during_copy");
            Require(opened.Store.CapacityWriteAttemptEpoch == 0 && opened.Snapshot().MatchesLiveSnapshot,
                "copy_open_is_no_write_complete_cold");
            return opened;
        }
        catch { opened.Dispose(); throw; }
    }

    private HostFixture(string sourceRoot, string mapsPackage, string freshSaveDirectory, TimeProvider time, bool existingCopy)
    {
        SaveDirectory = Path.GetFullPath(freshSaveDirectory);
        if (!existingCopy && (Directory.Exists(SaveDirectory) || File.Exists(SaveDirectory)))
            throw new InvalidOperationException("fixture_fresh_save_directory_required");
        Time = time;
        string Root(string component) => Path.Combine(sourceRoot, "server-business", "Online", component, "Resources");
        Navigation = AdventureNavigation.Load(Path.Combine(Root("Adventure"), "quanzhou-navigation.json.gz"));
        CombatMap = CombatTestMapCatalog.Load(Root("CombatTestMap"));
        Maps = new(Navigation, null, CombatMap.Navigation);
        Rules = CombatTestCombatRules.Load(null);
        Items = new(Root("CombatTestItems"));
        CombatExecutor = new(CombatMap, Rules) { Passive1228Navigation = Maps };
        Worlds = TransferWorldCatalog.Load(mapsPackage, new[] { 105 });
        ColdBridge = new(CombatExecutor, Maps);
        try
        {
            Store = new(SaveDirectory, Worlds.Snapshot().Select(w => w.Map).ToHashSet(), Maps,
                combatTestEnabled: true, passive1228Enabled: false,
                passive1228CreatedUnixMs: Time.GetUtcNow().ToUnixTimeMilliseconds(), passive1228CapacityV3: true, capacityColdBridge: existingCopy ? ColdBridge : null);
        }
        catch { Worlds.Dispose(); throw; }
        NpcLearningService? ownedNpc = null;
        try
        {
            Npc = ownedNpc = new(Path.Combine(sourceRoot, "server-business", "ModernLua", "data", "npc-learning"),
                Store.State.Gameplay, Path.Combine(SaveDirectory, "business-history"), state =>
                {
                    if (!ReferenceEquals(state, Store.State.Gameplay)) throw new InvalidOperationException("fixture_gameplay_identity_changed");
                    Store.Save();
                }, Worlds, Time, entry => OnlineSnapshotCapacity.NpcAdmission(Store.State, entry));
            Creation = new(Store, Npc, Time, Maps.Contains);
            Movement = new(Store.State, Navigation, Store.Save, MovementAdmissionStandIn, Time, Maps);
            Commands = new(Store, true, AuthorizeStandIn, ContactStandIn, OtherSourcesSaved, Time);
            Commands.ApplyExtraCommand = (state, id, q, now) => CombatTestItemPolicy.Handles(q.Action)
                ? Items.Apply(state, id, q.Action, q.ItemInstanceId, q.ItemGeneration, q.EquipmentSlot, q.OperationId, now)
                : CombatExecutor.Apply(state, id, q, now);
            Commands.PrepareExtraPublication = (next, id, _) =>
                next.AdventurePlayers[id].Position.Map == Store.State.AdventurePlayers[id].Position.Map
                    ? (() => { }, () => { })
                    : Npc.PrepareAdventureTransferMembership(new(id, next.Gameplay.Actors[id].Generation), next.AdventurePlayers[id].Position.Map);
            Commands.DecorateState = (state, id, view) => view with
            {
                Items = CombatTestItemPolicy.View(state, id, Now),
                Combat = CombatExecutor.Snapshot(state, id, Now),
                EquippedWeaponType = CombatTestItemPolicy.EquippedStats(state.AdventurePlayers[id]).WeaponType,
                ItemCatalogSha256 = CombatTestItemPolicy.CatalogSha256,
                CombatManaCost = Rules.ManaCost, CombatStaminaCost = Rules.StaminaCost, CombatCooldownMs = Rules.CooldownMs
            };
            // Use the real geometry guard and concrete v3 cold bridge. Calling
            // original Validate(state,id) in v3 would correctly reject the mode.
            Store.ValidateCombatTestExtra = ValidateGeometry;
            ColdBridge.InstallValidation(Store);
            Require(Store.State.Version == 3 && Store.State.Capacity1228World is not null
                && Store.State.Passive1228World is null && (existingCopy || Store.State.Capacity1228World.Owners.Count == 0), "explicit_v3");
        }
        catch { ownedNpc?.Dispose(); Store.Dispose(); Worlds.Dispose(); throw; }
    }

    private long Now => Time.GetUtcNow().ToUnixTimeMilliseconds();
    private static string Nonce() => Guid.NewGuid().ToString("N");
    private static void Require(bool value, string label)
    { if (!value) throw new InvalidOperationException("fixture_" + label); }
    private void Guard() => ObjectDisposedException.ThrowIf(disposed, this);
    private void RequireUnselectedSetup()
    {
        Guard();
        Require(Store.State.Capacity1228World is { Owners.Count: 0 }, "selected_v3_publication_not_integrated");
    }
    private void RequireSelected(HostFixtureOwner owner) =>
        Require(selected.TryGetValue(owner.Id, out var actual) && actual == owner, "caller_stand_in_not_selected");
    private bool OtherSourcesSaved() => Npc.IsSaved && Movement.IsSaved;

    // This is deliberately not BusinessServer.CombatTestAuthority: it has no
    // real Peer, ticket store, transport, travel readiness, or authentication.
    private string? AuthorizeStandIn(CombatTestCaller caller, bool mutation)
    {
        if (disposed || !selected.TryGetValue(caller.CharacterId, out var owner) || owner.Caller != caller ||
            !Store.State.Characters.TryGetValue(caller.CharacterId, out var character) || character.Account != caller.Account ||
            !Store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) || player.CharacterGeneration != caller.Generation ||
            !Store.State.Gameplay.Actors.TryGetValue(caller.CharacterId, out var actor) || actor.Generation != caller.Generation)
            return "fixture_caller_stand_in_owner_required";
        if (!mutation) return null;
        if (!OtherSourcesSaved()) return "fixture_source_save_pending";
        var movement = Movement.State(caller.CharacterId, caller.PeerId);
        if (movement is null || movement.Session != requestedMovementSession) return "fixture_movement_session_stale";
        if (!movement.Saved || movement.Moving || !Movement.IsFullyStopped(caller.CharacterId, caller.PeerId))
            return "fixture_movement_active";
        if (Npc.HasOwnedInteraction(new(caller.CharacterId, caller.Generation)) || Store.PendingWantedMapEntry is not null || actor.Travel?.PartyId is not null)
            return "fixture_actor_busy";
        return null;
    }
    private string? MovementAdmissionStandIn(uint id) =>
        !selected.ContainsKey(id) ? "fixture_selected_owner_required" :
        !Npc.IsSaved || Store.WholeTransitionUnpublished ? "fixture_source_save_pending" : null;
    private string? ContactStandIn(CombatTestCaller caller)
    {
        // Same geometry predicate as private BusinessServer.CombatTestContact;
        // an explicit fixture adapter, not evidence that its dispatch was called.
        var at = new Vec3(76, 0, 79);
        if (!Store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) || player.Position.Map != 100 ||
            !Navigation.Contains(player.Position) || !AdventureNavigation.TryQuantize(at.X, at.Z, out var npc) ||
            AdventureNavigation.Distance(AdventureNavigation.Project(player.Position), at) > AdventureNavigation.InteractionRadius ||
            !Navigation.ContainsSegment(player.Position, npc)) return "fixture_npc_out_of_range";
        return null;
    }
    private void ValidateGeometry(OnlineState state)
    {
        if (state.CombatTestWorld is null) return;
        foreach (uint id in state.CombatTestWorld.Players.Keys)
        {
            var player = state.AdventurePlayers[id];
            Require(Maps.BindingMatches(player) && Maps.Contains(player.Position) &&
                (state.CombatTestWorld.Players[id].Combat is not { } combat || Maps.Contains(combat.ReturnPosition)), "history_geometry");
        }
    }

    // Registry-only operation. Original movement binding is an explicit next step,
    // so startup authority and ever-bound witnesses can be tested independently.
    internal HostFixtureOwner SelectStoredOwnerStandIn(uint id, string? authenticationStandIn = null)
    {
        lock (gate)
        {
            Guard(); Require(!selected.ContainsKey(id), "stored_owner_already_selected");
            var character = Store.State.Characters[id];
            var player = Store.State.AdventurePlayers[id];
            string auth = authenticationStandIn ?? ColdBridge.Validate(Store.State)[id].Current.AuthenticationSession;
            var owner = new HostFixtureOwner(new CombatTestCaller(id, player.CharacterGeneration,
                character.Account, checked(++nextPeerId)), auth);
            selected.Add(id, owner); created.Add(id); return owner;
        }
    }
    internal AdventureMovementState BindMovement(HostFixtureOwner owner)
    {
        lock (gate) { Guard(); RequireSelected(owner); return Movement.Bind(owner.Id, owner.Caller.PeerId); }
    }
    internal void DeselectStoredOwnerStandIn(HostFixtureOwner owner)
    {
        lock (gate)
        {
            Guard(); RequireSelected(owner); Movement.Unbind(owner.Id, owner.Caller.PeerId);
            Commands.Invalidate(owner.Caller.PeerId); selected.Remove(owner.Id);
        }
    }
    internal bool NoSelectedOwners() { lock (gate) { Guard(); return selected.Count == 0; } }
    internal IReadOnlyList<CombatTestCaller> SelectedOwners()
    { lock (gate) { Guard(); return selected.Values.Select(owner => owner.Caller).OrderBy(caller => caller.CharacterId).ToArray(); } }
    internal bool AuthorizeCoordinator(CombatTestCaller caller, string authenticationSession)
    {
        lock (gate)
        {
            Guard();
            return selected.TryGetValue(caller.CharacterId, out var owner) && owner.Caller == caller && owner.TestIdentityStandIn == authenticationSession &&
                Store.State.Characters.TryGetValue(caller.CharacterId, out var character) && character.Account == caller.Account &&
                Store.State.AdventurePlayers.TryGetValue(caller.CharacterId, out var player) && player.CharacterGeneration == caller.Generation &&
                Store.State.Gameplay.Actors.TryGetValue(caller.CharacterId, out var actor) && actor.Generation == caller.Generation;
        }
    }

    internal HostFixtureOwner CreateOwner()
    {
        lock (gate)
        {
            RequireUnselectedSetup();
            // Explicit account fixture seed. The generated credential is only a
            // valid local account row, never a successful authentication result.
            string account = "fixture" + Nonce()[..16];
            var credentials = PasswordCredentials.Create(Nonce());
            Store.State.Accounts.Add(account, new() { Username = account, Salt = credentials.Salt, PasswordHash = credentials.Hash });
            Store.Save();
            var creation = Creation.Create(account, Nonce(), "试武" + Nonce()[..8], AdventureInitialPolicy.AppearanceId, "male");
            Require(creation.Accepted && creation.Saved && !creation.WasReplay, "original_creation_failed_" + creation.Code);
            uint id = creation.CharacterId;
            var caller = new CombatTestCaller(id, Store.State.AdventurePlayers[id].CharacterGeneration, account, checked(++nextPeerId));
            var owner = new HostFixtureOwner(caller, "fixture-identity:" + Nonce());
            created.Add(id); selected.Add(id, owner);
            var bound = Movement.Bind(id, caller.PeerId);
            Require(bound.Saved && !bound.Moving && bound.LastSequence == 0, "initial_actual_bind");
            return owner;
        }
    }

    internal AdventureMovementState MovementState(HostFixtureOwner owner)
    {
        lock (gate) { Guard(); RequireSelected(owner); return Movement.State(owner.Id, owner.Caller.PeerId) ?? throw new InvalidOperationException("fixture_actual_bind_missing"); }
    }
    internal AdventureMovementReply Move(HostFixtureOwner owner, double targetX, double targetZ)
    {
        lock (gate)
        {
            RequireUnselectedSetup(); RequireSelected(owner);
            var actual = MovementState(owner);
            return Movement.Move(owner.Id, owner.Caller.PeerId, new()
            {
                RequestId = Nonce(), CharacterId = owner.Id, CharacterGeneration = owner.Caller.Generation,
                Session = actual.Session, Sequence = checked(actual.LastSequence + 1), PolicyId = actual.PolicyId,
                PolicyVersion = actual.PolicyVersion, TargetX = targetX, TargetZ = targetZ
            });
        }
    }
    internal IReadOnlyList<uint> TickMovement()
    {
        lock (gate)
        {
            RequireUnselectedSetup();
            // Selected IDs are the explicit caller stand-ins, not authenticated
            // transport peers. The scheduling/path/position executor is original.
            return Movement.Tick(selected.Keys.ToHashSet());
        }
    }
    internal CombatTestState View(HostFixtureOwner owner, int page = 0)
    {
        lock (gate) { Guard(); RequireSelected(owner); return Commands.View(owner.Caller, page) ?? throw new InvalidOperationException("fixture_original_view_missing"); }
    }
    internal CombatTestState Open(HostFixtureOwner owner)
    {
        lock (gate)
        {
            Guard(); RequireSelected(owner);
            string previous = requestedMovementSession;
            try
            {
                requestedMovementSession = MovementState(owner).Session;
                var result = Commands.Open(owner.Caller);
                Require(result.Accepted && result.Saved, "original_open_failed_" + result.Code);
                return View(owner);
            }
            finally { requestedMovementSession = previous; }
        }
    }
    internal CombatTestActionRequest Intent(HostFixtureOwner owner, CombatTestActionRequest template)
    {
        lock (gate)
        {
            Guard(); RequireSelected(owner);
            var view = CombatTestService.RequiresNpc(template.Action) ? Open(owner) : View(owner);
            return template with { RequestId = Nonce(), OperationId = Nonce(), Generation = owner.Caller.Generation,
                ExpectedActorRevision = view.ActorRevision, ExpectedPlayerRevision = view.PlayerRevision, ExpectedTestRevision = view.Revision,
                MenuToken = view.MenuToken, MovementSession = MovementState(owner).Session };
        }
    }
    internal CombatTestResult Execute(HostFixtureOwner owner, CombatTestActionRequest exactRequest)
    {
        lock (gate)
        {
            RequireUnselectedSetup(); RequireSelected(owner);
            int oldMap = Store.State.AdventurePlayers[owner.Id].Position.Map;
            long oldRevision = Store.State.AdventurePlayers[owner.Id].Revision;
            string previous = requestedMovementSession;
            try
            {
                requestedMovementSession = exactRequest.MovementSession;
                var result = Commands.Command(owner.Caller, exactRequest);
                if (result.Accepted && !result.WasReplay)
                {
                    var player = Store.State.AdventurePlayers[owner.Id];
                    if (oldMap != player.Position.Map)
                    { Movement.Unbind(owner.Id, owner.Caller.PeerId); _ = Movement.Bind(owner.Id, owner.Caller.PeerId); }
                    else Require(Movement.ObserveStoppedRevision(owner.Id, owner.Caller.PeerId, owner.Caller.Generation,
                        oldRevision, player.Revision, player.Position), "actual_stopped_revision_handoff");
                }
                return result;
            }
            finally { requestedMovementSession = previous; }
        }
    }
    internal HostFixtureCommand Command(HostFixtureOwner owner, CombatTestActionRequest template)
    {
        lock (gate)
        {
            RequireUnselectedSetup();
            var request = Intent(owner, template); var result = Execute(owner, request);
            Require(result.Accepted && result.Saved && !result.WasReplay, "original_command_failed_" + result.Code);
            return new(request, result);
        }
    }
    internal IReadOnlyList<HostFixtureCommand> PrepareLevel60Flute(HostFixtureOwner owner, bool travelOut = true)
    {
        lock (gate)
        {
            RequireUnselectedSetup();
            List<HostFixtureCommand> commands = [Command(owner, new() { Action = "level-60" }),
                Command(owner, new() { Action = "learn-all-skills" }), Command(owner, new() { Action = "grant-equipment" })];
            var flute = View(owner).Items.Single(item => item.WeaponType == 12);
            commands.Add(Command(owner, new() { Action = "equip", ItemInstanceId = flute.InstanceId, ItemGeneration = flute.Generation, EquipmentSlot = 2 }));
            Require(View(owner).Level == 60 && View(owner).EquippedWeaponType == 12 &&
                Store.State.CombatTestWorld!.Players[owner.Id].Learned.GetValueOrDefault(1228) == 1, "actual_flute_training");
            if (travelOut) commands.Add(Command(owner, new() { Action = "travel-out", TargetMap = 105 }));
            Require(Snapshot().MatchesLiveSnapshot, "setup_actual_saved_bytes");
            return commands.AsReadOnly();
        }
    }

    // The actual Bind result is available for lifecycle assertions. This models
    // a new in-process selected caller only; sameIdentityStandIn is NOT AuthResume.
    // No passive lifecycle record or saved world is changed by this helper.
    internal HostFixtureOwner RebindForTest(HostFixtureOwner prior, bool sameIdentityStandIn = true)
    {
        lock (gate)
        {
            Guard(); RequireSelected(prior); Require(created.Contains(prior.Id), "unknown_fixture_owner");
            Require(Movement.IsSaved && Movement.IsFullyStopped(prior.Id, prior.Caller.PeerId), "rebind_requires_stopped_saved_route");
            var old = MovementState(prior);
            Movement.Unbind(prior.Id, prior.Caller.PeerId); Commands.Invalidate(prior.Caller.PeerId);
            var next = prior with { Caller = prior.Caller with { PeerId = checked(++nextPeerId) },
                TestIdentityStandIn = sameIdentityStandIn ? prior.TestIdentityStandIn : "fixture-identity:" + Nonce() };
            selected[prior.Id] = next;
            var actual = Movement.Bind(next.Id, next.Caller.PeerId);
            Require(actual.Session != old.Session && actual.LastSequence == 0 && actual.Position == old.Position && !actual.Moving,
                "new_actual_bind_session");
            return next;
        }
    }

    internal Passive1228HostCanonical Canonical(HostFixtureOwner owner)
    {
        lock (gate)
        {
            Guard(); RequireSelected(owner);
            return Capacity1228HostSourceCapture.SelectedCanonical(Store.State, owner.Caller, owner.TestIdentityStandIn, Movement);
        }
    }
    internal HostFixtureSnapshot Snapshot()
    {
        lock (gate)
        {
            Guard();
            var bytes = BoundedFile.Read(SaveFile, Capacity1228ByteBudget.WholeLimit);
            var state = Capacity1228HostSnapshotCodec.DecodeExact(bytes);
            ValidateGeometry(state); _ = ColdBridge.Validate(state);
            return new(bytes, state, bytes.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(Store.State, BusinessStore.Json)));
        }
    }
    internal static OnlineState Clone(OnlineState source) => JsonSerializer.Deserialize<OnlineState>(
        JsonSerializer.SerializeToUtf8Bytes(source, BusinessStore.Json), BusinessStore.Json) ?? throw new InvalidOperationException("fixture_clone_empty");

    // EXECUTOR-ONLY: invokes real Apply against a private whole clone and records
    // exactly CombatTestService's existing successful post-Apply revision/receipt
    // wrapper. It is NOT full Command admission, NPC contact, auth, Save, or CAS
    // publication. Caller must join actual source facts/global commit/projections,
    // then cold-validate before writing any separately named test-owned file.
    // ApplyCore is private: level-60/learn-all-skills are explicitly unsupported.
    internal HostFixtureStagedCommand StageExecutorOnly(OnlineState source, uint id,
        CombatTestActionRequest exactRequest, long acceptedUnixMs)
    {
        lock (gate)
        {
            Guard();
            Require(CombatTestItemPolicy.Handles(exactRequest.Action) || exactRequest.Action is "travel-out" or "travel-return" or "reset-monsters" or "cast-skill",
                "no_public_original_apply_core_stage");
            Require(source.Capacity1228World is not null && source.Passive1228World is null, "candidate_v3_required");
            var originalActor = source.Gameplay.Actors[id]; var originalPlayer = source.AdventurePlayers[id];
            var originalTest = source.CombatTestWorld!.Players[id];
            Require(exactRequest.Version == 1 && exactRequest.OperationId.Length == 32 &&
                exactRequest.OperationId.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c)) &&
                exactRequest.Generation == originalPlayer.CharacterGeneration &&
                exactRequest.ExpectedActorRevision == originalActor.Revision && exactRequest.ExpectedPlayerRevision == originalPlayer.Revision &&
                exactRequest.ExpectedTestRevision == originalTest.Revision && originalTest.Receipts.All(r => r.OperationId != exactRequest.OperationId),
                "executor_candidate_original_request_identity");
            Require(acceptedUnixMs >= originalPlayer.CreatedUtc.ToUnixTimeMilliseconds() && acceptedUnixMs >= source.CombatTestWorld!.CreatedUnixMs &&
                originalTest.Receipts.All(r => r.AcceptedUnixMs <= acceptedUnixMs), "executor_candidate_time");
            string sourceSha = PreparedWholeTransition.Fingerprint(source);
            var candidate = Clone(source);
            string? code = CombatTestItemPolicy.Handles(exactRequest.Action)
                ? Items.Apply(candidate, id, exactRequest.Action, exactRequest.ItemInstanceId, exactRequest.ItemGeneration,
                    exactRequest.EquipmentSlot, exactRequest.OperationId, acceptedUnixMs)
                : CombatExecutor.Apply(candidate, id, exactRequest, acceptedUnixMs);
            Require(string.IsNullOrEmpty(code), "original_executor_failed_" + code);
            var actor = candidate.Gameplay.Actors[id]; var player = candidate.AdventurePlayers[id]; var test = candidate.CombatTestWorld!.Players[id];
            actor.Revision = checked(actor.Revision + 1); player.Revision = checked(player.Revision + 1); test.Revision = checked(test.Revision + 1);
            // Exact CombatTestService.Intent normalization, not a new combat rule.
            string intent = AdventureInitialPolicy.Digest(JsonSerializer.Serialize(exactRequest with
                { RequestId = "", MenuToken = "", MovementSession = "" }, BusinessStore.Json));
            var receipt = new StoredCombatTestReceipt { OperationId = exactRequest.OperationId, IntentSha256 = intent, Action = exactRequest.Action,
                AcceptedUnixMs = acceptedUnixMs, ActorRevision = actor.Revision, PlayerRevision = player.Revision, TestRevision = test.Revision };
            test.Receipts.Add(receipt);
            Require(PreparedWholeTransition.Fingerprint(source) == sourceSha, "executor_mutated_source");
            return new(candidate, exactRequest, receipt, sourceSha);
        }
    }

    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            try { Npc.Dispose(); } finally { try { Store.Dispose(); } finally { Worlds.Dispose(); } }
        }
    }
}

// Optional deterministic time source for the real movement and CombatSharedFrames
// producers. Advancing this clock alone fabricates neither a tick nor a receipt.
internal sealed class HostFixtureClock(DateTimeOffset initialUtc) : TimeProvider
{
    private long elapsedTicks;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref elapsedTicks);
    public override DateTimeOffset GetUtcNow() => initialUtc.AddTicks(GetTimestamp());
    internal void Advance(TimeSpan amount)
    {
        if (initialUtc.Offset != TimeSpan.Zero || amount < TimeSpan.Zero) throw new InvalidOperationException("fixture_clock_domain");
        elapsedTicks = checked(elapsedTicks + amount.Ticks);
    }
}
