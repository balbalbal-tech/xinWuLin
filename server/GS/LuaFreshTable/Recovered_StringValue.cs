using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_BucketStorageOwner
{
    internal bool NewOwnsLiveString(Recovered_StringAtF8ed61 value)
    {
        if (NewDisposed || value.NewStorageReleased || !ReferenceEquals(value.Owner, this)) return false;
        var node = _allOwnedStrings;
        for (int i = 0; i < _ownedStringCount && node is not null; i++, node = node.NewAllocationNext)
            if (ReferenceEquals(node, value)) return true;
        return false;
    }
}
public readonly record struct New_StackStringObservation(bool IsKnown, Recovered_StringAtF8ed61? String);
public sealed partial class Recovered_StackCells
{
    private Recovered_StringAtF8ed61?[]? _stringReferences;
    public long NewStringReferenceBackingBytes => (_stringReferences?.LongLength ?? 0) * IntPtr.Size;
    public New_StackStringObservation NewObserveStringReference(int cell)
    { Check(cell); return _cellWriteKinds is not null && (_cellWriteKinds[cell] & 8) != 0 ? new(true, _stringReferences![cell]) : new(false, null); }
    internal void NewAllocateStackStringReferences()
    { Check(0); _stringReferences ??= new Recovered_StringAtF8ed61?[Capacity]; }
    private void NewReleaseStackStringReferences() => _stringReferences = null;
    private void NewDropStringReferenceForOtherWrite(int cell)
    { if (_stringReferences is not null) _stringReferences[cell] = null; if (_cellWriteKinds is not null) _cellWriteKinds[cell] &= unchecked((byte)~8); }
    internal void Recovered_StoreStringAtF85a9d(int cell, Recovered_StringAtF8ed61 value)
    {
        NewDropUserdataReferenceForOtherWrite(cell);
        _tableReferences![cell] = null;
        if (_closureReferences is not null) _closureReferences[cell] = null;
        _stringReferences![cell] = value;
        _cellWriteKinds![cell] = (byte)((_cellWriteKinds[cell] & ~37) | 8);
    }
    internal void Recovered_StoreStringTypeAtF85aa8(int cell)
    { BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(cell * 16), 3); _cellWriteKinds![cell] |= 2; }
    internal void Recovered_CopyStringValueWord(int cell, New_TableNodePosition destination)
    {
        for (int i = 0; i < 8; i++)
            destination.Storage.NewStoreStringValueByte(destination.Index, i, _bytes![cell * 16 + i], NewObserveCellByte(cell, i).Kind);
    }
}

public enum New_StringPushOutcome
{
    NormalStringPushEffectsCompleted, SharedOwnerUnavailable, StackUnavailable,
    PreviousCallIncomplete, CStringUnavailable, StringProducerIncomplete, MetadataBudgetRejected,
    ManagedMetadataAllocationFailed, InternStopped, StringUnavailableAfterIntern,
    StackUnavailableAfterIntern, PendingOriginalErrorAtF89a38, PendingOriginalErrorAtF89a75
}
public readonly record struct New_StringPushResult(New_StringPushOutcome Outcome,
    New_StackPosition? CapturedPosition = null, Recovered_StringAtF8ed61? String = null,
    New_StringInternResult? Intern = null, New_StringResizeOperation? PendingIntern = null,
    bool PayloadWritten = false, bool TypeWritten = false, bool LimitWritten = false,
    bool TopAdvanced = false, uint? StoppedBeforeAddress = null)
{ public bool NativeExecutionOccurred => false; }

