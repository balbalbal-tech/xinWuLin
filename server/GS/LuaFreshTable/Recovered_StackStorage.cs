using System.Runtime.CompilerServices;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_TableOwner
{
    // Fixed source operation on the SAME accounting word; never an arbitrary public setter.
    internal void Recovered_StackChargeAtF88c77(int logicalSize)
        => _b0 = unchecked(_b0 + ((ulong)(long)logicalSize << 4));
}
public readonly record struct Recovered_StackArithmetic(int LogicalSize, int AllocationCellsInt32,
    ulong AllocationBytes64, ulong ChargeBytes64, long LimitCellIndex64);
public static class Recovered_StackArithmeticAtF88c20
{
    public static Recovered_StackArithmetic Analyze(int logicalSize)
    {
        int allocationCells = unchecked(logicalSize + 40); // f88c32 DWORD ADD before CDQE
        return new(logicalSize, allocationCells, unchecked((ulong)(long)allocationCells << 4),
            unchecked((ulong)(long)logicalSize << 4), (long)logicalSize - 1); // f88c89 MOVSXD before SUB1
    }
    public static int Recovered_CallerSizeAtF8e3ac(int observedArgument)
        => observedArgument == 0 ? 1024 : unchecked(observedArgument + 20);
}
public readonly record struct New_StackPosition(Recovered_StackCells Storage, int CellIndex);
public readonly record struct New_StackPositionObservation(bool IsKnown, New_StackPosition? Position, uint? SourceStoreAddress);
public readonly record struct New_StackStorageObservation(bool IsKnown, Recovered_StackCells? Storage, uint? SourceStoreAddress);
public readonly record struct New_StackSizeObservation(int? Value, uint? SourceStoreAddress);
/// <summary>Actual held 16-byte cells. This source initializer writes no cell byte.</summary>
public sealed partial class Recovered_StackCells
{
    private byte[]? _bytes;
    internal Recovered_StackCells(int capacity) { Capacity = capacity; _bytes = new byte[checked(capacity * 16)]; }
    public int Capacity { get; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => _bytes?.LongLength ?? 0;
    /// <summary>Initializer bytes are unknown; subsequent proved writes supply evidence, never CLR zeros.</summary>
    public byte? ObserveByte(int cell, int offset)
    {
        Check(cell); if (offset < 0 || offset >= 16) throw new ArgumentOutOfRangeException(nameof(offset));
        return NewObserveWrittenStackByte(cell, offset);
    }
    public New_StackPosition GetPosition(int cell) { Check(cell); return new(this, cell); }
    private void Check(int cell)
    {
        if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_StackCells));
        if (cell < 0 || cell >= Capacity) throw new ArgumentOutOfRangeException(nameof(cell));
    }
    internal void NewRelease() { _bytes = null; NewReleaseStackTableReferences(); }
}
public sealed record New_StackStorageLimits
{
    public int MaximumLogicalCells { get; init; } = 65536;
    public long MaximumOwnedBackingBytes { get; init; } = 2 * 1024 * 1024;
    internal void Validate()
    {
        if (MaximumLogicalCells is < 1 or > 1048576 || MaximumOwnedBackingBytes is < 0 or > 64 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(New_StackStorageLimits));
    }
}
public enum New_StackInitializationOutcome
{
    NormalInitializationEffectsCompleted, AlreadyHasStorage, NewNonpositiveLogicalSize,
    NewWrappedAllocationCount, LogicalCellBudgetRejected, BackingBudgetRejected,
    ManagedAllocationFailed, SharedOwnerUnavailable, SharedOwnerChanged
}
public readonly record struct New_StackInitializationResult(New_StackInitializationOutcome Outcome,
    Recovered_StackArithmetic Arithmetic, bool StoragePublished, bool SourceCounterWritten,
    bool LimitWritten, bool SizeWritten, bool Position00Written, bool Position20Written)
{
    // The machine-code return register's incidental receiver address is not manufactured.
    public ulong? OriginalPointerReturn => null;
    public bool NativeExecutionOccurred => false;
}

