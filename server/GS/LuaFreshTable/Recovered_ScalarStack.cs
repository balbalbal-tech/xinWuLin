using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

public enum New_ScalarStackOutcome
{
    NormalEffectsCompleted, SourcePositionUnavailable, SourceSizeUnavailable, NewPositionOutsideOwnedStorage,
    MetadataBudgetRejected, ManagedMetadataAllocationFailed, PreviousCallIncomplete,
    PendingOriginalErrorAtF89a38, PendingOriginalErrorAtF89a75
}
public readonly record struct New_ScalarStackResult(New_ScalarStackOutcome Outcome, bool PayloadWritten = false,
    int TypeWrites = 0, int TopWrites = 0, bool LimitWritten = false, uint? LastStoreAddress = null,
    uint? StoppedBeforeAddress = null)
{
    public bool NativeExecutionOccurred => false;
    public bool OriginalErrorFunctionExecuted => false;
    public ulong? OriginalPointerReturn => null;
}

public sealed partial class Recovered_StackCells
{
    /// <summary>Payload knowledge is independent of the current tag: a later nil type store leaves these bits intact.</summary>
    public ulong? NewObserveScalarPayloadBits(int cell)
    {
        Check(cell);
        return _cellWriteKinds is not null && (_cellWriteKinds[cell] & 32) != 0 && (_cellWriteKinds[cell] & 29) == 0
            ? BinaryPrimitives.ReadUInt64LittleEndian(_bytes!.AsSpan(cell * 16 + 8, 8)) : null;
    }
    internal void Recovered_NumberPayloadAtF85a20(int cell, ulong bits)
    {
        // These are managed reference-view replacements, not native destructors or GC.
        NewDropClosureReferenceForTableWrite(cell); NewDropStringReferenceForOtherWrite(cell); NewDropUserdataReferenceForOtherWrite(cell);
        _tableReferences![cell] = null;
        BinaryPrimitives.WriteUInt64LittleEndian(_bytes!.AsSpan(cell * 16 + 8, 8), bits);
        _cellWriteKinds![cell] = (byte)((_cellWriteKinds[cell] & ~29) | 32);
    }
    internal void Recovered_ScalarTypeStore(int cell, int type)
    {
        BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(cell * 16, 4), type);
        _cellWriteKinds![cell] |= 2; // no payload/padding clear, including real typed references
    }
}