public sealed partial class Recovered_StackStorageOwner
{
    public long NewStackStringReferenceBackingBytes => _cells?.NewStringReferenceBackingBytes ?? 0;
    /// <summary>Non-null, NUL-terminated source branch only. The bytes before the first NUL go through the actual shared intern owner.</summary>
    public New_StringPushResult Recovered_PushStringAtF85aec(Recovered_BucketStorageOwner strings,
        ReadOnlySpan<byte> sourceCString, long maximumStringReferenceBytes = 16 * 1024 * 1024)
    {
        RequireLive(); ArgumentNullException.ThrowIfNull(strings);
        if (maximumStringReferenceBytes is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumStringReferenceBytes));
        if (_newStackPushStopped) return new(New_StringPushOutcome.PreviousCallIncomplete);
        if (Tables.NewTagMutationUnavailable || strings.NewDisposed || !ReferenceEquals(strings.Tables, Tables)) return new(New_StringPushOutcome.SharedOwnerUnavailable);
        if (strings.NewHasPendingStringResizeForNodeWrite) return new(New_StringPushOutcome.StringProducerIncomplete);
        int length = sourceCString.IndexOf((byte)0);
        if (length < 0) return new(New_StringPushOutcome.CStringUnavailable, StoppedBeforeAddress: 0xf85b18);
        if (!TryOwnStackPosition(_position00, out var captured) || !_cells!.NewHasTableReferenceBacking)
            return new(New_StringPushOutcome.StackUnavailable, StoppedBeforeAddress: 0xf85a83);
        if (checked((long)_cells.Capacity * IntPtr.Size) > maximumStringReferenceBytes)
            return new(New_StringPushOutcome.MetadataBudgetRejected, captured, StoppedBeforeAddress: 0xf85a98);
        try { _cells.NewAllocateStackStringReferences(); }
        catch (OutOfMemoryException) { return new(New_StringPushOutcome.ManagedMetadataAllocationFailed, captured, StoppedBeforeAddress: 0xf85a98); }
        // f85a83 captures the actual slot BEFORE f85a98 calls the string producer.
        var begin = strings.NewBeginStringAtF8ed61(sourceCString[..length]);
        var intern = begin.Operation?.NewAdvance(strings) ?? begin.Result;
        var value = intern.ManagedNormalReturn ?? begin.Operation?.InsertedObject;
        if (intern.Outcome is not (New_StringInternOutcome.ExistingObjectReturned or New_StringInternOutcome.NewObjectReturned))
            return StopStringPush(New_StringPushOutcome.InternStopped, captured, value, intern, begin.Operation, 0xf85a9d);
        if (value is null || !strings.NewOwnsLiveString(value))
            return StopStringPush(New_StringPushOutcome.StringUnavailableAfterIntern, captured, value, intern, begin.Operation, 0xf85a9d);
        captured.Storage.Recovered_StoreStringAtF85a9d(captured.CellIndex, value);
        if (!TryOwnStackPosition(_position00, out var current))
            return StopStringPush(New_StringPushOutcome.StackUnavailableAfterIntern, captured, value, intern, begin.Operation, 0xf85aa8, true);
        current.Storage.Recovered_StoreStringTypeAtF85aa8(current.CellIndex);
        if (!TryOwnStackPosition(_position00, out var compared) || !TryOwnStackPosition(_limit10, out var limit))
            return StopStringPush(New_StringPushOutcome.StackUnavailableAfterIntern, captured, value, intern, begin.Operation, 0xf85abd, true, true);
        if (compared == limit)
        {
            if (_size18.Value is not int size)
                return StopStringPush(New_StringPushOutcome.StackUnavailableAfterIntern, captured, value, intern, begin.Operation, 0xf85ace, true, true);
            if (limit.CellIndex > (long)unchecked(size - 1))
                return StopStringPush(New_StringPushOutcome.PendingOriginalErrorAtF89a75, captured, value, intern, begin.Operation, 0xf88d45, true, true);
            int expanded = checked(limit.CellIndex + 40);
            if (expanded >= _cells.Capacity)
                return StopStringPush(New_StringPushOutcome.StackUnavailableAfterIntern, captured, value, intern, begin.Operation, 0xf88d5f, true, true);
            _limit10 = new(true, _cells.GetPosition(expanded), 0xf88d5f);
            return StopStringPush(New_StringPushOutcome.PendingOriginalErrorAtF89a38, captured, value, intern, begin.Operation, 0xf88d71, true, true, true);
        }
        if (!TryOwnStackPosition(_position00, out var final) || final.CellIndex + 1 >= _cells.Capacity)
            return StopStringPush(New_StringPushOutcome.StackUnavailableAfterIntern, captured, value, intern, begin.Operation, 0xf85ad7, true, true);
        _position00 = new(true, _cells.GetPosition(final.CellIndex + 1), 0xf85ae2);
        return new(New_StringPushOutcome.NormalStringPushEffectsCompleted, captured, value, intern, begin.Operation, true, true, false, true);
    }
    private New_StringPushResult StopStringPush(New_StringPushOutcome outcome, New_StackPosition captured,
        Recovered_StringAtF8ed61? value, New_StringInternResult intern, New_StringResizeOperation? operation,
        uint address, bool payload = false, bool type = false, bool limit = false)
    { _newStackPushStopped = true; return new(outcome, captured, value, intern, operation, payload, type, limit, false, address); }
}

public sealed partial class Recovered_TableNodes
{
    private Recovered_StringAtF8ed61?[]? _stringValues;
    public long NewStringOnlyValueReferenceBackingBytes => (_stringValues?.LongLength ?? 0) * IntPtr.Size;
    public New_TableNodeReferenceObservation<Recovered_StringAtF8ed61> NewObserveStringValue(int index)
    { _ = GetPosition(index); return PointerKnown(index, 24) && _stringValues?[index] is { } value ? new(true, value) : new(false, null); }
    private void NewReleaseStringOnlyValues() => _stringValues = null;
    private void NewDropStringValueForClosureWrite(int index) { NewDropUserdataValueForOtherWrite(index); if (_stringValues is not null) _stringValues[index] = null; }
    internal void NewAllocateStringOnlyValues() => _stringValues ??= new Recovered_StringAtF8ed61?[Count];
    internal void NewStoreStringValueByte(int index, int offset, byte raw, New_StackCellByteKind kind)
    {
        _bytes![index * 40 + 16 + offset] = raw;
        _known![index * 40 + 16 + offset] = (byte)(kind == New_StackCellByteKind.SourceScalar ? New_TableByteKind.SourceScalar : New_TableByteKind.Unknown);
    }
    internal void Recovered_StringValueReferenceAtF92d50(int index, Recovered_StringAtF8ed61 value)
    { NewDropUserdataValueForOtherWrite(index); _closureValues![index] = null; _stringValues![index] = value; _known!.AsSpan(index * 40 + 24, 8).Fill((byte)New_TableByteKind.ManagedReference); }
}

