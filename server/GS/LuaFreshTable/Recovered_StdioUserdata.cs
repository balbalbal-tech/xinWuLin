using System.Buffers.Binary;
using System.Runtime.InteropServices;
namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_UserdataAtF8eece
{
    private New_InputResourceLease?[]? _externalLease;
    private GCHandle _internalPin;
    private Recovered_UserdataAtF8eece(Recovered_BucketStorageOwner owner, New_InputResourceLease lease)
    { Owner = owner; _bytes = new byte[40]; _known = new byte[40]; _payload = null; _externalLease = new New_InputResourceLease?[1] { lease }; }
    internal static Recovered_UserdataAtF8eece NewExternal(Recovered_BucketStorageOwner owner, New_InputResourceLease lease) => new(owner, lease);
    public bool NewExternalResourceShape => _payload is null;
    public long NewExternalLeaseBackingBytes => (_externalLease?.LongLength ?? 0) * IntPtr.Size;
    public bool NewInternalBackingPinned => _internalPin.IsAllocated;
    public bool NewTryObserveMappedPayloadAddress(out ulong address)
    {
        address = 0;
        if (_bytes is null || Owner.NewDisposed || Owner.Tables.NewTagMutationUnavailable || !WordKnown(8, New_UserdataByteKind.ManagedReference)) return false;
        if (_payload is null) return _externalLease?[0]?.NewTryObserveMappedAddress(out address) == true;
        if (!_internalPin.IsAllocated) return false;
        address = unchecked((ulong)_internalPin.AddrOfPinnedObject().ToInt64()) + 40; return true;
    }
    internal void NewPinControlBacking() { Live(); if (_payload is null || _bytes!.Length != 56) throw new InvalidOperationException("Actual control backing required."); if (!_internalPin.IsAllocated) _internalPin = GCHandle.Alloc(_bytes, GCHandleType.Pinned); }
    internal bool NewReadTag(out int value)
    { Live(); value = 0; for (int i = 0; i < 4; i++) if (_known![i] != (byte)New_UserdataByteKind.SourceScalar) return false; value = BinaryPrimitives.ReadInt32LittleEndian(_bytes); return true; }
    internal void Recovered_ExternalLengthAtF8ef27() { Live(); _bytes!.AsSpan(16, 8).Clear(); _known!.AsSpan(16, 8).Fill((byte)New_UserdataByteKind.SourceScalar); }
    internal void Recovered_ExternalPayloadAtF8ef4e() { Live(); if (_externalLease?[0]?.NewTryObserveMappedAddress(out _) != true) throw new InvalidOperationException("Lease revoked."); _known!.AsSpan(8, 8).Fill((byte)New_UserdataByteKind.ManagedReference); }
    internal void Recovered_ExternalTagAtF8f05d(int tag) => Write32(0, tag);
    internal bool NewHoldsLiveExternal => _bytes is not null && _externalLease?[0]?.NewTryObserveMappedAddress(out _) == true;
    private void NewReleaseStdioIdentity() { _externalLease?[0]?.Dispose(); _externalLease = null; if (_internalPin.IsAllocated) _internalPin.Free(); }
}
public sealed partial class Recovered_SingleBucket
{
    private Recovered_SingleBucket(int size, bool userdata)
    { if (size is not (2 or 4) || !userdata) throw new ArgumentOutOfRangeException(nameof(size)); _bytes = new byte[checked(size * 8)]; _userdataHeads = new Recovered_UserdataAtF8eece?[size]; _userdataHeadKnown = new byte[size]; }
    internal static Recovered_SingleBucket NewUserdataPair() => new(2, true);
    public New_UserdataReferenceObservation NewObserveUserdataHead(int index)
    {
        RequireLive(); if (index < 0 || index >= _bytes!.Length / 8) throw new ArgumentOutOfRangeException(nameof(index));
        if (_userdataHeads is null) return index == 0 && ObserveWord() == 0 ? new(true, null) : new(false, null);
        return new(_userdataHeadKnown![index] != 0, _userdataHeads[index]);
    }
    internal void Recovered_ClearUserdataHeadAtF8eb86(int index)
    { RequireLive(); _bytes!.AsSpan(index * 8, 8).Clear(); _userdataHeads![index] = null; _userdataHeadKnown![index] = 1; LastSourceWriteAddress = 0xf8eb86; }
    internal void Recovered_MoveUserdataHeadAtF8ec2e(int index, Recovered_UserdataAtF8eece value)
    { RequireLive(); _userdataHeads![index] = value; _userdataHeadKnown![index] = 1; _known = false; LastSourceWriteAddress = 0xf8ec2e; }
}
public sealed partial class Recovered_TableOwner
{
    internal void Recovered_ExternalUserdataChargeAtF8ef69() => _b0 = unchecked(_b0 + 37UL);
    internal void Recovered_UserdataResizeChargeAtF8ec96() => _b0 = unchecked(_b0 + 8UL);
}
public enum New_StdioUserdataPhase
{
    Admitted, DestinationCaptured, LookupMiss, Allocated, MarkWritten, NextInitialized, LengthWritten, TagZeroWritten,
    PayloadWritten, Charged, NextLinked, HeadPublished, CountWritten, NewBucketsAllocated, FirstBucketCleared,
    BucketsCleared, MoveSelected, MoveNextSaved, MoveHashRead, MoveNextWritten, MoveHeadWritten,
    MovesCompleted, OldBucketReleased, ResizeCharged, SizeWritten, NewBucketPublished, TagWritten,
    StackPayloadWritten, StackTypeWritten, NormalReturn, Stopped, OwnerDisposed
}
public sealed class New_StdioUserdataResult
{
    public New_StdioUserdataPhase Phase { get; internal set; }
    public New_StdioUserdataPhase LastCompletedPhase { get; internal set; }
    public uint? StoppedBeforeAddress { get; internal set; }
    public string? Failure { get; internal set; }
    public Recovered_UserdataAtF8eece? Object { get; internal set; }
    public New_StackPosition? CapturedDestination { get; internal set; }
    public Recovered_SingleBucket? OldBucket { get; internal set; }
    public Recovered_SingleBucket? NewBucket { get; internal set; }
    public int MovedObjects { get; internal set; }
    public bool LimitWritten { get; internal set; }
    public bool OriginalFilePointerObserved => false;
    public bool NativeExecutionOccurred => false;
}
internal sealed class New_StdioUserdataOperation
{
    internal required Recovered_StackStorageOwner Stack;
    internal required New_InputResourceLease Lease;
    internal required New_StdioUserdataResult Result;
    internal required long BodyBudget;
    internal required long BucketPeakBudget;
    internal Recovered_UserdataAtF8eece? Current, SavedNext;
    internal int MoveIndex;
    internal int Tag;
}
public sealed partial class Recovered_BucketStorageOwner
{
    private Recovered_UserdataAtF8eece?[]? _externalUserdata;
    private New_StdioUserdataOperation? _stdioOperation;
    private Recovered_SingleBucket? _stdioPendingBucket;
    public long NewExternalUserdataBackingBytes => (_externalUserdata?.LongLength ?? 0) * IntPtr.Size + NewSumExternalBacking() + NewOutputPreparationBackingBytes +
        (_stdioPendingBucket is { } pending && !ReferenceEquals(pending, _bucket80) ? pending.NewOwnedBackingBytes + pending.NewUserdataHeadBackingBytes : 0);
    public Recovered_UserdataAtF8eece? NewOwnedExternalUserdata => _externalUserdata?[0];
    internal bool NewOwnsLiveStdioValue(Recovered_UserdataAtF8eece value)
        => !_disposed && !value.NewStorageReleased && ReferenceEquals(value.Owner, this) &&
           (ReferenceEquals(value, _ownedUserdata) || NewIsOwnedExternal(value) && value.NewHoldsLiveExternal);
    internal New_StdioUserdataResult NewBeginStdioUserdata(Recovered_StackStorageOwner stack, New_InputResourceLease lease, int tag,
        long bodyBudget = 96, long bucketPeakBudget = 51)
    {
        if (bodyBudget is < 0 or > 64 * 1024 * 1024 || bucketPeakBudget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(bodyBudget));
        if (_disposed || Tables.NewTagMutationUnavailable || _stdioOperation is not null || _pendingStringResize is not null || stack.NewDisposed || !ReferenceEquals(stack.Tables, Tables) ||
            _ownedUserdata is null || _ownedUserdata.NewStorageReleased || _size70.Value != 1 || _count78.Value != 1 || _bucket80 is null ||
            _bucket80.NewObserveFirstUserdata().Object != _ownedUserdata || !stack.NewUserdataStackPosition(out _) || tag != 6 || lease.NewRole != New_TemporaryResourceRole.Input)
            return new() { Phase = New_StdioUserdataPhase.Stopped, Failure = "Admission", StoppedBeforeAddress = 0xf85b60 };
        var borrow = lease.NewBorrowFor(Tables);
        if (borrow is null) return new() { Phase = New_StdioUserdataPhase.Stopped, Failure = "Lease", StoppedBeforeAddress = 0xf992d3 };
        try
        {
            _ownedUserdata.NewPinControlBacking();
            borrow.NewBeforeProducerAllocation(New_StdioAllocationPoint.ProducerResult);
            var r = new New_StdioUserdataResult { OldBucket = _bucket80 };
            borrow.NewBeforeProducerAllocation(New_StdioAllocationPoint.ProducerOperation);
            var operation = new New_StdioUserdataOperation { Stack = stack, Lease = borrow, Result = r, BodyBudget = bodyBudget, BucketPeakBudget = bucketPeakBudget, Tag = tag };
            _stdioOperation = operation; // transfer only after every preparation allocation succeeds
            return r;
        }
        catch
        {
            borrow.Dispose(); // the unpublished lease is ours; the control pin still belongs to its real owner
            throw; // NEW managed failure, never an original EH or fabricated source return
        }
    }
    // Exact mathematical pointer hash; only live typed leases/backings supply inputs to actual lookup and migration.
    internal static uint Recovered_PointerHash(ulong pointer, int size) => unchecked((uint)(pointer >> 3) & (uint)(size - 1));
    internal Recovered_UserdataAtF8eece? NewLookupStdio(New_InputResourceLease lease, int tag, List<uint>? trace = null)
    {
        var gate = lease.NewResourceGate ?? throw new InvalidOperationException("Released resource lease.");
        lock (gate)
        {
        if (_disposed || _size70.Value is not (1 or 2 or 4) || _bucket80 is null || !NewLiveStdioGroup(lease)) throw new InvalidOperationException("Unavailable bucket.");
        // Validate the actual receiver before reading this resource's mapped witness.
        using var proof = lease.NewBorrowFor(Tables); if (proof is null || !proof.NewTryObserveMappedAddress(out ulong pointer)) throw new InvalidOperationException("Foreign receiver or revoked identity.");
        uint at = Recovered_PointerHash(pointer, _size70.Value!.Value);
        var head = _bucket80.NewObserveUserdataHead((int)at); if (!head.IsKnown) throw new InvalidOperationException("Unknown bucket.");
        var item = head.Object;
        for (int visited = 0; item is not null; visited++)
        {
            if (visited >= 1 + NewHeldExternalCount || !NewOwnsLiveStdioValue(item)) throw new InvalidOperationException("Unknown/cyclic userdata ownership.");
            trace?.Add(0xf8f003);
            if (!item.NewTryObserveMappedPayloadAddress(out ulong identity)) throw new InvalidOperationException("Revoked or unobserved payload identity.");
            if (identity == pointer)
            {
                trace?.Add(0xf8f011); if (!item.NewReadTag(out int actual)) throw new InvalidOperationException("Unknown tag.");
                trace?.Add(0xf8f013); if (actual == tag) return item;
                trace?.Add(0xf8f018); if (tag == -1) return item;
            }
            trace?.Add(0xf8f028); var next = item.NextAt18; if (!next.IsKnown) throw new InvalidOperationException("Unknown next."); item = next.Object;
        }
        return null;
    
        }
    }
    internal void NewAdvanceStdioUserdata(New_StdioUserdataOperation op)
    {
        if (!ReferenceEquals(op, _stdioOperation)) throw new InvalidOperationException("Foreign stdio operation.");
        if (op.Result.Phase is New_StdioUserdataPhase.NormalReturn or New_StdioUserdataPhase.Stopped or New_StdioUserdataPhase.OwnerDisposed) return;
        var gate = op.Lease.NewResourceGate;
        if (gate is null) { op.Stack.NewStopUserdataPush(); op.Result.StoppedBeforeAddress = NextAddress(op.Result.Phase); op.Result.Failure = "Released operation lease"; op.Result.Phase = New_StdioUserdataPhase.Stopped; return; }
        lock (gate)
        {
        if (!ReferenceEquals(op, _stdioOperation)) throw new InvalidOperationException("Foreign stdio operation.");
        var r = op.Result;
        if (r.Phase is New_StdioUserdataPhase.NormalReturn or New_StdioUserdataPhase.Stopped or New_StdioUserdataPhase.OwnerDisposed) return;
        if (_disposed || Tables.NewTagMutationUnavailable || op.Stack.NewDisposed || _pendingStringResize is not null) { Stop(0xf85b60, "Owner"); return; }
        if (!op.Lease.NewTryObserveMappedAddress(out _)) { Stop(NextAddress(r.Phase), "Lease revoked"); return; }
        var u = r.Object;
        try
        {
            switch (r.Phase)
            {
                case New_StdioUserdataPhase.Admitted:
                    if (!op.Stack.NewUserdataStackPosition(out var destination)) { Stop(0xf85bb4, "Stack"); break; }
                    r.CapturedDestination = destination; Done(New_StdioUserdataPhase.DestinationCaptured); break;
                case New_StdioUserdataPhase.DestinationCaptured:
                    if (NewLookupStdio(op.Lease, op.Tag) is not null) { Stop(0xf8f047, "Unexpected existing object"); break; }
                    Done(New_StdioUserdataPhase.LookupMiss); break;
                case New_StdioUserdataPhase.LookupMiss:
                    if (op.BodyBudget < 96) { Stop(0xf8eef7, "Body budget"); break; }
                    var held = new Recovered_UserdataAtF8eece?[1];
                    u = Recovered_UserdataAtF8eece.NewExternal(this, op.Lease); held[0] = u; _externalUserdata = held; r.Object = u; Done(New_StdioUserdataPhase.Allocated); break;
                case New_StdioUserdataPhase.Allocated: u!.Recovered_MarkZeroAtF8ef0c(); Done(New_StdioUserdataPhase.MarkWritten); break;
                case New_StdioUserdataPhase.MarkWritten: u!.Recovered_NextAtF8ef17(null); Done(New_StdioUserdataPhase.NextInitialized); break;
                case New_StdioUserdataPhase.NextInitialized: u!.Recovered_ExternalLengthAtF8ef27(); Done(New_StdioUserdataPhase.LengthWritten); break;
                case New_StdioUserdataPhase.LengthWritten: u!.Recovered_TagZeroAtF8ef2f(); Done(New_StdioUserdataPhase.TagZeroWritten); break;
                case New_StdioUserdataPhase.TagZeroWritten: u!.Recovered_ExternalPayloadAtF8ef4e(); Done(New_StdioUserdataPhase.PayloadWritten); break;
                case New_StdioUserdataPhase.PayloadWritten: Tables.Recovered_ExternalUserdataChargeAtF8ef69(); Done(New_StdioUserdataPhase.Charged); break;
                case New_StdioUserdataPhase.Charged:
                    if (_size70.Value != 1 || _bucket80 != r.OldBucket) { Stop(0xf8ef82, "Old bucket"); break; }
                    var head = _bucket80!.NewObserveUserdataHead(0); if (!head.IsKnown) { Stop(0xf8ece5, "Head"); break; }
                    u!.Recovered_NextAtF8ef17(head.Object); Done(New_StdioUserdataPhase.NextLinked); break;
                case New_StdioUserdataPhase.NextLinked: _bucket80!.Recovered_UserdataHeadAtF8ed0a(u!); Done(New_StdioUserdataPhase.HeadPublished); break;
                case New_StdioUserdataPhase.HeadPublished:
                    if (_count78.Value != 1) { Stop(0xf8ed11, "Count"); break; }
                    _count78 = new(2, 0xf8ed1d); Done(New_StdioUserdataPhase.CountWritten); break;
                case New_StdioUserdataPhase.CountWritten:
                    if (_size70.Value != 1 || _count78.Value != 2) { Stop(0xf8ed31, "Resize domain"); break; }
                    if (op.BucketPeakBudget < 51) { Stop(0xf8eb67, "Dual bucket budget"); break; }
                    _stdioPendingBucket = Recovered_SingleBucket.NewUserdataPair(); r.NewBucket = _stdioPendingBucket; Done(New_StdioUserdataPhase.NewBucketsAllocated); break;
                case New_StdioUserdataPhase.NewBucketsAllocated: r.NewBucket!.Recovered_ClearUserdataHeadAtF8eb86(0); Done(New_StdioUserdataPhase.FirstBucketCleared); break;
                case New_StdioUserdataPhase.FirstBucketCleared: r.NewBucket!.Recovered_ClearUserdataHeadAtF8eb86(1); Done(New_StdioUserdataPhase.BucketsCleared); break;
                case New_StdioUserdataPhase.BucketsCleared:
                    var old = r.OldBucket!.NewObserveUserdataHead(0); if (!old.IsKnown) { Stop(0xf8ebb2, "Old head"); break; }
                    op.Current = old.Object; Done(op.Current is null ? New_StdioUserdataPhase.MovesCompleted : New_StdioUserdataPhase.MoveSelected); break;
                case New_StdioUserdataPhase.MoveSelected:
                    if (op.Current is null || !NewOwnsLiveStdioValue(op.Current) || r.MovedObjects >= 2) { Stop(0xf8ebc7, "Move owner"); break; }
                    var next = op.Current.NextAt18; if (!next.IsKnown) { Stop(0xf8ebc7, "Move next"); break; }
                    op.SavedNext = next.Object; Done(New_StdioUserdataPhase.MoveNextSaved); break;
                case New_StdioUserdataPhase.MoveNextSaved:
                    if (!op.Current!.NewTryObserveMappedPayloadAddress(out ulong pointer)) { Stop(0xf8ebea, "Move identity"); break; }
                    op.MoveIndex = (int)Recovered_PointerHash(pointer, 2); Done(New_StdioUserdataPhase.MoveHashRead); break;
                case New_StdioUserdataPhase.MoveHashRead:
                    var target = r.NewBucket!.NewObserveUserdataHead(op.MoveIndex); if (!target.IsKnown) { Stop(0xf8ec16, "New head"); break; }
                    op.Current!.Recovered_NextAtF8ef17(target.Object); Done(New_StdioUserdataPhase.MoveNextWritten); break;
                case New_StdioUserdataPhase.MoveNextWritten: r.NewBucket!.Recovered_MoveUserdataHeadAtF8ec2e(op.MoveIndex, op.Current!); Done(New_StdioUserdataPhase.MoveHeadWritten); break;
                case New_StdioUserdataPhase.MoveHeadWritten:
                    r.MovedObjects++; op.Current = op.SavedNext; Done(op.Current is null ? New_StdioUserdataPhase.MovesCompleted : New_StdioUserdataPhase.MoveSelected); break;
                case New_StdioUserdataPhase.MovesCompleted: r.OldBucket!.NewRelease(); Done(New_StdioUserdataPhase.OldBucketReleased); break;
                case New_StdioUserdataPhase.OldBucketReleased: Tables.Recovered_UserdataResizeChargeAtF8ec96(); Done(New_StdioUserdataPhase.ResizeCharged); break;
                case New_StdioUserdataPhase.ResizeCharged: _size70 = new(2, 0xf8eca4); Done(New_StdioUserdataPhase.SizeWritten); break;
                case New_StdioUserdataPhase.SizeWritten: _bucket80 = r.NewBucket; _store80 = 0xf8ecae; _stdioPendingBucket = null; Done(New_StdioUserdataPhase.NewBucketPublished); break;
                case New_StdioUserdataPhase.NewBucketPublished: u!.Recovered_ExternalTagAtF8f05d(op.Tag); Done(New_StdioUserdataPhase.TagWritten); break;
                case New_StdioUserdataPhase.TagWritten:
                    var captured = r.CapturedDestination!.Value; if (captured.Storage.NewStorageReleased) { Stop(0xf85bcd, "Captured stack"); break; }
                    captured.Storage.Recovered_UserdataStackPayloadAtF86a15(captured.CellIndex, u!); Done(New_StdioUserdataPhase.StackPayloadWritten); break;
                case New_StdioUserdataPhase.StackPayloadWritten:
                    if (!op.Stack.NewUserdataStackPosition(out var top)) { Stop(0xf85bd8, "Current stack"); break; }
                    top.Storage.Recovered_UserdataStackTypeAtF86a20(top.CellIndex); Done(New_StdioUserdataPhase.StackTypeWritten); break;
                case New_StdioUserdataPhase.StackTypeWritten:
                    if (!op.Stack.NewUserdataLimitAndTop(0xf85bed, 0xf85c07, 0xf85c12, out bool limit, out uint? stop)) { r.LimitWritten = limit; Stop(stop!.Value, "Stack limit/top"); break; }
                    Done(New_StdioUserdataPhase.NormalReturn); break;
            }
        }
        catch (OutOfMemoryException) { Stop(NextAddress(r.Phase), "Managed allocation"); }
        catch (InvalidOperationException) { Stop(NextAddress(r.Phase), "Source state"); }
        void Done(New_StdioUserdataPhase phase) { r.Phase = phase; r.LastCompletedPhase = phase; }
        void Stop(uint at, string why) { op.Stack.NewStopUserdataPush(); r.Phase = New_StdioUserdataPhase.Stopped; r.StoppedBeforeAddress = at; r.Failure = why; }
    
        }
    }
    private static uint NextAddress(New_StdioUserdataPhase phase) => phase switch
    {
        New_StdioUserdataPhase.Admitted => 0xf85bb4, New_StdioUserdataPhase.DestinationCaptured => 0xf8efc9,
        New_StdioUserdataPhase.LookupMiss => 0xf8eef7, New_StdioUserdataPhase.Allocated => 0xf8ef0c,
        New_StdioUserdataPhase.MarkWritten => 0xf8ef17, New_StdioUserdataPhase.NextInitialized => 0xf8ef27,
        New_StdioUserdataPhase.LengthWritten => 0xf8ef2f, New_StdioUserdataPhase.TagZeroWritten => 0xf8ef4e,
        New_StdioUserdataPhase.PayloadWritten => 0xf8ef69, New_StdioUserdataPhase.Charged => 0xf8ece5,
        New_StdioUserdataPhase.NextLinked => 0xf8ed0a, New_StdioUserdataPhase.HeadPublished => 0xf8ed11,
        New_StdioUserdataPhase.CountWritten => 0xf8eb67, New_StdioUserdataPhase.NewBucketsAllocated or New_StdioUserdataPhase.FirstBucketCleared => 0xf8eb86,
        New_StdioUserdataPhase.BucketsCleared => 0xf8ebb2, New_StdioUserdataPhase.MoveSelected => 0xf8ebc7,
        New_StdioUserdataPhase.MoveNextSaved => 0xf8ebea, New_StdioUserdataPhase.MoveHashRead => 0xf8ec19,
        New_StdioUserdataPhase.MoveNextWritten => 0xf8ec2e, New_StdioUserdataPhase.MoveHeadWritten => 0xf8ec35,
        New_StdioUserdataPhase.MovesCompleted => 0xf8ec6a, New_StdioUserdataPhase.OldBucketReleased => 0xf8ec96,
        New_StdioUserdataPhase.ResizeCharged => 0xf8eca4, New_StdioUserdataPhase.SizeWritten => 0xf8ecae,
        New_StdioUserdataPhase.NewBucketPublished => 0xf8f05d, New_StdioUserdataPhase.TagWritten => 0xf85bcd,
        New_StdioUserdataPhase.StackPayloadWritten => 0xf85bd8, _ => 0xf85bed
    };
    private void NewReleaseExternalUserdata()
    {
        NewReleaseOutputPreparation();
        if (_externalUserdata is { } held) foreach (var value in held) value?.NewReleaseBacking();
        _externalUserdata = null;
        _stdioPendingBucket?.NewRelease(); _stdioPendingBucket = null;
        if (_stdioOperation is { } op) { op.Lease.Dispose(); if (op.Result.Phase != New_StdioUserdataPhase.NormalReturn) op.Result.Phase = New_StdioUserdataPhase.OwnerDisposed; }
        _stdioOperation = null;
    }
}
public sealed partial class Recovered_BucketStorageOwner
{
    internal void NewRunStdioUserdata()
    { if (_stdioOperation is not { } op) return; while (op.Result.Phase < New_StdioUserdataPhase.NormalReturn) NewAdvanceStdioUserdata(op); }
}
