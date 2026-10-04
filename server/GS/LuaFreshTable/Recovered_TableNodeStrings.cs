using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

public enum New_TableNodeOutcome
{
    ValuePositionReturned, NilSingletonReturned, NormalNilMainValueCopied, NormalExistingValueCopied,
    SharedOwnerUnavailable, ForeignTable, TableStateUnavailable, ForeignStringOwner, StringUnavailable,
    KeyTypeUnavailable, UnsupportedKeyType, KeyIdentityUnavailable, NextPointerUnavailable,
    UnsupportedNonNullNext, CollisionBranchUnimplemented, FirstFreeUnavailableAfterKey,
    FirstFreeScanUnimplementedAfterKey, RehashUnimplementedAfterKey, PreviousWriteIncomplete,
    ForeignClosureOwner, ClosureUnavailable, StackValueUnavailable, MetadataBudgetRejected,
    ManagedMetadataAllocationFailed, StackValueChangedAfterKey, StringProducerIncomplete, NormalChainValueCopied, NewCyclicChainRejected,
    NewCollisionFirstFreeUnavailable, RelocationBranchUnimplemented, NewLinkMetadataBudgetRejected, NormalRelocatedValueCopied,
    NewRelocationSourceUnavailable, NewRelocationPredecessorUnavailable, NewKeyPositionReturned, NewRehashPending,
    NewRehashCapacityOutsideDomain, NewRehashOldValueUnavailable, NewRehashNodeBudgetRejected,
    NewRehashPeakBudgetRejected, NewRehashManagedStop, NewNestedRehashUnsupported, NormalRehashedValueCopied
}
public readonly record struct New_TableNodeReferenceObservation<T>(bool IsKnown, T? Reference) where T : class;
public readonly record struct New_TableNodeResult(New_TableNodeOutcome Outcome, New_TableNodePosition? Node,
    bool KeyFirstWordWritten = false, bool KeyReferenceWritten = false,
    bool ValueFirstWordWritten = false, bool ValueReferenceWritten = false, uint? StoppedBeforeAddress = null,
    bool ChainTailWritten = false, bool ChainHeadWritten = false, int FirstFreeMoves = 0,
    bool PredecessorNextWritten = false, int RelocatedWordMask = 0, bool OldMainNextCleared = false,
    int? RelocatedFrom = null, int? RelocatedTo = null, int? RelocationPredecessor = null)
{
    public int? ValueByteOffset => Outcome is New_TableNodeOutcome.ValuePositionReturned or New_TableNodeOutcome.NormalNilMainValueCopied or New_TableNodeOutcome.NormalExistingValueCopied or New_TableNodeOutcome.NormalChainValueCopied or New_TableNodeOutcome.NormalRelocatedValueCopied or New_TableNodeOutcome.NewKeyPositionReturned or New_TableNodeOutcome.NormalRehashedValueCopied ? 16 : null;
    public bool ReturnsOriginalNilSingleton => Outcome == New_TableNodeOutcome.NilSingletonReturned;
    public ulong? OriginalPointerReturn => null;
    public bool NativeExecutionOccurred => false;
}

public sealed partial class Recovered_BucketStorageOwner
{
    // NEW composition admission: actual pending state survives awaiting, failed and abandoned resize prefixes.
    internal bool NewHasPendingStringResizeForNodeWrite => _pendingStringResize is not null;
}

