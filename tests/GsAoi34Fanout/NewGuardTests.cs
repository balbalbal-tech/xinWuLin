using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS.Aoi34Fanout;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.InplaceAttributeCallers;

internal static partial class Program
{
    private sealed class Arena : IRecovered_CheckerRawMemory, IExternal_CheckerRoutingBoundaries
    {
        public const ulong Npc = 0x100000, Global = 0x200000, Function = 0x500000,
            Vtable = 0x700000, WorldSet = 0x710000, Worlds = 0x720000, Regions = 0x800000;
        public readonly Dictionary<ulong, byte> Bytes = new();
        public readonly List<(ulong Address, int Width)> Reads = new();
        public readonly List<(ulong Sender, int Link, int Length, string Packet)> Sends = new();
        public readonly byte[] Packet = [0x34, 12, 0, 0, 0, 0x78, 0x56, 0x34, 0x12, 0x91, 1, 2, 3];
        public Action<Arena, int>? AfterSend;
        public Func<ulong, int, ulong, ulong>? AfterRead;
        public bool EnforceBufferIdentity = true;
        public bool SenderThrows;
        public int SenderReturn = -9;
        public readonly Dictionary<(ulong, int), int> ReadCounts = new();
        private ulong nextNode = 0xa00000;
        public Arena()
        {
            U64(Npc, Vtable); U64(Vtable + 0x10, Recovered_Aoi34Fanout.ConstructedNpcKindTarget);
            U32(Npc + 8, 0x12345678); U32(Npc + 0x74, 0); U32(Npc + 0x7c, 0);
            U64(Recovered_Aoi34Fanout.GlobalVariableGot, Global);
            U64(Recovered_Aoi34Fanout.GlobalFunctionGot, Function);
            U64(Recovered_Aoi34Fanout.SubWorldSetGot, WorldSet); U64(WorldSet, Worlds);
            U64(Worlds + 0x18, Regions); U64(Function + 0x2c90, 0);
            U64(Global + 0x130b20, 0xc00000);
            Pool(Global + 0x12a9e0, 0xb00000, []);
            Pool(Global + 0x12a9e8, 0xb10000, []);
            Pool(Global + 0x1307a8, 0xb20000, []);
            Region(0); Region(1);
        }
        public void U32(ulong a, uint v) { for (int i = 0; i < 4; i++) Bytes[a + (ulong)i] = unchecked((byte)(v >> (8 * i))); }
        public void U64(ulong a, ulong v) { for (int i = 0; i < 8; i++) Bytes[a + (ulong)i] = unchecked((byte)(v >> (8 * i))); }
        public void Pool(ulong globalField, ulong pool, ulong[] entries)
        {
            U64(globalField, pool); U64(pool, pool + 0x100); U32(pool + 8, checked((uint)entries.Length));
            for (int i = 0; i < entries.Length; i++) U64(pool + 0x100 + (ulong)i * 8, entries[i]);
        }
        public void Players(params (int NpcIndex, int Link, uint Flags)[] values)
        {
            var pointers = new ulong[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                ulong p = 0x1000000 + (ulong)i * 0x100000; pointers[i] = p;
                U32(p + 0x178, unchecked((uint)values[i].NpcIndex));
                U32(p + 0x2fc, unchecked((uint)values[i].Link)); U32(p + 0x8720c, values[i].Flags);
            }
            Pool(Global + 0x12a9e0, 0xb00000, pointers);
            Pool(Global + 0x12a9e8, 0xb10000, [Npc, Npc + 0x1000]);
        }
        public void Secondary(params (int Link, uint Active)[] values)
        {
            var pointers = new ulong[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                ulong p = 0x2000000 + (ulong)i * 0x1000; pointers[i] = p;
                U32(p + 0x150, unchecked((uint)values[i].Link)); U32(p + 0x198, values[i].Active);
            }
            Pool(Global + 0x1307a8, 0xb20000, pointers);
        }
        public void Region(int index)
        {
            ulong p = Regions + (ulong)index * 0x1f88;
            for (int k = 0; k < 8; k++) U32(p + 0x128 + (ulong)k * 4, uint.MaxValue);
            Chain(index, false, []); Chain(index, true, []);
        }
        public ulong[] Chain(int region, bool secondary, int[] indexes)
        {
            ulong head = Regions + (ulong)region * 0x1f88 + (secondary ? 0xf8UL : 0xc8UL);
            ulong[] nodes = new ulong[indexes.Length + 1];
            for (int i = 0; i < nodes.Length; i++) { nodes[i] = nextNode; nextNode += 0x40; }
            U64(head + 8, nodes[0]);
            for (int i = 0; i < indexes.Length; i++)
            { U64(nodes[i] + 8, nodes[i + 1]); U32(nodes[i] + 0x18, unchecked((uint)indexes[i])); }
            U64(nodes[^1] + 8, 0); return nodes;
        }
        private ulong Read(ulong a, int width)
        {
            Reads.Add((a, width)); var key = (a, width);
            ReadCounts.TryGetValue(key, out int count); ReadCounts[key] = count + 1;
            ulong value = 0;
            for (int i = 0; i < width; i++)
            {
                if (!Bytes.TryGetValue(checked(a + (ulong)i), out byte b)) throw new FixtureFault("NEW_UNMAPPED_READ");
                value |= (ulong)b << (8 * i);
            }
            return AfterRead is null ? value : AfterRead(a, count + 1, value);
        }
        public byte Read8(ulong a) => checked((byte)Read(a, 1));
        public ushort Read16(ulong a) => checked((ushort)Read(a, 2));
        public uint Read32(ulong a) => checked((uint)Read(a, 4));
        public ulong Read64(ulong a) => Read(a, 8);
        public int DirectSender130b20(ulong sender, int link, ReadOnlySpan<byte> packet, int length)
        {
            if (EnforceBufferIdentity)
                Require(Unsafe.AreSame(ref MemoryMarshal.GetReference(packet), ref MemoryMarshal.GetArrayDataReference(Packet)), "sender must borrow original array");
            Sends.Add((sender, link, length, Hex(packet)));
            AfterSend?.Invoke(this, Sends.Count);
            if (SenderThrows) throw new FixtureFault("NEW_BOUNDARY_THROW");
            return SenderReturn;
        }
        public void Aoi64844a(ulong command, ulong npc, Span<byte> packet, int length, int budget)
            => throw new InvalidOperationException("unexpected whole AOI external call");
        public void Run(int budget = 100, int? length = null)
            => new Recovered_Aoi34Fanout(this, this, Function).Recovered_FanoutConstructedNpc64844a(0xdead, Npc, Packet, length ?? Packet.Length, budget);
    }

