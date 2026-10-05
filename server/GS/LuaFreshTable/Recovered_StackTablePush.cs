using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

public enum New_StackCellByteKind : byte { Unknown, SourceScalar, ManagedReference }
public readonly record struct New_StackCellByteObservation(byte? Value, New_StackCellByteKind Kind);
public readonly record struct New_StackTableReferenceObservation(bool IsKnown, Recovered_TableAtF8f6e8? Table);
public sealed partial class Recovered_StackCells
{
    private Recovered_TableAtF8f6e8?[]? _tableReferences;
    private byte[]? _cellWriteKinds; // bit0 actual +8 table-reference store; bit1 actual type DWORD store; bit5 actual numeric payload bytes
    public long NewTableReferenceBackingBytes => (_tableReferences?.LongLength ?? 0) * IntPtr.Size + (_cellWriteKinds?.LongLength ?? 0);
    public New_StackTableReferenceObservation NewObserveTableReference(int cell)
    { Check(cell); return _cellWriteKinds is not null && (_cellWriteKinds[cell] & 1) != 0 ? new(true, _tableReferences![cell]) : new(false, null); }
    public New_StackCellByteObservation NewObserveCellByte(int cell, int offset)
    {
        Check(cell); if (offset is < 0 or >= 16) throw new ArgumentOutOfRangeException(nameof(offset));
        byte flags = _cellWriteKinds?[cell] ?? 0;
        if (offset < 4 && (flags & 2) != 0) return new(_bytes![cell * 16 + offset], New_StackCellByteKind.SourceScalar);
        if (offset >= 8 && (flags & 29) != 0) return new(null, New_StackCellByteKind.ManagedReference);
        if (offset >= 8 && (flags & 32) != 0) return new(_bytes![cell * 16 + offset], New_StackCellByteKind.SourceScalar);
        return new(null, New_StackCellByteKind.Unknown);
    }
    private byte? NewObserveWrittenStackByte(int cell, int offset) => NewObserveCellByte(cell, offset).Value;
    internal bool NewHasTableReferenceBacking => _cellWriteKinds is not null;
    internal void NewAllocateTableReferenceBacking()
    {
        Check(0);
        if (_cellWriteKinds is not null) return;
        var references = new Recovered_TableAtF8f6e8?[Capacity];
        var kinds = new byte[Capacity]; // NEW evidence: zero flags mean unknown; native cell bytes are not initialized.
        _tableReferences = references; _cellWriteKinds = kinds;
    }
    internal void Recovered_StoreTableAtF861d4(int cell, Recovered_TableAtF8f6e8 table)
    { NewDropUserdataReferenceForOtherWrite(cell); NewDropStringReferenceForOtherWrite(cell); NewDropClosureReferenceForTableWrite(cell); _tableReferences![cell] = table; _cellWriteKinds![cell] = (byte)((_cellWriteKinds[cell] & ~32) | 1); }
    internal void Recovered_StoreTypeAtF861df(int cell)
    { BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(cell * 16), 4); _cellWriteKinds![cell] |= 2; }
    private void NewReleaseStackTableReferences() { NewReleaseStackUserdataReferences(); NewReleaseStackStringReferences(); NewReleaseStackClosureReferences(); _tableReferences = null; _cellWriteKinds = null; }
}

public enum New_StackTablePushOutcome
{
    NormalPushEffectsCompleted, SourceStackStateUnavailable, SharedOwnerUnavailable,
    MetadataBudgetRejected, ManagedMetadataAllocationFailed, FreshTableAdmissionStopped,
    FreshTableCreationStopped, PendingOriginalErrorAtF89a38, PendingOriginalErrorAtF89a75,
    NewUnsupportedStackStateAfterTable, PreviousCallIncomplete
}
public readonly record struct New_StackTablePushResult(
    New_StackTablePushOutcome Outcome,
    Recovered_StackStorageOwner NewOwningStack,
    New_StackPosition? CapturedPosition,
    New_FreshTableAdmission? FreshAdmission,
    New_FreshTableOperation? FreshOperation,
    bool CapturedPayloadWritten,
    bool CurrentTypeWritten,
    bool LimitWritten,
    bool TopAdvanced)
{
    public bool NativeExecutionOccurred => false;
    public ulong? OriginalPointerReturn => null;
    // Table creation may have completed even when the outer push stopped at the original error boundary.
    public Recovered_TableAtF8f6e8? ProducedTable => FreshOperation?.ManagedNormalReturn;
    /// <summary>NEW cancellation only of a real incomplete table allocation. No completed table or stack write is undone.</summary>
    public void NewCancelFailedFreshTable(Recovered_StackStorageOwner owner)
    {
        if (!ReferenceEquals(owner, NewOwningStack) || Outcome != New_StackTablePushOutcome.FreshTableCreationStopped || FreshOperation is null)
            throw new InvalidOperationException("No matching incomplete owned fresh table to cancel.");
        FreshOperation.NewCancel(owner.Tables); // Can reclaim after stack disposal, provided the actual table owner is still live.
    }
}