/// <summary>
/// NEW exclusive owner of one fresh stack-storage fragment. TableOwner is borrowed by identity.
/// Prior +08 is explicitly observed null; unobserved +00/+10/+20 are not treated as null pointers.
/// This is not a Lua receiver/VM constructor; finite source stack operations live in separate partials.
/// </summary>
public sealed partial class Recovered_StackStorageOwner : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_TableOwner, Recovered_StackStorageOwner> Claims = new();
    private readonly New_StackStorageLimits _limits;
    private Recovered_StackCells? _cells;
    private New_StackPositionObservation _position00, _limit10, _position20;
    private New_StackSizeObservation _size18;
    private uint? _storageStore;
    private bool _disposed;
    private Recovered_StackStorageOwner(Recovered_TableOwner tables, int? observed18, New_StackStorageLimits limits)
    { Tables = tables; _size18 = new(observed18, null); _limits = limits; }
    public Recovered_TableOwner Tables { get; }
    public New_StackStorageObservation StorageAt08 { get { RequireLive(); return new(true, _cells, _storageStore); } }
    public New_StackPositionObservation PositionAt00 { get { RequireLive(); return _position00; } }
    public New_StackPositionObservation LimitAt10 { get { RequireLive(); return _limit10; } }
    public New_StackPositionObservation PositionAt20 { get { RequireLive(); return _position20; } }
    public New_StackSizeObservation SizeAt18 { get { RequireLive(); return _size18; } }
    public long NewOwnedBackingBytes => _cells?.NewOwnedBackingBytes ?? 0;
    public bool NewDisposed => _disposed;
    public New_StackInitializationResult? LastOperation { get; private set; }

    public static Recovered_StackStorageOwner NewFromObservedNullStorage(Recovered_TableOwner tables,
        int? observedField18 = null, New_StackStorageLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(tables); limits ??= new(); limits.Validate();
        if (tables.NewTagMutationUnavailable) throw new InvalidOperationException("Borrowed table owner is disposed or has a pending fresh table.");
        var owner = new Recovered_StackStorageOwner(tables, observedField18, limits);
        lock (ClaimLock)
        {
            if (Claims.TryGetValue(tables, out _)) throw new InvalidOperationException("NEW exclusive stack fragment already held.");
            Claims.Add(tables, owner);
        }
        return owner;
    }
    public New_StackInitializationResult Recovered_InitializeAtF88c20(int logicalSize)
    {
        RequireLive(); var arithmetic = Recovered_StackArithmeticAtF88c20.Analyze(logicalSize);
        if (_cells is not null) return Stop(New_StackInitializationOutcome.AlreadyHasStorage, arithmetic);
        if (Tables.NewTagMutationUnavailable) return Stop(New_StackInitializationOutcome.SharedOwnerUnavailable, arithmetic);
        // NEW admitted normal memory domain. Excluded source arithmetic is still reported exactly.
        if (logicalSize <= 0) return Stop(New_StackInitializationOutcome.NewNonpositiveLogicalSize, arithmetic);
        if (arithmetic.AllocationCellsInt32 <= 0) return Stop(New_StackInitializationOutcome.NewWrappedAllocationCount, arithmetic);
        if (logicalSize > _limits.MaximumLogicalCells) return Stop(New_StackInitializationOutcome.LogicalCellBudgetRejected, arithmetic);
        if (arithmetic.AllocationBytes64 > (ulong)_limits.MaximumOwnedBackingBytes)
            return Stop(New_StackInitializationOutcome.BackingBudgetRejected, arithmetic);
        ulong priorB0 = Tables.LastSourceAccountedAtB0; var priorRoot = Tables.RootAt50;
        Recovered_StackCells cells;
        try { cells = new(arithmetic.AllocationCellsInt32); }
        catch (OutOfMemoryException) { return Stop(New_StackInitializationOutcome.ManagedAllocationFailed, arithmetic); }
        if (Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != priorB0 || !ReferenceEquals(Tables.RootAt50, priorRoot))
        { cells.NewRelease(); return Stop(New_StackInitializationOutcome.SharedOwnerChanged, arithmetic); }
        // No allocation/callback occurs between the following proved source stores.
        _cells = cells; _storageStore = 0xf88c56;
        Tables.Recovered_StackChargeAtF88c77(logicalSize);
        _limit10 = new(true, cells.GetPosition(logicalSize - 1), 0xf88c9c);
        _size18 = new(logicalSize, 0xf88ca7);
        _position00 = new(true, cells.GetPosition(0), 0xf88cb6);
        _position20 = new(true, _position00.Position, 0xf88cc4);
        var result = new New_StackInitializationResult(New_StackInitializationOutcome.NormalInitializationEffectsCompleted,
            arithmetic, true, true, true, true, true, true);
        LastOperation = result; return result;
    }
    private New_StackInitializationResult Stop(New_StackInitializationOutcome outcome, Recovered_StackArithmetic arithmetic)
    { var result = new New_StackInitializationResult(outcome, arithmetic, false, false, false, false, false, false); LastOperation = result; return result; }
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(Recovered_StackStorageOwner)); }
    public void Dispose()
    {
        if (_disposed) return;
        _cells?.NewRelease(); _cells = null; _disposed = true;
        lock (ClaimLock) Claims.Remove(Tables);
        // NEW own-buffer disposal; borrowed tables/tags/context words and historical source b0 survive.
    }
}
