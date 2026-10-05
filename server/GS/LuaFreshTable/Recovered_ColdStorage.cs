namespace Jianxia2.Server.GS.LuaFreshTable;

public readonly record struct New_ColdFieldWrite(uint Address, int Offset, int Width);
public readonly record struct New_ColdScalar(ulong Value, uint Address);
public sealed record New_ColdStorageLimits
{
    public New_FreshTableLimits Tables { get; init; } = new();
    public New_StackStorageLimits Stack { get; init; } = new();
    public New_BucketStorageLimits Buckets { get; init; } = new();
    public New_StringStorageLimits Strings { get; init; } = new();
    public New_TagLimits Tags { get; init; } = new();
    public New_ReferenceLimits References { get; init; } = new();
    public New_StartupClosureLimits Closures { get; init; } = new();
    internal void Validate()
    { Tables.Validate(); Stack.Validate(); Buckets.Validate(); Strings.Validate(); Tags.Validate(); References.Validate(); Closures.Validate(); }
}

public sealed partial class Recovered_TableOwner
{
    internal static Recovered_TableOwner NewPrepareColdStorage(New_FreshTableLimits limits) => new(0, limits);
    internal void Recovered_ColdRootAtF8e654()
    { _root = null; _initialTableFieldStores = new(0xf8e654, 0); }
    internal void Recovered_ColdCounterAtF8e6a8()
    { _b0 = 0xf0; _initialTableFieldStores = new(0xf8e654, 0xf8e6a8); }
}
public sealed partial class Recovered_StackStorageOwner
{
    internal static Recovered_StackStorageOwner NewPrepareColdStorage(Recovered_TableOwner tables, New_StackStorageLimits limits)
    {
        var owner = new Recovered_StackStorageOwner(tables, null, limits);
        lock (ClaimLock) { if (Claims.TryGetValue(tables, out _)) throw new InvalidOperationException("NEW duplicate stack owner."); Claims.Add(tables, owner); }
        return owner;
    }
    internal void Recovered_ColdNullAtF8e5c8() { _cells = null; _storageStore = 0xf8e5c8; }
    /// <summary>Only the actual captured-top store after normal global-set return. The old cell is not cleared.</summary>
    public bool Recovered_GlobalPopAtF8626f(New_StackPosition capturedTop)
    {
        if (_disposed || Tables.NewHasPendingTableRehash || _newStackPushStopped || !TryOwnStackPosition(_position00, out var actual) || actual != capturedTop || capturedTop.CellIndex <= 0)
            return false; // NEW exclusive/range admission before this operation's effects.
        _position00 = new(true, capturedTop.Storage.GetPosition(capturedTop.CellIndex - 1), 0xf8626f);
        return true;
    }
}
public sealed partial class Recovered_BucketStorageOwner
{
    internal static Recovered_BucketStorageOwner NewPrepareColdStorage(Recovered_TableOwner tables, New_BucketStorageLimits limits)
    {
        var owner = new Recovered_BucketStorageOwner(tables, new(null, null, null, null), limits);
        lock (ClaimLock) { if (Claims.TryGetValue(tables, out _)) throw new InvalidOperationException("NEW duplicate bucket owner."); Claims.Add(tables, owner); }
        return owner;
    }
    internal void Recovered_ColdFieldsAtF8e5d4()
    {
        _size70 = new(0, 0xf8e5d4);
        _size58 = new(_size70.Value, 0xf8e5e6);
        _count78 = new(0, 0xf8e5ed);
        _count60 = new(_count78.Value, 0xf8e601);
        _bucket68 = null; _store68 = 0xf8e609;
        _bucket80 = null; _store80 = 0xf8e615;
    }
}
public sealed partial class Recovered_TagTableOwner
{
    public uint? NewColdNullTableStore { get; private set; }
    internal static Recovered_TagTableOwner NewPrepareColdStorage(Recovered_TableOwner tables, New_TagLimits limits)
        => NewClaim(tables, null, null, limits); // metadata only; the actual cold stores follow before publication.
    internal void Recovered_ColdFieldsAtF8e660()
    { _rows = null; NewColdNullTableStore = 0xf8e660; _last = -1; _lastStore = 0xf8e66f; }
}

