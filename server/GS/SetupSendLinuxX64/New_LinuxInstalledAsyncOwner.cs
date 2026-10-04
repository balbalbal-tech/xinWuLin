using System.Net;
using System.Runtime.CompilerServices;
using BodySession = Jianxia2.Server.GS.NewUnpublishedAsyncArena.NewAsyncResourceSession;
using CandidateAccess = Jianxia2.Server.GS.NewLinuxAcceptedCandidate.NewAsyncCandidateAccess;

[assembly: InternalsVisibleTo("GsFoundation.FormalAccept.Tests")]

namespace Jianxia2.Server.GS;

/// <summary>NEW explicit ownership returned only after real ADD and same-body Init.
/// Dispose consumes the actual initial source reference through Release to zero.
/// This API supplies no event reader, data callbacks, authentication or readiness.
/// Dispose is required; an interrupted cleanup remains bounded and retryable.</summary>
public sealed partial class NewLinuxInstalledAsyncOwner : IDisposable
{
    private readonly NewFormalOwnershipState state;
    private NewLinuxInstalledAsyncOwner(NewFormalOwnershipState state) => this.state = state;
    internal static NewLinuxInstalledAsyncOwner NewPrepare(NewFormalOwnershipState state) => new(state);
    public IPEndPoint CopyLocalEndPoint() => state.Acceptor.NewCopyInstalledEndpoint(state, false);
    public IPEndPoint CopyPeerEndPoint() => state.Acceptor.NewCopyInstalledEndpoint(state, true);
    public void Dispose() => state.Acceptor.NewReleaseInstalled(state);
    internal NewFormalOwnershipState NewStateForTest => state;
    // No finalizer or background source-lifecycle execution.
}

internal enum NewFormalCleanupKind { CallerOwned, InitializedCallerOwned, Installed }
internal enum NewFormalRollbackProgress { NotStarted, UnInitReturned, DirectDestroyed }

// Reserved before acquisition. All failure fields are simple stores into this
// bounded record. It never points to the public wrapper and never allocates logs.
internal sealed class NewFormalOwnershipState
{
    internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
    internal readonly int Slot;
    internal readonly NewFormalAcceptProbe? Probe;
    internal NewLinuxAcceptedCandidate? Candidate;
    internal NewUnpublishedAsyncArena? Arena;
    internal NewUnpublishedAsyncObject? BodyOwner;
    internal NewInstalledAsyncOwnership? Ownership;
    internal NewEpollRegistration? Registration;
    internal NewFormalCleanupKind Kind;
    internal NewFormalRollbackProgress Rollback;
    // Source helper locals are observations only, never closing authority.
    internal int SourceCallerDescriptor = -1;
    internal bool SourceInitializedLocal;
    internal bool PendingFailure, Released;
    internal Exception? InitiatingFailure, CleanupFailure;
    internal NewFormalOwnershipState(Recovered_KG_SocketServerAcceptor acceptor, int slot, NewFormalAcceptProbe? probe)
    { Acceptor = acceptor; Slot = slot; Probe = probe; }
    internal void RequireInstalled()
    {
        if (Released || Kind != NewFormalCleanupKind.Installed || Ownership is null || !Ownership.Committed ||
            Candidate is null || BodyOwner is null || Registration is null ||
            !ReferenceEquals(Ownership.CandidateIdentity, Candidate) || !ReferenceEquals(Ownership.PreviousOwner, BodyOwner) ||
            !ReferenceEquals(Registration.InstalledBindingIdentity, Ownership.BindingIdentity))
            throw new InvalidOperationException("No matching actual installed ownership.");
    }
}

