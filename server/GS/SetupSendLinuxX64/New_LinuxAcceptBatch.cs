using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.AcceptBatch.Tests")]

namespace Jianxia2.Server.GS;

/// <summary>Source0x4ab78a for a NEW bounded fresh output batch. Source result1
/// can contain zero new streams; result0 follows completed actual rollback.
/// NEW parameter, budget and cleanup failures remain exceptions. No event poll,
/// borrowed readiness record, callback, authentication or event-pump substitute.</summary>
public static class NewLinuxAcceptBatch
{
    public static int Recovered_AcceptFreshBatch(Recovered_KG_SocketServerAcceptor acceptor, int capacity,
        out NewLinuxOwnedAcceptBatch? batch)
    {
        ArgumentNullException.ThrowIfNull(acceptor);
        return acceptor.NewAcceptFreshBatch(capacity, out batch, null);
    }
}

internal enum NewBatchPointerKind { Unknown, ManagedBinding, SourceNull }
internal struct NewBatchSourceRow
{
    internal bool FlagsKnown;
    internal uint Flags;
    internal NewBatchPointerKind PointerKind;
    internal object? BodyBinding;
    // Native row padding4..7 is not inferred from CLR array initialization.
}

/// <summary>Exclusive NEW ownership of the real installed results in a fresh
/// source batch. Count preserves the returned source count; taking an item does
/// not rewrite source output history or add a source reference. Dispose releases
/// untaken owners in reverse order and can resume failed cleanup. No finalizer.</summary>
public sealed partial class NewLinuxOwnedAcceptBatch : IDisposable
{
    private readonly object gate = new();
    private readonly Recovered_KG_SocketServerAcceptor acceptor;
    private readonly NewLinuxInstalledAsyncOwner?[] owners;
    private readonly NewSocketSourceOutput output;
    private NewSocketSourceRow[] rows => output.Rows;
    private readonly NewAcceptBatchProbe? probe;
    private NewLinuxInstalledAsyncOwner? pendingCurrent;
    private int sourceCount { get => output.Count; set => output.Count = value; }
    private int acceptedThisCall, nextTake, publishedCount;
    private bool published, closingStarted, disposed;
    private Exception? initiatingFailure, cleanupFailure;
    private int? returnedSourceResult;

    private NewLinuxOwnedAcceptBatch(Recovered_KG_SocketServerAcceptor acceptor, int capacity, NewAcceptBatchProbe? probe, NewSocketSourceOutput? shared = null)
    { this.acceptor = acceptor; owners = new NewLinuxInstalledAsyncOwner[capacity]; output = shared ?? NewSocketSourceOutput.NewStandalone(capacity); this.probe = probe; }
    internal static NewLinuxOwnedAcceptBatch NewReserve(Recovered_KG_SocketServerAcceptor acceptor, int capacity, NewAcceptBatchProbe? probe)
        => new(acceptor, capacity, probe);
    internal int NewAcceptedThisCall => acceptedThisCall;
    internal int NewSourceCount => sourceCount;

    // The actual helper writes directly into this already-reserved private
    // holder. No allocation, observer or local-to-holder gap follows acquisition.
    internal int NewAcquireCurrent(NewFormalAcceptProbe? observation)
    {
        if (pendingCurrent is not null) throw new InvalidOperationException("A real current owner is still held.");
        return newMixedOwner is null ? acceptor.NewAcceptFormal(out pendingCurrent, observation) :
            acceptor.NewAcceptFormalForMixed(newMixedOwner, out pendingCurrent, observation);
    }
    internal void NewAppendCurrent()
    {
        if (pendingCurrent is null || sourceCount < 0 || sourceCount >= owners.Length)
            throw new InvalidOperationException("No current actual owner or reserved source slot.");
        int index = sourceCount;
        object body = pendingCurrent.NewApplyAcceptorBatchField98(acceptor);
        probe?.Inject(NewAcceptBatchFault.AfterField98);
        rows[index].Flags = 0x800000; rows[index].FlagsKnown = true; rows[index].Role = NewSocketRowRole.Accepted;
        probe?.Inject(NewAcceptBatchFault.AfterSourceFlags);
        rows[index].BodyBinding = body; rows[index].PointerKind = NewBatchPointerKind.ManagedBinding;
        probe?.Inject(NewAcceptBatchFault.AfterSourceBinding);
        // Nonthrowing joint transfer into an already-reserved owning slot, then
        // the source local-pointer clear/new-count/output-count order. No probe.
        owners[index] = pendingCurrent;
        pendingCurrent = null;
        acceptedThisCall++;
        sourceCount++;
    }
    internal void NewPublish()
    {
        lock (gate) { publishedCount = sourceCount; returnedSourceResult = 1; published = true; }
    }
    internal void NewRecordSourceFailureReturn() => returnedSourceResult = 0;
    internal void NewRecordInitiatingFailure(Exception error) => initiatingFailure = error;

