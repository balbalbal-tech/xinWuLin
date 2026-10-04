using System.Runtime.CompilerServices;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_TableOwner
{
    // NEW exclusive-fragment admission only, not a runtime-ready predicate.
    internal bool NewTagMutationUnavailable => _disposed || _active is not null || _pendingRehash is not null;
    // Only the two proved tag operations call these exact source stores; no arbitrary charge API.
    internal void Recovered_TagInitChargeAtF8feaa() => _b0 = unchecked(_b0 + 768UL);
    internal void Recovered_TagAppendChargeAtF8ff65() => _b0 = unchecked(_b0 + 128UL);
}

public enum Recovered_GrowVectorDecision { KeepExisting, AllocateRounded, UnimplementedErrorCallAtF8afb5, NewNonterminatingRounding }
public readonly record struct Recovered_GrowVectorPlan(Recovered_GrowVectorDecision Decision, ulong NewCount, ulong? RoundedCount, ulong? RequestedBytes);
/// <summary>Finite integer/control projection of f8af60; no allocator or original error call executes.</summary>
public static class Recovered_GrowVectorAtF8af60
{
    public static Recovered_GrowVectorPlan Analyze(ulong oldCount, ulong increment, ulong elementBytes, ulong limit)
    {
        ulong next = unchecked(oldCount + increment);
        if (oldCount >= unchecked(limit - increment))
            return new(Recovered_GrowVectorDecision.UnimplementedErrorCallAtF8afb5, next, null, null);
        if ((oldCount ^ next) <= oldCount || (oldCount != 0 && next < 4))
            return new(Recovered_GrowVectorDecision.KeepExisting, next, null, null);
        if (next >= (1UL << 63))
            return new(Recovered_GrowVectorDecision.NewNonterminatingRounding, next, null, null);
        ulong rounded = 4; while (rounded <= next) rounded <<= 1;
        return new(Recovered_GrowVectorDecision.AllocateRounded, next, rounded, unchecked(rounded * elementBytes));
    }
}
public enum New_TagByteKind : byte { Unknown, ExplicitObservation, SourceNull }
public readonly record struct New_TagByteObservation(byte? Value, New_TagByteKind Kind);
public readonly record struct New_TagIndexObservation(int? Value, uint? SourceStoreAddress);
public sealed record New_TagLimits
{
    public int MaximumRows { get; init; } = 65536;
    public long MaximumBackingBytes { get; init; } = 32 * 1024 * 1024;
    public long MaximumReallocationPeakBytes { get; init; } = 64 * 1024 * 1024;
    internal void Validate()
    {
        if (MaximumRows is < 8 or > 1048576 || MaximumBackingBytes is < 0 or > 256 * 1024 * 1024 ||
            MaximumReallocationPeakBytes < MaximumBackingBytes || MaximumReallocationPeakBytes > 512 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(New_TagLimits));
    }
}
public sealed class Recovered_TagRows
{
    private byte[]? _bytes, _kinds;
    internal Recovered_TagRows(int capacity) { Capacity = capacity; _bytes = new byte[checked(capacity * 128)]; _kinds = new byte[_bytes.Length]; }
    public int Capacity { get; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => _bytes is null ? 0 : 256L * Capacity;
    public New_TagByteObservation ObserveByte(int row, int offset)
    {
        if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_TagRows));
        if (row < 0 || row >= Capacity || offset < 0 || offset >= 128) throw new ArgumentOutOfRangeException();
        int at = row * 128 + offset; var kind = (New_TagByteKind)_kinds![at]; return new(kind == 0 ? null : _bytes[at], kind);
    }
    internal void Import(ReadOnlySpan<byte> bytes, ReadOnlySpan<byte> known)
    {
        bytes.CopyTo(_bytes);
        for (int i = 0; i < known.Length; i++) if (known[i] != 0) _kinds![i] = (byte)New_TagByteKind.ExplicitObservation;
    }
    internal void CopyReallocatedPrefix(Recovered_TagRows old)
    {
        int bytes = checked(Math.Min(Capacity, old.Capacity) * 128);
        old._bytes!.AsSpan(0, bytes).CopyTo(_bytes); old._kinds!.AsSpan(0, bytes).CopyTo(_kinds);
    }
    internal void Recovered_ClearAtF8fdda(int row)
    {
        // f8fe0c loops i=0..14 inclusive, then f8fe36 writes the final QWORD at +78.
        int start = checked(row * 128);
        for (int i = 0; i < 15; i++) { _bytes!.AsSpan(start + i * 8, 8).Clear(); Array.Fill(_kinds!, (byte)New_TagByteKind.SourceNull, start + i * 8, 8); }
        _bytes!.AsSpan(start + 120, 8).Clear(); Array.Fill(_kinds!, (byte)New_TagByteKind.SourceNull, start + 120, 8);
    }
    internal void NewRelease() { _bytes = null; _kinds = null; }
}
public enum New_TagOutcome
{
    NormalInitializationCompleted, NormalAppendReturnedTag,
    UnobservedLastIndex, OriginalErrorCallUnimplemented, NewRoundingWouldNotTerminate,
    InitializationRequiresObservedNullPointer, AppendRequiresOwnedRows,
    RowBudgetRejected, BackingBudgetRejected, ReallocationPeakRejected,
    ExistingRowsTooShort, ManagedAllocationFailed, SharedOwnerUnavailable, SharedOwnerChanged
}
public readonly record struct New_TagResult(New_TagOutcome Outcome, int? OriginalTagReturn, bool ArrayPublished,
    bool CounterWritten, bool LastIndexWritten, bool RowsCleared, bool NewReallocated, Recovered_GrowVectorPlan? Plan)
{
    public bool NativeExecutionOccurred => false;
}

