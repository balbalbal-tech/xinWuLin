using System.Net;
using BodySession = Jianxia2.Server.GS.NewUnpublishedAsyncArena.NewAsyncResourceSession;
using CandidateAccess = Jianxia2.Server.GS.NewLinuxAcceptedCandidate.NewAsyncCandidateAccess;

namespace Jianxia2.Server.GS;

/// <summary>Fixed composition of source helper 0x4ab4e6 for the already-supported
/// own-loopback mode0/identify2 domain. Source returns are 1, -2 and -1. NEW
/// budget, platform, allocation and managed failures throw. Installation does
/// not implement batch acceptance, an event pump, source callbacks or authentication.</summary>
public static class NewLinuxFormalAccept
{
    public static int Recovered_AcceptOne(Recovered_KG_SocketServerAcceptor acceptor,
        out NewLinuxInstalledAsyncOwner? owner)
    {
        ArgumentNullException.ThrowIfNull(acceptor);
        return acceptor.NewAcceptFormal(out owner, null);
    }
    /// <summary>NEW explicit retry of bounded retained cleanup. Returns the number
    /// still pending, never a source accept/Release result. No raw fd is retried.</summary>
    public static int NewRetryPendingCleanup(Recovered_KG_SocketServerAcceptor acceptor)
    {
        ArgumentNullException.ThrowIfNull(acceptor);
        return acceptor.NewRetryFormalCleanup();
    }
}

public sealed partial class Recovered_KG_SocketServerAcceptor
{
    private const int NewFormalOwnerLimit = 32;
    private NewFormalOwnershipState?[]? newFormalStates;
    private NewUnpublishedAsyncArena? newFormalArena;

