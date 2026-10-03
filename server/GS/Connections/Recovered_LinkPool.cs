namespace Jianxia2.Server.GS;

// These are NEW managed names/types. No exact original pool/record symbol was recovered.
public readonly record struct Recovered_LinkHandle(Guid NewPoolIdentity, int RawLinkId, ulong NewGeneration);
public readonly record struct Recovered_LinkSnapshot(Recovered_LinkHandle Handle, int RawStateAt0x60,
    int RawPlayerIndexAt0x5c, uint RawValueAt0x48, int RawValueAt0x4c);
public enum Recovered_LinkResult
{
    Success, InvalidCapacity, Uninitialized, NullConnection, DuplicateConnection,
    PoolFull, GenerationExhausted, InvalidHandle, InvalidRawState, InvalidPlayerIndex
}

/// <summary>
/// Only the statically proven dense-index allocator and a subset of link-record
/// storage. Not a socket manager, GS login, player attach, authentication or the
/// native disconnect routine. Every operation is in memory and invokes no callback.
/// </summary>
public sealed class Recovered_LinkPool
{
    public const int NewMaximumCapacity = 1_000_000; // NEW managed allocation budget, not a GS limit.
    private readonly object _gate = new(); // NEW serialization; native synchronization is not inferred.
    private readonly Guid _identity = Guid.NewGuid(); // NEW non-secret pool discriminator, not an auth token.
    private readonly Dictionary<object, int> _connections = new(ReferenceEqualityComparer.Instance);
    private int[] _order = [], _inverse = [];
    private Slot[] _slots = [];
    private int _used;
    private ulong _lastGeneration;

    private sealed class Slot
    {
        public object? Connection;
        public ulong Generation;
        public int RawState, RawPlayerIndex;
        public uint RawValueAt0x48;
        public int RawValueAt0x4c;
    }

    // Optional NEW seed supports bounded generation-state restoration/testing only.
    // It is not an original GS field and does not restore links or authenticate a peer.
    public Recovered_LinkPool(ulong newGenerationSeed = 0) => _lastGeneration = newGenerationSeed;
    public int Capacity { get { lock (_gate) return _slots.Length; } }
    public int UsedCount { get { lock (_gate) return _used; } }

    /// <summary>
    /// Original base-init 0x49b4ea rejects nonpositive capacity and resets the pool;
    /// 0xf60fc2 initializes order[i]=inverse[i]=i for capacity+1 entries.
    /// NEW: budget, checked allocation and allocate-before-replace preserve the old
    /// pool if allocation fails. Re-init is a reset, never online expansion.
    /// </summary>
    public Recovered_LinkResult Recovered_Init(int capacity)
    {
        if (capacity <= 0 || capacity > NewMaximumCapacity) return Recovered_LinkResult.InvalidCapacity;
        var order = new int[checked(capacity + 1)];
        var inverse = new int[checked(capacity + 1)];
        var slots = new Slot[capacity];
        for (int i = 0; i <= capacity; i++) order[i] = inverse[i] = i;
        for (int i = 0; i < capacity; i++) slots[i] = new();
        lock (_gate)
        {
            _order = order; _inverse = inverse; _slots = slots; _used = 0; _connections.Clear();
            // Never reset NEW generations: pre-reset handles cannot alias a later link.
            return Recovered_LinkResult.Success;
        }
    }

    /// <summary>
    /// Diagnostic-supported OnConnected 0x49c282: allocate one-based index,
    /// return index-1, clear player/state, set raw +0x48=(clock+0x5a) modulo2^32,
    /// +0x4c=5. Later session-routing evidence identifies the raw clock as cached logical frames. Transport method names remain unrecovered.
    /// </summary>
    public Recovered_LinkResult Recovered_OnConnected(object? opaqueConnection, uint observedRawTime,
        out Recovered_LinkHandle handle)
    {
        handle = default;
        lock (_gate)
        {
            if (opaqueConnection is null) return Recovered_LinkResult.NullConnection;
            if (_slots.Length == 0) return Recovered_LinkResult.Uninitialized;
            if (_connections.ContainsKey(opaqueConnection)) return Recovered_LinkResult.DuplicateConnection; // NEW.
            if (_used == _slots.Length) return Recovered_LinkResult.PoolFull;
            if (_lastGeneration == ulong.MaxValue) return Recovered_LinkResult.GenerationExhausted; // NEW no wrap.
            int oneBased = _order[_used + 1]; // 0xf61386, allocate flag=1.
            int rawLinkId = oneBased - 1;
            ulong generation = checked(_lastGeneration + 1);
            _connections.Add(opaqueConnection, rawLinkId);
            _used++; _lastGeneration = generation;
            var slot = _slots[rawLinkId];
            slot.Connection = opaqueConnection; slot.Generation = generation;
            slot.RawPlayerIndex = 0; slot.RawState = 0;
            slot.RawValueAt0x48 = unchecked(observedRawTime + 0x5au);
            slot.RawValueAt0x4c = 5;
            handle = new(_identity, rawLinkId, generation);
            return Recovered_LinkResult.Success;
        }
    }

