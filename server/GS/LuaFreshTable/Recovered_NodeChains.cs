namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_TableNodes
{
    // NEW same-storage positions. These integers are not numerical native pointer bits.
    private int[]? _nextIndices;
    public long NewNodeLinkBackingBytes => (_nextIndices?.LongLength ?? 0) * sizeof(int);
    internal void NewAllocateNodeLinks() { if (_nextIndices is null) _nextIndices = new int[Count]; }
    private void NewReleaseNodeLinks() => _nextIndices = null;
    public New_NodePositionObservation NewObserveNextAt20(int index)
    {
        _ = GetPosition(index); bool sourceNull = true, reference = true;
        for (int i = 0; i < 8; i++)
        {
            var b = ObserveByte(index, 32 + i);
            sourceNull &= b.Kind == New_TableByteKind.SourceNullPointer && b.Value == 0;
            reference &= b.Kind == New_TableByteKind.ManagedReference;
        }
        if (sourceNull) return new(true, null);
        if (reference && _nextIndices is not null && _nextIndices[index] >= 0 && _nextIndices[index] < Count)
            return new(true, GetPosition(_nextIndices[index]));
        return new(false, null);
    }
    internal void Recovered_NextCopyAtF8fafa(int index, New_TableNodePosition? next)
    {
        if (next is { } p)
        {
            if (!ReferenceEquals(p.Storage, this) || p.Index < 0 || p.Index >= Count || _nextIndices is null)
                throw new InvalidOperationException("NEW same-node-storage link admission.");
            _nextIndices[index] = p.Index;
            _known!.AsSpan(index * 40 + 32, 8).Fill((byte)New_TableByteKind.ManagedReference);
        }
        else
        {
            _bytes!.AsSpan(index * 40 + 32, 8).Clear();
            _known!.AsSpan(index * 40 + 32, 8).Fill((byte)New_TableByteKind.SourceNullPointer);
        }
    }
    internal void Recovered_NextInsertAtF8fb06(int index, New_TableNodePosition next)
        => Recovered_NextCopyAtF8fafa(index, next);
}

public static partial class Recovered_TableNodeStrings
{
    private static New_TableNodeResult LookupChain(Recovered_TableNodes nodes, int index, Recovered_StringAtF8ed61 key)
    {
        for (int visited = 0; visited < nodes.Count; visited++)
        {
            if (!nodes.TryReadNodeType(index, 0, out int type))
                return new(New_TableNodeOutcome.KeyTypeUnavailable, nodes.GetPosition(index), StoppedBeforeAddress: 0xf8f309);
            if (type == 3)
            {
                var existing = nodes.NewObserveStringKey(index);
                if (!existing.IsKnown || existing.Reference is null || existing.Reference.NewStorageReleased ||
                    !ReferenceEquals(existing.Reference.Owner, key.Owner))
                    return new(New_TableNodeOutcome.KeyIdentityUnavailable, nodes.GetPosition(index), StoppedBeforeAddress: 0xf8f314);
                if (ReferenceEquals(existing.Reference, key)) return new(New_TableNodeOutcome.ValuePositionReturned, nodes.GetPosition(index));
            }
            else if (type != 1) return new(New_TableNodeOutcome.UnsupportedKeyType, nodes.GetPosition(index), StoppedBeforeAddress: 0xf8f30b);
            var next = nodes.NewObserveNextAt20(index);
            if (!next.IsKnown) return new(New_TableNodeOutcome.NextPointerUnavailable, nodes.GetPosition(index), StoppedBeforeAddress: 0xf8f32c);
            if (next.Position is null) return new(New_TableNodeOutcome.NilSingletonReturned, nodes.GetPosition(index));
            index = next.Position.Value.Index;
        }
        return new(New_TableNodeOutcome.NewCyclicChainRejected, nodes.GetPosition(index), StoppedBeforeAddress: 0xf8f32c);
    }

