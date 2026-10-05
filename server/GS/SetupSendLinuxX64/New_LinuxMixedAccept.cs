using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.MixedAccept.Tests")]

namespace Jianxia2.Server.GS;

internal enum NewSocketRowRole { Unknown, Accepted, Event }
internal enum NewSocketCountOrigin { Unknown, NewFreshZero, RecoveredCombinedZero }
internal struct NewSocketSourceRow
{
    internal uint Flags;
    internal bool FlagsKnown, KeyKnown;
    internal ulong Key;
    internal object? BodyBinding;
    internal NewBatchPointerKind PointerKind;
    internal NewSocketRowRole Role;
    internal NewBatchSourceRow NewBatchObservation() => new() { Flags = Flags, FlagsKnown = FlagsKnown, BodyBinding = BodyBinding, PointerKind = PointerKind };
    internal NewEventSourceRow NewEventObservation() => new() { Flags = Flags, FlagsKnown = FlagsKnown, Key = Key, KeyKnown = KeyKnown };
}
internal sealed class NewSocketSourceOutput
{
    internal readonly NewSocketSourceRow[] Rows;
    internal readonly int Capacity;
    internal int Count;
    internal bool CountKnown;
    internal NewSocketCountOrigin Origin;
    private NewSocketSourceOutput(int capacity)
    {
        if (capacity < 1 || capacity > 32) throw new ArgumentOutOfRangeException(nameof(capacity));
        Capacity = capacity; Rows = new NewSocketSourceRow[capacity];
    }
    internal static NewSocketSourceOutput NewStandalone(int capacity)
    { var result = new NewSocketSourceOutput(capacity); result.Count = 0; result.CountKnown = true; result.Origin = NewSocketCountOrigin.NewFreshZero; return result; }
    internal static NewSocketSourceOutput NewMixed(int capacity) => new(capacity);
    internal void Recovered_ResetCombinedCount()
    {
        if (CountKnown || Origin != NewSocketCountOrigin.Unknown) throw new InvalidOperationException("The reserved mixed source count was already initialized.");
        Count = 0; CountKnown = true; Origin = NewSocketCountOrigin.RecoveredCombinedZero; // Source0x4abb80, not the CLR default.
    }
}
internal readonly record struct NewMixedRowObservation(NewSocketRowRole Role, uint Flags, bool FlagsKnown,
    NewBatchPointerKind PointerKind, ulong Key, bool KeyKnown);
internal enum NewMixedPhase { Prepared, Batch, Event, Completed, Faulted, Disposed }
internal readonly record struct NewMixedSnapshot(NewMixedPhase Phase, bool RunEntered, int? Count, int AcceptedBoundary,
    int? BatchReturn, int? EventReturn, int? SourceReturn, bool EventLeaseActive, bool CleanupStarted,
    bool HasCurrentOwner, int HeldOwners, bool HasPendingHelper, int HelperAttempts, int HelperCaptureAttempts,
    int HelperCaptures, int? CapturedSlot, bool CapturedStateReleased, Exception? ExecutionFailure, Exception? CleanupFailure);
internal readonly record struct NewMixedEventCapture(bool Captured, bool ReadAttempted, bool WaitStarted, bool WaitReturned, int? NativeResult,
    int? CapturedError, int? Remaining, int ScratchCount, int ScratchCapacity, int? EventSourceReturn);

public sealed partial class NewLinuxInstalledAsyncOwner
{
    internal void NewRequireLiveMixedTake(Recovered_KG_SocketServerAcceptor actualAcceptor)
    {
        if (!ReferenceEquals(state.Acceptor, actualAcceptor)) throw new InvalidOperationException("Foreign mixed accepted owner.");
        actualAcceptor.NewValidateLiveMixedTake(state);
    }
}