public sealed partial class Recovered_StackStorageOwner
{
    private bool _newStackPushStopped;
    public long NewStackTableReferenceBackingBytes => _cells?.NewTableReferenceBackingBytes ?? 0;
    /// <summary>Finite f861af normal effects and proved first error prefix; NEW exclusive owner and metadata budget.</summary>
    public New_StackTablePushResult Recovered_PushNewTableAtF861af(long maximumReferenceBackingBytes = 16 * 1024 * 1024)
    {
        RequireLive();
        if (maximumReferenceBackingBytes is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumReferenceBackingBytes));
        if (_newStackPushStopped) return PushResult(New_StackTablePushOutcome.PreviousCallIncomplete);
        if (Tables.NewTagMutationUnavailable) return PushResult(New_StackTablePushOutcome.SharedOwnerUnavailable);
        // NEW memory/knownness admission. Public positions come only from the actual stack producer and this operation.
        if (!TryOwnStackPosition(_position00, out var captured) || captured.CellIndex + 1 >= _cells!.Capacity)
            return PushResult(New_StackTablePushOutcome.SourceStackStateUnavailable);
        long referenceBytes = checked((long)_cells.Capacity * (IntPtr.Size + 1));
        if (referenceBytes > maximumReferenceBackingBytes) return PushResult(New_StackTablePushOutcome.MetadataBudgetRejected, captured);
        if (!_cells.NewHasTableReferenceBacking)
        {
            try { _cells.NewAllocateTableReferenceBacking(); }
            catch (OutOfMemoryException) { return PushResult(New_StackTablePushOutcome.ManagedMetadataAllocationFailed, captured); }
        }
        // Source f861c0 captures old top before the table call. Actual table/root/b0 belong to the same borrowed owner.
        var begin = Tables.NewBeginFreshAtF8f6e8(0); // f861cf
        if (begin.Operation is null)
        { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.FreshTableAdmissionStopped, captured, begin.Admission); }
        var operation = begin.Operation;
        if (operation.NewAdvance(Tables) != New_FreshTablePhase.ManagedNormalCompletion)
        { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.FreshTableCreationStopped, captured, begin.Admission, operation); }
        var table = operation.ManagedNormalReturn!;
        captured.Storage.Recovered_StoreTableAtF861d4(captured.CellIndex, table);
        // Deliberately read current top again after the captured-slot payload store, as at f861dc.
        if (!TryOwnStackPosition(_position00, out var current))
        { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.NewUnsupportedStackStateAfterTable, captured, begin.Admission, operation, true); }
        current.Storage.Recovered_StoreTypeAtF861df(current.CellIndex);
        // f861e9 and f861f0 independently read top and limit only after both slot writes.
        if (!TryOwnStackPosition(_position00, out var comparedTop) || !TryOwnStackPosition(_limit10, out var limit))
        { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.NewUnsupportedStackStateAfterTable, captured, begin.Admission, operation, true, true); }
        if (comparedTop == limit)
        {
            // f88cca(1): same-allocation offsets make the QWORD subtraction / SAR4 exact in this bounded domain.
            long remaining = unchecked((long)limit.CellIndex * 16 - (long)comparedTop.CellIndex * 16) >> 4;
            if (remaining <= 1)
            {
                if (_size18.Value is not int size)
                { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.NewUnsupportedStackStateAfterTable, captured, begin.Admission, operation, true, true); }
                long end = (long)unchecked(size - 1); // f88d2f DWORD SUB1, f88d32 CDQE
                if (limit.CellIndex > end)
                { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.PendingOriginalErrorAtF89a75, captured, begin.Admission, operation, true, true); }
                int expandedIndex = checked(limit.CellIndex + 40);
                if (expandedIndex >= _cells.Capacity)
                { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.NewUnsupportedStackStateAfterTable, captured, begin.Admission, operation, true, true); }
                _limit10 = new(true, _cells.GetPosition(expandedIndex), 0xf88d5f);
                _newStackPushStopped = true;
                // f88d71 calls f89a38("stack overflow"). No callback/error transfer or normal return is fabricated.
                return PushResult(New_StackTablePushOutcome.PendingOriginalErrorAtF89a38, captured, begin.Admission, operation, true, true, true);
            }
        }
        // Source f8620e re-reads top before its final +16 store. No new required allocation follows table publication.
        if (!TryOwnStackPosition(_position00, out var finalTop) || finalTop.CellIndex + 1 >= _cells.Capacity)
        { _newStackPushStopped = true; return PushResult(New_StackTablePushOutcome.NewUnsupportedStackStateAfterTable, captured, begin.Admission, operation, true, true); }
        _position00 = new(true, _cells.GetPosition(finalTop.CellIndex + 1), 0xf86219);
        return PushResult(New_StackTablePushOutcome.NormalPushEffectsCompleted, captured, begin.Admission, operation, true, true, false, true);
    }
    private bool TryOwnStackPosition(New_StackPositionObservation observation, out New_StackPosition position)
    {
        if (_cells is not null && !_cells.NewStorageReleased && observation.IsKnown && observation.Position is New_StackPosition value && ReferenceEquals(value.Storage, _cells) && value.CellIndex >= 0 && value.CellIndex < _cells.Capacity)
        { position = value; return true; }
        position = default; return false;
    }
    private New_StackTablePushResult PushResult(New_StackTablePushOutcome outcome, New_StackPosition? captured = null,
        New_FreshTableAdmission? admission = null, New_FreshTableOperation? operation = null,
        bool payload = false, bool type = false, bool limit = false, bool top = false)
        => new(outcome, this, captured, admission, operation, payload, type, limit, top);
}
