namespace Jianxia2.Server.GS.LuaFreshTable;

public enum New_TableByteKind : byte { Unknown, SourceScalar, SourceNullPointer, ManagedReference }
public readonly record struct New_TableByteObservation(byte? Value, New_TableByteKind Kind);
public readonly record struct New_TableNodePosition(Recovered_TableNodes Storage, int Index);
public readonly record struct New_NodePositionObservation(bool IsKnown, New_TableNodePosition? Position);

public sealed record New_FreshTableLimits
{
    public int MaximumNodesPerTable { get; init; } = 65536;
    public int MaximumHeldTables { get; init; } = 256;
    public long MaximumOwnedBackingBytes { get; init; } = 8 * 1024 * 1024;
    internal void Validate()
    {
        if (MaximumNodesPerTable is < 4 or > 1048576 || MaximumHeldTables is < 1 or > 4096 ||
            MaximumOwnedBackingBytes is < 80 or > 64 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(New_FreshTableLimits));
    }
}

/// <summary>Actual owned 40-byte nodes plus byte-level evidence. No default payload bits become known.</summary>
public sealed partial class Recovered_TableNodes
{
    private byte[]? _bytes;
    private byte[]? _known;
    internal Recovered_TableNodes(int count) { Count = count; _bytes = new byte[checked(count * 40)]; _known = new byte[_bytes.Length]; }
    public int Count { get; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => _bytes is null ? 0 : 2L * _bytes.Length;
    public New_TableByteObservation ObserveByte(int index, int offset)
    {
        if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_TableNodes));
        if (index < 0 || index >= Count || offset < 0 || offset >= 40) throw new ArgumentOutOfRangeException();
        int at = checked(index * 40 + offset); var kind = (New_TableByteKind)_known![at];
        return new(kind is New_TableByteKind.Unknown or New_TableByteKind.ManagedReference ? null : _bytes[at], kind);
    }
    public New_TableNodePosition GetPosition(int index)
    {
        if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_TableNodes));
        if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
        return new(this, index);
    }
    internal void InitializeAtF8f5f2()
    {
        for (int i = 0; i < Count; i++)
        {
            int at = checked(i * 40);
            // f8f62f: value type first; f8f639: copy it into key type; f8f65a: next=null.
            System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(at + 16), 1);
            Array.Fill(_known!, (byte)New_TableByteKind.SourceScalar, at + 16, 4);
            _bytes.AsSpan(at + 16, 4).CopyTo(_bytes.AsSpan(at, 4));
            Array.Fill(_known!, (byte)New_TableByteKind.SourceScalar, at, 4);
            _bytes.AsSpan(at + 32, 8).Clear();
            Array.Fill(_known!, (byte)New_TableByteKind.SourceNullPointer, at + 32, 8);
        }
    }
    internal void NewReleaseBacking() { NewReleaseStringValueReferences(); _bytes = null; _known = null; }
}

/// <summary>Held source table header with real managed next/mark/storage identities, never native addresses.</summary>
public sealed class Recovered_TableAtF8f6e8
{
    private byte[]? _header = new byte[40];
    private byte[]? _known = new byte[40];
    private Recovered_TableAtF8f6e8? _next, _mark;
    private Recovered_TableNodes? _nodes;
    private New_TableNodePosition? _firstFree;
    internal Recovered_TableAtF8f6e8() { }
    public bool NewStorageReleased => _header is null;
    public long NewOwnedBackingBytes => _header is null ? 0 : 80 + (_nodes?.NewOwnedBackingBytes ?? 0);
    public Recovered_TableAtF8f6e8? NextAt18 { get { RequireLive(); return _next; } }
    public Recovered_TableAtF8f6e8? MarkAt20 { get { RequireLive(); return _mark; } }
    public Recovered_TableNodes? NodesAt00 { get { RequireLive(); return _nodes; } }
    public New_NodePositionObservation FirstFreeAt10 { get { RequireLive(); return new(_known![16] != (byte)New_TableByteKind.Unknown, _firstFree); } }
    public New_TableByteObservation ObserveHeaderByte(int offset)
    {
        RequireLive(); if (offset < 0 || offset >= 40) throw new ArgumentOutOfRangeException(nameof(offset));
        var kind = (New_TableByteKind)_known![offset];
        return new(kind is New_TableByteKind.Unknown or New_TableByteKind.ManagedReference ? null : _header![offset], kind);
    }
    public int ReadKnownInt32(int offset)
    {
        RequireLive(); if (offset != 8 && offset != 12) throw new ArgumentOutOfRangeException(nameof(offset));
        for (int i = 0; i < 4; i++) if (_known![offset + i] != (byte)New_TableByteKind.SourceScalar) throw new InvalidOperationException("Source DWORD is not known.");
        return System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(_header!.AsSpan(offset));
    }
    internal void WriteInt32(int offset, int value)
    {
        System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(_header!.AsSpan(offset), value);
        Array.Fill(_known!, (byte)New_TableByteKind.SourceScalar, offset, 4);
    }
    internal void SetNext(Recovered_TableAtF8f6e8? next) { _next = next; SetPointerKind(24, next is null); }
    internal void SetMarkSelf() { _mark = this; SetPointerKind(32, false); }
    internal void SetNodeNull() { _nodes = null; SetPointerKind(0, true); }
    internal void SetNodes(Recovered_TableNodes nodes) { _nodes = nodes; SetPointerKind(0, false); }
    internal void SetFirstFree(New_TableNodePosition position) { _firstFree = position; SetPointerKind(16, false); }
    private void SetPointerKind(int offset, bool isNull)
    {
        if (isNull) _header!.AsSpan(offset, 8).Clear();
        Array.Fill(_known!, (byte)(isNull ? New_TableByteKind.SourceNullPointer : New_TableByteKind.ManagedReference), offset, 8);
    }
    private void RequireLive() { if (_header is null) throw new ObjectDisposedException(nameof(Recovered_TableAtF8f6e8)); }
    internal void NewReleaseBacking()
    {
        _nodes?.NewReleaseBacking(); _nodes = null; _header = null; _known = null;
        _next = null; _mark = null; _firstFree = null;
    }
}