public sealed partial class NewLinuxOwnedAcceptBatch
{
    private Recovered_KG_SocketServerAcceptor.NewMixedAcceptOperation? newMixedOwner;
    internal static NewLinuxOwnedAcceptBatch NewReserveMixed(Recovered_KG_SocketServerAcceptor.NewMixedAcceptOperation owner, NewAcceptBatchProbe? probe)
        => new(owner.ActualAcceptor, owner.ActualOutput.Capacity, probe, owner.ActualOutput) { newMixedOwner = owner };
    private void NewRequireMixed(Recovered_KG_SocketServerAcceptor.NewMixedAcceptOperation owner)
    {
        owner.RequireThread();
        if (!ReferenceEquals(newMixedOwner, owner) || !ReferenceEquals(output, owner.ActualOutput) || !ReferenceEquals(acceptor, owner.ActualAcceptor))
            throw new InvalidOperationException("Foreign mixed batch ownership.");
    }
    internal void NewRecordMixedReturn(Recovered_KG_SocketServerAcceptor.NewMixedAcceptOperation owner, int actualReturn)
    { NewRequireMixed(owner); returnedSourceResult = actualReturn; } // Never fake standalone publication.
    internal bool NewTakeMixed(Recovered_KG_SocketServerAcceptor.NewMixedAcceptOperation owner, int acceptedBoundary, out NewLinuxInstalledAsyncOwner? taken)
    {
        NewRequireMixed(owner); taken = null;
        if (closingStarted || disposed) throw new InvalidOperationException("Mixed cleanup already began.");
        while (nextTake < acceptedBoundary)
        {
            int index = nextTake;
            if (owners[index] is null) { nextTake++; continue; }
            owners[index]!.NewRequireLiveMixedTake(acceptor);
            taken = owners[index]; owners[index] = null; nextTake++;
            return true; // Exact wrapper, not flags or a new source reference.
        }
        return false;
    }
    internal void NewDisposeMixed(Recovered_KG_SocketServerAcceptor.NewMixedAcceptOperation owner)
    {
        NewRequireMixed(owner); if (disposed) return;
        closingStarted = true;
        Exception? first = null;
        TryRelease(ref pendingCurrent, -1, ref first);
        // Source rollback may already have reduced count to0 before Release
        // failed. Retained actual holders, not that scalar, authorize retry.
        for (int index = owners.Length - 1; index >= 0; index--) TryRelease(ref owners[index], index, ref first);
        cleanupFailure ??= first;
        if (first is not null) throw first;
        disposed = true;
    }
    internal (bool Current, int Slots) NewObserveMixedHolders(Recovered_KG_SocketServerAcceptor.NewMixedAcceptOperation owner)
    {
        NewRequireMixed(owner); int count = 0;
        foreach (var holder in owners) if (holder is not null) count++;
        return (pendingCurrent is not null, count);
    }
}

internal sealed partial class NewAcceptorContainer
{
    internal void NewCopyToReservedMixedDiagnostic(NewNativeEpollEvent[] data, byte[] mask)
    {
        // The actual event lease is held by the sole caller. This is a bounded
        // raw observation of current scratch, never added source output/count.
        if (Count < 0 || Count > data.Length || known.Length < Count * 12 || mask.Length < Count * 12)
            throw new InvalidOperationException("Reserved mixed scratch diagnostic is inconsistent.");
        Storage.AsSpan(0, Count).CopyTo(data);
        known.AsSpan(0, Count * 12).CopyTo(mask);
    }
}

public sealed partial class Recovered_KG_SocketServerAcceptor
{
    internal NewMixedAcceptOperation NewPrepareMixedAccept(int capacity) => NewMixedAcceptOperation.Prepare(this, capacity, null);
    internal NewMixedAcceptOperation NewPrepareMixedAcceptForTest(int capacity, NewMixedAcceptProbe probe) => NewMixedAcceptOperation.Prepare(this, capacity, probe);

