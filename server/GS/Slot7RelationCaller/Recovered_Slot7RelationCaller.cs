using System.Buffers.Binary;
using System.Collections.ObjectModel;

namespace Jianxia2.Server.GS.Slot7RelationCaller;

/// <summary>NEW optional diagnostics; never supplies a lookup, relation, hash or packet.
/// Normal-domain observers must not mutate state, reenter, throw or affect control flow.</summary>
public interface INew_Slot7Observer
{
    void Observe(string operation, params object?[] values);
}

/// <summary>NEW external sender boundary. Every normal return code is ignored.</summary>
public delegate int Recovered_Slot7Sender(int ownerLink, ReadOnlySpan<byte> packet);

/// <summary>On-demand owner/global loads, representing source memory reads, not an ACK policy.</summary>
public interface IRecovered_Slot7Route
{
    Recovered_RelationOwner? ReadOwner1a0();
    Recovered_Slot7Sender? ReadSender130b20();
}

public sealed class Recovered_RelationOwner(int link)
{
    public int Link2fc { get; set; } = link;
}

/// <summary>NEW managed entry preserving original 64-byte name storage and raw32 cache.</summary>
public sealed class Recovered_RelationEntry
{
    private readonly byte[] left;
    private readonly byte[] right;
    public ReadOnlyMemory<byte> LeftName => left;
    public ReadOnlyMemory<byte> RightName => right;
    public uint CachedRaw32 { get; set; }

    public Recovered_RelationEntry(ReadOnlySpan<byte> leftName, ReadOnlySpan<byte> rightName, uint cachedRaw32)
    {
        left = New_CopyName64(leftName); right = New_CopyName64(rightName); CachedRaw32 = cachedRaw32;
    }

    private static byte[] New_CopyName64(ReadOnlySpan<byte> input)
    {
        int nul = input.IndexOf((byte)0);
        if (input.Length > 64 || nul is < 0 or > 63)
            throw new ArgumentException("NEW: entry names must have a NUL within at most 64 supplied bytes.");
        byte[] storage = new byte[64]; input.CopyTo(storage); return storage;
    }
}

public sealed class Recovered_RelationRecord(uint keyFieldRaw32, uint defaultRelationRaw32)
{
    public uint KeyField0c { get; set; } = keyFieldRaw32;
    public uint DefaultRelation78 { get; set; } = defaultRelationRaw32;
}

public sealed class Recovered_RelationOverride(uint valueRaw32, long expirySigned64)
{
    public uint Value08 { get; set; } = valueRaw32;
    public long Expiry10 { get; set; } = expirySigned64;
}

/// <summary>Logical exact-byte name table and signed-index pool. A nullable ulong is an
/// opaque pointer identity token, never a wire hash, record key field or dereferenceable address.
/// Host/native identity mapping is explicitly outside this module.</summary>
public sealed class Recovered_RecordStore
{
    private readonly Dictionary<string, int> nameIndex = new(StringComparer.Ordinal);
    public IReadOnlyDictionary<string, int> NameIndex { get; }
    public int PoolLimitSigned32 { get; set; }
    public IReadOnlyList<ulong?> Pool { get; }
    public IReadOnlyDictionary<ulong, Recovered_RelationRecord> Records { get; }

    public Recovered_RecordStore(IEnumerable<(byte[] Name, int PoolIndex)> names,
        int poolLimitSigned32, IReadOnlyList<ulong?> pool,
        IReadOnlyDictionary<ulong, Recovered_RelationRecord> records)
    {
        ArgumentNullException.ThrowIfNull(names);
        ArgumentNullException.ThrowIfNull(pool);
        ArgumentNullException.ThrowIfNull(records);
        foreach (var row in names)
            if (!nameIndex.TryAdd(New_NameKey(row.Name), row.PoolIndex))
                throw new ArgumentException("NEW: name-index contains duplicate NUL-prefix bytes.", nameof(names));
        NameIndex = new ReadOnlyDictionary<string, int>(nameIndex);
        PoolLimitSigned32 = poolLimitSigned32; Pool = pool; Records = records;
    }

    internal bool TryGetIndex(ReadOnlySpan<byte> name, out int index) => nameIndex.TryGetValue(New_NameKey(name), out index);