    // Source failure removes only the committed suffix. A partially written
    // uncounted row is not invented into the count; its current owner is retained
    // independently and released first. All cleanup exceptions stay NEW.
    internal Exception? NewRollbackAll()
    {
        closingStarted = true;
        Exception? first = null;
        TryRelease(ref pendingCurrent, -1, ref first);
        while (sourceCount > 0)
        {
            int index = --sourceCount;
            rows[index].Flags = 0; rows[index].FlagsKnown = true;
            rows[index].BodyBinding = null; rows[index].PointerKind = NewBatchPointerKind.SourceNull;
            TryRelease(ref owners[index], index, ref first);
        }
        cleanupFailure ??= first;
        disposed = first is null;
        return first;
    }
    private void TryRelease(ref NewLinuxInstalledAsyncOwner? holder, int index, ref Exception? first)
    {
        if (holder is null) return;
        probe?.RecordReleaseAttempt(index);
        try
        {
            holder.Dispose(); // Same actual installed wrapper -> source Release.
            holder = null;
            probe?.RecordReleaseReturn(index);
        }
        catch (Exception failure)
        {
            first ??= failure;
            // Keep the actual wrapper in this fixed slot. Its formal root also
            // retains the actual source prefix and PendingFailure continuation.
            // Do not abandon the remaining owners when one release fails.
        }
    }
    private void RequirePublished()
    { if (!published) throw new InvalidOperationException("This private batch was not published."); }
    public int Count { get { lock (gate) { RequirePublished(); return publishedCount; } } }
    public int NewRemainingOwners
    {
        get
        {
            lock (gate)
            {
                RequirePublished(); int count = pendingCurrent is null ? 0 : 1;
                foreach (var owner in owners) if (owner is not null) count++;
                return count;
            }
        }
    }
    public bool NewTryTakeNext(out NewLinuxInstalledAsyncOwner? owner)
    {
        owner = null;
        lock (gate)
        {
            RequirePublished();
            if (closingStarted || disposed) throw new InvalidOperationException("Taking cannot follow batch cleanup admission.");
            while (nextTake < publishedCount)
            {
                int index = nextTake++;
                if (owners[index] is null) continue;
                owner = owners[index]; owners[index] = null;
                return true; // Same wrapper, one transfer, no AddRef or source write.
            }
            return false;
        }
    }
    public void Dispose()
    {
        lock (gate)
        {
            RequirePublished(); if (disposed) return;
            closingStarted = true;
            Exception? first = null;
            TryRelease(ref pendingCurrent, -1, ref first);
            for (int index = owners.Length - 1; index >= 0; index--) TryRelease(ref owners[index], index, ref first);
            cleanupFailure ??= first;
            if (first is not null) throw first;
            disposed = true;
            // No source array mutation here: public disposal is a NEW owning
            // container operation after the source batch already returned.
        }
    }

    internal NewBatchSourceRow[] NewRowsForTest => rows.Select(row => row.NewBatchObservation()).ToArray();
    internal NewAcceptBatchSnapshot NewSnapshotForTest => new(sourceCount, acceptedThisCall, published, disposed,
        pendingCurrent is not null, owners.Count(x => x is not null), returnedSourceResult, initiatingFailure, cleanupFailure);
}

public sealed partial class NewLinuxInstalledAsyncOwner
{
    // Same-class access to the real private state; never a test getter.
    internal object NewApplyAcceptorBatchField98(Recovered_KG_SocketServerAcceptor actualAcceptor)
    {
        if (!ReferenceEquals(state.Acceptor, actualAcceptor)) throw new InvalidOperationException("Foreign batch acceptor.");
        return actualAcceptor.NewApplyBatchField98(state);
    }
}

