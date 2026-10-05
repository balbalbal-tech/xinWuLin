using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
[assembly: InternalsVisibleTo("GsFoundation.EpollEvents.Tests")]

namespace Jianxia2.Server.GS;

// Actual backing for source vector+28. Count is the requested logical size,
// never the count returned by epoll_wait. Spare CLR zeros are source-unknown.
internal sealed partial class NewAcceptorContainer
{
    private byte[] known = [];
    internal void NewResizeEvents(int requested, NewEpollEventProbe? probe)
    {
        if (requested < 0 || requested > 32) throw new ArgumentOutOfRangeException(nameof(requested), "NEW logical event bound is0..32.");
        if (Count < 0 || Count > Storage.Length || Storage.Length > 62 || known.Length != Storage.Length * 12)
            throw new InvalidOperationException("The actual packed scratch state is inconsistent.");
        if (requested <= Count) { Count = requested; return; }
        int added = requested - Count;
        if (requested <= Storage.Length)
        {
            probe?.Inject(NewEpollEventFault.BeforeTailFill);
            Storage.AsSpan(Count, added).Clear();
            known.AsSpan(Count * 12, added * 12).Fill(1);
            probe?.Inject(NewEpollEventFault.AfterTailFill);
            Count = requested;
            return;
        }
        // Source growth=size+max(size,additional). Logical31->32 has capacity62.
        int capacity = checked(Count + Math.Max(Count, added));
        probe?.Inject(NewEpollEventFault.BeforeScratchAllocation);
        var next = new NewNativeEpollEvent[capacity];
        var nextKnown = new byte[checked(capacity * 12)];
        if (probe is not null) probe.NewAllocation = next;
        probe?.Inject(NewEpollEventFault.AfterScratchAllocation);
        probe?.Inject(NewEpollEventFault.BeforeTailFill);
        next.AsSpan(Count, added).Clear(); // Actual source fill, even with CLR zero allocation.
        nextKnown.AsSpan(Count * 12, added * 12).Fill(1);
        probe?.Inject(NewEpollEventFault.AfterTailFill);
        Storage.AsSpan(0, Count).CopyTo(next);
        known.AsSpan(0, Count * 12).CopyTo(nextKnown);
        probe?.Inject(NewEpollEventFault.AfterPrefixCopy);
        // Actual managed replacement; no claim of executing original allocator/free.
        Storage = next; known = nextKnown; Count = requested;
        probe?.Inject(NewEpollEventFault.AfterScratchCommit);
    }
    internal void NewBeginKernelWrite() => known.AsSpan(0, Count * 12).Clear();
    internal void NewObserveReturnedEvents(int count) => known.AsSpan(0, count * 12).Fill(1);
    internal byte[] NewCopyKnownForTest() => known.ToArray();
}

