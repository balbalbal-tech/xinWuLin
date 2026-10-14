using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.WorldSetTime24;

internal static class Program
{
    private const ulong Got = Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot;
    private const ulong G = 0x10000, H = 0x20000;
    private static int passed, failed;
    private static string R64(ulong a) => $"R64:{a:x}";
    private static string R32(ulong a) => $"R32:{a:x}";
    private static string W32(ulong a, uint v) => $"W32:{a:x}:{v:x8}";
    private static void Equal<T>(T expected, T actual)
    { if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"expected {expected}, actual {actual}"); }
    private static void Trace(Memory m, params string[] expected)
    { Equal(string.Join("|", expected), string.Join("|", m.Trace)); }
    private static T Throws<T>(Action action) where T : Exception
    { try { action(); } catch (T error) { return error; } throw new Exception($"expected {typeof(T).Name}"); }
    private static void Test(string name, Action action)
    { try { action(); passed++; Console.WriteLine("PASS " + name); } catch (Exception error) { failed++; Console.WriteLine($"FAIL {name}: {error}"); } }
    private static (Memory M, TimeProvider T) Fixture(uint frame = 16, long time = 123)
    {
        var m = new Memory(); m.Seed64(Got, G); m.Seed32(G + 0x1c, frame);
        m.Seed32(G + 0x24, 0xabcdef01); m.Seed32(H + 0x24, 0x12345678);
        return (m, new TimeProvider(m, time));
    }
    private static long? Sample(Memory m, TimeProvider t) => Recovered_WorldSetTime24.SampleAt6e8251(m, t);
    private static void GateTrace(Memory m, uint stored, ulong destination = G)
        => Trace(m, R64(Got), R32(G + 0x1c), "TIME", R64(Got), W32(destination + 0x24, stored));

    public static int Main()
    {
        foreach (uint frame in new uint[] { 1, 2, 15, 17, 31, 0x7fffffff, 0x80000001, 0xffffffff })
            Test($"non-gate {frame:x8} performs no time call or store", () =>
            {
                var (m, t) = Fixture(frame); Equal<long?>(null, Sample(m, t)); Equal(0, t.Calls);
                Trace(m, R64(Got), R32(G + 0x1c)); Equal(0xabcdef01u, m.Peek32(G + 0x24));
            });
        foreach (uint frame in new uint[] { 0, 16, 32, 0x7ffffff0, 0x80000000, 0xfffffff0 })
            Test($"gate {frame:x8} uses low bits without signed positivity", () =>
            {
                var (m, t) = Fixture(frame); Equal<long?>(123, Sample(m, t)); Equal(1, t.Calls);
                GateTrace(m, 123); Equal(123u, m.Peek32(G + 0x24));
            });
        foreach (long value in new long[] { 0, 1, -1, int.MaxValue, int.MinValue, uint.MaxValue,
                     0x100000000L, 0x123456789abcdefL, -0x123456789abcdefL, long.MaxValue, long.MinValue })
            Test($"full time {value} is returned and only low32 stored", () =>
            {
                var (m, t) = Fixture(time: value); Equal<long?>(value, Sample(m, t)); Equal(1, t.Calls);
                uint low = unchecked((uint)value); Equal(low, m.Peek32(G + 0x24)); GateTrace(m, low);
            });
        Test("mandatory memory rejects null before provider", () =>
        { var (_, t) = Fixture(); Throws<ArgumentNullException>(() => Recovered_WorldSetTime24.SampleAt6e8251(null!, t)); Equal(0, t.Calls); });
        Test("mandatory time rejects null even on non-gate before memory", () =>
        { var (m, _) = Fixture(1); Throws<ArgumentNullException>(() => Recovered_WorldSetTime24.SampleAt6e8251(m, null!)); Trace(m); });
        Test("fresh frame across calls observes non-gate then gate", () =>
        {
            var (m, t) = Fixture(1); Equal<long?>(null, Sample(m, t)); m.Seed32(G + 0x1c, 32);
            Equal<long?>(123, Sample(m, t)); Equal(1, t.Calls);
            Trace(m, R64(Got), R32(G + 0x1c), R64(Got), R32(G + 0x1c), "TIME", R64(Got), W32(G + 0x24, 123));
        });
        Test("fresh frame across calls observes gate then non-gate", () =>
        {
            var (m, t) = Fixture(); Equal<long?>(123, Sample(m, t)); m.Trace.Clear(); m.Seed32(G + 0x1c, 17);
            Equal<long?>(null, Sample(m, t)); Equal(1, t.Calls); Trace(m, R64(Got), R32(G + 0x1c));
        });
        Test("repeated equal time is still sampled and written on each gate", () =>
        {
            var (m, t) = Fixture(); Equal<long?>(123, Sample(m, t)); m.Trace.Clear();
            Equal<long?>(123, Sample(m, t)); Equal(2, t.Calls); GateTrace(m, 123);
        });
        Test("time provider changes global and fresh destination receives store", () =>
        {
            var (m, t) = Fixture(); t.OnCall = () => m.Seed64(Got, H);
            Equal<long?>(123, Sample(m, t)); GateTrace(m, 123, H);
            Equal(0xabcdef01u, m.Peek32(G + 0x24)); Equal(123u, m.Peek32(H + 0x24));
        });
        Test("first global pointer is fresh for each invocation", () =>
        {
            var (m, t) = Fixture(1); Equal<long?>(null, Sample(m, t)); m.Trace.Clear();
            m.Seed64(Got, H); m.Seed32(H + 0x1c, 48); Equal<long?>(123, Sample(m, t));
            Trace(m, R64(Got), R32(H + 0x1c), "TIME", R64(Got), W32(H + 0x24, 123));
        });
        Test("time mutation of frame does not re-evaluate captured gate", () =>
        {
            var (m, t) = Fixture(); t.OnCall = () => m.Seed32(G + 0x1c, 17);
            Equal<long?>(123, Sample(m, t)); GateTrace(m, 123); Equal(17u, m.Peek32(G + 0x1c));
        });
        Test("source gate is based on returned frame read not an earlier cache", () =>
        {
            var (m, t) = Fixture(1); m.Before32 = a => { if (a == G + 0x1c) m.Seed32(a, 16); };
            Equal<long?>(123, Sample(m, t)); GateTrace(m, 123);
        });
        Test("no old raw24 read or equality suppression", () =>
        {
            var (m, t) = Fixture(); m.Seed32(G + 0x24, 123);
            m.Before32 = a => { if (a == G + 0x24) throw new InvalidOperationException("unexpected raw24 read"); };
            Equal<long?>(123, Sample(m, t)); GateTrace(m, 123);
        });
        Test("frame read captures base even if getter changes GOT", () =>
        {
            var (m, t) = Fixture(); m.Before32 = a => { if (a == G + 0x1c) m.Seed64(Got, H); };
            Equal<long?>(123, Sample(m, t)); GateTrace(m, 123, H);
        });
        Test("unknown initial GOT fails before frame and time", () =>
        {
            var (m, t) = Fixture(); m.Forget(Got, 8); Throws<KeyNotFoundException>(() => Sample(m, t));
            Equal(0, t.Calls); Trace(m, R64(Got));
        });
        Test("unknown frame fails before time", () =>
        {
            var (m, t) = Fixture(); m.Forget(G + 0x1c, 4); Throws<KeyNotFoundException>(() => Sample(m, t));
            Equal(0, t.Calls); Trace(m, R64(Got), R32(G + 0x1c));
        });
        Test("time exception propagates before second global read and store", () =>
        {
            var (m, t) = Fixture(); var error = new InvalidOperationException("time unavailable"); t.OnCall = () => throw error;
            Equal(error, Throws<InvalidOperationException>(() => Sample(m, t))); Equal(1, t.Calls);
            Trace(m, R64(Got), R32(G + 0x1c), "TIME"); Equal(0xabcdef01u, m.Peek32(G + 0x24));
        });
        Test("time exception preserves provider prefix mutation", () =>
        {
            var (m, t) = Fixture(); t.OnCall = () => { m.Seed32(G + 0x24, 99); throw new InvalidOperationException(); };
            Throws<InvalidOperationException>(() => Sample(m, t)); Equal(99u, m.Peek32(G + 0x24));
            Trace(m, R64(Got), R32(G + 0x1c), "TIME");
        });
        Test("second global read failure occurs after time without write", () =>
        {
            var (m, t) = Fixture(); t.OnCall = () => m.Forget(Got, 8); Throws<KeyNotFoundException>(() => Sample(m, t));
            Equal(1, t.Calls); Trace(m, R64(Got), R32(G + 0x1c), "TIME", R64(Got));
            Equal(0xabcdef01u, m.Peek32(G + 0x24));
        });
        Test("write failure cannot return success or reach continuation", () =>
        {
            var (m, t) = Fixture(); var error = new InvalidOperationException("write unavailable");
            m.BeforeWrite = (_, _) => throw error; bool continued = false;
            Equal(error, Throws<InvalidOperationException>(() => { Sample(m, t); continued = true; }));
            Equal(false, continued); Equal(0xabcdef01u, m.Peek32(G + 0x24)); GateTrace(m, 123);
        });
        Test("write commit then throw preserves commit but does not return success", () =>
        {
            var (m, t) = Fixture(); m.AfterWrite = (_, _) => throw new InvalidOperationException(); bool continued = false;
            Throws<InvalidOperationException>(() => { Sample(m, t); continued = true; }); Equal(false, continued);
            Equal(123u, m.Peek32(G + 0x24)); GateTrace(m, 123);
        });
        Test("unknown destination is actual write failure after time", () =>
        {
            var (m, t) = Fixture(); m.Forget(G + 0x24, 4); Throws<KeyNotFoundException>(() => Sample(m, t));
            Equal(1, t.Calls); GateTrace(m, 123);
        });
        Test("non-gate does not validate future destination", () =>
        {
            var (m, t) = Fixture(1); m.Forget(G + 0x24, 4); Equal<long?>(null, Sample(m, t));
            Equal(0, t.Calls); Trace(m, R64(Got), R32(G + 0x1c));
        });
        Test("checked frame address overflow fails before field read or time", () =>
        {
            var (m, t) = Fixture(); m.Seed64(Got, ulong.MaxValue - 0x1b);
            Throws<OverflowException>(() => Sample(m, t)); Equal(0, t.Calls); Trace(m, R64(Got));
        });
        Test("checked store address overflow fails after time and fresh GOT", () =>
        {
            var (m, t) = Fixture(); t.OnCall = () => m.Seed64(Got, ulong.MaxValue - 0x23);
            Throws<OverflowException>(() => Sample(m, t)); Equal(1, t.Calls);
            Trace(m, R64(Got), R32(G + 0x1c), "TIME", R64(Got));
        });
        Test("zero opaque base with supplied storage has no invented null guard", () =>
        {
            var (m, t) = Fixture(); m.Seed64(Got, 0); m.Seed32(0x1c, 16); m.Seed32(0x24, 7);
            Equal<long?>(123, Sample(m, t)); Equal(123u, m.Peek32(0x24));
            Trace(m, R64(Got), R32(0x1c), "TIME", R64(Got), W32(0x24, 123));
        });
        Test("full T continuation seam is after store and does not invoke localtime itself", () =>
        {
            var (m, t) = Fixture(time: 0x123456789abcdef); long? result = Sample(m, t);
            GateTrace(m, 0x89abcdef); Equal<long?>(0x123456789abcdef, result);
            m.Trace.Add("CALLER_LOCALTIME"); Equal(0x89abcdefu, m.Peek32(G + 0x24));
            Trace(m, R64(Got), R32(G + 0x1c), "TIME", R64(Got), W32(G + 0x24, 0x89abcdef), "CALLER_LOCALTIME");
        });
        Test("later continuation failure retains prior low32 store including minus one", () =>
        {
            var (m, t) = Fixture(time: -1); bool continuation = false;
            Throws<InvalidOperationException>(() => { Equal<long?>(-1, Sample(m, t)); continuation = true; throw new InvalidOperationException("later localtime"); });
            Equal(true, continuation); Equal(uint.MaxValue, m.Peek32(G + 0x24)); GateTrace(m, uint.MaxValue);
        });
        Test("backwards time is sampled without clamp or monotonic substitution", () =>
        {
            var (m, t) = Fixture(time: 100); Equal<long?>(100, Sample(m, t)); m.Trace.Clear(); t.Value = 90;
            Equal<long?>(90, Sample(m, t)); Equal(2, t.Calls); GateTrace(m, 90); Equal(90u, m.Peek32(G + 0x24));
        });
        Console.WriteLine($"RESULT {passed} passed, {failed} failed"); return failed == 0 ? 0 : 1;
    }

    private sealed class TimeProvider(Memory memory, long value) : IExternal_WorldSetTimeNull
    {
        public long Value = value;
        public int Calls;
        public Action? OnCall;
        public long CallTimeNull44b9d8()
        { Calls++; memory.Trace.Add("TIME"); OnCall?.Invoke(); return Value; }
    }
    private sealed class Memory : IExternal_PlayerCallbackMemory
    {
        private readonly Dictionary<ulong, byte> bytes = new();
        public readonly List<string> Trace = new();
        public Action<ulong>? Before32;
        public Action<ulong, uint>? BeforeWrite, AfterWrite;
        public void Seed64(ulong a, ulong value)
        { for (int i = 0; i < 8; i++) bytes[checked(a + (ulong)i)] = unchecked((byte)(value >> (8 * i))); }
        public void Seed32(ulong a, uint value)
        { for (int i = 0; i < 4; i++) bytes[checked(a + (ulong)i)] = unchecked((byte)(value >> (8 * i))); }
        public void Forget(ulong a, int count)
        { for (int i = 0; i < count; i++) bytes.Remove(checked(a + (ulong)i)); }
        public uint Peek32(ulong a)
        { uint value = 0; for (int i = 0; i < 4; i++) value |= (uint)bytes[checked(a + (ulong)i)] << (8 * i); return value; }
        public uint Read32(ulong a) { Trace.Add(R32(a)); Before32?.Invoke(a); return Peek32(a); }
        public ulong Read64(ulong a)
        { Trace.Add(R64(a)); ulong value = 0; for (int i = 0; i < 8; i++) value |= (ulong)bytes[checked(a + (ulong)i)] << (8 * i); return value; }
        public void Write32(ulong a, uint value)
        {
            Trace.Add(W32(a, value)); BeforeWrite?.Invoke(a, value);
            for (int i = 0; i < 4; i++) _ = bytes[checked(a + (ulong)i)];
            Seed32(a, value); AfterWrite?.Invoke(a, value);
        }
    }
}