    internal void NewValidateLiveMixedTake(NewFormalOwnershipState state)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(closed, this);
            NewRequireFormalState(state); state.RequireInstalled();
            if (state.PendingFailure || state.Registration!.State != NewEpollRegistrationState.Installed ||
                !ReferenceEquals(newEpollRegistrations, state.Registration.Registry) ||
                state.Registration.Registry.EpollOwner.IsClosed || state.Registration.Registry.EpollOwner.IsInvalid)
                throw new InvalidOperationException("A cleanup-only owner remains retained by the mixed operation; it cannot be taken as live.");
            using var access = state.Candidate!.NewBorrowInstalledResources(state.Ownership!);
            using var body = state.Ownership!.Borrow();
            int descriptor = access.NewRequireLiveEvent(state.Ownership, state.Registration);
            _ = body.NewInspectLiveEvent(state.Ownership, access.ActualCandidateIdentity, descriptor);
        }
    }

    private int NewRunMixedBatch(NewMixedAcceptOperation owner, NewAcceptBatchProbe? observation)
    {
        owner.RequireBatchCall(this);
        using var scope = NewBorrowAcceptBatchScope();
        var batch = owner.ActualBatch;
        if (observation is not null) observation.CapturedBatch = batch;
        bool cleanupAttempted = false;
        try
        {
            int actual = NewRunBatchSource(batch, owner.ActualOutput.Capacity, scope.SourceLimit08, observation, ref cleanupAttempted);
            batch.NewRecordMixedReturn(owner, actual);
            return actual;
        }
        catch (Exception failure)
        {
            // Distinct NEW mixed policy: keep current/countable owners for the
            // pre-reserved operation. Ordinary helper-non1 rollback already ran.
            if (!cleanupAttempted) batch.NewRecordInitiatingFailure(failure);
            throw;
        }
    }
    internal int NewAcceptFormalForMixed(NewMixedAcceptOperation owner, out NewLinuxInstalledAsyncOwner? current, NewFormalAcceptProbe? observation)
    {
        owner.RequireBatchCall(this);
        // Same actual acceptor monitor surrounds both observations and the real
        // helper. Its private reservation always chooses this first free slot.
        int slot = newFormalStates is null ? 0 : Array.IndexOf(newFormalStates, null);
        NewFormalOwnershipState? before = slot < 0 ? null : newFormalStates?[slot];
        owner.RecordHelperAttempt();
        try { return NewAcceptFormal(out current, observation); }
        catch
        {
            NewFormalOwnershipState? after = slot >= 0 && newFormalStates is not null ? newFormalStates[slot] : null;
            bool actualNewRetained = before is null && after is not null && !ReferenceEquals(before, after) &&
                ReferenceEquals(after.Acceptor, this) && after.Slot == slot && !after.Released && after.PendingFailure;
            owner.RecordHelperFailure(actualNewRetained ? after : null, slot);
            throw; // The journal is reference/scalar stores only; preserve the actual failure.
        }
    }
    private void NewContinueMixedHelper(NewMixedAcceptOperation owner, NewFormalOwnershipState actual)
    {
        owner.RequireThread();
        lock (gate)
        {
            if (!ReferenceEquals(owner.ActualAcceptor, this) || !owner.MatchesPendingHelper(actual) || !ReferenceEquals(actual.Acceptor, this))
                throw new InvalidOperationException("Foreign mixed helper continuation.");
            if (actual.Released) return; // Exact old state's completion metadata, even after its slot is reused.
            NewRequireNoEventBorrow();
            NewRequireFormalState(actual); // Exact retained object, not merely a slot or fd.
            if (!actual.PendingFailure) throw new InvalidOperationException("No recorded helper cleanup failure.");
            try
            {
                if (actual.Kind == NewFormalCleanupKind.Installed) NewReleaseInstalled(actual);
                else NewCleanupCallerState(actual);
            }
            catch (Exception failure) { actual.CleanupFailure = failure; actual.PendingFailure = true; throw; }
        }
    }

    internal sealed partial class NewEpollEventScope
    {
        internal static NewEpollEventScope NewAcquireMixed(NewMixedAcceptOperation owner, NewEpollEventProbe? probe)
        {
            owner.RequireEventAdmission();
            return AcquireCore(owner.ActualAcceptor, probe, owner.ActualOutput);
        }
        internal int Recovered_AppendMixed(NewMixedAcceptOperation owner)
        {
            owner.RequireEventAdmission();
            if (!ReferenceEquals(output, owner.ActualOutput) || output.Origin != NewSocketCountOrigin.RecoveredCombinedZero ||
                sourceCount != owner.AcceptedPrefixCount)
                throw new InvalidOperationException("Mixed event append requires the same actual source prefix/count.");
            if (acceptor.field20 is not int sourceDescriptor || sourceDescriptor == -1 ||
                sourceDescriptor != checked((int)actualEpoll.DangerousGetHandle()))
                throw new InvalidOperationException("NEW actual/source epoll descriptor agreement is required, including before a full-output shortcut.");
            return Recovered_ReadAppendCore(output.Capacity);
        }
        internal NewMixedEventCapture NewCaptureMixed(NewMixedAcceptOperation owner, NewNativeEpollEvent[] data, byte[] mask)
        {
            RequireActive(); owner.RequireThread();
            if (!ReferenceEquals(output, owner.ActualOutput) || !ReferenceEquals(acceptor, owner.ActualAcceptor))
                throw new InvalidOperationException("Foreign mixed event capture.");
            acceptor.container.NewCopyToReservedMixedDiagnostic(data, mask);
            return new(true, attempted, wait.Started, wait.Returned, wait.Returned ? wait.Result : null, wait.Returned ? wait.Error : null,
                attempted ? remaining : null, acceptor.container.Count, acceptor.container.Capacity, sourceReturn);
        }
        internal bool NewSharesMixedOutputForTest(NewMixedAcceptOperation owner) => ReferenceEquals(output, owner.ActualOutput);
    }

    // NEW explicitly held result before execution. Full-frame observation only:
    // it is not the original application caller's per-record Release strategy.
    internal sealed class NewMixedAcceptOperation : IDisposable
    {
        private readonly Recovered_KG_SocketServerAcceptor acceptor;
        private readonly NewSocketSourceOutput output;
        private readonly NewLinuxOwnedAcceptBatch batch;
        private readonly NewMixedAcceptProbe? probe;
        private readonly int thread = Environment.CurrentManagedThreadId;
        private readonly NewNativeEpollEvent[] capturedNative = new NewNativeEpollEvent[32];
        private readonly byte[] capturedKnown = new byte[32 * 12];
        private NewEpollEventScope? events;
        private NewFormalOwnershipState? pendingHelper;
        private NewFormalOwnershipState? capturedHelperMetadata;
        private bool runEntered, outerHeld, eventEnded, cleanupStarted, disposed;
        private int acceptedBoundary, helperAttempts, helperCaptureAttempts, helperCaptures;
        private int? capturedSlot, batchReturn, eventReturn, sourceReturn;
        private Exception? executionFailure, cleanupFailure;
        private NewMixedPhase phase;
        private NewMixedEventCapture nativeCapture;
        private NewMixedAcceptOperation(Recovered_KG_SocketServerAcceptor acceptor, int capacity, NewMixedAcceptProbe? probe)
        { this.acceptor = acceptor; this.probe = probe; output = NewSocketSourceOutput.NewMixed(capacity); batch = NewLinuxOwnedAcceptBatch.NewReserveMixed(this, probe?.Batch); }
        internal static NewMixedAcceptOperation Prepare(Recovered_KG_SocketServerAcceptor acceptor, int capacity, NewMixedAcceptProbe? probe)
        {
            if (capacity < 1 || capacity > 32) throw new ArgumentOutOfRangeException(nameof(capacity), "NEW mixed capacity is1..32.");
            lock (acceptor.gate)
            {
                ObjectDisposedException.ThrowIf(acceptor.closed, acceptor);
                return new(acceptor, capacity, probe);
            }
        }
        internal Recovered_KG_SocketServerAcceptor ActualAcceptor => acceptor;
        internal NewSocketSourceOutput ActualOutput => output;
        internal NewLinuxOwnedAcceptBatch ActualBatch => batch;
        internal void RequireThread()
        { if (Environment.CurrentManagedThreadId != thread) throw new InvalidOperationException("Mixed operation belongs to its creating thread."); }
        internal void RequireBatchCall(Recovered_KG_SocketServerAcceptor actual)
        {
            RequireThread();
            if (!ReferenceEquals(actual, acceptor) || !outerHeld || !Monitor.IsEntered(acceptor.gate) || phase != NewMixedPhase.Batch ||
                !output.CountKnown || output.Origin != NewSocketCountOrigin.RecoveredCombinedZero)
                throw new InvalidOperationException("No matching actual mixed batch execution.");
        }
        internal void RequireEventAdmission()
        {
            RequireThread();
            if (!outerHeld || !Monitor.IsEntered(acceptor.gate) || phase != NewMixedPhase.Event || batchReturn != 1)
                throw new InvalidOperationException("Event stage requires this actual completed batch and outer lease.");
        }
        internal void RecordHelperAttempt() { helperAttempts++; }
        internal void RecordHelperFailure(NewFormalOwnershipState? actual, int slot)
        {
            helperCaptureAttempts++;
            if (actual is null) return; // No newly retained state is observed; never fabricate one.
            pendingHelper = actual; capturedHelperMetadata = actual; capturedSlot = slot; helperCaptures++;
        }
        internal bool MatchesPendingHelper(NewFormalOwnershipState actual) => ReferenceEquals(pendingHelper, actual);
        internal int Recovered_RunOnce()
        {
            RequireThread();
            ObjectDisposedException.ThrowIf(disposed || cleanupStarted, this);
            if (runEntered) throw new InvalidOperationException("The mixed execution was already admitted; no new source reset or native step.");
            Monitor.Enter(acceptor.gate); outerHeld = true;
            try
            {
                ObjectDisposedException.ThrowIf(acceptor.closed, acceptor);
                if (acceptor.newActiveEpollRegistrationSessions != 0 || acceptor.newActiveAcceptBatchScope is not null)
                    throw new InvalidOperationException("Mixed execution cannot nest in another native scope.");
                runEntered = true; phase = NewMixedPhase.Batch;
                output.Recovered_ResetCombinedCount();
                probe?.Inject(NewMixedAcceptFault.AfterCountReset);
                batchReturn = acceptor.NewRunMixedBatch(this, probe?.Batch);
                acceptedBoundary = output.Count;
                if (batchReturn == 0) { phase = NewMixedPhase.Completed; sourceReturn = 0; return 0; }
                probe?.Inject(NewMixedAcceptFault.AfterBatch);
                phase = NewMixedPhase.Event;
                probe?.Inject(NewMixedAcceptFault.BeforeEventAcquire);
                events = NewEpollEventScope.NewAcquireMixed(this, probe?.Events);
                probe?.Inject(NewMixedAcceptFault.AfterEventAcquire);
                eventReturn = events.Recovered_AppendMixed(this);
                probe?.Inject(NewMixedAcceptFault.BeforeRunReturn);
                phase = NewMixedPhase.Completed;
                sourceReturn = eventReturn;
                return sourceReturn.Value;
            }
            catch (Exception failure)
            {
                if (runEntered)
                {
                    if (phase == NewMixedPhase.Batch) acceptedBoundary = output.Count;
                    executionFailure = failure; phase = NewMixedPhase.Faulted;
                }
                throw;
            }
            finally { if (events is null) ReleaseOuter(); }
        }
        internal int SourceCount
        { get { RequireThread(); if (!output.CountKnown) throw new InvalidOperationException("Source count remains Unknown before the actual reset."); return output.Count; } }
        internal int AcceptedPrefixCount { get { RequireThread(); return acceptedBoundary; } }
        internal NewMixedRowObservation NewCopyRow(int index)
        {
            RequireThread();
            if (index < 0 || index >= output.Capacity) throw new ArgumentOutOfRangeException(nameof(index));
            var row = output.Rows[index];
            return new(row.Role, row.Flags, row.FlagsKnown, row.PointerKind, row.Key, row.KeyKnown);
        }
        internal bool NewTryTakeAccepted(out NewLinuxInstalledAsyncOwner? owner)
        {
            RequireThread(); owner = null;
            if (!runEntered || phase is NewMixedPhase.Batch or NewMixedPhase.Event || cleanupStarted || disposed)
                throw new InvalidOperationException("Taking requires a retained mixed result before cleanup admission.");
            return batch.NewTakeMixed(this, acceptedBoundary, out owner);
        }
        internal NewEpollEventScope.NewBorrowedEpollEvent NewGetBorrowedEvent(int sourceIndex)
        {
            RequireThread();
            if (events is null || eventEnded || sourceIndex < acceptedBoundary)
                throw new InvalidOperationException("This mixed slot is not an active borrowed event.");
            return events.GetBorrowed(sourceIndex);
        }
        internal NewEpollEventObservation NewInspectBorrowedEvent(int sourceIndex)
            => NewGetBorrowedEvent(sourceIndex).InspectLive(out _);
        internal void NewEndBorrow()
        {
            RequireThread();
            try
            {
                if (events is not null && !eventEnded)
                {
                    probe?.Inject(NewMixedAcceptFault.BeforeEndBorrow);
                    nativeCapture = events.NewCaptureMixed(this, capturedNative, capturedKnown);
                    events.Dispose();
                    eventEnded = true;
                }
                ReleaseOuter();
            }
            catch (Exception failure) { cleanupFailure ??= failure; throw; }
        }
        private void ReleaseOuter()
        { if (outerHeld) { Monitor.Exit(acceptor.gate); outerHeld = false; } }
        public void Dispose()
        {
            RequireThread(); if (disposed) return;
            cleanupStarted = true;
            NewEndBorrow(); // Must actually finish before touching any owning resource.
            Exception? first = null;
            if (pendingHelper is not null)
            {
                try { acceptor.NewContinueMixedHelper(this, pendingHelper); pendingHelper = null; }
                catch (Exception failure) { first = failure; }
            }
            try { batch.NewDisposeMixed(this); }
            catch (Exception failure) { first ??= failure; }
            cleanupFailure ??= first;
            if (first is not null) throw first;
            disposed = true; phase = NewMixedPhase.Disposed;
        }
        internal NewMixedSnapshot NewSnapshotForTest
        {
            get
            {
                RequireThread(); var held = batch.NewObserveMixedHolders(this);
                return new(phase, runEntered, output.CountKnown ? output.Count : null, acceptedBoundary, batchReturn, eventReturn, sourceReturn,
                    events is not null && !eventEnded, cleanupStarted, held.Current, held.Slots, pendingHelper is not null,
                    helperAttempts, helperCaptureAttempts, helperCaptures, capturedSlot, capturedHelperMetadata?.Released == true, executionFailure, cleanupFailure);
            }
        }
        internal NewMixedEventCapture NewCapturedEventForTest { get { RequireThread(); return nativeCapture; } }
        internal NewNativeEpollEvent[] NewCopyCapturedNativeForTest() { RequireThread(); return capturedNative.ToArray(); }
        internal byte[] NewCopyCapturedKnownForTest() { RequireThread(); return capturedKnown.ToArray(); }
        internal bool NewSameOutputForTest { get { RequireThread(); return events is null || events.NewSharesMixedOutputForTest(this); } }
        internal NewEpollEventSnapshot? NewEventStateForTest { get { RequireThread(); return events is null || eventEnded ? null : events.NewSnapshotForTest; } }
    }
}
internal enum NewMixedAcceptFault { None, AfterCountReset, AfterBatch, BeforeEventAcquire, AfterEventAcquire, BeforeRunReturn, BeforeEndBorrow }
internal sealed class NewMixedAcceptProbe
{
    internal readonly NewAcceptBatchProbe Batch = new();
    internal readonly NewEpollEventProbe Events = new();
    internal NewMixedAcceptFault Fault;
    internal int Checks;
    internal void Inject(NewMixedAcceptFault point)
    { Checks++; if (Fault == point) throw new NewMixedAcceptInjectedException(point); }
}
internal sealed class NewMixedAcceptInjectedException(NewMixedAcceptFault point) : Exception("NEW mixed fault: " + point);
