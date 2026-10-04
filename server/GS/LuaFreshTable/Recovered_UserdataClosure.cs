using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

internal static class Recovered_UserdataEntriesAt1c1e140
{
    internal static ReadOnlySpan<byte> Name(int index) => index switch
    {
        0 => "appendto"u8, 1 => "closefile"u8, 2 => "flush"u8, 3 => "openfile"u8, 4 => "read"u8,
        5 => "readfrom"u8, 6 => "seek"u8, 7 => "write"u8, 8 => "writeto"u8,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
    internal static Recovered_StartupFunctionIdentity Identity(int index) => index switch
    {
        0 => Recovered_StartupFunctionIdentity.UserdataAppendToAtF97c97,
        1 => Recovered_StartupFunctionIdentity.UserdataCloseFileAtF97973,
        2 => Recovered_StartupFunctionIdentity.UserdataFlushAtF9867e,
        3 => Recovered_StartupFunctionIdentity.UserdataOpenFileAtF97a65,
        4 => Recovered_StartupFunctionIdentity.UserdataReadAtF98157,
        5 => Recovered_StartupFunctionIdentity.UserdataReadFromAtF97c4b,
        6 => Recovered_StartupFunctionIdentity.UserdataSeekAtF9855b,
        7 => Recovered_StartupFunctionIdentity.UserdataWriteAtF983fa,
        8 => Recovered_StartupFunctionIdentity.UserdataWriteToAtF97c71,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
}
public sealed partial class Recovered_BucketStorageOwner
{
    internal bool NewOwnsLiveUserdata(Recovered_UserdataAtF8eece value)
        => !_disposed && ReferenceEquals(value.Owner, this) && ReferenceEquals(_ownedUserdata, value) && !value.NewStorageReleased;
}
public sealed partial class Recovered_ClosureAtF89ce4
{
    private Recovered_UserdataAtF8eece?[]? _userdataUpvalue;
    private Recovered_ClosureAtF89ce4(Recovered_UserdataAtF8eece shape)
    {
        ArgumentNullException.ThrowIfNull(shape);
        _bytes = new byte[48]; _known = new byte[48]; _userdataUpvalue = new Recovered_UserdataAtF8eece?[1];
        // The slot starts unknown and empty. The actual source TValue copy supplies its reference later.
    }
    internal static Recovered_ClosureAtF89ce4 NewAllocateOneUserdataUpvalue(Recovered_UserdataAtF8eece shape) => new(shape);
    public long NewUserdataUpvalueReferenceBackingBytes => (_userdataUpvalue?.LongLength ?? 0) * IntPtr.Size;
    public New_UserdataReferenceObservation NewObserveUpvalueUserdata()
    {
        RequireLive(); if (_userdataUpvalue is null) return new(false, null);
        for (int i = 40; i < 48; i++) if (_known![i] != (byte)New_ClosureByteKind.ManagedReference) return new(false, null);
        return new(true, _userdataUpvalue[0]);
    }
    private void NewReleaseUserdataUpvalue() => _userdataUpvalue = null;
    internal void Recovered_UserdataUpvalueAtF92426(ReadOnlySpan<byte> raw, Recovered_UserdataAtF8eece value)
    { raw.CopyTo(_bytes!.AsSpan(40, 8)); _userdataUpvalue![0] = value; _known!.AsSpan(40, 8).Fill((byte)New_ClosureByteKind.ManagedReference); }
    internal void Recovered_UserdataFunctionAtF924c8(int index)
    { _function = Recovered_UserdataEntriesAt1c1e140.Identity(index); _known!.AsSpan(0, 8).Fill((byte)New_ClosureByteKind.SymbolicFunction); }
    internal bool NewHasCompleteUserdataUpvalue(Recovered_BucketStorageOwner owner)
    {
        if (_bytes?.Length != 48 || KindAt18 != 1 || UpvalueCountAt1A != 1 ||
            _function is not (>= Recovered_StartupFunctionIdentity.UserdataAppendToAtF97c97 and <= Recovered_StartupFunctionIdentity.UserdataWriteToAtF97c71)) return false;
        for (int i = 32; i < 36; i++) if (_known![i] != (byte)New_ClosureByteKind.SourceScalar || _bytes[i] != 0) return false;
        return NewObserveUpvalueUserdata().Object is { } value && owner.NewOwnsLiveUserdata(value);
    }
}
public sealed partial class Recovered_StackCells
{
    internal void Recovered_DuplicateUserdataWordAtF85390(int source, New_StackPosition destination)
    {
        Check(source); destination.Storage.Check(destination.CellIndex);
        _bytes!.AsSpan(source * 16, 8).CopyTo(destination.Storage._bytes!.AsSpan(destination.CellIndex * 16, 8));
        byte flags = _cellWriteKinds?[source] ?? 0;
        destination.Storage._cellWriteKinds![destination.CellIndex] = (byte)((destination.Storage._cellWriteKinds[destination.CellIndex] & ~2) | (flags & 2));
        // +4..+7 stay unknown, including when their owned raw bytes are nonzero.
    }
    internal bool Recovered_DuplicateUserdataReferenceAtF85397(int source, New_StackPosition destination,
        Recovered_BucketStorageOwner owner, Recovered_UserdataAtF8eece expected)
    {
        if (!Recovered_ReadTypeAtF86492(source, out int type) || type != 0) return false;
        var value = NewObserveUserdataReference(source);
        if (!value.IsKnown || !ReferenceEquals(value.Object, expected) || !owner.NewOwnsLiveUserdata(expected)) return false;
        _bytes!.AsSpan(source * 16 + 8, 8).CopyTo(destination.Storage._bytes!.AsSpan(destination.CellIndex * 16 + 8, 8));
        destination.Storage.Recovered_UserdataStackPayloadAtF86a15(destination.CellIndex, expected);
        return true;
    }
    internal bool Recovered_UserdataUpvalueReferenceAtF92426(int cell, Recovered_ClosureAtF89ce4 closure,
        Recovered_BucketStorageOwner owner, Recovered_UserdataAtF8eece expected)
    {
        if (!Recovered_ReadTypeAtF86492(cell, out int type) || type != 0) return false;
        var value = NewObserveUserdataReference(cell);
        if (!value.IsKnown || !ReferenceEquals(value.Object, expected) || !owner.NewOwnsLiveUserdata(expected)) return false;
        closure.Recovered_UserdataUpvalueAtF92426(_bytes!.AsSpan(cell * 16 + 8, 8), expected); return true;
    }
}
public enum New_UserdataCopyPhase { Admitted, DestinationCaptured, SourceLocated, WordCopied, ReferenceCopied, NormalReturn, Stopped }
public sealed class New_UserdataCopyResult
{
    public New_UserdataCopyPhase Phase { get; internal set; }
    public New_UserdataCopyPhase LastCompletedPhase { get; internal set; }
    public New_StackPosition? Destination { get; internal set; }
    public New_StackPosition? Source { get; internal set; }
    public bool WordCopied { get; internal set; }
    public bool ReferenceCopied { get; internal set; }
    public bool LimitWritten { get; internal set; }
    public bool TopAdvanced { get; internal set; }
    public uint? StoppedBeforeAddress { get; internal set; }
}
internal sealed record New_UserdataCopyOperation(Recovered_BucketStorageOwner Buckets, Recovered_UserdataAtF8eece Expected, New_UserdataCopyResult Result);
public sealed partial class Recovered_StackStorageOwner
{
    private New_UserdataCopyOperation? _userdataCopyOperation;
    internal New_UserdataCopyResult Recovered_DuplicateUserdataAtF85365(Recovered_BucketStorageOwner buckets, Recovered_UserdataAtF8eece expected)
    {
        var r = NewBeginUserdataCopy(buckets, expected);
        while (r.Phase is >= New_UserdataCopyPhase.Admitted and <= New_UserdataCopyPhase.ReferenceCopied) NewAdvanceUserdataCopy(_userdataCopyOperation!);
        return r;
    }
    internal New_UserdataCopyResult NewBeginUserdataCopy(Recovered_BucketStorageOwner buckets, Recovered_UserdataAtF8eece expected)
    {
        if (_disposed || _newStackPushStopped || Tables.NewTagMutationUnavailable || !ReferenceEquals(buckets.Tables, Tables) || buckets.NewDisposed ||
            buckets.NewHasPendingStringResizeForNodeWrite || _userdataCopyOperation?.Result.Phase is >= New_UserdataCopyPhase.Admitted and <= New_UserdataCopyPhase.ReferenceCopied)
            return new() { Phase = New_UserdataCopyPhase.Stopped, StoppedBeforeAddress = 0xf85365 };
        var r = new New_UserdataCopyResult(); _userdataCopyOperation = new(buckets, expected, r); return r;
    }
    internal void NewAdvanceUserdataCopy(New_UserdataCopyOperation operation)
    {
        if (!ReferenceEquals(operation, _userdataCopyOperation)) throw new InvalidOperationException("Foreign copy operation.");
        var r = operation.Result;
        if (r.Phase is New_UserdataCopyPhase.NormalReturn or New_UserdataCopyPhase.Stopped) return;
        if (_disposed || Tables.NewTagMutationUnavailable || operation.Buckets.NewDisposed || operation.Buckets.NewHasPendingStringResizeForNodeWrite)
        { Stop(0xf85365); return; }
        switch (r.Phase)
        {
            case New_UserdataCopyPhase.Admitted:
                if (!TryOwnStackPosition(_position00, out var dest) || !dest.Storage.NewHasTableReferenceBacking) { Stop(0xf85379); break; }
                r.Destination = dest; r.Phase = New_UserdataCopyPhase.DestinationCaptured; break;
            case New_UserdataCopyPhase.DestinationCaptured:
                if (!TryOwnStackPosition(_position00, out var current) || current.CellIndex < 1) { Stop(0xf84bfc); break; }
                r.Source = current.Storage.GetPosition(current.CellIndex - 1); r.Phase = New_UserdataCopyPhase.SourceLocated; break;
            case New_UserdataCopyPhase.SourceLocated:
                var source = r.Source!.Value; source.Storage.Recovered_DuplicateUserdataWordAtF85390(source.CellIndex, r.Destination!.Value);
                r.WordCopied = true; r.Phase = New_UserdataCopyPhase.WordCopied; break;
            case New_UserdataCopyPhase.WordCopied:
                var input = r.Source!.Value;
                if (!input.Storage.Recovered_DuplicateUserdataReferenceAtF85397(input.CellIndex, r.Destination!.Value, operation.Buckets, operation.Expected)) { Stop(0xf85393); break; }
                r.ReferenceCopied = true; r.Phase = New_UserdataCopyPhase.ReferenceCopied; break;
            case New_UserdataCopyPhase.ReferenceCopied:
                if (!NewUserdataLimitAndTop(0xf853aa, 0xf853c4, 0xf853cf, out bool limitWritten, out uint? stop)) { r.LimitWritten = limitWritten; Stop(stop!.Value); break; }
                r.TopAdvanced = true; r.Phase = New_UserdataCopyPhase.NormalReturn; break;
        }
        if (r.Phase != New_UserdataCopyPhase.Stopped) r.LastCompletedPhase = r.Phase;
        void Stop(uint at) { _newStackPushStopped = true; r.Phase = New_UserdataCopyPhase.Stopped; r.StoppedBeforeAddress = at; }
    }
    internal bool NewUserdataLimitAndTop(uint compareAt, uint finalReadAt, uint storeAt, out bool limitWritten, out uint? stop)
    {
        limitWritten = false; stop = null;
        if (!TryOwnStackPosition(_position00, out var top) || !TryOwnStackPosition(_limit10, out var limit)) { stop = compareAt; return false; }
        if (top == limit)
        {
            if (_size18.Value is not int size) { stop = 0xf88d45; return false; }
            if (limit.CellIndex > (long)unchecked(size - 1)) { stop = 0xf88d45; return false; }
            int expanded = checked(limit.CellIndex + 40); if (expanded >= _cells!.Capacity) { stop = 0xf88d5f; return false; }
            _limit10 = new(true, _cells.GetPosition(expanded), 0xf88d5f); limitWritten = true; stop = 0xf88d71; return false;
        }
        if (!TryOwnStackPosition(_position00, out var final) || final.CellIndex + 1 >= _cells!.Capacity) { stop = finalReadAt; return false; }
        _position00 = new(true, _cells.GetPosition(final.CellIndex + 1), storeAt); return true;
    }
    internal bool Recovered_UserdataClosureReduceTopAtF923ef()
    {
        if (!TryOwnStackPosition(_position00, out var top) || top.CellIndex < 1) return false;
        _position00 = new(true, top.Storage.GetPosition(top.CellIndex - 1), 0xf923ef); return true;
    }
}
public enum New_UserdataClosurePhase { Admitted, Published, MarkWritten, CountWritten, Charged, TopReduced, WordCopied, ReferenceCopied, StackPayloadWritten, StackTypeWritten, TopAdvanced, FunctionWritten, NormalReturn, Stopped }
public sealed class New_UserdataClosureResult
{
    public New_UserdataClosurePhase Phase { get; internal set; }
    public New_UserdataClosurePhase LastCompletedPhase { get; internal set; }
    public New_StackPosition? UpvalueSource { get; internal set; }
    public Recovered_ClosureAtF89ce4? Closure { get; internal set; }
    public bool LimitWritten { get; internal set; }
    public uint? StoppedBeforeAddress { get; internal set; }
    public New_StartupClosureOutcome? Failure { get; internal set; }
}
internal sealed record New_UserdataClosureOperation(int Index, Recovered_BucketStorageOwner Buckets, Recovered_UserdataAtF8eece Expected, New_UserdataClosureResult Result);
public sealed partial class Recovered_StartupClosureOwner
{
    private New_UserdataClosureOperation? _userdataClosureOperation;
    internal New_UserdataClosureResult Recovered_PushUserdataClosureAtF9923c(int index, Recovered_BucketStorageOwner buckets, Recovered_UserdataAtF8eece expected)
    {
        var r = NewBeginUserdataClosure(index, buckets, expected);
        while (r.Phase is >= New_UserdataClosurePhase.Admitted and <= New_UserdataClosurePhase.FunctionWritten) NewAdvanceUserdataClosure(_userdataClosureOperation!);
        return r;
    }
    internal New_UserdataClosureResult NewBeginUserdataClosure(int index, Recovered_BucketStorageOwner buckets, Recovered_UserdataAtF8eece expected)
    {
        _ = Recovered_UserdataEntriesAt1c1e140.Identity(index);
        if (_disposed || _stopped || Stack.NewDisposed || Tables.NewTagMutationUnavailable || buckets.NewDisposed || !ReferenceEquals(buckets.Tables, Tables) ||
            buckets.NewHasPendingStringResizeForNodeWrite || _userdataClosureOperation?.Result.Phase is >= New_UserdataClosurePhase.Admitted and <= New_UserdataClosurePhase.FunctionWritten)
            return Reject(New_StartupClosureOutcome.SharedOwnerUnavailable);
        if (!_rootKnown) return Reject(New_StartupClosureOutcome.RootNotInitialized);
        if (!Stack.NewClosureStackAdmission(out var top) || top.CellIndex < 1) return Reject(New_StartupClosureOutcome.StackUnavailable);
        if (_count >= _limits.MaximumHeldClosures || NewOwnedBackingBytes + 104 > _limits.MaximumOwnedBackingBytes) return Reject(New_StartupClosureOutcome.ClosureBudgetRejected);
        if (checked((long)top.Storage.Capacity * (2 * IntPtr.Size + 1)) > _limits.MaximumStackReferenceBackingBytes) return Reject(New_StartupClosureOutcome.MetadataBudgetRejected);
        var r = new New_UserdataClosureResult(); _userdataClosureOperation = new(index, buckets, expected, r); return r;
        static New_UserdataClosureResult Reject(New_StartupClosureOutcome failure) => new() { Phase = New_UserdataClosurePhase.Stopped, Failure = failure, StoppedBeforeAddress = 0xf89d14 };
    }
    internal void NewAdvanceUserdataClosure(New_UserdataClosureOperation operation)
    {
        if (!ReferenceEquals(operation, _userdataClosureOperation)) throw new InvalidOperationException("Foreign closure operation.");
        var r = operation.Result;
        if (r.Phase is New_UserdataClosurePhase.NormalReturn or New_UserdataClosurePhase.Stopped) return;
        if (_disposed || Stack.NewDisposed || Tables.NewTagMutationUnavailable || operation.Buckets.NewDisposed || operation.Buckets.NewHasPendingStringResizeForNodeWrite)
        { Stop(0xf923d3, New_StartupClosureOutcome.SharedOwnerUnavailable); return; }
        var closure = r.Closure;
        switch (r.Phase)
        {
            case New_UserdataClosurePhase.Admitted:
                if (!Stack.NewClosureStackAdmission(out var captured)) { Stop(0xf89d14); break; }
                try { captured.Storage.NewAllocateClosureReferenceBacking(); closure = Recovered_ClosureAtF89ce4.NewAllocateOneUserdataUpvalue(operation.Expected); }
                catch (OutOfMemoryException) { Stop(0xf89d14, New_StartupClosureOutcome.ManagedAllocationFailed); break; }
                closure.Recovered_SetNextAtF89d29(_head); _head = closure; _rootStore = 0xf89d35; _count++;
                r.Closure = closure; r.Phase = New_UserdataClosurePhase.Published; break;
            case New_UserdataClosurePhase.Published: closure!.Recovered_MarkAtF89d41(); r.Phase = New_UserdataClosurePhase.MarkWritten; break;
            case New_UserdataClosurePhase.MarkWritten: closure!.Recovered_OneUpvalueCountAtF89d4e(); r.Phase = New_UserdataClosurePhase.CountWritten; break;
            case New_UserdataClosurePhase.CountWritten: Tables.Recovered_OneUpvalueChargeAtF89d68(); r.Phase = New_UserdataClosurePhase.Charged; break;
            case New_UserdataClosurePhase.Charged:
                if (!Stack.Recovered_UserdataClosureReduceTopAtF923ef()) { Stop(0xf923d7); break; }
                r.Phase = New_UserdataClosurePhase.TopReduced; break;
            case New_UserdataClosurePhase.TopReduced:
                if (!Stack.NewClosureStackAdmission(out var word)) { Stop(0xf9241b); break; }
                word.Storage.Recovered_OneUpvalueWordAtF9241e(word.CellIndex, closure!); r.UpvalueSource = word; r.Phase = New_UserdataClosurePhase.WordCopied; break;
            case New_UserdataClosurePhase.WordCopied:
                if (r.UpvalueSource is not { } reference || !reference.Storage.Recovered_UserdataUpvalueReferenceAtF92426(reference.CellIndex, closure!, operation.Buckets, operation.Expected)) { Stop(0xf92422); break; }
                r.Phase = New_UserdataClosurePhase.ReferenceCopied; break;
            case New_UserdataClosurePhase.ReferenceCopied:
                if (!Stack.NewClosureStackAdmission(out var payload)) { Stop(0xf9243e); break; }
                payload.Storage.Recovered_StoreClosureAtF92445(payload.CellIndex, closure!); r.Phase = New_UserdataClosurePhase.StackPayloadWritten; break;
            case New_UserdataClosurePhase.StackPayloadWritten:
                if (!Stack.NewClosureStackAdmission(out var type)) { Stop(0xf9244d); break; }
                type.Storage.Recovered_StoreClosureTypeAtF92450(type.CellIndex); r.Phase = New_UserdataClosurePhase.StackTypeWritten; break;
            case New_UserdataClosurePhase.StackTypeWritten:
                if (!Stack.NewUserdataLimitAndTop(0xf92465, 0xf9247f, 0xf9248a, out bool written, out uint? stop)) { r.LimitWritten = written; Stop(stop!.Value); break; }
                r.Phase = New_UserdataClosurePhase.TopAdvanced; break;
            case New_UserdataClosurePhase.TopAdvanced: closure!.Recovered_UserdataFunctionAtF924c8(operation.Index); r.Phase = New_UserdataClosurePhase.FunctionWritten; break;
            case New_UserdataClosurePhase.FunctionWritten: closure!.Recovered_KindAtF924cf(); r.Phase = New_UserdataClosurePhase.NormalReturn; break;
        }
        if (r.Phase != New_UserdataClosurePhase.Stopped) r.LastCompletedPhase = r.Phase;
        void Stop(uint address, New_StartupClosureOutcome failure = New_StartupClosureOutcome.UnsupportedStackStateAfterPublication)
        { _stopped = true; Stack.NewStopUserdataPush(); r.Phase = New_UserdataClosurePhase.Stopped; r.StoppedBeforeAddress = address; r.Failure = failure; }
    }
    internal bool NewOwnsCompleteUserdataClosure(Recovered_ClosureAtF89ce4 closure, Recovered_BucketStorageOwner buckets)
    {
        if (_disposed || closure.NewStorageReleased || !ReferenceEquals(buckets.Tables, Tables) || !closure.NewHasCompleteUserdataUpvalue(buckets)) return false;
        var node = _head;
        for (int i = 0; i < _count && node is not null; i++, node = node.NextAt08) if (ReferenceEquals(node, closure)) return true;
        return false;
    }
}

public static partial class Recovered_TableNodeStrings
{
    internal static New_TableNodeResult Recovered_WriteUserdataClosureAtF92d36(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        Recovered_StringAtF8ed61 key, Recovered_StartupClosureOwner closures, New_TableNodePosition? existing, long referenceBudget, long linkBudget)
    {
        var admission = Admit(owner, table, key, out var nodes, out int main);
        if (admission.HasValue) return new(admission.Value, null);
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);
        if (nodes!.NewStringWriteIncomplete) return new(New_TableNodeOutcome.PreviousWriteIncomplete, null);
        if (!ReferenceEquals(closures.Tables, owner) || closures.NewDisposed) return new(New_TableNodeOutcome.ForeignClosureOwner, null);
        New_TableNodeResult placement;
        if (existing is { } expected)
        {
            placement = Lookup(nodes, main, key);
            if (placement.Outcome != New_TableNodeOutcome.ValuePositionReturned || placement.Node != expected || !nodes.NewHasStringValueReferences)
                return new(New_TableNodeOutcome.TableStateUnavailable, null);
        }
        else
        {
            placement = PlaceKeyAtF8f9bc(owner, table, New_RehashKeySource.Global(key), closures, referenceBudget, linkBudget, 8 * 1024 * 1024).Result;
            if (placement.Outcome != New_TableNodeOutcome.NewKeyPositionReturned) return placement;
        }
        var position = placement.Node!.Value;
        if (!closures.Stack.NewClosureStackAdmission(out var top) || top.CellIndex < 1) return Stop(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d3bU : 0xf92cc2U);
        var source = top.Storage.GetPosition(top.CellIndex - 1);
        for (int i = 0; i < 4; i++)
        { var b = source.Storage.NewObserveCellByte(source.CellIndex, i); if (b.Kind != New_StackCellByteKind.SourceScalar || b.Value != (i == 0 ? 5 : 0)) return Stop(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d46U : 0xf92cd1U); }
        source.Storage.Recovered_CompatibilityValueWordAtF92d49(source.CellIndex, position);
        var value = source.Storage.NewObserveClosureReference(source.CellIndex);
        if (!value.IsKnown || value.Closure is not { } closure || !closures.NewOwnsCompleteUserdataClosure(closure, key.Owner))
            return Stop(New_TableNodeOutcome.ClosureUnavailable, existing is null ? 0xf92d4cU : 0xf92cd7U, true);
        position.Storage.Recovered_ValueReferenceAtF92d50(position.Index, closure);
        return placement with { Outcome = existing is not null || !placement.KeyReferenceWritten ? New_TableNodeOutcome.NormalExistingValueCopied : placement.PredecessorNextWritten ? New_TableNodeOutcome.NormalRelocatedValueCopied : placement.ChainHeadWritten ? New_TableNodeOutcome.NormalChainValueCopied : New_TableNodeOutcome.NormalNilMainValueCopied, ValueFirstWordWritten = true, ValueReferenceWritten = true };
        New_TableNodeResult Stop(New_TableNodeOutcome outcome, uint address, bool word = false)
        { nodes.NewStopStringWrite(); return placement with { Outcome = outcome, StoppedBeforeAddress = address, ValueFirstWordWritten = word }; }
    }
}
