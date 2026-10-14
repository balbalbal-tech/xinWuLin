namespace Jianxia2.Server.GS.Actors;

/// <summary>
/// Fixed five-slot raw FIFO, based on the embedded object at native NPC+0x144c.
/// No original class/method symbol is claimed for allocator 0x5daa0c or accessors.
/// This is not actor admission, a command executor, a native struct mapper or a
/// socket/application-frame adapter. NEW managed serialization/versioning preserves the raw source FIFO operations.
/// </summary>
public sealed class Recovered_RawNpcCommandQueue
{
    public const int Capacity = 5;
    public const int NativeSlotBytes = 24;
    // NEW CLR zero initialization; native reset/constructor does not zero all slots.
    private readonly Recovered_RawNpcCommand[] _slots = new Recovered_RawNpcCommand[Capacity];
    // NEW source-knownness metadata: CLR allocation zeros are not native facts.
    // A complete source store establishes all six words; pop/clear preserve that fact.
    private readonly bool[] _sourceKnownSlots = new bool[Capacity];
    private int _count;
    private int _head;

    // NEW shared managed gate: the state owner uses this exact gate for dispatch/commit.
    internal object SyncRoot { get; } = new();
    private long _mutationVersion;
    public int Count { get { lock (SyncRoot) return _count; } }
    public int RawHeadIndex { get { lock (SyncRoot) return _head; } }
    public long MutationVersion { get { lock (SyncRoot) return _mutationVersion; } }

    public RawQueueSnapshot Capture()
    {
        lock (SyncRoot)
        {
            Recovered_CheckCursors();
            return new(_mutationVersion, _count, _head,
                Array.AsReadOnly(Recovered_CopyPendingRaw()));
        }
    }
    private void ReserveMutation()
    {
        if (_mutationVersion == long.MaxValue)
            throw new InvalidOperationException("NEW raw FIFO mutation version exhausted before writes.");
    }

    /// <summary>
    /// NEW complete-value commit adapter to native reserve-then-write. Native allocation
    /// increments count before returning a writable pointer; no such pointer/reservation
    /// escapes here. Full is an unchanged local queue, not a failed game transaction.
    /// All six int32 bit patterns, including unknown command kinds, are opaque storage.
    /// </summary>
    public Recovered_RawCommandStoreResult Recovered_StoreRaw(Recovered_RawNpcCommand command)
    {
        lock (SyncRoot)
        {
            Recovered_CheckCursors();
            if (_count == Capacity) return Recovered_RawCommandStoreResult.Full;
            ReserveMutation();
            int tail = (_head + _count) % Capacity;
            _slots[tail] = command;
            _sourceKnownSlots[tail] = true;
            _count++;
            _mutationVersion++;
            return Recovered_RawCommandStoreResult.StoredLocally;
        }
    }

    /// <summary>Value copy of the valid head only; never exposes a native slot pointer.</summary>
    public bool Recovered_TryPeekRaw(out Recovered_RawNpcCommand command)
    {
        lock (SyncRoot)
        {
            Recovered_CheckCursors();
            if (_count == 0) { command = default; return false; }
            command = _slots[_head];
            return true;
        }
    }

    /// <summary>
    /// Copies and removes the head. Source 0x5daacc clears only its first DWORD,
    /// advances head modulo5 and decrements count. It does not clear the operands.
    /// Popping is not executing; a returned copy remains unverified and unauthoritative.
    /// </summary>
    public bool Recovered_TryPopRaw(out Recovered_RawNpcCommand command)
    {
        lock (SyncRoot)
        {
            Recovered_CheckCursors();
            if (_count == 0) { command = default; return false; }
            ReserveMutation();
            command = _slots[_head];
            _slots[_head] = command with { KindAt0x00 = 0 };
            _head = (_head + 1) % Capacity;
            _count--;
            _mutationVersion++;
            return true;
        }
    }

    /// <summary>
    /// Source 0x5dab2a resets count/head only, retaining every raw slot word.
    /// NEW guard refuses corrupted cursors even on reset. No raw state import exists.
    /// To discard a corrupted managed instance, construct a new local queue instead.
    /// </summary>
    public void Recovered_ClearCursors()
    {
        lock (SyncRoot)
        {
            Recovered_CheckCursors();
            ReserveMutation();
            _count = 0;
            _head = 0;
            _mutationVersion++;
        }
    }

    /// <summary>Owned value-array snapshot in logical FIFO order; inactive slots excluded.</summary>
    public Recovered_RawNpcCommand[] Recovered_CopyPendingRaw()
    {
        lock (SyncRoot)
        {
            Recovered_CheckCursors();
            var result = new Recovered_RawNpcCommand[_count];
            for (int i = 0; i < _count; i++) result[i] = _slots[(_head + i) % Capacity];
            return result;
        }
    }

    /// <summary>
    /// NEW owned diagnostic snapshot of physical slots, including stale/never-used
    /// data. These entries are NOT all pending commands. Do not use this as dispatch
    /// input. Mutating the returned array cannot mutate the queue or other snapshots.
    /// </summary>
    public Recovered_RawNpcCommand[] Recovered_CopyPhysicalSlotsForInspection()
    {
        lock (SyncRoot)
        {
            Recovered_CheckCursors();
            return (Recovered_RawNpcCommand[])_slots.Clone();
        }
    }

    internal bool[] CopySourceKnownSlots()
    { lock(SyncRoot) return (bool[])_sourceKnownSlots.Clone(); }

    private void Recovered_CheckCursors()
    {
        // Native uses signed-byte count/head and does not reject every corrupt state.
        // NEW checked domain prevents negative indexing/overflow instead of emulating it.
        if (_count is < 0 or > Capacity || _head is < 0 or >= Capacity)
            throw new InvalidOperationException("NEW safety guard: corrupt raw FIFO cursor domain.");
    }
}

/// <summary>NEW atomic immutable logical FIFO observation. No mutable slot reference escapes.</summary>
public sealed record RawQueueSnapshot(long MutationVersion, int Count, int RawHeadIndex,
    IReadOnlyList<Recovered_RawNpcCommand> Pending);
