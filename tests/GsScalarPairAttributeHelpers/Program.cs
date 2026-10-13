using System.Globalization;
using System.Runtime.InteropServices;
using Pair = Jianxia2.Server.GS.AttributePackets.Recovered_RawAttributePair;
using Encoder = Jianxia2.Server.GS.AttributePackets.Recovered_S2C34Encoder;
using Helper = Jianxia2.Server.GS.ScalarPairAttributeHelpers.Recovered_ScalarPairAttributeHelpers;
using Three = Jianxia2.Server.GS.AttributePackets.Recovered_ThreePairAttributeHelper;

// oracle.tsv is a separate literal transcription from original instructions.
// Tests never inspect the implementation mapping to build expected results.
static class Program
{
    private delegate int Entry(int selector, uint value, Span<byte> cache, Span<Pair> slots, ref int count);
    private static readonly Entry[] Entries = [Helper.Recovered_Append531ff6, Helper.Recovered_Append532334,
        Helper.Recovered_Append53284a, Helper.Recovered_Append5329b2, Helper.Recovered_Append532b2e, Helper.Recovered_Append532e00];
    private static readonly int[] Addresses = [0x531ff6, 0x532334, 0x53284a, 0x5329b2, 0x532b2e, 0x532e00];
    private sealed record Oracle(int Family, int Selector, int Offset, string Kind, ushort[] Types, byte[] CacheGolden, byte[] PairGolden);
    private static readonly List<Oracle> Cases = [];
    private static long _assertions, _calls;
    private static int _groups;
    private const int CacheBase = 0xa8, CacheLength = 0xa4, Guard = 16;
    private static readonly byte[] InitialCache = Enumerable.Range(0, CacheLength + 2 * Guard).Select(i => unchecked((byte)(i * 37 + 0x53))).ToArray();
    private static readonly Pair[] InitialSlots = [new(0xa111,0xb111),new(0xa222,0xb222),new(0xa333,0xb333),new(0xa444,0xb444),new(0xa555,0xb555),new(0xa666,0xb666),new(0xa777,0xb777)];
    private static readonly byte[] ActualCache = new byte[InitialCache.Length], ExpectedCache = new byte[InitialCache.Length];
    private static readonly Pair[] ActualSlots = new Pair[7], ExpectedSlots = new Pair[7];

    static int Main()
    {
        try
        {
            Run("independent 59-row oracle schema and six family totals", LoadOracles);
            Run("59 literal cache/pair goldens x all count0..5, complete guarded state", LiteralCases);
            Run("all cases/counts: edges, all32 one-hot/complements, deterministic random bits", RawVectors);
            Run("each case: exhaustive low16 and high16 value subdomains", ExhaustiveHalves);
            Run("six helpers: every low-WORD selector x all count0..5", LowSelectors);
            Run("all valid low-WORD selectors x every nonzero high-WORD; DWORD extremes", FullSelectors);
            Run("explicit signext64, splitBYTE, inverse type1d/1c and strict boundary goldens", SpecialGoldens);
            Run("same-value append, scalar overflow boundary, double spare boundary", RepeatedCalls);
            Run("old/new 0x0f helpers remain distinct; pure encoder composition", Composition);
            Run("NEW corrupt count and storage lengths preserve full state", InvalidStorage);
            Run("NEW all pairwise alias guards preserve shared storage", Aliasing);
            Console.WriteLine($"PASS {_groups} groups; {_calls} helper calls; {_assertions} assertions. Managed pure core only; no GS execution or production integration.");
            return 0;
        }
        catch (Exception exception) { Console.Error.WriteLine(exception); return 1; }
    }

