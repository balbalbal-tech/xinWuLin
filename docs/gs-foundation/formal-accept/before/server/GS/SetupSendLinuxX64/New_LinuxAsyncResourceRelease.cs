using System.Runtime.CompilerServices;
using Session = Jianxia2.Server.GS.NewUnpublishedAsyncArena.NewAsyncResourceSession;
using Access = Jianxia2.Server.GS.NewLinuxAcceptedCandidate.NewAsyncCandidateAccess;
[assembly: InternalsVisibleTo("GsFoundation.AsyncResourceRelease.Tests")]

namespace Jianxia2.Server.GS;

internal enum NewAsyncResourceReleaseStatus { Released, CleanupResumed, AlreadyReleased }
internal readonly record struct NewAsyncResourceReleaseResult(NewAsyncResourceReleaseStatus Status, int? SourceReturn);

// Internal resource lifetime only. No formal accept, registration or installed
// public owner can be obtained through this isolated Init/Release fixture core.
internal static class NewLinuxAsyncResourceRelease
{
    internal static NewAsyncResourceReleaseResult Recovered_Release(Session stream, Access accepted)
        => Release(stream, accepted, null);
    private static NewAsyncResourceReleaseResult Release(Session stream, Access accepted, NewAsyncReleaseProbe? probe)
    {
        ArgumentNullException.ThrowIfNull(stream); ArgumentNullException.ThrowIfNull(accepted);
        // Both real sessions and both directions of pairing precede any count
        // change, source store, buffer Release or descriptor retirement.
        accepted.RequirePair(stream.NewReleaseBodyIdentity);
        var admission = stream.NewAdmitResourceRelease(accepted.ActualCandidateIdentity);
        if (admission == NewAsyncReleaseAdmission.AlreadyCompleted)
            return new(NewAsyncResourceReleaseStatus.AlreadyReleased, null);
        Inject(probe, NewAsyncReleaseFault.BeforeCommit);
        if (admission == NewAsyncReleaseAdmission.First)
        {
            stream.NewCommitInitialRelease();
            probe?.RecordDecrement();
        }
        Inject(probe, NewAsyncReleaseFault.AfterCommit);
        if (stream.NewReleaseNeedsUnInit)
        {
            NewLinuxAsyncResourceCore.Recovered_UnInit(stream, accepted);
            stream.NewRecordReleaseUnInitReturned();
            probe?.RecordUnInit();
        }
        Inject(probe, NewAsyncReleaseFault.AfterUnInit);
        stream.NewFinishResourceRelease();
        probe?.RecordCompletion();
        return new(admission == NewAsyncReleaseAdmission.First ? NewAsyncResourceReleaseStatus.Released :
            NewAsyncResourceReleaseStatus.CleanupResumed, admission == NewAsyncReleaseAdmission.First ? 0 : null);
        // An exception deliberately keeps the committed source prefix and actual
        // owner. A later matched call resumes cleanup without another decrement.
    }
    private static void Inject(NewAsyncReleaseProbe? probe, NewAsyncReleaseFault boundary)
    { if (probe?.Fault == boundary) throw new NewAsyncReleaseInjectedException(boundary); }
    internal static NewAsyncResourceReleaseResult NewReleaseForTest(Session stream, Access accepted, NewAsyncReleaseProbe probe)
        => Release(stream, accepted, probe);
}
internal enum NewAsyncReleaseFault { None, BeforeCommit, AfterCommit, AfterUnInit }
internal sealed class NewAsyncReleaseProbe
{
    internal NewAsyncReleaseFault Fault;
    internal int Decrements, UnInitReturns, Completions;
    internal void RecordDecrement() { unchecked { Decrements++; } }
    internal void RecordUnInit() { unchecked { UnInitReturns++; } }
    internal void RecordCompletion() { unchecked { Completions++; } }
}
internal sealed class NewAsyncReleaseInjectedException(NewAsyncReleaseFault fault) : Exception("NEW Async release fault: " + fault);
