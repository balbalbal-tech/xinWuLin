using System.Buffers.Binary;
namespace Jianxia2.Server.GS.LuaFreshTable;

public enum New_UserdataByteKind : byte { Unknown, SourceScalar, SourceNullPointer, ManagedReference }
public readonly record struct New_UserdataByteObservation(byte? Value, New_UserdataByteKind Kind);
public readonly record struct New_UserdataReferenceObservation(bool IsKnown, Recovered_UserdataAtF8eece? Object);
public sealed partial class New_UserdataPayloadView
{
    internal New_UserdataPayloadView(Recovered_UserdataAtF8eece owner) { Object = owner; }
    public Recovered_UserdataAtF8eece Object { get; }
    public int Offset => 40;
    public int Length => 16;
    public bool NewStorageReleased => Object.NewStorageReleased;
    public New_UserdataByteObservation ObserveByte(int offset)
    { if (offset is < 0 or >= 16) throw new ArgumentOutOfRangeException(nameof(offset)); return Object.ObserveByte(40 + offset); }
    internal void Recovered_TagAtF991e5(int value) => Object.NewWritePayloadTag(this, 8, value);
    internal void Recovered_TagAtF991f8(int value) => Object.NewWritePayloadTag(this, 12, value);
}
public sealed partial class Recovered_UserdataAtF8eece
{
    private byte[]? _bytes, _known;
    private readonly New_UserdataPayloadView? _payload;
    private Recovered_UserdataAtF8eece? _next;
    internal Recovered_UserdataAtF8eece(Recovered_BucketStorageOwner owner) { Owner = owner; _bytes = new byte[56]; _known = new byte[56]; _payload = new(this); }
    internal Recovered_BucketStorageOwner Owner { get; }
    public bool NewStorageReleased => _bytes is null;
    public long NewOwnedBackingBytes => (_bytes?.LongLength ?? 0) + (_known?.LongLength ?? 0) + NewExternalLeaseBackingBytes;
    public New_UserdataPayloadView? PayloadAt08 { get { Live(); return WordKnown(8, New_UserdataByteKind.ManagedReference) ? _payload : null; } }
    public New_UserdataReferenceObservation NextAt18 { get { Live(); return WordKnown(24, _next is null ? New_UserdataByteKind.SourceNullPointer : New_UserdataByteKind.ManagedReference) ? new(true, _next) : new(false, null); } }
    public New_UserdataByteObservation ObserveByte(int offset)
    {
        Live(); if (offset < 0 || offset >= _bytes!.Length) throw new ArgumentOutOfRangeException(nameof(offset)); var kind = (New_UserdataByteKind)_known![offset];
        return new(kind is New_UserdataByteKind.SourceScalar or New_UserdataByteKind.SourceNullPointer ? _bytes![offset] : null, kind);
    }
    private void Live() { if (_bytes is null) throw new ObjectDisposedException(nameof(Recovered_UserdataAtF8eece)); }
    private bool WordKnown(int at, New_UserdataByteKind kind)
    { for (int i = 0; i < 8; i++) if (_known![at + i] != (byte)kind) return false; return true; }
    private void Write32(int at, int value) { Live(); BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(at), value); _known!.AsSpan(at, 4).Fill((byte)New_UserdataByteKind.SourceScalar); }
    internal void Recovered_MarkZeroAtF8ef0c() => Write32(32, 0);
    internal void Recovered_NextAtF8ef17(Recovered_UserdataAtF8eece? next)
    { Live(); _next = next; if (next is null) _bytes!.AsSpan(24, 8).Clear(); _known!.AsSpan(24, 8).Fill((byte)(next is null ? New_UserdataByteKind.SourceNullPointer : New_UserdataByteKind.ManagedReference)); }
    internal void Recovered_LengthAtF8ef27() { Live(); BinaryPrimitives.WriteUInt64LittleEndian(_bytes!.AsSpan(16), 16); _known!.AsSpan(16, 8).Fill((byte)New_UserdataByteKind.SourceScalar); }
    internal void Recovered_TagZeroAtF8ef2f() => Write32(0, 0);
    internal void Recovered_PayloadViewAtF8ef4e() { Live(); _known!.AsSpan(8, 8).Fill((byte)New_UserdataByteKind.ManagedReference); }
    internal void NewWritePayloadTag(New_UserdataPayloadView view, int at, int value)
    { Live(); if (!ReferenceEquals(view, _payload) || PayloadAt08 is null || at is not (8 or 12)) throw new InvalidOperationException("Foreign/unreturned payload view."); Write32(40 + at, value); }
    internal void NewReleaseBacking() { NewReleaseStdioIdentity(); _bytes = null; _known = null; _next = null; }
}
public sealed partial class Recovered_SingleBucket
{
    private Recovered_UserdataAtF8eece?[]? _userdataHeads;
    private byte[]? _userdataHeadKnown;
    public long NewUserdataHeadBackingBytes => (_userdataHeads?.LongLength ?? 0) * IntPtr.Size + (_userdataHeadKnown?.LongLength ?? 0);
    public New_UserdataReferenceObservation NewObserveFirstUserdata()
    {
        RequireLive();
        if (_userdataHeads is null) return ObserveWord() == 0 ? new(true, null) : new(false, null);
        return new(_userdataHeadKnown![0] != 0, _userdataHeads[0]);
    }
    internal void NewAllocateUserdataHeads()
    {
        RequireLive(); if (_userdataHeads is not null) return;
        if (_bytes!.Length != 8 || ObserveWord() != 0) throw new InvalidOperationException("Actual initial userdata bucket required.");
        var heads = new Recovered_UserdataAtF8eece?[1]; var known = new byte[1]; known[0] = 1;
        _userdataHeads = heads; _userdataHeadKnown = known;
    }
    internal void Recovered_UserdataHeadAtF8ed0a(Recovered_UserdataAtF8eece value)
    { RequireLive(); _userdataHeads![0] = value; _userdataHeadKnown![0] = 1; _known = false; LastSourceWriteAddress = 0xf8ed0a; }
    private void NewReleaseUserdataHeads() { _userdataHeads = null; _userdataHeadKnown = null; }
}
public sealed partial class Recovered_TableOwner
{ internal void Recovered_UserdataChargeAtF8ef69() => _b0 = unchecked(_b0 + 53UL); }
public enum New_UserdataPhase
{
    NotEntered, Admitted, Allocated, MarkWritten, NextInitialized, LengthWritten, TagWritten, PayloadViewWritten,
    Charged, NextLinked, HeadPublished, CountWritten, StackPayloadWritten, StackTypeWritten,
    NormalProducerReturn, AdmissionRejected, BodyBudgetRejected, BucketMetadataBudgetRejected,
    StackMetadataBudgetRejected, ManagedAllocationStopped, SourceStateStopped,
    PendingOriginalErrorAtF89a38, PendingOriginalErrorAtF89a75, NewOwnerDisposed
}
public sealed class New_UserdataProducerResult
{
    public New_UserdataPhase Phase { get; internal set; }
    public Recovered_UserdataAtF8eece? Object { get; internal set; }
    public New_UserdataPayloadView? ReturnedPayload { get; internal set; }
    public bool CounterWritten { get; internal set; }
    public bool HeadPublished { get; internal set; }
    public bool CountWritten { get; internal set; }
    public bool StackPayloadWritten { get; internal set; }
    public bool StackTypeWritten { get; internal set; }
    public bool LimitWritten { get; internal set; }
    public bool TopAdvanced { get; internal set; }
    public uint? StoppedBeforeAddress { get; internal set; }
    public bool NativeExecutionOccurred => false;
    public bool OriginalGcReleaseExecuted => false;
}
internal sealed class New_UserdataOperation
{
    internal New_UserdataOperation(Recovered_BucketStorageOwner owner, Recovered_StackStorageOwner stack, Recovered_SingleBucket bucket)
    { Owner = owner; Stack = stack; Bucket = bucket; Result = new() { Phase = New_UserdataPhase.Admitted }; }
    internal readonly Recovered_BucketStorageOwner Owner;
    internal readonly Recovered_StackStorageOwner Stack;
    internal readonly Recovered_SingleBucket Bucket;
    internal readonly New_UserdataProducerResult Result;
}
public sealed partial class Recovered_StackCells
{
    private Recovered_UserdataAtF8eece?[]? _userdataReferences;
    public long NewUserdataReferenceBackingBytes => (_userdataReferences?.LongLength ?? 0) * IntPtr.Size;
    public New_UserdataReferenceObservation NewObserveUserdataReference(int cell)
    { Check(cell); return _cellWriteKinds is not null && (_cellWriteKinds[cell] & 16) != 0 ? new(true, _userdataReferences![cell]) : new(false, null); }
    internal void NewAllocateStackUserdataReferences() { Check(0); _userdataReferences ??= new Recovered_UserdataAtF8eece?[Capacity]; }
    private void NewDropUserdataReferenceForOtherWrite(int cell)
    { if (_userdataReferences is not null) _userdataReferences[cell] = null; if (_cellWriteKinds is not null) _cellWriteKinds[cell] &= unchecked((byte)~16); }
    private void NewReleaseStackUserdataReferences() => _userdataReferences = null;
    internal void Recovered_UserdataStackPayloadAtF86a15(int cell, Recovered_UserdataAtF8eece value)
    {
        _tableReferences![cell] = null; NewDropClosureReferenceForTableWrite(cell); NewDropStringReferenceForOtherWrite(cell);
        _userdataReferences![cell] = value; _cellWriteKinds![cell] = (byte)((_cellWriteKinds[cell] & ~13) | 16);
    }
    internal void Recovered_UserdataStackTypeAtF86a20(int cell)
    { BinaryPrimitives.WriteInt32LittleEndian(_bytes!.AsSpan(cell * 16), 0); _cellWriteKinds![cell] |= 2; }
}
public sealed partial class Recovered_StackStorageOwner
{
    public long NewStackUserdataReferenceBackingBytes => _cells?.NewUserdataReferenceBackingBytes ?? 0;
    internal bool NewUserdataStackPosition(out New_StackPosition position) => NewClosureStackAdmission(out position);
    internal void NewStopUserdataPush() => _newStackPushStopped = true;
    internal void Recovered_UserdataLimitAndTopAtF86a35(New_UserdataProducerResult result)
    {
        if (!TryOwnStackPosition(_position00, out var top) || !TryOwnStackPosition(_limit10, out var limit)) { Fail(New_UserdataPhase.SourceStateStopped, 0xf86a35); return; }
        if (top == limit)
        {
            if (_size18.Value is not int size) { Fail(New_UserdataPhase.SourceStateStopped, 0xf86a46); return; }
            if (limit.CellIndex > (long)unchecked(size - 1)) { Fail(New_UserdataPhase.PendingOriginalErrorAtF89a75, 0xf88d45); return; }
            int expanded = checked(limit.CellIndex + 40);
            if (expanded >= _cells!.Capacity) { Fail(New_UserdataPhase.SourceStateStopped, 0xf88d5f); return; }
            _limit10 = new(true, _cells.GetPosition(expanded), 0xf88d5f); result.LimitWritten = true;
            Fail(New_UserdataPhase.PendingOriginalErrorAtF89a38, 0xf88d71); return;
        }
        if (!TryOwnStackPosition(_position00, out var final) || final.CellIndex + 1 >= _cells!.Capacity) { Fail(New_UserdataPhase.SourceStateStopped, 0xf86a4f); return; }
        _position00 = new(true, _cells.GetPosition(final.CellIndex + 1), 0xf86a5a); result.TopAdvanced = true;
        var payload = result.Object!.PayloadAt08;
        if (payload is null) { Fail(New_UserdataPhase.SourceStateStopped, 0xf86a61); return; }
        result.ReturnedPayload = payload; result.Phase = New_UserdataPhase.NormalProducerReturn;
        void Fail(New_UserdataPhase phase, uint at) { _newStackPushStopped = true; result.Phase = phase; result.StoppedBeforeAddress = at; }
    }
}
public sealed partial class Recovered_BucketStorageOwner
{
    private Recovered_UserdataAtF8eece? _ownedUserdata;
    private New_UserdataOperation? _userdataOperation;
    public long NewUserdataBackingBytes => (_ownedUserdata?.NewOwnedBackingBytes ?? 0) + (_bucket80?.NewUserdataHeadBackingBytes ?? 0) + NewExternalUserdataBackingBytes;
    public Recovered_UserdataAtF8eece? NewOwnedUserdata => _ownedUserdata;
    public New_UserdataProducerResult Recovered_FirstUserdataAtF869de(Recovered_StackStorageOwner stack,
        long maximumBodyBackingBytes = 112, long maximumBucketReferenceBytes = 9, long maximumStackReferenceBytes = 16 * 1024 * 1024)
    {
        var result = NewBeginUserdata(stack, maximumBodyBackingBytes, maximumBucketReferenceBytes, maximumStackReferenceBytes);
        if (result.Phase != New_UserdataPhase.Admitted) return result;
        while (result.Phase is >= New_UserdataPhase.Admitted and <= New_UserdataPhase.StackTypeWritten) NewAdvanceUserdata(_userdataOperation!);
        return result;
    }
    // Internal steps support exact prefix inspection; no public partial-advance or callback API exists.
    internal New_UserdataProducerResult NewBeginUserdata(Recovered_StackStorageOwner stack, long bodyBudget, long bucketBudget, long stackBudget)
    {
        RequireLive(); ArgumentNullException.ThrowIfNull(stack);
        foreach (long budget in new[] { bodyBudget, bucketBudget, stackBudget }) if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(bodyBudget));
        if (Tables.NewTagMutationUnavailable || _pendingStringResize is not null || _userdataOperation is not null || stack.NewDisposed || !ReferenceEquals(stack.Tables, Tables) ||
            !stack.NewUserdataStackPosition(out var top) || !top.Storage.NewHasTableReferenceBacking || _size70.Value != 1 || _count78.Value != 0 ||
            _bucket80 is null || _bucket80.NewObserveFirstUserdata() != new New_UserdataReferenceObservation(true, null)) return new() { Phase = New_UserdataPhase.AdmissionRejected };
        if (112 > bodyBudget) return new() { Phase = New_UserdataPhase.BodyBudgetRejected, StoppedBeforeAddress = 0xf8eef7 };
        if (9 > bucketBudget) return new() { Phase = New_UserdataPhase.BucketMetadataBudgetRejected, StoppedBeforeAddress = 0xf8eef7 };
        if (checked((long)top.Storage.Capacity * IntPtr.Size) > stackBudget) return new() { Phase = New_UserdataPhase.StackMetadataBudgetRejected, StoppedBeforeAddress = 0xf8eef7 };
        try { top.Storage.NewAllocateStackUserdataReferences(); _bucket80.NewAllocateUserdataHeads(); _userdataOperation = new(this, stack, _bucket80); }
        catch (OutOfMemoryException) { return new() { Phase = New_UserdataPhase.ManagedAllocationStopped, StoppedBeforeAddress = 0xf8eef7 }; }
        return _userdataOperation.Result;
    }
    internal New_UserdataPhase NewAdvanceUserdata(New_UserdataOperation operation)
    {
        if (!ReferenceEquals(operation, _userdataOperation) || !ReferenceEquals(operation.Owner, this)) throw new InvalidOperationException("Foreign userdata operation.");
        var r = operation.Result;
        if (r.Phase is < New_UserdataPhase.Admitted or > New_UserdataPhase.StackTypeWritten) throw new InvalidOperationException("Terminal userdata operation.");
        if (_disposed || Tables.NewTagMutationUnavailable || _pendingStringResize is not null || operation.Stack.NewDisposed || !ReferenceEquals(_bucket80, operation.Bucket) || operation.Bucket.NewStorageReleased)
            return Stop(0xf8eece);
        var u = _ownedUserdata;
        try
        {
            switch (r.Phase)
            {
                case New_UserdataPhase.Admitted:
                    _ownedUserdata = new(this); r.Object = _ownedUserdata; return r.Phase = New_UserdataPhase.Allocated;
                case New_UserdataPhase.Allocated: u!.Recovered_MarkZeroAtF8ef0c(); return r.Phase = New_UserdataPhase.MarkWritten;
                case New_UserdataPhase.MarkWritten: u!.Recovered_NextAtF8ef17(null); return r.Phase = New_UserdataPhase.NextInitialized;
                case New_UserdataPhase.NextInitialized: u!.Recovered_LengthAtF8ef27(); return r.Phase = New_UserdataPhase.LengthWritten;
                case New_UserdataPhase.LengthWritten: u!.Recovered_TagZeroAtF8ef2f(); return r.Phase = New_UserdataPhase.TagWritten;
                case New_UserdataPhase.TagWritten: u!.Recovered_PayloadViewAtF8ef4e(); return r.Phase = New_UserdataPhase.PayloadViewWritten;
                case New_UserdataPhase.PayloadViewWritten: Tables.Recovered_UserdataChargeAtF8ef69(); r.CounterWritten = true; return r.Phase = New_UserdataPhase.Charged;
                case New_UserdataPhase.Charged:
                    if (_size70.Value != 1) return Stop(0xf8ef82);
                    var head = operation.Bucket.NewObserveFirstUserdata();
                    if (!head.IsKnown || head.Object is not null) return Stop(0xf8ece5);
                    u!.Recovered_NextAtF8ef17(head.Object); return r.Phase = New_UserdataPhase.NextLinked; // f8ecec
                case New_UserdataPhase.NextLinked: operation.Bucket.Recovered_UserdataHeadAtF8ed0a(u!); r.HeadPublished = true; return r.Phase = New_UserdataPhase.HeadPublished;
                case New_UserdataPhase.HeadPublished:
                    if (_count78.Value != 0) return Stop(0xf8ed11);
                    _count78 = new(1, 0xf8ed1d); r.CountWritten = true; return r.Phase = New_UserdataPhase.CountWritten;
                case New_UserdataPhase.CountWritten:
                    // Actual count1 <= signed-extended size1: f8ed34 JBE returns with no resize.
                    if (_size70.Value != 1 || _count78.Value != 1) return Stop(0xf8ed31);
                    if (!operation.Stack.NewUserdataStackPosition(out var payload)) return Stop(0xf86a0e);
                    payload.Storage.Recovered_UserdataStackPayloadAtF86a15(payload.CellIndex, u!); r.StackPayloadWritten = true; return r.Phase = New_UserdataPhase.StackPayloadWritten;
                case New_UserdataPhase.StackPayloadWritten:
                    if (!operation.Stack.NewUserdataStackPosition(out var type)) return Stop(0xf86a1d);
                    type.Storage.Recovered_UserdataStackTypeAtF86a20(type.CellIndex); r.StackTypeWritten = true; return r.Phase = New_UserdataPhase.StackTypeWritten;
                case New_UserdataPhase.StackTypeWritten: operation.Stack.Recovered_UserdataLimitAndTopAtF86a35(r); return r.Phase;
                default: throw new InvalidOperationException("Unknown userdata step.");
            }
        }
        catch (OutOfMemoryException) { return Stop(0xf8eef7, New_UserdataPhase.ManagedAllocationStopped); }
        catch (InvalidOperationException) { return Stop(r.StoppedBeforeAddress ?? 0xf8eece); }
        New_UserdataPhase Stop(uint at, New_UserdataPhase phase = New_UserdataPhase.SourceStateStopped)
        { operation.Stack.NewStopUserdataPush(); r.StoppedBeforeAddress = at; return r.Phase = phase; }
    }
    private void NewReleaseOwnedUserdata()
    {
        NewReleaseExternalUserdata();
        _ownedUserdata?.NewReleaseBacking(); _ownedUserdata = null;
        if (_userdataOperation is { } operation && operation.Result.Phase is >= New_UserdataPhase.Admitted and <= New_UserdataPhase.StackTypeWritten)
            operation.Result.Phase = New_UserdataPhase.NewOwnerDisposed;
        _userdataOperation = null;
        // NEW physical resource cleanup only. No source GC unlink/count/b0 changes or callback success is asserted.
    }
}
