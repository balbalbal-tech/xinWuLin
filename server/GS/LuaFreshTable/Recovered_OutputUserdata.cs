namespace Jianxia2.Server.GS.LuaFreshTable;
public sealed partial class Recovered_UserdataAtF8eece
{
    internal object? NewExternalGroupGate => _externalLease?[0]?.NewResourceGate;
    internal New_TemporaryResourceRole? NewExternalRole => _externalLease?[0]?.NewRole;
    internal New_InputResourceLease? NewBorrowExternalIdentity(Recovered_TableOwner receiver)
        => !NewStorageReleased && ReferenceEquals(Owner.Tables, receiver) ? _externalLease?[0]?.NewBorrowFor(receiver) : null;
}
public sealed partial class Recovered_SingleBucket
{
    internal static Recovered_SingleBucket NewUserdataQuad() => new(4, true);
    internal void Recovered_OutputHeadAtF8ed0a(int index, Recovered_UserdataAtF8eece value)
    { RequireLive(); _userdataHeads![index] = value; _userdataHeadKnown![index] = 1; _known = false; LastSourceWriteAddress = 0xf8ed0a; }
}
public sealed partial class Recovered_TableOwner
{ internal void Recovered_OutputBucketChargeAtF8ec96() => _b0 = unchecked(_b0 + 16UL); }
public enum New_OutputUserdataPhase
{
    Admitted, DestinationCaptured, LookupMiss, OwnersAllocated, OwnersCopied, Allocated, OwnerArrayPublished,
    MarkWritten, NextInitialized, LengthWritten, TagZeroWritten, PayloadWritten, Charged, NextLinked, HeadPublished, CountWritten,
    NewBucketsAllocated, BucketsClearing, BucketsCleared, OldBucketRead, MoveSelected, MoveNextSaved, MoveHashRead,
    MoveNextWritten, MoveHeadWritten, MovesCompleted, OldBucketReleased, ResizeCharged, SizeWritten, NewBucketPublished,
    TagWritten, ExistingObjectReturned, StackPayloadWritten, StackTypeWritten, NormalReturn, Stopped, OwnerDisposed
}
public sealed class New_OutputUserdataResult
{
    public int BindingIndex { get; internal set; }
    public New_OutputUserdataPhase Phase { get; internal set; }
    public New_OutputUserdataPhase LastCompletedPhase { get; internal set; }
    public Recovered_UserdataAtF8eece? Object { get; internal set; }
    public New_StackPosition? CapturedDestination { get; internal set; }
    public Recovered_SingleBucket? OldBucket { get; internal set; }
    public Recovered_SingleBucket? NewBucket { get; internal set; }
    public bool ExistingObjectReturned { get; internal set; }
    public bool LimitWritten { get; internal set; }
    public int ClearedBuckets { get; internal set; }
    public int OldBucketIndex { get; internal set; }
    public int MovedObjects { get; internal set; }
    public uint? StoppedBeforeAddress { get; internal set; }
    public string? Failure { get; internal set; }
    public bool OriginalNativeExecution => false;
}
internal sealed class New_OutputUserdataOperation
{
    internal required New_OutputUserdataResult Result;
    internal required Recovered_StackStorageOwner Stack;
    internal required New_InputResourceLease Lease;
    internal required Recovered_UserdataAtF8eece? ExpectedHit;
    internal required long BodyBudget, OwnerPeakBudget, BucketPeakBudget;
    internal Recovered_UserdataAtF8eece? Current, SavedNext;
    internal int InsertIndex, MoveIndex;
}
public sealed partial class Recovered_BucketStorageOwner
{
    private New_OutputUserdataOperation? _outputOperation;
    private Recovered_UserdataAtF8eece?[]? _outputPendingOwners;
    private Recovered_SingleBucket? _outputPendingBucket;
    public Recovered_UserdataAtF8eece? NewOwnedOutputUserdata => _externalUserdata is { Length: 2 } owners ? owners[1] : null;
    public int NewHeldExternalCount
    { get { int count = 0; if (_externalUserdata is { } held) foreach (var value in held) if (value is not null) count++; return count; } }
    private bool NewIsOwnedExternal(Recovered_UserdataAtF8eece value)
    { if (_externalUserdata is { } held) foreach (var item in held) if (ReferenceEquals(item, value)) return true; return false; }
    private long NewSumExternalBacking()
    { long sum = 0; if (_externalUserdata is { } held) foreach (var value in held) sum += value?.NewOwnedBackingBytes ?? 0; return sum; }
    private long NewOutputPreparationBackingBytes => (_outputPendingOwners?.LongLength ?? 0) * IntPtr.Size +
        (_outputPendingOwners?[1] is { } pending && !NewIsOwnedExternal(pending) ? pending.NewOwnedBackingBytes : 0) +
        (_outputPendingBucket is { } bucket && bucket != _bucket80 ? bucket.NewOwnedBackingBytes + bucket.NewUserdataHeadBackingBytes : 0);
    // Called under the incoming lease's actual gate. Reject foreign groups before accessing their address/gate.
    private bool NewLiveStdioGroup(New_InputResourceLease incoming)
    {
        var gate = incoming.NewResourceGate;
        if (gate is null || !incoming.NewTryObserveMappedAddress(out _)) return false;
        if (_externalUserdata is { } held)
            foreach (var value in held)
                if (value is not null && (value.NewExternalGroupGate != gate || !value.NewHoldsLiveExternal)) return false;
        return true;
    }
    internal New_OutputUserdataResult NewBeginOutputUserdata(int bindingIndex, Recovered_StackStorageOwner stack,
        New_InputResourceLease lease, long maximumBodyBytes = 88, long maximumOwnerArrayPeakBytes = 24, long maximumBucketPeakBytes = 102)
    {
        foreach (long budget in new[] { maximumBodyBytes, maximumOwnerArrayPeakBytes, maximumBucketPeakBytes })
            if (budget is < 0 or > 64 * 1024 * 1024) throw new ArgumentOutOfRangeException(nameof(maximumBodyBytes));
        var gate = lease.NewResourceGate;
        if (gate is null) return Reject("Released lease", 0xf85b60);
        lock (gate)
        {
            bool output = bindingIndex == 0;
            var expected = bindingIndex == 1 ? NewOwnedExternalUserdata : bindingIndex == 2 ? NewOwnedOutputUserdata : null;
            if (bindingIndex is < 0 or > 2 || _disposed || Tables.NewTagMutationUnavailable || _pendingStringResize is not null ||
                stack.NewDisposed || !ReferenceEquals(stack.Tables, Tables) || !stack.NewUserdataStackPosition(out var top) || top.CellIndex != 1 ||
                !ReferenceEquals(top.Storage.NewObserveUserdataReference(0).Object, _ownedUserdata) ||
                _stdioOperation?.Result.Phase != New_StdioUserdataPhase.NormalReturn || !NewLiveStdioGroup(lease) ||
                _externalUserdata?[0]?.NewExternalRole != New_TemporaryResourceRole.Input ||
                lease.NewRole != (bindingIndex == 1 ? New_TemporaryResourceRole.Input : New_TemporaryResourceRole.Output) ||
                (output ? _outputOperation is not null || NewHeldExternalCount != 1 || _size70.Value != 2 || _count78.Value != 2 :
                    _outputOperation is null || _outputOperation.Result.Phase != New_OutputUserdataPhase.NormalReturn || _outputOperation.Result.BindingIndex != bindingIndex - 1 ||
                    NewHeldExternalCount != 2 || _size70.Value != 4 || _count78.Value != 3 || expected is null)) return Reject("Admission", 0xf85b60);
            var borrow = lease.NewBorrowFor(Tables);
            if (borrow is null) return Reject("Foreign lease", 0xf85b60);
            try
            {
                borrow.NewBeforeProducerAllocation(New_StdioAllocationPoint.ProducerResult);
                var r = new New_OutputUserdataResult { BindingIndex = bindingIndex, OldBucket = _bucket80 };
                borrow.NewBeforeProducerAllocation(New_StdioAllocationPoint.ProducerOperation);
                var operation = new New_OutputUserdataOperation { Result = r, Stack = stack, Lease = borrow, ExpectedHit = expected,
                    BodyBudget = maximumBodyBytes, OwnerPeakBudget = maximumOwnerArrayPeakBytes, BucketPeakBudget = maximumBucketPeakBytes };
                _outputOperation = operation; return r;
            }
            catch { borrow.Dispose(); throw; }
        }
        New_OutputUserdataResult Reject(string why, uint at) => new() { BindingIndex = bindingIndex, Phase = New_OutputUserdataPhase.Stopped, Failure = why, StoppedBeforeAddress = at };
    }
    internal void NewRunOutputUserdata()
    { if (_outputOperation is not { } op) return; while (op.Result.Phase < New_OutputUserdataPhase.NormalReturn) NewAdvanceOutputUserdata(op); }
    internal void NewAdvanceOutputUserdata(New_OutputUserdataOperation op)
    {
        if (!ReferenceEquals(op, _outputOperation)) throw new InvalidOperationException("Foreign output operation.");
        var r = op.Result;
        if (r.Phase >= New_OutputUserdataPhase.NormalReturn) return;
        var gate = op.Lease.NewResourceGate;
        if (gate is null) { Stop(NextOutputAddress(r), "Released lease"); return; }
        lock (gate)
        {
            if (_disposed || Tables.NewTagMutationUnavailable || op.Stack.NewDisposed || _pendingStringResize is not null || !NewLiveStdioGroup(op.Lease))
            { Stop(NextOutputAddress(r), "Owner/group unavailable"); return; }
            var value = r.Object;
            try
            {
                switch (r.Phase)
                {
                    case New_OutputUserdataPhase.Admitted:
                        if (!op.Stack.NewUserdataStackPosition(out var captured)) { Stop(0xf85bb4, "Stack"); break; }
                        r.CapturedDestination = captured; Done(New_OutputUserdataPhase.DestinationCaptured); break;
                    case New_OutputUserdataPhase.DestinationCaptured:
                        var hit = NewLookupStdio(op.Lease, 6);
                        if (r.BindingIndex == 0)
                        { if (hit is not null) { Stop(0xf8f01e, "Output requires distinct identity"); break; } Done(New_OutputUserdataPhase.LookupMiss); }
                        else
                        { if (hit is null || !ReferenceEquals(hit, op.ExpectedHit)) { Stop(0xf8f047, "Alias identity/tag unavailable"); break; } r.Object = hit; r.ExistingObjectReturned = true; Done(New_OutputUserdataPhase.ExistingObjectReturned); }
                        break;
                    case New_OutputUserdataPhase.LookupMiss:
                        if (op.OwnerPeakBudget < 24) { Stop(0xf8eef7, "Owner array peak budget"); break; }
                        op.Lease.NewBeforeProducerAllocation(New_StdioAllocationPoint.OwnerReferences);
                        _outputPendingOwners = new Recovered_UserdataAtF8eece?[2]; Done(New_OutputUserdataPhase.OwnersAllocated); break;
                    case New_OutputUserdataPhase.OwnersAllocated:
                        if (_externalUserdata is not { Length: 1 } old || old[0] is null) { Stop(0xf8eef7, "Original input owner array"); break; }
                        _outputPendingOwners![0] = old[0]; Done(New_OutputUserdataPhase.OwnersCopied); break;
                    case New_OutputUserdataPhase.OwnersCopied:
                        if (op.BodyBudget < 88) { Stop(0xf8eef7, "Body budget"); break; }
                        op.Lease.NewBeforeProducerAllocation(New_StdioAllocationPoint.ExternalBody);
                        value = Recovered_UserdataAtF8eece.NewExternal(this, op.Lease); _outputPendingOwners![1] = value; r.Object = value; Done(New_OutputUserdataPhase.Allocated); break;
                    case New_OutputUserdataPhase.Allocated:
                        _externalUserdata = _outputPendingOwners; _outputPendingOwners = null; Done(New_OutputUserdataPhase.OwnerArrayPublished); break;
                    case New_OutputUserdataPhase.OwnerArrayPublished: value!.Recovered_MarkZeroAtF8ef0c(); Done(New_OutputUserdataPhase.MarkWritten); break;
                    case New_OutputUserdataPhase.MarkWritten: value!.Recovered_NextAtF8ef17(null); Done(New_OutputUserdataPhase.NextInitialized); break;
                    case New_OutputUserdataPhase.NextInitialized: value!.Recovered_ExternalLengthAtF8ef27(); Done(New_OutputUserdataPhase.LengthWritten); break;
                    case New_OutputUserdataPhase.LengthWritten: value!.Recovered_TagZeroAtF8ef2f(); Done(New_OutputUserdataPhase.TagZeroWritten); break;
                    case New_OutputUserdataPhase.TagZeroWritten: value!.Recovered_ExternalPayloadAtF8ef4e(); Done(New_OutputUserdataPhase.PayloadWritten); break;
                    case New_OutputUserdataPhase.PayloadWritten: Tables.Recovered_ExternalUserdataChargeAtF8ef69(); Done(New_OutputUserdataPhase.Charged); break;
                    case New_OutputUserdataPhase.Charged:
                        if (_size70.Value != 2 || _bucket80 != r.OldBucket || !op.Lease.NewTryObserveMappedAddress(out ulong incoming)) { Stop(0xf8ef82, "Old bucket/hash"); break; }
                        op.InsertIndex = (int)Recovered_PointerHash(incoming, 2); var head = _bucket80!.NewObserveUserdataHead(op.InsertIndex);
                        if (!head.IsKnown) { Stop(0xf8ece5, "Head"); break; }
                        value!.Recovered_NextAtF8ef17(head.Object); Done(New_OutputUserdataPhase.NextLinked); break;
                    case New_OutputUserdataPhase.NextLinked: _bucket80!.Recovered_OutputHeadAtF8ed0a(op.InsertIndex, value!); Done(New_OutputUserdataPhase.HeadPublished); break;
                    case New_OutputUserdataPhase.HeadPublished:
                        if (_count78.Value != 2) { Stop(0xf8ed11, "Count"); break; }
                        _count78 = new(3, 0xf8ed1d); Done(New_OutputUserdataPhase.CountWritten); break;
                    case New_OutputUserdataPhase.CountWritten:
                        if (_size70.Value != 2 || _count78.Value != 3) { Stop(0xf8ed31, "Resize domain"); break; }
                        if (op.BucketPeakBudget < 102) { Stop(0xf8eb67, "Dual bucket budget"); break; }
                        op.Lease.NewBeforeProducerAllocation(New_StdioAllocationPoint.UserdataBuckets);
                        _outputPendingBucket = Recovered_SingleBucket.NewUserdataQuad(); r.NewBucket = _outputPendingBucket; Done(New_OutputUserdataPhase.NewBucketsAllocated); break;
                    case New_OutputUserdataPhase.NewBucketsAllocated:
                    case New_OutputUserdataPhase.BucketsClearing:
                        r.NewBucket!.Recovered_ClearUserdataHeadAtF8eb86(r.ClearedBuckets++);
                        Done(r.ClearedBuckets == 4 ? New_OutputUserdataPhase.BucketsCleared : New_OutputUserdataPhase.BucketsClearing); break;
                    case New_OutputUserdataPhase.BucketsCleared: r.OldBucketIndex = 0; Done(New_OutputUserdataPhase.OldBucketRead); break;
                    case New_OutputUserdataPhase.OldBucketRead:
                        if (_size70.Value != 2 || _bucket80 != r.OldBucket) { Stop(0xf8ec48, "Old iteration size/pointer"); break; }
                        if (r.OldBucketIndex >= 2) { Done(New_OutputUserdataPhase.MovesCompleted); break; }
                        var oldHead = r.OldBucket!.NewObserveUserdataHead(r.OldBucketIndex);
                        if (!oldHead.IsKnown) { Stop(0xf8ebba, "Old head"); break; }
                        op.Current = oldHead.Object;
                        if (op.Current is null) r.OldBucketIndex++; else Done(New_OutputUserdataPhase.MoveSelected);
                        break;
                    case New_OutputUserdataPhase.MoveSelected:
                        if (op.Current is null || !NewOwnsLiveStdioValue(op.Current) || r.MovedObjects >= 3) { Stop(0xf8ebc7, "Move owner/cycle"); break; }
                        var next = op.Current.NextAt18; if (!next.IsKnown) { Stop(0xf8ebc7, "Old next"); break; }
                        op.SavedNext = next.Object; Done(New_OutputUserdataPhase.MoveNextSaved); break;
                    case New_OutputUserdataPhase.MoveNextSaved:
                        if (!op.Current!.NewTryObserveMappedPayloadAddress(out ulong pointer)) { Stop(0xf8ebea, "Move identity"); break; }
                        op.MoveIndex = (int)Recovered_PointerHash(pointer, 4); Done(New_OutputUserdataPhase.MoveHashRead); break;
                    case New_OutputUserdataPhase.MoveHashRead:
                        var newHead = r.NewBucket!.NewObserveUserdataHead(op.MoveIndex); if (!newHead.IsKnown) { Stop(0xf8ec12, "New head"); break; }
                        op.Current!.Recovered_NextAtF8ef17(newHead.Object); Done(New_OutputUserdataPhase.MoveNextWritten); break;
                    case New_OutputUserdataPhase.MoveNextWritten: r.NewBucket!.Recovered_MoveUserdataHeadAtF8ec2e(op.MoveIndex, op.Current!); Done(New_OutputUserdataPhase.MoveHeadWritten); break;
                    case New_OutputUserdataPhase.MoveHeadWritten:
                        r.MovedObjects++; op.Current = op.SavedNext;
                        if (op.Current is null) { r.OldBucketIndex++; Done(New_OutputUserdataPhase.OldBucketRead); } else Done(New_OutputUserdataPhase.MoveSelected);
                        break;
                    case New_OutputUserdataPhase.MovesCompleted:
                        if (r.MovedObjects != 3) { Stop(0xf8ec6a, "Missing owned object in source graph"); break; }
                        if (_bucket80 != r.OldBucket) { Stop(0xf8ec57, "Old release pointer"); break; }
                        r.OldBucket!.NewRelease(); Done(New_OutputUserdataPhase.OldBucketReleased); break;
                    case New_OutputUserdataPhase.OldBucketReleased:
                        if (_size70.Value != 2) { Stop(0xf8ec7e, "Old size for source charge"); break; }
                        Tables.Recovered_OutputBucketChargeAtF8ec96(); Done(New_OutputUserdataPhase.ResizeCharged); break;
                    case New_OutputUserdataPhase.ResizeCharged: _size70 = new(4, 0xf8eca4); Done(New_OutputUserdataPhase.SizeWritten); break;
                    case New_OutputUserdataPhase.SizeWritten: _bucket80 = r.NewBucket; _store80 = 0xf8ecae; _outputPendingBucket = null; Done(New_OutputUserdataPhase.NewBucketPublished); break;
                    case New_OutputUserdataPhase.NewBucketPublished: value!.Recovered_ExternalTagAtF8f05d(6); Done(New_OutputUserdataPhase.TagWritten); break;
                    case New_OutputUserdataPhase.TagWritten:
                    case New_OutputUserdataPhase.ExistingObjectReturned:
                        var destination = r.CapturedDestination!.Value;
                        if (destination.Storage.NewStorageReleased) { Stop(0xf85bcd, "Captured stack"); break; }
                        destination.Storage.Recovered_UserdataStackPayloadAtF86a15(destination.CellIndex, value!); Done(New_OutputUserdataPhase.StackPayloadWritten); break;
                    case New_OutputUserdataPhase.StackPayloadWritten:
                        if (!op.Stack.NewUserdataStackPosition(out var type)) { Stop(0xf85bd8, "Current stack"); break; }
                        type.Storage.Recovered_UserdataStackTypeAtF86a20(type.CellIndex); Done(New_OutputUserdataPhase.StackTypeWritten); break;
                    case New_OutputUserdataPhase.StackTypeWritten:
                        if (!op.Stack.NewUserdataLimitAndTop(0xf85bed, 0xf85c07, 0xf85c12, out bool limit, out uint? stop)) { r.LimitWritten = limit; Stop(stop!.Value, "Stack limit/top"); break; }
                        Done(New_OutputUserdataPhase.NormalReturn);
                        if (r.BindingIndex != 0) op.Lease.Dispose(); // no new object adopts an alias operation's temporary borrow
                        break;
                }
            }
            catch (OutOfMemoryException) { Stop(NextOutputAddress(r), "Managed allocation"); }
            catch (InvalidOperationException) { Stop(NextOutputAddress(r), "Source state"); }
        }
        void Done(New_OutputUserdataPhase phase) { r.Phase = phase; r.LastCompletedPhase = phase; }
        void Stop(uint at, string why) { op.Stack.NewStopUserdataPush(); r.StoppedBeforeAddress = at; r.Failure = why; r.Phase = New_OutputUserdataPhase.Stopped; }
    }
    private static uint NextOutputAddress(New_OutputUserdataResult result) => result.Phase == New_OutputUserdataPhase.OldBucketRead && result.OldBucketIndex >= 2 ? 0xf8ec48U : NextOutputPhaseAddress(result.Phase);
    private static uint NextOutputPhaseAddress(New_OutputUserdataPhase phase) => phase switch
    {
        New_OutputUserdataPhase.Admitted => 0xf85bb4, New_OutputUserdataPhase.DestinationCaptured => 0xf8efc9,
        New_OutputUserdataPhase.LookupMiss or New_OutputUserdataPhase.OwnersAllocated or New_OutputUserdataPhase.OwnersCopied or New_OutputUserdataPhase.Allocated => 0xf8eef7,
        New_OutputUserdataPhase.OwnerArrayPublished => 0xf8ef0c, New_OutputUserdataPhase.MarkWritten => 0xf8ef17,
        New_OutputUserdataPhase.NextInitialized => 0xf8ef27, New_OutputUserdataPhase.LengthWritten => 0xf8ef2f,
        New_OutputUserdataPhase.TagZeroWritten => 0xf8ef4e, New_OutputUserdataPhase.PayloadWritten => 0xf8ef69,
        New_OutputUserdataPhase.Charged => 0xf8ef82, New_OutputUserdataPhase.NextLinked => 0xf8ed0a,
        New_OutputUserdataPhase.HeadPublished => 0xf8ed11, New_OutputUserdataPhase.CountWritten => 0xf8eb67,
        New_OutputUserdataPhase.NewBucketsAllocated or New_OutputUserdataPhase.BucketsClearing => 0xf8eb86,
        New_OutputUserdataPhase.BucketsCleared or New_OutputUserdataPhase.OldBucketRead => 0xf8ebba,
        New_OutputUserdataPhase.MoveSelected => 0xf8ebc7, New_OutputUserdataPhase.MoveNextSaved => 0xf8ebea,
        New_OutputUserdataPhase.MoveHashRead => 0xf8ec19, New_OutputUserdataPhase.MoveNextWritten => 0xf8ec2e,
        New_OutputUserdataPhase.MoveHeadWritten => 0xf8ec35, New_OutputUserdataPhase.MovesCompleted => 0xf8ec6a,
        New_OutputUserdataPhase.OldBucketReleased => 0xf8ec96, New_OutputUserdataPhase.ResizeCharged => 0xf8eca4,
        New_OutputUserdataPhase.SizeWritten => 0xf8ecae, New_OutputUserdataPhase.NewBucketPublished => 0xf8f05d,
        New_OutputUserdataPhase.TagWritten or New_OutputUserdataPhase.ExistingObjectReturned => 0xf85bcd,
        New_OutputUserdataPhase.StackPayloadWritten => 0xf85bd8, _ => 0xf85bed
    };
    private void NewReleaseOutputPreparation()
    {
        if (_outputPendingOwners?[1] is { } pending && !NewIsOwnedExternal(pending)) pending.NewReleaseBacking();
        _outputPendingOwners = null; _outputPendingBucket?.NewRelease(); _outputPendingBucket = null;
        if (_outputOperation is { } op) { op.Lease.Dispose(); if (op.Result.Phase != New_OutputUserdataPhase.NormalReturn) op.Result.Phase = New_OutputUserdataPhase.OwnerDisposed; }
        _outputOperation = null;
    }
}
public sealed partial class Recovered_BucketStorageOwner
{
    internal bool NewValidateOutputGroup(New_InputResourceLease lease) => !_disposed && NewLiveStdioGroup(lease);
}
