using System.Buffers.Binary;
using System.Runtime.CompilerServices;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_TableOwner
{
    internal void Recovered_ReferenceChargeAtF86557() => _b0 = unchecked(_b0 + 24UL);
}
internal enum New_ReferenceStackState { ActualTable, KnownTypeOne, Unavailable, UnsupportedType }
internal readonly record struct New_ReferenceStackInput(New_ReferenceStackState State, New_StackPosition? Slot, Recovered_TableAtF8f6e8? Table);
public sealed partial class Recovered_StackCells
{
    internal bool Recovered_ReadTypeAtF86492(int cell, out int type)
    {
        Check(cell); type = 0;
        if (_cellWriteKinds is null || (_cellWriteKinds[cell] & 2) == 0) return false;
        type = BinaryPrimitives.ReadInt32LittleEndian(_bytes!.AsSpan(cell * 16)); return true;
    }
    internal void Recovered_CopyValueAtF865a5(int cell, Span<byte> target, Span<byte> kinds, out Recovered_TableAtF8f6e8? table)
    {
        // The source copies two QWORDs, including unknown padding. This NEW destination is a distinct owned array.
        _bytes!.AsSpan(cell * 16, 8).CopyTo(target[..8]);
        _bytes.AsSpan(cell * 16 + 8, 8).CopyTo(target[8..16]);
        for (int i = 0; i < 16; i++) kinds[i] = (byte)NewObserveCellByte(cell, i).Kind;
        table = NewObserveTableReference(cell).Table; // actual identity, never a numerical CLR pointer
    }
}
public sealed partial class Recovered_StackStorageOwner
{
    internal New_ReferenceStackInput Recovered_ReadReferenceInputAtF86487()
    {
        if (_disposed || _newStackPushStopped || !TryOwnStackPosition(_position00, out var top) || top.CellIndex == 0)
            return new(New_ReferenceStackState.Unavailable, null, null);
        var slot = _cells!.GetPosition(top.CellIndex - 1);
        if (!_cells.Recovered_ReadTypeAtF86492(slot.CellIndex, out int type)) return new(New_ReferenceStackState.Unavailable, slot, null);
        if (type == 1) return new(New_ReferenceStackState.KnownTypeOne, slot, null); // source branch does not read the payload
        if (type != 4) return new(New_ReferenceStackState.UnsupportedType, slot, null);
        var payload = _cells.NewObserveTableReference(slot.CellIndex);
        return payload.IsKnown && payload.Table is not null && !payload.Table.NewStorageReleased
            ? new(New_ReferenceStackState.ActualTable, slot, payload.Table) : new(New_ReferenceStackState.Unavailable, slot, null);
    }
    internal bool Recovered_PopReferenceAtF865f9()
    {
        // Source f865ee re-reads actual top; no cached earlier index supplies this final store.
        if (_disposed || !TryOwnStackPosition(_position00, out var top) || top.CellIndex == 0) return false;
        _position00 = new(true, _cells!.GetPosition(top.CellIndex - 1), 0xf865f9); return true;
    }
}

