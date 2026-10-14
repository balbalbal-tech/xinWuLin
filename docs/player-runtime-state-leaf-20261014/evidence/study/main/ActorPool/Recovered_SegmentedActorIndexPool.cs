namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW local stale-reference guard. Neither generation nor pool identity is an original GS field.</summary>
public readonly record struct Recovered_LocalActorIndexHandle(Guid NewPoolIdentity, int RawIndex, ulong NewGeneration);
public enum Recovered_ActorIndexAllocationStatus { ReservedLocalIndex, Full, NeedsUnrestoredBlockConstruction, NewGenerationExhausted }
public readonly record struct Recovered_ActorIndexAllocation(
    Recovered_ActorIndexAllocationStatus Status, int BlockIndex, Recovered_LocalActorIndexHandle Handle);
public enum Recovered_RawActorStorageState { OutOfRange, ReservedBlockZero, UnmaterializedBlock, ConstructedInactiveSlot, ConstructedLocallyReservedSlot }

/// <summary>
/// Pure local index metadata from 0x4d5f80/0x4d60ca and 0x4d5000/0x4d5136.
/// No KPlayer/KNpc constructor, native pointer, identity allocation, cleanup or heartbeat is supplied.
/// Single owner only; external serialization is required. No runtime integration exists.
/// </summary>
public sealed class Recovered_SegmentedActorIndexPool
{
    public const int NewMaximumTotalIndexLimit = 1_000_000;
    private readonly int[][] _order;
    private readonly int[][] _inverse;
    private readonly int[] _used;
    private readonly bool[] _observedMaterialized;
    private readonly ulong[] _generations;
    private ulong _lastGeneration;
    public Guid NewPoolIdentity { get; } = Guid.NewGuid();
    public int TotalIndexLimit { get; }
    public int BlockStride { get; }
    public int BlockCount => _used.Length;
    public int UsableIndexCapacity => BlockCount * (BlockStride - 1);
    public int Count { get; private set; }

    /// <param name="observedMaterializedBlocks">Mandatory caller facts, copied. No implicit native initialization completion.</param>
    /// <param name="newInitialGeneration">NEW local testing/state input; never a native entity identity or session value.</param>
    public Recovered_SegmentedActorIndexPool(int totalIndexLimit, int blockStride,
        ReadOnlySpan<bool> observedMaterializedBlocks, ulong newInitialGeneration = 0)
    {
        // NEW bounded proved domain: original unchecked divide/partial tail is not emulated.
        if (blockStride < 2 || totalIndexLimit < blockStride || totalIndexLimit > NewMaximumTotalIndexLimit
            || totalIndexLimit % blockStride != 0)
            throw new ArgumentOutOfRangeException(nameof(totalIndexLimit), "Require total >= stride >= 2, exact divisibility and NEW memory bound.");
        int blocks = totalIndexLimit / blockStride;
        if (observedMaterializedBlocks.Length != blocks) throw new ArgumentException("One explicit fact per block is required.", nameof(observedMaterializedBlocks));
        TotalIndexLimit = totalIndexLimit; BlockStride = blockStride; _lastGeneration = newInitialGeneration;
        _observedMaterialized = observedMaterializedBlocks.ToArray();
        _order = new int[blocks][]; _inverse = new int[blocks][]; _used = new int[blocks];
        _generations = new ulong[totalIndexLimit];
        for (int b = 0; b < blocks; b++)
        {
            _order[b] = new int[blockStride]; _inverse[b] = new int[blockStride];
            for (int i = 0; i < blockStride; i++) _order[b][i] = _inverse[b][i] = i;
        }
    }

    /// <summary>Records a caller observation only. Does not construct any objects, consume slots or reset a permutation.</summary>
    public bool Recovered_RecordObservedMaterializedBlock(int blockIndex)
    {
        if (blockIndex < 0 || blockIndex >= BlockCount) throw new ArgumentOutOfRangeException(nameof(blockIndex));
        if (_observedMaterialized[blockIndex]) return false;
        _observedMaterialized[blockIndex] = true;
        return true;
    }