public sealed partial class Recovered_KG_SocketServerAcceptor
{
    private NewAcceptBatchScope? newActiveAcceptBatchScope;
    internal NewAcceptBatchScope NewBorrowAcceptBatchScope() => NewAcceptBatchScope.Acquire(this);
    internal sealed class NewAcceptBatchScope : IDisposable
    {
        private readonly Recovered_KG_SocketServerAcceptor acceptor;
        private readonly int threadId = Environment.CurrentManagedThreadId;
        private bool ended;
        internal readonly int SourceLimit08;
        private NewAcceptBatchScope(Recovered_KG_SocketServerAcceptor acceptor, int limit)
        { this.acceptor = acceptor; SourceLimit08 = limit; }
        internal static NewAcceptBatchScope Acquire(Recovered_KG_SocketServerAcceptor acceptor)
        {
            Monitor.Enter(acceptor.gate);
            try
            {
                ObjectDisposedException.ThrowIf(acceptor.closed, acceptor);
                if (acceptor.newActiveAcceptBatchScope is not null || acceptor.newActiveEpollRegistrationSessions != 0)
                    throw new InvalidOperationException("Accept batch cannot nest inside another batch/registration scope.");
                if (acceptor.field08 is not int limit || limit <= 0 || acceptor.field40 is null)
                    throw new InvalidOperationException("Batch requires actual Known source08 and source40.");
                if (acceptor.field18 != 0 || acceptor.field1c != 2 || acceptor.listener is null ||
                    acceptor.epoll is null || acceptor.epoll.IsClosed || acceptor.epoll.IsInvalid)
                    throw new InvalidOperationException("Batch requires the actual live fixed loopback acceptor.");
                var scope = new NewAcceptBatchScope(acceptor, limit);
                acceptor.newActiveAcceptBatchScope = scope;
                return scope;
            }
            catch { Monitor.Exit(acceptor.gate); throw; }
        }
        internal void RequireActive()
        {
            RequireThread(); ObjectDisposedException.ThrowIf(ended, this);
            if (!ReferenceEquals(acceptor.newActiveAcceptBatchScope, this)) throw new InvalidOperationException("Foreign batch scope.");
        }
        private void RequireThread()
        { if (threadId != Environment.CurrentManagedThreadId) throw new InvalidOperationException("Batch scope belongs to its creating thread."); }
        public void Dispose()
        {
            RequireThread(); if (ended) return;
            ended = true; acceptor.newActiveAcceptBatchScope = null; Monitor.Exit(acceptor.gate);
        }
    }
    internal object NewApplyBatchField98(NewFormalOwnershipState state)
    {
        if (newActiveAcceptBatchScope is null) throw new InvalidOperationException("No actual batch scope.");
        newActiveAcceptBatchScope.RequireActive();
        NewRequireFormalState(state); state.RequireInstalled();
        if (field40 is not int value) throw new InvalidOperationException("Unknown source40 cannot become default0.");
        if (state.PendingFailure || state.Registration!.State != NewEpollRegistrationState.Installed)
            throw new InvalidOperationException("A retiring owner cannot enter a new source batch row.");
        using var access = state.Candidate!.NewBorrowInstalledResources(state.Ownership!);
        using var stream = state.Ownership!.Borrow();
        access.RequirePair(stream.ActualBodyIdentity);
        if (access.ActualOwnerRetired) throw new InvalidOperationException("Actual candidate already retired.");
        return stream.NewStoreInstalledBatchValue98(access.ActualCandidateIdentity, value);
    }
    internal int NewAcceptFreshBatch(int capacity, out NewLinuxOwnedAcceptBatch? published, NewAcceptBatchProbe? observation)
    {
        published = null;
        if (capacity < 1 || capacity > 32) throw new ArgumentOutOfRangeException(nameof(capacity), "NEW fresh owning batch capacity is1..32.");
        using var scope = NewBorrowAcceptBatchScope();
        var batch = NewLinuxOwnedAcceptBatch.NewReserve(this, capacity, observation);
        if (observation is not null) observation.CapturedBatch = batch;
        bool cleanupAttempted = false;
        try
        {
            int result = NewRunBatchSource(batch, capacity, scope.SourceLimit08, observation, ref cleanupAttempted);
            if (result == 1) { batch.NewPublish(); published = batch; }
            return result;
        }
        catch (Exception failure)
        {
            if (!cleanupAttempted)
            {
                batch.NewRecordInitiatingFailure(failure);
                cleanupAttempted = true;
                _ = batch.NewRollbackAll(); // Existing standalone NEW exception policy.
            }
            throw;
        }
    }
    // One actual source loop, shared by the two fixed ownership policies. No
    // callback or synthetic success delegate selects any native/source step.
    private int NewRunBatchSource(NewLinuxOwnedAcceptBatch batch, int capacity, int sourceLimit08,
        NewAcceptBatchProbe? observation, ref bool cleanupAttempted)
    {
        while (batch.NewSourceCount < capacity && batch.NewAcceptedThisCall < sourceLimit08)
        {
            observation?.Inject(NewAcceptBatchFault.BeforeHelper);
            var perCall = observation?.NextFormalProbe();
            int result = batch.NewAcquireCurrent(perCall);
            observation?.AfterHelper(result);
            if (result == -2) break;
            if (result != 1)
            {
                cleanupAttempted = true;
                Exception? cleanup = batch.NewRollbackAll();
                if (cleanup is not null) throw cleanup;
                batch.NewRecordSourceFailureReturn();
                return 0;
            }
            observation?.Inject(NewAcceptBatchFault.AfterHelper);
            batch.NewAppendCurrent();
            observation?.Inject(NewAcceptBatchFault.AfterAppend);
        }
        observation?.Inject(NewAcceptBatchFault.BeforePublication);
        return 1;
    }
}

