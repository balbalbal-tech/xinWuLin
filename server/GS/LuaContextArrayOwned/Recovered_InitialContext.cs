using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.LuaContextSelection;
using Jianxia2.Server.GS.LuaFreshTable;
namespace Jianxia2.Server.GS.LuaContextArrayOwned;

public enum New_InitialContextPhase
{
    NewMetadataPrepared, NewInvalidTableFieldProvenance, NewTableStateUnavailable,
    CapacityStoredAllocationBudgetUnavailable, CapacityStoredManagedAllocationFailed,
    ArrayPublishedTableAdmissionUnavailable, TableHeaderPending, TableNodeUnavailable,
    DependencyChanged, NormalInitialContextEffectsCompleted, CancelledIncompletePrefix,
    OwnArrayReleasedAfterBorrowedOwnerDisposed
}
public readonly record struct New_InitialContextCapacityObservation(int? Value, uint? SourceStoreAddress);
public readonly record struct New_InitialContextArrayObservation(bool IsKnown, Recovered_ContextArrayBuffer? Array, uint? SourceStoreAddress);
public readonly record struct New_InitialContextEffectTrace(bool CapacityWritten, bool ArrayPublished,
    int SlotsInitialized, bool SlotZeroTableWritten, bool CountWritten, bool SelectionWritten);

/// <summary>
/// NEW held initialization operation for f8e3bf..f8e50c. Its private actual ArrayOwner is exposed only
/// after source tail writes; partial capacity/array/table states remain independently inspectable.
/// </summary>
public sealed partial class New_InitialContextOperation : IDisposable
{
    private readonly New_ContextArrayLimits _limits;
    private Recovered_ContextArrayOwner? _arrayOwner;
    private New_FreshTableOperation? _tableOperation;
    private Recovered_ContextArrayBuffer? _publishedArray, _capturedSlotZeroArray;
    private New_WordObservation _expectedCount, _expectedSelection;
    private bool _disposed;
    private int? _capacity;
    private uint? _arrayStore;
    private int _initialized;
    private bool _slotWritten, _countWritten, _selectionWritten;
    internal New_InitialContextOperation(Recovered_TableOwner tables, New_ContextArrayLimits limits)
    { Tables = tables; _limits = limits; Selection = Recovered_ContextSelectionFragment.NewFromObservedWords(null, null); }
    public Recovered_TableOwner Tables { get; }
    public Recovered_ContextSelectionFragment Selection { get; }
    public New_InitialContextPhase Phase { get; private set; } = New_InitialContextPhase.NewMetadataPrepared;
    public New_InitialContextCapacityObservation CapacityAtDc => new(_capacity, _capacity.HasValue ? 0xf8e3c3U : null);
    public New_InitialContextArrayObservation ArrayAtE0 => new(_arrayStore.HasValue,
        _publishedArray, _arrayStore);
    public New_FreshTableAdmission? TableAdmission { get; private set; }
    public New_FreshTablePhase? TablePhase => _tableOperation?.Phase;
    public Recovered_TableAtF8f6e8? ProducedTable => _tableOperation?.Table;
    public New_InitialContextEffectTrace SourceEffects => new(_capacity.HasValue, _arrayStore.HasValue, _initialized, _slotWritten, _countWritten, _selectionWritten);
    public bool NativeExecutionOccurred => false;
    public ulong? OriginalPointerReturn => null;
    public Recovered_ContextArrayOwner? CompletedArrayOwner => Phase == New_InitialContextPhase.NormalInitialContextEffectsCompleted && _arrayOwner is { NewDisposed: false } ? _arrayOwner : null;
    public long NewOwnedArrayBackingBytes => _arrayOwner is { NewDisposed: false } ? _arrayOwner.NewOwnedArrayBackingBytes : 0;