public static partial class Recovered_TableNodeStrings
{
    /// <summary>Caller has performed the actual context/tag dispatch. String TValue copy stays above pure key placement.</summary>
    internal static New_TableNodeResult Recovered_WriteStringAtF92d36(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        Recovered_StringAtF8ed61 key, Recovered_StartupClosureOwner closures, New_TableNodePosition? existing,
        long stringReferenceBudget, long keyValueReferenceBudget, long linkBudget)
    {
        if (stringReferenceBudget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(stringReferenceBudget));
        var admission = Admit(owner, table, key, out var nodes, out int main);
        if (admission.HasValue) return new(admission.Value, null);
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);
        if (nodes!.NewStringWriteIncomplete) return new(New_TableNodeOutcome.PreviousWriteIncomplete, null);
        if (!ReferenceEquals(closures.Tables, owner) || closures.NewDisposed) return new(New_TableNodeOutcome.ForeignClosureOwner, null);
        if (checked((long)nodes.Count * IntPtr.Size) > stringReferenceBudget)
            return new(New_TableNodeOutcome.MetadataBudgetRejected, null, StoppedBeforeAddress: existing is null ? 0xf92d36U : 0xf92cc2U);
        try { nodes.NewAllocateStringOnlyValues(); }
        catch (OutOfMemoryException) { return new(New_TableNodeOutcome.ManagedMetadataAllocationFailed, null); }
        New_TableNodeResult placement;
        if (existing is { } position)
        {
            var lookup = Lookup(nodes, main, key);
            if (position.Storage != nodes || lookup.Outcome != New_TableNodeOutcome.ValuePositionReturned || lookup.Node != position || !nodes.NewHasStringValueReferences)
                return new(New_TableNodeOutcome.TableStateUnavailable, null);
            placement = lookup;
        }
        else
        {
            // The fixed tail has 64 nodes and ample free space. Other supported placement branches remain real;
            // an unexpected rehash stays pending and is never driven as though it held only closure values.
            var placed = PlaceKeyAtF8f9bc(owner, table, New_RehashKeySource.Global(key), closures, keyValueReferenceBudget, linkBudget, 8 * 1024 * 1024);
            placement = placed.Result;
            if (placement.Outcome != New_TableNodeOutcome.NewKeyPositionReturned) return placement;
        }
        var destination = placement.Node!.Value;
        var stack = closures.Stack;
        if (!stack.NewClosureStackAdmission(out var top) || top.CellIndex < 1)
            return Failed(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d3bU : 0xf92cc2U);
        var source = top.Storage.GetPosition(top.CellIndex - 1);
        uint type = 0;
        for (int i = 0; i < 4; i++)
        {
            var b = source.Storage.NewObserveCellByte(source.CellIndex, i);
            if (b.Kind != New_StackCellByteKind.SourceScalar || b.Value is not byte value)
                return Failed(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d46U : 0xf92cd1U);
            type |= (uint)value << (i * 8);
        }
        if (type != 3) return Failed(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d46U : 0xf92cd1U);
        source.Storage.Recovered_CopyStringValueWord(source.CellIndex, destination); // f92d49 / f92cd4
        // The payload read follows the first destination word store. A bad held reference preserves that word.
        var observed = source.Storage.NewObserveStringReference(source.CellIndex);
        if (!observed.IsKnown || observed.String is not { } str || !key.Owner.NewOwnsLiveString(str))
            return Failed(New_TableNodeOutcome.StringUnavailable, existing is null ? 0xf92d4cU : 0xf92cd7U, true);
        destination.Storage.Recovered_StringValueReferenceAtF92d50(destination.Index, str); // f92d50 / f92cdb
        return placement with { Outcome = existing is not null || !placement.KeyReferenceWritten ? New_TableNodeOutcome.NormalExistingValueCopied : placement.PredecessorNextWritten ? New_TableNodeOutcome.NormalRelocatedValueCopied : placement.ChainHeadWritten ? New_TableNodeOutcome.NormalChainValueCopied : New_TableNodeOutcome.NormalNilMainValueCopied, ValueFirstWordWritten = true, ValueReferenceWritten = true };
        New_TableNodeResult Failed(New_TableNodeOutcome why, uint address, bool word = false)
        { nodes.NewStopStringWrite(); return placement with { Outcome = why, ValueFirstWordWritten = word, StoppedBeforeAddress = address }; }
    }
}
