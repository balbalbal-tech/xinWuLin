using System.Buffers.Binary;

namespace Jianxia2.Server.GS.GlobalMissionArray;

/// <summary>Constructed KMissionArray&lt;KMission,50&gt; owner. Only the never-opened
/// 6eeb1e branch is supported. No Lua registration or Host scheduling is implied.</summary>
public sealed class Recovered_GlobalMissionArray
{
    private readonly byte[] storage = new byte[0xb30];
    private readonly IndexChain free = new();
    private readonly IndexChain active = new();
    private bool unsupportedOpenRequested;

    public Recovered_GlobalMissionArray()
    {
        // 6e52de, 6e52f2. Index arrays are separately owned allocations.
        BinaryPrimitives.WriteInt64LittleEndian(storage.AsSpan(0x10), 49);
        BinaryPrimitives.WriteInt64LittleEndian(storage.AsSpan(8), 49);
        for (int i = 49; i > 0; --i) free.InsertAt6e4286(i);
        // Explicit source clear ranges, not a claim that the entire B30 object is zero.
        storage.AsSpan(0x18, 0x190).Clear();
        storage.AsSpan(0x1a8, 8).Clear();
        storage.AsSpan(0x1d0, 0x190).Clear();
        storage.AsSpan(0x360, 0x7d0).Clear();
    }

    public int ActiveCountAt6ef0ce() => unchecked(
        BinaryPrimitives.ReadInt32LittleEndian(storage.AsSpan(8)) -
        BinaryPrimitives.ReadInt32LittleEndian(storage.AsSpan(0x10)));

    public int RunNeverOpenedAt6eeb1e()
    {
        if (unsupportedOpenRequested)
            throw new InvalidOperationException("NEW qualification: an unsupported Open was requested on this owner.");
        int count = ActiveCountAt6ef0ce();
        if (count == 0) return 0;
        throw new NotSupportedException("Active mission construction, binding, scripts and timers are mandatory and unavailable.");
    }

    /// <summary>NEW explicit boundary, not an implementation of the Lua wrapper.
    /// A rejected valid Open permanently disqualifies this owner from the limited runner,
    /// preventing a caller from swallowing the error and treating the service as empty.</summary>
    public void RequestOpenUnsupported(int missionId)
    {
        if (missionId < 0) throw new ArgumentOutOfRangeException(nameof(missionId));
        unsupportedOpenRequested = true;
        throw new NotSupportedException("OpenGlbMission requires E869D4 / 7DF3E8 / 7DF4B6 / mission script loading.");
    }

    public int ReadFreeSuccessor(int index) => free.NextAt4f23c2(index);
    public int ReadActiveSuccessor(int index) => active.NextAt4f23c2(index);
    public int FreeChainCount => free.Count;
    public int ActiveChainCount => active.Count;

    public byte ReadConstructedByte(int offset)
    {
        // Only proved constructor writes are readable. Vtable/list pointers remain opaque.
        if (!(offset >= 8 && offset < 0x1b0 || offset >= 0x1d0 && offset < 0xb30))
            throw new ArgumentOutOfRangeException(nameof(offset), "Unmodelled constructor byte.");
        return storage[offset];
    }

    // Not KNode: native nodes are two int32 links, zero is the sentinel.
    private sealed class IndexChain
    {
        private readonly int[] next = new int[50];
        private readonly int[] previous = new int[50];
        public int Count { get; private set; }
        public int NextAt4f23c2(int index) => index >= 0 && index < 50 ? next[index] : 0;
        public void InsertAt6e4286(int index)
        {
            if (index <= 0 || index >= 50 || previous[index] != 0 || next[index] != 0)
                throw new InvalidOperationException("NEW checked index-list construction domain.");
            previous[index] = previous[0];
            next[previous[0]] = index;
            previous[0] = index;
            next[index] = 0;
            ++Count;
        }
    }
}
