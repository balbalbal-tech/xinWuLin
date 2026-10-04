using System.Buffers.Binary;
using Jianxia2.Server.GS.LuaStringHash;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_TableOwner
{
    internal void Recovered_StringChargeAtF8ee9e(int length) => _b0 = unchecked(_b0 + (ulong)length + 37UL);
    internal void Recovered_StringResizeChargeAtF8ec96(int oldSize, int newSize)
        => _b0 = unchecked(_b0 + ((ulong)(long)unchecked(newSize - oldSize) << 3));
}
public enum New_StringByteKind : byte { Unknown, SourceScalar, ManagedReference }
public readonly record struct New_StringByteObservation(byte? Value, New_StringByteKind Kind);
public readonly record struct New_StringReferenceObservation(bool IsKnown, Recovered_StringAtF8ed61? Reference);
/// <summary>Actual len+37 source-shaped backing plus explicit byte evidence; no CLR address is encoded.</summary>
public sealed partial class Recovered_StringAtF8ed61
{
    private byte[]? _bytes, _kinds;
    private Recovered_StringAtF8ed61? _next;
    internal Recovered_StringAtF8ed61(Recovered_BucketStorageOwner owner, int length) { Owner = owner; Length = length; }
    internal Recovered_BucketStorageOwner Owner { get; }
    internal Recovered_StringAtF8ed61? NewAllocationNext;
    public int Length { get; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => (_bytes?.LongLength ?? 0) + (_kinds?.LongLength ?? 0);
    public ulong HashAt00 { get { RequireLive(); return BinaryPrimitives.ReadUInt64LittleEndian(_bytes!); } }
    public int Field08 { get { RequireLive(); return BinaryPrimitives.ReadInt32LittleEndian(_bytes!.AsSpan(8)); } }
    public int Field20 { get { RequireLive(); return BinaryPrimitives.ReadInt32LittleEndian(_bytes!.AsSpan(32)); } }
    public ulong LengthAt10 { get { RequireLive(); return BinaryPrimitives.ReadUInt64LittleEndian(_bytes!.AsSpan(16)); } }
    public New_StringReferenceObservation NextAt18 { get { RequireLive(); return new(true, _next); } }
    public New_StringByteObservation ObserveByte(int offset)
    {
        RequireLive(); if (offset < 0 || offset >= _bytes!.Length) throw new ArgumentOutOfRangeException(nameof(offset));
        var kind = (New_StringByteKind)_kinds![offset]; return new(kind == New_StringByteKind.SourceScalar ? _bytes[offset] : null, kind);
    }
    public byte[] NewCopyPayload() { RequireLive(); return _bytes!.AsSpan(36, Length).ToArray(); }
    internal ReadOnlySpan<byte> Payload { get { RequireLive(); return _bytes!.AsSpan(36, Length); } }
    internal void NewAllocateBacking() { _bytes = new byte[checked(Length + 37)]; _kinds = new byte[_bytes.Length]; }
    internal void Recovered_InitializeAtF8ee26(ulong hash, ReadOnlySpan<byte> input)
    {
        Write32(32, 0);                       // f8ee2a
        Recovered_SetNext(null);             // f8ee35
        Write64(16, (ulong)input.Length);     // f8ee45
        Write64(0, hash);                     // f8ee51
        Write32(8, 0);                        // f8ee58; +0c..0f is not written
        input.CopyTo(_bytes!.AsSpan(36, input.Length)); // f8ee75, actual copy into distinct new backing
        _kinds!.AsSpan(36, input.Length).Fill((byte)New_StringByteKind.SourceScalar);
        _bytes![36 + input.Length] = 0; _kinds![36 + input.Length] = (byte)New_StringByteKind.SourceScalar; // f8ee82
    }
    internal void Recovered_SetNext(Recovered_StringAtF8ed61? next)
    {
        _next = next;
        if (next is null) Write64(24, 0);
        else _kinds!.AsSpan(24, 8).Fill((byte)New_StringByteKind.ManagedReference);
    }
    private void Write32(int offset, int value) { BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(offset), value); _kinds!.AsSpan(offset, 4).Fill((byte)New_StringByteKind.SourceScalar); }
    private void Write64(int offset, ulong value) { BinaryPrimitives.WriteUInt64LittleEndian(_bytes!.AsSpan(offset), value); _kinds!.AsSpan(offset, 8).Fill((byte)New_StringByteKind.SourceScalar); }
    private void RequireLive() { if (_bytes is null || _kinds is null) throw new ObjectDisposedException(nameof(Recovered_StringAtF8ed61)); }
    internal void NewReleaseBacking() { _bytes = null; _kinds = null; _next = null; NewAllocationNext = null; }
}
/// <summary>The historical type name/API is retained; a resized instance holds an actual 8*N array.</summary>
public sealed partial class Recovered_SingleBucket
{
    private int _stringCapacity = 1;
    private Recovered_StringAtF8ed61?[]? _stringHeads;
    private byte[]? _stringHeadKnown;
    private Recovered_SingleBucket(int capacity) { _stringCapacity = capacity; } // allocation is separately owned below
    public int NewStringBucketCapacity { get { RequireLive(); return _stringCapacity; } }
    public long NewTypedHeadBackingBytes => (_stringHeads?.LongLength ?? 0) * IntPtr.Size + (_stringHeadKnown?.LongLength ?? 0);
    public New_StringReferenceObservation NewObserveStringHead(int index)
    {
        RequireLive(); if (index < 0 || index >= _stringCapacity) throw new ArgumentOutOfRangeException(nameof(index));
        if (_stringHeads is null) return index == 0 && ObserveWord() == 0 ? new(true, null) : new(false, null);
        return new(_stringHeadKnown![index] != 0, _stringHeads[index]);
    }
    public New_StringByteObservation NewObserveStringSlotByte(int index, int offset)
    {
        var head = NewObserveStringHead(index); if (offset is < 0 or >= 8) throw new ArgumentOutOfRangeException(nameof(offset));
        return !head.IsKnown ? new(null, New_StringByteKind.Unknown) : head.Reference is null ? new(0, New_StringByteKind.SourceScalar) : new(null, New_StringByteKind.ManagedReference);
    }
    internal void NewAttachInitialStringHeads()
    {
        RequireLive(); if (_stringHeads is not null || _stringCapacity != 1 || ObserveWord() != 0) throw new InvalidOperationException("Not a source-known empty initial bucket.");
        var heads = new Recovered_StringAtF8ed61?[1]; var known = new byte[1]; known[0] = 1;
        _stringHeads = heads; _stringHeadKnown = known; // NEW typed representation of the already observed null
    }
    internal static Recovered_SingleBucket NewAllocateStringArray(int capacity)
    {
        var array = new Recovered_SingleBucket(capacity);
        try { array._bytes = new byte[checked(capacity * 8)]; array._stringHeads = new Recovered_StringAtF8ed61?[capacity]; array._stringHeadKnown = new byte[capacity]; }
        catch { array.NewRelease(); throw; }
        return array;
    }
    internal void Recovered_ClearStringArrayAtF8eb86()
    { for (int index = 0; index < _stringCapacity; index++) Recovered_SetStringHead(index, null, 0xf8eb86); }
    internal Recovered_StringAtF8ed61? Recovered_GetStringHead(int index)
    {
        var head = NewObserveStringHead(index); if (!head.IsKnown) throw new InvalidOperationException("Unobserved bucket head."); return head.Reference;
    }
    internal void Recovered_SetStringHead(int index, Recovered_StringAtF8ed61? node, uint sourceAddress)
    {
        _stringHeads![index] = node; _stringHeadKnown![index] = 1;
        if (node is null) _bytes!.AsSpan(checked(index * 8), 8).Clear();
        if (index == 0) { _known = node is null; LastSourceWriteAddress = sourceAddress; }
        // Non-null pointer bits are unknown; only the actual managed reference is supplied.
    }
    private void NewReleaseStringHeadBacking() { _stringHeads = null; _stringHeadKnown = null; }
}
public sealed record New_StringStorageLimits
{
    public int MaximumInputBytes { get; init; } = 1024 * 1024;
    public int MaximumOwnedStrings { get; init; } = 16384;
    public int MaximumBuckets { get; init; } = 65536;
    public long MaximumOwnedBackingBytes { get; init; } = 32 * 1024 * 1024;
    public long MaximumResizePeakBackingBytes { get; init; } = 64 * 1024 * 1024;
    internal void Validate()
    {
        if (MaximumInputBytes is < 0 or > 4 * 1024 * 1024 || MaximumOwnedStrings is < 0 or > 65536 || MaximumBuckets is < 1 or > 1048576 || MaximumOwnedBackingBytes is < 0 or > 256 * 1024 * 1024 || MaximumResizePeakBackingBytes is < 0 or > 512 * 1024 * 1024)
            throw new ArgumentOutOfRangeException(nameof(New_StringStorageLimits));
    }
}
public enum New_StringEnableOutcome { Enabled, AlreadyEnabled, InitialStateUnavailable, SharedOwnerUnavailable, BackingBudgetRejected, ManagedAllocationFailed }
public enum New_StringInternOutcome
{
    ExistingObjectReturned, NewObjectReturned, InsertedAwaitingResize, NotEnabled,
    EarlierOperationIncomplete, SharedOwnerUnavailable, InputBudgetRejected, CountBudgetRejected,
    NodeBackingBudgetRejected, ManagedNodeAllocationFailed, ResizeCapacityBudgetRejected,
    ResizeBackingBudgetRejected, ResizePeakBudgetRejected, ManagedResizeAllocationFailed,
    SharedOwnerChanged, NewAbandonedInsertedPrefix
}
[Flags]
public enum New_StringSourceWrites
{ None = 0, StringBody = 1, StringCharge = 2, NodeNext = 4, BucketHead = 8, Count = 16, NewBucketsCleared = 32, Rehashed = 64, OldBucketsReleased = 128, ResizeCharge = 256, Size = 512, Pointer = 1024 }
public readonly record struct New_StringInternResult(New_StringInternOutcome Outcome, Recovered_StringAtF8ed61? ManagedNormalReturn, New_StringSourceWrites SourceWrites)
{ public ulong? OriginalPointerReturn => null; public bool NativeExecutionOccurred => false; }
public readonly record struct New_StringInternStart(New_StringInternResult Result, New_StringResizeOperation? Operation);
public static class Recovered_StringResizeArithmetic
{
    public static bool RequiredAtF8ed21(ulong countAfterInsert, int observedSize)
        => countAfterInsert > unchecked((ulong)(long)observedSize) && observedSize <= 0x3ffffffd;
    public static ulong ChargeAtF8ec96(int oldSize, int newSize) => unchecked((ulong)(long)unchecked(newSize - oldSize) << 3);
}
/// <summary>NEW suspension immediately before resize allocation, after actual insertion side effects.</summary>
public sealed class New_StringResizeOperation
{
    internal New_StringResizeOperation(Recovered_BucketStorageOwner owner, Recovered_StringAtF8ed61 inserted, Recovered_SingleBucket oldArray, int oldSize, int newSize)
    { Owner = owner; InsertedObject = inserted; OldArray = oldArray; OldSize = oldSize; NewSize = newSize; }
    internal Recovered_BucketStorageOwner Owner { get; }
    internal Recovered_SingleBucket OldArray { get; }
    internal int OldSize { get; }
    internal ulong ExpectedCounter, ExpectedCount;
    internal Recovered_TableAtF8f6e8? ExpectedTableRoot;
    public Recovered_StringAtF8ed61 InsertedObject { get; }
    public int NewSize { get; }
    public New_StringInternResult Result { get; internal set; }
    public New_StringInternResult NewAdvance(Recovered_BucketStorageOwner owner) => owner.AdvanceStringResize(this);
    public void NewAbandon(Recovered_BucketStorageOwner owner) => owner.AbandonStringResize(this);
}
public sealed partial class Recovered_BucketStorageOwner
{
    private New_StringStorageLimits? _stringLimits;
    private Recovered_StringAtF8ed61? _allOwnedStrings;
    private long _stringBacking;
    private int _ownedStringCount;
    private New_StringResizeOperation? _pendingStringResize;
    public int NewOwnedStrings => _ownedStringCount;
    public long NewOwnedStringBackingBytes => _stringBacking;
    public long NewStringDomainBackingBytes => NewOwnedBackingBytes + _stringBacking + (_bucket68?.NewTypedHeadBackingBytes ?? 0) + (_bucket80?.NewTypedHeadBackingBytes ?? 0);
    public New_StringEnableOutcome NewEnableStringStorage(New_StringStorageLimits? limits = null)
    {
        RequireLive(); limits ??= new(); limits.Validate();
        if (_stringLimits is not null) return New_StringEnableOutcome.AlreadyEnabled;
        if (Tables.NewTagMutationUnavailable) return New_StringEnableOutcome.SharedOwnerUnavailable;
        if (_operation?.Result.Phase != New_BucketOperationPhase.NormalInitializationEffectsCompleted || _size58.Value != 1 || _count60.Value != 0 || _bucket68?.ObserveWord() != 0)
            return New_StringEnableOutcome.InitialStateUnavailable;
        if (NewOwnedBackingBytes + IntPtr.Size + 1 > limits.MaximumOwnedBackingBytes) return New_StringEnableOutcome.BackingBudgetRejected;
        try { _bucket68.NewAttachInitialStringHeads(); }
        catch (OutOfMemoryException) { return New_StringEnableOutcome.ManagedAllocationFailed; }
        _stringLimits = limits; return New_StringEnableOutcome.Enabled;
    }
    public New_StringInternStart NewBeginStringAtF8ed61(ReadOnlySpan<byte> input)
    {
        RequireLive();
        if (_stringLimits is null) return RejectString(New_StringInternOutcome.NotEnabled);
        if (_pendingStringResize is not null) return RejectString(New_StringInternOutcome.EarlierOperationIncomplete);
        if (Tables.NewTagMutationUnavailable) return RejectString(New_StringInternOutcome.SharedOwnerUnavailable);
        if (input.Length > _stringLimits.MaximumInputBytes) return RejectString(New_StringInternOutcome.InputBudgetRejected);
        int size = _size58.Value!.Value;
        ulong hash = Recovered_StringHashAtF8eacf.Compute(input);
        int index = unchecked((int)(uint)hash) & unchecked(size - 1);
        var oldHead = _bucket68!.Recovered_GetStringHead(index);
        var current = oldHead;
        while (current is not null)
        {
            // Original memcmp is used only for equality; exact byte equality implements that branch.
            if (current.LengthAt10 == (ulong)input.Length && input.SequenceEqual(current.Payload))
                return new(new(New_StringInternOutcome.ExistingObjectReturned, current, New_StringSourceWrites.None), null);
            current = current.NextAt18.Reference;
        }
        if (_ownedStringCount >= _stringLimits.MaximumOwnedStrings) return RejectString(New_StringInternOutcome.CountBudgetRejected);
        long nodeBytes = checked(2L * (input.Length + 37L));
        if (nodeBytes > _stringLimits.MaximumOwnedBackingBytes - NewStringDomainBackingBytes) return RejectString(New_StringInternOutcome.NodeBackingBudgetRejected);
        ulong count = unchecked(_count60.Value!.Value + 1UL);
        bool resize = Recovered_StringResizeArithmetic.RequiredAtF8ed21(count, size);
        ulong priorCounter = Tables.LastSourceAccountedAtB0; var priorRoot = Tables.RootAt50; ulong priorCount = _count60.Value.Value;
        Recovered_StringAtF8ed61? node = null; New_StringResizeOperation? operation = null;
        try
        {
            node = new(this, input.Length); node.NewAllocateBacking();
            if (resize) operation = new(this, node, _bucket68, size, unchecked(size * 2));
        }
        catch (OutOfMemoryException) { node?.NewReleaseBacking(); return RejectString(New_StringInternOutcome.ManagedNodeAllocationFailed); }
        if (Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != priorCounter || !ReferenceEquals(Tables.RootAt50, priorRoot) || _count60.Value != priorCount)
        { node.NewReleaseBacking(); return RejectString(New_StringInternOutcome.SharedOwnerChanged); }
        // All result/session allocation precedes source body publication, accounting and linking.
        node.Recovered_InitializeAtF8ee26(hash, input);
        node.NewAllocationNext = _allOwnedStrings; _allOwnedStrings = node; _stringBacking += nodeBytes; _ownedStringCount++;
        Tables.Recovered_StringChargeAtF8ee9e(input.Length);
        node.Recovered_SetNext(oldHead);                           // f8ecec
        _bucket68.Recovered_SetStringHead(index, node, 0xf8ed0a);
        count = unchecked(_count60.Value!.Value + 1UL); // source re-read after publishing the head
        _count60 = new(count, 0xf8ed1d);
        const New_StringSourceWrites prefix = New_StringSourceWrites.StringBody | New_StringSourceWrites.StringCharge | New_StringSourceWrites.NodeNext | New_StringSourceWrites.BucketHead | New_StringSourceWrites.Count;
        if (!resize) return new(new(New_StringInternOutcome.NewObjectReturned, node, prefix), null);
        operation!.ExpectedCounter = Tables.LastSourceAccountedAtB0; operation.ExpectedTableRoot = priorRoot; operation.ExpectedCount = count;
        operation.Result = new(New_StringInternOutcome.InsertedAwaitingResize, null, prefix);
        _pendingStringResize = operation;
        return new(operation.Result, operation);
    }
    private static New_StringInternStart RejectString(New_StringInternOutcome outcome) => new(new(outcome, null, New_StringSourceWrites.None), null);
    internal New_StringInternResult AdvanceStringResize(New_StringResizeOperation operation)
    {
        RequireStringOperation(operation);
        if (operation.Result.Outcome != New_StringInternOutcome.InsertedAwaitingResize) throw new InvalidOperationException("Terminal resize cannot retry as native success.");
        if (StringSharedChanged(operation)) return StopString(operation, New_StringInternOutcome.SharedOwnerChanged);
        if (operation.NewSize > _stringLimits!.MaximumBuckets) return StopString(operation, New_StringInternOutcome.ResizeCapacityBudgetRejected);
        long newBytes = checked((long)operation.NewSize * (8 + IntPtr.Size + 1));
        long oldBytes = operation.OldArray.NewOwnedBackingBytes + operation.OldArray.NewTypedHeadBackingBytes;
        if (NewStringDomainBackingBytes - oldBytes + newBytes > _stringLimits.MaximumOwnedBackingBytes) return StopString(operation, New_StringInternOutcome.ResizeBackingBudgetRejected);
        if (newBytes > _stringLimits.MaximumResizePeakBackingBytes - NewStringDomainBackingBytes) return StopString(operation, New_StringInternOutcome.ResizePeakBudgetRejected);
        Recovered_SingleBucket array;
        try { array = Recovered_SingleBucket.NewAllocateStringArray(operation.NewSize); }
        catch (OutOfMemoryException) { return StopString(operation, New_StringInternOutcome.ManagedResizeAllocationFailed); }
        if (StringSharedChanged(operation)) { array.NewRelease(); return StopString(operation, New_StringInternOutcome.SharedOwnerChanged); }
        // No required allocation or callback remains after this point in the admitted exclusive domain.
        array.Recovered_ClearStringArrayAtF8eb86();
        for (int index = 0; index < operation.OldSize; index++)
        {
            var node = operation.OldArray.Recovered_GetStringHead(index);
            while (node is not null)
            {
                var next = node.NextAt18.Reference;                 // f8ebc7 before rewriting next
                int destination = unchecked((int)(uint)node.HashAt00) & unchecked(operation.NewSize - 1);
                node.Recovered_SetNext(array.Recovered_GetStringHead(destination)); // f8ec19
                array.Recovered_SetStringHead(destination, node, 0xf8ec2e);
                node = next;
            }
        }
        operation.OldArray.NewRelease();                            // f8ec6a, only old bucket backing
        Tables.Recovered_StringResizeChargeAtF8ec96(operation.OldSize, operation.NewSize);
        _size58 = new(operation.NewSize, 0xf8eca4);
        _bucket68 = array; _store68 = 0xf8ecae;
        operation.Result = new(New_StringInternOutcome.NewObjectReturned, operation.InsertedObject,
            operation.Result.SourceWrites | New_StringSourceWrites.NewBucketsCleared | New_StringSourceWrites.Rehashed | New_StringSourceWrites.OldBucketsReleased | New_StringSourceWrites.ResizeCharge | New_StringSourceWrites.Size | New_StringSourceWrites.Pointer);
        _pendingStringResize = null;
        return operation.Result;
    }
    private bool StringSharedChanged(New_StringResizeOperation operation)
        => Tables.NewTagMutationUnavailable || Tables.LastSourceAccountedAtB0 != operation.ExpectedCounter || !ReferenceEquals(Tables.RootAt50, operation.ExpectedTableRoot) || !ReferenceEquals(_bucket68, operation.OldArray) || _size58.Value != operation.OldSize || _count60.Value != operation.ExpectedCount;
    private static New_StringInternResult StopString(New_StringResizeOperation operation, New_StringInternOutcome outcome)
    { operation.Result = new(outcome, null, operation.Result.SourceWrites); return operation.Result; }
    internal void AbandonStringResize(New_StringResizeOperation operation)
    {
        RequireStringOperation(operation);
        if (operation.Result.Outcome is New_StringInternOutcome.NewObjectReturned or New_StringInternOutcome.NewAbandonedInsertedPrefix) throw new InvalidOperationException("Completed/abandoned resize cannot be abandoned.");
        operation.Result = new(New_StringInternOutcome.NewAbandonedInsertedPrefix, null, operation.Result.SourceWrites);
        // The inserted node, head/count and charge remain held. Continuation stays blocked until own disposal.
    }
    private void RequireStringOperation(New_StringResizeOperation operation)
    { RequireLive(); ArgumentNullException.ThrowIfNull(operation); if (!ReferenceEquals(operation.Owner, this) || !ReferenceEquals(_pendingStringResize, operation)) throw new InvalidOperationException("Foreign/stale string resize operation."); }
    private void NewReleaseOwnedStrings()
    {
        var node = _allOwnedStrings;
        while (node is not null) { var next = node.NewAllocationNext; node.NewReleaseBacking(); node = next; }
        _allOwnedStrings = null; _stringBacking = 0; _ownedStringCount = 0;
        if (_pendingStringResize is not null) _pendingStringResize.Result = new(New_StringInternOutcome.NewAbandonedInsertedPrefix, null, _pendingStringResize.Result.SourceWrites);
        _pendingStringResize = null;
        // NEW managed cleanup only; historical TableOwner b0 and every borrowed table/tag/stack survive.
    }
}
