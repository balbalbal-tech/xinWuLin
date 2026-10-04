namespace Jianxia2.Server.GS.LuaFreshTable;
public sealed partial class Recovered_TableNodes
{
    private Recovered_UserdataAtF8eece?[]? _userdataValues;
    public long NewUserdataValueReferenceBackingBytes => (_userdataValues?.LongLength ?? 0) * IntPtr.Size;
    public New_TableNodeReferenceObservation<Recovered_UserdataAtF8eece> NewObserveUserdataValue(int index)
    { _ = GetPosition(index); return PointerKnown(index, 24) && _userdataValues?[index] is { } value ? new(true, value) : new(false, null); }
    private void NewReleaseUserdataValues() => _userdataValues = null;
    private void NewDropUserdataValueForOtherWrite(int index) { if (_userdataValues is not null) _userdataValues[index] = null; }
    internal void NewAllocateUserdataValues() => _userdataValues ??= new Recovered_UserdataAtF8eece?[Count];
    internal void Recovered_UserdataValueReferenceAtF92d50(int index, Recovered_UserdataAtF8eece value)
    { _closureValues![index] = null; NewDropStringValueForClosureWrite(index); _userdataValues![index] = value; _known!.AsSpan(index * 40 + 24, 8).Fill((byte)New_TableByteKind.ManagedReference); }
}
public static partial class Recovered_TableNodeStrings
{
    internal static New_TableNodeResult Recovered_WriteUserdataAtF92d36(Recovered_TableOwner owner, Recovered_TableAtF8f6e8 table,
        Recovered_StringAtF8ed61 key, Recovered_StartupClosureOwner closures, New_TableNodePosition? existing,
        long userdataReferenceBudget, long keyValueReferenceBudget, long linkBudget)
    {
        if (userdataReferenceBudget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(userdataReferenceBudget));
        var admission = Admit(owner, table, key, out var nodes, out int main);
        if (admission.HasValue) return new(admission.Value, null);
        if (key.Owner.NewHasPendingStringResizeForNodeWrite) return new(New_TableNodeOutcome.StringProducerIncomplete, null);
        if (nodes!.NewStringWriteIncomplete) return new(New_TableNodeOutcome.PreviousWriteIncomplete, null);
        if (!ReferenceEquals(closures.Tables, owner) || closures.NewDisposed) return new(New_TableNodeOutcome.ForeignClosureOwner, null);
        if (checked((long)nodes.Count * IntPtr.Size) > userdataReferenceBudget)
            return new(New_TableNodeOutcome.MetadataBudgetRejected, null, StoppedBeforeAddress: existing is null ? 0xf92d36U : 0xf92cc2U);
        try { nodes.NewAllocateUserdataValues(); }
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
            placement = PlaceKeyAtF8f9bc(owner, table, New_RehashKeySource.Global(key), closures, keyValueReferenceBudget, linkBudget, 8 * 1024 * 1024).Result;
            if (placement.Outcome != New_TableNodeOutcome.NewKeyPositionReturned) return placement;
        }
        var destination = placement.Node!.Value;
        if (!closures.Stack.NewClosureStackAdmission(out var top) || top.CellIndex < 1)
            return Failed(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d3bU : 0xf92cc2U);
        var source = top.Storage.GetPosition(top.CellIndex - 1);
        if (!source.Storage.Recovered_ReadTypeAtF86492(source.CellIndex, out int type) || type != 0)
            return Failed(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d46U : 0xf92cd1U);
        source.Storage.Recovered_CopyStringValueWord(source.CellIndex, destination); // identical two-word TValue layer, actual type0
        var reference = source.Storage.NewObserveUserdataReference(source.CellIndex);
        if (!reference.IsKnown || reference.Object is not { } value || !key.Owner.NewOwnsLiveStdioValue(value))
            return Failed(New_TableNodeOutcome.StackValueUnavailable, existing is null ? 0xf92d4cU : 0xf92cd7U, true);
        destination.Storage.Recovered_UserdataValueReferenceAtF92d50(destination.Index, value);
        return placement with { Outcome = existing is not null || !placement.KeyReferenceWritten ? New_TableNodeOutcome.NormalExistingValueCopied : placement.PredecessorNextWritten ? New_TableNodeOutcome.NormalRelocatedValueCopied : placement.ChainHeadWritten ? New_TableNodeOutcome.NormalChainValueCopied : New_TableNodeOutcome.NormalNilMainValueCopied, ValueFirstWordWritten = true, ValueReferenceWritten = true };
        New_TableNodeResult Failed(New_TableNodeOutcome why, uint at, bool word = false)
        { nodes.NewStopStringWrite(); return placement with { Outcome = why, StoppedBeforeAddress = at, ValueFirstWordWritten = word }; }
    }
}
