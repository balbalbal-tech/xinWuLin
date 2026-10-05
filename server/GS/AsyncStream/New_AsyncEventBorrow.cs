using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.EpollEvents.Tests")]

namespace Jianxia2.Server.GS;

// Scalar observations only. No body, allocator, data Span, source reference or
// installed cleanup capability leaves the actual private resource session.
internal readonly record struct NewAsyncEventFacts(uint ReceiveBufferSize, uint Consumed,
    uint Received, uint? SourceValue98);

public sealed partial class NewUnpublishedAsyncArena
{
    internal sealed partial class NewAsyncResourceSession
    {
        internal NewAsyncEventFacts NewInspectLiveEvent(NewInstalledAsyncOwnership authority,
            object actualCandidate, int actualDescriptor)
        {
            RequireActive();
            if (!authority.Committed || !ReferenceEquals(body.NewInstalledOwnership, authority) ||
                !ReferenceEquals(authority.Arena, arena) || !ReferenceEquals(authority.PreviousOwner, owner) ||
                !ReferenceEquals(authority.BodyIdentity, body) || !ReferenceEquals(arena.RequireLive(owner), body) ||
                !ReferenceEquals(authority.CandidateIdentity, actualCandidate) ||
                !ReferenceEquals(body.NewInitCandidateIdentity, actualCandidate) ||
                body.NewResourcePhase != NewAsyncResourcePhase.Initialized ||
                body.NewResourceRelease != NewAsyncReleaseProgress.None || body.Recovered_ReferenceCountAt20 != 1 ||
                actualDescriptor == -1 || body.Recovered_DescriptorAt28 != actualDescriptor ||
                body.NewOwnedReceiveBuffer is null || !ReferenceEquals(body.Recovered_BufferAt58, body.NewOwnedReceiveBuffer) ||
                body.Recovered_DataAt68 is null || body.m_uRecvBufferSize != buffers.Recovered_GetSize(body.NewOwnedReceiveBuffer) ||
                !ReferenceEquals(body.Recovered_DataAt68, buffers.NewGetDataIdentity(body.NewOwnedReceiveBuffer)))
                throw new InvalidOperationException("Event access requires the same live installed body and actual resources.");
            return new(body.m_uRecvBufferSize, body.Recovered_ConsumedAt70, body.Recovered_ReceivedAt74, body.Recovered_ValueAt98);
        }
    }
}
