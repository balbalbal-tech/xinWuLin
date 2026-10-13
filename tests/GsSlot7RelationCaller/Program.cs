using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Server.GS.Slot7RelationCaller;

internal static class Program
{
    private static int checks;
    private static void Require(bool condition, string context)
    { checks++; if (!condition) throw new InvalidOperationException(context); }
    private static void Same(JsonNode? expected, JsonNode? actual, string context)
    { Require(JsonNode.DeepEquals(expected, actual), $"{context}: expected {expected?.ToJsonString()} actual {actual?.ToJsonString()}"); }
    private static string Hex(ReadOnlySpan<byte> b) => Convert.ToHexString(b).ToLowerInvariant();
    private static byte[] Terminated(string hex)
    { byte[] b = Convert.FromHexString(hex); return b.Contains((byte)0) ? b : b.Concat(new byte[] { 0 }).ToArray(); }
    private static uint Raw32(JsonNode value) => unchecked((uint)value.GetValue<long>());
    private static long Signed64(JsonNode value) => unchecked((long)value.GetValue<ulong>());
    private static JsonNode ReadGzip(string path)
    { using var file = File.OpenRead(path); using var stream = new GZipStream(file, CompressionMode.Decompress); return JsonNode.Parse(stream)!; }
    private static string HashFile(string path) => Hex(SHA256.HashData(File.ReadAllBytes(path)));

    // Test observer records values emitted by real operation sites. It does not compute
    // expected relations. Independent frozen outputs and compilation-valid mutations below
    // constrain both state/wire values and event sequence. Separate route ports also record
    // actual invocations and sender snapshots, so a self-reported send is never sufficient.
    private sealed class Observer(Dictionary<ulong, string> names) : INew_Slot7Observer
    {
        public JsonArray Events { get; } = [];
        public Action<string, object?[]>? OnEvent { get; set; }
        public void Observe(string operation, params object?[] values)
        {
            JsonArray row = new() { operation };
            for (int i = 0; i < values.Length; i++)
            {
                bool identity = (operation == "evaluate" && i < 2) ||
                    (operation == "read_pool_item" && i == 1) ||
                    ((operation == "read_record_key" || operation == "read_record_default") && i == 0);
                if (identity && values[i] is ulong handle) row.Add(names[handle]);
                else row.Add(JsonSerializer.SerializeToNode(values[i]));
            }
            Events.Add(row); OnEvent?.Invoke(operation, values);
        }
    }

    private sealed class Route : IRecovered_Slot7Route
    {
        public Recovered_RelationOwner? Owner;
        public Recovered_Slot7Sender? Sender;
        public List<string> Reads { get; } = [];
        public Func<Recovered_RelationOwner?>? OwnerRead;
        public Func<Recovered_Slot7Sender?>? SenderRead;
        public Recovered_RelationOwner? ReadOwner1a0()
        { Reads.Add("owner"); return OwnerRead is null ? Owner : OwnerRead(); }
        public Recovered_Slot7Sender? ReadSender130b20()
        { Reads.Add("sender"); return SenderRead is null ? Sender : SenderRead(); }
    }

