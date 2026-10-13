using System.Buffers.Binary;
using Jianxia2.Server.GS.Slot0AttributeCaller;

internal static partial class Program
{
    private static int guardCases;
    private sealed class GuardMemory : IRecovered_Slot0Memory
    {
        internal const ulong N = 0x100000, P = 0x200000, G = 0x300000, M = 0x400000, A = 0x500000;
        public readonly Dictionary<(ulong, int), ulong> Values = new();
        public readonly List<(ulong Address, int Width)> Reads = new();
        public Func<ulong, int, ulong, ulong>? Filter;
        public bool ThrowOnRead;
        public GuardMemory(bool owner = true)
        {
            Values[(N + 0x138, 4)] = owner ? 0x200ul : 0;
            Values[(0x1e8e4c8, 8)] = G; Values[(G + 0x12a9e0, 8)] = M;
            Values[(M + 8, 4)] = 1; Values[(M, 8)] = A; Values[(A, 8)] = P;
        }
        private ulong Read(ulong address, int width)
        {
            Reads.Add((address, width));
            if (ThrowOnRead) throw new Exception("unexpected source read");
            ulong value = Values.GetValueOrDefault((address, width));
            return Filter is null ? value : Filter(address, width, value);
        }
        public byte ReadByte(ulong address) => checked((byte)Read(address, 1));
        public uint ReadUInt32(ulong address) => checked((uint)Read(address, 4));
        public ulong ReadUInt64(ulong address) => Read(address, 8);
    }
    private static byte[] FreshChecker(byte count = 0)
    {
        byte[] checker = new byte[448];
        for (int i = 0; i < checker.Length; i++) checker[i] = unchecked((byte)(i * 53 + 17));
        checker.AsSpan(0x17c, 36).Clear(); checker[0x1bc] = count; return checker;
    }
    private static void Throws<T>(Action action, string context) where T : Exception
    {
        Exception? actual = null; try { action(); } catch (Exception error) { actual = error; }
        Assert(actual?.GetType() == typeof(T), context + ": expected " + typeof(T).Name + ", got " + actual?.GetType().Name);
    }
    private static void NewGuardTests()
    {
        // Native null N short-circuits even NEW managed argument requirements.
        Recovered_Slot0AttributeCaller.Recovered_Run(Span<byte>.Empty, 0, null); guardCases++;
        byte[] nullChecker = FreshChecker(255); byte[] nullBefore = (byte[])nullChecker.Clone();
        GuardMemory noReads = new() { ThrowOnRead = true };
        Recovered_Slot0AttributeCaller.Recovered_Run(nullChecker, 0, noReads);
        Assert(noReads.Reads.Count == 0 && nullChecker.SequenceEqual(nullBefore), "null N ignores source and invalid count"); guardCases++;
        foreach (int length in new[] { 0, 447, 449 })
        {
            byte[] checker = new byte[length]; byte[] before = (byte[])checker.Clone();
            GuardMemory memory = new() { ThrowOnRead = true };
            Throws<ArgumentException>(() => Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, memory), "NEW shape " + length);
            Assert(memory.Reads.Count == 0 && checker.SequenceEqual(before), "shape no reads/writes"); guardCases++;
        }
        foreach (byte count in new byte[] { 6, 127, 128, 255 })
        {
            byte[] checker = FreshChecker(count); byte[] before = (byte[])checker.Clone(); GuardMemory memory = new() { ThrowOnRead = true };
            Throws<InvalidOperationException>(() => Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, memory), "NEW count " + count);
            Assert(memory.Reads.Count == 0 && checker.SequenceEqual(before), "count no reads/writes"); guardCases++;
        }
        {
            byte[] checker = FreshChecker(); byte[] before = (byte[])checker.Clone();
            Throws<ArgumentNullException>(() => Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, null), "NEW null port");
            Assert(checker.SequenceEqual(before), "null port no writes"); guardCases++;
        }
        {
            byte[] checker = FreshChecker(); byte[] expected = (byte[])checker.Clone(); GuardMemory memory = new(false);
            memory.Values[(GuardMemory.N + 0x1c0 + 4 * 0x2d, 4)] = 1;
            memory.Values[(GuardMemory.N + 0x1c0 + 4 * 0x67, 4)] = 2;
            BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x17e), 1);
            BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x182), 2);
            BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x1a8), 0x1f);
            BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x1aa), 1);
            BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x1ac), 0x20);
            BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(0x1ae), 2); expected[0x1bc] = 2;
            Throws<InvalidOperationException>(() => Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, memory), "NEW owner lazy guard");
            Assert(checker.SequenceEqual(expected), "owner null preserves exact two-append prefix and all unused bytes");
            Assert(memory.Reads[^1] == (GuardMemory.N + 0x1c0 + 4 * 0xa0, 4), "owner null faults at index7 after index8 reads"); guardCases++;
        }
        {
            byte[] checker = FreshChecker(5); byte[] before = (byte[])checker.Clone(); GuardMemory memory = new(false);
            memory.Values[(GuardMemory.N + 0x1c0 + 4 * 0x2d, 4)] = 1;
            Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, memory);
            Assert(checker.SequenceEqual(before), "null owner count5 early rejection untouched");
            Assert(memory.Reads[^1] == (GuardMemory.N + 0x1c0 + 4 * 0x2d, 4), "null owner reads through differing index1 before helper refusal"); guardCases++;
        }
        {
            byte[] checker = FreshChecker(); GuardMemory memory = new(); int flags = 0;
            memory.Filter = (address, width, value) => address == GuardMemory.N + 0x138 ? (++flags == 1 ? 0x200ul : 0) : value;
            Throws<InvalidOperationException>(() => Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, memory), "inner flag disables owner");
            Assert(flags == 2 && !memory.Reads.Contains((0x1e8e4c8, 8)), "independent second flag stops only owner resolver"); guardCases++;
        }
        {
            byte[] checker = FreshChecker(); byte[] before = (byte[])checker.Clone(); GuardMemory memory = new(); int pointerReads = 0;
            memory.Filter = (address, width, value) => address == GuardMemory.P + 0x92aa0 ? (++pointerReads == 1 ? 0x600000ul : 0) : value;
            Throws<InvalidOperationException>(() => Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, memory), "NEW unstable VIP null guard");
            Assert(pointerReads == 2 && checker.SequenceEqual(before), "VIP second pointer is separately read and null guard adds no source writes"); guardCases++;
        }
        {
            byte[] checker = FreshChecker(4); GuardMemory memory = new();
            memory.Values[(GuardMemory.N + 0x1c0 + 4 * 0x2d, 4)] = 7;
            Recovered_Slot0AttributeCaller.Recovered_Run(checker, GuardMemory.N, memory);
            Assert(checker[0x1bc] == 5 && BinaryPrimitives.ReadUInt16LittleEndian(checker.AsSpan(0x1ba)) == 7, "count4 accepts scalar fifth pair");
            Assert(memory.Reads.Count(x => x == (GuardMemory.P + 0x92aa0, 8)) == 2, "after reaching count5 still checks remaining equal stages including two independent VIP calls"); guardCases++;
        }
    }
}
