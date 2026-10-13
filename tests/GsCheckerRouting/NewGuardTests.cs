using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.Slot0AttributeCaller;

internal static partial class Program
{
    private sealed class WidthProbe : IRecovered_CheckerRawMemory, IExternal_CheckerRoutingBoundaries
    {
        public readonly List<(int, ulong)> Reads = new();
        public byte Read8(ulong a) { Reads.Add((1, a)); return 0x81; }
        public ushort Read16(ulong a) { Reads.Add((2, a)); return 0x8123; }
        public uint Read32(ulong a) { Reads.Add((4, a)); return 0x81234567; }
        public ulong Read64(ulong a) { Reads.Add((8, a)); return 0x8123456789abcdef; }
        public int DirectSender130b20(ulong s, int l, ReadOnlySpan<byte> p, int n) => throw new Exception("Unexpected direct boundary");
        public void Aoi64844a(ulong c, ulong npc, Span<byte> p, int n, int b) => throw new Exception("Unexpected AOI boundary");
    }
    private static void SelfTests()
    {
        int checks = 0;
        void Check(bool b, string m) { Require(b, m); checks++; }
        void Throws<T>(Action a) where T : Exception
        {
            bool thrown = false; try { a(); } catch (T) { thrown = true; }
            Check(thrown, "Expected managed guard " + typeof(T).Name);
        }
        var probe = new WidthProbe(); var routing = new Recovered_CheckerRoutingSource(probe, probe);
        var bridge = new Recovered_Slot0RawMemoryAdapter(probe);
        Check(bridge.ReadByte(0x101) == 0x81, "slot0 BYTE bridge preserves raw");
        Check(bridge.ReadUInt32(0x201) == 0x81234567, "slot0 DWORD bridge preserves raw");
        Check(bridge.ReadUInt64(0x301) == 0x8123456789abcdef, "slot0 QWORD bridge preserves raw");
        Check(probe.Reads.SequenceEqual(new (int, ulong)[] { (1, 0x101), (4, 0x201), (8, 0x301) }), "single exact-width forwards, no snapshot");
        probe.Reads.Clear();
        // Both actual old caller entrypoints keep native null-NPC return ahead of view checks.
        routing.Recovered_RunSlot9(Array.Empty<byte>(), null);
        Recovered_Slot0AttributeCaller.Recovered_Run(Array.Empty<byte>(), 0, bridge);
        Check(probe.Reads.Count == 0, "null NPC bridge paths perform no source access");
        Throws<ArgumentNullException>(() => new Recovered_Slot0RawMemoryAdapter(null!));
        Throws<ArgumentNullException>(() => new Recovered_CheckerRoutingSource(null!, probe));
        Throws<ArgumentNullException>(() => new Recovered_CheckerRoutingSource(probe, null!));
        Throws<ArgumentOutOfRangeException>(() => new Recovered_CheckerNpc(0));
        Throws<ArgumentException>(() => routing.Recovered_ReadCheckerOwnerLink(new byte[447]));
        Throws<ArgumentException>(() => routing.Recovered_ResolveCheckerNpc(new byte[449]));
        var npc = new Recovered_CheckerNpc(0x1000);
        Throws<ArgumentException>(() => routing.Recovered_BuildAndRoute34(0, npc, 0, CheckerDrainRoute.Self, Array.Empty<byte>()));
        Throws<ArgumentException>(() => routing.Recovered_BuildAndRoute34(0, npc, 6, CheckerDrainRoute.Self, new byte[24]));
        Throws<ArgumentException>(() => routing.Recovered_BuildAndRoute34(0, npc, 1, CheckerDrainRoute.Self, new byte[8]));
        Throws<ArgumentOutOfRangeException>(() => routing.Recovered_BuildAndRoute34(0, npc, 1, (CheckerDrainRoute)99, new byte[4]));
        Throws<ArgumentNullException>(() => routing.Recovered_BuildAndRoute34(0, null!, 1, CheckerDrainRoute.Self, new byte[4]));
        Check(probe.Reads.Count == 0, "NEW malformed argument guards precede object loads");
        Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new { result = "PASS", checks, scope = "NEW managed guards and exact-width slot0 raw-provider bridge; not native abnormal-memory equivalence" }));
    }
}