    public Recovered_LinkResult Recovered_Read(Recovered_LinkHandle handle, out Recovered_LinkSnapshot snapshot)
    {
        lock (_gate)
        {
            snapshot = default;
            if (!TrySlot(handle, out var slot)) return Recovered_LinkResult.InvalidHandle;
            snapshot = Snapshot(handle, slot!);
            return Recovered_LinkResult.Success;
        }
    }

    /// <summary>Raw storage only (0x49bc2c), not a state machine or transition authorization.</summary>
    public Recovered_LinkResult Recovered_SetRawState(Recovered_LinkHandle handle, int rawState)
    {
        lock (_gate)
        {
            if (!TrySlot(handle, out var slot)) return Recovered_LinkResult.InvalidHandle;
            if (rawState is < 0 or > 4) return Recovered_LinkResult.InvalidRawState; // NEW bounded store.
            slot!.RawState = rawState;
            return Recovered_LinkResult.Success;
        }
    }

    /// <summary>
    /// Raw field store only (0x49bbf8). Caller must separately establish the player.
    /// This method does not look up/create/attach a role, verify an identity block,
    /// establish ownership or grant login; equal indices across links are not authenticated.
    /// </summary>
    public Recovered_LinkResult Recovered_SetRawPlayerIndex(Recovered_LinkHandle handle, int rawPlayerIndex)
    {
        lock (_gate)
        {
            if (!TrySlot(handle, out var slot)) return Recovered_LinkResult.InvalidHandle;
            if (rawPlayerIndex < 0) return Recovered_LinkResult.InvalidPlayerIndex; // NEW safe domain, 0=unassigned.
            slot!.RawPlayerIndex = rawPlayerIndex;
            return Recovered_LinkResult.Success;
        }
    }

    /// <summary>
    /// LOCAL bookkeeping only. Reconstructs dense permutation removal0xf6108e and
    /// record clearing. Native0x49c00e additionally performs state-dependent role/
    /// exchange/transport cleanup; none is implemented or reported as completed here.
    /// </summary>
    public Recovered_LinkResult Recovered_ReleaseSlot(Recovered_LinkHandle handle, out Recovered_LinkSnapshot removed)
    {
        lock (_gate)
        {
            removed = default;
            if (!TrySlot(handle, out var slot)) return Recovered_LinkResult.InvalidHandle;
            removed = Snapshot(handle, slot!);
            int index = handle.RawLinkId + 1, position = _inverse[index];
            if (position != _used)
            {
                int moved = _order[_used];
                _order[position] = moved; _order[_used] = index;
                _inverse[index] = _used; _inverse[moved] = position;
            }
            _used--;
            _connections.Remove(slot!.Connection!);
            slot.Connection = null; slot.RawState = 0; slot.RawPlayerIndex = 0;
            slot.RawValueAt0x48 = 0; slot.RawValueAt0x4c = 0;
            return Recovered_LinkResult.Success;
        }
    }

    /// <summary>NEW managed local reset. No native disconnect, persistence or resource callbacks.</summary>
    public void Recovered_ClearLocal()
    {
        lock (_gate) { _order = []; _inverse = []; _slots = []; _used = 0; _connections.Clear(); }
    }

    // A detached copy of the dense used prefix, for observation/tests; native walk order evidence0x4a2746.
    public int[] Recovered_ActiveRawLinkIds()
    {
        lock (_gate)
        {
            var ids = new int[_used];
            for (int i = 0; i < _used; i++) ids[i] = _order[i + 1] - 1;
            return ids;
        }
    }
    private bool TrySlot(Recovered_LinkHandle handle, out Slot? slot)
    {
        slot = null;
        if (handle.NewPoolIdentity != _identity || handle.NewGeneration == 0 || handle.RawLinkId < 0 || handle.RawLinkId >= _slots.Length) return false;
        var found = _slots[handle.RawLinkId];
        if (found.Connection is null || found.Generation != handle.NewGeneration) return false;
        slot = found; return true;
    }
    private static Recovered_LinkSnapshot Snapshot(Recovered_LinkHandle handle, Slot slot)
        => new(handle, slot.RawState, slot.RawPlayerIndex, slot.RawValueAt0x48, slot.RawValueAt0x4c);
}