public enum New_ReferenceByteKind : byte { Unknown, SourceScalar, ManagedReference }
public readonly record struct New_ReferenceByteObservation(byte? Value, New_ReferenceByteKind Kind);
public readonly record struct New_ReferenceTableObservation(bool IsKnown, Recovered_TableAtF8f6e8? Table);
public readonly record struct New_ReferenceWordObservation(int? Value, uint? SourceStoreAddress);
public readonly record struct New_ReferenceArrayObservation(bool IsKnown, Recovered_ReferenceRows? Rows, uint? SourceStoreAddress);
/// <summary>Actual owned 24-byte records, byte evidence and typed references. Array padding/spare rows begin unknown.</summary>
public sealed partial class Recovered_ReferenceRows
{
    private byte[]? _bytes, _kinds;
    private Recovered_TableAtF8f6e8?[]? _tables;
    internal Recovered_ReferenceRows(int capacity)
    {
        Capacity = capacity;
        try { _bytes = new byte[checked(capacity * 24)]; _kinds = new byte[_bytes.Length]; _tables = new Recovered_TableAtF8f6e8?[capacity]; }
        catch { NewRelease(); throw; }
    }
    public int Capacity { get; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => (_bytes?.LongLength ?? 0) + (_kinds?.LongLength ?? 0) + (_tables?.LongLength ?? 0) * IntPtr.Size + NewStringReferenceBackingBytes;
    public New_ReferenceByteObservation ObserveByte(int row, int offset)
    { Check(row); if (offset is < 0 or >= 24) throw new ArgumentOutOfRangeException(nameof(offset)); int at = row * 24 + offset; var kind = (New_ReferenceByteKind)_kinds![at]; return new(kind == New_ReferenceByteKind.SourceScalar ? _bytes![at] : null, kind); }
    public New_ReferenceTableObservation ObserveTable(int row)
    { Check(row); bool known = _kinds![row * 24 + 8] == (byte)New_ReferenceByteKind.ManagedReference && _tables![row] is not null; return new(known, known ? _tables![row] : null); }
    public int? ObserveStatusAt10(int row)
    { Check(row); for (int i = 16; i < 20; i++) if (_kinds![row * 24 + i] != (byte)New_ReferenceByteKind.SourceScalar) return null; return BinaryPrimitives.ReadInt32LittleEndian(_bytes!.AsSpan(row * 24 + 16)); }
    internal void NewCopyReallocatedArray(Recovered_ReferenceRows old)
    {
        int rows = Math.Min(Capacity, old.Capacity), bytes = checked(rows * 24);
        old._bytes!.AsSpan(0, bytes).CopyTo(_bytes); old._kinds!.AsSpan(0, bytes).CopyTo(_kinds); old._tables!.AsSpan(0, rows).CopyTo(_tables); NewCopyReallocatedStringReferences(old);
    }
    internal void Recovered_CopyStackValueAtF865a5(int row, New_StackPosition slot)
    { slot.Storage.Recovered_CopyValueAtF865a5(slot.CellIndex, _bytes!.AsSpan(row * 24, 16), _kinds!.AsSpan(row * 24, 16), out var table); _tables![row] = table; NewDropStringReferenceForTable(row); }
    internal void Recovered_StoreStatus(int row, int status)
    { BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(row * 24 + 16), status); _kinds!.AsSpan(row * 24 + 16, 4).Fill((byte)New_ReferenceByteKind.SourceScalar); }
    private void Check(int row)
    { if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_ReferenceRows)); if (row < 0 || row >= Capacity) throw new ArgumentOutOfRangeException(nameof(row)); }
    internal void NewRelease() { NewReleaseStringReferences(); _bytes = null; _kinds = null; _tables = null; }
}
public sealed record New_ReferenceLimits
{
    public int MaximumRecords { get; init; } = 65536;
    public long MaximumOwnedBackingBytes { get; init; } = 8 * 1024 * 1024;
    public long MaximumReallocationPeakBytes { get; init; } = 16 * 1024 * 1024;
    internal void Validate()
    { if (MaximumRecords is < 1 or > 1048576 || MaximumOwnedBackingBytes is < 0 or > 128 * 1024 * 1024 || MaximumReallocationPeakBytes < MaximumOwnedBackingBytes || MaximumReallocationPeakBytes > 256 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(New_ReferenceLimits)); }
}
public enum New_ReferenceSaveOutcome
{
    NormalRecordSaved, KnownTypeOneReturnedMinusOne, UninitializedReferenceFields, StackUnavailable,
    UnsupportedStackType, SharedOwnerUnavailable, SharedOwnerChanged, FreeChainRejected,
    CountOrCapacityRejected, BackingBudgetRejected, ReallocationPeakRejected, ManagedAllocationFailed,
    OriginalGrowErrorUnimplemented, RoundingUnsupported, PreviousCallIncomplete, StackUnavailableAfterWrites
}
public readonly record struct New_ReferenceSaveResult(New_ReferenceSaveOutcome Outcome, int? OriginalReferenceReturn,
    bool ArrayPublished, bool CounterWritten, bool CountWritten, bool FreeHeadWritten,
    bool ValueCopied, bool StatusWritten, bool TopPopped, bool NewReallocated, Recovered_GrowVectorPlan? Plan)
{ public bool NativeExecutionOccurred => false; }
public enum New_ReferenceReleaseOutcome { NegativeIndexNoEffect, NormalFreeLinkCompleted, UninitializedReferenceFields, RangeRejected, AlreadyFreeRejected, UnobservedStatusRejected, UnsupportedStatusRejected, FreeChainRejected, PreviousCallIncomplete, SharedOwnerUnavailable }
public readonly record struct New_ReferenceReleaseResult(New_ReferenceReleaseOutcome Outcome, bool StatusWritten, bool FreeHeadWritten)
{ public bool NativeExecutionOccurred => false; }