/// <summary>NEW typed storage belongs to the actual nodes. Raw native pointer bits are never invented.</summary>
public sealed partial class Recovered_TableNodes
{
    private Recovered_StringAtF8ed61?[]? _stringKeys;
    private Recovered_ClosureAtF89ce4?[]? _closureValues;
    private bool _stringWriteStopped;
    public long NewStringValueReferenceBackingBytes =>
        ((_stringKeys?.LongLength ?? 0) + (_closureValues?.LongLength ?? 0)) * IntPtr.Size + NewStringOnlyValueReferenceBackingBytes + NewUserdataValueReferenceBackingBytes;
    public bool NewStringWriteIncomplete => _stringWriteStopped;
    public New_TableNodeReferenceObservation<Recovered_StringAtF8ed61> NewObserveStringKey(int index)
    {
        _ = GetPosition(index);
        return PointerKnown(index, 8) && _stringKeys?[index] is { } key ? new(true, key) : new(false, null);
    }
    public New_TableNodeReferenceObservation<Recovered_ClosureAtF89ce4> NewObserveClosureValue(int index)
    {
        _ = GetPosition(index);
        return PointerKnown(index, 24) && _closureValues?[index] is { } value ? new(true, value) : new(false, null);
    }
    private bool PointerKnown(int index, int offset)
    {
        for (int i = 0; i < 8; i++) if (_known![index * 40 + offset + i] != (byte)New_TableByteKind.ManagedReference) return false;
        return true;
    }
    internal bool TryReadNodeType(int index, int offset, out int type)
    {
        type = 0;
        for (int i = 0; i < 4; i++) if (_known![index * 40 + offset + i] != (byte)New_TableByteKind.SourceScalar) return false;
        type = BinaryPrimitives.ReadInt32LittleEndian(_bytes!.AsSpan(index * 40 + offset)); return true;
    }
    internal New_TableNodeOutcome ReadNullNext(int index)
    {
        for (int i = 0; i < 8; i++)
        {
            var v = ObserveByte(index, 32 + i);
            if (v.Kind == New_TableByteKind.ManagedReference) return New_TableNodeOutcome.UnsupportedNonNullNext;
            if (v.Kind != New_TableByteKind.SourceNullPointer || v.Value != 0) return New_TableNodeOutcome.NextPointerUnavailable;
        }
        return New_TableNodeOutcome.NilSingletonReturned;
    }
    internal bool NewHasStringValueReferences => _stringKeys is not null && _closureValues is not null;
    internal void NewAllocateStringValueReferences()
    {
        if (NewHasStringValueReferences) return;
        var keys = new Recovered_StringAtF8ed61?[Count];
        var values = new Recovered_ClosureAtF89ce4?[Count];
        _stringKeys = keys; _closureValues = values; // publish only after both actual arrays exist
    }
    internal void Recovered_KeyWordAtF8fb1d(int index)
    {
        int at = index * 40;
        // The caller's f92d15/f92d20 local key writes type3 and a string reference, not padding.
        BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(at), 3);
        _known!.AsSpan(at, 4).Fill((byte)New_TableByteKind.SourceScalar);
        _known.AsSpan(at + 4, 4).Fill((byte)New_TableByteKind.Unknown);
    }
    internal void Recovered_KeyReferenceAtF8fb24(int index, Recovered_StringAtF8ed61 key)
    { _stringKeys![index] = key; _known!.AsSpan(index * 40 + 8, 8).Fill((byte)New_TableByteKind.ManagedReference); }
    internal void Recovered_ValueWordAtF92d49(int index, New_NodeSourceWord source)
    {
        int at = index * 40 + 16;
        for (int i = 0; i < 8; i++)
        {
            bool known = (source.KnownMask & (1 << i)) != 0;
            if (known) _bytes![at + i] = unchecked((byte)(source.Bits >> (8 * i)));
            _known![at + i] = (byte)(known ? New_TableByteKind.SourceScalar : New_TableByteKind.Unknown);
        }
    }
    internal void Recovered_ValueReferenceAtF92d50(int index, Recovered_ClosureAtF89ce4 closure)
    { NewDropStringValueForClosureWrite(index); _closureValues![index] = closure; _known!.AsSpan(index * 40 + 24, 8).Fill((byte)New_TableByteKind.ManagedReference); }
    internal void NewStopStringWrite() => _stringWriteStopped = true;
    private void NewReleaseStringValueReferences() { NewReleaseUserdataValues(); NewReleaseStringOnlyValues(); _stringKeys = null; _closureValues = null; NewReleaseNodeLinks(); }
}
internal readonly record struct New_NodeSourceWord(ulong Bits, byte KnownMask);
internal readonly record struct New_NodeClosureSource(New_StackPosition Position, Recovered_ClosureAtF89ce4 Closure, New_NodeSourceWord FirstWord);

