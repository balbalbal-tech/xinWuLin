using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_ClosureAtF89ce4
{
    private Recovered_StringAtF8ed61?[]? _oneUpvalue;
    private Recovered_ClosureAtF89ce4(bool oneStringUpvalue)
    {
        if (!oneStringUpvalue) throw new ArgumentException("NEW fixed one-upvalue shape required.");
        _bytes = new byte[48]; _known = new byte[48]; _oneUpvalue = new Recovered_StringAtF8ed61?[1];
    }
    internal static Recovered_ClosureAtF89ce4 NewAllocateOneStringUpvalue() => new(true);
    public long NewOneUpvalueReferenceBackingBytes => (_oneUpvalue?.LongLength ?? 0) * IntPtr.Size;
    public New_StringReferenceObservation NewObserveUpvalueString()
    {
        RequireLive();
        if (_oneUpvalue is null) return new(false, null);
        for (int i = 40; i < 48; i++) if (_known!.Length <= i || _known[i] != (byte)New_ClosureByteKind.ManagedReference) return new(false, null);
        return new(true, _oneUpvalue![0]);
    }
    private void NewReleaseOneUpvalue() => _oneUpvalue = null;
    internal void Recovered_OneUpvalueCountAtF89d4e() => WriteWord(26, 1);
    internal void Recovered_OneUpvalueWordAtF9241e(ReadOnlySpan<byte> raw, ReadOnlySpan<byte> kinds)
    { raw.CopyTo(_bytes!.AsSpan(32, 8)); kinds.CopyTo(_known!.AsSpan(32, 8)); }
    internal void Recovered_OneUpvalueReferenceAtF92426(ReadOnlySpan<byte> raw, Recovered_StringAtF8ed61 value)
    { raw.CopyTo(_bytes!.AsSpan(40, 8)); _oneUpvalue![0] = value; _known!.AsSpan(40, 8).Fill((byte)New_ClosureByteKind.ManagedReference); }
    internal void Recovered_DeprecatedFunctionAtF924c8()
    { _function = Recovered_StartupFunctionIdentity.CompatibilityDeprecatedAtF96b0c; _known!.AsSpan(0, 8).Fill((byte)New_ClosureByteKind.SymbolicFunction); }
    internal bool NewHasCompleteOneStringUpvalue(Recovered_BucketStorageOwner strings)
        => _bytes?.Length == 48 && KindAt18 == 1 && UpvalueCountAt1A == 1 && FunctionAt00 == Recovered_StartupFunctionIdentity.CompatibilityDeprecatedAtF96b0c &&
           _known![32] == (byte)New_ClosureByteKind.SourceScalar && _known[33] == (byte)New_ClosureByteKind.SourceScalar &&
           _known[34] == (byte)New_ClosureByteKind.SourceScalar && _known[35] == (byte)New_ClosureByteKind.SourceScalar &&
           BinaryPrimitives.ReadInt32LittleEndian(_bytes.AsSpan(32)) == 3 && NewObserveUpvalueString().Reference is { } value && strings.NewOwnsLiveString(value);
}
public readonly record struct New_OneUpvalueClosureResult(New_StartupClosureOutcome Outcome,
    Recovered_ClosureAtF89ce4? Closure = null, bool RootPublished = false, bool CountWritten = false,
    bool CounterWritten = false, bool TopReducedByOne = false, bool UpvalueWordWritten = false,
    bool UpvalueReferenceWritten = false, bool StackPayloadWritten = false, bool StackTypeWritten = false,
    bool LimitWritten = false, bool TopAdvanced = false, bool FunctionWritten = false, bool KindWritten = false,
    uint? StoppedBeforeAddress = null)
{ public bool NativeExecutionOccurred => false; }

