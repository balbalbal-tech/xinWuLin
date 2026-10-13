using System.Buffers.Binary;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.AttributePackets;
using Jianxia2.Server.GS.Slot1AttributeCaller;
using Caller = Jianxia2.Server.GS.Slot1AttributeCaller.Recovered_Slot1AttributeCaller;

internal static partial class Program
{
    private static int assertions, cases;
    private static readonly List<object> results = new();
    private static int Main()
    {
        try
        {
            RunFrozenOracle();
            RunArithmeticGoldens();
            RunReadOrderInjections();
            RunNewBoundaries();
            RunRepeatedStarvation();
            Check(typeof(Caller).GetMethod(nameof(Caller.Recovered_Run))!.ReturnType == typeof(void), "slot1 API must be void");
            Console.WriteLine($"PASS slot1: {cases} cases, {assertions} assertions");
            string? output = Environment.GetEnvironmentVariable("SLOT1_ACTUAL_RESULTS");
            if (output is not null) File.WriteAllText(output, JsonSerializer.Serialize(new { status = "PASS", cases, assertions, results }, new JsonSerializerOptions { WriteIndented = true }));
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
    private static JsonDocument RequiredJson(string name)
    {
        string path = Path.Combine(AppContext.BaseDirectory, name);
        if (!File.Exists(path)) throw new InvalidDataException("Required frozen fixture missing: " + name);
        return JsonDocument.Parse(File.ReadAllBytes(path));
    }
    private static uint U32(string value) => uint.Parse(value.StartsWith("0x", StringComparison.Ordinal) ? value[2..] : value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static ulong U64(string value) => ulong.Parse(value.StartsWith("0x", StringComparison.Ordinal) ? value[2..] : value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static string Hex(byte[] bytes) => Convert.ToHexString(bytes).ToLowerInvariant();
    private static string Hash(byte[] bytes) => Hex(SHA256.HashData(bytes));
    private static void Check(bool condition, string message) { assertions++; if (!condition) throw new InvalidDataException(message); }
    private static void Same(byte[] a, byte[] b, string label) => Check(a.AsSpan().SequenceEqual(b), label + " bytes differ");
    private static void Case(string name, Action body) { body(); cases++; results.Add(new { name, status = "PASS" }); }
    private static void Run(State s, Ports p) => Caller.Recovered_Run(s.Cache, s.Pairs, ref s.Count, p, p);

    private static void RunArithmeticGoldens()
    {
        using JsonDocument doc = RequiredJson("ARITHMETIC_GOLDENS.json");
        var root = doc.RootElement;
        Check(root.GetProperty("quantization").GetArrayLength() == 21, "quantization fixture cardinality");
        Check(root.GetProperty("combined_type1b").GetArrayLength() == 10, "combo fixture cardinality");
        Check(root.GetProperty("word_cache_types40_41").GetArrayLength() == 7, "word fixture cardinality");
        foreach (var g in root.GetProperty("quantization").EnumerateArray())
        {
            uint raw = U32(g.GetProperty("input_raw32_hex").GetString()!);
            int expected = g.GetProperty("source_fixed_point_result").GetInt32();
            Case("quantize-" + raw.ToString("x8"), () => Check(Caller.Recovered_Quantize12000(raw) == expected, "quantization golden"));
        }
        Case("quantize-200000-source-multiply-samples", () =>
        {
            uint x = 0x13579bdf;
            for (int i = 0; i < 200000; i++)
            {
                x = unchecked(x * 1664525u + 1013904223u);
                int n = unchecked((int)(x + 11999u));
                int magic = (int)(((long)n * 0x057619f1L) >> 40) - (n >> 31);
                Check(Caller.Recovered_Quantize12000(x) == magic, "full32 magic arithmetic sample");
            }
        });
        int ordinal = 0;
        foreach (var g in root.GetProperty("combined_type1b").EnumerateArray())
        {
            var row = g; int rowId = ordinal++;
            Case("combo-golden-revisit-" + rowId, () =>
            {
                State s = new(); Ports p = new(s);
                p.Attributes[4] = unchecked((uint)row.GetProperty("attr4_signed32").GetInt32());
                p.Attributes[3] = unchecked((uint)row.GetProperty("attr3_signed32").GetInt32());
                s.Cache[0x14] = row.GetProperty("q4").GetInt32() == 85 ? (byte)86 : (byte)85;
                byte[] before = s.Snapshot();
                Run(s, p);
                Check(s.Count == 1, "combo first append count");
                ushort wire = (ushort)U32(row.GetProperty("wire_value16_hex").GetString()!);
                Check(s.Pairs[0] == new Recovered_RawAttributePair(0x1b, wire), "combo ADD wire golden");
                Check(s.Cache[0x14] == row.GetProperty("cache_bc_raw8").GetByte(), "combo high byte");
                Check(s.Cache[0x15] == row.GetProperty("cache_bd_raw8").GetByte(), "combo low byte");
                Check(p.ReadCount("attr:4") == 1 && p.ReadCount("attr:3") == 1, "combo each getter once");
                CheckUntouched(before, s.Snapshot(), new[] { (0xbc, 2), (0x1a8, 4), (0x1bc, 1) });
                s.Count = 0; p.Events.Clear(); // Test-only external drain, not performed by slot1.
                Run(s, p);
                bool repeats = row.GetProperty("next_visit_same_values_differ").GetBoolean();
                Check(s.Count == (repeats ? 1 : 0), "combo recurrence golden");
                Check(p.ReadCount("attr:4") == 1 && p.ReadCount("attr:3") == 1, "combo recurrence getter count");
            });
        }
        foreach (var g in root.GetProperty("word_cache_types40_41").EnumerateArray())
        foreach (int index in new[] { 0x17, 0x44 })
        {
            var row = g; int attr = index;
            Case("word-revisit-" + attr + "-" + row.GetProperty("getter_raw32_hex").GetString(), () =>
            {
                State s = new(); Ports p = new(s); uint value = U32(row.GetProperty("getter_raw32_hex").GetString()!);
                p.Attributes[attr] = value;
                int offset = attr == 0x17 ? 0x16 : 0x18;
                BinaryPrimitives.WriteUInt16LittleEndian(s.Cache.AsSpan(offset), (ushort)(value == 0 ? 1 : 0));
                Run(s, p);
                Check(s.Count == 1, "word first count");
                Check(s.Pairs[0] == new Recovered_RawAttributePair((ushort)(attr == 0x17 ? 0x40 : 0x41), unchecked((ushort)value)), "word first pair");
                s.Count = 0; p.Events.Clear(); Run(s, p);
                bool repeats = row.GetProperty("same_getter_repeats").GetBoolean();
                Check(s.Count == (repeats ? 1 : 0), "signed WORD recurrence");
                Check(p.ReadCount("attr:" + attr) == (repeats ? 2 : 1), "word source reread count");
            });
        }
    }

    private static void CheckUntouched(byte[] before, byte[] after, (int Start, int Length)[] changed)
    {
        for (int i = 0; i < before.Length; i++)
            if (!changed.Any(r => i >= r.Start && i < r.Start + r.Length)) Check(before[i] == after[i], "untouched byte " + i);
    }

    private static void RunReadOrderInjections()
    {
        // Injection-only tests. Mutating a cache in a read callback is deliberately
        // outside the supported serial production domain; it exposes C# load order.
        foreach ((string Op, int Offset, int Width, uint Value) row in new[] {
            ("qword", 0xa8, 8, 1u), ("attr:2", 0xb0, 4, 1u), ("attr:15", 0xb4, 4, 1u),
            ("owner:A", 0xb8, 4, 1u), ("attr:23", 0xbe, 2, 1u), ("attr:68", 0xc0, 2, 1u) })
        {
            var r = row;
            Case("injection-cache-before-source-" + r.Op, () =>
            {
                State s = new(); Ports p = new(s);
                if (r.Op == "qword") p.Qword = 1;
                else if (r.Op == "owner:A") { p.Flags = 0x200; p.OwnerA.Value = 1; }
                else p.Attributes[int.Parse(r.Op[5..], CultureInfo.InvariantCulture)] = 1;
                p.BeforeRead = op => { if (op == r.Op && p.ReadCount(op) == 1) s.Write(r.Offset, r.Width, r.Value); };
                Run(s, p);
                Check(p.ReadCount(r.Op) == 2, "cache must be captured before source callback");
                Check(s.Count == (r.Width == 8 ? 3 : (r.Op == "attr:2" || r.Op == "attr:15" ? 2 : 1)), "cache-before-source append");
            });
        }
        Case("injection-combo-cache-after-both-getters", () =>
        {
            State s = new(); Ports p = new(s); p.Attributes[4] = p.Attributes[3] = 1;
            p.BeforeRead = op => { if (op == "attr:3") { s.Cache[0x14] = 1; s.Cache[0x15] = 1; } };
            Run(s, p); Check(s.Count == 0, "combo must read cache after both getters");
            Check(p.Events.FindIndex(e => e.Op == "attr:4") < p.Events.FindIndex(e => e.Op == "attr:3"), "combo order");
        });
        Case("injection-retains-owner-identity", () =>
        {
            State s = new(); Ports p = new(s) { Flags = 0x200 }; p.OwnerA.Value = 7; p.OwnerB.Value = 99;
            p.BeforeRead = op => { if (op == "qword") p.Entry = p.OwnerB; };
            Run(s, p);
            Check(p.ReadCount("entry:0") == 1 && p.ReadCount("owner:A") == 2 && p.ReadCount("owner:B") == 0, "same resolved owner retained");
            Check(BinaryPrimitives.ReadUInt32LittleEndian(s.Cache.AsSpan(0x10)) == 7, "retained owner cache");
        });
    }

    private static void RunRepeatedStarvation()
    {
        Case("source-revisit-restarts-at-first-field-with-starvation", () =>
        {
            State s = new(); Ports p = new(s); p.Attributes[2] = 10;
            for (ulong visit = 1; visit <= 4; visit++)
            {
                s.Count = 0; p.Events.Clear(); p.Qword = visit;
                Run(s, p);
                Check(s.Count == 3, "threepair prefix retained");
                Check(p.ReadCount("attr:2") == 2 && p.ReadCount("attr:15") == 0, "strict dual rejection halts tail");
                Check(BinaryPrimitives.ReadUInt32LittleEndian(s.Cache.AsSpan(8)) == 0, "no invented fairness repair");
            }
        });
    }

    private sealed class State
    {
        internal readonly byte[] Template;
        internal readonly byte[] Cache = new byte[0xa4];
        internal readonly Recovered_RawAttributePair[] Pairs = new Recovered_RawAttributePair[5];
        internal int Count;
        internal State(byte[]? raw = null)
        {
            if (raw is not null) Template = (byte[])raw.Clone();
            else
            {
                Template = Enumerable.Range(0, 448).Select(i => unchecked((byte)(i * 37 + 19))).ToArray();
                Array.Clear(Template, 0xa8, 0x1a); Template[0x1bc] = 0;
            }
            Template.AsSpan(0xa8, 0xa4).CopyTo(Cache);
            for (int i = 0; i < 5; i++) Pairs[i] = new(BinaryPrimitives.ReadUInt16LittleEndian(Template.AsSpan(0x1a8 + i * 4)), BinaryPrimitives.ReadUInt16LittleEndian(Template.AsSpan(0x1aa + i * 4)));
            Count = unchecked((sbyte)Template[0x1bc]);
        }
        internal byte[] Snapshot()
        {
            byte[] result = (byte[])Template.Clone(); Cache.CopyTo(result, 0xa8);
            for (int i = 0; i < 5; i++) { BinaryPrimitives.WriteUInt16LittleEndian(result.AsSpan(0x1a8 + i * 4), Pairs[i].RawType); BinaryPrimitives.WriteUInt16LittleEndian(result.AsSpan(0x1aa + i * 4), Pairs[i].RawValue); }
            result[0x1bc] = unchecked((byte)Count); return result;
        }
        internal void Write(int absolute, int width, ulong value)
        {
            Span<byte> dst = Cache.AsSpan(absolute - 0xa8);
            if (width == 8) BinaryPrimitives.WriteUInt64LittleEndian(dst, value);
            else if (width == 4) BinaryPrimitives.WriteUInt32LittleEndian(dst, unchecked((uint)value));
            else BinaryPrimitives.WriteUInt16LittleEndian(dst, unchecked((ushort)value));
        }
    }
    private sealed record ReadEvent(string Op, string StateHex);
    private sealed class MarkerException : Exception { }
    private sealed class Ports : IRecovered_Slot1Npc, IRecovered_Slot1PlayerPool
    {
        internal readonly State State;
        internal readonly List<ReadEvent> Events = new();
        internal readonly Dictionary<int, uint> Attributes = new();
        internal readonly Dictionary<string, Queue<ulong>> Script = new();
        internal readonly Owner OwnerA, OwnerB;
        internal Owner? Entry;
        internal uint Flags;
        internal int Index;
        internal int PoolCount = 1;
        internal ulong Qword;
        internal Action<string>? BeforeRead;
        internal Ports(State state) { State = state; OwnerA = new(this, "A"); OwnerB = new(this, "B"); Entry = OwnerA; }
        internal int ReadCount(string name) => Events.Count(e => e.Op == name);
        internal ulong Read(string name, ulong fallback)
        {
            Events.Add(new(name, Hex(State.Snapshot()))); BeforeRead?.Invoke(name);
            if (Script.TryGetValue(name, out var queue))
            {
                if (queue.Count == 0) throw new InvalidDataException("Script overread: " + name);
                return queue.Dequeue();
            }
            return fallback;
        }
        public uint ReadRawFlags138() => (uint)Read("flags", Flags);
        public int ReadOwnerIndex13c() => unchecked((int)Read("index", unchecked((uint)Index)));
        public ulong ReadRawQword1800() => Read("qword", Qword);
        public uint ReadAttribute32(int index) => (uint)Read("attr:" + index, Attributes.GetValueOrDefault(index));
        public int ReadSignedCount() => unchecked((int)Read("count", unchecked((uint)PoolCount)));
        public IRecovered_Slot1Owner? ReadEntry(int index) { _ = Read("entry:" + index, 0); return Entry; }
    }
    private sealed class Owner : IRecovered_Slot1Owner
    {
        private readonly Ports ports;
        internal readonly string Id;
        internal uint Value;
        internal Owner(Ports ownerPorts, string id) { ports = ownerPorts; Id = id; }
        public uint ReadRawDword87180() => (uint)ports.Read("owner:" + Id, Value);
    }
}