    /// <summary>
    /// String/closure domain of the proved nil-main and inline-chain insertion branches.
    /// The older public bounded setter retains its original unsupported-collision contract.
    /// Displaced string/closure nodes relocate in source order; rehash remains a real retained-prefix stop.
    /// </summary>
    internal static New_TableNodeResult Recovered_WriteChainClosureAtF8f9bc(Recovered_TableOwner owner,
        Recovered_TableAtF8f6e8 table, Recovered_StringAtF8ed61 key, Recovered_StartupClosureOwner closures,
        long maximumReferenceBackingBytes, long maximumLinkBackingBytes)
    {
        if (maximumReferenceBackingBytes is < 0 or > 64 * 1024 * 1024 || maximumLinkBackingBytes is < 0 or > 64 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(maximumLinkBackingBytes));
        var admission = Admit(owner, table, key, out var nodes, out int main);
        if (admission.HasValue) return new(admission.Value, null);
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);
        if (nodes!.NewStringWriteIncomplete) return new(New_TableNodeOutcome.PreviousWriteIncomplete, nodes.GetPosition(main));
        var sourceAdmission = Capture(owner, closures, out var before);
        if (sourceAdmission.HasValue) return new(sourceAdmission.Value, null);
        if (checked((long)nodes.Count * 2 * IntPtr.Size) > maximumReferenceBackingBytes)
            return new(New_TableNodeOutcome.MetadataBudgetRejected, null);
        try { nodes.NewAllocateStringValueReferences(); }
        catch (OutOfMemoryException) { return new(New_TableNodeOutcome.ManagedMetadataAllocationFailed, null); }
        var lookup = LookupChain(nodes, main, key);
        if (lookup.Outcome is not (New_TableNodeOutcome.NilSingletonReturned or New_TableNodeOutcome.ValuePositionReturned))
        { nodes.NewStopStringWrite(); return lookup; }
        bool inserted = lookup.ReturnsOriginalNilSingleton, linked = false;
        int destination = inserted ? main : lookup.Node!.Value.Index;
        int moves = 0;
        New_NodeRelocationResult relocation = default;
        if (inserted)
        {
            nodes.TryReadNodeType(main, 0, out int type);
            if (type != 1)
            {
                var first = table.FirstFreeAt10;
                if (!first.IsKnown || first.Position is not { } free || !ReferenceEquals(free.Storage, nodes) ||
                    free.Index < 0 || free.Index >= nodes.Count || !nodes.TryReadNodeType(free.Index, 0, out int freeType) || freeType != 1)
                { nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.NewCollisionFirstFreeUnavailable, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fa53); }
                // Only positions in this SAME held array can replace the source unsigned address ordering.
                if (main > free.Index)
                {
                    var resident = nodes.NewObserveStringKey(main);
                    if (type != 3 || !resident.IsKnown || resident.Reference is null || resident.Reference.NewStorageReleased ||
                        !ReferenceEquals(resident.Reference.Owner, key.Owner))
                    { nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.KeyIdentityUnavailable, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fa77); }
                    int residentMain = (int)(resident.Reference.HashAt00 & unchecked((ulong)(long)(nodes.Count - 1)));
                    if (residentMain != main)
                    {
                        relocation = RelocateAtF8fa8a(nodes, nodes.GetPosition(main), free, residentMain, key.Owner, closures, maximumLinkBackingBytes);
                        if (!relocation.Completed)
                        { nodes.NewStopStringWrite(); return new(relocation.Stop!.Value, nodes.GetPosition(main), StoppedBeforeAddress: relocation.StoppedBefore); }
                    }
                }
                if (!relocation.Completed)
                {
                    var next = nodes.NewObserveNextAt20(main);
                    if (!next.IsKnown)
                    { nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.NextPointerUnavailable, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8faf2); }
                    if (checked((long)nodes.Count * sizeof(int)) > maximumLinkBackingBytes)
                        return new(New_TableNodeOutcome.NewLinkMetadataBudgetRejected, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fafa);
                    try { nodes.NewAllocateNodeLinks(); }
                    catch (OutOfMemoryException) { return new(New_TableNodeOutcome.ManagedMetadataAllocationFailed, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fafa); }
                    // Both real source next writes precede either key write.
                    nodes.Recovered_NextCopyAtF8fafa(free.Index, next.Position);
                    nodes.Recovered_NextInsertAtF8fb06(main, free);
                    destination = free.Index; linked = true;
                }
            }
            nodes.Recovered_KeyWordAtF8fb1d(destination);
            nodes.Recovered_KeyReferenceAtF8fb24(destination, key);
            // Read and scan actual firstfree AFTER key publication, preserving any partial scan on failure.
            while (true)
            {
                var first = table.FirstFreeAt10;
                if (!first.IsKnown || first.Position is not { } free || !ReferenceEquals(free.Storage, nodes) ||
                    free.Index < 0 || free.Index >= nodes.Count || !nodes.TryReadNodeType(free.Index, 0, out int scannedType))
                { nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.FirstFreeUnavailableAfterKey, nodes.GetPosition(destination), true, true, StoppedBeforeAddress: 0xf8fb28, ChainTailWritten: linked, ChainHeadWritten: linked, FirstFreeMoves: moves, PredecessorNextWritten: relocation.PredecessorWritten, RelocatedWordMask: relocation.WordMask, OldMainNextCleared: relocation.MainNextCleared, RelocatedFrom: relocation.From, RelocatedTo: relocation.To, RelocationPredecessor: relocation.Predecessor); }
                if (scannedType == 1) break;
                if (free.Index == 0)
                { nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.RehashUnimplementedAfterKey, nodes.GetPosition(destination), true, true, StoppedBeforeAddress: 0xf8fb7a, ChainTailWritten: linked, ChainHeadWritten: linked, FirstFreeMoves: moves, PredecessorNextWritten: relocation.PredecessorWritten, RelocatedWordMask: relocation.WordMask, OldMainNextCleared: relocation.MainNextCleared, RelocatedFrom: relocation.From, RelocatedTo: relocation.To, RelocationPredecessor: relocation.Predecessor); }
                table.SetFirstFree(nodes.GetPosition(free.Index - 1)); // f8fb65, actual forty-byte predecessor
                moves++;
            }
        }
        sourceAdmission = Capture(owner, closures, out var source);
        if (sourceAdmission.HasValue || source.Position != before.Position || !ReferenceEquals(source.Closure, before.Closure))
        { nodes.NewStopStringWrite(); return new(New_TableNodeOutcome.StackValueChangedAfterKey, nodes.GetPosition(destination), inserted, inserted, StoppedBeforeAddress: 0xf92d3b, ChainTailWritten: linked, ChainHeadWritten: linked, FirstFreeMoves: moves, PredecessorNextWritten: relocation.PredecessorWritten, RelocatedWordMask: relocation.WordMask, OldMainNextCleared: relocation.MainNextCleared, RelocatedFrom: relocation.From, RelocatedTo: relocation.To, RelocationPredecessor: relocation.Predecessor); }
        nodes.Recovered_ValueWordAtF92d49(destination, source.FirstWord);
        nodes.Recovered_ValueReferenceAtF92d50(destination, source.Closure);
        return new(relocation.Completed ? New_TableNodeOutcome.NormalRelocatedValueCopied : linked ? New_TableNodeOutcome.NormalChainValueCopied : inserted ? New_TableNodeOutcome.NormalNilMainValueCopied : New_TableNodeOutcome.NormalExistingValueCopied,
            nodes.GetPosition(destination), inserted, inserted, true, true, ChainTailWritten: linked, ChainHeadWritten: linked, FirstFreeMoves: moves, PredecessorNextWritten: relocation.PredecessorWritten, RelocatedWordMask: relocation.WordMask, OldMainNextCleared: relocation.MainNextCleared, RelocatedFrom: relocation.From, RelocatedTo: relocation.To, RelocationPredecessor: relocation.Predecessor);
    }
}

