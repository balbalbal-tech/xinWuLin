using System.Buffers.Binary;
using System.Runtime.CompilerServices;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_TableOwner
{
    // Same actual receiver accounting word, with exactly this source operation.
    internal void Recovered_BucketChargeAtF8e9f8() => _b0 = unchecked(_b0 + 16UL);
}
public readonly record struct New_BucketWord32(int? Value, uint? SourceStoreAddress);
public readonly record struct New_BucketWord64(ulong? Value, uint? SourceStoreAddress);
public readonly record struct New_BucketStorageObservation(bool IsKnown, Recovered_SingleBucket? Storage, uint? SourceStoreAddress);
public readonly record struct New_BucketPriorWords(int? Field58, ulong? Field60, int? Field70, ulong? Field78);
/// <summary>One actual eight-byte backing. Allocation zeros remain unknown until a source write.</summary>
public sealed partial class Recovered_SingleBucket
{
    private byte[]? _bytes;
    public Recovered_SingleBucket() { _bytes = new byte[8]; }
    private bool _known;
    public long NewOwnedBackingBytes => _bytes?.LongLength ?? 0;
    public bool NewStorageReleased => _bytes is null;
    public uint? LastSourceWriteAddress { get; private set; }
    public byte? ObserveByte(int index)
    {
        RequireLive(); if (index is < 0 or >= 8) throw new ArgumentOutOfRangeException(nameof(index));
        return _known ? _bytes![index] : null;
    }
    public ulong? ObserveWord() { RequireLive(); return _known ? BinaryPrimitives.ReadUInt64LittleEndian(_bytes!) : null; }
    internal void Recovered_ClearAtF8ea47()
    { RequireLive(); Array.Clear(_bytes!); _known = true; LastSourceWriteAddress = 0xf8ea47; }
    internal ulong Recovered_ReadAtF8ea4e()
    {
        RequireLive(); if (!_known) throw new InvalidOperationException("Source bucket read is unobserved.");
        return BinaryPrimitives.ReadUInt64LittleEndian(_bytes!);
    }
    internal void Recovered_CopyAtF8ea51(ulong actualSecondBucketWord)
    { RequireLive(); BinaryPrimitives.WriteUInt64LittleEndian(_bytes!, actualSecondBucketWord); _known = true; LastSourceWriteAddress = 0xf8ea51; }
    private void RequireLive() { if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_SingleBucket)); }
    internal void NewRelease() { NewReleaseUserdataHeads(); _bytes = null; NewReleaseStringHeadBacking(); }
}
public sealed record New_BucketStorageLimits
{
    public int MaximumOwnedBackingBytes { get; init; } = 16;
    internal void Validate()
    { if (MaximumOwnedBackingBytes is < 0 or > 16) throw new ArgumentOutOfRangeException(nameof(New_BucketStorageLimits)); }
}
public enum New_BucketOperationPhase
{
    FirstBucketPublished, NormalInitializationEffectsCompleted, FirstBudgetRejected,
    SecondBudgetRejected, FirstManagedAllocationFailed, SecondManagedAllocationFailed,
    SharedOwnerChanged, NewCancelled
}
[Flags]
public enum New_BucketSourceWrites
{
    None = 0, Pointer68 = 1, Pointer80 = 2, CounterB0 = 4, Size70 = 8, Size58 = 16,
    Count78 = 32, Count60 = 64, Bucket80 = 128, Bucket68 = 256
}
public readonly record struct New_BucketOperationResult(New_BucketOperationPhase Phase, New_BucketSourceWrites SourceWrites)
{
    public ulong? OriginalReturn => null; // No native pointer/status or error-handler return is manufactured.
    public bool NativeExecutionOccurred => false;
}
/// <summary>NEW split lifetime operation; the source body itself has no Begin/Advance suspension.</summary>
public sealed class New_BucketInitialization
{
    internal New_BucketInitialization(Recovered_BucketStorageOwner owner, ulong counter, Recovered_TableAtF8f6e8? root)
    { Owner = owner; PriorCounter = counter; PriorRoot = root; }
    internal Recovered_BucketStorageOwner Owner { get; }
    internal ulong PriorCounter { get; }
    internal Recovered_TableAtF8f6e8? PriorRoot { get; }
    internal New_BucketOperationPhase Phase;
    internal New_BucketSourceWrites Writes;
    public New_BucketOperationResult Result => new(Phase, Writes);
    public New_BucketOperationResult NewAdvance(Recovered_BucketStorageOwner owner) => owner.Advance(this);
    public void NewCancel(Recovered_BucketStorageOwner owner) => owner.Cancel(this);
}
/// <summary>
/// Owns only two fresh buckets; borrows one actual TableOwner. Requires explicitly observed null +68/+80.
/// Prior numeric words may be unknown: they are preserved until their individual source writes.
/// No string/userdata elements, VM, registry, callbacks or native allocation are created.
/// </summary>
public sealed partial class Recovered_BucketStorageOwner : IDisposable
{
    private static readonly object ClaimLock = new();
    private static readonly ConditionalWeakTable<Recovered_TableOwner, Recovered_BucketStorageOwner> Claims = new();
    private readonly New_BucketStorageLimits _limits;
    private Recovered_SingleBucket? _bucket68, _bucket80;
    private uint? _store68, _store80;
    private New_BucketWord32 _size58, _size70;
    private New_BucketWord64 _count60, _count78;
    private New_BucketInitialization? _operation;
    private bool _disposed;
    private Recovered_BucketStorageOwner(Recovered_TableOwner tables, New_BucketPriorWords prior, New_BucketStorageLimits limits)
    { Tables = tables; _limits = limits; _size58 = new(prior.Field58, null); _count60 = new(prior.Field60, null); _size70 = new(prior.Field70, null); _count78 = new(prior.Field78, null); }
    public Recovered_TableOwner Tables { get; }
    public bool NewDisposed => _disposed;
    public long NewOwnedBackingBytes => (_bucket68?.NewOwnedBackingBytes ?? 0) + (_bucket80?.NewOwnedBackingBytes ?? 0);
    public New_BucketStorageObservation StorageAt68 { get { RequireLive(); return new(true, _bucket68, _store68); } }
    public New_BucketStorageObservation StorageAt80 { get { RequireLive(); return new(true, _bucket80, _store80); } }
    public New_BucketWord32 SizeAt58 { get { RequireLive(); return _size58; } }
    public New_BucketWord32 SizeAt70 { get { RequireLive(); return _size70; } }
    public New_BucketWord64 CountAt60 { get { RequireLive(); return _count60; } }
    public New_BucketWord64 CountAt78 { get { RequireLive(); return _count78; } }
    public static Recovered_BucketStorageOwner NewFromObservedNullBuckets(Recovered_TableOwner tables,
        New_BucketPriorWords prior, New_BucketStorageLimits? limits = null)
    {
        ArgumentNullException.ThrowIfNull(tables); limits ??= new(); limits.Validate();
        if (tables.NewTagMutationUnavailable) throw new InvalidOperationException("Borrowed owner unavailable.");
        var owner = new Recovered_BucketStorageOwner(tables, prior, limits);
        lock (ClaimLock)
        {
            if (Claims.TryGetValue(tables, out _)) throw new InvalidOperationException("NEW exclusive bucket fragment already held.");
            Claims.Add(tables, owner);
        }
        return owner;
    }
    public New_BucketInitialization NewBeginAtF8e994()
    {
        RequireLive(); if (_operation is not null) throw new InvalidOperationException("No retry of a source prefix, including after NEW cancellation.");
        if (Tables.NewTagMutationUnavailable) throw new InvalidOperationException("Borrowed owner unavailable.");
        var operation = new New_BucketInitialization(this, Tables.LastSourceAccountedAtB0, Tables.RootAt50);
        _operation = operation;
        if (_limits.MaximumOwnedBackingBytes < 8) { operation.Phase = New_BucketOperationPhase.FirstBudgetRejected; return operation; }
        Recovered_SingleBucket first;
        try { first = new(); }
        catch (OutOfMemoryException) { operation.Phase = New_BucketOperationPhase.FirstManagedAllocationFailed; return operation; }
        if (SharedChanged(operation)) { first.NewRelease(); operation.Phase = New_BucketOperationPhase.SharedOwnerChanged; return operation; }
        _bucket68 = first; _store68 = 0xf8e9bd;
        operation.Writes = New_BucketSourceWrites.Pointer68;
        operation.Phase = New_BucketOperationPhase.FirstBucketPublished;
        return operation;
    }
    internal New_BucketOperationResult Advance(New_BucketInitialization operation)
    {
        RequireOperation(operation);
        if (operation.Phase != New_BucketOperationPhase.FirstBucketPublished) throw new InvalidOperationException("Operation is terminal; no retry.");
        if (SharedChanged(operation)) { operation.Phase = New_BucketOperationPhase.SharedOwnerChanged; return operation.Result; }
        if (_limits.MaximumOwnedBackingBytes < 16) { operation.Phase = New_BucketOperationPhase.SecondBudgetRejected; return operation.Result; }
        Recovered_SingleBucket second;
        try { second = new(); }
        catch (OutOfMemoryException) { operation.Phase = New_BucketOperationPhase.SecondManagedAllocationFailed; return operation.Result; }
        if (SharedChanged(operation)) { second.NewRelease(); operation.Phase = New_BucketOperationPhase.SharedOwnerChanged; return operation.Result; }
        // After this publication there are no required allocations/callbacks in the admitted exclusive domain.
        _bucket80 = second; _store80 = 0xf8e9de;
        Tables.Recovered_BucketChargeAtF8e9f8();
        _size70 = new(1, 0xf8ea03);
        _size58 = new(_size70.Value, 0xf8ea15);
        _count78 = new(0, 0xf8ea1c);
        _count60 = new(_count78.Value, 0xf8ea30);
        second.Recovered_ClearAtF8ea47();
        ulong actual = second.Recovered_ReadAtF8ea4e();
        _bucket68!.Recovered_CopyAtF8ea51(actual);
        operation.Writes = (New_BucketSourceWrites)511;
        operation.Phase = New_BucketOperationPhase.NormalInitializationEffectsCompleted;
        return operation.Result;
    }
    private bool SharedChanged(New_BucketInitialization operation)
        => Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != operation.PriorCounter || !ReferenceEquals(Tables.RootAt50, operation.PriorRoot);
    internal void Cancel(New_BucketInitialization operation)
    {
        RequireOperation(operation);
        if (operation.Phase is New_BucketOperationPhase.NormalInitializationEffectsCompleted or New_BucketOperationPhase.NewCancelled)
            throw new InvalidOperationException("Completed/cancelled operation cannot be cancelled.");
        // NEW cleanup of only our incomplete backing, even after a borrowed-owner contract violation.
        // No borrowed counter/root/table is rewritten; prior numeric fields have not yet been changed.
        _bucket68?.NewRelease(); _bucket68 = null; _store68 = null;
        _bucket80?.NewRelease(); _bucket80 = null; _store80 = null;
        operation.Phase = New_BucketOperationPhase.NewCancelled;
    }
    private void RequireOperation(New_BucketInitialization operation)
    {
        RequireLive(); ArgumentNullException.ThrowIfNull(operation);
        if (!ReferenceEquals(operation.Owner, this) || !ReferenceEquals(_operation, operation)) throw new InvalidOperationException("Foreign/stale operation.");
    }
    private void RequireLive() { if (_disposed) throw new ObjectDisposedException(nameof(Recovered_BucketStorageOwner)); }
    public void Dispose()
    {
        if (_disposed) return;
        if (_operation is not null && _operation.Phase is not (New_BucketOperationPhase.NormalInitializationEffectsCompleted or New_BucketOperationPhase.NewCancelled)) Cancel(_operation);
        NewReleaseOwnedUserdata(); NewReleaseOwnedStrings();
        _bucket68?.NewRelease(); _bucket68 = null; _bucket80?.NewRelease(); _bucket80 = null;
        _disposed = true; lock (ClaimLock) Claims.Remove(Tables);
        // NEW own-resource lifetime only. Historical source accounting and every borrowed object survive.
    }
}