/// <summary>Owned raw tag rows, borrowing the same TableOwner accounting state. No VM/callback/registry state.</summary>
public sealed partial class Recovered_TagTableOwner : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_TableOwner, Recovered_TagTableOwner> Claims = new();
    private readonly New_TagLimits _limits;
    private Recovered_TagRows? _rows;
    private int? _last;
    private uint? _lastStore;
    private bool _disposed;
    private Recovered_TagTableOwner(Recovered_TableOwner tables, int? last, Recovered_TagRows? rows, New_TagLimits limits)
    { Tables = tables; _last = last; _rows = rows; _limits = limits; }
    public Recovered_TableOwner Tables { get; }
    public New_TagIndexObservation LastAt90 { get { RequireLive(); return new(_last, _lastStore); } }
    /// <summary>Null here is explicitly imported known null, never an unobserved pointer.</summary>
    public Recovered_TagRows? ObservedTableAt88 { get { RequireLive(); return _rows; } }
    public long NewOwnedBackingBytes => _rows?.NewOwnedBackingBytes ?? 0;
    public bool NewDisposed => _disposed;
    public New_TagResult? LastOperation { get; private set; }

    public static Recovered_TagTableOwner NewFromObservedNullTable(Recovered_TableOwner tables, int? observedLastIndex, New_TagLimits? limits = null)
        => NewClaim(tables, observedLastIndex, null, limits ?? new());
    public static Recovered_TagTableOwner NewFromObservedRows(Recovered_TableOwner tables, int? observedLastIndex,
        ReadOnlySpan<byte> bytes, ReadOnlySpan<byte> known, New_TagLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(tables); limits ??= new(); limits.Validate();
        if (bytes.Length == 0 || bytes.Length % 128 != 0 || bytes.Length != known.Length || bytes.Length / 128 > limits.MaximumRows ||
            2L * bytes.Length > limits.MaximumBackingBytes) throw new ArgumentException("NEW bounded row/evidence import.");
        foreach (byte k in known) if (k > 1) throw new ArgumentException("Knownness must be 0 or 1.");
        var rows = new Recovered_TagRows(bytes.Length / 128);
        try { rows.Import(bytes, known); return NewClaim(tables, observedLastIndex, rows, limits); }
        catch { rows.NewRelease(); throw; }
    }
    private static Recovered_TagTableOwner NewClaim(Recovered_TableOwner tables, int? last, Recovered_TagRows? rows, New_TagLimits limits)
    {
        ArgumentNullException.ThrowIfNull(tables); limits.Validate();
        if (tables.NewTagMutationUnavailable) throw new InvalidOperationException("Borrowed owner is disposed or has an unfinished fresh table.");
        var owner = new Recovered_TagTableOwner(tables, last, rows, limits);
        lock (ClaimLock)
        {
            if (Claims.TryGetValue(tables, out _)) throw new InvalidOperationException("NEW exclusive tag fragment already held.");
            Claims.Add(tables, owner);
        }
        return owner;
    }
    public New_TagResult Recovered_InitializeAtF8fe40()
    {
        RequireLive();
        if (_rows is not null) return Stop(New_TagOutcome.InitializationRequiresObservedNullPointer);
        return Execute(true);
    }
    public New_TagResult Recovered_AppendAtF8fef3()
    {
        RequireLive();
        if (!_last.HasValue) return Stop(New_TagOutcome.UnobservedLastIndex);
        return Execute(false);
    }
    private New_TagResult Execute(bool initialize)
    {
        if (Tables.NewTagMutationUnavailable) return Stop(New_TagOutcome.SharedOwnerUnavailable);
        ulong oldCount = initialize ? 0UL : unchecked((ulong)(long)_last!.Value);
        var plan = Recovered_GrowVectorAtF8af60.Analyze(oldCount, initialize ? 6UL : 1UL, 128, 0x7ffffffd);
        if (plan.Decision == Recovered_GrowVectorDecision.UnimplementedErrorCallAtF8afb5) return Stop(New_TagOutcome.OriginalErrorCallUnimplemented, plan);
        if (plan.Decision == Recovered_GrowVectorDecision.NewNonterminatingRounding) return Stop(New_TagOutcome.NewRoundingWouldNotTerminate, plan);
        if (!initialize && _rows is null) return Stop(New_TagOutcome.AppendRequiresOwnedRows, plan);
        int targetIndex = initialize ? 5 : unchecked(_last!.Value + 1);
        bool realloc = plan.Decision == Recovered_GrowVectorDecision.AllocateRounded;
        ulong capacity = realloc ? plan.RoundedCount!.Value : (ulong)_rows!.Capacity;
        if (capacity > (ulong)_limits.MaximumRows) return Stop(New_TagOutcome.RowBudgetRejected, plan);
        long bytes = checked((long)capacity * 256);
        if (bytes > _limits.MaximumBackingBytes) return Stop(New_TagOutcome.BackingBudgetRejected, plan);
        if (realloc && bytes + NewOwnedBackingBytes > _limits.MaximumReallocationPeakBytes) return Stop(New_TagOutcome.ReallocationPeakRejected, plan);
        if (targetIndex < 0 || (ulong)targetIndex >= capacity) return Stop(New_TagOutcome.ExistingRowsTooShort, plan);
        ulong beforeB0 = Tables.LastSourceAccountedAtB0; var beforeRoot = Tables.RootAt50;
        Recovered_TagRows? prepared = null;
        if (realloc)
        {
            try { prepared = new(checked((int)capacity)); if (_rows is not null) prepared.CopyReallocatedPrefix(_rows); }
            catch (OutOfMemoryException) { prepared?.NewRelease(); return Stop(New_TagOutcome.ManagedAllocationFailed, plan); }
        }
        // NEW exclusive-profile drift guard before any source publication. No callback can declare success.
        if (Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != beforeB0 || !ReferenceEquals(Tables.RootAt50, beforeRoot))
        { prepared?.NewRelease(); return Stop(New_TagOutcome.SharedOwnerChanged, plan); }
        if (realloc)
        {
            // NEW moving-realloc adaptation. Preserve actual bytes/evidence, then release old backing.
            _rows?.NewRelease();
        }
        // f8fe8d / f8ff48 publish even when growvector returned the same array.
        _rows = realloc ? prepared! : _rows;
        if (initialize) Tables.Recovered_TagInitChargeAtF8feaa(); else Tables.Recovered_TagAppendChargeAtF8ff65();
        _last = targetIndex; _lastStore = initialize ? 0xf8feb5U : 0xf8ff7dU;
        if (initialize) for (int row = 0; row <= targetIndex; row++) _rows!.Recovered_ClearAtF8fdda(row);
        else _rows!.Recovered_ClearAtF8fdda(targetIndex);
        var result = new New_TagResult(initialize ? New_TagOutcome.NormalInitializationCompleted : New_TagOutcome.NormalAppendReturnedTag,
            initialize ? null : targetIndex, true, true, true, true, realloc, plan);
        LastOperation = result; return result;
    }
    private New_TagResult Stop(New_TagOutcome outcome, Recovered_GrowVectorPlan? plan = null)
    { var result = new New_TagResult(outcome, null, false, false, false, false, false, plan); LastOperation = result; return result; }
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(Recovered_TagTableOwner)); }
    public void Dispose()
    {
        if (_disposed) return;
        _rows?.NewRelease(); _rows = null; _disposed = true;
        lock (ClaimLock) Claims.Remove(Tables);
        // NEW own-buffer disposal, safe even if the borrowed owner was prematurely disposed.
        // No pending cross-owner allocation exists and no source +b0 decrement/VM destructor is asserted.
    }
}