public sealed partial class Recovered_TableOwner
{ internal void Recovered_OneUpvalueChargeAtF89d68() => _b0 = unchecked(_b0 + 48UL); }
public sealed partial class Recovered_StartupClosureOwner
{
    private long NewSumHeldClosureBacking()
    {
        long bytes = 0; var node = _head;
        for (int i = 0; i < _count && node is not null; i++, node = node.NextAt08) bytes = checked(bytes + node.NewOwnedBackingBytes);
        return bytes;
    }
    internal New_OneUpvalueClosureResult Recovered_PushOneStringClosureAtF96b99(Recovered_BucketStorageOwner strings)
    {
        RequireLive();
        if (_stopped) return new(New_StartupClosureOutcome.PreviousCallIncomplete);
        if (Stack.NewDisposed || Tables.NewTagMutationUnavailable || strings.NewDisposed || !ReferenceEquals(strings.Tables, Tables) || strings.NewHasPendingStringResizeForNodeWrite)
            return new(New_StartupClosureOutcome.SharedOwnerUnavailable);
        if (!_rootKnown) return new(New_StartupClosureOutcome.RootNotInitialized);
        if (!Stack.NewClosureStackAdmission(out var captured) || captured.CellIndex < 1) return new(New_StartupClosureOutcome.StackUnavailable);
        if (_count >= _limits.MaximumHeldClosures || NewOwnedBackingBytes + 104 > _limits.MaximumOwnedBackingBytes)
            return new(New_StartupClosureOutcome.ClosureBudgetRejected, StoppedBeforeAddress: 0xf89d14);
        if (checked((long)captured.Storage.Capacity * (2 * IntPtr.Size + 1)) > _limits.MaximumStackReferenceBackingBytes)
            return new(New_StartupClosureOutcome.MetadataBudgetRejected, StoppedBeforeAddress: 0xf89d14);
        ulong b0 = Tables.LastSourceAccountedAtB0; var root = Tables.RootAt50;
        Recovered_ClosureAtF89ce4 closure;
        try { captured.Storage.NewAllocateClosureReferenceBacking(); closure = Recovered_ClosureAtF89ce4.NewAllocateOneStringUpvalue(); }
        catch (OutOfMemoryException) { return new(New_StartupClosureOutcome.ManagedAllocationFailed, StoppedBeforeAddress: 0xf89d14); }
        if (Stack.NewDisposed || Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != b0 || !ReferenceEquals(Tables.RootAt50, root) ||
            !Stack.NewClosureStackAdmission(out var current) || current != captured)
        { closure.NewRelease(); return new(New_StartupClosureOutcome.SharedStateChanged, StoppedBeforeAddress: 0xf89d29); }
        closure.Recovered_SetNextAtF89d29(_head);
        _head = closure; _rootStore = 0xf89d35; _count++;
        closure.Recovered_MarkAtF89d41(); closure.Recovered_OneUpvalueCountAtF89d4e();
        Tables.Recovered_OneUpvalueChargeAtF89d68();
        var push = Stack.Recovered_ConsumeOneStringAtF923d3(closure, strings);
        if (push.Outcome != New_StartupClosureOutcome.NormalClosurePushEffectsCompleted) { _stopped = true; return push; }
        closure.Recovered_DeprecatedFunctionAtF924c8(); closure.Recovered_KindAtF924cf();
        return push with { FunctionWritten = true, KindWritten = true };
    }
    internal bool NewOwnsCompleteOneUpvalue(Recovered_ClosureAtF89ce4 closure, Recovered_BucketStorageOwner strings)
    {
        if (_disposed || closure.NewStorageReleased || !ReferenceEquals(strings.Tables, Tables) || !closure.NewHasCompleteOneStringUpvalue(strings)) return false;
        var node = _head;
        for (int i = 0; i < _count && node is not null; i++, node = node.NextAt08) if (ReferenceEquals(node, closure)) return true;
        return false;
    }
}
public sealed partial class Recovered_StackCells
{
    internal void Recovered_OneUpvalueWordAtF9241e(int cell, Recovered_ClosureAtF89ce4 closure)
    {
        Span<byte> kinds = stackalloc byte[8];
        for (int i = 0; i < 8; i++) kinds[i] = (byte)(NewObserveCellByte(cell, i).Kind == New_StackCellByteKind.SourceScalar ? New_ClosureByteKind.SourceScalar : New_ClosureByteKind.Unknown);
        closure.Recovered_OneUpvalueWordAtF9241e(_bytes!.AsSpan(cell * 16, 8), kinds);
    }
    internal bool Recovered_OneUpvalueReferenceAtF92426(int cell, Recovered_ClosureAtF89ce4 closure, Recovered_BucketStorageOwner strings)
    {
        for (int i = 0; i < 4; i++) if (NewObserveCellByte(cell, i).Kind != New_StackCellByteKind.SourceScalar) return false;
        if (BinaryPrimitives.ReadInt32LittleEndian(_bytes!.AsSpan(cell * 16)) != 3) return false;
        var observed = NewObserveStringReference(cell);
        if (!observed.IsKnown || observed.String is not { } value || !strings.NewOwnsLiveString(value)) return false;
        closure.Recovered_OneUpvalueReferenceAtF92426(_bytes.AsSpan(cell * 16 + 8, 8), value); return true;
    }
    internal void Recovered_CompatibilityValueWordAtF92d49(int cell, New_TableNodePosition destination)
    {
        for (int i = 0; i < 8; i++) destination.Storage.NewStoreStringValueByte(destination.Index, i, _bytes![cell * 16 + i], NewObserveCellByte(cell, i).Kind);
    }
}
public sealed partial class Recovered_StackStorageOwner
{
    internal New_OneUpvalueClosureResult Recovered_ConsumeOneStringAtF923d3(Recovered_ClosureAtF89ce4 closure, Recovered_BucketStorageOwner strings)
    {
        var result = new New_OneUpvalueClosureResult(New_StartupClosureOutcome.NormalClosurePushEffectsCompleted, closure, true, true, true);
        if (!TryOwnStackPosition(_position00, out var top) || top.CellIndex < 1) return Stop(0xf923d7);
        _position00 = new(true, top.Storage.GetPosition(top.CellIndex - 1), 0xf923ef); result = result with { TopReducedByOne = true };
        // The source post-decrement loop reduces n=1 to0 before its only iteration: source[top+0] -> closure+32.
        if (!TryOwnStackPosition(_position00, out var source)) return Stop(0xf9241b);
        source.Storage.Recovered_OneUpvalueWordAtF9241e(source.CellIndex, closure); result = result with { UpvalueWordWritten = true };
        if (!source.Storage.Recovered_OneUpvalueReferenceAtF92426(source.CellIndex, closure, strings)) return Stop(0xf92422);
        result = result with { UpvalueReferenceWritten = true };
        if (!TryOwnStackPosition(_position00, out var payload)) return Stop(0xf9243e);
        payload.Storage.Recovered_StoreClosureAtF92445(payload.CellIndex, closure); result = result with { StackPayloadWritten = true };
        if (!TryOwnStackPosition(_position00, out var type)) return Stop(0xf9244d);
        type.Storage.Recovered_StoreClosureTypeAtF92450(type.CellIndex); result = result with { StackTypeWritten = true };
        if (!TryOwnStackPosition(_position00, out var compared) || !TryOwnStackPosition(_limit10, out var limit)) return Stop(0xf92465);
        if (compared == limit)
        {
            if (_size18.Value is not int size) return Stop(0xf92476);
            if (limit.CellIndex > (long)unchecked(size - 1)) return Stop(0xf88d45, New_StartupClosureOutcome.PendingOriginalErrorAtF89a75);
            int expanded = checked(limit.CellIndex + 40); if (expanded >= _cells!.Capacity) return Stop(0xf88d5f);
            _limit10 = new(true, _cells.GetPosition(expanded), 0xf88d5f); result = result with { LimitWritten = true };
            return Stop(0xf88d71, New_StartupClosureOutcome.PendingOriginalErrorAtF89a38);
        }
        if (!TryOwnStackPosition(_position00, out var final) || final.CellIndex + 1 >= _cells!.Capacity) return Stop(0xf9247f);
        _position00 = new(true, _cells.GetPosition(final.CellIndex + 1), 0xf9248a);
        return result with { TopAdvanced = true };
        New_OneUpvalueClosureResult Stop(uint address, New_StartupClosureOutcome outcome = New_StartupClosureOutcome.UnsupportedStackStateAfterPublication)
        { _newStackPushStopped = true; return result with { Outcome = outcome, StoppedBeforeAddress = address }; }
    }
}
public static partial class Recovered_TableNodeStrings
{
    internal static New_TableNodeResult Recovered_WriteCompatibilityClosureAtF92d36(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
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
        if (!value.IsKnown || value.Closure is not { } closure || !closures.NewOwnsCompleteOneUpvalue(closure, key.Owner))
            return Stop(New_TableNodeOutcome.ClosureUnavailable, existing is null ? 0xf92d4cU : 0xf92cd7U, true);
        position.Storage.Recovered_ValueReferenceAtF92d50(position.Index, closure);
        return placement with { Outcome = existing is not null || !placement.KeyReferenceWritten ? New_TableNodeOutcome.NormalExistingValueCopied : placement.PredecessorNextWritten ? New_TableNodeOutcome.NormalRelocatedValueCopied : placement.ChainHeadWritten ? New_TableNodeOutcome.NormalChainValueCopied : New_TableNodeOutcome.NormalNilMainValueCopied, ValueFirstWordWritten = true, ValueReferenceWritten = true };
        New_TableNodeResult Stop(New_TableNodeOutcome outcome, uint address, bool word = false)
        { nodes.NewStopStringWrite(); return placement with { Outcome = outcome, StoppedBeforeAddress = address, ValueFirstWordWritten = word }; }
    }
}
