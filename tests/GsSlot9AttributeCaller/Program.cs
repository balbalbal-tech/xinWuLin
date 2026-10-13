using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Slot9AttributeCaller;
using Jianxia2.Server.GS.CheckerDrain;

internal static class Program
{
    private const int Size = 448;
    private static long assertions;
    private static int cases;
    private static int oracleCases;
    private static readonly Dictionary<string, JsonElement> Fixtures = new(StringComparer.Ordinal);
    private const string FixtureSha256 = "01d819cbda709f46f4a27319f1903d2cf06d76c38355c2fa31aa3254ecb3af9d";

    private static void Main()
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TRACE_SCENARIOS.json"));
        Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == FixtureSha256,
            "Independent trace fixture identity (fail closed, never generate expectations from production)");
        using JsonDocument doc = JsonDocument.Parse(bytes);
        Check(doc.RootElement.GetProperty("schema").GetString() == "slot9-static-trace-proposals-v1", "fixture schema");
        foreach (JsonElement fixture in doc.RootElement.GetProperty("cases").EnumerateArray())
        {
            string name = fixture.GetProperty("name").GetString()!;
            Check(Fixtures.TryAdd(name, fixture), "unique fixture name " + name);
            RunFixture(fixture);
            oracleCases++;
        }
        Check(oracleCases == 12, "exact independent path count");
        TestWidthAndCapacityMatrix();
        TestOwnerBoundary();
        TestManagedGuardsAndExceptions();
        TestRealDrainTwoVisits();
        TestStarvationAcrossRealDrains();
        Console.WriteLine(JsonSerializer.Serialize(new { result = "PASS", cases, assertions, oracleCases,
            scope = "Isolated managed slot9 caller, unchanged Indexed helper and test-only CheckerDrain composition; original GS never executed or emulated; no Host, model, packet or socket integration." }));
    }

    private static void RunFixture(JsonElement fixture)
    {
        byte[] backing = Initial(fixture);
        var port = new OraclePort(fixture, backing);
        bool present = fixture.GetProperty("initial").GetProperty("npc_present").GetBoolean();
        Run(backing, present ? port : null);
        port.Finish();
        Bytes(ExpectedFinal(fixture, Initial(fixture)), backing, "fixture final " + port.Name);
        cases++;
    }

    // Trace replay uses hand-selected external reads only. It never branches on
    // production output to decide expected path or values. Logical append events
    // are checked at the next boundary/final return through whole-view equality.
    private sealed class OraclePort : IExternalSlot9NpcReadPort
    {
        private readonly JsonElement[] trace;
        private readonly byte[] actual;
        private readonly byte[] expected;
        private int cursor;
        public string Name { get; }
        public OraclePort(JsonElement fixture, byte[] backing)
        {
            Name = fixture.GetProperty("name").GetString()!;
            trace = fixture.GetProperty("trace").EnumerateArray().ToArray();
            actual = backing;
            expected = backing.ToArray();
        }
        public uint ReadPlayerMask4b9eee() => Raw(Event("player_mask").GetProperty("return_raw32"));
        public object? ResolveOwner5ffb94() { _ = Event("owner_resolver"); return null; }
        public uint ReadAttribute4d483a(int signedAttributeIndex)
        {
            JsonElement e = Event("getter");
            Check(signedAttributeIndex == (int)Raw(e.GetProperty("index")), Name + " exact ordered getter index");
            return Raw(e.GetProperty("return_raw32"));
        }
        private JsonElement Event(string kind)
        {
            AdvanceLogicalAppends();
            Bytes(expected, actual, Name + " full state before " + kind);
            Check(cursor < trace.Length, Name + " unexpected extra boundary " + kind);
            JsonElement e = trace[cursor++];
            Check(e.GetProperty("event").GetString() == kind, Name + " exact external event " + kind);
            return e;
        }
        private void AdvanceLogicalAppends()
        {
            while (cursor < trace.Length && trace[cursor].GetProperty("event").GetString() == "append5330c8")
            {
                JsonElement e = trace[cursor++];
                if (e.GetProperty("return").GetInt32() == 0) continue;
                int selector = (int)Raw(e.GetProperty("selector"));
                ushort low = unchecked((ushort)Raw(e.GetProperty("value_raw32")));
                int count = expected[16 + 0x1bc];
                Write16(expected, 0x168 + 2 * (selector - 0x72), low);
                Write16(expected, 0x1a8 + 4 * count, (ushort)selector);
                Write16(expected, 0x1aa + 4 * count, low);
                expected[16 + 0x1bc] = (byte)(count + 1);
            }
        }
        public void Finish()
        {
            AdvanceLogicalAppends();
            Check(cursor == trace.Length - 1 && trace[cursor].GetProperty("event").GetString() == "return", Name + " all required boundaries consumed");
            Bytes(expected, actual, Name + " full state at normal return");
        }
    }

    private static void TestWidthAndCapacityMatrix()
    {
        uint[] rawValues = [0, 1, 0x7fff, 0x8000, 0xffff, 0x10000, 0x12348000, 0xffff8000, 0xffffffff, 0x80000000, 0x7fffffff];
        ushort[] cacheValues = [0, 1, 0x7fff, 0x8000, 0xffff];
        for (int index = 0; index < 10; index++)
        for (int count = 0; count <= 5; count++)
        foreach (ushort word in cacheValues)
        foreach (uint raw in rawValues)
        {
            byte[] actual = NewView(count);
            Write16(actual, 0x168 + 2 * index, word);
            byte[] expected = actual.ToArray();
            bool changed = unchecked((uint)(int)(short)word) != raw;
            int[] reads = new int[10];
            var port = new Port { Getter = id => { reads[id - 0x191]++; return id == 0x191 + index ? raw : 0; } };
            Run(actual, port);
            if (changed && count < 5)
            {
                Write16(expected, 0x168 + 2 * index, unchecked((ushort)raw));
                Write16(expected, 0x1a8 + 4 * count, (ushort)(0x72 + index));
                Write16(expected, 0x1aa + 4 * count, unchecked((ushort)raw));
                expected[16 + 0x1bc] = (byte)(count + 1);
            }
            for (int i = 0; i < 10; i++)
            {
                int wanted = i == index && changed ? 2 : 1;
                if (count == 5 && changed && i > index) wanted = 0;
                Check(reads[i] == wanted, "width/capacity exact read count");
            }
            Check(port.PlayerCalls == 1 && port.OwnerCalls == 0, "width/capacity entry boundaries");
            Bytes(expected, actual, "width/capacity full state and canaries");
            cases++;
        }
    }

    private static void TestOwnerBoundary()
    {
        // A test-only port models the WHOLE owner boundary. Its second player
        // probe changes to false: no pool call, null return, loop still runs.
        // This does not recover an NPC pool or inline it into production.
        var sequence = new List<string>();
        int flagReads = 0;
        Func<uint> nextMask = () => { sequence.Add("flag"); return flagReads++ == 0 ? 0x200u : 0u; };
        var port = new Port {
            Player = nextMask,
            Owner = () => { sequence.Add("owner"); if (nextMask() == 0) return null; sequence.Add("pool"); return new object(); },
            Getter = id => { sequence.Add(id.ToString("x", CultureInfo.InvariantCulture)); return 0; }
        };
        byte[] state = NewView(); byte[] before = state.ToArray(); Run(state, port);
        Check(string.Join(",", sequence) == "flag,owner,flag,191,192,193,194,195,196,197,198,199,19a", "owner boundary internal flag not reused");
        Check(port.PlayerCalls == 1 && port.OwnerCalls == 1, "entry player once + resolver once");
        Bytes(before, state, "owner null no state writes"); cases++;
        foreach (object? owner in new object?[] { null, new object() })
        {
            state = NewView(); before = state.ToArray();
            port = new Port { Player = () => 0x200, Owner = () => owner };
            Run(state, port);
            Check(port.GetterCalls == 10 && port.OwnerCalls == 1, "owner opaque/null ignored");
            Bytes(before, state, "owner result no state influence"); cases++;
        }
    }

    private static void TestManagedGuardsAndExceptions()
    {
        foreach (int length in new[] { 0, 447, 449 })
        {
            byte[] state = new byte[length]; byte[] before = state.ToArray();
            Recovered_Slot9AttributeCaller.Recovered_Check5317d4DefaultGlobals(state, null);
            Bytes(before, state, "null NPC before NEW length guard");
            var port = new Port();
            Throws<ArgumentException>(() => Recovered_Slot9AttributeCaller.Recovered_Check5317d4DefaultGlobals(state, port), "invalid length");
            Check(port.PlayerCalls == 0, "invalid length before external port");
            Bytes(before, state, "length guard unchanged"); cases++;
        }
        foreach (byte count in new byte[] { 6, 127, 128, 255 })
        {
            byte[] state = NewView(); state[16 + 0x1bc] = count; byte[] before = state.ToArray();
            Run(state, null); Bytes(before, state, "null NPC before NEW count guard");
            var port = new Port(); Throws<InvalidOperationException>(() => Run(state, port), "invalid count");
            Check(port.PlayerCalls == 0, "invalid count before external port");
            Bytes(before, state, "count guard unchanged"); cases++;
        }
        for (int scenario = 0; scenario < 5; scenario++)
        {
            byte[] state = NewView(); byte[] expected = state.ToArray();
            var marker = new BoundaryFailure(); int reads = 0;
            var port = new Port();
            switch (scenario)
            {
                case 0: port.Player = () => throw marker; break;
                case 1: port.Player = () => 0x200; port.Owner = () => throw marker; break;
                case 2: port.Getter = id => throw marker; break;
                case 3: port.Getter = id => ++reads == 1 ? 1u : throw marker; break;
                case 4:
                    port.Getter = id => ++reads <= 2 ? 2u : throw marker;
                    Write16(expected, 0x168, 2); Write16(expected, 0x1a8, 0x72); Write16(expected, 0x1aa, 2);
                    expected[16 + 0x1bc] = 1; break;
            }
            Exception? observed = null; try { Run(state, port); } catch (Exception ex) { observed = ex; }
            Check(ReferenceEquals(marker, observed), "exact exception propagated without wrapping/retry");
            int expectedReads = scenario switch { 0 or 1 => 0, 2 => 1, 3 => 2, _ => 3 };
            Check(port.GetterCalls == expectedReads, "no reads after exception");
            Check(port.PlayerCalls == 1 && port.OwnerCalls == (scenario == 1 ? 1 : 0), "exception boundary ordering");
            Bytes(expected, state, "exception state: no finally clear or prefix rollback"); cases++;
        }
    }

    private static void TestRealDrainTwoVisits()
    {
        JsonElement first = Fixtures["ten_changes_first_visit_stops_at_sixth"];
        JsonElement second = Fixtures["next_visit_restarts_zero_after_external_normal_drain"];
        byte[] actual = Initial(first);
        BinaryPrimitives.WriteInt32LittleEndian(actual.AsSpan(16 + 0xa0), 9);
        var firstPort = new OraclePort(first, actual);
        byte[] expectedAfterCaller = ExpectedFinal(first, actual);
        var dispatches = new List<byte[]>(); var slots = new List<int>();
        Drain(actual, firstPort, dispatches, slots);
        byte[] expectedAfterDrain = expectedAfterCaller.ToArray();
        BinaryPrimitives.WriteInt32LittleEndian(expectedAfterDrain.AsSpan(16 + 0xa0), 0);
        expectedAfterDrain[16 + 0x1bc] = 0;
        Bytes(expectedAfterDrain, actual, "first real drain: logical count clear, stale physical pairs intact");
        Check(dispatches.Count == 1 && slots.SequenceEqual(new[] { 9 }), "first slot9 through real scheduler");
        Bytes(expectedAfterCaller.AsSpan(16 + 0x1a8, 20).ToArray(), dispatches[0], "first exact sent pair prefix");
        // Real slots0..8 execute no-op TEST stubs; they are not recovered callers.
        for (int i = 0; i < 9; i++) DrainNoOp(actual, firstPort, dispatches, slots);
        Check(BinaryPrimitives.ReadInt32LittleEndian(actual.AsSpan(16 + 0xa0)) == 9, "real scheduler cycles back to slot9");
        byte[] beforeSecond = actual.ToArray();
        var secondPort = new OraclePort(second, actual);
        byte[] expectedSecond = ExpectedFinal(second, actual);
        Drain(actual, secondPort, dispatches, slots);
        BinaryPrimitives.WriteInt32LittleEndian(expectedSecond.AsSpan(16 + 0xa0), 0);
        expectedSecond[16 + 0x1bc] = 0;
        Bytes(expectedSecond, actual, "second real drain: actual previous full state reused");
        Check(dispatches.Count == 2, "exactly two actual pending dispatches");
        Bytes(expectedSecond.AsSpan(16 + 0x1a8, 20).ToArray(), dispatches[1], "second exact pair prefix");
        for (int i = 0; i < 5; i++)
            Check(BinaryPrimitives.ReadUInt16LittleEndian(actual.AsSpan(16 + 0x168 + 2 * i)) ==
                  BinaryPrimitives.ReadUInt16LittleEndian(beforeSecond.AsSpan(16 + 0x168 + 2 * i)), "prefix cache remains across next visit");
        cases++;
    }

    private static void TestStarvationAcrossRealDrains()
    {
        JsonElement fixture = Fixtures["persistent_unsigned_high_values_can_starve_tail"];
        byte[] actual = Initial(fixture); var dispatches = new List<byte[]>(); var slots = new List<int>();
        BinaryPrimitives.WriteInt32LittleEndian(actual.AsSpan(16 + 0xa0), 9);
        for (int visit = 0; visit < 5; visit++)
        {
            var port = new OraclePort(fixture, actual);
            byte[] expected = ExpectedFinal(fixture, actual);
            Drain(actual, port, dispatches, slots);
            BinaryPrimitives.WriteInt32LittleEndian(expected.AsSpan(16 + 0xa0), 0); expected[16 + 0x1bc] = 0;
            Bytes(expected, actual, "starvation visit full state");
            for (int i = 5; i < 10; i++) Check(BinaryPrimitives.ReadUInt16LittleEndian(actual.AsSpan(16 + 0x168 + 2 * i)) == 0, "tail remains uncommitted");
            if (visit < 4) for (int i = 0; i < 9; i++) DrainNoOp(actual, port, dispatches, slots);
        }
        Check(dispatches.Count == 5 && dispatches.All(b => b.SequenceEqual(dispatches[0])), "same high-value prefix repeats, no fairness correction");
        cases++;
    }

    private static void Drain(byte[] backing, OraclePort npc, List<byte[]> sent, List<int> slots)
    {
        var scheduler = new Recovered_CheckerDrain<OraclePort>(
            checker => 0,
            checker => npc,
            (slot, port, checker) => { slots.Add(slot); Check(slot == 9, "composition caller only slot9"); Recovered_Slot9AttributeCaller.Recovered_Check5317d4DefaultGlobals(checker, port); port.Finish(); },
            (port, count, route, pairs) => { Check(ReferenceEquals(port, npc) && count == 5 && route == CheckerDrainRoute.Self, "real drain self route after slot9"); sent.Add(pairs.ToArray()); },
            count => throw new InvalidOperationException("unexpected excess count"));
        Check(scheduler.Recovered_RunOnce(backing.AsSpan(16, Size)) == CheckerTickOutcome.Completed, "real drain normal complete");
    }

    private static void DrainNoOp(byte[] backing, OraclePort npc, List<byte[]> sent, List<int> slots)
    {
        var scheduler = new Recovered_CheckerDrain<OraclePort>(
            checker => 0, checker => npc,
            (slot, port, checker) => { Check(slot is >= 0 and <= 8, "no-op TEST stub only non-slot9"); slots.Add(slot); },
            (port, count, route, pairs) => { sent.Add(pairs.ToArray()); throw new InvalidOperationException("zero pending should not dispatch"); },
            count => throw new InvalidOperationException("unexpected excess count"));
        byte[] expected = backing.ToArray();
        int slotBefore = BinaryPrimitives.ReadInt32LittleEndian(expected.AsSpan(16 + 0xa0));
        BinaryPrimitives.WriteInt32LittleEndian(expected.AsSpan(16 + 0xa0), slotBefore + 1);
        Check(scheduler.Recovered_RunOnce(backing.AsSpan(16, Size)) == CheckerTickOutcome.Completed, "real drain no-op complete");
        Bytes(expected, backing, "no-op drain keeps stale pairs and cache");
    }

    private sealed class Port : IExternalSlot9NpcReadPort
    {
        public Func<uint> Player = () => 0;
        public Func<object?> Owner = () => null;
        public Func<int, uint> Getter = id => 0;
        public int PlayerCalls, OwnerCalls, GetterCalls;
        public uint ReadPlayerMask4b9eee() { PlayerCalls++; return Player(); }
        public object? ResolveOwner5ffb94() { OwnerCalls++; return Owner(); }
        public uint ReadAttribute4d483a(int id) { GetterCalls++; return Getter(id); }
    }
    private sealed class BoundaryFailure : Exception { }
    private static void Run(byte[] backing, IExternalSlot9NpcReadPort? port)
        => Recovered_Slot9AttributeCaller.Recovered_Check5317d4DefaultGlobals(backing.AsSpan(16, Size), port);
    private static byte[] NewView(int count = 0)
    {
        byte[] bytes = Enumerable.Repeat((byte)0xcd, Size + 32).ToArray();
        bytes.AsSpan(16, Size).Fill(0xa5);
        for (int i = 0; i < 10; i++) Write16(bytes, 0x168 + 2 * i, 0);
        bytes[16 + 0x1bc] = (byte)count;
        return bytes;
    }
    private static byte[] Initial(JsonElement fixture)
    {
        JsonElement initial = fixture.GetProperty("initial");
        Check(initial.GetProperty("checker_fill").GetString() == "a5", "initial full-view sentinel");
        byte[] bytes = NewView(initial.GetProperty("pending_count").GetInt32());
        JsonElement[] words = initial.GetProperty("slot9_cache_words").EnumerateArray().ToArray();
        Check(words.Length == 10, "initial ten cache words");
        for (int i = 0; i < 10; i++) Write16(bytes, 0x168 + 2 * i, (ushort)Raw(words[i]));
        return bytes;
    }
    private static byte[] ExpectedFinal(JsonElement fixture, byte[] initial)
    {
        byte[] result = initial.ToArray(); JsonElement e = fixture.GetProperty("expected");
        foreach (JsonProperty update in e.GetProperty("cache_word_updates").EnumerateObject())
            Write16(result, int.Parse(update.Name, NumberStyles.HexNumber, CultureInfo.InvariantCulture), (ushort)Raw(update.Value));
        foreach (JsonElement pair in e.GetProperty("new_pairs").EnumerateArray())
        {
            int slot = pair.GetProperty("slot").GetInt32();
            Write16(result, 0x1a8 + 4 * slot, (ushort)Raw(pair.GetProperty("type")));
            Write16(result, 0x1aa + 4 * slot, (ushort)Raw(pair.GetProperty("value")));
        }
        result[16 + 0x1bc] = (byte)e.GetProperty("pending_count").GetInt32(); return result;
    }
    private static uint Raw(JsonElement e) => uint.Parse(e.GetString()!, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static void Write16(byte[] backing, int offset, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(backing.AsSpan(16 + offset), value);
    private static void Bytes(byte[] expected, byte[] actual, string message)
    {
        Check(expected.Length == actual.Length, message + " lengths");
        for (int i = 0; i < expected.Length; i++) Check(expected[i] == actual[i], message + " at byte " + i);
    }
    private static void Throws<T>(Action action, string message) where T : Exception
    {
        Exception? observed = null; try { action(); } catch (Exception ex) { observed = ex; }
        Check(observed is T, "NEW guard exception " + message);
    }
    private static void Check(bool condition, string message)
    {
        assertions++; if (!condition) throw new InvalidOperationException(message);
    }
}