    private static void Run(string name, Action test) { test(); _groups++; Console.WriteLine($"PASS {name}"); }
    private static void Require(bool ok, string message) { _assertions++; if (!ok) throw new Exception(message); }
    private static int Hex(string text) => int.Parse(text.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    private static byte[] Bytes(string text) => Convert.FromHexString(text.Replace(" ", ""));
    private static void LoadOracles()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "oracle.tsv"));
        Require(lines[0] == "function\tselector\tcache_offset\tcache_kind\tordered_types\tcache_bytes\tpair_bytes\tcache_witness\torder_witness", "oracle header");
        foreach (string line in lines.Skip(1).Where(l => l.Length > 0 && !l.StartsWith('#')))
        {
            string[] c = line.Split('\t');
            Require(c.Length == 9, "oracle columns");
            int family = Array.IndexOf(Addresses, Hex(c[0]));
            Require(family >= 0 && c[7].Length > 0 && c[8].Length > 0, "oracle family/witness");
            Cases.Add(new(family, Hex(c[1]), Hex(c[2]), c[3], c[4].Split(',').Select(x => (ushort)Hex(x)).ToArray(), Bytes(c[5]), Bytes(c[6])));
        }
        int[] totals = [7, 8, 8, 9, 18, 9];
        Require(Cases.Count == 59 && Cases.Select(c => (c.Family, c.Selector)).Distinct().Count() == 59, "59 unique oracle cases");
        for (int f = 0; f < 6; f++) Require(Cases.Count(c => c.Family == f) == totals[f], "family case total");
        Require(Cases.Count(c => c.Types.Length == 2) == 12, "12 two-pair branches");
        foreach (Oracle c in Cases)
        {
            Require(c.CacheGolden.Length == (c.Kind == "s32to64" ? 8 : c.Kind == "u32" ? 4 : 2), "oracle cache width");
            Require(c.PairGolden.Length == c.Types.Length * 4 && c.Types[^1] == c.Selector, "oracle pair shape");
        }
    }

    private static void Check(Oracle c, uint value, int initial, bool literal = false)
    {
        InitialCache.CopyTo(ActualCache, 0); InitialCache.CopyTo(ExpectedCache, 0);
        InitialSlots.CopyTo(ActualSlots, 0); InitialSlots.CopyTo(ExpectedSlots, 0);
        bool accept = initial <= (c.Types.Length == 2 ? 2 : 4);
        if (accept)
        {
            int p = Guard + c.Offset - CacheBase;
            if (literal) c.CacheGolden.CopyTo(ExpectedCache, p);
            else WriteOracleCache(c.Kind, value, ExpectedCache, p);
            for (int i = 0; i < c.Types.Length; i++)
                ExpectedSlots[1 + initial + i] = literal
                    ? new((ushort)(c.PairGolden[4*i] + 256*c.PairGolden[4*i+1]), (ushort)(c.PairGolden[4*i+2] + 256*c.PairGolden[4*i+3]))
                    : new(c.Types[i], unchecked((ushort)(c.Types.Length == 2 && i == 0 ? value / 65536 : value % 65536)));
        }
        int count = initial;
        int result = Entries[c.Family](c.Selector, value, ActualCache.AsSpan(Guard, CacheLength), ActualSlots.AsSpan(1, 5), ref count);
        _calls++;
        Require(result == (accept ? 1 : 0), "return differs from independent oracle");
        Require(count == (accept ? initial + c.Types.Length : initial), "count differs from independent oracle");
        Require(ActualCache.AsSpan().SequenceEqual(ExpectedCache), "cache or surrounding guard differs");
        Require(ActualSlots.AsSpan().SequenceEqual(ExpectedSlots), "active/inactive/surrounding physical slots differ");
    }

    private static void WriteOracleCache(string kind, uint value, byte[] destination, int start)
    {
        // Independent arithmetic, not the implementation's BinaryPrimitives stores.
        byte lo = unchecked((byte)(value % 256)), next = unchecked((byte)(value / 256 % 256));
        if (kind == "split8") { destination[start] = next; destination[start+1] = lo; return; }
        int width = kind == "u16" ? 2 : 4;
        for (int i = 0; i < width; i++) { destination[start+i] = unchecked((byte)(value % 256)); value /= 256; }
        if (kind == "s32to64")
            for (int i = 4; i < 8; i++) destination[start+i] = destination[start+3] >= 128 ? (byte)255 : (byte)0;
    }

    private static void LiteralCases() { foreach (Oracle c in Cases) for (int n = 0; n <= 5; n++) Check(c, 0x89abcdef, n, true); }
    private static void RawVectors()
    {
        List<uint> values = [0,1,0x7f,0x80,0xff,0x100,0x7fff,0x8000,0xffff,0x10000,0x7fffffff,0x80000000,0xffffffff,0x89abcdef,0x01020304,0x80008000,0xdeadbeef];
        for (int i = 0; i < 32; i++) { values.Add(1U << i); values.Add(~(1U << i)); }
        uint seed = 0x530ff6;
        for (int i = 0; i < 256; i++) { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; values.Add(seed); }
        foreach (Oracle c in Cases) foreach (uint value in values) for (int n = 0; n <= 5; n++) Check(c, value, n);
    }
    private static void ExhaustiveHalves()
    {
        foreach (Oracle c in Cases) for (uint word = 0; word <= 65535; word++)
        {
            Check(c, 0x89ab0000U + word, 0);
            Check(c, word * 65536U + 0xcdefU, 0);
        }
    }
    private static void Reject(int family, int selector, int initial)
    {
        InitialCache.CopyTo(ActualCache, 0); InitialSlots.CopyTo(ActualSlots, 0);
        int count = initial;
        int result = Entries[family](selector, 0x89abcdef, ActualCache.AsSpan(Guard, CacheLength), ActualSlots.AsSpan(1, 5), ref count);
        _calls++;
        Require(result == 0 && count == initial, "selector rejection return/count");
        Require(ActualCache.AsSpan().SequenceEqual(InitialCache), "selector rejection cache");
        Require(ActualSlots.AsSpan().SequenceEqual(InitialSlots), "selector rejection physical slots");
    }
    private static void LowSelectors()
    {
        for (int family = 0; family < 6; family++)
        {
            Dictionary<int, Oracle> cases = Cases.Where(c => c.Family == family).ToDictionary(c => c.Selector);
            for (int selector = 0; selector <= 65535; selector++) for (int count = 0; count <= 5; count++)
                if (cases.TryGetValue(selector, out Oracle? c)) Check(c, 0x89abcdef, count, true); else Reject(family, selector, count);
        }
    }
    private static void FullSelectors()
    {
        foreach (Oracle c in Cases) for (uint high = 1; high <= 65535; high++)
            Reject(c.Family, unchecked((int)(high * 65536U + (uint)c.Selector)), 0);
        int[] extremes = [int.MinValue, int.MinValue+1, int.MaxValue, -1, -2, -65536, 65536, 65535, 0x7fff0000, 0x10000000];
        for (int family = 0; family < 6; family++) foreach (int selector in extremes) for (int count = 0; count <= 5; count++) Reject(family, selector, count);
    }

    private static void SpecialGoldens()
    {
        var cases = new (int Family, int Selector, uint Value, int Offset, string Cache, string Pairs)[]
        {
            (0,0x0f,0x80000000,0xa8,"00000080ffffffff","0e0000800f000000"),
            (0,0x0f,0x7fffffff,0xa8,"ffffff7f00000000","0e00ff7f0f00ffff"),
            (0,0x0f,0xffffffff,0xa8,"ffffffffffffffff","0e00ffff0f00ffff"),
            (0,0x0f,0x00008000,0xa8,"0080000000000000","0e0000000f000080"),
            (0,0x1b,0x89abcdef,0xbc,"cdef","1b00efcd"),
            (0,0x1b,0x800080ff,0xbc,"80ff","1b00ff80"),
            (0,0x1b,0xffff0102,0xbc,"0102","1b000201"),
            (5,0x1c,0x89abcdef,0x134,"efcdab89","1d00ab891c00efcd"),
            (4,0x47,0x8000ffff,0x114,"ffff0080","460000804700ffff"),
            (5,0x60,0xffff8000,0x140,"0080ffff","5f00ffff60000080")
        };
        foreach (var row in cases)
        {
            Oracle c = Cases.Single(c => c.Family == row.Family && c.Selector == row.Selector)
                with { CacheGolden = Bytes(row.Cache), PairGolden = Bytes(row.Pairs) };
            Require(c.Offset == row.Offset, "special original offset literal");
            for (int n = 0; n <= 5; n++) Check(c, row.Value, n, true);
        }
    }

    private static void RepeatedCalls()
    {
        foreach (Oracle c in Cases)
        {
            byte[] cache = (byte[])InitialCache.Clone(); Pair[] slots = (Pair[])InitialSlots.Clone(); int count = 0;
            byte[] expectedCache = (byte[])InitialCache.Clone(); Pair[] expectedSlots = (Pair[])InitialSlots.Clone();
            int successes = c.Types.Length == 2 ? 2 : 5;
            for (int call = 0; call < successes; call++)
            {
                int oldCount = count;
                Require(Entries[c.Family](c.Selector, 0x89abcdef, cache.AsSpan(Guard, CacheLength), slots.AsSpan(1, 5), ref count) == 1, "equal cache must append again"); _calls++;
                c.CacheGolden.CopyTo(expectedCache, Guard+c.Offset-CacheBase);
                for (int i = 0; i < c.Types.Length; i++)
                    expectedSlots[1+oldCount+i] = new((ushort)(c.PairGolden[4*i]+256*c.PairGolden[4*i+1]), (ushort)(c.PairGolden[4*i+2]+256*c.PairGolden[4*i+3]));
                Require(count == oldCount+c.Types.Length && cache.AsSpan().SequenceEqual(expectedCache) && slots.AsSpan().SequenceEqual(expectedSlots), "successful duplicate-call complete state");
            }
            Require(count == (c.Types.Length == 2 ? 4 : 5), "repeated-call count");
            byte[] before = (byte[])cache.Clone(); Pair[] beforeSlots = (Pair[])slots.Clone(); int beforeCount = count;
            Require(Entries[c.Family](c.Selector, 0x01020304, cache.AsSpan(Guard, CacheLength), slots.AsSpan(1, 5), ref count) == 0, "repeated full append rejection"); _calls++;
            Require(count == beforeCount && cache.AsSpan().SequenceEqual(before) && slots.AsSpan().SequenceEqual(beforeSlots), "repeated rejection full state");
        }
    }
    private static void Composition()
    {
        byte[] cache = new byte[CacheLength]; Pair[] slots = new Pair[5]; int count = 0;
        Require(Entries[0](0x0f, 0x89abcdef, cache, slots, ref count) == 1 && count == 2, "32-bit 0f pair count"); _calls++;
        Require(Encoder.Recovered_EncodePending(0x12345678, slots.AsSpan(0, count)).AsSpan().SequenceEqual(Bytes("3410000000785634120e00ab890f00efcd")), "helper32 -> encoder literal");
        count = 0; ulong cache64 = 0;
        Require(Three.Recovered_Append(0x0f, 0x0123456789abcdef, ref cache64, slots, ref count) == 1 && count == 3, "existing64 0f triple count");
        Require(cache64 == 0x0123456789abcdef && slots[0] == new Pair(0x0a,0x4567), "existing64 0f retains high word");
        count = 0; slots = new Pair[5];
        Require(Entries[5](0x1c, 0x89abcdef, cache, slots, ref count) == 1, "reverse pair append"); _calls++;
        Require(Encoder.Recovered_EncodePending(0x12345678, slots.AsSpan(0,count)).AsSpan().SequenceEqual(Bytes("3410000000785634121d00ab891c00efcd")), "reverse pair -> encoder literal");
    }

    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { _assertions++; return; }
        throw new Exception($"Expected NEW {typeof(T).Name} safety guard");
    }
    private static void InvalidStorage()
    {
        int[] badCounts = [int.MinValue,-128,-1,6,127,128,255,256,int.MaxValue];
        for (int family = 0; family < 6; family++)
        {
            Entry entry = Entries[family]; int selector = Cases.First(c => c.Family == family).Selector;
            foreach (int initial in badCounts) foreach (int selected in new[] { selector, -1 })
            {
                byte[] cache = (byte[])InitialCache.Clone(); Pair[] slots = (Pair[])InitialSlots.Clone(); int count = initial;
                Throws<InvalidOperationException>(() => entry(selected, 0xffffffff, cache.AsSpan(Guard,CacheLength),slots.AsSpan(1,5),ref count));
                Require(count == initial && cache.AsSpan().SequenceEqual(InitialCache) && slots.AsSpan().SequenceEqual(InitialSlots), "corrupt count guard changed state");
            }
            for (int length = 0; length <= CacheLength+16; length++) if (length != CacheLength)
            {
                byte[] cache = InitialCache.Take(length).ToArray(); byte[] before = (byte[])cache.Clone(); Pair[] slots = (Pair[])InitialSlots.Clone(); int count = 2;
                Throws<ArgumentException>(() => entry(selector, 0xffffffff,cache,slots.AsSpan(1,5),ref count));
                Require(count == 2 && cache.AsSpan().SequenceEqual(before) && slots.AsSpan().SequenceEqual(InitialSlots), "cache length guard changed state");
            }
            for (int length = 0; length <= 8; length++) if (length != 5)
            {
                byte[] cache = (byte[])InitialCache.Clone(); Pair[] slots = Enumerable.Repeat(new Pair(0xabcd,0xef01),length).ToArray(); Pair[] before = (Pair[])slots.Clone(); int count = 2;
                Throws<ArgumentException>(() => entry(selector, 0xffffffff,cache.AsSpan(Guard,CacheLength),slots,ref count));
                Require(count == 2 && cache.AsSpan().SequenceEqual(InitialCache) && slots.AsSpan().SequenceEqual(before), "slot length guard changed state");
            }
        }
    }
    private static void Aliasing()
    {
        for (int family = 0; family < Entries.Length; family++)
        {
            Entry entry = Entries[family]; Oracle c = Cases.First(c => c.Family == family);
            // cache starts0/length164; slots start positions cross each end or sit
            // adjacent. Count starts200 unless deliberately aliasing another span.
            foreach (int selector in new[] { -1, c.Selector }) foreach (int initial in new[] { 0, 5 })
            foreach (var layout in new (int Cache, int Slots, int Count)[]
            {
                (0,0,200), (0,4,200), (0,160,200), // cache/pairs start, shifted, near end
                (0,164,0), (0,164,4), (0,164,160), // cache/count start, shifted, near end
                (0,164,164), (0,164,168), (0,164,180) // pairs/count start, shifted, near end
            })
            {
                byte[] shared = Enumerable.Range(0,208).Select(i => unchecked((byte)(i*31+7))).ToArray();
                MemoryMarshal.Cast<byte,int>(shared.AsSpan(layout.Count,4))[0] = initial;
                byte[] before = (byte[])shared.Clone();
                Throws<ArgumentException>(() => entry(selector,0x89abcdef,
                    shared.AsSpan(layout.Cache,CacheLength),MemoryMarshal.Cast<byte,Pair>(shared.AsSpan(layout.Slots,20)),
                    ref MemoryMarshal.Cast<byte,int>(shared.AsSpan(layout.Count,4))[0]));
                Require(shared.AsSpan().SequenceEqual(before), "overlap guard changed complete shared backing buffer");
            }
            // Exactly adjacent spans are valid: cache[0,164), slots[164,184),
            // count[184,188). Their common backing array must not cause rejection.
            byte[] adjacent = Enumerable.Range(0,192).Select(i => unchecked((byte)(i*31+7))).ToArray();
            MemoryMarshal.Cast<byte,int>(adjacent.AsSpan(184,4))[0] = 0;
            byte[] expectedCache = adjacent.AsSpan(0,CacheLength).ToArray();
            Pair[] expectedSlots = MemoryMarshal.Cast<byte,Pair>(adjacent.AsSpan(164,20)).ToArray();
            byte[] suffix = adjacent.AsSpan(188).ToArray();
            c.CacheGolden.CopyTo(expectedCache,c.Offset-CacheBase);
            for (int i = 0; i < c.Types.Length; i++)
                expectedSlots[i] = new((ushort)(c.PairGolden[4*i]+256*c.PairGolden[4*i+1]),(ushort)(c.PairGolden[4*i+2]+256*c.PairGolden[4*i+3]));
            Require(entry(c.Selector,0x89abcdef,adjacent.AsSpan(0,CacheLength),MemoryMarshal.Cast<byte,Pair>(adjacent.AsSpan(164,20)),
                ref MemoryMarshal.Cast<byte,int>(adjacent.AsSpan(184,4))[0]) == 1,"adjacent non-overlap should append"); _calls++;
            Require(adjacent.AsSpan(0,CacheLength).SequenceEqual(expectedCache)
                && MemoryMarshal.Cast<byte,Pair>(adjacent.AsSpan(164,20)).SequenceEqual(expectedSlots)
                && MemoryMarshal.Cast<byte,int>(adjacent.AsSpan(184,4))[0] == c.Types.Length
                && adjacent.AsSpan(188).SequenceEqual(suffix), "adjacent storage complete state");
        }
    }
}
