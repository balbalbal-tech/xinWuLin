using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.PlayerTaskSetter;
using Jianxia2.Server.GS.WorldSetFrameNotifier;

internal static class Program
{
    const ulong Got = 0x1e8e4c8;
    static int pass, fail;
    static void Main()
    {
        Test("golden fresh frame ignores caller arguments", () => {
            var f = Normal(); new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(ulong.MaxValue, -123, 0xaabbccdd);
            f.Complete(); Eq(f.Packet, Convert.FromHexString("6044332211")); Check(f.Link == -123 && f.Target == 0x222);
        });
        foreach (uint frame in new uint[] { 0, 1, 0x80000000, uint.MaxValue })
        foreach (int link in new[] { 0, -1, int.MinValue, int.MaxValue })
            Test($"raw frame {frame:x8} link {link}", () => {
                var f = Normal(frame); new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, link, ~frame);
                f.Complete(); Eq(f.Packet, new byte[] { 0x60, unchecked((byte)frame), unchecked((byte)(frame >> 8)), unchecked((byte)(frame >> 16)), unchecked((byte)(frame >> 24)) }); Check(f.Link == link);
            });
        Test("first zero still reads frame and skips second read", () => {
            var f = new Fixture(new[] { R64(Got, 0x1000), R32(0x101c, 7), R64(Got, 0x2000), R64(0x132b20, 0) });
            new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, -1, 99); f.Complete(); Check(f.Packet.Length == 0);
        });
        Test("second zero invokes mandatory target and propagates", () => {
            var f = Normal(target: 0); f.ThrowAt = 6;
            Throws<Sentinel>(() => new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, 0, 0));
            f.Complete(); Check(f.Target == 0 && f.Observed.Count == 7); Eq(f.Packet, Convert.FromHexString("6044332211"));
        });
        Test("frame captured before sender mutation", () => {
            var f = Normal(); f.OnEvent = i => { if (i == 3) f.ChangedFrame = 0xaabbccdd; };
            new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, 3, 9); f.Complete();
            Check(f.ChangedFrame == 0xaabbccdd); Eq(f.Packet, Convert.FromHexString("6044332211"));
        });
        for (int i = 0; i < 7; i++)
        {
            int at = i;
            Test($"exception exact prefix {at}", () => {
                var f = Normal(); f.ThrowAt = at;
                Throws<Sentinel>(() => new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, -1, 0));
                Check(f.Observed.Count == at + 1 && f.Effects == at + 1 && f.Writes == 0);
                Check(f.Remaining == 6 - at);
                Check(f.Packet.Length == (at == 6 ? 5 : 0));
            });
        }
        Test("unknown required memory cannot synthesize zero", () => {
            var f = new Fixture(Array.Empty<Step>());
            Throws<InvalidOperationException>(() => new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, 0, 0)); Check(f.Observed.Count == 1);
        });
        Test("NEW checked frame address overflow", () => {
            var f = new Fixture(new[] { R64(Got, ulong.MaxValue) });
            Throws<OverflowException>(() => new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, 0, 0)); f.Complete();
        });
        Test("NEW checked sender address overflow", () => {
            var f = new Fixture(new[] { R64(Got, 0), R32(0x1c, 0), R64(Got, ulong.MaxValue) });
            Throws<OverflowException>(() => new Recovered_WorldSetFrameNotifier(f, f).Notify64e55c(0, 0, 0)); f.Complete();
        });
        Test("NEW constructor memory guard", () => Throws<ArgumentNullException>(() => new Recovered_WorldSetFrameNotifier(null!, Normal())));
        Test("NEW constructor sender guard", () => Throws<ArgumentNullException>(() => new Recovered_WorldSetFrameNotifier(Normal(), null!)));
        Console.WriteLine($"{(fail == 0 ? "PASS" : "FAIL")} native60 standalone {pass}/{pass + fail}"); Environment.ExitCode = fail == 0 ? 0 : 1;
    }
    static Fixture Normal(uint frame = 0x11223344, ulong target = 0x222) => new(new[] {
        R64(Got, 0x1000), R32(0x101c, frame), R64(Got, 0x2000), R64(0x132b20, 0x111),
        R64(Got, 0x3000), R64(0x133b20, target), new Step("invoke", target, 0) });
    static Step R64(ulong a, ulong v) => new("r64", a, v);
    static Step R32(ulong a, uint v) => new("r32", a, v);
    static void Test(string name, Action a) { try { a(); pass++; Console.WriteLine("PASS " + name); } catch (Exception e) { fail++; Console.WriteLine("FAIL " + name + ": " + e.GetType().Name + " " + e.Message); } }
    static void Check(bool ok) { if (!ok) throw new Exception("assertion failed"); }
    static void Eq(byte[] a, byte[] b) { if (!a.SequenceEqual(b)) throw new Exception("packet mismatch " + Convert.ToHexString(a)); }
    static void Throws<T>(Action a) where T : Exception { try { a(); } catch (T) { return; } throw new Exception("expected " + typeof(T).Name); }
    internal sealed class Sentinel : Exception { }
    internal sealed record Step(string Kind, ulong Address, ulong Value);
    internal sealed class Fixture(IEnumerable<Step> steps) : IExternal_PlayerCallbackMemory, IExternal_PlayerTaskNativeSender
    {
        readonly Queue<Step> expected = new(steps);
        public List<string> Observed { get; } = new();
        public int ThrowAt = -1, Effects, Writes, Link;
        public ulong Target;
        public uint ChangedFrame;
        public byte[] Packet = Array.Empty<byte>();
        public Action<int>? OnEvent;
        public int Remaining => expected.Count;
        ulong Event(string kind, ulong a)
        {
            int index = Observed.Count; Observed.Add($"{kind}:{a:x}");
            if (!expected.TryDequeue(out var s) || s.Kind != kind || s.Address != a) throw new InvalidOperationException("unexpected " + Observed[^1]);
            Effects++; OnEvent?.Invoke(index);
            if (index == ThrowAt) throw new Sentinel();
            return s.Value;
        }
        public uint Read32(ulong address) => checked((uint)Event("r32", address));
        public ulong Read64(ulong address) => Event("r64", address);
        public void Write32(ulong address, uint value) { Writes++; throw new InvalidOperationException("unexpected write"); }
        public void Invoke(ulong capturedSender, int recipient, ReadOnlySpan<byte> nativePacket)
        {
            Target = capturedSender; Link = recipient; Packet = nativePacket.ToArray(); Event("invoke", capturedSender);
        }
        public void Complete() => Check(expected.Count == 0 && Writes == 0);
    }
}
