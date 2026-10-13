using System.Buffers.Binary;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.AttributePackets;
using Caller = Jianxia2.Server.GS.Slot1AttributeCaller.Recovered_Slot1AttributeCaller;

internal static partial class Program
{
    private static void RunNewBoundaries()
    {
        using var doc = RequiredJson("NEW_BOUNDARIES.json");
        var definitions = doc.RootElement.GetProperty("required_cases").EnumerateArray().Select(x => x.GetString()!).ToArray();
        var tests = new Dictionary<string, Action>(StringComparer.Ordinal)
        {
            ["null-npc-invalid-storage-untouched"] = () =>
            {
                int count = -77; byte[] cache = [1, 2, 3];
                Caller.Recovered_Run(cache, Array.Empty<Recovered_RawAttributePair>(), ref count, null, null);
                Check(count == -77 && cache.SequenceEqual(new byte[] { 1, 2, 3 }), "null NPC precedes guards");
            },
            ["short-cache-guard"] = () => Guard(163, 5, 0, typeof(ArgumentException)),
            ["long-cache-guard"] = () => Guard(165, 5, 0, typeof(ArgumentException)),
            ["short-pairs-guard"] = () => Guard(164, 4, 0, typeof(ArgumentException)),
            ["long-pairs-guard"] = () => Guard(164, 6, 0, typeof(ArgumentException)),
            ["negative-count-guard"] = () => Guard(164, 5, -1, typeof(InvalidOperationException)),
            ["high-count-guard"] = () => Guard(164, 5, 6, typeof(InvalidOperationException)),
            ["cache-pairs-alias-guard"] = () =>
            {
                byte[] bytes = new byte[164]; int count = 0; State state = new(); Ports p = new(state);
                Expect<ArgumentException>(() => Caller.Recovered_Run(bytes, MemoryMarshal.Cast<byte, Recovered_RawAttributePair>(bytes.AsSpan(0, 20)), ref count, p, p));
                Check(bytes.All(x => x == 0) && count == 0 && p.Events.Count == 0, "cache/pair alias pre-mutation");
            },
            ["cache-count-alias-guard"] = () =>
            {
                byte[] bytes = new byte[164]; State state = new(); Ports p = new(state); var pairs = new Recovered_RawAttributePair[5];
                Expect<ArgumentException>(() => Caller.Recovered_Run(bytes, pairs, ref MemoryMarshal.GetReference(MemoryMarshal.Cast<byte, int>(bytes.AsSpan(0, 4))), p, p));
                Check(bytes.All(x => x == 0) && p.Events.Count == 0, "cache/count alias pre-mutation");
            },
            ["pairs-count-alias-guard"] = () =>
            {
                byte[] bytes = new byte[20]; State state = new(); Ports p = new(state);
                Expect<ArgumentException>(() => Caller.Recovered_Run(state.Cache, MemoryMarshal.Cast<byte, Recovered_RawAttributePair>(bytes), ref MemoryMarshal.GetReference(MemoryMarshal.Cast<byte, int>(bytes.AsSpan(0, 4))), p, p));
                Check(bytes.All(x => x == 0) && p.Events.Count == 0, "pair/count alias pre-mutation");
            },
            ["null-pool-on-reached-valid-index"] = () =>
            {
                State s = new(); Ports p = new(s) { Flags = 0x200 }; byte[] before = s.Snapshot();
                Expect<ArgumentNullException>(() => Caller.Recovered_Run(s.Cache, s.Pairs, ref s.Count, p, null));
                Same(before, s.Snapshot(), "null pool"); Check(p.Events.Select(e => e.Op).SequenceEqual(new[] { "flags", "flags", "index" }), "null pool reached reads");
            },
            ["null-pool-negative-index-allowed"] = () =>
            {
                State s = new(); Ports p = new(s) { Flags = 0x200, Index = -1 };
                Caller.Recovered_Run(s.Cache, s.Pairs, ref s.Count, p, null);
                Check(p.ReadCount("count") == 0 && p.ReadCount("attr:68") == 1, "negative index does not dereference pool");
            },
            ["null-pool-outer-clear-allowed"] = () =>
            {
                State s = new(); Ports p = new(s);
                Caller.Recovered_Run(s.Cache, s.Pairs, ref s.Count, p, null);
                Check(p.ReadCount("flags") == 1 && p.ReadCount("attr:68") == 1, "outer clear does not use pool");
            },
            ["source-throw-first-read-unchanged"] = () => Fault("qword", 1, 1, 0, 0, false),
            ["source-throw-second-read-unchanged"] = () => Fault("qword", 2, 1, 0, 0, false),
            ["source-throw-after-qword-prefix-preserved"] = () => Fault("attr:2", 1, 1, 0, 3, false),
            ["source-throw-after-hp-prefix-preserved"] = () => Fault("attr:15", 1, 0, 0x12345678, 2, false),
            ["pool-count-throw-unchanged"] = () => Fault("count", 1, 0, 0, 0, true),
            ["pool-entry-throw-unchanged"] = () => Fault("entry:0", 1, 0, 0, 0, true),
            ["owner-second-read-throw-prefix-preserved"] = () => Fault("owner:A", 2, 0, 0x12345678, 2, true),
            ["unaligned-eight-byte-view-normal-domain"] = () =>
            {
                State s = new(); Ports p = new(s) { Qword = 0xfedcba9876543210UL };
                byte[] bytes = new byte[165]; s.Cache.CopyTo(bytes, 1);
                Caller.Recovered_Run(bytes.AsSpan(1, 164), s.Pairs, ref s.Count, p, p);
                Check(BinaryPrimitives.ReadUInt64LittleEndian(bytes.AsSpan(1, 8)) == p.Qword, "unaligned cache direct ref");
                Check(s.Count == 3 && s.Pairs[0] == new Recovered_RawAttributePair(0x0a, 0xba98), "unaligned threepair");
                Check(bytes[0] == 0, "unaligned leading sentinel");
            }
        };
        Check(definitions.Length == 21 && definitions.Distinct().Count() == 21, "NEW fixture case set");
        Check(tests.Keys.Order().SequenceEqual(definitions.Order()), "NEW fixture mapped completely");
        foreach (string name in definitions) Case("NEW-" + name, tests[name]);
    }
    private static void Expect<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { assertions++; return; }
        throw new InvalidDataException("Expected NEW " + typeof(T).Name);
    }
    private static void Guard(int cacheLength, int pairLength, int count, Type expected)
    {
        byte[] cache = Enumerable.Repeat((byte)0x57, cacheLength).ToArray(); var pairs = new Recovered_RawAttributePair[pairLength];
        State s = new(); Ports p = new(s); int originalCount = count;
        try { Caller.Recovered_Run(cache, pairs, ref count, p, p); throw new InvalidDataException("guard did not throw"); }
        catch (Exception ex) when (ex.GetType() == expected) { assertions++; }
        Check(cache.All(x => x == 0x57) && pairs.All(x => x == default) && count == originalCount && p.Events.Count == 0, "guard before source/mutation");
    }
    private static void Fault(string op, int ordinal, ulong qword, uint hp, int expectedCount, bool withOwner)
    {
        State s = new(); Ports p = new(s) { Flags = withOwner ? 0x200u : 0u, Qword = qword };
        p.Attributes[2] = hp; p.OwnerA.Value = 1;
        byte[] before = s.Snapshot(); MarkerException marker = new();
        p.BeforeRead = name => { if (name == op && p.ReadCount(name) == ordinal) throw marker; };
        try { Run(s, p); throw new InvalidDataException("fault did not propagate"); }
        catch (MarkerException caught) { Check(ReferenceEquals(caught, marker), "same source exception propagated"); }
        Check(s.Count == expectedCount, "fault prefix count");
        Check(p.Events[^1].Op == op, "exception stops all later reads");
        if (expectedCount == 0) Same(before, s.Snapshot(), "fault before first append");
        else if (qword != 0)
        {
            Check(BinaryPrimitives.ReadUInt64LittleEndian(s.Cache) == qword, "qword prefix cache retained");
            Check(s.Pairs[0] == new Recovered_RawAttributePair(0x0a, unchecked((ushort)(qword >> 32))), "qword prefix retained");
            CheckUntouched(before, s.Snapshot(), new[] { (0xa8, 8), (0x1a8, 12), (0x1bc, 1) });
        }
        else
        {
            Check(BinaryPrimitives.ReadUInt32LittleEndian(s.Cache.AsSpan(8)) == hp, "hp prefix cache retained");
            Check(s.Pairs[0] == new Recovered_RawAttributePair(0x12, unchecked((ushort)(hp >> 16))), "hp prefix retained");
            CheckUntouched(before, s.Snapshot(), new[] { (0xb0, 4), (0x1a8, 8), (0x1bc, 1) });
        }
    }
}
