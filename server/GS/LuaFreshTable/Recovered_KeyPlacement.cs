using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;
internal readonly record struct New_RehashKeySource(Recovered_StringAtF8ed61 Key, ulong Word, ulong WordKinds,
    ulong ReferenceWord, Recovered_TableNodes? SourceNodes = null, int SourceIndex = -1)
{
    internal static New_RehashKeySource Global(Recovered_StringAtF8ed61 key) => new(key, 3, 0x0000000001010101UL, 0);
}
internal readonly record struct New_KeyPlacementResult(New_TableNodeResult Result, New_TableRehashOperation? Rehash = null);
internal readonly record struct New_GlobalRehashWriteResult(New_TableNodeResult Result, New_TableRehashOperation? Rehash);
public sealed partial class Recovered_TableNodes
{
    internal bool NewReadRehashKey(int index, out New_RehashKeySource source)
    {
        source = default;
        if (!TryReadNodeType(index, 0, out int type) || type != 3) return false;
        var key = NewObserveStringKey(index);
        if (!key.IsKnown || key.Reference is null || key.Reference.NewStorageReleased) return false;
        source = new(key.Reference, BinaryPrimitives.ReadUInt64LittleEndian(_bytes!.AsSpan(index * 40)),
            BinaryPrimitives.ReadUInt64LittleEndian(_known!.AsSpan(index * 40)),
            BinaryPrimitives.ReadUInt64LittleEndian(_bytes.AsSpan(index * 40 + 8)), this, index);
        return true;
    }
    internal void Recovered_KeyViewWordAtF8fb1d(int index, New_RehashKeySource source)
    { BinaryPrimitives.WriteUInt64LittleEndian(_bytes!.AsSpan(index * 40), source.Word); BinaryPrimitives.WriteUInt64LittleEndian(_known!.AsSpan(index * 40), source.WordKinds); }
    internal void Recovered_KeyViewReferenceAtF8fb24(int index, New_RehashKeySource source)
    { BinaryPrimitives.WriteUInt64LittleEndian(_bytes!.AsSpan(index * 40 + 8), source.ReferenceWord); Recovered_KeyReferenceAtF8fb24(index, source.Key); }
    internal void Recovered_CopyRehashValueWordAtF8f98b(int index, New_TableNodePosition destination)
    {
        _bytes!.AsSpan(index * 40 + 16, 8).CopyTo(destination.Storage._bytes!.AsSpan(destination.Index * 40 + 16, 8));
        _known!.AsSpan(index * 40 + 16, 8).CopyTo(destination.Storage._known!.AsSpan(destination.Index * 40 + 16, 8));
    }
    internal void Recovered_CopyRehashValueReferenceAtF8f992(int index, New_TableNodePosition destination)
    {
        _bytes!.AsSpan(index * 40 + 24, 8).CopyTo(destination.Storage._bytes!.AsSpan(destination.Index * 40 + 24, 8));
        _known!.AsSpan(index * 40 + 24, 8).CopyTo(destination.Storage._known!.AsSpan(destination.Index * 40 + 24, 8));
        destination.Storage._closureValues![destination.Index] = _closureValues![index];
    }
}
public static partial class Recovered_TableNodeStrings
{
    /// <summary>Actual key-placement layer. It never reads the stack and never writes the incoming value.</summary>
    internal static New_KeyPlacementResult PlaceKeyAtF8f9bc(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        New_RehashKeySource sourceKey, Recovered_StartupClosureOwner closures, long referenceBudget, long linkBudget, long peakBudget,
        New_TableRehashOperation? scope = null)
    {
        var key = sourceKey.Key;
        Recovered_TableNodes? nodes; int main;
        if (scope is null)
        {
            var admission = Admit(owner, table, key, out nodes, out main);
            if (admission.HasValue) return new(new(admission.Value, null));
        }
        else
        {
            if (!owner.NewOwnsRehashScope(scope, table) || !ReferenceEquals(sourceKey.SourceNodes, scope.OldNodes) ||
                sourceKey.SourceIndex != scope.NextOldIndex || !ReferenceEquals(closures, scope.Closures) ||
                !ReferenceEquals(key.Owner, scope.Strings) || key.NewStorageReleased)
                return new(new(New_TableNodeOutcome.SharedOwnerUnavailable, null));
            nodes = scope.NewNodes!; main = (int)(key.HashAt00 & unchecked((ulong)(long)(table.ReadKnownInt32(12) - 1)));
        }
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(new(New_TableNodeOutcome.StringProducerIncomplete, null));
        if (nodes!.NewStringWriteIncomplete) return new(new(New_TableNodeOutcome.PreviousWriteIncomplete, nodes.GetPosition(main)));
        if (unchecked((uint)sourceKey.Word) != 3 || unchecked((uint)sourceKey.WordKinds) != 0x01010101)
            return new(new(New_TableNodeOutcome.KeyTypeUnavailable, null));
        if (!ReferenceEquals(closures.Tables, owner) || closures.NewDisposed) return new(new(New_TableNodeOutcome.ForeignClosureOwner, null));
        if (referenceBudget is < 0 or > 64 * 1024 * 1024 || linkBudget is < 0 or > 64 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(referenceBudget));
        if (checked((long)nodes.Count * 2 * IntPtr.Size) > referenceBudget)
            return new(new(New_TableNodeOutcome.MetadataBudgetRejected, null));
        if (scope is not null && !nodes.NewHasStringValueReferences && !owner.NewRehashPeakAllows(scope, (long)nodes.Count * 2 * IntPtr.Size))
            return new(new(New_TableNodeOutcome.NewRehashPeakBudgetRejected, null, StoppedBeforeAddress: 0xf8f9de));
        try { nodes.NewAllocateStringValueReferences(); if (scope is not null) owner.NewRecordRehashPeak(scope); }
        catch (OutOfMemoryException) { return new(new(New_TableNodeOutcome.ManagedMetadataAllocationFailed, null)); }
        var lookup = LookupChain(nodes, main, key);
        if (lookup.Outcome == New_TableNodeOutcome.ValuePositionReturned)
            return new(new(New_TableNodeOutcome.NewKeyPositionReturned, lookup.Node));
        if (!lookup.ReturnsOriginalNilSingleton) { nodes.NewStopStringWrite(); return new(lookup); }
        int destination = main, moves = 0; bool linked = false; New_NodeRelocationResult relocation = default;
        nodes.TryReadNodeType(main, 0, out int type);
        if (type != 1)
        {
            var first = table.FirstFreeAt10;
            if (!first.IsKnown || first.Position is not { } free || !ReferenceEquals(free.Storage, nodes) ||
                free.Index < 0 || free.Index >= nodes.Count || !nodes.TryReadNodeType(free.Index, 0, out int freeType) || freeType != 1)
            { nodes.NewStopStringWrite(); return new(new(New_TableNodeOutcome.NewCollisionFirstFreeUnavailable, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fa53)); }
            if (main > free.Index)
            {
                var resident = nodes.NewObserveStringKey(main);
                if (type != 3 || !resident.IsKnown || resident.Reference is null || resident.Reference.NewStorageReleased || !ReferenceEquals(resident.Reference.Owner, key.Owner))
                { nodes.NewStopStringWrite(); return new(new(New_TableNodeOutcome.KeyIdentityUnavailable, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fa77)); }
                int home = (int)(resident.Reference.HashAt00 & unchecked((ulong)(long)(nodes.Count - 1)));
                if (home != main)
                {
                    relocation = RelocateAtF8fa8a(nodes, nodes.GetPosition(main), free, home, key.Owner, closures, linkBudget);
                    if (!relocation.Completed) { nodes.NewStopStringWrite(); return new(new(relocation.Stop!.Value, nodes.GetPosition(main), StoppedBeforeAddress: relocation.StoppedBefore)); }
                }
            }
            if (!relocation.Completed)
            {
                var next = nodes.NewObserveNextAt20(main);
                if (!next.IsKnown) { nodes.NewStopStringWrite(); return new(new(New_TableNodeOutcome.NextPointerUnavailable, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8faf2)); }
                if (checked((long)nodes.Count * sizeof(int)) > linkBudget) return new(new(New_TableNodeOutcome.NewLinkMetadataBudgetRejected, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fafa));
                if (scope is not null && nodes.NewNodeLinkBackingBytes == 0 && !owner.NewRehashPeakAllows(scope, (long)nodes.Count * sizeof(int)))
                    return new(new(New_TableNodeOutcome.NewRehashPeakBudgetRejected, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fafa));
                try { nodes.NewAllocateNodeLinks(); if (scope is not null) owner.NewRecordRehashPeak(scope); }
                catch (OutOfMemoryException) { return new(new(New_TableNodeOutcome.ManagedMetadataAllocationFailed, nodes.GetPosition(main), StoppedBeforeAddress: 0xf8fafa)); }
                nodes.Recovered_NextCopyAtF8fafa(free.Index, next.Position);
                nodes.Recovered_NextInsertAtF8fb06(main, free); destination = free.Index; linked = true;
            }
        }
        nodes.Recovered_KeyViewWordAtF8fb1d(destination, sourceKey);
        nodes.Recovered_KeyViewReferenceAtF8fb24(destination, sourceKey);
        while (true)
        {
            var first = table.FirstFreeAt10;
            if (!first.IsKnown || first.Position is not { } free || !ReferenceEquals(free.Storage, nodes) ||
                free.Index < 0 || free.Index >= nodes.Count || !nodes.TryReadNodeType(free.Index, 0, out int freeType))
            { nodes.NewStopStringWrite(); return new(PlacementResult(New_TableNodeOutcome.FirstFreeUnavailableAfterKey, 0xf8fb28)); }
            if (freeType == 1) return new(PlacementResult(New_TableNodeOutcome.NewKeyPositionReturned, null));
            if (free.Index == 0)
            {
                if (scope is not null) { nodes.NewStopStringWrite(); return new(PlacementResult(New_TableNodeOutcome.NewNestedRehashUnsupported, 0xf8fb7a)); }
                var operation = owner.NewBeginRehashAtF8f87b(table, closures, key.Owner, referenceBudget, linkBudget, peakBudget, out var outcome);
                if (operation is null) nodes.NewStopStringWrite();
                else { operation.OriginalTriggerPosition = nodes.GetPosition(destination); operation.OriginalTriggerKey = key; }
                return new(PlacementResult(outcome, 0xf8fb7a), operation);
            }
            table.SetFirstFree(nodes.GetPosition(free.Index - 1)); moves++;
        }
        New_TableNodeResult PlacementResult(New_TableNodeOutcome outcome, uint? stop) => new(outcome, nodes.GetPosition(destination), true, true,
            StoppedBeforeAddress: stop, ChainTailWritten: linked, ChainHeadWritten: linked, FirstFreeMoves: moves,
            PredecessorNextWritten: relocation.PredecessorWritten, RelocatedWordMask: relocation.WordMask,
            OldMainNextCleared: relocation.MainNextCleared, RelocatedFrom: relocation.From, RelocatedTo: relocation.To, RelocationPredecessor: relocation.Predecessor);
    }
}