    internal void Begin()
    {
        // NEW finite cold-field admission: a matching value imported through an observed fixture is insufficient.
        if (Tables.NewInitialTableFieldStores != new New_InitialTableFieldStores(0xf8e654, 0xf8e6a8))
        { Phase = New_InitialContextPhase.NewInvalidTableFieldProvenance; return; }
        if (Tables.NewDisposed || Tables.RootAt50 is not null || Tables.NewHeldTables != 0 || Tables.LastSourceAccountedAtB0 != 0xf0)
        { Phase = New_InitialContextPhase.NewTableStateUnavailable; return; }
        _capacity = 0x1400; // f8e3c3 precedes the original allocation. Failure below preserves this actual held store.
        const int count = 0x1400;
        if (count > _limits.MaximumCapacity || Recovered_ContextArrayBuffer.BackingFor(count) > _limits.MaximumBackingBytes)
        { Phase = New_InitialContextPhase.CapacityStoredAllocationBudgetUnavailable; return; }
        Recovered_ContextArrayBuffer? array = null;
        try
        {
            array = new(count); // native request122880; actual managed raw/evidence/table-reference backing is separately bounded.
            _arrayOwner = Recovered_ContextArrayOwner.NewOwnInitialBuffer(Selection, Tables, array, _limits);
        }
        catch (OutOfMemoryException)
        { array?.NewRelease(); Phase = New_InitialContextPhase.CapacityStoredManagedAllocationFailed; return; }
        catch
        { array?.NewRelease(); throw; } // NEW ownership rejection does not masquerade as an original allocator result.
        _publishedArray = array; _arrayStore = 0xf8e402;
        for (int i = 0; i < count; i++)
        {
            array.SourceZero(i, 20, 4); // f8e437
            array.SourceZero(i, 16, 4); // f8e460
            array.SourceZero(i, 8, 8);  // f8e489
            array.SetTable(i, null);   // f8e4b3: actual source null, never an imported zero.
            _initialized++;
        }
        // f8e4d5 captures actual array/slot0 before the fresh-table call. Same held array is retained throughout.
        _capturedSlotZeroArray = array;
        _expectedCount = Selection.CountAtD4.Observe(); _expectedSelection = Selection.SelectionAtD8.Observe();
        var begin = Tables.NewBeginFreshAtF8f6e8(16); // f8e4e8, strict source rounding ->32 nodes
        TableAdmission = begin.Admission; _tableOperation = begin.Operation;
        Phase = begin.Operation is null ? New_InitialContextPhase.ArrayPublishedTableAdmissionUnavailable : New_InitialContextPhase.TableHeaderPending;
    }
    public New_InitialContextPhase NewAdvance(Recovered_TableOwner tables)
    {
        RequireLive(); RequireOwn(tables);
        if (Phase != New_InitialContextPhase.TableHeaderPending) throw new InvalidOperationException("NEW incomplete operation cannot be retried as source success.");
        if (Tables.NewDisposed || _arrayOwner!.NewDisposed || !ReferenceEquals(_arrayOwner.ArrayAtE0, _capturedSlotZeroArray) ||
            !ReferenceEquals(Tables.RootAt50, _tableOperation!.Table) ||
            Selection.CountAtD4.Observe() != _expectedCount || Selection.SelectionAtD8.Observe() != _expectedSelection)
            return Phase = New_InitialContextPhase.DependencyChanged;
        if (_tableOperation.NewAdvance(Tables) != New_FreshTablePhase.ManagedNormalCompletion)
            return Phase = New_InitialContextPhase.TableNodeUnavailable;
        // All normal tail writes target the actual captured buffer and actual held selection words.
        _capturedSlotZeroArray!.SetTable(0, _tableOperation.ManagedNormalReturn!); _slotWritten = true; // f8e4ed
        var words = Recovered_InitialContextWords.Recovered_PublishAtF8e4f4(Selection);
        _countWritten = words.CountWritten; _selectionWritten = words.SelectionWritten;
        Recovered_ContextArrayOwner.NewReleaseInitialClaim(this);
        return Phase = New_InitialContextPhase.NormalInitialContextEffectsCompleted;
    }
    public void NewCancel(Recovered_TableOwner tables)
    {
        RequireLive(); RequireOwn(tables);
        if (Phase is New_InitialContextPhase.NormalInitialContextEffectsCompleted or New_InitialContextPhase.CancelledIncompletePrefix or New_InitialContextPhase.OwnArrayReleasedAfterBorrowedOwnerDisposed)
            throw new InvalidOperationException("NEW cancellation requires this incomplete operation.");
        // Actual pending table release first. If it fails, retain own array and claims; never assert native cleanup success.
        if (_tableOperation is not null) _tableOperation.NewCancel(Tables);
        _arrayOwner?.Dispose();
        Recovered_ContextArrayOwner.NewReleaseInitialClaim(this);
        Phase = New_InitialContextPhase.CancelledIncompletePrefix;
    }
    private void RequireOwn(Recovered_TableOwner owner)
    { if (!ReferenceEquals(owner, Tables)) throw new InvalidOperationException("NEW foreign table owner."); }
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(New_InitialContextOperation)); }
    public void Dispose()
    {
        if (_disposed) return;
        if (Phase == New_InitialContextPhase.NormalInitialContextEffectsCompleted)
        { _disposed = true; return; } // NEW completed ownership transfers to the caller; the same ArrayOwner survives.
        if (Phase is not (New_InitialContextPhase.CancelledIncompletePrefix or New_InitialContextPhase.OwnArrayReleasedAfterBorrowedOwnerDisposed))
        {
            if (Tables.NewDisposed && (_tableOperation is null || _tableOperation.Table.NewStorageReleased))
            {
                // NEW own-only recovery: borrowed owner has actually released its pending table. No successful Cancel/native unwind is claimed.
                _arrayOwner?.Dispose(); Recovered_ContextArrayOwner.NewReleaseInitialClaim(this);
                Phase = New_InitialContextPhase.OwnArrayReleasedAfterBorrowedOwnerDisposed;
            }
            else NewCancel(Tables);
        }
        _disposed = true;
    }
}

