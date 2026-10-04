namespace Jianxia2.Server.GS.LuaFreshTable;

public readonly record struct New_ReferenceStringObservation(bool IsKnown, Recovered_StringAtF8ed61? String);
public sealed partial class Recovered_ReferenceRows
{
    private Recovered_StringAtF8ed61?[]? _strings;
    public long NewStringReferenceBackingBytes => (_strings?.LongLength ?? 0) * IntPtr.Size;
    public New_ReferenceStringObservation NewObserveString(int row)
    {
        Check(row); if (_strings?[row] is not { } value) return new(false, null);
        for (int i = 8; i < 16; i++) if (_kinds![row * 24 + i] != (byte)New_ReferenceByteKind.ManagedReference) return new(false, null);
        return new(true, value);
    }
    internal void NewAllocateStringReferenceBacking()
    { Check(0); _strings ??= new Recovered_StringAtF8ed61?[Capacity]; }
    private void NewCopyReallocatedStringReferences(Recovered_ReferenceRows old)
    {
        if (old._strings is null) return;
        NewAllocateStringReferenceBacking(); old._strings.AsSpan(0, Math.Min(Capacity, old.Capacity)).CopyTo(_strings);
    }
    private void NewDropStringReferenceForTable(int row) { if (_strings is not null) _strings[row] = null; }
    private void NewReleaseStringReferences() => _strings = null;
    internal void Recovered_StringReferenceWordAtF865a8(int row, ReadOnlySpan<byte> raw, ReadOnlySpan<byte> kinds)
    { Check(row); raw.CopyTo(_bytes!.AsSpan(row * 24, 8)); kinds.CopyTo(_kinds!.AsSpan(row * 24, 8)); }
    internal void Recovered_StringReferencePayloadAtF865af(int row, ReadOnlySpan<byte> raw, Recovered_StringAtF8ed61 value)
    {
        Check(row); raw.CopyTo(_bytes!.AsSpan(row * 24 + 8, 8)); _tables![row] = null; _strings![row] = value;
        _kinds!.AsSpan(row * 24 + 8, 8).Fill((byte)New_ReferenceByteKind.ManagedReference);
    }
}
public sealed partial class Recovered_StackCells
{
    internal void Recovered_CopyStringReferenceWordAtF865a8(int cell, Recovered_ReferenceRows rows, int row)
    {
        Check(cell); Span<byte> kinds = stackalloc byte[8];
        for (int i = 0; i < 8; i++) kinds[i] = (byte)NewObserveCellByte(cell, i).Kind;
        rows.Recovered_StringReferenceWordAtF865a8(row, _bytes!.AsSpan(cell * 16, 8), kinds);
    }
    internal bool Recovered_CopyStringReferencePayloadAtF865af(int cell, Recovered_ReferenceRows rows, int row, Recovered_BucketStorageOwner buckets)
    {
        if (!Recovered_ReadTypeAtF86492(cell, out int type) || type != 3) return false;
        var value = NewObserveStringReference(cell);
        if (!value.IsKnown || value.String is not { } text || !buckets.NewOwnsLiveString(text)) return false;
        rows.Recovered_StringReferencePayloadAtF865af(row, _bytes!.AsSpan(cell * 16 + 8, 8), text); return true;
    }
}
public sealed partial class Recovered_StackStorageOwner
{
    internal bool NewStringReferenceSource(out New_StackPosition source)
    {
        source = default;
        if (!NewClosureStackAdmission(out var top) || top.CellIndex < 1) return false;
        source = top.Storage.GetPosition(top.CellIndex - 1); return true;
    }
}
public enum New_StringReferencePhase
{ Admitted, ArrayPublished, Charged, CountWritten, DestinationLocated, SourceLocated, WordCopied, ReferenceCopied, StatusWritten, TopPopped, NormalReturn, Stopped }
public sealed class New_StringReferenceResult
{
    public New_StringReferencePhase Phase { get; internal set; }
    public New_StringReferencePhase LastCompletedPhase { get; internal set; }
    public Recovered_ReferenceRows? Rows { get; internal set; }
    public Recovered_GrowVectorPlan? Plan { get; internal set; }
    public int? SourceIndex { get; internal set; }
    public int? OriginalReferenceReturn { get; internal set; }
    public New_StackPosition? Source { get; internal set; }
    public bool ArrayPublished { get; internal set; }
    public bool CounterWritten { get; internal set; }
    public bool CountWritten { get; internal set; }
    public bool WordCopied { get; internal set; }
    public bool ReferenceCopied { get; internal set; }
    public bool StatusWritten { get; internal set; }
    public bool TopPopped { get; internal set; }
    public bool NewReallocated => false;
    public uint? StoppedBeforeAddress { get; internal set; }
    public New_ReferenceSaveOutcome? Failure { get; internal set; }
    public bool NativeExecutionOccurred => false;
}
internal sealed record New_StringReferenceOperation(Recovered_BucketStorageOwner Buckets, Recovered_ReferenceRows Rows,
    int InitialCount, New_StringReferenceResult Result);
