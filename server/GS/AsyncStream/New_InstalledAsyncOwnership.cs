using System.Runtime.CompilerServices;
using Session = Jianxia2.Server.GS.NewUnpublishedAsyncArena.NewAsyncResourceSession;

[assembly: InternalsVisibleTo("GsFoundation.FormalAccept.Tests")]

namespace Jianxia2.Server.GS;

// NEW one-way authority for the same actual arena member. This record owns the
// sole original reference after transfer; event records do not add references.
// Its inert binding identity never points back to the public installed wrapper.
internal sealed class NewInstalledAsyncOwnership
{
    internal readonly NewUnpublishedAsyncArena Arena;
    internal readonly NewUnpublishedAsyncObject PreviousOwner;
    internal readonly object BodyIdentity, CandidateIdentity;
    internal readonly object BindingIdentity = new();
    internal bool Committed { get; private set; }
    private NewInstalledAsyncOwnership(NewUnpublishedAsyncArena arena, NewUnpublishedAsyncObject owner,
        object body, object candidate)
    { Arena = arena; PreviousOwner = owner; BodyIdentity = body; CandidateIdentity = candidate; }
    internal static NewInstalledAsyncOwnership Prepare(Session actualSession, object candidate)
        => actualSession.NewPrepareInstalledOwnership(candidate);
    internal static NewInstalledAsyncOwnership NewCreateFromActualSession(NewUnpublishedAsyncArena arena,
        NewUnpublishedAsyncObject owner, object body, object candidate) => new(arena, owner, body, candidate);
    internal Session Borrow()
    {
        if (!Committed) throw new InvalidOperationException("Installed ownership was not committed.");
        return Session.Acquire(Arena, PreviousOwner, this);
    }
    internal void NewCommit() => Committed = true;
}

internal sealed partial class KG_AsyncSocketStream
{
    internal NewInstalledAsyncOwnership? NewInstalledOwnership;
}

public sealed partial class NewUnpublishedAsyncArena
{
    internal sealed partial class NewAsyncResourceSession
    {
        private bool newTransferredAway;
        private void NewRequireCreatingThread()
        { if (Environment.CurrentManagedThreadId != threadId) throw new InvalidOperationException("Resource session belongs to its creating thread."); }
        private static void NewRequireOwnership(KG_AsyncSocketStream body, NewUnpublishedAsyncArena arena,
            NewUnpublishedAsyncObject owner, NewInstalledAsyncOwnership? authority)
        {
            if (body.NewInstalledOwnership is null)
            {
                if (authority is not null) throw new InvalidOperationException("This body has no installed authority.");
                return;
            }
            if (authority is null || !authority.Committed || !ReferenceEquals(body.NewInstalledOwnership, authority) ||
                !ReferenceEquals(authority.Arena, arena) || !ReferenceEquals(authority.PreviousOwner, owner) ||
                !ReferenceEquals(authority.BodyIdentity, body))
                throw new InvalidOperationException("The old owner cannot borrow a transferred body.");
        }
        internal NewInstalledAsyncOwnership NewPrepareInstalledOwnership(object candidate)
        {
            RequireFresh(); ArgumentNullException.ThrowIfNull(candidate);
            return NewInstalledAsyncOwnership.NewCreateFromActualSession(arena, owner, body, candidate);
        }
        internal void NewValidateInstalledTransfer(NewInstalledAsyncOwnership authority, object candidate, int descriptor, NewAsyncInitInputs input)
        {
            RequireActive();
            if (authority.Committed || body.NewInstalledOwnership is not null ||
                !ReferenceEquals(authority.Arena, arena) || !ReferenceEquals(authority.PreviousOwner, owner) ||
                !ReferenceEquals(authority.BodyIdentity, body) || !ReferenceEquals(authority.CandidateIdentity, candidate) ||
                !ReferenceEquals(body.NewInitCandidateIdentity, candidate) || !ReferenceEquals(arena.RequireLive(owner), body) ||
                body.NewResourcePhase != NewAsyncResourcePhase.Initialized || body.NewResourceRelease != NewAsyncReleaseProgress.None ||
                body.Recovered_ReferenceCountAt20 != 1 || body.NewOwnedReceiveBuffer is null ||
                !ReferenceEquals(body.Recovered_BufferAt58, body.NewOwnedReceiveBuffer) || body.Recovered_DataAt68 is null ||
                body.Recovered_DescriptorAt28 != descriptor || descriptor == -1 || body.Recovered_ValueAt98 != 0 ||
                body.Recovered_PeerLowAt40 != input.PeerLow || body.Recovered_PeerHighAt48 != input.PeerHigh ||
                body.Recovered_ValueAt30 != -1 || body.Recovered_ValueAt38 != -1 ||
                body.Recovered_ConsumedAt70 != 0 || body.Recovered_ReceivedAt74 != 0 ||
                body.Recovered_TransformOutStateAt78 != input.Outgoing || body.Recovered_TransformInStateAt7c != input.Incoming ||
                body.Recovered_IdentifyOutStateAt18 != input.Outgoing || body.Recovered_IdentifyInStateAt1c != input.Incoming ||
                body.m_uRecvBufferSize != buffers.Recovered_GetSize(body.NewOwnedReceiveBuffer) ||
                !ReferenceEquals(body.Recovered_DataAt68, buffers.NewGetDataIdentity(body.NewOwnedReceiveBuffer)) ||
                input.Mode != 0 || input.Identify != 2 ||
                !ReferenceEquals(body.Recovered_TransformOutAt80, NewOriginalSymbolIdentity.Encode) ||
                !ReferenceEquals(body.Recovered_TransformInAt88, NewOriginalSymbolIdentity.Decode) ||
                body.Recovered_IdentifyOutAt08 is not null || !ReferenceEquals(body.Recovered_IdentifyInAt10, NewOriginalSymbolIdentity.Verify))
                throw new InvalidOperationException("Transfer requires this actual initialized body, candidate, resource and source prefix.");
        }
        // All ownership checks and allocation finish before the fixed joint tail.
        // Keep the arena entry for actual Release; revoke only the old authority.
        internal void NewCommitInstalledTransfer(NewInstalledAsyncOwnership authority)
        {
            body.NewInstalledOwnership = authority;
            authority.NewCommit();
            newTransferredAway = true;
        }
    }
}