    // Hex is a collision-free representation of bytes, not a hash or text decoding. Tree
    // topology/descending traversal is deliberately not reconstructed: only exact find is used.
    internal static string New_NameKey(ReadOnlySpan<byte> input)
    {
        int nul = input.IndexOf((byte)0);
        if (nul < 0) throw new ArgumentException("NEW: a readable terminating NUL is required.", nameof(input));
        return Convert.ToHexString(input[..nul]);
    }
}

public sealed class Recovered_RelationState
{
    public long ClockSigned64 { get; set; }
    // uint keys retain the native comparator domain. Logical exact lookup/erase is sufficient.
    public SortedDictionary<uint, Recovered_RelationOverride> Overrides { get; } = new();
}

/// <summary>Logical checker storage. Slot and physical pending storage are deliberately
/// retained here as sentinels: slot7 must never write or drain them.</summary>
public sealed class Recovered_CheckerRelationState
{
    public List<Recovered_RelationEntry> Entries { get; } = new();
    public int Slot { get; set; }
    public int PendingCount { get; set; }
    public byte[] PendingPhysicalBytes { get; set; } = [];
}

/// <summary>0x53159a caller plus real lookup/evaluator/hash/13B encoder. Normal domain:
/// valid stable serial logical state and normally returning external boundaries. No Host,
/// original GS execution, scheduler/transport, identity translation or encoding inference.</summary>
public static class Recovered_Slot7RelationCaller
{
    public const ulong OriginalFunctionAddress = 0x53159a;
    public const int PacketLength = 13;

    public static ulong? ResolveRecordByName(Recovered_RecordStore store, ReadOnlySpan<byte> name,
        INew_Slot7Observer? observer = null)
    {
        ArgumentNullException.ThrowIfNull(store);
        string key = Recovered_RecordStore.New_NameKey(name).ToLowerInvariant();
        observer?.Observe("lookup_name", key);
        if (!store.TryGetIndex(name, out int index))
        {
            observer?.Observe("name_not_found", key); return null;
        }
        observer?.Observe("read_pool_index", index);
        if (index < 0) { observer?.Observe("pool_negative_index"); return null; }
        int limit = store.PoolLimitSigned32;
        observer?.Observe("read_pool_limit", limit);
        if (index >= limit) { observer?.Observe("pool_index_outside"); return null; }
        // NEW managed malformed-storage guard. Original source has no array-length check.
        if (index >= store.Pool.Count) throw new InvalidOperationException("NEW: valid pool index has no physical storage.");
        ulong? record = store.Pool[index]; observer?.Observe("read_pool_item", index, record);
        return record;
    }

    public static uint PairKey(uint left, uint right)
    {
        unchecked
        {
            uint low, high;
            if ((int)left < (int)right) { low = left; high = right; }
            else { low = right; high = left; }
            return (high << 16) + low;
        }
    }

    public static uint EvaluateRelation(Recovered_RecordStore store, Recovered_RelationState state,
        ulong? left, ulong? right, INew_Slot7Observer? observer = null)
    {
        ArgumentNullException.ThrowIfNull(store); ArgumentNullException.ThrowIfNull(state);
        observer?.Observe("evaluate", left, right);
        if (left is null || right is null) { observer?.Observe("evaluator_null", 0); return 0; }
        if (left == right) { observer?.Observe("same_record", 4); return 4; }
        // These are raw fields from concrete record state, not injected relation results.
        uint a = store.Records[left.Value].KeyField0c;
        observer?.Observe("read_record_key", left.Value, a);
        uint b = store.Records[right.Value].KeyField0c;
        observer?.Observe("read_record_key", right.Value, b);
        uint key = PairKey(a, b); observer?.Observe("lookup_override", key);
        if (state.Overrides.TryGetValue(key, out Recovered_RelationOverride? row))
        {
            long expiry = row.Expiry10; observer?.Observe("read_expiry", expiry);
            bool active = expiry == 0;
            if (!active)
            {
                expiry = row.Expiry10; observer?.Observe("reread_expiry", expiry);
                long clock = state.ClockSigned64; observer?.Observe("read_clock", clock);
                active = expiry > clock;
            }
            if (active)
            {
                uint value = row.Value08; observer?.Observe("read_override_value", value); return value;
            }
            state.Overrides.Remove(key); observer?.Observe("erase_override", key);
        }
        uint fallback = store.Records[left.Value].DefaultRelation78;
        observer?.Observe("read_record_default", left.Value, fallback); return fallback;
    }