/// <summary>A separate actual +98/+a0/+a4 fragment sharing the same stack and TableOwner; not the script registry tree or context array.</summary>
public sealed partial class Recovered_ReferenceRecordOwner : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_TableOwner, Recovered_ReferenceRecordOwner> Claims = new();
    private readonly New_ReferenceLimits _limits;
    private Recovered_ReferenceRows? _rows;
    private bool _arrayKnown, _disposed, _stopped;
    private uint? _arrayStore;
    private New_ReferenceWordObservation _count, _free;
    private Recovered_ReferenceRecordOwner(Recovered_StackStorageOwner stack, New_ReferenceLimits limits) { Stack = stack; _limits = limits; }
    public Recovered_StackStorageOwner Stack { get; }
    public Recovered_TableOwner Tables => Stack.Tables;
    public New_ReferenceArrayObservation ArrayAt98 { get { RequireLive(); return new(_arrayKnown, _rows, _arrayStore); } }
    public New_ReferenceWordObservation CountAtA0 { get { RequireLive(); return _count; } }
    public New_ReferenceWordObservation FreeHeadAtA4 { get { RequireLive(); return _free; } }
    public long NewOwnedBackingBytes => _rows?.NewOwnedBackingBytes ?? 0;
    public static Recovered_ReferenceRecordOwner NewUninitialized(Recovered_StackStorageOwner stack, New_ReferenceLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(stack); limits ??= new(); limits.Validate();
        if (stack.NewDisposed || stack.Tables.NewDisposed) throw new InvalidOperationException("Actual borrowed owners must be live.");
        var owner = new Recovered_ReferenceRecordOwner(stack, limits);
        lock (ClaimLock) { if (Claims.TryGetValue(stack.Tables, out _)) throw new InvalidOperationException("NEW exclusive reference fragment already held."); Claims.Add(stack.Tables, owner); }
        return owner;
    }
    /// <summary>Only the three proved initialization stores. Calling them is not proof protected receiver startup ran.</summary>
    public void Recovered_InitializeAtF8e67d()
    {
        RequireLive();
        if (Stack.NewDisposed || Tables.NewDisposed) throw new InvalidOperationException("NEW borrowed owners must remain live for initialization.");
        if (_arrayKnown || _rows is not null || _count.Value.HasValue || _free.Value.HasValue) throw new InvalidOperationException("NEW fresh-fragment initialization only.");
        _rows = null; _arrayKnown = true; _arrayStore = 0xf8e67d;
        _count = new(0, 0xf8e68c); _free = new(-1, 0xf8e69a);
    }
    public New_ReferenceSaveResult Recovered_SaveAtF86477(int rawMode)
    {
        RequireLive(); if (_stopped || NewStringReferencePending) return Result(New_ReferenceSaveOutcome.PreviousCallIncomplete);
        if (Stack.NewDisposed || Tables.NewDisposed) return Result(New_ReferenceSaveOutcome.SharedOwnerUnavailable); // NEW borrowed-lifetime admission
        var input = Stack.Recovered_ReadReferenceInputAtF86487();
        if (input.State == New_ReferenceStackState.KnownTypeOne)
            return Stack.Recovered_PopReferenceAtF865f9() ? Result(New_ReferenceSaveOutcome.KnownTypeOneReturnedMinusOne, -1, top: true) : Result(New_ReferenceSaveOutcome.StackUnavailable);
        if (input.State == New_ReferenceStackState.UnsupportedType) return Result(New_ReferenceSaveOutcome.UnsupportedStackType);
        if (input.State != New_ReferenceStackState.ActualTable) return Result(New_ReferenceSaveOutcome.StackUnavailable);
        if (Tables.NewTagMutationUnavailable) return Result(New_ReferenceSaveOutcome.SharedOwnerUnavailable);
        if (!_arrayKnown || !_count.Value.HasValue || !_free.Value.HasValue) return Result(New_ReferenceSaveOutcome.UninitializedReferenceFields);
        int count = _count.Value.Value, head = _free.Value.Value;
        if (!ValidOwnedState(count, head)) return Result(New_ReferenceSaveOutcome.FreeChainRejected);
        bool reuse = head != -1, realloc = false; int index = head; Recovered_GrowVectorPlan? plan = null;
        Recovered_ReferenceRows? prepared = null; ulong beforeB0 = Tables.LastSourceAccountedAtB0; var beforeRoot = Tables.RootAt50;
        if (!reuse)
        {
            plan = Recovered_GrowVectorAtF8af60.Analyze(unchecked((ulong)(long)count), 1, 24, 0x7ffffffd);
            if (plan.Value.Decision == Recovered_GrowVectorDecision.UnimplementedErrorCallAtF8afb5) return Result(New_ReferenceSaveOutcome.OriginalGrowErrorUnimplemented, plan: plan);
            if (plan.Value.Decision == Recovered_GrowVectorDecision.NewNonterminatingRounding) return Result(New_ReferenceSaveOutcome.RoundingUnsupported, plan: plan);
            realloc = plan.Value.Decision == Recovered_GrowVectorDecision.AllocateRounded;
            ulong capacity = realloc ? plan.Value.RoundedCount!.Value : (ulong)(_rows?.Capacity ?? 0);
            if (count >= _limits.MaximumRecords || capacity > (ulong)_limits.MaximumRecords || capacity <= (ulong)count) return Result(New_ReferenceSaveOutcome.CountOrCapacityRejected, plan: plan);
            long bytes = checked((long)capacity * (48 + IntPtr.Size + (_rows?.NewStringReferenceBackingBytes > 0 ? IntPtr.Size : 0)));
            if (bytes > _limits.MaximumOwnedBackingBytes) return Result(New_ReferenceSaveOutcome.BackingBudgetRejected, plan: plan);
            if (realloc && bytes + NewOwnedBackingBytes > _limits.MaximumReallocationPeakBytes) return Result(New_ReferenceSaveOutcome.ReallocationPeakRejected, plan: plan);
            if (realloc)
            {
                try { prepared = new(checked((int)capacity)); if (_rows is not null) prepared.NewCopyReallocatedArray(_rows); }
                catch (OutOfMemoryException) { prepared?.NewRelease(); return Result(New_ReferenceSaveOutcome.ManagedAllocationFailed, plan: plan); }
            }
        }
        if (Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != beforeB0 || !ReferenceEquals(Tables.RootAt50, beforeRoot) || Stack.Recovered_ReadReferenceInputAtF86487() != input)
        { prepared?.NewRelease(); return Result(New_ReferenceSaveOutcome.SharedOwnerChanged, plan: plan); }
        // All allocations and NEW cycle/range checks precede source writes. Reallocation keeps object identities.
        if (reuse) _free = new(_rows!.ObserveStatusAt10(index)!.Value, 0xf864ea);
        else
        {
            if (realloc) { _rows?.NewRelease(); _rows = prepared!; }
            _arrayStore = 0xf8653d; // source publishes even when growvector kept the existing allocation
            Tables.Recovered_ReferenceChargeAtF86557();
            index = _count.Value!.Value; _count = new(unchecked(index + 1), 0xf86572); // source re-reads count after publication/charge
        }
        var copied = Stack.Recovered_ReadReferenceInputAtF86487(); // source f8659e re-reads top-1 after array/count writes
        if (copied.State != New_ReferenceStackState.ActualTable || copied.Slot is null)
        { _stopped = true; return Result(New_ReferenceSaveOutcome.StackUnavailableAfterWrites, array: !reuse, counter: !reuse, count: !reuse, free: reuse, realloc: realloc, plan: plan); }
        _rows!.Recovered_CopyStackValueAtF865a5(index, copied.Slot.Value);
        _rows.Recovered_StoreStatus(index, rawMode == 0 ? -2 : -4); // f865e7: raw marker only. Typed CLR retention does not implement original weak-reference/GC behavior
        if (!Stack.Recovered_PopReferenceAtF865f9())
        { _stopped = true; return Result(New_ReferenceSaveOutcome.StackUnavailableAfterWrites, array: !reuse, counter: !reuse, count: !reuse, free: reuse, value: true, status: true, realloc: realloc, plan: plan); }
        return Result(New_ReferenceSaveOutcome.NormalRecordSaved, index, !reuse, !reuse, !reuse, reuse, true, true, true, realloc, plan);
    }
    public New_ReferenceReleaseResult Recovered_ReleaseAtF86763(int index)
    {
        if (index < 0) return new(New_ReferenceReleaseOutcome.NegativeIndexNoEffect, false, false); // original before receiver read, also before NEW disposed check
        RequireLive(); if (_stopped || NewStringReferencePending) return new(New_ReferenceReleaseOutcome.PreviousCallIncomplete, false, false);
        if (Stack.NewDisposed || Tables.NewDisposed) return new(New_ReferenceReleaseOutcome.SharedOwnerUnavailable, false, false); // NEW, after original negative fast path
        if (!_arrayKnown || !_count.Value.HasValue || !_free.Value.HasValue) return new(New_ReferenceReleaseOutcome.UninitializedReferenceFields, false, false);
        int count = _count.Value.Value;
        if (_rows is null || index >= count || index >= _rows.Capacity) return new(New_ReferenceReleaseOutcome.RangeRejected, false, false);
        if (!ValidOwnedState(count, _free.Value.Value)) return new(New_ReferenceReleaseOutcome.FreeChainRejected, false, false);
        int? status = _rows.ObserveStatusAt10(index);
        if (!status.HasValue) return new(New_ReferenceReleaseOutcome.UnobservedStatusRejected, false, false);
        if (status.Value >= -1) return new(New_ReferenceReleaseOutcome.AlreadyFreeRejected, false, false);
        if (status is not (-4 or -2)) return new(New_ReferenceReleaseOutcome.UnsupportedStatusRejected, false, false);
        _rows.Recovered_StoreStatus(index, _free.Value.Value); // f867a0: actual old head copied first
        _free = new(index, 0xf867aa);
        return new(New_ReferenceReleaseOutcome.NormalFreeLinkCompleted, true, true);
    }
    private bool ValidOwnedState(int count, int head)
    {
        if (count < 0 || count > _limits.MaximumRecords || count > (_rows?.Capacity ?? 0)) return false;
        if (head == -1) return true;
        // NEW pre-effect range/cycle safeguard. Original f86763 lacks these checks.
        int next = head, visits = 0;
        while (next != -1)
        {
            if (next < 0 || next >= count || ++visits > count || _rows is null) return false;
            int? link = _rows.ObserveStatusAt10(next); if (!link.HasValue || link.Value < -1) return false; next = link.Value;
        }
        return true;
    }
    private static New_ReferenceSaveResult Result(New_ReferenceSaveOutcome outcome, int? returned = null,
        bool array = false, bool counter = false, bool count = false, bool free = false, bool value = false, bool status = false,
        bool top = false, bool realloc = false, Recovered_GrowVectorPlan? plan = null)
        => new(outcome, returned, array, counter, count, free, value, status, top, realloc, plan);
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(Recovered_ReferenceRecordOwner)); }
    public void Dispose()
    {
        if (_disposed) return; _rows?.NewRelease(); _rows = null; _disposed = true;
        lock (ClaimLock) Claims.Remove(Tables);
        // NEW disposal of actual record/reference/evidence arrays only. No table release, source count reset, or b0 decrement.
    }
}
