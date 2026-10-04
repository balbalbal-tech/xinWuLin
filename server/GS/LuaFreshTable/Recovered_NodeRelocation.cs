namespace Jianxia2.Server.GS.LuaFreshTable;

internal readonly record struct New_NodeRelocationResult(bool Completed, New_TableNodeOutcome? Stop,
    uint? StoppedBefore, int? Predecessor = null, int? From = null, int? To = null,
    bool PredecessorWritten = false, int WordMask = 0, bool MainNextCleared = false);

public sealed partial class Recovered_TableNodes
{
    private void CopyHeldWord(int source, int destination, int offset)
    {
        // The backing bits and knownness travel together. Unknown padding is never promoted.
        _bytes!.AsSpan(source * 40 + offset, 8).CopyTo(_bytes.AsSpan(destination * 40 + offset, 8));
        _known!.AsSpan(source * 40 + offset, 8).CopyTo(_known.AsSpan(destination * 40 + offset, 8));
    }
    internal void Recovered_PredecessorNextAtF8faae(int predecessor, New_TableNodePosition free)
        => Recovered_NextCopyAtF8fafa(predecessor, free);
    internal void Recovered_RelocatedKeyWordAtF8fabd(int source, int destination)
        => CopyHeldWord(source, destination, 0);
    internal void Recovered_RelocatedKeyReferenceAtF8fac4(int source, int destination)
    { CopyHeldWord(source, destination, 8); _stringKeys![destination] = _stringKeys![source]; }
    internal void Recovered_RelocatedValueWordAtF8facc(int source, int destination)
        => CopyHeldWord(source, destination, 16);
    internal void Recovered_RelocatedValueReferenceAtF8fad4(int source, int destination)
    { CopyHeldWord(source, destination, 24); _closureValues![destination] = _closureValues![source]; }
    internal void Recovered_RelocatedNextAtF8fadc(int source, int destination)
    { CopyHeldWord(source, destination, 32); _nextIndices![destination] = _nextIndices[source]; }
    internal void Recovered_ClearOldMainNextAtF8fae4(int source)
        => Recovered_NextCopyAtF8fafa(source, null);
}

public static partial class Recovered_TableNodeStrings
{
    /// <summary>Actual displaced string/closure node branch. No new arrays or native addresses are created.</summary>
    private static New_NodeRelocationResult RelocateAtF8fa8a(Recovered_TableNodes nodes,
        New_TableNodePosition occupied, New_TableNodePosition free, int residentMain,
        Recovered_BucketStorageOwner strings, Recovered_StartupClosureOwner closures, long maximumLinkBytes)
    {
        if (!ReferenceEquals(occupied.Storage, nodes) || !ReferenceEquals(free.Storage, nodes) ||
            occupied.Index < 0 || occupied.Index >= nodes.Count || free.Index < 0 || free.Index >= nodes.Count ||
            occupied.Index == free.Index || residentMain < 0 || residentMain >= nodes.Count || residentMain == occupied.Index)
            return new(false, New_TableNodeOutcome.NewRelocationSourceUnavailable, 0xf8fa98);
        int predecessor = residentMain;
        bool found = false;
        for (int visited = 0; visited < nodes.Count; visited++)
        {
            if (predecessor == occupied.Index || predecessor == free.Index)
                return new(false, New_TableNodeOutcome.NewRelocationPredecessorUnavailable, 0xf8fa9c);
            var next = nodes.NewObserveNextAt20(predecessor); // f8fa9c
            if (!next.IsKnown || next.Position is not { } position || !ReferenceEquals(position.Storage, nodes))
                return new(false, New_TableNodeOutcome.NewRelocationPredecessorUnavailable, 0xf8fa9c);
            if (position == occupied) { found = true; break; }
            // Source f8fa90 rereads the predecessor link on the taken loop edge.
            var followed = nodes.NewObserveNextAt20(predecessor);
            if (!followed.IsKnown || followed.Position != position)
                return new(false, New_TableNodeOutcome.NewRelocationPredecessorUnavailable, 0xf8fa90);
            predecessor = position.Index;
        }
        if (!found) return new(false, New_TableNodeOutcome.NewRelocationPredecessorUnavailable, 0xf8fa9c);
        // NEW finite metadata/ownership admission before the first original write.
        var key = nodes.NewObserveStringKey(occupied.Index);
        var value = nodes.NewObserveClosureValue(occupied.Index);
        var tail = nodes.NewObserveNextAt20(occupied.Index);
        bool held = false;
        if (value.Reference is { NewStorageReleased: false } live)
        {
            var c = closures.RootAt48.Closure;
            for (int i = 0; i < closures.NewHeldClosureCount && c is not null; i++, c = c.NextAt08)
                if (ReferenceEquals(c, live)) { held = true; break; }
        }
        if (!nodes.TryReadNodeType(occupied.Index, 0, out int keyType) || keyType != 3 ||
            !nodes.TryReadNodeType(occupied.Index, 16, out int valueType) || valueType != 5 ||
            !key.IsKnown || key.Reference is null || key.Reference.NewStorageReleased || !ReferenceEquals(key.Reference.Owner, strings) ||
            !value.IsKnown || !held || !tail.IsKnown ||
            tail.Position is { } nextNode && (!ReferenceEquals(nextNode.Storage, nodes) || nextNode == free || nextNode == occupied))
            return new(false, New_TableNodeOutcome.NewRelocationSourceUnavailable, 0xf8faae);
        if (checked((long)nodes.Count * sizeof(int)) > maximumLinkBytes)
            return new(false, New_TableNodeOutcome.NewLinkMetadataBudgetRejected, 0xf8faae);
        nodes.Recovered_PredecessorNextAtF8faae(predecessor, free);
        nodes.Recovered_RelocatedKeyWordAtF8fabd(occupied.Index, free.Index);
        nodes.Recovered_RelocatedKeyReferenceAtF8fac4(occupied.Index, free.Index);
        nodes.Recovered_RelocatedValueWordAtF8facc(occupied.Index, free.Index);
        nodes.Recovered_RelocatedValueReferenceAtF8fad4(occupied.Index, free.Index);
        nodes.Recovered_RelocatedNextAtF8fadc(occupied.Index, free.Index);
        nodes.Recovered_ClearOldMainNextAtF8fae4(occupied.Index);
        // Old main value remains intact until the caller's later f92d49/f92d50 copy.
        return new(true, null, null, predecessor, occupied.Index, free.Index, true, 31, true);
    }
}