internal enum NewAcceptBatchFault { None, BeforeHelper, AfterHelper, AfterField98, AfterSourceFlags, AfterSourceBinding, AfterAppend, BeforePublication }
internal readonly record struct NewAcceptBatchSnapshot(int SourceCount, int AcceptedThisCall, bool Published, bool Disposed,
    bool HasCurrentOwner, int HeldSlotOwners, int? ReturnedSourceResult, Exception? InitiatingFailure, Exception? CleanupFailure);
internal sealed class NewAcceptBatchProbe
{
    internal NewAcceptBatchFault Fault;
    internal int FaultOnSuccessfulOrdinal = -1;
    internal readonly NewFormalAcceptProbe[] Formal = Enumerable.Range(0, 32).Select(_ => new NewFormalAcceptProbe()).ToArray();
    internal int Attempts, SuccessfulHelpers;
    internal NewLinuxOwnedAcceptBatch? CapturedBatch;
    internal bool PauseAfterFirstHelper;
    internal readonly ManualResetEventSlim FirstHelperReached = new(), ContinueFirstHelper = new();
    internal readonly int[] ReleaseAttempts = new int[96], ReleaseReturns = new int[96];
    internal int ReleaseAttemptCount, ReleaseReturnCount;
    internal NewFormalAcceptProbe NextFormalProbe()
    {
        // Fresh count starts0; an exhaustion call occurs only while count<capacity.
        // Therefore the real helper is called at mostcapacity<=32 times.
        int index = Attempts++;
        if (index >= Formal.Length) throw new InvalidOperationException("Bounded helper observation exhausted.");
        return Formal[index];
    }
    internal void AfterHelper(int result)
    {
        if (result == 1) SuccessfulHelpers++;
        if (PauseAfterFirstHelper && Attempts == 1)
        { FirstHelperReached.Set(); if (!ContinueFirstHelper.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("NEW fixed batch observation barrier"); }
    }
    internal void Inject(NewAcceptBatchFault point)
    { if (Fault == point && (FaultOnSuccessfulOrdinal < 0 || FaultOnSuccessfulOrdinal == SuccessfulHelpers)) throw new NewAcceptBatchInjectedException(point); }
    internal void RecordReleaseAttempt(int index)
    { int slot = ReleaseAttemptCount; unchecked { ReleaseAttemptCount++; } if (slot >= 0 && slot < ReleaseAttempts.Length) ReleaseAttempts[slot] = index; }
    internal void RecordReleaseReturn(int index)
    { int slot = ReleaseReturnCount; unchecked { ReleaseReturnCount++; } if (slot >= 0 && slot < ReleaseReturns.Length) ReleaseReturns[slot] = index; }
}
internal sealed class NewAcceptBatchInjectedException(NewAcceptBatchFault fault) : Exception("NEW accept batch fault: " + fault);