public enum New_FreshTableAdmission
{
    HeaderPublished,
    NegativeRequestWouldNotTerminateOriginalRounding,
    RoundedSizeReachesUnimplementedOriginalError,
    NodeCountBudgetRejected,
    HeldTableBudgetRejected,
    HeaderBackingBudgetRejected,
    ManagedHeaderAllocationFailed,
    AnotherOperationPending
}
public enum New_FreshTablePhase
{
    HeaderPublishedAwaitingNodes,
    NodeBackingBudgetUnavailable,
    ManagedNodeAllocationFailed,
    ManagedNormalCompletion,
    CancelledWithNewRollback,
    CancelledByNewOwnerDisposal
}
public readonly record struct New_FreshTableBeginResult(New_FreshTableAdmission Admission, New_FreshTableOperation? Operation);

/// <summary>NEW lifetime control around source-normal held writes; no callbacks can declare allocator/GC success.</summary>
public sealed class New_FreshTableOperation
{
    internal readonly Recovered_TableOwner Owner;
    internal readonly Recovered_TableAtF8f6e8? PreviousRoot;
    internal readonly ulong PreviousB0;
    internal readonly Recovered_TableAtF8f6e8 TableBody;
    internal New_FreshTableOperation(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        Recovered_TableAtF8f6e8? previousRoot, ulong previousB0, int requestedSize, int roundedCount)
    { Owner = owner; TableBody = table; PreviousRoot = previousRoot; PreviousB0 = previousB0; RequestedSize = requestedSize; RoundedNodeCount = roundedCount; }
    public int RequestedSize { get; }
    public int RoundedNodeCount { get; }
    public New_FreshTablePhase Phase { get; internal set; } = New_FreshTablePhase.HeaderPublishedAwaitingNodes;
    public Recovered_TableAtF8f6e8 Table => TableBody;
    /// <summary>No original native address is observed by this managed adapter, including on completion.</summary>
    public ulong? OriginalReturn => null;
    public Recovered_TableAtF8f6e8? ManagedNormalReturn => Phase == New_FreshTablePhase.ManagedNormalCompletion && !TableBody.NewStorageReleased ? TableBody : null;
    public New_FreshTablePhase NewAdvance(Recovered_TableOwner owner) => owner.Advance(this);
    public void NewCancel(Recovered_TableOwner owner) => owner.Cancel(this);
}

/// <summary>
/// A bounded table-root/accounting fragment, not a Lua state. Initial null-root and raw b0 are
/// explicit observations. Nonempty roots arise only from tables actually allocated by this owner.
/// Exclusive single-caller access is required. Original GC and error transfer are not implemented.
/// </summary>
public sealed partial class Recovered_TableOwner : IDisposable
{
    private readonly New_FreshTableLimits _limits;
    private Recovered_TableAtF8f6e8? _root;
    private New_FreshTableOperation? _active;
    private bool _disposed;
    private long _backing;
    private int _heldTables;
    private ulong _b0;
    private Recovered_TableOwner(ulong observedB0, New_FreshTableLimits limits) { limits.Validate(); _limits = limits; _b0 = observedB0; }
    public static Recovered_TableOwner NewFromObservedEmptyRoot(ulong observedB0, New_FreshTableLimits? limits = null)
        => new(observedB0, limits ?? new());
    public Recovered_TableAtF8f6e8? RootAt50 { get { RequireLive(); return _root; } }
    public ulong LastSourceAccountedAtB0 => _b0;
    public long NewOwnedBackingBytes => _backing;
    public int NewHeldTables => _heldTables;
    public bool NewDisposed => _disposed;

