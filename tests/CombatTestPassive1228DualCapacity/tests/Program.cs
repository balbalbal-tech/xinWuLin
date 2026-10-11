using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

// Standalone deterministic contract tests. All sources below are explicitly
// SYNTHETIC, frozen independently of the supplied object under mutation.
// No Host, store, transaction, publication, network, Godot or SDK is exercised.
internal static class Program
{
    private static readonly List<(string Label, Action Body)> Cases = [];
    private static readonly HashSet<string> Labels = new(StringComparer.Ordinal);
    private sealed class AssertionFailure(string message) : Exception(message);
    private static int Main()
    {
        Register(); int passed = 0, failed = 0;
        foreach (var (label, body) in Cases)
        {
            try { body(); passed++; Console.WriteLine("PASS " + label); }
            catch (Exception e) { failed++; Console.WriteLine("FAIL " + label + " " + e.GetType().Name + ": " + e.Message); }
        }
        Console.WriteLine($"SUMMARY PASS={passed} FAIL={failed} TOTAL={Cases.Count} SCOPE=PURE_ONLY HOST_INTEGRATION=NOT_RUN");
        return failed == 0 ? 0 : 1;
    }
    private static void Add(string label, Action body)
    { Check(Labels.Add(label), "duplicate test label"); Cases.Add((label, body)); }
    private static void Check(bool condition, string message = "assertion failed")
    { if (!condition) throw new AssertionFailure(message); }
    private static void Equal<T>(T actual, T expected, string message = "values differ")
    { Check(EqualityComparer<T>.Default.Equals(actual, expected), message + $": actual={actual}; expected={expected}"); }
    private static void Same<T>(T actual, T expected)
    { Check(JsonSerializer.SerializeToUtf8Bytes(actual).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(expected)), "structural bytes differ"); }
    private static void Reject(Action action, string? code = null)
    {
        try { action(); }
        catch (Exception e) when (e is InvalidDataException or JsonException or DecoderFallbackException or OverflowException or ArgumentException or PassivePolicyFailure)
        { if (code is not null) Check(e.Message.Contains(code, StringComparison.Ordinal), "wrong rejection: " + e.Message); return; }
        throw new AssertionFailure("expected rejection" + (code is null ? "" : ": " + code));
    }
    private static T Copy<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value))!;
    private static string Id(int n) => n.ToString("x32", System.Globalization.CultureInfo.InvariantCulture);
    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    private static JsonElement Element<T>(T value) => JsonSerializer.SerializeToElement(value);
    private static byte[] JsonBytes(JsonNode node) => Encoding.UTF8.GetBytes(node.ToJsonString());
    private static PassiveContext Context() => new(new(7, 1), "town-epoch", 100, 60, 0, 0, 1, true, 12, 3000, 3000, 1, 1, 0, true);
    private static Passive1228HostCanonical Canonical(PassiveContext context) =>
        new(context, "auth-a", new("movement-a", 7, false, 17, 23, 17, 23, 1, 4));

    private sealed record OriginalStream(PassiveState Initial, PassiveState Final,
        StoredCombatTestPassive1228Journal Journal, StoredPassive1228AuthorityWindow Window);
    private static OriginalStream Original(int count, bool selected = true, bool town = false)
    {
        var initial = SelectedPassive1228.Begin(Context()); var state = initial;
        var host = Canonical(initial.Context); var initialHost = host;
        List<PassiveEntry> entries = []; List<Passive1228SourceFact> facts = [];
        void Accept(PassiveProposal proposal)
        {
            Check(!proposal.Replay && proposal.Entry is not null, "real proposal required");
            var entry = proposal.Entry!; var before = state; var beforeHost = host;
            state = proposal.State; host = host with { Context = state.Context }; entries.Add(entry);
            var kind = entry.Kind == "select" ? Passive1228SourceFactKind.Selection :
                entry.Kind == "boundary" ? Passive1228SourceFactKind.Boundary : Passive1228SourceFactKind.ClockCheckpoint;
            string domain = entry.Kind == "select" ? "npc-select" : entry.Kind == "boundary" ? "combat-test-command" : "accepted-clock";
            var reference = new Passive1228SourceReference(entries.Count, entries.Count + 1, entry.Frame,
                domain, entry.Selection?.OperationId ?? Id(1000 + entries.Count), Hash("synthetic-source-" + entries.Count));
            facts.Add(kind == Passive1228SourceFactKind.ClockCheckpoint
                ? new(reference, kind, null, null, null, null, null, null)
                : new(reference, kind, entry.Selection, entry.Boundary?.Kind, before.Context, state.Context, beforeHost, host));
        }
        if (selected)
        {
            Check(count >= (town ? 1 : 2));
            var c = state.Context;
            Accept(SelectedPassive1228.Select(state, c.Owner, c.MapEpoch,
                new(Id(1), 1228, 1, state.Sequence, c.ActorRevision, c.PlayerRevision, c.CombatReceiptCount), 0));
            if (!town)
            {
                c = state.Context;
                var after = c with { Map = 105, MapEpoch = "field-epoch", ActorRevision = c.ActorRevision + 1,
                    PlayerRevision = c.PlayerRevision + 1, CombatReceiptCount = c.CombatReceiptCount + 1 };
                Accept(SelectedPassive1228.ObserveBoundary(state, c.Owner, c.MapEpoch, new(PassiveBoundaryKind.TravelOut, c, after), 0));
            }
        }
        while (entries.Count < count)
            Accept(SelectedPassive1228.Tick(state, state.Context.Owner, state.Context.MapEpoch, SelectedPassive1228.NextTickFrame(state)));
        var journal = CombatTestPassive1228Journal.CreateFresh(initial.Context, initial.LastFrame) with
        { Entries = entries, FinalStateSha256 = SelectedPassive1228.Digest(state) };
        var window = new StoredPassive1228AuthorityWindow(1, CombatTestPassive1228Journal.WorldPolicy,
            SelectedPassive1228.PolicyId, SelectedPassive1228.SourceLuaSha256, CombatTestPassive1228Journal.CatalogSha256,
            Id(77), new(1, 0, 0, initial.Context, initialHost),
            new(entries.Count + 1, state.LastFrame, entries.Count, state.Context, host), facts);
        return new(initial, state, journal, window);
    }
    private sealed class FrozenOriginalSource(StoredPassive1228AuthorityWindow window) : IPassive1228IndependentSource
    {
        private readonly byte[] fixedWindow = JsonSerializer.SerializeToUtf8Bytes(window);
        public Passive1228IndependentSourceResult ReadWindow(Passive1228SourceWindowKey key, Passive1228SourceView view)
        {
            var own = JsonSerializer.Deserialize<StoredPassive1228AuthorityWindow>(fixedWindow)!;
            Check(Passive1228AuthorityWindow.Key(own) == key, "unexpected synthetic source key");
            return new(view, own, Hash("synthetic-independent-original-window"));
        }
    }
    private static PassiveState ReplayOriginal(OriginalStream stream)
    {
        var independent = new FrozenOriginalSource(stream.Window);
        var readJournal = CombatTestPassive1228Journal.ReadBounded(JsonSerializer.SerializeToUtf8Bytes(stream.Journal));
        return CombatTestPassive1228Journal.Replay(readJournal,
            new Passive1228WindowReplayAuthority(stream.Window, independent, Passive1228SourceView.Candidate));
    }

    private sealed record Fixture(PassiveState Open, Passive1228HostCanonical Before,
        SealedIdentity Sealed, CapacityCloseFact Close, long SavedFrame, long TriggerFrontier);
    private static Fixture FixtureAt(int count = 2, bool moving = false, bool town = false)
    {
        var open = Original(count, true, town).Final; var before = Canonical(open.Context);
        if (moving) before = before with { Movement = before.Movement with { Moving = true, DestinationX = 81, DestinationZ = 92 } };
        var after = before with { Movement = before.Movement with { Moving = false, DestinationX = before.Movement.X, DestinationZ = before.Movement.Z } };
        var identity = new SealedIdentity(Hash("synthetic-source"), Hash("synthetic-window"), Hash("synthetic-journal"));
        var close = new CapacityCloseFact(Id(10), 400, open.LastFrame + 180, open.LastFrame + 180, CapacityCause.Count,
            before, after, open.Sequence, moving, moving ? 3 : 0, moving ? Hash("synthetic-route-three-waypoints") : "", null, moving ? open.LastFrame : null);
        return new(open, before, identity, close, open.LastFrame, open.LastFrame + 180);
    }
    private sealed class FrozenFacts : ICapacity1228IndependentFacts
    {
        private readonly byte[] anchor, close;
        private readonly Dictionary<string, byte[]> sessions;
        private readonly byte[]? returned;
        private readonly bool rejectReturn;
        internal int OpenCalls { get; private set; }
        internal int CloseCalls { get; private set; }
        internal int SessionCalls { get; private set; }
        internal int ReturnCalls { get; private set; }
        private sealed record Anchor(PassiveState Open, Passive1228HostCanonical Canonical, SealedIdentity Sealed,
            long CommitRevision, long AcceptedFrame, long TriggerFrontier);
        internal FrozenFacts(Fixture f, IEnumerable<ClosedSessionFact>? sessionFacts = null, CapacityReturnFact? tail = null, bool denyReturn = false)
        {
            anchor = JsonSerializer.SerializeToUtf8Bytes(new Anchor(f.Open, f.Before, f.Sealed, 399, f.SavedFrame, f.TriggerFrontier));
            close = JsonSerializer.SerializeToUtf8Bytes(f.Close);
            sessions = (sessionFacts ?? []).ToDictionary(x => x.SourceId, x => JsonSerializer.SerializeToUtf8Bytes(x), StringComparer.Ordinal);
            returned = tail is null ? null : JsonSerializer.SerializeToUtf8Bytes(tail); rejectReturn = denyReturn;
        }
        public (PassiveState Open, Passive1228HostCanonical Canonical, SealedIdentity Sealed, long CommitRevision, long AcceptedFrame, long TriggerFrontier) ReadOpenBeforeClose(string sourceId)
        {
            OpenCalls++; var c = JsonSerializer.Deserialize<CapacityCloseFact>(close)!;
            if (sourceId != c.SourceId) throw new InvalidDataException("synthetic_open_not_found");
            var a = JsonSerializer.Deserialize<Anchor>(anchor)!; return (a.Open, a.Canonical, a.Sealed, a.CommitRevision, a.AcceptedFrame, a.TriggerFrontier);
        }
        public CapacityCloseFact ReadClose(string sourceId)
        {
            CloseCalls++; var c = JsonSerializer.Deserialize<CapacityCloseFact>(close)!;
            if (sourceId != c.SourceId) throw new InvalidDataException("synthetic_close_not_found"); return c;
        }
        public ClosedSessionFact ReadSession(string sourceId)
        {
            SessionCalls++; if (!sessions.TryGetValue(sourceId, out var value)) throw new InvalidDataException("synthetic_session_not_found");
            return JsonSerializer.Deserialize<ClosedSessionFact>(value)!;
        }
        public CapacityReturnFact ReadReturnAfterFullOriginalLedger(string sourceId)
        {
            ReturnCalls++;
            // This simulates contract acceptance/rejection. It NEVER asserts that
            // a real original combat ledger, RNG or Saved receipt was replayed.
            if (rejectReturn || returned is null) throw new InvalidDataException("synthetic_original_return_rejected");
            var r = JsonSerializer.Deserialize<CapacityReturnFact>(returned)!;
            if (sourceId != r.SourceId) throw new InvalidDataException("synthetic_return_not_found"); return r;
        }
    }
    private static CapacityClosedState Close(Fixture f, FrozenFacts? proof = null) =>
        Capacity1228Continuation.Close(f.Open, f.Before, f.Sealed, f.Close, proof ?? new FrozenFacts(f));
    private static ClosedSessionFact Session(CapacityClosedState state, ClosedSessionKind kind, int n = 1)
    {
        var baseline = state.PhaseBaseline; var prior = state.Current;
        var current = baseline with
        {
            Context = baseline.Context with { Online = kind == ClosedSessionKind.Reconnect },
            AuthenticationSession = kind == ClosedSessionKind.Reconnect ? "auth-" + Id(n) : prior.AuthenticationSession,
            Movement = baseline.Movement with { Session = kind == ClosedSessionKind.Reconnect ? "move-" + Id(n) : prior.Movement.Session,
                Sequence = kind == ClosedSessionKind.Reconnect ? 0 : prior.Movement.Sequence }
        };
        return new(Id(2000 + n), Capacity1228Continuation.LastCommit(state) + 1, Capacity1228Continuation.LastFrame(state),
            state.Sealed, state.Phase, kind, current, prior);
    }
    private static string Payload(int bytes) => Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"p\":\"" + new string('a', bytes - 8) + "\"}"));
    private static string PadPayload(string encoded, int length)
    {
        byte[] raw = Convert.FromBase64String(encoded); Check(raw.Length <= length, "payload fixture exceeds requested size");
        byte[] result = Enumerable.Repeat((byte)' ', length).ToArray(); raw.CopyTo(result, 0); return Convert.ToBase64String(result);
    }
    private static CapacityReturnFact CompleteRaw(CapacityReturnFact fact, long timestamp = 1_710_000_000_000)
    {
        // Exact original-storage field order, using wholly synthetic values.
        // Matching these DTO joins is not proof of original RNG/ledger replay.
        var intent = Element(new { fact.OperationId, Action = "travel-return", Generation = fact.Before.Context.Owner.Generation,
            ExpectedActorRevision = fact.Before.Context.ActorRevision, ExpectedPlayerRevision = fact.Before.Context.PlayerRevision,
            ExpectedTestRevision = fact.Before.Context.CombatReceiptCount, MenuToken = "", MovementSession = "",
            ItemInstanceId = 0L, ItemGeneration = 0, EquipmentSlot = 0, TargetMap = 100, SkillId = 0,
            TargetId = 0L, TargetGeneration = 0, ExpectedTargetRevision = 0L, SkillLevel = 0, CombatEpoch = "", Version = 1, RequestId = "" });
        string digest = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(intent, Capacity1228ByteBudget.Persisted))).ToLowerInvariant();
        var receipt = new { fact.OperationId, IntentSha256 = digest, Action = "travel-return", AcceptedUnixMs = timestamp,
            ActorRevision = fact.After.Context.ActorRevision, PlayerRevision = fact.After.Context.PlayerRevision, TestRevision = fact.ReceiptIndex };
        var resolution = new { Intent = intent, UnixMs = timestamp, Position = new { Map = 105, XQ16 = 17L, YQ16 = 23L }, Equipment = new Dictionary<string, int>() };
        return fact with { IntentSha256 = digest, IntentPayloadBase64 = Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(intent)),
            ReceiptPayloadBase64 = Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(receipt)),
            ResolutionPayloadBase64 = Convert.ToBase64String(JsonSerializer.SerializeToUtf8Bytes(resolution)) };
    }
    private static CapacityReturnFact Tail(CapacityClosedState state)
    {
        var before = state.Current; var c = before.Context;
        var after = before with { Context = c with { Map = 100, MapEpoch = "returned-town-epoch", Hp = c.MaxHp,
            ActorRevision = c.ActorRevision + 1, PlayerRevision = c.PlayerRevision + 1, CombatReceiptCount = c.CombatReceiptCount + 1 },
            Movement = new("return-movement", 0, false, 5, 6, 5, 6, before.Movement.SpeedEpoch, 4) };
        return CompleteRaw(new(Id(3000), Capacity1228Continuation.LastCommit(state) + 1, Capacity1228Continuation.LastFrame(state),
            state.Sealed, Id(3001), Hash("synthetic-original-intent"), after.Context.CombatReceiptCount,
            before, after, "", "", ""));
    }
    private static CapacityClosedState Returned(Fixture f, CapacityClosedState state, out CapacityReturnFact tail)
    {
        tail = Tail(state); var next = Capacity1228Continuation.Return(state, tail, new FrozenFacts(f, tail: tail), out bool replay);
        Check(!replay); return next;
    }
    private static (CapacitySegment Journal, CapacitySegment Source, CapacitySegment Window) Segments(CapacityCloseFact? close = null,
        CapacityReturnFact? tail = null, ClosedSessionFact? session = null, int rows = 0, bool openMoving = false)
    {
        // The source Records prefix is a size fixture, not a real HostSource DTO.
        var a = Enumerable.Range(0, rows).Select(i => new { Ordinal = i + 1 }).ToArray();
        var initial = Canonical(Context()); initial = initial with { Movement = initial.Movement with { Moving = openMoving } };
        var records = Enumerable.Range(0, rows).Select(i => new { Ordinal = i + 1, After = initial }).ToArray();
        string policy = Capacity1228Continuation.PolicyId;
        return (new(3, policy, Element(new { Entries = a }), close, tail, session),
            new(2, policy, Element(new { WindowId = Id(77), Initial = initial, Records = records }), close, tail, session),
            new(2, policy, Element(new { Facts = a }), close, tail, session));
    }
    private static CapacityOwnerUsage Usage(CapacityBytes? bytes = null, CapacityCounts? counts = null, uint owner = 7, bool closed = true, bool moving = false) =>
        new(owner, counts ?? new(0, 0, 0), bytes ?? new(0, 0, 0, 0), moving, closed);
    private static CapacityReserve Reserve(uint owner = 7, long whole = 0, CapacityCounts? counts = null) =>
        new(owner, counts ?? new(0, 0, 0), new(0, 0, 0, whole), false);
    private static CapacityDecision Decision(CapacityOwnerUsage u, CapacityReserve? r = null, long whole = 0, long legacy = 0, bool committed = true) =>
        Capacity1228ByteBudget.Decide([u], [r ?? Reserve(u.Owner)], whole, legacy, u.Owner, committed);
    private static CapacityOwnerUsage Measure((CapacitySegment Journal, CapacitySegment Source, CapacitySegment Window) s, bool moving = false, bool? closed = null) =>
        Capacity1228ByteBudget.Measure(7, s.Journal, s.Source, s.Window, moving, closed ?? (s.Journal.Close is not null));
    private static byte[] Snapshot(int padding = 0, int ownerCount = 1, bool closed = false, int extraCombatPlayers = 0,
        long commit = 9, long frame = 99)
    {
        Dictionary<string, object> owners = [], players = [], adventure = [];
        for (int n = 0; n < ownerCount + extraCombatPlayers; n++)
        {
            uint id = checked((uint)(7 + n)); string key = id.ToString(System.Globalization.CultureInfo.InvariantCulture);
            players.Add(key, new { }); adventure.Add(key, new { Position = new { Map = 105 } });
            if (n >= ownerCount) continue;
            var canonical = Canonical(Context() with { Owner = new(id, 1), Map = 105, MapEpoch = "field-epoch" });
            var parts = Segments(); parts.Source = parts.Source with { Prefix = Element(new { WindowId = Id(70 + n), Initial = canonical, Records = Array.Empty<object>() }) };
            if (closed)
            {
                var fact = FixtureAt().Close with { Before = canonical, After = canonical };
                parts.Journal = parts.Journal with { Close = fact }; parts.Source = parts.Source with { Close = fact }; parts.Window = parts.Window with { Close = fact };
            }
            owners.Add(key, new { CharacterId = id, Generation = 1, parts.Journal, parts.Source, parts.Window });
        }
        return Capacity1228ByteBudget.Encode(new { Version = 3, Mode = CapacityMeasuredTicket.RuntimeMode,
            Passive1228World = new { SchemaVersion = 3, PolicyId = CapacityMeasuredTicket.StoragePolicy, CommitRevision = commit, AcceptedFrame = frame, Owners = owners },
            CombatTestWorld = new { Players = players }, AdventurePlayers = adventure, OtherActorPayload = new string('a', padding) }, true);
    }
    private sealed class FrozenLegacy : ICapacity1228LegacyReservations
    {
        private readonly byte[] fixedSnapshot;
        private readonly CapacityLegacyObligations fixedResult;
        internal int Calls { get; private set; }
        internal FrozenLegacy(byte[] snapshot, IEnumerable<CapacityLegacyReserve> obligations, string? incorrectHash = null)
        {
            fixedSnapshot = snapshot.ToArray(); fixedResult = new(incorrectHash ?? CapacityMeasuredTicket.Digest(fixedSnapshot), obligations.Select(Copy).ToArray());
        }
        public CapacityLegacyObligations ReadOtherObligations(ReadOnlyMemory<byte> exactSnapshot)
        {
            Calls++; Check(exactSnapshot.Span.SequenceEqual(fixedSnapshot), "independent legacy source received a different buffer");
            return new(fixedResult.SnapshotSha256, fixedResult.Items.Select(Copy).ToArray());
        }
    }
    private static CapacityLegacyReserve[] OriginalReturnObligations(int count = 1) =>
        Enumerable.Range(7, count).Select(i => new CapacityLegacyReserve((uint)i, "combat-return", 16 * 1024)).ToArray();
    private static CapacityMeasuredTicket Ticket(byte[] raw, int combatCount = 1) =>
        CapacityMeasuredTicket.Capture(raw, new FrozenLegacy(raw, OriginalReturnObligations(combatCount)));

    private static void Register()
    {
        Add("storage3_roundtrip_requires_new_policy", () =>
        {
            var state = Close(FixtureAt()); Equal(state.StorageVersion, 3); Check(state.PolicyId != SelectedPassive1228.PolicyId);
            var copy = Capacity1228ByteBudget.ReadExact<CapacityClosedState>(Capacity1228ByteBudget.Encode(state), 1_000_000);
            Capacity1228Continuation.Validate(copy); Same(copy, state);
            Reject(() => Capacity1228Continuation.Validate(state with { PolicyId = SelectedPassive1228.PolicyId }));
        });
        Add("old_v1_save_mode_contract_unchanged", () =>
        {
            Equal(SelectedPassive1228.PolicyId, "new-gs105-selected-passive1228-lv1-v1");
            Equal(SelectedPassive1228.NormalEntryLimit, 252); Equal(SelectedPassive1228.MaximumEntries, 256);
            CombatTestPassive1228Journal.ValidateSaveMode(1, "new-isolated-combat-test-v1", false, false, false);
            Reject(() => CombatTestPassive1228Journal.ValidateSaveMode(1, "new-isolated-combat-test-v1", true, false, false));
            Same(ReplayOriginal(Original(8)), Original(8).Final);
        });
        Add("old_and_mixed_nested_versions_rejected_pure", () =>
        {
            var closed = Close(FixtureAt());
            foreach (int version in new[] { 0, 1, 2, 4 }) Reject(() => Capacity1228Continuation.Validate(closed with { StorageVersion = version }));
            var s = Segments();
            Reject(() => Capacity1228ByteBudget.Measure(7, s.Journal with { SchemaVersion = 2 }, s.Source, s.Window, false, false));
            Reject(() => Capacity1228ByteBudget.Measure(7, s.Journal, s.Source with { SchemaVersion = 1 }, s.Window, false, false));
            Reject(() => Capacity1228ByteBudget.Measure(7, s.Journal, s.Source, s.Window with { SchemaVersion = 1 }, false, false));
            Reject(() => Capacity1228ByteBudget.Measure(7, s.Journal, s.Source, s.Window with { PolicyId = "old" }, false, false));
        });
        Add("old_window_mutation_cannot_rewrite_frozen_source", () =>
        {
            var stream = Original(8); var proof = new FrozenOriginalSource(stream.Window);
            var mutated = Copy(stream.Window); var original = mutated.Facts[2];
            mutated.Facts[2] = original with { Reference = original.Reference with { PayloadSha256 = Hash("different-clock-source") } };
            Reject(() => Passive1228AuthorityWindow.VerifyIndependent(mutated, proof, Passive1228SourceView.Candidate), "independent_complete_window_mismatch");
            Same(Passive1228AuthorityWindow.VerifyIndependent(stream.Window, proof, Passive1228SourceView.Candidate), stream.Window);
        });
        Add("unknown_or_empty_capacity_reason_rejected", () =>
        { foreach (int cause in new[] { 0, 32, -1 }) { var f = FixtureAt(); Reject(() => Close(f with { Close = f.Close with { Cause = (CapacityCause)cause } })); } });
        Add("close_preserves_all_modeled_context_fields", () =>
        {
            var f = FixtureAt(moving: true); var c = Close(f); Equal(c.Close.Before.Context, c.Close.After.Context);
            Equal(c.Current.AuthenticationSession, f.Before.AuthenticationSession); Equal(c.Current.Movement.Sequence, f.Before.Movement.Sequence);
            Equal(c.Current.Movement.Session, f.Before.Movement.Session); Check(c.Current.Context.Online && !c.Selected && !c.Active);
            Equal(c.Current.Movement.X, f.Before.Movement.X); Equal(c.Current.Movement.Z, f.Before.Movement.Z);
        });
        Add("moving_stop_plus_close_counted_twice", () =>
        {
            var f = FixtureAt(251, true); var c = Close(f); Equal(c.Sequence, 253L);
            Check(c.Close.SafetyStopped && !c.Current.Movement.Moving); Equal(c.Current.Movement.DestinationX, c.Current.Movement.X);
            Equal(Measure(Segments(c.Close, rows: 251)).Counts, new CapacityCounts(253, 253, 253));
            Reject(() => Close(FixtureAt(252, true)), "stop_normal_budget");
        });
        Add("stopped252_close253_without_fake_stop", () =>
        {
            var f = FixtureAt(252); var c = Close(f); Equal(c.Sequence, 253L); Check(!c.Close.SafetyStopped);
            Equal(c.Close.OriginalWaypointCount, 0); Equal(c.Close.OriginalRouteSha256, "");
            Equal(Measure(Segments(c.Close, rows: 252)).Counts.Journal, 253);
            Reject(() => Close(f with { Close = f.Close with { SafetyStopped = true } }));
        });
        Add("normal252_reserve_rejects_more_normal_proposals", () =>
        {
            var s = Original(252).Final;
            Reject(() => SelectedPassive1228.Tick(s, s.Context.Owner, s.Context.MapEpoch, SelectedPassive1228.NextTickFrame(s)), "normal_budget_reserved");
            Reject(() => SelectedPassive1228.ObserveBoundary(s, s.Context.Owner, s.Context.MapEpoch,
                new(PassiveBoundaryKind.Move, s.Context, s.Context), s.LastFrame), "normal_budget_reserved");
            Equal(Decision(Usage(counts: new(253, 253, 253), closed: false)).Reasons, CapacityCause.Count);
            Equal(Decision(Usage(counts: new(252, 252, 252), closed: false, moving: true)).Reasons, CapacityCause.Count);
        });
        Add("due_close_records_skip_without_heal_or_clock_append", () =>
        {
            var f = FixtureAt(10); var c = Close(f); Equal(c.Close.AcceptedFrame, f.TriggerFrontier);
            Equal(c.Close.SkippedDueThroughFrame, SelectedPassive1228.NextTickFrame(f.Open)); Equal(c.Sequence, f.Open.Sequence + 1);
            Equal(c.Current.Context.Hp, f.Open.Context.Hp); Equal(c.Current.Context.ActorRevision, f.Open.Context.ActorRevision);
            var bad = f with { Close = f.Close with { SkippedDueThroughFrame = f.Close.AcceptedFrame - 1 } }; Reject(() => Close(bad));
        });
        Add("frozen_independent_close_anchor_rejects_mutated_objects", () =>
        {
            var f = FixtureAt(); var proof = new FrozenFacts(f); var mutated = f.Close with { Cause = CapacityCause.WindowBytes };
            Reject(() => Capacity1228Continuation.Close(f.Open, f.Before, f.Sealed, mutated, proof), "independent_close");
            Reject(() => Capacity1228Continuation.Close(f.Open with { LastFrame = 1 }, f.Before, f.Sealed, f.Close, proof), "independent_open_anchor");
            Equal(proof.CloseCalls, 1); Equal(proof.OpenCalls, 2);
        });
        Add("disconnect_retains_actual_transport_sequence", () =>
        {
            var f = FixtureAt(); var c = Close(f); var d = Session(c, ClosedSessionKind.Disconnect);
            var result = Capacity1228Continuation.ObserveSession(c, d, new FrozenFacts(f, [d]));
            Check(!result.Current.Context.Online); Equal(result.Current.Movement.Sequence, 7L); Equal(result.Sequence, c.Sequence);
            var bad = d with { Current = d.Current with { Movement = d.Current.Movement with { Sequence = 0 } } };
            Reject(() => Capacity1228Continuation.ObserveSession(c, bad, new FrozenFacts(f, [bad])), "disconnect_actual_session");
        });
        Add("reconnect_binds_real_new_sessions_and_sequence_zero", () =>
        {
            var f = FixtureAt(); var c = Close(f); var r = Session(c, ClosedSessionKind.Reconnect);
            var result = Capacity1228Continuation.ObserveSession(c, r, new FrozenFacts(f, [r]));
            Equal(result.Current, r.Current); Check(result.Current.Context.Online); Equal(result.Current.Movement.Sequence, 0L);
            Check(result.Current.AuthenticationSession != c.Current.AuthenticationSession && result.Current.Movement.Session != c.Current.Movement.Session);
            foreach (var bad in new[] { r with { Current = r.Current with { Movement = r.Current.Movement with { Session = c.Current.Movement.Session } } },
                r with { Current = r.Current with { Movement = r.Current.Movement with { Sequence = 1 } } } })
                Reject(() => Capacity1228Continuation.ObserveSession(c, bad, new FrozenFacts(f, [bad])), "reconnect_actual_bind");
        });
        Add("checkpoint_seal_phase_commit_frame_exact", () =>
        {
            var f = FixtureAt(); var c = Close(f); var d = Session(c, ClosedSessionKind.Disconnect);
            foreach (var bad in new[] { d with { Sealed = d.Sealed with { JournalSha256 = Hash("other") } },
                d with { Phase = CapacityPhase.ClosedInTown }, d with { CommitRevision = c.Close.CommitRevision },
                d with { AcceptedFrame = -1 }, d with { Kind = (ClosedSessionKind)9 } })
                Reject(() => Capacity1228Continuation.ObserveSession(c, bad, new FrozenFacts(f, [bad])));
            var forgedPrior = d with { Prior = d.Prior with { AuthenticationSession = "invented-prior" } };
            Reject(() => Capacity1228Continuation.ObserveSession(c, forgedPrior, new FrozenFacts(f, [forgedPrior])), "session_live_prior");
        });
        Add("checkpoint_cannot_change_modeled_business_or_position", () =>
        {
            var f = FixtureAt(); var c = Close(f); var r = Session(c, ClosedSessionKind.Reconnect);
            foreach (var context in new[] { r.Current.Context with { Hp = 2999 }, r.Current.Context with { ActorRevision = 9 },
                r.Current.Context with { PlayerRevision = 9 }, r.Current.Context with { WeaponType = 3 },
                r.Current.Context with { CombatReceiptCount = 8 }, r.Current.Context with { MapEpoch = "other" },
                r.Current.Context with { Owner = new(8, 1) } })
            { var bad = r with { Current = r.Current with { Context = context } }; Reject(() => Capacity1228Continuation.ObserveSession(c, bad, new FrozenFacts(f, [bad]))); }
            foreach (var movement in new[] { r.Current.Movement with { X = 18 }, r.Current.Movement with { DestinationZ = 99 },
                r.Current.Movement with { Moving = true }, r.Current.Movement with { SpeedEpoch = 2 } })
            { var bad = r with { Current = r.Current with { Movement = movement } }; Reject(() => Capacity1228Continuation.ObserveSession(c, bad, new FrozenFacts(f, [bad]))); }
        });
        Add("arbitrary_checkpoint_not_in_fixed_provider_rejected", () =>
        {
            var f = FixtureAt(); var c = Close(f); var r = Session(c, ClosedSessionKind.Reconnect);
            Reject(() => Capacity1228Continuation.ObserveSession(c, r, new FrozenFacts(f)), "synthetic_session_not_found");
            var proof = new FrozenFacts(f, [r]); var bad = r with { Current = r.Current with { AuthenticationSession = "fabricated" } };
            Reject(() => Capacity1228Continuation.ObserveSession(c, bad, proof), "independent_session");
        });
        Add("repeated_sessions_replace_one_bounded_latest_slot", () =>
        {
            var f = FixtureAt(); var c = Close(f); long sequence = c.Sequence;
            for (int n = 1; n <= 128; n++)
            {
                var s = Session(c, n % 2 == 0 ? ClosedSessionKind.Reconnect : ClosedSessionKind.Disconnect, n);
                c = Capacity1228Continuation.ObserveSession(c, s, new FrozenFacts(f, [s])); Equal(c.LatestSession, s); Equal(c.Sequence, sequence);
                Check(Capacity1228ByteBudget.Encode(s).Length <= Capacity1228ByteBudget.Bound(typeof(ClosedSessionFact), false, 0));
            }
            Equal(Measure(Segments(c.Close, session: c.LatestSession, rows: 2)).Counts, new CapacityCounts(3, 4, 4));
            Same(Capacity1228Continuation.Replay(Copy(c), f.Open, f.Before, new FrozenFacts(f, [c.LatestSession!])), c);
        });
        Add("original_return_provider_required_before_acceptance", () =>
        {
            var f = FixtureAt(); var c = Close(f); var tail = Tail(c); var proof = new FrozenFacts(f, tail: tail, denyReturn: true);
            Reject(() => Capacity1228Continuation.Return(c, tail, proof, out _), "synthetic_original_return_rejected"); Equal(proof.ReturnCalls, 1);
            Equal(c.ReturnTail, null); Equal(c.Current.Context.Map, 105);
        });
        Add("return_tail_final_context_revisions_receipt_and_count", () =>
        {
            var f = FixtureAt(251, true); var c = Close(f); var after = Returned(f, c, out var tail);
            Equal(after.Phase, CapacityPhase.ClosedInTown); Equal(after.Sequence, 254L); Equal(after.ReturnTail, tail);
            Equal(after.Current, tail.After); Equal(after.LatestSession, null); Check(!after.Active && !after.Selected);
            Equal(after.Current.Context.Hp, 3000); Equal(after.Current.Context.CombatReceiptCount, c.Current.Context.CombatReceiptCount + 1);
            Equal(after.Current.Context.ActorRevision, c.Current.Context.ActorRevision + 1); Equal(after.Current.Context.PlayerRevision, c.Current.Context.PlayerRevision + 1);
            Equal(after.Current.Movement.Sequence, 0L); Check(after.Current.Movement.Session != c.Current.Movement.Session);
            Equal(Measure(Segments(c.Close, tail, rows: 251)).Counts, new CapacityCounts(254, 254, 254));
        });
        Add("return_uses_latest_real_session_and_rejects_stale_before", () =>
        {
            var f = FixtureAt(); var c = Close(f); var stale = Tail(c); var session = Session(c, ClosedSessionKind.Reconnect);
            var current = Capacity1228Continuation.ObserveSession(c, session, new FrozenFacts(f, [session]));
            Reject(() => Capacity1228Continuation.Return(current, stale, new FrozenFacts(f, tail: stale), out _), "return_anchor");
            var returned = Returned(f, current, out var tail); Equal(tail.Before, session.Current); Equal(returned.Current, tail.After);
            var disconnect = Session(c, ClosedSessionKind.Disconnect); var offline = Capacity1228Continuation.ObserveSession(c, disconnect, new FrozenFacts(f, [disconnect]));
            Reject(() => Capacity1228Continuation.Return(offline, Tail(offline), new FrozenFacts(f), out _), "return_phase");
        });
        Add("same_return_replay_no_tail_or_sequence_append", () =>
        {
            var f = FixtureAt(); var c = Returned(f, Close(f), out var tail);
            var repeated = Capacity1228Continuation.Return(c, Copy(tail), new FrozenFacts(f, tail: tail), out bool replay);
            Check(replay); Check(ReferenceEquals(c, repeated)); Equal(repeated.Sequence, c.Sequence); Equal(repeated.ReturnTail, tail);
        });
        Add("same_return_replay_rechecks_independent_proof", () =>
        {
            var f = FixtureAt(); var c = Returned(f, Close(f), out var tail); var proof = new FrozenFacts(f, tail: tail, denyReturn: true);
            Reject(() => Capacity1228Continuation.Return(c, tail, proof, out _), "synthetic_original_return_rejected"); Equal(proof.ReturnCalls, 1);
        });
        Add("second_return_nonce_or_payload_change_rejected", () =>
        {
            var f = FixtureAt(); var c = Returned(f, Close(f), out var tail);
            foreach (var bad in new[] { CompleteRaw(tail with { OperationId = Id(999) }), CompleteRaw(tail, 1_710_000_000_001) })
                Reject(() => Capacity1228Continuation.Return(c, bad, new FrozenFacts(f, tail: tail), out _), "second_return");
            Reject(() => Capacity1228Continuation.Return(c, tail with { IntentSha256 = Hash("changed") }, new FrozenFacts(f, tail: tail), out _));
        });
        Add("returned_baseline_controls_later_session_slot", () =>
        {
            var f = FixtureAt(); var c = Returned(f, Close(f), out var tail); var s = Session(c, ClosedSessionKind.Disconnect);
            var after = Capacity1228Continuation.ObserveSession(c, s, new FrozenFacts(f, [s], tail));
            Equal(after.Current.Context.Map, 100); Equal(after.Current.Context.Hp, 3000); Equal(after.ReturnTail, tail); Equal(after.Sequence, c.Sequence);
            var bad = s with { Current = s.Current with { Context = f.Close.After.Context with { Online = false } } };
            Reject(() => Capacity1228Continuation.ObserveSession(c, bad, new FrozenFacts(f, [bad], tail)));
        });
        Add("town_direct_close_distinct_from_field_close_return", () =>
        {
            var town = Close(FixtureAt(2, town: true)); var f = FixtureAt(); var field = Returned(f, Close(f), out _);
            Equal(town.Phase, CapacityPhase.ClosedInTown); Equal(field.Phase, CapacityPhase.ClosedInTown);
            Check(town.ReturnTail is null && field.ReturnTail is not null); Equal(town.Sequence, 3L); Equal(field.Sequence, 4L);
            Check(!Capacity1228ByteBudget.MaximumSuffix(7, false, true, true).IncludesOriginalReturn);
            Reject(() => Capacity1228Continuation.Return(town, Tail(town), new FrozenFacts(FixtureAt(2, town: true)), out _), "return_phase");
        });
        Add("cold_replay_joins_fixed_close_return_latest_slot", () =>
        {
            var f = FixtureAt(); var c = Close(f); var pre = Session(c, ClosedSessionKind.Reconnect);
            c = Capacity1228Continuation.ObserveSession(c, pre, new FrozenFacts(f, [pre])); c = Returned(f, c, out var tail);
            var post = Session(c, ClosedSessionKind.Disconnect, 2); c = Capacity1228Continuation.ObserveSession(c, post, new FrozenFacts(f, [post], tail));
            var proof = new FrozenFacts(f, [post], tail); var replay = Capacity1228Continuation.Replay(Copy(c), f.Open, f.Before, proof);
            Same(replay, c); Check(proof.OpenCalls > 0 && proof.CloseCalls > 0 && proof.ReturnCalls > 0 && proof.SessionCalls > 0);
            var forged = c with { ReturnTail = tail with { ReceiptIndex = tail.ReceiptIndex + 1 } };
            Reject(() => Capacity1228Continuation.Replay(forged, f.Open, f.Before, proof));
        });
        Add("return_rejects_wrong_receipt_revision_or_movement_join", () =>
        {
            var f = FixtureAt(); var c = Close(f); var tail = Tail(c);
            foreach (var bad in new[] { tail with { ReceiptIndex = tail.ReceiptIndex + 1 },
                tail with { After = tail.After with { Context = tail.After.Context with { ActorRevision = tail.After.Context.ActorRevision + 1 } } },
                tail with { After = tail.After with { Context = tail.After.Context with { Hp = 2999 } } },
                tail with { After = tail.After with { Movement = tail.After.Movement with { Session = tail.Before.Movement.Session } } } })
                Reject(() => Capacity1228Continuation.Return(c, bad, new FrozenFacts(f, tail: bad), out _));
        });
        Add("actual_compact_segment_serializer_lengths", () =>
        {
            var f = FixtureAt(); var c = Returned(f, Close(f), out var tail); var s = Session(c, ClosedSessionKind.Disconnect);
            var parts = Segments(f.Close, tail, s, 17); var measured = Measure(parts);
            Equal(measured.Bytes.Journal, (long)JsonSerializer.SerializeToUtf8Bytes(parts.Journal).Length);
            Equal(measured.Bytes.Source, (long)JsonSerializer.SerializeToUtf8Bytes(parts.Source).Length);
            Equal(measured.Bytes.Window, (long)JsonSerializer.SerializeToUtf8Bytes(parts.Window).Length);
            Equal(measured.Counts, new CapacityCounts(19, 20, 20)); Equal(measured.Bytes.Whole, 0L);
        });
        Add("actual_indented_whole_buffer_length_and_hard_cap", () =>
        {
            var parts = Segments(Close(FixtureAt()).Close, rows: 5);
            var value = new { Version = 3, World = new { Owners = new[] { parts.Journal, parts.Source, parts.Window } } };
            byte[] raw = JsonSerializer.SerializeToUtf8Bytes(value, new JsonSerializerOptions { WriteIndented = true });
            Equal(Capacity1228ByteBudget.WholeActualBytes(raw), (long)raw.Length);
            Check(raw.Length > Capacity1228ByteBudget.Encode(value).Length);
            byte[] exact = Encoding.UTF8.GetBytes("\"" + new string('a', Capacity1228ByteBudget.WholeLimit - 2) + "\"");
            Equal(Capacity1228ByteBudget.WholeActualBytes(exact), (long)Capacity1228ByteBudget.WholeLimit);
            Reject(() => Capacity1228ByteBudget.WholeActualBytes([.. exact, (byte)' ']));
        });
        Add("token_compaction_preserves_strings_escapes_and_numbers", () =>
        {
            const string raw = " { \"s\" : \"a b\\t\\u4e2d\\\\\\\"\", \"n\":1e+2, \"z\" : -0.0 } \n";
            const string expected = "{\"s\":\"a b\\t\\u4e2d\\\\\\\"\",\"n\":1e+2,\"z\":-0.0}";
            Equal(Encoding.UTF8.GetString(Capacity1228ByteBudget.CompactTokens(Encoding.UTF8.GetBytes(raw))), expected);
            var old = Original(3); byte[] pretty = JsonSerializer.SerializeToUtf8Bytes(old.Journal, new JsonSerializerOptions { WriteIndented = true });
            Same(CombatTestPassive1228Journal.ReadBounded(pretty), CombatTestPassive1228Journal.ReadBounded(Capacity1228ByteBudget.CompactTokens(pretty)));
        });
        Add("strict_reader_rejects_duplicate_unknown_missing_wrong_case", () =>
        {
            var state = Close(FixtureAt()); byte[] raw = Capacity1228ByteBudget.Encode(state); string text = Encoding.UTF8.GetString(raw);
            Reject(() => Capacity1228ByteBudget.ReadExact<CapacityClosedState>(Encoding.UTF8.GetBytes(text.Replace("\"StorageVersion\":3", "\"StorageVersion\":3,\"StorageVersion\":3", StringComparison.Ordinal)), 1_000_000));
            foreach (string mode in new[] { "unknown", "missing", "case", "duplicate-nested" })
            {
                var node = JsonNode.Parse(raw)!.AsObject();
                if (mode == "unknown") node["Unexpected"] = 1;
                else if (mode == "missing") node.Remove("ReturnTail");
                else if (mode == "case") { node.Remove("StorageVersion"); node["storageVersion"] = 3; }
                else { string nested = text.Replace("\"CharacterId\":7", "\"CharacterId\":7,\"CharacterId\":7", StringComparison.Ordinal); Reject(() => Capacity1228ByteBudget.ReadExact<CapacityClosedState>(Encoding.UTF8.GetBytes(nested), 1_000_000)); continue; }
                Reject(() => Capacity1228ByteBudget.ReadExact<CapacityClosedState>(JsonBytes(node), 1_000_000));
            }
        });
        Add("strict_reader_rejects_bad_utf8_null_comments_trailing_and_tokens", () =>
        {
            byte[][] bad = [[], [0xff], Encoding.UTF8.GetBytes("null"), Encoding.UTF8.GetBytes("{/*x*/\"Journal\":1,\"Source\":2,\"Window\":3}"),
                Encoding.UTF8.GetBytes("{\"Journal\":1,\"Source\":2,\"Window\":3,}"), Encoding.UTF8.GetBytes("{\"Journal\":1.0,\"Source\":2,\"Window\":3}"),
                Encoding.UTF8.GetBytes("{\"Journal\":1e0,\"Source\":2,\"Window\":3}"), Encoding.UTF8.GetBytes("{\"Journal\":-0,\"Source\":2,\"Window\":3}"),
                Encoding.UTF8.GetBytes("{\"Journal\":\"1\",\"Source\":2,\"Window\":3}")];
            foreach (var raw in bad) Reject(() => Capacity1228ByteBudget.ReadExact<CapacityCounts>(raw, 1024));
            var valid = Capacity1228ByteBudget.Encode(new CapacityCounts(1, 2, 3));
            Equal(Capacity1228ByteBudget.ReadExact<CapacityCounts>(valid, valid.Length), new CapacityCounts(1, 2, 3));
            Reject(() => Capacity1228ByteBudget.ReadExact<CapacityCounts>(valid, valid.Length - 1));
        });
        Add("utf16_escape_surrogate_serializer_upper_bound", () =>
        {
            foreach (string value in new[] { new string('\u0001', 128), new string('中', 128), string.Concat(Enumerable.Repeat("😀", 64)), new string('\ud800', 128), new string('"', 128) })
                Check(JsonSerializer.SerializeToUtf8Bytes(value).Length <= Capacity1228ByteBudget.Bound(typeof(string), false, 0, "Session"));
            Equal(Capacity1228ByteBudget.Bound(typeof(string), false, 0, "Session"), 770L);
            var c = Canonical(Context()) with { AuthenticationSession = new string('\u0001', 128) };
            Capacity1228Continuation.Canonical(c); Check(Capacity1228ByteBudget.Encode(c).Length <= Capacity1228ByteBudget.Bound(c.GetType(), false, 0));
            Reject(() => Capacity1228Continuation.Canonical(c with { AuthenticationSession = new string('a', 129) }));
        });
        Add("numeric_width_growth_and_finite_double_bound", () =>
        {
            foreach (long value in new[] { long.MinValue, -1L, 0, 9, 10, long.MaxValue }) Check(JsonSerializer.SerializeToUtf8Bytes(value).Length <= 20);
            foreach (double value in new[] { double.MinValue, double.MaxValue, double.Epsilon, -double.Epsilon, -0.0, 1e-100, 1e100 })
                Check(JsonSerializer.SerializeToUtf8Bytes(value).Length <= Capacity1228ByteBudget.Bound(typeof(double), false, 0));
            Check(JsonSerializer.SerializeToUtf8Bytes(1000L).Length > JsonSerializer.SerializeToUtf8Bytes(999L).Length);
            foreach (double bad in new[] { double.NaN, double.PositiveInfinity, double.NegativeInfinity })
            { var c = Canonical(Context()); Reject(() => Capacity1228Continuation.Canonical(c with { Movement = c.Movement with { X = bad } })); }
        });
        Add("nonce_hash_session_and_payload_maximums_enforced", () =>
        {
            var f = FixtureAt(); var trigger = new CapacityTrigger(2702, new string('x', 64), Id(4), Hash("payload"));
            _ = Close(f with { Close = f.Close with { Trigger = trigger } });
            _ = Close(f with { Close = f.Close with { Trigger = trigger with { Opcode = 2011, OperationId = "" } } });
            foreach (var bad in new[] { trigger with { RequestId = new string('x', 65) }, trigger with { OperationId = new string('a', 33) },
                trigger with { PayloadSha256 = new string('A', 64) }, trigger with { Opcode = 1 }, trigger with { RequestId = "中" } })
                Reject(() => Close(f with { Close = f.Close with { Trigger = bad } }));
            var c = Close(f); var tail = Tail(c);
            tail = tail with { IntentPayloadBase64 = PadPayload(tail.IntentPayloadBase64, 1024),
                ReceiptPayloadBase64 = PadPayload(tail.ReceiptPayloadBase64, 1024), ResolutionPayloadBase64 = PadPayload(tail.ResolutionPayloadBase64, 4096) };
            _ = Capacity1228Continuation.Return(c, tail, new FrozenFacts(f, tail: tail), out _);
            foreach (var bad in new[] { tail with { IntentPayloadBase64 = Payload(1025) }, tail with { ReceiptPayloadBase64 = "!" },
                tail with { ResolutionPayloadBase64 = Payload(4097) }, tail with { IntentPayloadBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("{\"x\":1,\"x\":2}")) },
                tail with { IntentPayloadBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("[]")) } })
                Reject(() => Capacity1228Continuation.Return(c, bad, new FrozenFacts(f, tail: bad), out _));
        });
        Add("stop_route_count_digest_contract_not_route_replay", () =>
        {
            var f = FixtureAt(10, true); _ = Close(f with { Close = f.Close with { OriginalWaypointCount = 256 } });
            foreach (var bad in new[] { f.Close with { OriginalWaypointCount = 0 }, f.Close with { OriginalWaypointCount = 257 },
                f.Close with { OriginalRouteSha256 = "" }, f.Close with { After = f.Close.After with { Movement = f.Close.After.Movement with { Sequence = 8 } } } })
                Reject(() => Close(f with { Close = bad }));
        });
        Add("actual_terminal_suffix_bounded_compact_and_indented", () =>
        {
            foreach (bool moving in new[] { false, true })
            {
                var f = FixtureAt(10, moving); var c = Returned(f, Close(f), out var tail); var session = Session(c, ClosedSessionKind.Reconnect);
                tail = tail with { IntentPayloadBase64 = PadPayload(tail.IntentPayloadBase64, 1024),
                    ReceiptPayloadBase64 = PadPayload(tail.ReceiptPayloadBase64, 1024), ResolutionPayloadBase64 = PadPayload(tail.ResolutionPayloadBase64, 4096) };
                var start = Segments(rows: 10, openMoving: moving); var end = Segments(f.Close, tail, session, 10, openMoving: moving);
                var before = Measure(start, moving); var after = Measure(end); var reserve = Capacity1228ByteBudget.MaximumSuffix(7, moving, false, false);
                Check(after.Bytes.Journal - before.Bytes.Journal <= reserve.Bytes.Journal);
                Check(after.Bytes.Source - before.Bytes.Source <= reserve.Bytes.Source);
                Check(after.Bytes.Window - before.Bytes.Window <= reserve.Bytes.Window);
                byte[] Whole((CapacitySegment Journal, CapacitySegment Source, CapacitySegment Window) x) =>
                    Capacity1228ByteBudget.Encode(new { Version = 3, World = new { Owners = new[] { new { x.Journal, x.Source, x.Window } } } }, true);
                Check(Whole(end).Length - Whole(start).Length <= reserve.Bytes.Whole);
                Equal(after.Counts.Journal - before.Counts.Journal, reserve.Counts.Journal);
                Equal(after.Counts.Source - before.Counts.Source, reserve.Counts.Source);
                foreach (object value in new object[] { f.Close, tail, session })
                    Check(JsonSerializer.SerializeToUtf8Bytes(value, value.GetType(), Capacity1228ByteBudget.Persisted).Length <= Capacity1228ByteBudget.Bound(value.GetType(), true, 0));
            }
        });
        Add("exact_each_byte_limit_fits_one_byte_over_closes", () =>
        {
            var exact = new CapacityBytes(Capacity1228ByteBudget.JournalLimit, Capacity1228ByteBudget.SourceLimit, Capacity1228ByteBudget.WindowLimit, 0);
            Equal(Decision(Usage(exact), whole: Capacity1228ByteBudget.WholeLimit).Kind, CapacityDecisionKind.Fit);
            var values = new[] { (exact with { Journal = exact.Journal + 1 }, CapacityCause.JournalBytes),
                (exact with { Source = exact.Source + 1 }, CapacityCause.SourceBytes), (exact with { Window = exact.Window + 1 }, CapacityCause.WindowBytes) };
            foreach (var (bytes, reason) in values) { var d = Decision(Usage(bytes)); Equal(d.Kind, CapacityDecisionKind.CloseCurrent); Equal(d.Reasons, reason); }
            Equal(Decision(Usage(), whole: Capacity1228ByteBudget.WholeLimit + 1L).Reasons, CapacityCause.WholeBytes);
        });
        Add("each_count_ceiling_and_combined_reason_flags", () =>
        {
            Equal(Decision(Usage(counts: new(256, 512, 512))).Kind, CapacityDecisionKind.Fit);
            foreach (var count in new[] { new CapacityCounts(257, 0, 0), new CapacityCounts(0, 513, 0), new CapacityCounts(0, 0, 513) })
                Equal(Decision(Usage(counts: count)).Reasons, CapacityCause.Count);
            var all = Decision(Usage(new(Capacity1228ByteBudget.JournalLimit + 1L, Capacity1228ByteBudget.SourceLimit + 1L, Capacity1228ByteBudget.WindowLimit + 1L, 0), new(257, 0, 0)), whole: Capacity1228ByteBudget.WholeLimit + 1L);
            Equal((int)all.Reasons, 31);
        });
        Add("new_owner_rejects_without_committed_terminal_reserve", () =>
        {
            var reserve = Capacity1228ByteBudget.MaximumSuffix(7, false, false, false);
            var u = Usage(new(Capacity1228ByteBudget.JournalLimit - reserve.Bytes.Journal + 1, 0, 0, 0), closed: false);
            Equal(Decision(u, reserve, committed: false).Kind, CapacityDecisionKind.RejectNoReservation);
            Equal(Decision(u, reserve, committed: true).Kind, CapacityDecisionKind.CloseCurrent);
        });
        Add("all_owner_reserves_and_legacy_growth_count_together", () =>
        {
            CapacityOwnerUsage[] owners = [Usage(owner: 7), Usage(owner: 8), Usage(owner: 9)];
            CapacityReserve[] reserve = [Reserve(7, 100), Reserve(8, 200), Reserve(9, 300)];
            long actual = Capacity1228ByteBudget.WholeLimit - 650;
            Equal(Capacity1228ByteBudget.Decide(owners, reserve, actual, 50, 7, true).Kind, CapacityDecisionKind.Fit);
            Equal(Capacity1228ByteBudget.Decide(owners, reserve, actual + 1, 50, 7, true).Reasons, CapacityCause.WholeBytes);
            Equal(Capacity1228ByteBudget.Decide(owners, reserve, actual, 51, 7, true).Reasons, CapacityCause.WholeBytes);
            Equal(Capacity1228ByteBudget.Decide(owners, reserve.Reverse().ToArray(), actual, 50, 7, true).Kind, CapacityDecisionKind.Fit);
        });
        Add("closed_owner_keeps_return_reserve_until_returned", () =>
        {
            var awaiting = Capacity1228ByteBudget.MaximumSuffix(7, false, true, false);
            var returned = Capacity1228ByteBudget.MaximumSuffix(7, false, true, true);
            Check(!awaiting.IncludesOriginalReturn && !returned.IncludesOriginalReturn, "original 16KiB obligation belongs only to the separate legacy list");
            Equal(awaiting.Counts, new CapacityCounts(1, 2, 2)); Equal(returned.Counts, new CapacityCounts(0, 1, 1));
            Check(awaiting.Bytes.Whole > returned.Bytes.Whole && returned.Bytes.Whole > 0);
            Equal(Decision(Usage(), awaiting, Capacity1228ByteBudget.WholeLimit - returned.Bytes.Whole).Reasons, CapacityCause.WholeBytes);
            Equal(Decision(Usage(), returned, Capacity1228ByteBudget.WholeLimit - returned.Bytes.Whole).Kind, CapacityDecisionKind.Fit);
        });
        Add("owner_local_reserve_arithmetic_cannot_borrow_peer_bytes", () =>
        {
            var own = Capacity1228ByteBudget.MaximumSuffix(7, false, false, false); var peer = Capacity1228ByteBudget.MaximumSuffix(8, false, true, false);
            CapacityOwnerUsage[] owners = [Usage(new(Capacity1228ByteBudget.JournalLimit - own.Bytes.Journal + 1, 0, 0, 0)), Usage(owner: 8)];
            var decision = Capacity1228ByteBudget.Decide(owners, [own, peer], 0, 0, 7, true);
            Equal(decision.Reasons, CapacityCause.JournalBytes); Equal(peer, Capacity1228ByteBudget.MaximumSuffix(8, false, true, false));
        });
        Add("cold_remaining_reserve_inequality_pure_only", () =>
        {
            var f = FixtureAt(); var state = Close(f); var restored = Capacity1228Continuation.Replay(state, f.Open, f.Before, new FrozenFacts(f));
            var reserve = Capacity1228ByteBudget.MaximumSuffix(7, false, true, restored.Phase == CapacityPhase.ClosedInTown);
            var measured = Measure(Segments(restored.Close, rows: 2));
            Equal(Decision(measured, reserve, Capacity1228ByteBudget.WholeLimit - reserve.Bytes.Whole).Kind, CapacityDecisionKind.Fit);
            Equal(Decision(measured, reserve, Capacity1228ByteBudget.WholeLimit - reserve.Bytes.Whole + 1).Kind, CapacityDecisionKind.CloseCurrent);
        });
        Add("unbounded_type_property_or_depth_fails_configuration", () =>
        {
            Reject(() => Capacity1228ByteBudget.Bound(typeof(string), false, 0, "UnboundedField"));
            Reject(() => Capacity1228ByteBudget.Bound(typeof(List<string>), false, 0));
            Reject(() => Capacity1228ByteBudget.MaximumSuffix(0, false, false, false));
            Reject(() => Capacity1228ByteBudget.MaximumSuffix(7, false, false, false, 17));
        });
        Add("adversarial_negative_overflow_and_owner_sets_rejected", () =>
        {
            Reject(() => Decision(Usage(new(-1, 0, 0, 0)))); Reject(() => Decision(Usage(counts: new(-1, 0, 0))));
            Reject(() => Decision(Usage(), whole: -1)); Reject(() => Decision(Usage(), legacy: -1));
            Reject(() => Decision(Usage(), Reserve(7, 1), long.MaxValue));
            Reject(() => Decision(Usage(counts: new(int.MaxValue, 0, 0)), Reserve(counts: new(1, 0, 0))));
            Reject(() => Capacity1228ByteBudget.Decide([Usage(), Usage()], [Reserve(), Reserve()], 0, 0, 7, true));
            Reject(() => Capacity1228ByteBudget.Decide([Usage()], [], 0, 0, 7, true));
            Reject(() => Capacity1228ByteBudget.Decide([Usage()], [Reserve(8)], 0, 0, 7, true));
            Reject(() => Capacity1228ByteBudget.Decide([Usage()], [Reserve()], 0, 0, 8, true));
            var owners = Enumerable.Range(1, 32).Select(i => Usage(owner: (uint)i)).ToArray(); var reserves = owners.Select(x => Reserve(x.Owner)).ToArray();
            Equal(Capacity1228ByteBudget.Decide(owners, reserves, 0, 0, 1, true).Kind, CapacityDecisionKind.Fit);
            Reject(() => Capacity1228ByteBudget.Decide([.. owners, Usage(owner: 33)], [.. reserves, Reserve(33)], 0, 0, 1, true));
        });
        Add("trigger_binds_exact_original_request_identity_pure_only", () =>
        {
            var f = FixtureAt(); var trigger = new CapacityTrigger(2702, "request-17", Id(51), Hash("exact payload"));
            f = f with { Close = f.Close with { Trigger = trigger } }; var proof = new FrozenFacts(f);
            Equal(Close(f, proof).Close.Trigger, trigger);
            Reject(() => Capacity1228Continuation.Close(f.Open, f.Before, f.Sealed, f.Close with { Trigger = trigger with { RequestId = "request-18" } }, proof), "independent_close");
        });
        Add("owner_frame_anchor_not_a_global_clock", () =>
        {
            var f = FixtureAt(10); Check(f.Open.LastFrame > 0); var bad = f with { Close = f.Close with { AcceptedFrame = 0 } };
            Reject(() => Close(bad), "close_before"); Equal(Close(f).Close.AcceptedFrame, f.TriggerFrontier);
        });
        Add("same_frame_due251_stop252_close253_pure_order", () =>
        {
            var original = Original(250); var due = SelectedPassive1228.Tick(original.Final, original.Final.Context.Owner,
                original.Final.Context.MapEpoch, SelectedPassive1228.NextTickFrame(original.Final));
            Equal(due.State.Sequence, 251L); var f = FixtureAt(251, true); Same(due.State, f.Open);
            f = f with { TriggerFrontier = due.State.LastFrame, Close = f.Close with { AcceptedFrame = due.State.LastFrame, SkippedDueThroughFrame = due.State.LastFrame } };
            var close = Close(f); Equal(close.Close.AcceptedFrame, due.State.LastFrame); Equal(close.Sequence, 253L);
            Equal(close.Close.Before.Context, due.State.Context); Equal(close.Close.After.Context, due.State.Context);
        });
        Add("real_old_core_252_clock_proposals_replay_and_compact_fit", () =>
        {
            var stream = Original(252, false); Equal(stream.Journal.Entries.Count, 252);
            Check(stream.Journal.Entries.All(x => x.Kind == "tick" && x.Tick is { ActualHeal: 0 }));
            Equal(stream.Window.Facts.Count, 252); Check(stream.Window.Facts.All(x => x.Kind == Passive1228SourceFactKind.ClockCheckpoint));
            Same(ReplayOriginal(stream), stream.Final);
            Check(JsonSerializer.SerializeToUtf8Bytes(stream.Journal).Length <= Capacity1228ByteBudget.JournalLimit);
            Check(Passive1228AuthorityWindow.EncodeCandidate(stream.Window).Length <= Capacity1228ByteBudget.WindowLimit);
            Equal(stream.Final.Sequence, 252L); Equal(stream.Final.Context.Hp, 3000);
        });
        Add("selected_field252_compact_real_proposals_plus_reserve_fit", () =>
        {
            var stream = Original(252); Same(ReplayOriginal(stream), stream.Final);
            Equal(stream.Journal.Entries.Count(x => x.Kind == "tick"), 250); Equal(stream.Final.Context.Map, 105);
            var s = Segments(); s.Journal = s.Journal with { Prefix = Element(stream.Journal) };
            s.Window = s.Window with { Prefix = Element(stream.Window) };
            // A synthetic Records prefix proves only the size calculator. No
            // production HostSource serialization claim is made by this test.
            s.Source = s.Source with { Prefix = Element(new { WindowId = Id(77), Initial = stream.Window.Initial.HostContext,
                Records = stream.Window.Facts.Select(x => new { x.Reference, After = stream.Window.Final.HostContext }).ToArray() }) };
            var usage = Measure(s, false, false); var reserve = Capacity1228ByteBudget.MaximumSuffix(7, false, false, false);
            var whole = Capacity1228ByteBudget.Encode(new { Owners = new[] { new { s.Journal, s.Source, s.Window } } }, true);
            var result = Decision(usage, reserve, whole.Length); Equal(result.Kind, CapacityDecisionKind.Fit);
            Equal(usage.Counts, new CapacityCounts(252, 252, 252));
        });
        Add("byte_threshold_derived_from_actual_encoding_not_fixed232", () =>
        {
            var s = Segments(rows: 17); var reserve = Capacity1228ByteBudget.MaximumSuffix(7, false, false, false);
            int capacity = checked((int)(Capacity1228ByteBudget.JournalLimit - reserve.Bytes.Journal));
            var seed = s.Journal with { Prefix = Element(new { Entries = new[] { new { Padding = "" } } }) };
            int padding = capacity - Capacity1228ByteBudget.Encode(seed).Length; Check(padding > 0);
            var exact = seed with { Prefix = Element(new { Entries = new[] { new { Padding = new string('a', padding) } } }) };
            Equal(Capacity1228ByteBudget.Encode(exact).Length, capacity);
            s.Journal = exact; var fit = Measure(s, false, false); Equal(Decision(fit, reserve).Kind, CapacityDecisionKind.Fit);
            s.Journal = exact with { Prefix = Element(new { Entries = new[] { new { Padding = new string('a', padding + 1) } } }) };
            var over = Measure(s, false, false); Equal(Decision(over, reserve).Reasons, CapacityCause.JournalBytes);
            Equal(fit.Counts.Journal, 1); Equal(over.Counts.Journal, 1);
        });
        Add("segment_tail_disagreement_and_invalid_prefix_rejected", () =>
        {
            var s = Segments(Close(FixtureAt()).Close);
            Reject(() => Capacity1228ByteBudget.Measure(7, s.Journal, s.Source with { Close = null }, s.Window, false, true));
            Reject(() => Capacity1228ByteBudget.Measure(7, s.Journal with { Prefix = Element(new { Entries = 1 }) }, s.Source, s.Window, false, true));
            Reject(() => Capacity1228ByteBudget.Measure(0, s.Journal, s.Source, s.Window, false, true));
        });
        Add("measured_ticket_binds_exact_buffer_and_independent_obligations", () =>
        {
            byte[] raw = Snapshot(); var source = new FrozenLegacy(raw, OriginalReturnObligations()); var ticket = CapacityMeasuredTicket.Capture(raw, source);
            Equal(source.Calls, 1); Equal(ticket.WholeBytes, (long)raw.Length); Equal(ticket.SnapshotSha256, CapacityMeasuredTicket.Digest(raw));
            Check(ticket.Protected); Equal(ticket.Owners.Count, 1); Equal(ticket.Reserves.Count, 1);
            Equal(CapacityMeasuredTicket.Evaluate(ticket, ticket, raw, 7).Kind, CapacityDecisionKind.Fit);
            byte[] changed = Snapshot(padding: 1); Reject(() => CapacityMeasuredTicket.Evaluate(ticket, ticket, changed, 7), "current_saved_reserve");
            Reject(() => CapacityMeasuredTicket.Capture(raw, new FrozenLegacy(raw, OriginalReturnObligations(), Hash("wrong-snapshot"))), "legacy_snapshot_identity");
            Reject(() => CapacityMeasuredTicket.Evaluate(ticket, ticket, raw, 8), "current_saved_owner");
        });
        Add("original_16k_return_obligation_once_for_all_field_players", () =>
        {
            byte[] raw = Snapshot(extraCombatPlayers: 1); var obligations = OriginalReturnObligations(2); var ticket = Ticket(raw, 2);
            Equal(ticket.Owners.Count, 1); Equal(ticket.LegacyAndHeaderReserve, 2L * 16 * 1024 + 18 + 17);
            Check(ticket.Reserves.All(x => !x.IncludesOriginalReturn));
            Reject(() => CapacityMeasuredTicket.Capture(raw, new FrozenLegacy(raw, obligations.Take(1))), "all_original_returns_reserved");
            Reject(() => CapacityMeasuredTicket.Capture(raw, new FrozenLegacy(raw, [.. obligations, obligations[0]])), "legacy_reserve_shape");
            Reject(() => CapacityMeasuredTicket.Capture(raw, new FrozenLegacy(raw, [obligations[0] with { Bytes = 16 * 1024 - 1 }, obligations[1]])), "original_return_reserve_once");
        });
        Add("measured_whole_exact_reservation_boundary_and_global_rejection", () =>
        {
            byte[] savedBytes = Snapshot(ownerCount: 2); var saved = Ticket(savedBytes, 2);
            long reserved = saved.LegacyAndHeaderReserve + saved.Reserves.Sum(x => x.Bytes.Whole);
            int padding = checked((int)(Capacity1228ByteBudget.WholeLimit - reserved - savedBytes.Length)); Check(padding > 0);
            byte[] exact = Snapshot(padding: padding, ownerCount: 2); var fits = Ticket(exact, 2); Check(fits.Protected);
            Equal(fits.WholeBytes + fits.LegacyAndHeaderReserve + fits.Reserves.Sum(x => x.Bytes.Whole), (long)Capacity1228ByteBudget.WholeLimit);
            byte[] overBytes = Snapshot(padding: padding + 1, ownerCount: 2); var over = Ticket(overBytes, 2); Check(!over.Protected);
            Equal(CapacityMeasuredTicket.Evaluate(saved, over, savedBytes, 7), new CapacityDecision(CapacityDecisionKind.CloseCurrent, CapacityCause.WholeBytes));
            Equal(CapacityMeasuredTicket.Evaluate(saved, over, savedBytes, null), new CapacityDecision(CapacityDecisionKind.RejectNoReservation, CapacityCause.WholeBytes));
            Reject(() => CapacityMeasuredTicket.Evaluate(over, saved, overBytes, 7), "current_saved_reserve");
            Equal(CapacityMeasuredTicket.Evaluate(saved, fits, savedBytes, null).Kind, CapacityDecisionKind.Fit);
        });
        Add("header_counter_width_growth_reserved_exactly", () =>
        {
            byte[] raw = Snapshot(commit: 9, frame: 99); var before = Ticket(raw);
            byte[] advanced = Snapshot(commit: 10, frame: 100); var after = Ticket(advanced);
            Equal(after.WholeBytes - before.WholeBytes, 2L); Equal(before.LegacyAndHeaderReserve - after.LegacyAndHeaderReserve, 2L);
            Equal(before.WholeBytes + before.LegacyAndHeaderReserve, after.WholeBytes + after.LegacyAndHeaderReserve);
            foreach (long invalid in new[] { 0L, -1L, long.MaxValue })
            { byte[] bad = Snapshot(commit: invalid); Reject(() => Ticket(bad), "header_integer"); }
        });
        Add("measured_old_mixed_generations_and_owner_keys_rejected", () =>
        {
            byte[] raw = Snapshot();
            foreach (var path in new[] { "Version", "Mode", "SchemaVersion", "PolicyId", "CharacterId", "OwnerKey" })
            {
                var node = JsonNode.Parse(raw)!.AsObject(); var world = node["Passive1228World"]!.AsObject();
                if (path == "Version") node["Version"] = 2;
                else if (path == "Mode") node["Mode"] = "gs-business-lua55-online-passive1228-v2";
                else if (path == "SchemaVersion") world["SchemaVersion"] = 2;
                else if (path == "PolicyId") world["PolicyId"] = "old-policy";
                else if (path == "CharacterId") world["Owners"]!["7"]!["CharacterId"] = 8;
                else { var owners = world["Owners"]!.AsObject(); var item = owners["7"]; owners.Remove("7"); owners["07"] = item; }
                byte[] bad = JsonBytes(node); Reject(() => Ticket(bad));
            }
        });
        Add("stop_saved179_close_frontier180_return_cannot_rewind", () =>
        {
            var f = FixtureAt(2, true);
            f = f with { SavedFrame = 179, TriggerFrontier = 180, Close = f.Close with { StopAcceptedFrame = 179, AcceptedFrame = 180, SkippedDueThroughFrame = 180 } };
            var closed = Close(f); Equal(closed.Close.StopAcceptedFrame, (long?)179); Equal(closed.Close.AcceptedFrame, 180L);
            var tail = Tail(closed); Equal(tail.AcceptedFrame, 180L);
            var stale = tail with { AcceptedFrame = 179 };
            Reject(() => Capacity1228Continuation.Return(closed, stale, new FrozenFacts(f, tail: stale), out _), "return_anchor");
            _ = Capacity1228Continuation.Return(closed, tail, new FrozenFacts(f, tail: tail), out bool replay); Check(!replay);
            Reject(() => Close(f with { Close = f.Close with { StopAcceptedFrame = 178 } }), "close_before");
            Reject(() => Close(f with { Close = f.Close with { AcceptedFrame = 179 } }), "close_before");
            Reject(() => Close(f with { Close = f.Close with { SkippedDueThroughFrame = 181 } }), "close_before");
        });
        Add("measured_saved_owner_generation_window_cannot_disappear", () =>
        {
            byte[] raw = Snapshot(ownerCount: 2); var saved = Ticket(raw, 2);
            byte[] removed = Snapshot(ownerCount: 1, extraCombatPlayers: 1); var fewer = Ticket(removed, 2);
            Reject(() => CapacityMeasuredTicket.Evaluate(saved, fewer, raw, 7));
            foreach (bool generation in new[] { true, false })
            {
                var node = JsonNode.Parse(raw)!; var owner = node["Passive1228World"]!["Owners"]!["7"]!;
                if (generation) owner["Generation"] = 2; else owner["Source"]!["Prefix"]!["WindowId"] = Id(999);
                byte[] changed = JsonBytes(node); var candidate = Ticket(changed, 2);
                Reject(() => CapacityMeasuredTicket.Evaluate(saved, candidate, raw, 7));
            }
        });
        Add("close_validates_original_selected_receipts_and_tick_domain", () =>
        {
            var f = FixtureAt();
            Reject(() => Close(f with { Open = f.Open with { SelectionReceipts = null } }), "selected_source_admission");
            Reject(() => Close(f with { Open = f.Open with { LastTickFrame = 1 } }), "state_domain");
            Equal(Close(f).Close, f.Close);
        });
        Add("authenticated_resume_same_ticket_new_movement_is_valid", () =>
        {
            var f = FixtureAt(); var c = Close(f); var resume = Session(c, ClosedSessionKind.Reconnect);
            resume = resume with { Current = resume.Current with { AuthenticationSession = c.Current.AuthenticationSession } };
            var result = Capacity1228Continuation.ObserveSession(c, resume, new FrozenFacts(f, [resume]));
            Equal(result.Current.AuthenticationSession, c.Current.AuthenticationSession);
            Check(result.Current.Movement.Session != c.Current.Movement.Session); Equal(result.Current.Movement.Sequence, 0L);
            Same(Capacity1228Continuation.Replay(result, f.Open, f.Before, new FrozenFacts(f, [resume])), result);
            var stale = resume with { Current = resume.Current with { Movement = resume.Current.Movement with { Session = c.Current.Movement.Session } } };
            Reject(() => Capacity1228Continuation.ObserveSession(c, stale, new FrozenFacts(f, [stale])), "reconnect_actual_bind");
        });
        Add("candidate_over4m_measured_while_saved_over4m_rejected", () =>
        {
            byte[] original = Snapshot(); var saved = Ticket(original); Check(saved.Protected);
            byte[] over = Snapshot(padding: Capacity1228ByteBudget.WholeLimit + 1 - original.Length);
            Equal(over.Length, Capacity1228ByteBudget.WholeLimit + 1);
            Reject(() => Ticket(over), "working_buffer_bound");
            var measured = CapacityMeasuredTicket.CaptureCandidate(over, new FrozenLegacy(over, OriginalReturnObligations()));
            Check(!measured.Protected);
            Equal(CapacityMeasuredTicket.Evaluate(saved, measured, original, 7),
                new CapacityDecision(CapacityDecisionKind.CloseCurrent, CapacityCause.WholeBytes));
            Equal(CapacityMeasuredTicket.Evaluate(saved, measured, original, null).Kind, CapacityDecisionKind.RejectNoReservation);
        });
        Add("occupied_session_slot_growth_is_nonnegative_and_reserved", () =>
        {
            var f = FixtureAt(); var closed = Close(f); var small = Session(closed, ClosedSessionKind.Reconnect);
            var large = small with { Current = small.Current with { AuthenticationSession = new string('\u0001', 128),
                Movement = small.Current.Movement with { Session = new string('\u0002', 128) } } };
            _ = Capacity1228Continuation.ObserveSession(closed, large, new FrozenFacts(f, [large]));
            var before = Segments(f.Close, session: small, rows: 2); var after = Segments(f.Close, session: large, rows: 2);
            var reserve = Capacity1228ByteBudget.MaximumSuffix(7, false, true, false, currentSession: small);
            var nextReserve = Capacity1228ByteBudget.MaximumSuffix(7, false, true, false, currentSession: large);
            Equal(reserve.Counts.Source, nextReserve.Counts.Source); Equal(reserve.Counts.Journal, 1);
            Check(nextReserve.Bytes.Whole >= 0 && nextReserve.Bytes.Journal >= 0);
            Check(nextReserve.Bytes.Whole <= reserve.Bytes.Whole);
            Check(Measure(after).Bytes.Journal - Measure(before).Bytes.Journal <= reserve.Bytes.Journal);
            byte[] Whole((CapacitySegment Journal, CapacitySegment Source, CapacitySegment Window) x) =>
                Capacity1228ByteBudget.Encode(new { Passive1228World = new { Owners = new Dictionary<string, object>
                    { ["7"] = new { x.Journal, x.Source, x.Window } } } }, true);
            long growth = Whole(after).LongLength - Whole(before).LongLength;
            Check(growth > 0 && growth <= reserve.Bytes.Whole);
        });
        Add("depth5_matches_actual_layout_and_depth4_is_rejected", () =>
        {
            var fact = FixtureAt().Close;
            byte[] raw = Capacity1228ByteBudget.Encode(new { Passive1228World = new { Owners = new Dictionary<string, object>
                { ["7"] = new { Journal = new { Close = fact } } } } }, true);
            using var doc = JsonDocument.Parse(raw);
            var actual = doc.RootElement.GetProperty("Passive1228World").GetProperty("Owners").GetProperty("7").GetProperty("Journal").GetProperty("Close");
            Equal((long)Encoding.UTF8.GetByteCount(actual.GetRawText()), Capacity1228ByteBudget.AtDepth(fact, 5));
            Check(Capacity1228ByteBudget.AtDepth(fact, 4) < Capacity1228ByteBudget.AtDepth(fact, 5));
            Reject(() => Capacity1228ByteBudget.MaximumSuffix(7, false, false, false, wholeDepth: 4), "suffix_input");
        });
        Add("measured_flags_cannot_hide_open253_or_moving_state", () =>
        {
            var open = Segments(rows: 253);
            Reject(() => Measure(open, closed: true), "measured_phase_flags");
            Check((Decision(Measure(open)).Reasons & CapacityCause.Count) != 0);
            var moving = Segments(rows: 2, openMoving: true);
            Reject(() => Measure(moving, moving: false), "measured_phase_flags");
            Reject(() => Measure(Segments(FixtureAt().Close), moving: true), "measured_phase_flags");
        });
        Add("seal_exact_prefix_close_bytes_ignore_continuation_slots", () =>
        {
            var f = FixtureAt(); var parts = Segments(f.Close, rows: 2);
            var seal = Capacity1228ByteBudget.ComputeSeal(parts.Journal, parts.Source, parts.Window);
            string Digest(CapacitySegment x) => Convert.ToHexString(SHA256.HashData(Capacity1228ByteBudget.Encode(x))).ToLowerInvariant();
            Equal(seal, new SealedIdentity(Digest(parts.Source), Digest(parts.Window), Digest(parts.Journal)));
            f = f with { Sealed = seal }; var closed = Close(f); var tail = Tail(closed); var session = Session(closed, ClosedSessionKind.Reconnect);
            var continued = Segments(f.Close, tail, session, rows: 2);
            Equal(Capacity1228ByteBudget.VerifySealReferences(continued.Journal, continued.Source, continued.Window), seal);
            var changedPrefix = parts.Journal with { Prefix = Element(new { Entries = new[] { 0, 1, 2 } }) };
            Check(Capacity1228ByteBudget.ComputeSeal(changedPrefix, parts.Source, parts.Window).JournalSha256 != seal.JournalSha256);
            var changedClose = f.Close with { Cause = CapacityCause.WholeBytes };
            var different = Segments(changedClose, rows: 2);
            Check(Capacity1228ByteBudget.ComputeSeal(different.Journal, different.Source, different.Window) != seal);
            Reject(() => Capacity1228ByteBudget.ComputeSeal(parts.Journal with { Close = null }, parts.Source, parts.Window), "seal_segment_shape");
            var forged = continued.Journal with { LatestSession = session with { Sealed = seal with { SourceSha256 = Hash("forged") } } };
            Reject(() => Capacity1228ByteBudget.VerifySealReferences(forged, continued.Source, continued.Window), "computed_seal_reference");
        });
        Add("measured_closed_ticket_rechecks_actual_sealed_bytes", () =>
        {
            var node = JsonNode.Parse(Snapshot(closed: true))!;
            var owner = node["Passive1228World"]!["Owners"]!["7"]!;
            CapacitySegment Read(string name) => Capacity1228ByteBudget.ReadExact<CapacitySegment>(JsonBytes(owner[name]!), Capacity1228ByteBudget.WholeLimit);
            var j = Read("Journal"); var s = Read("Source"); var w = Read("Window");
            var seal = Capacity1228ByteBudget.ComputeSeal(j, s, w);
            var f = FixtureAt() with { Sealed = seal }; var session = Session(Close(f), ClosedSessionKind.Reconnect);
            foreach (string name in new[] { "Journal", "Source", "Window" }) owner[name]!["LatestSession"] = JsonNode.Parse(Capacity1228ByteBudget.Encode(session));
            byte[] valid = JsonBytes(node); _ = Ticket(valid);
            foreach (string name in new[] { "Journal", "Source", "Window" }) owner[name]!["LatestSession"]!["Sealed"]!["JournalSha256"] = Hash("forged-seal");
            byte[] forged = JsonBytes(node); Reject(() => Ticket(forged), "computed_seal_reference");
        });
    }
}