    private static void SelfTests()
    {
        int count = 0;
        void Check(string name, Action action) { action(); count++; Console.WriteLine("PASS " + name); }
        static void Rejection(Action action, string code)
        {
            try { action(); throw new InvalidOperationException("missing rejection " + code); }
            catch (New_Aoi34DomainException e) { Require(e.Code == code, "different domain rejection: " + e.Code); }
        }
        Check("null source then packet; present empty is NEW", () => {
            Arena a = new(); var k = new Recovered_Aoi34Fanout(a, a, Arena.Function);
            k.Recovered_FanoutConstructedNpc64844a(0, 0, (byte[]?)null, -1, -1);
            k.Recovered_FanoutConstructedNpc64844a(0, Arena.Npc, (byte[]?)null, -1, -1);
            Require(a.Reads.Count == 0, "null early path reads");
            Rejection(() => k.Recovered_FanoutConstructedNpc64844a(0, Arena.Npc, Array.Empty<byte>(), 0, 1), "NEW_EMPTY_PRESENT_PACKET");
        });
        Check("empty dual sentinel lists and all eight neighbor reads", () => {
            Arena a = new(); a.Run(); Require(a.Reads.Count == 29 && a.Sends.Count == 0, "empty raw read count");
            Require(a.ReadCounts[(Arena.Regions + 0xd0, 8)] == 2, "head repeated reads");
        });
        Check("non-KNpc virtual target is NEW after two reads", () => {
            Arena a = new(); a.U64(Arena.Vtable + 0x10, 0x4b9eaa);
            Rejection(() => a.Run(), "NEW_UNSUPPORTED_SOURCE_VIRTUAL_TARGET"); Require(a.Reads.Count == 2, "virtual guard prefix");
        });
        Check("negative region returns after saved world and region", () => {
            Arena a = new(); a.U32(Arena.Npc + 0x7c, uint.MaxValue); a.Run(); Require(a.Reads.Count == 4, "negative region prefix");
        });
        Check("signed negative world is arithmetic, no fabricated bounds gate", () => {
            Arena a = new(); a.U32(Arena.Npc + 0x74, uint.MaxValue); a.U64(Arena.WorldSet, Arena.Worlds + 0xc70); a.Run(); Require(a.Reads.Count == 29, "negative world mapped");
        });
        Check("filtered players consume budget; secondary still gets head", () => {
            Arena a = new(); a.Players((1, -8, 0), (1, 55, 4), (1, 66, 0)); a.Secondary((77, 1));
            ulong[] nodes = a.Chain(0, false, [0, 1, 2]); a.Chain(0, true, [0]); a.U32(Arena.Regions + 0x128, 1);
            a.Run(2); Require(a.Sends.Count == 0, "filters budget");
            Require(!a.Reads.Contains((0x1000000 + 0x8720c, 4)), "negative link read flags");
            Require(a.Reads.Contains((nodes[1] + 8, 8)), "exhausted body Next missing");
            Require(a.Reads.Contains((Arena.Regions + 0x1f88 + 0x100, 8)), "neighbor second head missing");
            Require(!a.Reads.Contains((nodes[2] + 0x18, 4)), "exhausted body ran");
        });
        Check("self negative link and self flag4 exceptions use identity", () => {
            Arena a = new(); a.Players((0, -8, 4), (0, 55, 4), (1, 66, 4)); a.Chain(0, false, [0, 1, 2]); a.Run();
            Require(a.Sends.Select(x => x.Link).SequenceEqual([-8, 55]), "self exception changed");
        });
        Check("secondary gates short circuit; no modifiers", () => {
            Arena a = new(); a.Secondary((-1, 1), (77, 0), (88, 0xffffffff)); a.Chain(0, true, [0, 1, 2]); a.Run();
            Require(a.Sends.Count == 1 && a.Sends[0].Link == 88, "secondary gate");
            Require(!a.Reads.Contains((0x2000000 + 0x198, 4)), "secondary negative active read");
            Require(!a.Reads.Contains((Recovered_Aoi34Fanout.GlobalFunctionGot, 8)), "secondary modifier read");
        });
        Check("zero and negative budget still traverse heads and neighbors", () => {
            foreach (int budget in new[] { 0, -1 }) { Arena a = new(); a.Players((1, 7, 0)); a.Chain(0, false, [0]); a.U32(Arena.Regions + 0x128, 1); a.Run(budget);
                Require(a.Sends.Count == 0 && a.Reads.Contains((Arena.Regions + 0x1f88 + 0xd0, 8)), "budget top-level premature return"); }
        });
        Check("all eight duplicate neighbors revisit region; sender return ignored", () => {
            Arena a = new(); a.Players((1, 7, 0)); a.Chain(0, false, [0]);
            for (int i = 0; i < 8; i++) a.U32(Arena.Regions + 0x128 + (ulong)i * 4, 0);
            a.Run(); Require(a.Sends.Count == 9, "duplicates or sender return altered traversal");
            Require(a.ReadCounts[(Arena.Function + 0x2c90, 8)] == 9, "per-recipient method reread");
        });
        Check("sender reload and post-capture link reread; fixed original length", () => {
            Arena a = new(); a.Players((1, 7, 0), (1, 8, 0)); a.Chain(0, false, [0, 1]);
            a.AfterRead = (addr, nth, value) => addr == Arena.Global + 0x130b20 ? value + (ulong)nth : addr == 0x1000000 + 0x2fc && nth == 2 ? 99 : value;
            a.Run(length: -123); Require(a.Sends[0].Link == 99 && a.Sends[0].Length == -123, "link or original signed length");
            Require(a.Sends[0].Sender != a.Sends[1].Sender, "sender was cached");
        });
        Check("null method reads no adjustment; null NPC lookup is not dereferenced", () => {
            Arena a = new(); a.Players((-1, 7, 0)); a.Chain(0, false, [0]); a.Run(); Require(a.Sends.Count == 1, "nullable receiver pool changed source");
            Require(!a.Reads.Contains((Arena.Function + 0x2c98, 8)), "null method reads adjustment");
        });
        Check("invalid player pool result faults at original dereference, no skip", () => {
            Arena a = new(); a.Chain(0, false, [0]);
            try { a.Run(); throw new InvalidOperationException("invalid pool silently skipped"); }
            catch (FixtureFault) { Require(a.Reads[^1] == (0x178UL, 4), "invalid player fault target"); }
        });
        Check("invalid secondary pool result faults at original dereference", () => {
            Arena a = new(); a.Chain(0, true, [-1]);
            try { a.Run(); throw new InvalidOperationException("invalid secondary silently skipped"); }
            catch (FixtureFault) { Require(a.Reads[^1] == (0x150UL, 4), "invalid secondary fault target"); }
        });
        Check("nonnull modifier NEW rejects mid-fanout and preserves sent prefix", () => {
            Arena a = new(); a.Players((1, 7, 0), (1, 8, 0)); ulong[] n = a.Chain(0, false, [0, 1]);
            a.AfterSend = (x, nth) => x.U64(Arena.Function + 0x2c90, 0x64a6a0);
            Rejection(() => a.Run(), "NEW_NON_NULL_MODIFIER34"); Require(a.Sends.Count == 1, "prefix not preserved");
            Require(a.Reads[^1] == (Arena.Function + 0x2c90, 8) && a.ReadCounts[(n[1] + 8, 8)] == 1, "rejected recipient advanced");
        });
        Check("changed declared constructor owner rejects before table read", () => {
            Arena a = new(); a.Players((1, 7, 0)); a.Chain(0, false, [0]); a.U64(Recovered_Aoi34Fanout.GlobalFunctionGot, Arena.Function + 0x1000);
            Rejection(() => a.Run(), "NEW_CONSTRUCTOR_OWNER_CHANGED"); Require(a.Sends.Count == 0, "changed owner sent");
        });
        Check("different opcode rejects; packet reread detects later opcode mutation", () => {
            Arena a = new(); a.Packet[0] = 0x25; Rejection(() => a.Run(), "NEW_UNSUPPORTED_OPCODE"); Require(a.Reads.Count == 0, "initial NEW guard reads");
            a = new(); a.Players((1, 7, 0), (1, 8, 0)); a.Chain(0, false, [0, 1]); a.AfterSend = (x, nth) => x.Packet[0] = 0x25;
            Rejection(() => a.Run(), "NEW_UNSUPPORTED_OPCODE"); Require(a.Sends.Count == 1, "opcode reread prefix");
        });
        Check("sender exception propagates without next or cleanup", () => {
            Arena a = new(); a.Players((1, 7, 0)); ulong[] n = a.Chain(0, false, [0]); a.SenderThrows = true;
            try { a.Run(); throw new InvalidOperationException("sender exception swallowed"); }
            catch (FixtureFault) { Require(a.Sends.Count == 1 && a.ReadCounts[(n[0] + 8, 8)] == 1, "sender exception advanced traversal"); }
        });
        Check("real routing builder composes into raw fanout and same sender interface", () => {
            Arena a = new(); a.Players((1, 7, 0)); a.Chain(0, false, [0]); a.EnforceBufferIdentity = false;
            New_Aoi34RoutingAdapter adapter = new(a, a, Arena.Function);
            Recovered_CheckerRoutingSource routing = new(a, adapter);
            routing.Recovered_BuildAndRoute34(0xbeef, new Recovered_CheckerNpc(Arena.Npc), 1, CheckerDrainRoute.Aoi, [0x91, 1, 2, 3]);
            Require(a.Sends.Count == 1 && a.Sends[0].Packet == Hex(a.Packet), "builder/fanout output");
        });
        Console.WriteLine($"PASS {count} NEW/domain and raw-arena focused cases; scripted mutation cases are observation probes, not concurrency guarantees.");
    }
}
