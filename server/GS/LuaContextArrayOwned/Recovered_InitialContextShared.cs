using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public sealed partial class New_InitialContextOperation
{
    internal Recovered_ContextArrayOwner? NewArrayOwnerForAggregate => _arrayOwner;
    internal New_InitialContextOperation(Recovered_TableOwner tables, New_ContextArrayLimits limits,
        Recovered_ContextSelectionFragment selection)
    { Tables = tables; _limits = limits; Selection = selection; }
}
public sealed partial class Recovered_ContextArrayOwner
{
    // NEW whole-aggregate cleanup, not the historical borrowed-owner Cancel contract. The actual
    // owner must already have released every pending table; do not invent successful cancellation.
    internal void NewReleaseAfterOwnedTableCleanup()
    {
        if (_disposed) return;
        if (!Tables.NewDisposed || (_active?.TableOperation is { } table && !table.Table.NewStorageReleased))
            throw new InvalidOperationException("NEW aggregate cleanup requires actual owned table release first.");
        if (_active is not null)
        { _active.Phase = New_ContextArrayPhase.CancelledByNewDisposal; _active = null; _terminal = true; }
        _array.NewRelease(); _disposed = true;
        lock (ClaimLock) { WordClaims.Remove(Selection); TableClaims.Remove(Tables); }
    }
    // The fixed startup adapter supplies its actual cold-produced word identity. No public ready-state import.
    internal static New_InitialContextOperation NewPrepareColdShared(Recovered_TableOwner tables,
        Recovered_ContextSelectionFragment selection, New_ContextArrayLimits limits)
    {
        limits.Validate();
        if (selection.CountAtD4.Observe().Value.HasValue || selection.SelectionAtD8.Observe() !=
            new New_WordObservation(0, New_WordEvidence.SourceColdSelectionStoreAtF8e71b))
            throw new InvalidOperationException("NEW cold selection provenance unavailable.");
        var operation = new New_InitialContextOperation(tables, limits, selection);
        lock (ClaimLock)
        {
            if (TableClaims.TryGetValue(tables, out _) || InitialClaims.TryGetValue(tables, out _))
                throw new InvalidOperationException("NEW actual context ownership already claimed.");
            InitialClaims.Add(tables, operation);
        }
        // Begin is the unchanged existing actual allocation/store function. The operation must survive a prefix failure.
        return operation; // caller first retains the actual operation, then calls its unchanged Begin.
    }
}