public sealed partial class NewLinuxAcceptedCandidate
{
    private NewInstalledAsyncOwnership? newInstalledOwnership;
    internal int NewObserveActualCallerDescriptor()
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(closed || handle.IsClosed, this);
            return checked((int)handle.DangerousGetHandle());
        }
    }
    internal NewAsyncCandidateAccess NewBorrowInstalledResources(NewInstalledAsyncOwnership authority)
        => NewAsyncCandidateAccess.Acquire(this, authority);
    internal sealed partial class NewAsyncCandidateAccess
    {
        private bool newTransferredAway;
        private static void NewRequireInstalledOwnership(NewLinuxAcceptedCandidate candidate, NewInstalledAsyncOwnership? authority)
        {
            if (candidate.newInstalledOwnership is null)
            {
                if (authority is not null) throw new InvalidOperationException("Candidate has no installed authority.");
                return;
            }
            if (authority is null || !authority.Committed || !ReferenceEquals(candidate.newInstalledOwnership, authority) ||
                !ReferenceEquals(authority.CandidateIdentity, candidate) ||
                !ReferenceEquals(authority.BodyIdentity, candidate.newAsyncBodyIdentity))
                throw new InvalidOperationException("The old candidate owner cannot borrow transferred resources.");
        }
        internal int NewValidateInstalledTransfer(NewInstalledAsyncOwnership authority, object actualBody)
        {
            RequireActive();
            if (candidate.closed || candidate.handle.IsClosed || candidate.handle.IsInvalid || authority.Committed ||
                candidate.newInstalledOwnership is not null || !ReferenceEquals(authority.CandidateIdentity, candidate) ||
                !ReferenceEquals(authority.BodyIdentity, actualBody) || !ReferenceEquals(candidate.newAsyncBodyIdentity, actualBody) ||
                candidate.newSetupResult != 1 || !candidate.newSetupAttempted)
                throw new InvalidOperationException("Transfer requires the actual live candidate with setup and matching Init.");
            // The candidate gate excludes Dispose. No DangerousAddRef spans cleanup.
            return checked((int)candidate.handle.DangerousGetHandle());
        }
        internal void NewCommitInstalledTransfer(NewInstalledAsyncOwnership authority)
        { candidate.newInstalledOwnership = authority; newTransferredAway = true; }
    }
}

public sealed partial class Recovered_KG_SocketServerAcceptor
{
    private NewEpollRegistrationSession NewBorrowInstalledRetirement(NewFormalOwnershipState state)
        => NewEpollRegistrationSession.NewAcquireCleanup(this, state);

    internal sealed partial class NewEpollRegistrationSession
    {
        private NewFormalOwnershipState? newCleanupState;
        private bool newPublicationCommitted;
        private void NewRequireAdmissionRole()
        { if (newCleanupState is not null) throw new InvalidOperationException("Installed cleanup cannot admit registrations."); }
        internal static NewEpollRegistrationSession NewAcquireCleanup(Recovered_KG_SocketServerAcceptor acceptor, NewFormalOwnershipState state)
        {
            Monitor.Enter(acceptor.gate);
            try
            {
                acceptor.NewRequireFormalState(state); state.RequireInstalled();
                if (acceptor.newActiveEpollRegistrationSessions != 0)
                    throw new InvalidOperationException("Only one synchronous registration or installed cleanup session.");
                var registry = acceptor.newEpollRegistrations;
                if (registry is null || !ReferenceEquals(state.Registration!.Registry, registry))
                    throw new InvalidOperationException("Installed cleanup belongs to another epoll owner.");
                // A closed acceptor remains valid for its exact retained owner.
                // No ordinary admission, export preflight, fd reopen or new key.
                var result = new NewEpollRegistrationSession(acceptor, registry, null) { newCleanupState = state };
                acceptor.newActiveEpollRegistrationSessions++;
                return result;
            }
            catch { Monitor.Exit(acceptor.gate); throw; }
        }
        internal void NewValidateTransfer(NewEpollRegistration record, BodySession body, CandidateAccess candidate,
            NewInstalledAsyncOwnership authority)
        {
            RequireActive(); NewRequireAdmissionRole(); registry.RequireOwned(record);
            if (record.State != NewEpollRegistrationState.AddedUnpublished || !record.AddReturned || record.AddResult != 0 ||
                record.InstalledBindingIdentity is not null || authority.Committed ||
                !ReferenceEquals(record.Body, body.ActualBodyIdentity) || !ReferenceEquals(record.Candidate, candidate.ActualCandidateIdentity) ||
                !ReferenceEquals(authority.BodyIdentity, record.Body) || !ReferenceEquals(authority.CandidateIdentity, record.Candidate) ||
                !candidate.NewEpollBindingIsLive(record))
                throw new InvalidOperationException("Transfer requires one actual ADD, body, candidate and epoll generation.");
        }
        // The session is exclusive and all validation has completed. Its using
        // epilogue now only unlocks: it cannot scan records, DEL or throw a probe.
        internal void NewCommitTransfer(NewEpollRegistration record, NewInstalledAsyncOwnership authority)
        {
            record.InstalledBindingIdentity = authority.BindingIdentity;
            record.State = NewEpollRegistrationState.Installed;
            newPublicationCommitted = true;
        }
        internal void NewRetireInstalled(NewFormalOwnershipState state)
        {
            RequireActive();
            if (!ReferenceEquals(newCleanupState, state)) throw new InvalidOperationException("Foreign installed cleanup authority.");
            state.RequireInstalled(); registry.RequireOwned(state.Registration!);
            // Shutdown may already have invalidated the key. Retire then returns
            // without DEL against any closed or reused integer; diagnostics remain.
            registry.Retire(state.Registration!);
        }
    }
}