internal sealed class NewEpollWaitJournal
{
    internal bool Started, Returned;
    internal int Result, Error;
}
internal static class NewNativeEpollWait
{
    [DllImport("libc.so.6", EntryPoint = "epoll_wait", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
    private static extern unsafe int Wait(int epoll, NewNativeEpollEvent* events, int maxevents, int timeout);
    internal static unsafe void Read(NewOwnedEpoll epoll, NewAcceptorContainer scratch, int maximum, NewEpollWaitJournal journal)
    {
        bool held = false;
        try
        {
            epoll.DangerousAddRef(ref held);
            int descriptor = checked((int)epoll.DangerousGetHandle());
            fixed (NewNativeEpollEvent* first = scratch.Storage)
            {
                scratch.NewBeginKernelWrite();
                journal.Started = true;
                int returned = Wait(descriptor, first, maximum, 0);
                int error = Marshal.GetLastPInvokeError();
                journal.Result = returned; journal.Error = error; journal.Returned = true;
            }
        }
        finally { if (held) epoll.DangerousRelease(); }
    }
}

internal enum NewEpollEventObservation { LiveInstalled, Unknown, ForeignOwner, ForeignGeneration, Retired, Unpublished, WrongBinding }
internal readonly record struct NewCopiedEpollEvent(object AcceptorIdentity, long Generation, uint Flags, ulong Key);
internal struct NewEventSourceRow
{
    internal uint Flags;
    internal ulong Key;
    internal bool FlagsKnown, KeyKnown;
    // This is the actual NEW kernel key, not a fabricated raw source body address.
    // Output padding4..7 and actual native pointer bits are not inferred.
}

internal sealed partial class NewEpollRegistry
{
    internal NewEpollEventObservation NewFindInstalledEvent(NewOwnedEpoll actualEpoll, long generation, ulong key,
        out NewEpollRegistration? found)
    {
        found = null;
        if (!ReferenceEquals(actualEpoll, EpollOwner)) return NewEpollEventObservation.ForeignOwner;
        if (generation != Generation) return NewEpollEventObservation.ForeignGeneration;
        if (generationRetired || EpollOwner.IsClosed || EpollOwner.IsInvalid) return NewEpollEventObservation.Retired;
        foreach (var record in entries)
        {
            if (record is null || unchecked((ulong)record.Key) != key) continue;
            if (record.IsRetired) return NewEpollEventObservation.Retired;
            if (record.State != NewEpollRegistrationState.Installed) return NewEpollEventObservation.Unpublished;
            if (!record.AddReturned || record.AddResult != 0 || record.Body is null || record.Candidate is null || record.InstalledBindingIdentity is null)
                return NewEpollEventObservation.WrongBinding;
            found = record;
            return NewEpollEventObservation.LiveInstalled; // Caller must still validate the retained actual owner/body.
        }
        return NewEpollEventObservation.Unknown;
    }
}

public sealed partial class NewLinuxAcceptedCandidate
{
    internal sealed partial class NewAsyncCandidateAccess
    {
        internal int NewRequireLiveEvent(NewInstalledAsyncOwnership authority, NewEpollRegistration record)
        {
            RequireActive();
            if (candidate.closed || candidate.handle.IsClosed || candidate.handle.IsInvalid || !authority.Committed ||
                !ReferenceEquals(candidate.newInstalledOwnership, authority) ||
                !ReferenceEquals(candidate.newEpollRegistration, record) || !ReferenceEquals(record.Candidate, candidate) ||
                !ReferenceEquals(record.Body, authority.BodyIdentity) || !ReferenceEquals(candidate.newAsyncBodyIdentity, record.Body) ||
                !ReferenceEquals(authority.CandidateIdentity, candidate))
                throw new InvalidOperationException("Event access requires the exact live installed candidate/body association.");
            // Actual candidate gate excludes closure; no retained native fd token.
            return checked((int)candidate.handle.DangerousGetHandle());
        }
    }
}

public sealed partial class Recovered_KG_SocketServerAcceptor
{
    private NewEpollEventScope? newActiveEventScope;
    private void NewRequireNoEventBorrow()
    {
        if (newActiveEventScope is not null)
            throw new InvalidOperationException("An actual synchronous event scope is active; cleanup/admission has not begun.");
    }
    internal NewEpollEventScope NewBorrowEpollEvents() => NewEpollEventScope.Acquire(this, null);
    internal NewEpollEventScope NewBorrowEpollEventsForTest(NewEpollEventProbe observation) => NewEpollEventScope.Acquire(this, observation);

    // Internal fresh-output subset only. No combined provider, installed public
    // event pump, arbitrary callback or source owning-reference handoff.
    internal sealed partial class NewEpollEventScope : IDisposable
    {
        private readonly Recovered_KG_SocketServerAcceptor acceptor;
        private readonly NewEpollRegistry registry;
        private readonly NewOwnedEpoll actualEpoll;
        private readonly long generation;
        private readonly int thread = Environment.CurrentManagedThreadId;
        private readonly NewEpollEventProbe? probe;
        private readonly NewEpollWaitJournal wait = new();
        private readonly NewSocketSourceOutput output;
        private NewSocketSourceRow[] rows => output.Rows;
        private readonly NewBorrowedEpollEvent[] borrowed = new NewBorrowedEpollEvent[32];
        private bool ended, attempted;
        private int sourceCount { get => output.Count; set => output.Count = value; }
        private int eventStart, remaining;
        private int? sourceReturn;
        private NewEpollEventScope(Recovered_KG_SocketServerAcceptor acceptor, NewEpollRegistry registry, NewOwnedEpoll epoll, NewEpollEventProbe? probe, NewSocketSourceOutput? shared = null)
        {
            this.acceptor = acceptor; this.registry = registry; actualEpoll = epoll; generation = registry.Generation; this.probe = probe;
            output = shared ?? NewSocketSourceOutput.NewStandalone(32);
            for (int i = 0; i < borrowed.Length; i++) borrowed[i] = new NewBorrowedEpollEvent(this, i);
        }
        internal static NewEpollEventScope Acquire(Recovered_KG_SocketServerAcceptor acceptor, NewEpollEventProbe? probe)
            => AcquireCore(acceptor, probe, null);
        private static NewEpollEventScope AcquireCore(Recovered_KG_SocketServerAcceptor acceptor, NewEpollEventProbe? probe, NewSocketSourceOutput? shared)
        {
            Monitor.Enter(acceptor.gate);
            try
            {
                ObjectDisposedException.ThrowIf(acceptor.closed, acceptor);
                if (acceptor.newActiveEventScope is not null || acceptor.newActiveEpollRegistrationSessions != 0 || acceptor.newActiveAcceptBatchScope is not null)
                    throw new InvalidOperationException("One exclusive epoll scope; event reads cannot nest in batch/registration work.");
                if (acceptor.epoll is null || acceptor.epoll.IsClosed || acceptor.epoll.IsInvalid)
                    throw new InvalidOperationException("No actual owned epoll for event reading.");
                NewEpollIdentitySequence.RequireDefaultAssembly(); NewNativeEpollControl.ValidateAbi(); NewPinnedSystemLibc.EnsureEpollWaitExport();
                acceptor.newEpollRegistrations ??= new NewEpollRegistry(acceptor.epoll);
                var scope = new NewEpollEventScope(acceptor, acceptor.newEpollRegistrations, acceptor.epoll, probe, shared);
                acceptor.newActiveEventScope = scope;
                acceptor.newActiveEpollRegistrationSessions++; // Shared NEW exclusivity; this is not a registration-cleanup role.
                return scope;
            }
            catch { Monitor.Exit(acceptor.gate); throw; }
        }
        private void RequireThread()
        { if (Environment.CurrentManagedThreadId != thread) throw new InvalidOperationException("Event scope belongs to its creating thread."); }
        private void RequireActive()
        {
            RequireThread(); ObjectDisposedException.ThrowIf(ended, this);
            if (!ReferenceEquals(acceptor.newActiveEventScope, this)) throw new InvalidOperationException("Foreign event scope.");
        }
        internal int Recovered_ReadFresh(int capacity)
        {
            RequireActive();
            if (output.Origin != NewSocketCountOrigin.NewFreshZero)
                throw new InvalidOperationException("Fresh event entry cannot adopt a mixed output.");
            return Recovered_ReadAppendCore(capacity);
        }
        private int Recovered_ReadAppendCore(int capacity)
        {
            RequireActive();
            if (capacity < 1 || capacity > 32 || capacity > rows.Length) throw new ArgumentOutOfRangeException(nameof(capacity), "NEW event output capacity is1..32.");
            if (attempted) throw new InvalidOperationException("One actual wait attempt per event scope; prior prefixes are retained.");
            if (!output.CountKnown || sourceCount < 0 || sourceCount > capacity)
                throw new InvalidOperationException("Event append requires the actual established shared source count.");
            if (acceptor.field20 is not int sourceDescriptor || sourceDescriptor == -1 ||
                sourceDescriptor != checked((int)actualEpoll.DangerousGetHandle()))
                throw new InvalidOperationException("NEW actual/source epoll descriptor agreement is required, including before a full-output shortcut.");
            attempted = true;
            eventStart = sourceCount;
            remaining = capacity - sourceCount;
            if (remaining == 0) { sourceReturn = 1; return 1; } // Source full-output shortcut: no resize or wait.
            acceptor.container.NewResizeEvents(remaining, probe);
            probe?.Inject(NewEpollEventFault.AfterResize);
            probe?.Inject(NewEpollEventFault.BeforeWait);
            NewNativeEpollWait.Read(actualEpoll, acceptor.container, remaining, wait);
            if (wait.Result > remaining) throw new InvalidOperationException("NEW native-result bound violated.");
            if (wait.Result >= 0) acceptor.container.NewObserveReturnedEvents(wait.Result);
            probe?.Inject(NewEpollEventFault.AfterWaitReturned);
            if (wait.Result < 0) { sourceReturn = 0; return 0; }
            for (int i = 0; i < wait.Result; i++)
            {
                rows[sourceCount].Flags = acceptor.container.Storage[i].Events; rows[sourceCount].FlagsKnown = true; rows[sourceCount].Role = NewSocketRowRole.Event;
                probe?.Inject(NewEpollEventFault.AfterOutputFlags);
                rows[sourceCount].Key = acceptor.container.Storage[i].Key; rows[sourceCount].KeyKnown = true;
                probe?.Inject(NewEpollEventFault.AfterOutputKey);
                sourceCount++;
                probe?.Inject(NewEpollEventFault.AfterOutputCount);
            }
            probe?.Inject(NewEpollEventFault.BeforeReadReturn);
            sourceReturn = 1;
            return 1;
        }
        internal int Count { get { RequireActive(); return sourceCount; } }
        internal NewBorrowedEpollEvent GetBorrowed(int index)
        {
            RequireActive();
            if (index < eventStart || index >= sourceCount || rows[index].Role != NewSocketRowRole.Event) throw new ArgumentOutOfRangeException(nameof(index));
            return borrowed[index];
        }
        private void RequireRecord(NewBorrowedEpollEvent record, int index)
        {
            RequireActive();
            if (index < eventStart || index >= sourceCount || rows[index].Role != NewSocketRowRole.Event || !ReferenceEquals(borrowed[index], record) || !rows[index].FlagsKnown || !rows[index].KeyKnown)
                throw new InvalidOperationException("Only a fully counted record from this actual read can be borrowed.");
        }
        private NewCopiedEpollEvent CopyRaw(NewBorrowedEpollEvent record, int index)
        { RequireRecord(record, index); return new(acceptor, generation, rows[index].Flags, rows[index].Key); }
        private NewEpollEventObservation Inspect(NewBorrowedEpollEvent record, int index, out NewAsyncEventFacts facts)
        {
            RequireRecord(record, index);
            return InspectCopied(CopyRaw(record, index), out facts);
        }
        private NewEpollEventObservation InspectCopied(NewCopiedEpollEvent copied, out NewAsyncEventFacts facts)
        {
            RequireActive(); facts = default;
            if (!ReferenceEquals(copied.AcceptorIdentity, acceptor)) return NewEpollEventObservation.ForeignOwner;
            var observation = registry.NewFindInstalledEvent(actualEpoll, copied.Generation, copied.Key, out var registration);
            if (observation != NewEpollEventObservation.LiveInstalled) return observation;
            NewFormalOwnershipState? state = null;
            if (acceptor.newFormalStates is not null)
                foreach (var candidate in acceptor.newFormalStates)
                    if (candidate is not null && ReferenceEquals(candidate.Registration, registration)) { state = candidate; break; }
            if (state is null || state.Released || state.PendingFailure || state.Ownership is null ||
                !ReferenceEquals(state.Candidate, registration!.Candidate) || !ReferenceEquals(state.Ownership.BodyIdentity, registration.Body))
                return NewEpollEventObservation.WrongBinding;
            // Cleanup ownership stays permissive. This fixed live-event operation
            // adds strict post-install validation without handing out its sessions.
            acceptor.NewRequireFormalState(state); state.RequireInstalled();
            using var access = state.Candidate!.NewBorrowInstalledResources(state.Ownership);
            using var body = state.Ownership.Borrow();
            int actualDescriptor = access.NewRequireLiveEvent(state.Ownership, registration!);
            facts = body.NewInspectLiveEvent(state.Ownership, access.ActualCandidateIdentity, actualDescriptor);
            return NewEpollEventObservation.LiveInstalled;
        }
        public void Dispose()
        {
            RequireThread(); if (ended) return;
            ended = true; acceptor.newActiveEventScope = null; acceptor.newActiveEpollRegistrationSessions--; Monitor.Exit(acceptor.gate);
            // Never RetireAll, DEL, source Release or installed-owner Dispose.
        }
        internal sealed class NewBorrowedEpollEvent
        {
            private readonly NewEpollEventScope scope;
            private readonly int index;
            internal NewBorrowedEpollEvent(NewEpollEventScope scope, int index) { this.scope = scope; this.index = index; }
            internal NewCopiedEpollEvent CopyRaw() => scope.CopyRaw(this, index);
            internal NewEpollEventObservation InspectLive(out NewAsyncEventFacts facts) => scope.Inspect(this, index, out facts);
        }
        // Fixed read-only diagnostics. Neither this result nor a supplied copy
        // grants a borrowed record or exposes the actual body/cleanup authority.
        internal NewEpollEventObservation NewObserveCopiedForTest(NewCopiedEpollEvent copied) => InspectCopied(copied, out _);
        internal NewEpollEventSnapshot NewSnapshotForTest
        {
            get { RequireActive(); return new(attempted, wait.Started, wait.Returned, wait.Returned ? wait.Result : null,
                wait.Returned ? wait.Error : null, sourceCount, sourceReturn, acceptor.container.Count, acceptor.container.Capacity); }
        }
        internal NewEventSourceRow[] NewCopyRowsForTest() { RequireActive(); return rows.Select(row => row.NewEventObservation()).ToArray(); }
        internal NewNativeEpollEvent[] NewCopyScratchForTest() { RequireActive(); return acceptor.container.Storage.ToArray(); }
        internal byte[] NewCopyScratchKnownForTest() { RequireActive(); return acceptor.container.NewCopyKnownForTest(); }
    }
}

internal readonly record struct NewEpollEventSnapshot(bool Attempted, bool WaitStarted, bool WaitReturned, int? NativeResult,
    int? CapturedError, int SourceCount, int? SourceReturn, int ScratchCount, int ScratchCapacity);
internal enum NewEpollEventFault { None, BeforeScratchAllocation, AfterScratchAllocation, BeforeTailFill, AfterTailFill,
    AfterPrefixCopy, AfterScratchCommit, AfterResize, BeforeWait, AfterWaitReturned, AfterOutputFlags, AfterOutputKey,
    AfterOutputCount, BeforeReadReturn }
internal sealed class NewEpollEventProbe
{
    internal NewEpollEventFault Fault;
    internal NewNativeEpollEvent[]? NewAllocation;
    internal int InjectChecks;
    internal void Inject(NewEpollEventFault point)
    { InjectChecks++; if (Fault == point) throw new NewEpollEventInjectedException(point); }
}
internal sealed class NewEpollEventInjectedException(NewEpollEventFault point) : Exception("NEW event fault: " + point);