    private sealed class Fixture
    {
        public readonly Recovered_CheckerRelationState Checker = new();
        public readonly Recovered_RelationState Relation = new();
        public readonly Recovered_RecordStore Store;
        public readonly Route Route = new();
        public readonly Dictionary<ulong, string> HandleNames = new();
        public readonly Dictionary<string, ulong> NameHandles = new(StringComparer.Ordinal);
        public readonly JsonNode Input;
        public readonly int SendReturn;
        public JsonArray Packets = [];
        public readonly JsonArray SendSnapshots = [];
        public Action<int, byte[]>? OnSend;
        public Fixture(JsonNode scenario)
        {
            Input = scenario["state"]!.DeepClone(); SendReturn = scenario["send_return"]?.GetValue<int>() ?? 1;
            var records = new Dictionary<ulong, Recovered_RelationRecord>(); ulong handle = 1;
            foreach (var row in Input["records"]!.AsObject())
            {
                HandleNames[handle] = row.Key; NameHandles[row.Key] = handle;
                records[handle++] = new(Raw32(row.Value!["key_field"]!), Raw32(row.Value["default_relation"]!));
            }
            var names = Input["name_index"]!.AsArray().Select(row =>
                (Terminated(row!["name"]!.GetValue<string>()), unchecked((int)Raw32(row["index"]!))));
            ulong?[] pool = Input["pool"]!.AsArray().Select(row => row is null ? (ulong?)null : NameHandles[row.GetValue<string>()]).ToArray();
            Store = new(names, unchecked((int)Raw32(Input["pool_limit"]!)), pool, records);
            Relation.ClockSigned64 = Signed64(Input["clock"]!);
            foreach (JsonNode? row in Input["overrides"]!.AsArray())
                Relation.Overrides.Add(Raw32(row!["key"]!), new(Raw32(row["value"]!), Signed64(row["expiry"]!)));
            Checker.Slot = Input["slot"]!.GetValue<int>(); Checker.PendingCount = Input["pending"]!["count"]!.GetValue<int>();
            Checker.PendingPhysicalBytes = Convert.FromHexString(Input["pending"]!["physical_hex"]!.GetValue<string>());
            foreach (JsonNode? row in Input["entries"]!.AsArray())
            {
                byte[] left = Terminated(row!["left"]!.GetValue<string>()), right = Terminated(row["right"]!.GetValue<string>());
                var entry = new Recovered_RelationEntry(left, right, Raw32(row["cache"]!)); Checker.Entries.Add(entry);
                byte[] expectedLeft = new byte[64], expectedRight = new byte[64]; left.CopyTo(expectedLeft, 0); right.CopyTo(expectedRight, 0);
                Require(entry.LeftName.Span.SequenceEqual(expectedLeft) && entry.RightName.Span.SequenceEqual(expectedRight), "entry copies exact 64B left/right name storage");
            }
            if (Input["owner"] is not null) Route.Owner = new(unchecked((int)Raw32(Input["owner"]!["link"]!)));
            if (Input["sender_present"]!.GetValue<bool>()) Route.Sender = Send;
        }
        public int Send(int link, ReadOnlySpan<byte> packet)
        {
            byte[] retained = packet.ToArray();
            Packets.Add(new JsonObject { ["link"] = link, ["length"] = retained.Length, ["packet_hex"] = Hex(retained) });
            SendSnapshots.Add(new JsonObject { ["cache"] = JsonSerializer.SerializeToNode(Checker.Entries.Select(x => x.CachedRaw32).ToArray()),
                ["overrides"] = JsonSerializer.SerializeToNode(Relation.Overrides.Keys.ToArray()), ["slot"] = Checker.Slot,
                ["pending_count"] = Checker.PendingCount, ["pending_hex"] = Hex(Checker.PendingPhysicalBytes) });
            OnSend?.Invoke(link, retained); return SendReturn;
        }
        public JsonObject After(JsonArray epochs)
        {
            JsonArray entries = Input["entries"]!.DeepClone().AsArray();
            for (int i = 0; i < entries.Count; i++) entries[i]!["cache"] = Checker.Entries[i].CachedRaw32;
            JsonArray overrides = [];
            var originalKeys = Input["overrides"]!.AsArray().Select(x => Raw32(x!["key"]!)).ToHashSet();
            Require(Relation.Overrides.Keys.All(originalKeys.Contains), "slot7 may erase overrides but may never insert any key");
            // Preserve initial list order for the logical state view; production map itself
            // uses uint comparison, independent of this test serialization convention.
            foreach (JsonNode? original in Input["overrides"]!.AsArray())
            {
                uint key = Raw32(original!["key"]!);
                if (Relation.Overrides.TryGetValue(key, out var row))
                    overrides.Add(new JsonObject { ["key"] = key, ["value"] = row.Value08, ["expiry"] = unchecked((ulong)row.Expiry10) });
            }
            return new() { ["epochs"] = epochs, ["entries_after"] = entries, ["overrides_after"] = overrides,
                ["pending_after"] = new JsonObject { ["count"] = Checker.PendingCount, ["physical_hex"] = Hex(Checker.PendingPhysicalBytes) }, ["slot_after"] = Checker.Slot };
        }
        public string ImmutableDigest()
        {
            var state = new JsonObject
            {
                ["entries"] = JsonSerializer.SerializeToNode(Checker.Entries.Select(e => new[] { Hex(e.LeftName.Span), Hex(e.RightName.Span) }).ToArray()),
                ["names"] = JsonSerializer.SerializeToNode(Store.NameIndex), ["pool"] = JsonSerializer.SerializeToNode(Store.Pool),
                ["records"] = JsonSerializer.SerializeToNode(Store.Records.OrderBy(x => x.Key).Select(x => new[] { x.Key, x.Value.KeyField0c, x.Value.DefaultRelation78 }).ToArray()),
                ["limit"] = Store.PoolLimitSigned32, ["clock"] = Relation.ClockSigned64
            };
            return Hex(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(state.ToJsonString())));
        }
    }

    private static void RunFrozen(JsonArray scenarios, JsonNode expected, JsonArray actualCases)
    {
        var reference = expected["cases"]!.AsArray().ToDictionary(x => x!["id"]!.GetValue<string>(), x => x!["expected"]!);
        int epochCount = 0;
        foreach (JsonNode? scenario in scenarios)
        {
            string id = scenario!["id"]!.GetValue<string>(); var fixture = new Fixture(scenario); string before = fixture.ImmutableDigest(); JsonArray epochs = [];
            int count = scenario["epochs"]?.GetValue<int>() ?? 1;
            for (int epoch = 0; epoch < count; epoch++)
            {
                var observer = new Observer(fixture.HandleNames); fixture.Packets = [];
                int routeStart = fixture.Route.Reads.Count;
                Recovered_Slot7RelationCaller.CheckSlot7(fixture.Checker, fixture.Store, fixture.Relation, fixture.Route, observer);
                epochs.Add(new JsonObject { ["trace"] = observer.Events, ["packets"] = fixture.Packets });
                var nativeRouteReads = fixture.Route.Reads.Skip(routeStart).ToArray();
                var reportedRouteReads = observer.Events.Where(e => e![0]!.GetValue<string>() is "read_owner_gate" or "read_owner_send" or "read_sender_gate" or "read_sender_send")
                    .Select(e => e![0]!.GetValue<string>().Contains("owner", StringComparison.Ordinal) ? "owner" : "sender").ToArray();
                Require(nativeRouteReads.SequenceEqual(reportedRouteReads), id + ": actual route invocations match trace");
                epochCount++;
            }
            JsonObject actual = fixture.After(epochs); Same(reference[id], actual, id);
            Require(before == fixture.ImmutableDigest(), id + ": entry bytes, name-index, pool, fields, limit and clock unchanged");
            actualCases.Add(new JsonObject { ["id"] = id, ["actual"] = actual, ["sender_snapshots"] = fixture.SendSnapshots,
                ["route_reads"] = JsonSerializer.SerializeToNode(fixture.Route.Reads),
                ["all_actual_overrides"] = JsonSerializer.SerializeToNode(fixture.Relation.Overrides.Select(x => new { key = x.Key, value = x.Value.Value08, expiry = unchecked((ulong)x.Value.Expiry10) }).ToArray()),
                ["actual_name_storage"] = JsonSerializer.SerializeToNode(fixture.Checker.Entries.Select(e => new[] { Hex(e.LeftName.Span), Hex(e.RightName.Span) }).ToArray()),
                ["immutable_before_after_sha256"] = before });
        }
        Require(scenarios.Count == 219 && epochCount == 401, "frozen corpus counts 219/401");
    }

    private static JsonArray RunExtra(JsonNode baseCase)
    {
        JsonArray evidence = [];
        void Passed(string name, object detail) => evidence.Add(new JsonObject { ["name"] = name, ["result"] = "PASS", ["detail"] = JsonSerializer.SerializeToNode(detail) });
        var fixture = new Fixture(baseCase); var observer = new Observer(fixture.HandleNames);
        Require(Recovered_Slot7RelationCaller.EvaluateRelation(fixture.Store, fixture.Relation, null, 1, observer) == 0, "standalone null left");
        Require(Recovered_Slot7RelationCaller.EvaluateRelation(fixture.Store, fixture.Relation, 1, null, observer) == 0, "standalone null right");
        Require(Recovered_Slot7RelationCaller.EvaluateRelation(fixture.Store, fixture.Relation, null, null, observer) == 0, "standalone both null");
        Passed("standalone nullable evaluator", observer.Events);
        byte[] encoded = Recovered_Slot7RelationCaller.Encode88(0x12345678, 0x90abcdef, 0xffffffff);
        Require(Hex(encoded) == "8878563412efcdab90ffffffff", "encoder13 exact endian/full32");
        Passed("standalone encoder", Hex(encoded));

        // NEW diagnostic stress, deliberately outside stable normal domain: demonstrate
        // concrete read-after-write behavior rather than claim arbitrary callback mutation
        // is safe source operation. No observer participates in normal relation decisions.
        fixture = new Fixture(baseCase); observer = new Observer(fixture.HandleNames);
        observer.OnEvent = (operation, _) => { if (operation == "hash_right") fixture.Checker.Entries[0].CachedRaw32 = 0x76543210; };
        Recovered_Slot7RelationCaller.CheckSlot7(fixture.Checker, fixture.Store, fixture.Relation, fixture.Route, observer);
        Require(fixture.Packets[0]!["packet_hex"]!.GetValue<string>().EndsWith("10325476", StringComparison.Ordinal), "packet cache reread after hashes");
        Passed("NEW diagnostic cache reread", fixture.Packets);

        fixture = new Fixture(baseCase); observer = new Observer(fixture.HandleNames); uint pair = Recovered_Slot7RelationCaller.PairKey(1, 2);
        fixture.Relation.Overrides[pair] = new(99, 101);
        observer.OnEvent = (operation, _) => { if (operation == "read_expiry") fixture.Relation.Overrides[pair].Expiry10 = 100; };
        Require(Recovered_Slot7RelationCaller.EvaluateRelation(fixture.Store, fixture.Relation, 1, 2, observer) == 2, "nonzero expiry is reread before clock");
        Require(fixture.Relation.Overrides.Count == 0, "reread expiry caused real erasure");
        Passed("NEW diagnostic expiry reread", observer.Events);

        fixture = new Fixture(baseCase); observer = new Observer(fixture.HandleNames); fixture.Relation.Overrides[pair] = new(99, 100);
        bool absentAtErase = false;
        observer.OnEvent = (operation, _) =>
        {
            if (operation == "erase_override") { absentAtErase = !fixture.Relation.Overrides.ContainsKey(pair); fixture.Store.Records[1].DefaultRelation78 = 17; }
        };
        Require(Recovered_Slot7RelationCaller.EvaluateRelation(fixture.Store, fixture.Relation, 1, 2, observer) == 17 && absentAtErase, "erase physically precedes fallback read");
        Passed("NEW diagnostic erase-before-fallback", observer.Events);

        fixture = new Fixture(baseCase); observer = new Observer(fixture.HandleNames); int ownerReads = 0, senderReads = 0; int actualLink = -999;
        fixture.Route.OwnerRead = () => ++ownerReads == 1 ? new(9) : new(23);
        fixture.Route.SenderRead = () => ++senderReads == 1 ? fixture.Send : (link, bytes) => { actualLink = link; return fixture.Send(link, bytes); };
        Recovered_Slot7RelationCaller.CheckSlot7(fixture.Checker, fixture.Store, fixture.Relation, fixture.Route, observer);
        Require(ownerReads == 2 && senderReads == 2 && actualLink == 23, "actual owner/sender ports reread at send");
        Passed("NEW route reread stress", new { ownerReads, senderReads, actualLink });

        fixture = new Fixture(baseCase); observer = new Observer(fixture.HandleNames); bool committedAtSender = false;
        fixture.OnSend = (_, _) => { committedAtSender = fixture.Checker.Entries[0].CachedRaw32 == 2; throw new ApplicationException("NEW injected sender fault"); };
        bool thrown = false;
        try { Recovered_Slot7RelationCaller.CheckSlot7(fixture.Checker, fixture.Store, fixture.Relation, fixture.Route, observer); }
        catch (ApplicationException) { thrown = true; }
        Require(thrown && committedAtSender && fixture.Checker.Entries[0].CachedRaw32 == 2, "exception propagated without invented rollback");
        Require(!observer.Events.Any(e => e![0]!.GetValue<string>() == "advance_entry"), "abnormal send does not invent normal iterator completion");
        Passed("NEW abnormal-exit policy characterization only", observer.Events);

        // No trace sink: check real sends at each sequential state boundary. All ordinary
        // 0/1/-1/33 return codes must preserve commits and allow all seven entries.
        foreach (int returnCode in new[] { 0, 1, -1, 33 })
        {
            JsonNode scenario = baseCase.DeepClone(); scenario["send_return"] = returnCode; fixture = new Fixture(scenario);
            for (int i = 1; i < 7; i++) fixture.Checker.Entries.Add(new(Terminated("41"), Terminated("42"), 0));
            int sends = 0;
            fixture.OnSend = (_, packet) =>
            {
                for (int i = 0; i < 7; i++) Require(fixture.Checker.Entries[i].CachedRaw32 == (i <= sends ? 2u : 0u), "no prebatching: sender sees current entry commit only");
                Require(packet.Length == 13 && packet[0] == 0x88, "seven sends remain exact13"); sends++;
            };
            Recovered_Slot7RelationCaller.CheckSlot7(fixture.Checker, fixture.Store, fixture.Relation, fixture.Route);
            Require(sends == 7, "all normal return codes continue seven sends");
            Recovered_Slot7RelationCaller.CheckSlot7(fixture.Checker, fixture.Store, fixture.Relation, fixture.Route);
            Require(sends == 7, "equal caches do not retry after any return code");
            Passed("normal sender return " + returnCode, new { sends, cached = fixture.Checker.Entries.Select(x => x.CachedRaw32).ToArray() });
        }
        fixture = new Fixture(baseCase); int finishProbeSends = 0;
        fixture.OnSend = (_, _) =>
        {
            if (++finishProbeSends == 1) fixture.Checker.Entries.Add(new(Terminated("42"), Terminated("41"), 0));
        };
        Recovered_Slot7RelationCaller.CheckSlot7(fixture.Checker, fixture.Store, fixture.Relation, fixture.Route);
        Require(finishProbeSends == 2 && fixture.Checker.Entries[1].CachedRaw32 == 3, "finish is actually reread after first send");
        Passed("NEW vector-finish reread stress outside stable domain", fixture.Packets);
        return evidence;
    }

    private static JsonArray RunGuards(JsonNode baseCase)
    {
        JsonArray result = [];
        void Reject(string name, Action action)
        { bool rejected = false; try { action(); } catch (ArgumentException) { rejected = true; } catch (InvalidOperationException) { rejected = true; }
          Require(rejected, "NEW protection: " + name); result.Add(name); }
        Reject("hash missing NUL", () => Recovered_Slot7RelationCaller.HashNameBytes(new byte[] { 65 }));
        Reject("entry missing NUL", () => new Recovered_RelationEntry(new byte[] { 65 }, new byte[] { 0 }, 0));
        Reject("entry longer than storage", () => new Recovered_RelationEntry(new byte[65], new byte[] { 0 }, 0));
        Reject("name-index duplicate NUL prefix", () => new Recovered_RecordStore(new[] { (new byte[] { 65, 0 }, 0), (new byte[] { 65, 0, 88 }, 1) }, 0, Array.Empty<ulong?>(), new Dictionary<ulong, Recovered_RelationRecord>()));
        var absentPool = new Recovered_RecordStore(new[] { (new byte[] { 65, 0 }, 1) }, 2, Array.Empty<ulong?>(), new Dictionary<ulong, Recovered_RelationRecord>());
        Reject("logical pool has no physical storage", () => Recovered_Slot7RelationCaller.ResolveRecordByName(absentPool, new byte[] { 65, 0 }));
        var f = new Fixture(baseCase);
        Reject("null checker", () => Recovered_Slot7RelationCaller.CheckSlot7(null!, f.Store, f.Relation, f.Route));
        Reject("null store", () => Recovered_Slot7RelationCaller.ResolveRecordByName(null!, new byte[] { 0 }));
        return result;
    }

    public static void Main()
    {
        string source = Environment.GetEnvironmentVariable("SLOT7_SOURCE_DIRECTORY") ?? throw new InvalidOperationException("SLOT7_SOURCE_DIRECTORY required");
        string output = Environment.GetEnvironmentVariable("SLOT7_ACTUAL_RESULTS") ?? throw new InvalidOperationException("SLOT7_ACTUAL_RESULTS required");
        Require(HashFile(Path.Combine(source, "MANIFEST.json")) == "8558b92edbcfa19c5b41acff81f1bbb57fea8a33d4b3d930c14d161f15c0881b", "frozen readiness manifest identity");
        var manifest = JsonNode.Parse(File.ReadAllText(Path.Combine(source, "MANIFEST.json")))!;
        foreach (JsonNode? row in manifest["files"]!.AsArray())
        {
            string path = Path.Combine(source, row!["path"]!.GetValue<string>());
            Require(new FileInfo(path).Length == row["bytes"]!.GetValue<long>() && HashFile(path) == row["sha256"]!.GetValue<string>(), "frozen source/oracle identity " + path);
        }
        JsonArray scenarios = JsonNode.Parse(File.ReadAllText(Path.Combine(source, "oracle/scenarios.json")))!.AsArray();
        JsonNode expected = ReadGzip(Path.Combine(source, "oracle/expected.json.gz")); JsonArray actualCases = [];
        RunFrozen(scenarios, expected, actualCases);
        JsonArray hashes = [], pairs = [];
        foreach (JsonNode? row in expected["hash_vectors"]!.AsArray())
        {
            uint actual = Recovered_Slot7RelationCaller.HashNameBytes(Terminated(row!["name_hex"]!.GetValue<string>()));
            Require(actual == Raw32(row["hash32"]!), "signed8 hash " + row["name_hex"]);
            hashes.Add(new JsonObject { ["name_hex"] = row["name_hex"]!.DeepClone(), ["hash32"] = actual });
        }
        foreach (JsonNode? row in expected["pair_key_vectors"]!.AsArray())
        {
            uint actual = Recovered_Slot7RelationCaller.PairKey(Raw32(row!["a"]!), Raw32(row["b"]!));
            Require(actual == Raw32(row["key"]!), "signed32 pair key " + row);
            pairs.Add(new JsonObject { ["a"] = row["a"]!.DeepClone(), ["b"] = row["b"]!.DeepClone(), ["key"] = actual });
        }
        Require(hashes.Count == 1280 && pairs.Count == 121, "frozen arithmetic counts");
        JsonArray extra = RunExtra(scenarios[0]!); JsonArray guards = RunGuards(scenarios[0]!);
        JsonObject result = new() { ["status"] = "PASS", ["scope"] = "Independent static-derived oracle comparison, not original GS execution or network validation", ["cases"] = actualCases,
            ["hash_vectors"] = hashes, ["pair_key_vectors"] = pairs, ["extra_checks"] = extra, ["new_guards"] = guards, ["assertions"] = checks,
            ["case_count"] = 219, ["epoch_count"] = 401, ["hash_count"] = 1280, ["pair_count"] = 121 };
        Directory.CreateDirectory(Path.GetDirectoryName(output)!); File.WriteAllText(output, result.ToJsonString(new JsonSerializerOptions(JsonSerializerOptions.Default) { WriteIndented = false }) + "\n");
        Console.WriteLine($"PASS slot7: 219 scenarios / 401 calls; 1280 hashes / 121 pair keys; {extra.Count} extra probes; {guards.Count} NEW guards; {checks} assertions.");
    }
}
