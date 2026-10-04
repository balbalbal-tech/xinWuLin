namespace Jianxia2.Server.GS.LuaFreshTable;

public enum New_TableRehashPhase
{
    OldNodesHeld, NewNodesPublished, NodesInitialized, AccountingCharged, SizePublished,
    FirstFreePublished, Reinserting, ReadyToReleaseOld, Completed, Stopped, CancelledByNewOwnerDisposal
}
public readonly record struct New_RehashRowReceipt(int OldIndex, bool SkippedNil,
    New_TableNodePosition? Destination, bool KeyPlaced, bool ValueWordCopied, bool ValueReferenceCopied);

/// <summary>NEW owner-held lifetime receipt for the fixed32-to64 normal growth domain.</summary>
public sealed class New_TableRehashOperation
{
    internal readonly Recovered_TableOwner Owner;
    internal readonly Recovered_StartupClosureOwner Closures;
    internal readonly Recovered_BucketStorageOwner Strings;
    internal readonly long ReferenceBudget, LinkBudget, PeakBudget;
    private readonly New_RehashRowReceipt[] _rows = new New_RehashRowReceipt[32];
    private readonly uint[] _trace = new uint[256];
    private int _traceCount;
    internal New_TableRehashOperation(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        Recovered_TableNodes old, int used, Recovered_StartupClosureOwner closures,
        Recovered_BucketStorageOwner strings, long referenceBudget, long linkBudget, long peakBudget)
    { Owner = owner; Table = table; OldNodes = old; UsedValues = used; Closures = closures; Strings = strings; ReferenceBudget = referenceBudget; LinkBudget = linkBudget; PeakBudget = peakBudget; }
    public Recovered_TableAtF8f6e8 Table { get; }
    public Recovered_TableNodes OldNodes { get; }
    public Recovered_TableNodes? NewNodes { get; internal set; }
    public int OldSize => 32;
    public int NewSize => 64;
    public int UsedValues { get; }
    public New_TableNodePosition? OriginalTriggerPosition { get; internal set; }
    public Recovered_StringAtF8ed61? OriginalTriggerKey { get; internal set; }
    public New_TableRehashPhase Phase { get; internal set; } = New_TableRehashPhase.OldNodesHeld;
    public New_TableNodeOutcome? StopOutcome { get; internal set; }
    public uint? StoppedBeforeAddress { get; internal set; }
    public string? NewManagedExceptionType { get; internal set; }
    public New_TableNodeResult? LastPlacement { get; internal set; }
    public int NextOldIndex { get; internal set; }
    public int CopiedValues { get; internal set; }
    public int SkippedValues { get; internal set; }
    public bool SourceAccountingCharged { get; internal set; }
    public bool SourceOldBlockReleased { get; internal set; }
    public bool NewDisposed { get; internal set; }
    public long PeakOwnerNodeBackingBytes { get; internal set; }
    public New_RehashRowReceipt ObserveRow(int index) => index is >= 0 and < 32 ? _rows[index] : throw new ArgumentOutOfRangeException(nameof(index));
    public uint[] NewCopyTrace() => _trace.AsSpan(0, _traceCount).ToArray();
    internal void Step(uint address) { _trace[_traceCount++] = address; }
    internal void Row(New_RehashRowReceipt row) => _rows[row.OldIndex] = row;
    public New_TableRehashPhase NewAdvance(Recovered_TableOwner owner) => owner.NewAdvanceRehash(this);
    public bool NativeExecutionOccurred => false;
}