    public Recovered_ActorIndexAllocation Recovered_ReserveLocalIndex()
    {
        int firstMissing = -1;
        for (int b = 0; b < BlockCount; b++)
        {
            if (_used[b] == BlockStride - 1) continue;
            if (!_observedMaterialized[b]) { if (firstMissing == -1) firstMissing = b; continue; }
            if (_lastGeneration == ulong.MaxValue) return new(Recovered_ActorIndexAllocationStatus.NewGenerationExhausted, b, default);
            int local = _order[b][_used[b] + 1];
            int raw = b * BlockStride + local;
            ulong generation = _lastGeneration + 1;
            _generations[raw] = generation; _used[b]++; Count++; _lastGeneration = generation;
            return new(Recovered_ActorIndexAllocationStatus.ReservedLocalIndex, b, new(NewPoolIdentity, raw, generation));
        }
        return firstMissing >= 0
            ? new(Recovered_ActorIndexAllocationStatus.NeedsUnrestoredBlockConstruction, firstMissing, default)
            : new(Recovered_ActorIndexAllocationStatus.Full, -1, default);
    }

    /// <summary>Only index permutation removal. Caller must independently establish any required entity cleanup.</summary>
    public bool Recovered_ReleaseLocalIndex(Recovered_LocalActorIndexHandle handle)
    {
        if (!Recovered_IsCurrentLocalHandle(handle)) return false;
        int b = handle.RawIndex / BlockStride, local = handle.RawIndex % BlockStride;
        int position = _inverse[b][local], last = _used[b];
        if (position != last)
        {
            int moved = _order[b][last];
            _order[b][position] = moved; _order[b][last] = local;
            _inverse[b][local] = last; _inverse[b][moved] = position;
        }
        _used[b]--; Count--;
        // Native index release does not erase the object pointer; keep observed materialization.
        return true;
    }

    public bool Recovered_IsCurrentLocalHandle(Recovered_LocalActorIndexHandle handle)
        => handle.NewPoolIdentity == NewPoolIdentity && handle.NewGeneration != 0
        && Recovered_IsLocalIndexReserved(handle.RawIndex) && _generations[handle.RawIndex] == handle.NewGeneration;

    public bool Recovered_IsLocalIndexReserved(int rawIndex)
    {
        if (rawIndex <= 0 || rawIndex >= TotalIndexLimit) return false;
        int b = rawIndex / BlockStride, local = rawIndex % BlockStride;
        return local != 0 && _inverse[b][local] > 0 && _inverse[b][local] <= _used[b];
    }

    /// <summary>Separates storage pointer possibility from local membership. No entity pointer or live actor is returned.</summary>
    public Recovered_RawActorStorageState Recovered_InspectRawStorageIndex(int rawIndex)
    {
        if (rawIndex < 0 || rawIndex >= TotalIndexLimit) return Recovered_RawActorStorageState.OutOfRange;
        if (rawIndex % BlockStride == 0) return Recovered_RawActorStorageState.ReservedBlockZero;
        if (!_observedMaterialized[rawIndex / BlockStride]) return Recovered_RawActorStorageState.UnmaterializedBlock;
        return Recovered_IsLocalIndexReserved(rawIndex)
            ? Recovered_RawActorStorageState.ConstructedLocallyReservedSlot
            : Recovered_RawActorStorageState.ConstructedInactiveSlot;
    }

    public int[] Recovered_CopyActiveRawIndices()
    {
        int[] result = new int[Count]; int n = 0;
        for (int b = 0; b < BlockCount; b++)
            for (int p = 1; p <= _used[b]; p++) result[n++] = b * BlockStride + _order[b][p];
        return result;
    }
    public bool[] Recovered_CopyObservedMaterializedBlocks() => (bool[])_observedMaterialized.Clone();
}