    private NewFormalOwnershipState NewReserveFormalState(NewFormalAcceptProbe? inspection)
    {
        newFormalStates ??= new NewFormalOwnershipState[NewFormalOwnerLimit];
        int slot = Array.IndexOf(newFormalStates, null);
        if (slot < 0) throw new InvalidOperationException("NEW formal active/pending owner budget exhausted before accept.");
        var state = new NewFormalOwnershipState(this, slot, inspection);
        newFormalStates[slot] = state;
        return state;
    }
    private void NewRequireFormalState(NewFormalOwnershipState state)
    {
        if (!ReferenceEquals(state.Acceptor, this) || state.Released || newFormalStates is null ||
            state.Slot < 0 || state.Slot >= newFormalStates.Length || !ReferenceEquals(newFormalStates[state.Slot], state))
            throw new InvalidOperationException("Foreign, released or unretained formal ownership.");
    }
    private void NewCompleteFormalState(NewFormalOwnershipState state)
    {
        // The private root and slot were checked before cleanup. No source-field
        // read or fallible diagnostic after actual Drop, and no new allocation.
        state.Released = true; state.PendingFailure = false;
        newFormalStates![state.Slot] = null;
    }
    internal int NewAcceptFormal(out NewLinuxInstalledAsyncOwner? owner, NewFormalAcceptProbe? inspection)
    {
        owner = null;
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(closed, this);
            if (field18 != 0 || field1c != 2) throw new InvalidOperationException("NEW formal helper supports source mode0/identify2 only.");
            if (newActiveEpollRegistrationSessions != 0) throw new InvalidOperationException("Formal acceptance cannot nest inside a registration session.");
            var state = NewReserveFormalState(inspection);
            if (inspection is not null) inspection.CapturedState = state;
            bool transferred = false;
            NewEpollRegistrationSession? registration = null;
            try
            {
                // Reserve the public wrapper and all failure retention before any
                // accepted resource. It has no authority and is not published yet.
                var preparedOutput = NewLinuxInstalledAsyncOwner.NewPrepare(state);
                registration = New_BorrowEpollRegistrationSession();
                while (true)
                {
                    inspection?.Inject(NewFormalAcceptFault.BeforeAccept);
                    var accepted = New_AcceptCandidate(out var candidate, out int error, inspection?.Accept);
                    inspection?.RecordAccept(accepted, error);
                    if (accepted != NewAcceptCandidateStatus.Candidate)
                    {
                        NewCompleteFormalState(state);
                        return accepted == NewAcceptCandidateStatus.WouldBlock ? -2 : -1;
                    }
                    state.Candidate = candidate!;
                    state.SourceCallerDescriptor = candidate!.NewObserveActualCallerDescriptor();
                    inspection?.AfterAccept(candidate!);
                    int setup = candidate!.New_SendMode0SetupOnce(out _, inspection?.Setup);
                    inspection?.RecordSetup(setup);
                    if (setup != 1)
                    {
                        // 0x4ab616 close, then 0x4ab622 -> 0x4ab57f. Setup0
                        // is not the outer helper return; the next accept is real.
                        candidate.Dispose(); state.SourceCallerDescriptor = -1; state.Candidate = null;
                        continue;
                    }
                    inspection?.Inject(NewFormalAcceptFault.AfterSetup);
                    newFormalArena ??= new NewUnpublishedAsyncArena(NewFormalOwnerLimit);
                    state.Arena = newFormalArena;
                    state.BodyOwner = inspection is null ? newFormalArena.NewConstruct() : newFormalArena.NewConstructForTest(inspection.Construction);
                    inspection?.Inject(NewFormalAcceptFault.AfterConstruction);
                    // Fixed lock order: acceptor -> candidate -> body -> buffer.
                    using var access = candidate.NewBorrowForAsyncResources();
                    using var stream = newFormalArena.NewBorrowForResources(state.BodyOwner);
                    state.Ownership = NewInstalledAsyncOwnership.Prepare(stream, candidate);
                    state.Registration = registration.AddUnpublished(stream, access);
                    inspection?.RecordAdd(state.Registration);
                    if (state.Registration.AddResult != 0) return -1;
                    inspection?.Inject(NewFormalAcceptFault.AfterAdd);
                    int init = inspection is null ? NewLinuxAsyncResourceCore.Recovered_Init(stream, access) :
                        NewLinuxAsyncResourceCore.NewInitForTest(stream, access, inspection.Init);
                    // Immediate, nonallocating journal before observations/faults.
                    if (init == 1) state.Kind = NewFormalCleanupKind.InitializedCallerOwned;
                    inspection?.RecordInit(init);
                    if (init != 1) return -1;
                    inspection?.Inject(NewFormalAcceptFault.AfterInit);

                    int actualDescriptor = access.NewValidateInstalledTransfer(state.Ownership, stream.ActualBodyIdentity);
                    stream.NewValidateInstalledTransfer(state.Ownership, candidate, actualDescriptor, access.Inputs);
                    if (state.SourceCallerDescriptor != actualDescriptor || state.SourceInitializedLocal)
                        throw new InvalidOperationException("Source helper local prefix differs before handoff.");
                    registration.NewValidateTransfer(state.Registration, stream, access, state.Ownership);
                    inspection?.BeforeCommit(state, stream, access, registration);
                    inspection?.Inject(NewFormalAcceptFault.BeforeCommit);

                    // JOINT COMMIT: all records and authority were reserved and
                    // validated while the actual three owners remained locked.
                    // No callbacks, probes, allocation, syscall or validation here.
                    state.SourceCallerDescriptor = -1;
                    state.SourceInitializedLocal = true;
                    stream.NewCommitInstalledTransfer(state.Ownership);
                    access.NewCommitInstalledTransfer(state.Ownership);
                    registration.NewCommitTransfer(state.Registration, state.Ownership);
                    state.Kind = NewFormalCleanupKind.Installed;
                    transferred = true;
                    owner = preparedOutput;
                    return 1;
                    // The two revoked using sessions only unlock on this thread.
                    // The registration epilogue explicitly skips all retirement.
                }
            }
            catch (Exception failure)
            { state.InitiatingFailure = failure; throw; }
            finally
            {
                // Keep the initiating error if ordinary unpublished retirement
                // itself fails, but still attempt real caller-owned cleanup.
                Exception? cleanupFailure = null;
                try { registration?.Dispose(); }
                catch (Exception failure) { cleanupFailure = failure; }
                if (!transferred && !state.Released)
                {
                    try { NewCleanupCallerState(state); }
                    catch (Exception failure) { cleanupFailure ??= failure; }
                }
                if (cleanupFailure is not null)
                {
                    state.CleanupFailure = cleanupFailure;
                    state.PendingFailure = !state.Released;
                    if (state.InitiatingFailure is null) throw cleanupFailure;
                }
            }
        }
    }

    private void NewCleanupCallerState(NewFormalOwnershipState state)
    {
        NewRequireFormalState(state);
        if (state.Kind == NewFormalCleanupKind.Installed) throw new InvalidOperationException("Installed resources require source Release.");
        // DEL is an explicit NEW policy, before the source resource cleanup.
        // If a session already retired this record, this does not repeat the fd.
        if (state.Registration is not null) state.Registration.Registry.Retire(state.Registration);
        state.Probe?.InjectCleanup(NewFormalCleanupFault.BeforeSourceCleanup);
        if (state.BodyOwner is not null)
        {
            using (var access = state.Candidate!.NewBorrowForAsyncResources())
            using (var stream = state.Arena!.NewBorrowForResources(state.BodyOwner))
            {
                if (state.Kind == NewFormalCleanupKind.InitializedCallerOwned && state.Rollback == NewFormalRollbackProgress.NotStarted)
                {
                    // NEW managed pretransfer exception policy. A finally may
                    // have changed the generic phase even when UnInit threw;
                    // only this actual return authorizes skipping it on retry.
                    if (state.Probe is null) NewLinuxAsyncResourceCore.Recovered_UnInit(stream, access);
                    else NewLinuxAsyncResourceCore.NewUnInitForTest(stream, access, state.Probe.UnInit);
                    state.Rollback = NewFormalRollbackProgress.UnInitReturned;
                    state.Probe?.RecordRollbackUnInit();
                    state.Probe?.InjectCleanup(NewFormalCleanupFault.AfterUnInit);
                }
                else if (state.Kind == NewFormalCleanupKind.CallerOwned && stream.Phase == NewAsyncResourcePhase.Attempting)
                    stream.FailInit(); // Resume only the actual acquired-buffer cleanup.
            }
            state.Probe?.InjectCleanup(NewFormalCleanupFault.BeforeDirectDestructor);
            state.BodyOwner.Dispose(); // Actual Destructor/Drop; source refcount stays1.
            state.Rollback = NewFormalRollbackProgress.DirectDestroyed;
            state.BodyOwner = null;
        }
        state.Candidate?.Dispose(); state.SourceCallerDescriptor = -1; state.Candidate = null;
        NewCompleteFormalState(state);
    }

    internal void NewReleaseInstalled(NewFormalOwnershipState state)
    {
        lock (gate)
        {
            if (!ReferenceEquals(state.Acceptor, this)) throw new InvalidOperationException("Foreign installed owner.");
            if (state.Released) return; // NEW wrapper idempotence, no freed source reads.
            NewRequireNoEventBorrow(); // NEW admission before retirement and cleanup catch.
            NewRequireFormalState(state); state.RequireInstalled();
            try
            {
                using var registration = NewBorrowInstalledRetirement(state);
                registration.NewRetireInstalled(state);
                state.Probe?.InjectCleanup(NewFormalCleanupFault.BeforeSourceCleanup);
                using var access = state.Candidate!.NewBorrowInstalledResources(state.Ownership!);
                using var stream = state.Ownership!.Borrow();
                // Unchanged core decrements the same body once, journals actual
                // UnInit completion, and resumes zero-count cleanup when required.
                _ = state.Probe is null ? NewLinuxAsyncResourceRelease.Recovered_Release(stream, access) :
                    NewLinuxAsyncResourceRelease.NewReleaseForTest(stream, access, state.Probe.Release);
                NewCompleteFormalState(state);
            }
            catch (Exception failure)
            { state.CleanupFailure = failure; state.PendingFailure = true; throw; }
        }
    }
    internal IPEndPoint NewCopyInstalledEndpoint(NewFormalOwnershipState state, bool peer)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(state.Released, state);
            NewRequireFormalState(state); state.RequireInstalled();
            return peer ? state.Candidate!.CopyPeerEndPoint() : state.Candidate!.CopyLocalEndPoint();
        }
    }
    internal int NewRetryFormalCleanup()
    {
        lock (gate)
        {
            if (newActiveEpollRegistrationSessions != 0) throw new InvalidOperationException("Cleanup retry cannot nest inside a registration session.");
            if (newFormalStates is null) return 0;
            foreach (var state in newFormalStates)
            {
                if (state is null || !state.PendingFailure) continue;
                try
                {
                    if (state.Kind == NewFormalCleanupKind.Installed) NewReleaseInstalled(state);
                    else NewCleanupCallerState(state);
                }
                catch (Exception failure) { state.CleanupFailure = failure; state.PendingFailure = true; }
            }
            int remaining = 0;
            foreach (var state in newFormalStates) if (state is not null && state.PendingFailure) remaining++;
            return remaining;
        }
    }
    internal int NewFormalOccupiedForTest
    { get { lock (gate) { int n = 0; if (newFormalStates is not null) foreach (var state in newFormalStates) if (state is not null) n++; return n; } } }
    internal NewFormalOwnershipState? NewFormalStateForTest(int slot)
    { lock (gate) return newFormalStates?[slot]; }
}