public sealed partial class Recovered_ReferenceRecordOwner
{
    private New_StringReferenceOperation? _stringReferenceOperation;
    private bool NewStringReferencePending => _stringReferenceOperation?.Result.Phase is >= New_StringReferencePhase.Admitted and <= New_StringReferencePhase.TopPopped;
    internal New_StringReferenceResult Recovered_SaveStringAtF86477(Recovered_BucketStorageOwner buckets, long maximumStringReferenceBytes = 32)
    {
        var r = NewBeginStringReference(buckets, maximumStringReferenceBytes);
        while (r.Phase is >= New_StringReferencePhase.Admitted and <= New_StringReferencePhase.TopPopped) NewAdvanceStringReference(_stringReferenceOperation!);
        return r;
    }
    internal New_StringReferenceResult NewBeginStringReference(Recovered_BucketStorageOwner buckets, long maximumStringReferenceBytes)
    {
        if (maximumStringReferenceBytes is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumStringReferenceBytes));
        if (_disposed || _stopped || NewStringReferencePending || Stack.NewDisposed || Tables.NewTagMutationUnavailable || buckets.NewDisposed ||
            !ReferenceEquals(buckets.Tables, Tables) || buckets.NewHasPendingStringResizeForNodeWrite)
            return Reject(New_ReferenceSaveOutcome.SharedOwnerUnavailable, 0xf86477);
        if (!Stack.NewStringReferenceSource(out var input) || !input.Storage.Recovered_ReadTypeAtF86492(input.CellIndex, out int type) || type != 3)
            return Reject(New_ReferenceSaveOutcome.UnsupportedStackType, 0xf86492);
        var text = input.Storage.NewObserveStringReference(input.CellIndex);
        if (!text.IsKnown || text.String is not { } value || !buckets.NewOwnsLiveString(value)) return Reject(New_ReferenceSaveOutcome.StackUnavailable, 0xf86492);
        if (!_arrayKnown || _rows is null || _rows.NewStorageReleased || _rows.Capacity != 4 || _count.Value is not (1 or 2) || _free.Value != -1 || !ValidOwnedState(_count.Value.Value, -1))
            return Reject(New_ReferenceSaveOutcome.UninitializedReferenceFields, 0xf864a9);
        int count = _count.Value.Value;
        if (count >= _limits.MaximumRecords || _rows.Capacity > _limits.MaximumRecords) return Reject(New_ReferenceSaveOutcome.CountOrCapacityRejected, 0xf86531);
        var plan = Recovered_GrowVectorAtF8af60.Analyze((ulong)count, 1, 24, 0x7ffffffd);
        if (plan.Decision != Recovered_GrowVectorDecision.KeepExisting) return Reject(New_ReferenceSaveOutcome.RoundingUnsupported, 0xf86531);
        long references = checked((long)_rows.Capacity * IntPtr.Size);
        if (references > maximumStringReferenceBytes || NewOwnedBackingBytes + (references - _rows.NewStringReferenceBackingBytes) > _limits.MaximumOwnedBackingBytes)
            return Reject(New_ReferenceSaveOutcome.BackingBudgetRejected, 0xf86531);
        try { _rows.NewAllocateStringReferenceBacking(); }
        catch (OutOfMemoryException) { return Reject(New_ReferenceSaveOutcome.ManagedAllocationFailed, 0xf86531); }
        var r = new New_StringReferenceResult { Rows = _rows, Plan = plan };
        _stringReferenceOperation = new(buckets, _rows, count, r); return r;
        static New_StringReferenceResult Reject(New_ReferenceSaveOutcome failure, uint at)
            => new() { Phase = New_StringReferencePhase.Stopped, Failure = failure, StoppedBeforeAddress = at };
    }
    internal void NewAdvanceStringReference(New_StringReferenceOperation operation)
    {
        if (!ReferenceEquals(operation, _stringReferenceOperation)) throw new InvalidOperationException("Foreign string reference operation.");
        var r = operation.Result;
        if (r.Phase is New_StringReferencePhase.NormalReturn or New_StringReferencePhase.Stopped) return;
        if (_disposed || Stack.NewDisposed || Tables.NewTagMutationUnavailable || operation.Buckets.NewDisposed || operation.Rows.NewStorageReleased || operation.Buckets.NewHasPendingStringResizeForNodeWrite)
        { Stop(New_ReferenceSaveOutcome.SharedOwnerUnavailable, 0xf86477); return; }
        switch (r.Phase)
        {
            case New_StringReferencePhase.Admitted:
                if (!ReferenceEquals(_rows, operation.Rows) || _count.Value != operation.InitialCount || _free.Value != -1) { Stop(New_ReferenceSaveOutcome.SharedOwnerChanged, 0xf8653d); break; }
                _rows = operation.Rows; _arrayStore = 0xf8653d; r.ArrayPublished = true; r.Phase = New_StringReferencePhase.ArrayPublished; break;
            case New_StringReferencePhase.ArrayPublished:
                Tables.Recovered_ReferenceChargeAtF86557(); r.CounterWritten = true; r.Phase = New_StringReferencePhase.Charged; break;
            case New_StringReferencePhase.Charged:
                if (_count.Value is not int index || index != operation.InitialCount) { Stop(New_ReferenceSaveOutcome.SharedOwnerChanged, 0xf86562); break; }
                r.SourceIndex = index; _count = new(unchecked(index + 1), 0xf86572); r.CountWritten = true; r.Phase = New_StringReferencePhase.CountWritten; break;
            case New_StringReferencePhase.CountWritten:
                if (!ReferenceEquals(_rows, operation.Rows) || r.SourceIndex is not int dest || dest < 0 || dest >= _rows.Capacity) { Stop(New_ReferenceSaveOutcome.SharedOwnerChanged, 0xf8657c); break; }
                r.Rows = _rows; r.Phase = New_StringReferencePhase.DestinationLocated; break;
            case New_StringReferencePhase.DestinationLocated:
                if (!Stack.NewStringReferenceSource(out var source)) { Stop(New_ReferenceSaveOutcome.StackUnavailableAfterWrites, 0xf8659e); break; }
                r.Source = source; r.Phase = New_StringReferencePhase.SourceLocated; break;
            case New_StringReferencePhase.SourceLocated:
                var word = r.Source!.Value; word.Storage.Recovered_CopyStringReferenceWordAtF865a8(word.CellIndex, r.Rows!, r.SourceIndex!.Value);
                r.WordCopied = true; r.Phase = New_StringReferencePhase.WordCopied; break;
            case New_StringReferencePhase.WordCopied:
                var pointer = r.Source!.Value;
                if (!pointer.Storage.Recovered_CopyStringReferencePayloadAtF865af(pointer.CellIndex, r.Rows!, r.SourceIndex!.Value, operation.Buckets)) { Stop(New_ReferenceSaveOutcome.StackUnavailableAfterWrites, 0xf865ab); break; }
                r.ReferenceCopied = true; r.Phase = New_StringReferencePhase.ReferenceCopied; break;
            case New_StringReferencePhase.ReferenceCopied:
                if (!ReferenceEquals(_rows, operation.Rows)) { Stop(New_ReferenceSaveOutcome.SharedOwnerChanged, 0xf865b7); break; }
                _rows!.Recovered_StoreStatus(r.SourceIndex!.Value, -4); r.StatusWritten = true; r.Phase = New_StringReferencePhase.StatusWritten; break;
            case New_StringReferencePhase.StatusWritten:
                if (!Stack.Recovered_PopReferenceAtF865f9()) { Stop(New_ReferenceSaveOutcome.StackUnavailableAfterWrites, 0xf865ee); break; }
                r.TopPopped = true; r.Phase = New_StringReferencePhase.TopPopped; break;
            case New_StringReferencePhase.TopPopped:
                r.OriginalReferenceReturn = r.SourceIndex; r.Phase = New_StringReferencePhase.NormalReturn; break;
        }
        if (r.Phase != New_StringReferencePhase.Stopped) r.LastCompletedPhase = r.Phase;
        void Stop(New_ReferenceSaveOutcome failure, uint at)
        { _stopped = true; r.Phase = New_StringReferencePhase.Stopped; r.Failure = failure; r.StoppedBeforeAddress = at; }
    }
}
public sealed partial class New_UserdataPayloadView
{
    internal void Recovered_ReferenceAtF9929c(int value) => Object.NewWritePayloadReference(this, 0, value);
    internal void Recovered_ReferenceAtF992c9(int value) => Object.NewWritePayloadReference(this, 4, value);
}
public sealed partial class Recovered_UserdataAtF8eece
{
    internal void NewWritePayloadReference(New_UserdataPayloadView view, int at, int value)
    {
        Live(); if (!ReferenceEquals(view, _payload) || PayloadAt08 is null || at is not (0 or 4)) throw new InvalidOperationException("Foreign/unreturned reference payload view.");
        Write32(40 + at, value);
    }
}