    public static uint HashNameBytes(ReadOnlySpan<byte> name)
    {
        // NEW managed span termination guard; source strlen loop has no such guard/limit.
        int length = name.IndexOf((byte)0);
        if (length < 0) throw new ArgumentException("NEW: hash input must contain a NUL.", nameof(name));
        unchecked
        {
            uint hash = 0;
            for (int i = 0; i < length; i++)
            {
                uint sum = hash + (uint)((sbyte)name[i] * (i + 1));
                if (sum >= 0x8000000bu) sum -= 0x8000000bu;
                hash = 0u - 17u * sum;
            }
            return hash ^ 0x12345678u;
        }
    }

    /// <summary>Standalone encoder with literal 13B little-endian wire layout.</summary>
    public static byte[] Encode88(uint leftHash, uint rightHash, uint relationRaw32)
    {
        byte[] packet = new byte[PacketLength]; packet[0] = 0x88;
        BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(1, 4), leftHash);
        BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(5, 4), rightHash);
        BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(9, 4), relationRaw32);
        return packet;
    }

    /// <summary>NPC parameter is intentionally absent: source saves it but never reads it.
    /// Route loads are on demand, with no repeated gates at the final send.</summary>
    public static void CheckSlot7(Recovered_CheckerRelationState checker, Recovered_RecordStore store,
        Recovered_RelationState relation, IRecovered_Slot7Route route, INew_Slot7Observer? observer = null)
    {
        ArgumentNullException.ThrowIfNull(checker); ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(relation); ArgumentNullException.ThrowIfNull(route);
        Recovered_RelationOwner? owner = route.ReadOwner1a0(); observer?.Observe("read_owner_gate", owner is not null);
        if (owner is null) { observer?.Observe("return_owner_null"); return; }
        int link = owner.Link2fc; observer?.Observe("read_link_gate", link);
        if (link < 0) { observer?.Observe("return_negative_link"); return; }
        Recovered_Slot7Sender? sender = route.ReadSender130b20(); observer?.Observe("read_sender_gate", sender is not null);
        if (sender is null) { observer?.Observe("return_sender_null"); return; }

        int index = 0; observer?.Observe("read_vector_begin", index);
        while (true)
        {
            int finish = checker.Entries.Count; observer?.Observe("read_vector_end", finish);
            if (index == finish) break;
            Recovered_RelationEntry entry = checker.Entries[index];
            uint cached = entry.CachedRaw32; observer?.Observe("read_cache_gate", index, cached);
            if (unchecked((int)cached) >= 0)
            {
                ulong? left = ResolveRecordByName(store, entry.LeftName.Span, observer);
                ulong? right = ResolveRecordByName(store, entry.RightName.Span, observer);
                uint value = left is not null && right is not null ? EvaluateRelation(store, relation, left, right, observer) : 0;
                if (value == 0) { value = 1; observer?.Observe("normalize_to_one"); }
                cached = entry.CachedRaw32; observer?.Observe("read_cache_compare", index, cached);
                if (cached != value)
                {
                    entry.CachedRaw32 = value; observer?.Observe("write_cache", index, value);
                    // The native caller builds and sends each packet synchronously. These
                    // stores cannot be replaced with a batch or moved past iterator advance.
                    byte[] packet = new byte[PacketLength]; packet[0] = 0x88; observer?.Observe("write_opcode", 136);
                    uint leftHash = HashNameBytes(entry.LeftName.Span);
                    BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(1, 4), leftHash); observer?.Observe("hash_left", index, leftHash);
                    uint rightHash = HashNameBytes(entry.RightName.Span);
                    BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(5, 4), rightHash); observer?.Observe("hash_right", index, rightHash);
                    uint current = entry.CachedRaw32;
                    BinaryPrimitives.WriteUInt32LittleEndian(packet.AsSpan(9, 4), current); observer?.Observe("read_cache_packet", index, current);
                    sender = route.ReadSender130b20(); observer?.Observe("read_sender_send", sender is not null);
                    owner = route.ReadOwner1a0(); observer?.Observe("read_owner_send", owner is not null);
                    link = owner!.Link2fc; observer?.Observe("read_link_send", link);
                    observer?.Observe("send13", index, link, Convert.ToHexString(packet).ToLowerInvariant());
                    int returnCode = sender!(link, packet);
                    observer?.Observe("sender_normal_return", returnCode);
                }
            }
            index++; observer?.Observe("advance_entry", index);
        }
        observer?.Observe("return_slot");
    }
}