internal enum NewFormalAcceptFault { None, BeforeAccept, AfterSetup, AfterConstruction, AfterAdd, AfterInit, BeforeCommit }
internal enum NewFormalCleanupFault { None, BeforeSourceCleanup, AfterUnInit, BeforeDirectDestructor }
internal sealed class NewFormalAcceptProbe
{
    internal NewFormalAcceptFault Fault;
    internal NewFormalCleanupFault CleanupFault;
    internal readonly NewAcceptCandidateProbe Accept = new();
    internal readonly NewCandidateSetupProbe Setup = new();
    internal readonly NewUnpublishedAsyncProbe Construction = new();
    internal readonly NewAsyncResourceProbe Init = new(), UnInit = new();
    internal readonly NewAsyncReleaseProbe Release = new();
    internal int Accepts, Setups, Adds, Inits, RollbackUnInitReturns;
    internal int NativeError, LastSetup, LastInit;
    internal NewAcceptCandidateStatus LastAccept;
    internal NewEpollRegistration? LastRegistration;
    internal NewFormalOwnershipState? CapturedState;
    internal BodySession? OldBodySession;
    internal CandidateAccess? OldCandidateAccess;
    internal Recovered_KG_SocketServerAcceptor.NewEpollRegistrationSession? OldRegistrationSession;
    internal bool PauseFirstAccepted;
    internal readonly ManualResetEventSlim FirstAccepted = new(), ContinueFirst = new();
    internal NewLinuxAcceptedCandidate? FirstCandidate;
    internal void RecordAccept(NewAcceptCandidateStatus result, int error)
    { unchecked { Accepts++; } LastAccept = result; NativeError = error; }
    internal void AfterAccept(NewLinuxAcceptedCandidate candidate)
    {
        if (FirstCandidate is not null) return;
        FirstCandidate = candidate;
        if (PauseFirstAccepted) { FirstAccepted.Set(); if (!ContinueFirst.Wait(TimeSpan.FromSeconds(10))) throw new TimeoutException("NEW fixed first-accept observation barrier"); }
    }
    internal void RecordSetup(int result) { unchecked { Setups++; } LastSetup = result; }
    internal void RecordAdd(NewEpollRegistration record) { unchecked { Adds++; } LastRegistration = record; }
    internal void RecordInit(int result) { unchecked { Inits++; } LastInit = result; }
    internal void RecordRollbackUnInit() { unchecked { RollbackUnInitReturns++; } }
    internal void BeforeCommit(NewFormalOwnershipState state, BodySession body, CandidateAccess candidate,
        Recovered_KG_SocketServerAcceptor.NewEpollRegistrationSession registration)
    { CapturedState = state; OldBodySession = body; OldCandidateAccess = candidate; OldRegistrationSession = registration; }
    internal void Inject(NewFormalAcceptFault point)
    { if (Fault == point) throw new NewFormalInjectedException("accept " + point); }
    internal void InjectCleanup(NewFormalCleanupFault point)
    { if (CleanupFault == point) throw new NewFormalInjectedException("cleanup " + point); }
}
internal sealed class NewFormalInjectedException(string point) : Exception("NEW formal fault: " + point);