/// <summary>
/// Finite source branches on real held nodes, with NEW exclusive owner/knownness/budget admission.
/// No context selection, tag dispatch, stack pop, protected call or whole luaH_set is claimed.
/// </summary>
public static partial class Recovered_TableNodeStrings
{
    /// <summary>Read-only diagnostics may inspect a live inserted object whose intern operation has not returned normally.</summary>
    public static New_TableNodeResult Recovered_LookupAtF8f2c6(Recovered_TableOwner owner,
        Recovered_TableAtF8f6e8 table, Recovered_StringAtF8ed61 key)
    {
        var admission = Admit(owner, table, key, out var nodes, out int index);
        if (admission.HasValue) return new(admission.Value, null);
        return Lookup(nodes!, index, key);
    }
    public static New_TableNodeResult Recovered_WriteClosureAtF8f9bc(Recovered_TableOwner owner,
        Recovered_TableAtF8f6e8 table, Recovered_StringAtF8ed61 key,
        Recovered_StartupClosureOwner closureOwner, long maximumReferenceBackingBytes = 4 * 1024 * 1024)
    {
        if (maximumReferenceBackingBytes is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumReferenceBackingBytes));
        var admission = Admit(owner, table, key, out var nodes, out int index);
        if (admission.HasValue) return new(admission.Value, null);
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);
        if (nodes!.NewStringWriteIncomplete) return new(New_TableNodeOutcome.PreviousWriteIncomplete, nodes.GetPosition(index));
        var sourceAdmission = Capture(owner, closureOwner, out var before);
        if (sourceAdmission.HasValue) return new(sourceAdmission.Value, null);
        long required = checked((long)nodes.Count * 2 * IntPtr.Size);
        if (required > maximumReferenceBackingBytes) return new(New_TableNodeOutcome.MetadataBudgetRejected, null);
        try { nodes.NewAllocateStringValueReferences(); }
        catch (OutOfMemoryException) { return new(New_TableNodeOutcome.ManagedMetadataAllocationFailed, null); }
        var lookup = Lookup(nodes, index, key);
        if (lookup.Outcome is not (New_TableNodeOutcome.NilSingletonReturned or New_TableNodeOutcome.ValuePositionReturned))
        { nodes.NewStopStringWrite(); return lookup; }
        bool inserted = lookup.Outcome == New_TableNodeOutcome.NilSingletonReturned;
        if (!inserted) index = lookup.Node!.Value.Index; // actual chain hit, not necessarily the main slot
        if (inserted)
        {
            // Lookup already read the actual key type. A different string in the same main slot reaches collision handling.
            nodes.TryReadNodeType(index, 0, out int type);
            if (type != 1) { nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.CollisionBranchUnimplemented, nodes.GetPosition(index), StoppedBeforeAddress: 0xf8fa4f); }
            nodes.Recovered_KeyWordAtF8fb1d(index);
            nodes.Recovered_KeyReferenceAtF8fb24(index, key);
            // Original firstfree is read AFTER both key stores; a failed continuation keeps those actual effects.
            var first = table.FirstFreeAt10;
            if (!first.IsKnown || first.Position is not { } free || !ReferenceEquals(free.Storage, nodes) || free.Index < 0 || free.Index >= nodes.Count || !nodes.TryReadNodeType(free.Index, 0, out int freeType))
                return StopAfterKey(nodes, index, New_TableNodeOutcome.FirstFreeUnavailableAfterKey, 0xf8fb28);
            if (freeType != 1)
                return StopAfterKey(nodes, index, free.Index == 0 ? New_TableNodeOutcome.RehashUnimplementedAfterKey : New_TableNodeOutcome.FirstFreeScanUnimplementedAfterKey, free.Index == 0 ? 0xf8fb7aU : 0xf8fb41U);
            // f8fb35 nil branch returns mp+16. It does NOT move firstfree.
        }
        // f92d3b independently rereads the actual stack after the source setter branch returns its value slot.
        sourceAdmission = Capture(owner, closureOwner, out var source);
        if (sourceAdmission.HasValue || source.Position != before.Position || !ReferenceEquals(source.Closure, before.Closure))
        {
            nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.StackValueChangedAfterKey, nodes.GetPosition(index), inserted, inserted, StoppedBeforeAddress: 0xf92d3b);
        }
        nodes.Recovered_ValueWordAtF92d49(index, source.FirstWord);
        nodes.Recovered_ValueReferenceAtF92d50(index, source.Closure);
        return new(inserted ? New_TableNodeOutcome.NormalNilMainValueCopied : New_TableNodeOutcome.NormalExistingValueCopied,
            nodes.GetPosition(index), inserted, inserted, true, true);
    }
    private static New_TableNodeResult StopAfterKey(Recovered_TableNodes nodes, int index, New_TableNodeOutcome outcome, uint address)
    { nodes.NewStopStringWrite(); return new(outcome, nodes.GetPosition(index), true, true, StoppedBeforeAddress: address); }
    private static New_TableNodeResult Lookup(Recovered_TableNodes nodes, int index, Recovered_StringAtF8ed61 key)
        => LookupChain(nodes, index, key);
    private static New_TableNodeOutcome? Admit(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        Recovered_StringAtF8ed61 key, out Recovered_TableNodes? nodes, out int index)
    {
        ArgumentNullException.ThrowIfNull(owner); ArgumentNullException.ThrowIfNull(table); ArgumentNullException.ThrowIfNull(key);
        nodes = null; index = 0;
        if (owner.NewTagMutationUnavailable) return New_TableNodeOutcome.SharedOwnerUnavailable;
        if (table.NewStorageReleased) return New_TableNodeOutcome.TableStateUnavailable;
        bool found = false; var current = owner.RootAt50;
        for (int i = 0; i < owner.NewHeldTables && current is not null; i++, current = current.NextAt18)
            if (ReferenceEquals(current, table)) { found = true; break; }
        if (!found) return New_TableNodeOutcome.ForeignTable;
        if (!ReferenceEquals(key.Owner.Tables, owner)) return New_TableNodeOutcome.ForeignStringOwner;
        if (key.NewStorageReleased || key.Owner.NewDisposed) return New_TableNodeOutcome.StringUnavailable;
        nodes = table.NodesAt00;
        if (nodes is null || nodes.NewStorageReleased) return New_TableNodeOutcome.TableStateUnavailable;
        int size;
        try { size = table.ReadKnownInt32(12); }
        catch (InvalidOperationException) { return New_TableNodeOutcome.TableStateUnavailable; }
        if (size < 4 || size != nodes.Count || (size & (size - 1)) != 0) return New_TableNodeOutcome.TableStateUnavailable;
        ulong slot = key.HashAt00 & unchecked((ulong)(long)(size - 1)); // DWORD subtraction then CDQE, f8f2e7/f8f2ea
        if (slot >= (ulong)nodes.Count) return New_TableNodeOutcome.TableStateUnavailable;
        index = (int)slot; return null;
    }
    private static New_TableNodeOutcome? Capture(Recovered_TableOwner owner, Recovered_StartupClosureOwner closures, out New_NodeClosureSource value)
    {
        value = default;
        ArgumentNullException.ThrowIfNull(closures);
        if (!ReferenceEquals(closures.Tables, owner)) return New_TableNodeOutcome.ForeignClosureOwner;
        var stack = closures.Stack;
        if (closures.NewDisposed || stack.NewDisposed) return New_TableNodeOutcome.ClosureUnavailable;
        if (!stack.NewClosureStackAdmission(out _)) return New_TableNodeOutcome.StackValueUnavailable;
        var top = stack.PositionAt00;
        if (!top.IsKnown || top.Position is not { } position || !ReferenceEquals(stack.StorageAt08.Storage, position.Storage) || position.Storage.NewStorageReleased || position.CellIndex < 1 || position.CellIndex >= position.Storage.Capacity)
            return New_TableNodeOutcome.StackValueUnavailable;
        var source = position.Storage.GetPosition(position.CellIndex - 1);
        var reference = source.Storage.NewObserveClosureReference(source.CellIndex);
        if (!reference.IsKnown || reference.Closure is not { } closure || closure.NewStorageReleased || closure.KindAt18 != 1 || closure.UpvalueCountAt1A != 0 || !closure.NewHasProvedZeroUpvalueFunctionIdentity)
            return New_TableNodeOutcome.ClosureUnavailable;
        bool found = false; var node = closures.RootAt48.Closure;
        for (int i = 0; i < closures.NewHeldClosureCount && node is not null; i++, node = node.NextAt08)
            if (ReferenceEquals(node, closure)) { found = true; break; }
        if (!found) return New_TableNodeOutcome.ClosureUnavailable;
        ulong bits = 0; byte mask = 0;
        for (int i = 0; i < 8; i++)
        {
            var observed = source.Storage.NewObserveCellByte(source.CellIndex, i);
            if (observed.Kind == New_StackCellByteKind.SourceScalar && observed.Value is byte b)
            { bits |= (ulong)b << (8 * i); mask |= (byte)(1 << i); }
        }
        if ((mask & 15) != 15 || unchecked((uint)bits) != 5) return New_TableNodeOutcome.StackValueUnavailable;
        value = new(source, closure, new(bits, mask)); return null;
    }
}