/// <summary>
/// Actual same-owner storage fragments and the fixed f8e5c8..f8e6e4 stores. Metadata preparation
/// is NEW and remains private until these stores finish. No observed root/counter/null input,
/// native240B allocation, VM certificate, collector or executable callback is supplied.
/// </summary>
public sealed partial class Recovered_ColdStorage : IDisposable
{
    private readonly New_ColdFieldWrite[] _writes = new New_ColdFieldWrite[26];
    private int _writeCount;
    private bool _disposed;
    public Recovered_TableOwner Tables { get; private set; } = null!;
    public Recovered_StackStorageOwner Stack { get; private set; } = null!;
    public Recovered_BucketStorageOwner Buckets { get; private set; } = null!;
    public Recovered_TagTableOwner Tags { get; private set; } = null!;
    public Recovered_ReferenceRecordOwner References { get; private set; } = null!;
    public Recovered_StartupClosureOwner Closures { get; private set; } = null!;
    public New_ColdScalar Field30 { get; private set; }
    public New_ColdScalar Field38 { get; private set; }
    public New_ColdScalar Field40 { get; private set; }
    public New_ColdScalar ThresholdAtA8 { get; private set; }
    public New_ColdScalar FieldB8 { get; private set; }
    public New_ColdScalar FieldC0 { get; private set; }
    public New_ColdScalar FieldC8 { get; private set; }
    public bool NewDisposed => _disposed;
    public bool NewAllResourcesLive => !_disposed && !Tables.NewDisposed && !Stack.NewDisposed &&
        !Buckets.NewDisposed && !Tags.NewDisposed && !Closures.NewDisposed && ReferenceFieldsLive();
    private bool ReferenceFieldsLive()
    { try { _ = References.ArrayAt98; return true; } catch (ObjectDisposedException) { return false; } }
    public New_ColdFieldWrite[] NewCopyColdTrace() => _writes.AsSpan(0, _writeCount).ToArray();
    private Recovered_ColdStorage() { }
    public static Recovered_ColdStorage Recovered_CreateAtF8e5c8(New_ColdStorageLimits? limits = null)
    {
        limits ??= new(); limits.Validate();
        var owner = new Recovered_ColdStorage();
        try
        {
            // NEW bounded metadata preparation, before any source store; actual resources are owned immediately.
            owner.Tables = Recovered_TableOwner.NewPrepareColdStorage(limits.Tables);
            owner.Stack = Recovered_StackStorageOwner.NewPrepareColdStorage(owner.Tables, limits.Stack);
            owner.Buckets = Recovered_BucketStorageOwner.NewPrepareColdStorage(owner.Tables, limits.Buckets);
            owner.Tags = Recovered_TagTableOwner.NewPrepareColdStorage(owner.Tables, limits.Tags);
            owner.References = Recovered_ReferenceRecordOwner.NewUninitialized(owner.Stack, limits.References);
            owner.Closures = Recovered_StartupClosureOwner.NewUninitialized(owner.Stack, limits.Closures);
            owner.ApplyColdStores(); return owner;
        }
        catch { owner.Dispose(); throw; } // NEW cleanup, not original allocator/unwind return.
    }
    private void Record(uint address, int offset, int width) => _writes[_writeCount++] = new(address, offset, width);
    private void ApplyColdStores()
    {
        Stack.Recovered_ColdNullAtF8e5c8(); Record(0xf8e5c8, 8, 8);
        Buckets.Recovered_ColdFieldsAtF8e5d4();
        Record(0xf8e5d4, 0x70, 4); Record(0xf8e5e6, 0x58, 4); Record(0xf8e5ed, 0x78, 8);
        Record(0xf8e601, 0x60, 8); Record(0xf8e609, 0x68, 8); Record(0xf8e615, 0x80, 8);
        Field30 = new(0, 0xf8e624); Record(0xf8e624, 0x30, 8);
        Field38 = new(0, 0xf8e630); Record(0xf8e630, 0x38, 8);
        Field40 = new(0, 0xf8e63c); Record(0xf8e63c, 0x40, 8);
        Closures.Recovered_InitializeAtF8e648(); Record(0xf8e648, 0x48, 8);
        Tables.Recovered_ColdRootAtF8e654(); Record(0xf8e654, 0x50, 8);
        Tags.Recovered_ColdFieldsAtF8e660(); Record(0xf8e660, 0x88, 8); Record(0xf8e66f, 0x90, 4);
        References.Recovered_InitializeAtF8e67d(); Record(0xf8e67d, 0x98, 8); Record(0xf8e68c, 0xa0, 4); Record(0xf8e69a, 0xa4, 4);
        Tables.Recovered_ColdCounterAtF8e6a8(); Record(0xf8e6a8, 0xb0, 8);
        ThresholdAtA8 = new(0x7ffffffd, 0xf8e6b7); Record(0xf8e6b7, 0xa8, 8);
        FieldB8 = new(0, 0xf8e6c6); Record(0xf8e6c6, 0xb8, 8);
        FieldC0 = new(0, 0xf8e6d5); Record(0xf8e6d5, 0xc0, 8);
        FieldC8 = new(0, 0xf8e6e4); Record(0xf8e6e4, 0xc8, 8);
    }
    public void Recovered_FinalThresholdAtF8e766()
    {
        if (_disposed || Tables.NewDisposed) throw new ObjectDisposedException(nameof(Recovered_ColdStorage));
        ThresholdAtA8 = new(unchecked(Tables.LastSourceAccountedAtB0 * 2UL), 0xf8e766);
    }
    public long NewOwnedBackingBytes => (Tables?.NewOwnedBackingBytes ?? 0) + (Stack?.NewOwnedBackingBytes ?? 0) +
        (Stack?.NewStackTableReferenceBackingBytes ?? 0) + (Stack?.NewStackClosureReferenceBackingBytes ?? 0) + (Stack?.NewStackStringReferenceBackingBytes ?? 0) + (Stack?.NewStackUserdataReferenceBackingBytes ?? 0) +
        (Buckets?.NewStringDomainBackingBytes ?? 0) + (Buckets?.NewUserdataBackingBytes ?? 0) + (Tags?.NewOwnedBackingBytes ?? 0) +
        (References?.NewOwnedBackingBytes ?? 0) + (Closures?.NewOwnedBackingBytes ?? 0);
    public void Dispose()
    {
        if (_disposed) return;
        // NEW whole-owned-resource cleanup. Table release drops node refs before strings/closures.
        Tables?.Dispose(); Stack?.Dispose(); References?.Dispose(); Closures?.Dispose(); Tags?.Dispose(); Buckets?.Dispose();
        _disposed = true; // historical b0 and scalar writes are retained, not decremented as a pretend GC.
    }
}