public static partial class Recovered_TableNodeStrings
{
    // NEW explicit wider domain. The historical seven-argument setter above stays intact.
    internal static New_GlobalRehashWriteResult Recovered_WriteWithRehashAtF92d36(Recovered_TableOwner owner,
        Recovered_TableAtF8f6e8 table, Recovered_StringAtF8ed61 key, Recovered_StartupClosureOwner closures,
        long referenceBudget, long linkBudget, long peakBudget)
    {
        var admission = Capture(owner, closures, out var before);
        if (admission.HasValue) return new(new(admission.Value, null), null);
        var sourceKey = New_RehashKeySource.Global(key);
        var placement = PlaceKeyAtF8f9bc(owner, table, sourceKey, closures, referenceBudget, linkBudget, peakBudget);
        var rehash = placement.Rehash;
        if (rehash is not null)
        {
            while (rehash.Phase is not (New_TableRehashPhase.Completed or New_TableRehashPhase.Stopped or New_TableRehashPhase.CancelledByNewOwnerDisposal))
                rehash.NewAdvance(owner);
            if (rehash.Phase != New_TableRehashPhase.Completed)
                return new(placement.Result with { Outcome = rehash.StopOutcome ?? New_TableNodeOutcome.NewRehashManagedStop, StoppedBeforeAddress = rehash.StoppedBeforeAddress }, rehash);
            // f8fb91: retry the CALLER'S still-live key after old nodes are actually released.
            placement = PlaceKeyAtF8f9bc(owner, table, sourceKey, closures, referenceBudget, linkBudget, peakBudget);
            if (placement.Rehash is not null) throw new InvalidOperationException("NEW second growth is outside the fixed domain.");
        }
        if (placement.Result.Outcome != New_TableNodeOutcome.NewKeyPositionReturned) return new(placement.Result, rehash);
        admission = Capture(owner, closures, out var source);
        var destination = placement.Result.Node!.Value;
        if (admission.HasValue || source.Position != before.Position || !ReferenceEquals(source.Closure, before.Closure))
        { destination.Storage.NewStopStringWrite(); return new(placement.Result with { Outcome = New_TableNodeOutcome.StackValueChangedAfterKey, StoppedBeforeAddress = 0xf92d3b }, rehash); }
        // Only this global layer copies the pending stack closure, exactly once after key placement completes.
        destination.Storage.Recovered_ValueWordAtF92d49(destination.Index, source.FirstWord);
        destination.Storage.Recovered_ValueReferenceAtF92d50(destination.Index, source.Closure);
        var outcome = rehash is not null ? New_TableNodeOutcome.NormalRehashedValueCopied :
            placement.Result.RelocatedWordMask != 0 ? New_TableNodeOutcome.NormalRelocatedValueCopied :
            placement.Result.ChainHeadWritten ? New_TableNodeOutcome.NormalChainValueCopied :
            placement.Result.KeyReferenceWritten ? New_TableNodeOutcome.NormalNilMainValueCopied : New_TableNodeOutcome.NormalExistingValueCopied;
        return new(placement.Result with { Outcome = outcome, ValueFirstWordWritten = true, ValueReferenceWritten = true }, rehash);
    }
}