public sealed partial class Recovered_ContextArrayOwner
{
    private static readonly ConditionalWeakTable<Recovered_TableOwner, New_InitialContextOperation> InitialClaims = new();
    /// <summary>Actual initial-context producer, without observed array/root inputs. TableOwner is borrowed and must have executed its fixed field producer.</summary>
    public static New_InitialContextOperation Recovered_BeginInitialContextAtF8e3bf(Recovered_TableOwner tables, New_ContextArrayLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(tables); limits ??= new(); limits.Validate();
        var operation = new New_InitialContextOperation(tables, limits);
        lock (ClaimLock)
        {
            if (TableClaims.TryGetValue(tables, out _) || InitialClaims.TryGetValue(tables, out _))
                throw new InvalidOperationException("NEW exclusive context fragment already held.");
            InitialClaims.Add(tables, operation);
        }
        try { operation.Begin(); return operation; }
        catch { operation.Dispose(); throw; }
    }
    internal static void NewReleaseInitialClaim(New_InitialContextOperation operation)
    {
        lock (ClaimLock)
        {
            if (InitialClaims.TryGetValue(operation.Tables, out var actual) && ReferenceEquals(actual, operation))
                InitialClaims.Remove(operation.Tables);
        }
    }
    internal static Recovered_ContextArrayOwner NewOwnInitialBuffer(Recovered_ContextSelectionFragment selection,
        Recovered_TableOwner tables, Recovered_ContextArrayBuffer array, New_ContextArrayLimits limits)
    {
        var owner = new Recovered_ContextArrayOwner(selection, tables, array, limits);
        lock (ClaimLock)
        {
            if (WordClaims.TryGetValue(selection, out _) || TableClaims.TryGetValue(tables, out _))
                throw new InvalidOperationException("NEW exclusive context fragment already held.");
            WordClaims.Add(selection, owner);
            try { TableClaims.Add(tables, owner); } catch { WordClaims.Remove(selection); throw; }
        }
        return owner;
    }
}