public sealed partial class Recovered_StackStorageOwner
{
    private static void NewValidateScalarBudget(long budget)
    { if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(budget)); }
    private New_ScalarStackOutcome NewScalarPosition(New_StackPositionObservation word, out New_StackPosition position)
        => NewReadInspectionPosition(word, out position) switch
        {
            New_StackInspectionOutcome.ValueReturned => New_ScalarStackOutcome.NormalEffectsCompleted,
            New_StackInspectionOutcome.NewPositionOutsideOwnedStorage => New_ScalarStackOutcome.NewPositionOutsideOwnedStorage,
            _ => New_ScalarStackOutcome.SourcePositionUnavailable
        };
    private New_ScalarStackOutcome NewScalarMetadata(long maximumBytes)
    {
        if (checked((long)_cells!.Capacity * (IntPtr.Size + 1)) > maximumBytes) return New_ScalarStackOutcome.MetadataBudgetRejected;
        try { _cells.NewAllocateTableReferenceBacking(); }
        catch (OutOfMemoryException) { return New_ScalarStackOutcome.ManagedMetadataAllocationFailed; }
        return New_ScalarStackOutcome.NormalEffectsCompleted;
    }
    private New_ScalarStackResult NewScalarStop(New_ScalarStackResult result)
    {
        if (result.PayloadWritten || result.TypeWrites != 0 || result.TopWrites != 0 || result.LimitWritten ||
            result.Outcome is New_ScalarStackOutcome.PendingOriginalErrorAtF89a38 or New_ScalarStackOutcome.PendingOriginalErrorAtF89a75)
            _newStackPushStopped = true;
        return result;
    }
    private New_ScalarStackResult Recovered_ScalarSpaceCheckAtF88cca(int requested)
    {
        var state = NewScalarPosition(_limit10, out var limit);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf88cdd);
        state = NewScalarPosition(_position00, out var top);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf88ce8);
        if ((long)limit.CellIndex - top.CellIndex > requested) return new(New_ScalarStackOutcome.NormalEffectsCompleted);
        state = NewScalarPosition(_limit10, out limit); // f88d09 independently rereads limit
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf88d09);
        // +08 is this actual live allocation's base. No native pointer is invented.
        if (_size18.Value is not int size) return new(New_ScalarStackOutcome.SourceSizeUnavailable, StoppedBeforeAddress: 0xf88d2c);
        if ((long)limit.CellIndex > (long)unchecked(size - 1))
            return NewScalarStop(new(New_ScalarStackOutcome.PendingOriginalErrorAtF89a75, StoppedBeforeAddress: 0xf88d45));
        state = NewScalarPosition(_limit10, out limit); // f88d50 read before source +0x280
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf88d50);
        long expanded = (long)limit.CellIndex + 40;
        if (expanded > _cells!.Capacity) return new(New_ScalarStackOutcome.NewPositionOutsideOwnedStorage, StoppedBeforeAddress: 0xf88d5f);
        _limit10 = new(true, new New_StackPosition(_cells, (int)expanded), 0xf88d5f);
        // This is the proved stored prefix, not a successful reserve expansion or error call.
        return NewScalarStop(new(New_ScalarStackOutcome.PendingOriginalErrorAtF89a38,
            LimitWritten: true, LastStoreAddress: 0xf88d5f, StoppedBeforeAddress: 0xf88d71));
    }

    public New_ScalarStackResult Recovered_PushNilAtF859b2(long maximumReferenceBackingBytes = 16 * 1024 * 1024)
        => Recovered_ScalarPush(false, 0, maximumReferenceBackingBytes);
    public New_ScalarStackResult Recovered_PushNumberAtF85a04(double value, long maximumReferenceBackingBytes = 16 * 1024 * 1024)
        => Recovered_ScalarPush(true, BitConverter.DoubleToUInt64Bits(value), maximumReferenceBackingBytes);

    private New_ScalarStackResult Recovered_ScalarPush(bool number, ulong bits, long maximumReferenceBackingBytes)
    {
        RequireLive(); NewValidateScalarBudget(maximumReferenceBackingBytes);
        if (_newStackPushStopped) return new(New_ScalarStackOutcome.PreviousCallIncomplete);
        var state = NewScalarPosition(_position00, out var captured);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: number ? 0xf85a19U : 0xf859c2U);
        if (captured.CellIndex >= _cells!.Capacity) return new(New_ScalarStackOutcome.NewPositionOutsideOwnedStorage, StoppedBeforeAddress: number ? 0xf85a20U : 0xf859c5U);
        state = NewScalarMetadata(maximumReferenceBackingBytes);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state);
        bool payload = false; uint? last = null;
        if (number)
        {
            captured.Storage.Recovered_NumberPayloadAtF85a20(captured.CellIndex, bits); payload = true; last = 0xf85a20;
            state = NewScalarPosition(_position00, out captured); // source type destination is a fresh top read
            if (state != New_ScalarStackOutcome.NormalEffectsCompleted || captured.CellIndex >= _cells.Capacity)
                return NewScalarStop(new(state == New_ScalarStackOutcome.NormalEffectsCompleted ? New_ScalarStackOutcome.NewPositionOutsideOwnedStorage : state,
                    payload, LastStoreAddress: last, StoppedBeforeAddress: 0xf85a28));
        }
        captured.Storage.Recovered_ScalarTypeStore(captured.CellIndex, number ? 2 : 1); last = number ? 0xf85a2bU : 0xf859c5U;
        state = NewScalarPosition(_position00, out var comparedTop);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return NewScalarStop(new(state, payload, 1, LastStoreAddress: last, StoppedBeforeAddress: number ? 0xf85a35U : 0xf859cfU));
        state = NewScalarPosition(_limit10, out var limit);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return NewScalarStop(new(state, payload, 1, LastStoreAddress: last, StoppedBeforeAddress: number ? 0xf85a3cU : 0xf859d6U));
        if (comparedTop == limit) // equality, not a new >= check
        {
            var checkedSpace = Recovered_ScalarSpaceCheckAtF88cca(1);
            if (checkedSpace.Outcome != New_ScalarStackOutcome.NormalEffectsCompleted)
                return NewScalarStop(checkedSpace with { PayloadWritten = payload, TypeWrites = 1, LastStoreAddress = checkedSpace.LastStoreAddress ?? last });
        }
        state = NewScalarPosition(_position00, out var finalTop);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted || finalTop.CellIndex >= _cells.Capacity)
            return NewScalarStop(new(state == New_ScalarStackOutcome.NormalEffectsCompleted ? New_ScalarStackOutcome.NewPositionOutsideOwnedStorage : state,
                payload, 1, LastStoreAddress: last, StoppedBeforeAddress: number ? 0xf85a5aU : 0xf859f4U));
        last = number ? 0xf85a65U : 0xf859ffU;
        _position00 = new(true, new New_StackPosition(_cells, finalTop.CellIndex + 1), last);
        return new(New_ScalarStackOutcome.NormalEffectsCompleted, payload, 1, 1, LastStoreAddress: last);
    }

    public New_ScalarStackResult Recovered_SetTopAtF85237(int index, long maximumReferenceBackingBytes = 16 * 1024 * 1024)
    {
        RequireLive(); NewValidateScalarBudget(maximumReferenceBackingBytes);
        if (_newStackPushStopped) return new(New_ScalarStackOutcome.PreviousCallIncomplete);
        New_ScalarStackOutcome state;
        if (index < 0)
        {
            state = NewScalarPosition(_position00, out var top);
            if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf8526c);
            long target = (long)top.CellIndex + index + 1; // widen before adding1; no DWORD wrap here
            if (target < 0 || target > _cells!.Capacity) return new(New_ScalarStackOutcome.NewPositionOutsideOwnedStorage, StoppedBeforeAddress: 0xf85285);
            _position00 = new(true, new New_StackPosition(_cells, (int)target), 0xf85285);
            return new(New_ScalarStackOutcome.NormalEffectsCompleted, TopWrites: 1, LastStoreAddress: 0xf85285);
        }
        state = NewScalarPosition(_position20, out var cbase);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf85250);
        state = NewScalarPosition(_position00, out var oldTop);
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf88df0);
        int extra = unchecked(index - (oldTop.CellIndex - cbase.CellIndex)); // original DWORD subtraction
        if (extra <= 0)
        {
            long target = (long)cbase.CellIndex + index;
            if (target < 0 || target > _cells!.Capacity) return new(New_ScalarStackOutcome.NewPositionOutsideOwnedStorage, StoppedBeforeAddress: 0xf88e2d);
            _position00 = new(true, new New_StackPosition(_cells, (int)target), 0xf88e2d);
            return new(New_ScalarStackOutcome.NormalEffectsCompleted, TopWrites: 1, LastStoreAddress: 0xf88e2d);
        }
        var checkedSpace = Recovered_ScalarSpaceCheckAtF88cca(extra);
        if (checkedSpace.Outcome != New_ScalarStackOutcome.NormalEffectsCompleted) return checkedSpace;
        state = NewScalarMetadata(maximumReferenceBackingBytes); // NEW metadata before the first source nil write
        if (state != New_ScalarStackOutcome.NormalEffectsCompleted) return new(state, StoppedBeforeAddress: 0xf88e4c);
        int written = 0;
        while (extra > 0)
        {
            state = NewScalarPosition(_position00, out var top);
            if (state != New_ScalarStackOutcome.NormalEffectsCompleted || top.CellIndex >= _cells!.Capacity)
                return NewScalarStop(new(state == New_ScalarStackOutcome.NormalEffectsCompleted ? New_ScalarStackOutcome.NewPositionOutsideOwnedStorage : state,
                    TypeWrites: written, TopWrites: written, LastStoreAddress: written == 0 ? null : 0xf88e5aU, StoppedBeforeAddress: 0xf88e49));
            top.Storage.Recovered_ScalarTypeStore(top.CellIndex, 1); // f88e4c, payload remains untouched
            _position00 = new(true, new New_StackPosition(_cells, top.CellIndex + 1), 0xf88e5a);
            written++; extra = unchecked(extra - 1);
        }
        return new(New_ScalarStackOutcome.NormalEffectsCompleted, TypeWrites: written, TopWrites: written, LastStoreAddress: 0xf88e5a);
    }
}