public sealed partial class Recovered_TableOwner
{
    private New_TableRehashOperation? _pendingRehash;
    public bool NewHasPendingTableRehash => _pendingRehash is not null;
    public long NewAllTableNodeBackingBytes
    {
        get
        {
            long bytes = _backing;
            var table = _root;
            for (int i = 0; i < _heldTables && table is not null; i++, table = table.NextAt18)
                if (table.NodesAt00 is { NewStorageReleased: false } nodes)
                    bytes += nodes.NewStringValueReferenceBackingBytes + nodes.NewNodeLinkBackingBytes;
            return bytes + NewDetachedNodeMetadataBytes;
        }
    }
    internal bool NewRehashPeakAllows(New_TableRehashOperation operation, long additional)
        => ReferenceEquals(_pendingRehash, operation) && NewAllTableNodeBackingBytes + additional <= operation.PeakBudget;
    internal void NewRecordRehashPeak(New_TableRehashOperation operation)
        => operation.PeakOwnerNodeBackingBytes = Math.Max(operation.PeakOwnerNodeBackingBytes, NewAllTableNodeBackingBytes);
    public long NewDetachedNodeMetadataBytes => _pendingRehash is { } p && !p.OldNodes.NewStorageReleased &&
        !ReferenceEquals(p.Table.NodesAt00, p.OldNodes) ? p.OldNodes.NewStringValueReferenceBackingBytes + p.OldNodes.NewNodeLinkBackingBytes : 0;
    internal bool NewOwnsRehashScope(New_TableRehashOperation scope, Recovered_TableAtF8f6e8 table)
        => !_disposed && ReferenceEquals(_pendingRehash, scope) && ReferenceEquals(scope.Owner, this) &&
           ReferenceEquals(scope.Table, table) && !table.NewStorageReleased && ReferenceEquals(table.NodesAt00, scope.NewNodes) &&
           scope.NewNodes is { NewStorageReleased: false } && table.ReadKnownInt32(12) == scope.NewSize &&
           scope.Phase is New_TableRehashPhase.FirstFreePublished or New_TableRehashPhase.Reinserting;
    internal New_TableRehashOperation? NewBeginRehashAtF8f87b(Recovered_TableAtF8f6e8 table,
        Recovered_StartupClosureOwner closures, Recovered_BucketStorageOwner strings,
        long referenceBudget, long linkBudget, long peakBudget, out New_TableNodeOutcome outcome)
    {
        outcome = New_TableNodeOutcome.SharedOwnerUnavailable;
        if (_disposed || _active is not null || _pendingRehash is not null || table.NewStorageReleased) return null;
        bool held = false; var header = _root;
        for (int i = 0; i < _heldTables && header is not null; i++, header = header.NextAt18)
            if (ReferenceEquals(header, table)) { held = true; break; }
        if (!held || !ReferenceEquals(closures.Tables, this) || !ReferenceEquals(strings.Tables, this)) return null;
        var old = table.NodesAt00;
        if (old is null || old.NewStorageReleased || old.Count != 32 || table.ReadKnownInt32(12) != 32)
        { outcome = New_TableNodeOutcome.NewRehashCapacityOutsideDomain; return null; }
        if (old.NewStringWriteIncomplete) { outcome = New_TableNodeOutcome.PreviousWriteIncomplete; return null; }
        int used = 0;
        for (int i = 0; i < old.Count; i++)
        {
            if (!old.TryReadNodeType(i, 16, out int type)) { outcome = New_TableNodeOutcome.NewRehashOldValueUnavailable; return null; }
            if (type != 1) used++;
        }
        // Actual f8f819 counts NON-NIL VALUES. Source f8f8c9 selects this growth at used >=24.
        if (used < 32 - 32 / 4) { outcome = New_TableNodeOutcome.NewRehashCapacityOutsideDomain; return null; }
        New_TableRehashOperation operation;
        try { operation = new(this, table, old, used, closures, strings, referenceBudget, linkBudget, peakBudget); }
        catch (OutOfMemoryException) { outcome = New_TableNodeOutcome.ManagedMetadataAllocationFailed; return null; }
        _pendingRehash = operation; NewRecordRehashPeak(operation); operation.Step(0xf8f8a7); operation.Step(0xf8f8e2);
        outcome = New_TableNodeOutcome.NewRehashPending; return operation;
    }
    private New_TableRehashPhase StopRehash(New_TableRehashOperation operation, New_TableNodeOutcome outcome, uint at)
    {
        operation.StopOutcome = outcome; operation.StoppedBeforeAddress = at;
        if (!operation.Table.NewStorageReleased && operation.Table.NodesAt00 is { NewStorageReleased: false } current) current.NewStopStringWrite();
        return operation.Phase = New_TableRehashPhase.Stopped;
    }
    internal New_TableRehashPhase NewAdvanceRehash(New_TableRehashOperation operation)
    {
        RequireLive();
        if (!ReferenceEquals(_pendingRehash, operation) || !ReferenceEquals(operation.Owner, this) ||
            operation.Phase is New_TableRehashPhase.Stopped or New_TableRehashPhase.Completed or New_TableRehashPhase.CancelledByNewOwnerDisposal)
            throw new InvalidOperationException("NEW rehash receipt is foreign or terminal.");
        try
        {
            if (operation.Closures.NewDisposed || operation.Strings.NewDisposed || operation.Table.NewStorageReleased)
                return StopRehash(operation, New_TableNodeOutcome.SharedOwnerUnavailable, 0xf8f93b);
            var table = operation.Table;
            switch (operation.Phase)
            {
                case New_TableRehashPhase.OldNodesHeld:
                    if (_limits.MaximumNodesPerTable < 64)
                        return StopRehash(operation, New_TableNodeOutcome.NewRehashNodeBudgetRejected, 0xf8f5da);
                    // NEW budget counts BOTH held raw/knownness blocks, plus reference/link slots separately.
                    // Object headers/runtime overhead are unknown; source net+1280 is not this budget.
                    const long bytes = 64 * 80;
                    if (_limits.MaximumOwnedBackingBytes - _backing < bytes || !NewRehashPeakAllows(operation, bytes))
                        return StopRehash(operation, New_TableNodeOutcome.NewRehashPeakBudgetRejected, 0xf8f5da);
                    Recovered_TableNodes nodes;
                    try { nodes = new(64); }
                    catch (OutOfMemoryException) { return StopRehash(operation, New_TableNodeOutcome.ManagedMetadataAllocationFailed, 0xf8f5da); }
                    operation.NewNodes = nodes; _backing += bytes;
                    table.SetNodes(nodes); NewRecordRehashPeak(operation); operation.Step(0xf8f5e6); // size remains32, firstfree still in OLD nodes
                    return operation.Phase = New_TableRehashPhase.NewNodesPublished;
                case New_TableRehashPhase.NewNodesPublished:
                    operation.NewNodes!.InitializeAtF8f5f2(); operation.Step(0xf8f5f2);
                    return operation.Phase = New_TableRehashPhase.NodesInitialized;
                case New_TableRehashPhase.NodesInitialized:
                    if (table.ReadKnownInt32(12) != operation.OldSize) return StopRehash(operation, New_TableNodeOutcome.TableStateUnavailable, 0xf8f67e);
                    _b0 = unchecked(_b0 + 40UL * (ulong)(operation.NewSize - table.ReadKnownInt32(12)));
                    operation.SourceAccountingCharged = true; operation.Step(0xf8f6a4);
                    return operation.Phase = New_TableRehashPhase.AccountingCharged;
                case New_TableRehashPhase.AccountingCharged:
                    table.WriteInt32(12, 64); operation.Step(0xf8f6b5);
                    return operation.Phase = New_TableRehashPhase.SizePublished;
                case New_TableRehashPhase.SizePublished:
                    table.SetFirstFree(operation.NewNodes!.GetPosition(63)); operation.Step(0xf8f6dd);
                    return operation.Phase = New_TableRehashPhase.FirstFreePublished;
                case New_TableRehashPhase.FirstFreePublished:
                case New_TableRehashPhase.Reinserting:
                    operation.Phase = New_TableRehashPhase.Reinserting;
                    int index = operation.NextOldIndex;
                    if (!operation.OldNodes.TryReadNodeType(index, 16, out int type))
                        return StopRehash(operation, New_TableNodeOutcome.NewRehashOldValueUnavailable, 0xf8f964);
                    operation.Step(0xf8f964);
                    if (type == 1)
                    { operation.Row(new(index, true, null, false, false, false)); operation.SkippedValues++; }
                    else
                    {
                        if (type != 5 || !operation.OldNodes.NewReadRehashKey(index, out var key))
                            return StopRehash(operation, New_TableNodeOutcome.NewRehashOldValueUnavailable, 0xf8f96c);
                        operation.Row(new(index, false, null, false, false, false));
                        var placement = Recovered_TableNodeStrings.PlaceKeyAtF8f9bc(this, table, key, operation.Closures,
                            operation.ReferenceBudget, operation.LinkBudget, operation.PeakBudget, operation);
                        operation.LastPlacement = placement.Result; operation.Step(0xf8f97e);
                        if (placement.Result.Outcome != New_TableNodeOutcome.NewKeyPositionReturned)
                            return StopRehash(operation, placement.Result.Outcome, placement.Result.StoppedBeforeAddress ?? 0xf8f983);
                        var destination = placement.Result.Node!.Value;
                        operation.Row(new(index, false, destination, true, false, false));
                        operation.OldNodes.Recovered_CopyRehashValueWordAtF8f98b(index, destination);
                        operation.Step(0xf8f98b); operation.Row(new(index, false, destination, true, true, false));
                        var oldValue = operation.OldNodes.NewObserveClosureValue(index);
                        bool valueHeld = false; var c = operation.Closures.RootAt48.Closure;
                        for (int i = 0; i < operation.Closures.NewHeldClosureCount && c is not null; i++, c = c.NextAt08)
                            if (ReferenceEquals(c, oldValue.Reference)) { valueHeld = true; break; }
                        if (!oldValue.IsKnown || oldValue.Reference is not { NewStorageReleased: false } || !valueHeld)
                            return StopRehash(operation, New_TableNodeOutcome.NewRehashOldValueUnavailable, 0xf8f98e);
                        operation.OldNodes.Recovered_CopyRehashValueReferenceAtF8f992(index, destination);
                        operation.Step(0xf8f992); operation.Row(new(index, false, destination, true, true, true));
                        operation.CopiedValues++;
                    }
                    operation.NextOldIndex++; operation.Step(0xf8f996);
                    if (operation.NextOldIndex == 32) operation.Phase = New_TableRehashPhase.ReadyToReleaseOld;
                    return operation.Phase;
                case New_TableRehashPhase.ReadyToReleaseOld:
                    operation.OldNodes.NewReleaseBacking(); _backing -= 32 * 80;
                    operation.SourceOldBlockReleased = true; operation.Step(0xf8f9b5);
                    _pendingRehash = null;
                    return operation.Phase = New_TableRehashPhase.Completed;
                default: throw new InvalidOperationException("NEW unexpected rehash phase.");
            }
        }
        catch (Exception error) when (error is OutOfMemoryException or InvalidOperationException or ArgumentException)
        {
            operation.NewManagedExceptionType = error.GetType().Name;
            return StopRehash(operation, New_TableNodeOutcome.NewRehashManagedStop, operation.StoppedBeforeAddress ?? 0xf8f9ba);
        }
    }
    private void NewDisposePendingRehash()
    {
        if (_pendingRehash is not { } operation) return;
        var current = operation.Table.NewStorageReleased ? null : operation.Table.NodesAt00;
        if (!ReferenceEquals(operation.OldNodes, current) && !operation.OldNodes.NewStorageReleased) operation.OldNodes.NewReleaseBacking();
        if (operation.NewNodes is { NewStorageReleased: false } next && !ReferenceEquals(next, current)) next.NewReleaseBacking();
        operation.NewDisposed = true; operation.Phase = New_TableRehashPhase.CancelledByNewOwnerDisposal;
        _pendingRehash = null; // current published nodes remain owned by the ordinary table disposal loop
    }
}