    public New_FreshTableBeginResult NewBeginFreshAtF8f6e8(int requestedSize)
    {
        RequireLive();
        if (_active is not null || _pendingRehash is not null) return new(New_FreshTableAdmission.AnotherOperationPending, null);
        // NEW preflight. Negative int32 CDQE->uint64 enters a nonterminating source rounding loop.
        if (requestedSize < 0) return new(New_FreshTableAdmission.NegativeRequestWouldNotTerminateOriginalRounding, null);
        ulong nodes = 4;
        while (nodes <= (ulong)requestedSize) nodes <<= 1; // exact f8b0a0 strict >, in admitted nonnegative domain
        if (nodes > 0x7ffffffd) return new(New_FreshTableAdmission.RoundedSizeReachesUnimplementedOriginalError, null);
        if (nodes > (ulong)_limits.MaximumNodesPerTable) return new(New_FreshTableAdmission.NodeCountBudgetRejected, null);
        if (_heldTables >= _limits.MaximumHeldTables) return new(New_FreshTableAdmission.HeldTableBudgetRejected, null);
        if (_limits.MaximumOwnedBackingBytes - _backing < 80) return new(New_FreshTableAdmission.HeaderBackingBudgetRejected, null);

        Recovered_TableAtF8f6e8? header = null;
        New_FreshTableOperation operation;
        try
        {
            header = new(); // NEW actual managed header backing, replacing only successful native allocation.
            operation = new(this, header, _root, _b0, requestedSize, checked((int)nodes));
        }
        catch (OutOfMemoryException)
        {
            header?.NewReleaseBacking();
            return new(New_FreshTableAdmission.ManagedHeaderAllocationFailed, null);
        }
        _active = operation; _backing += 80; _heldTables++;
        header.WriteInt32(8, 4);                // f8f715
        header.SetNext(_root);                 // f8f728
        _root = header;                        // f8f734 publication precedes node allocation
        header.SetMarkSelf();                  // f8f740
        header.WriteInt32(12, 0);               // f8f748
        _b0 = unchecked(_b0 + 40UL);            // f8f762, uint64 wrapping
        header.SetNodeNull();                  // f8f76d
        return new(New_FreshTableAdmission.HeaderPublished, operation);
    }

    internal New_FreshTablePhase Advance(New_FreshTableOperation operation)
    {
        ValidatePending(operation);
        if (operation.Phase != New_FreshTablePhase.HeaderPublishedAwaitingNodes)
            throw new InvalidOperationException("NEW failure boundary is terminal; cancel it rather than retrying as original success.");
        long bytes = checked(80L * operation.RoundedNodeCount);
        if (_limits.MaximumOwnedBackingBytes - _backing < bytes)
            return operation.Phase = New_FreshTablePhase.NodeBackingBudgetUnavailable;
        Recovered_TableNodes nodes;
        try { nodes = new(operation.RoundedNodeCount); }
        catch (OutOfMemoryException) { return operation.Phase = New_FreshTablePhase.ManagedNodeAllocationFailed; }
        // No callbacks/user code/callee stubs occur between these proved stores.
        var table = operation.TableBody;
        table.SetNodes(nodes);                  // f8f5e6 pointer publication
        _backing += bytes;
        nodes.InitializeAtF8f5f2();             // only two type DWORDs and next pointer per node
        _b0 = unchecked(_b0 + (ulong)(40L * operation.RoundedNodeCount)); // f8f6a4, prior fresh size is source0
        table.WriteInt32(12, operation.RoundedNodeCount); // f8f6b5
        table.SetFirstFree(nodes.GetPosition(operation.RoundedNodeCount - 1)); // f8f6dd
        operation.Phase = New_FreshTablePhase.ManagedNormalCompletion;
        _active = null;
        return operation.Phase;
    }

    internal void Cancel(New_FreshTableOperation operation)
    {
        ValidatePending(operation);
        // NEW rollback, never original f89a75/longjmp/GC behavior. The exclusive pending head is required.
        long bytes = operation.TableBody.NewOwnedBackingBytes;
        _root = operation.PreviousRoot; _b0 = operation.PreviousB0;
        operation.TableBody.NewReleaseBacking(); _backing -= bytes; _heldTables--;
        operation.Phase = New_FreshTablePhase.CancelledWithNewRollback; _active = null;
    }
    private void ValidatePending(New_FreshTableOperation operation)
    {
        RequireLive();
        if (!ReferenceEquals(operation.Owner, this) || !ReferenceEquals(operation, _active) || !ReferenceEquals(_root, operation.TableBody))
            throw new InvalidOperationException("NEW ownership/lifetime admission: operation is foreign, completed, cancelled or stale.");
    }
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(Recovered_TableOwner)); }
    public void Dispose()
    {
        if (_disposed) return;
        if (_active is not null) _active.Phase = New_FreshTablePhase.CancelledByNewOwnerDisposal;
        NewDisposePendingRehash();
        var current = _root;
        while (current is not null)
        {
            var next = current.NextAt18; current.NewReleaseBacking(); current = next;
        }
        _root = null; _active = null; _backing = 0; _heldTables = 0; _disposed = true;
        // LastSourceAccountedAtB0 remains a historical source observation; NEW disposal is not luaH_free.
    }
}
