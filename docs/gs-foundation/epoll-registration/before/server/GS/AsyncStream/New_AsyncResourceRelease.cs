using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.AsyncResourceRelease.Tests")]

namespace Jianxia2.Server.GS;

// NEW continuation state, never a substitute for the same body's source count.
internal enum NewAsyncReleaseProgress { None, Pending, UnInitCompleted, Completed }
internal enum NewAsyncReleaseAdmission { First, Resume, AlreadyCompleted }

internal sealed partial class KG_AsyncSocketStream
{
    internal NewAsyncReleaseProgress NewResourceRelease;
    internal int NewDecrementInitialResourceReference()
    {
        // 0x4aa15b -> 0x4a39da: decrement the actual source DWORD before zero test.
        int remaining = Interlocked.Decrement(ref Recovered_ReferenceCountAt20);
        Wrote(0x20, 4, unchecked((uint)remaining));
        return remaining;
    }
}

public sealed partial class NewUnpublishedAsyncArena
{
    internal sealed partial class NewAsyncResourceSession
    {
        private bool newReleaseCompleted;
        private object? newCompletedReleaseCandidate;
        private void RequireReleaseSession()
        {
            RequireThread(); ObjectDisposedException.ThrowIf(ended, this);
            // Completed sessions retain only identity for an idempotent NEW result.
            // No dropped body can re-enter the ordinary resource methods.
            if (!newReleaseCompleted)
            {
                if (body.NewOwnershipDropped || !ReferenceEquals(arena.RequireLive(owner), body))
                    throw new InvalidOperationException("Release requires this actual arena owner/body.");
            }
        }
        internal object NewReleaseBodyIdentity { get { RequireReleaseSession(); return body; } }
        internal NewAsyncReleaseAdmission NewAdmitResourceRelease(object candidate)
        {
            RequireReleaseSession();
            if (newReleaseCompleted)
            {
                if (!ReferenceEquals(newCompletedReleaseCandidate, candidate))
                    throw new InvalidOperationException("Foreign candidate cannot inspect this completed session.");
                return NewAsyncReleaseAdmission.AlreadyCompleted;
            }
            if (!ReferenceEquals(body.NewInitCandidateIdentity, candidate))
                throw new InvalidOperationException("Foreign candidate cannot release this actual body.");
            RequireUnInitPair(candidate);
            if (body.NewResourceRelease is NewAsyncReleaseProgress.Pending or NewAsyncReleaseProgress.UnInitCompleted)
            {
                if (body.Recovered_ReferenceCountAt20 != 0)
                    throw new InvalidOperationException("Pending cleanup must preserve the committed zero source count.");
                return NewAsyncReleaseAdmission.Resume;
            }
            if (body.Recovered_ReferenceCountAt20 != 1)
                throw new InvalidOperationException("NEW resource Release supports this caller's sole initial source reference only.");
            return NewAsyncReleaseAdmission.First;
        }
        internal void NewCommitInitialRelease()
        {
            RequireActive();
            if (body.NewResourceRelease != NewAsyncReleaseProgress.None || body.Recovered_ReferenceCountAt20 != 1)
                throw new InvalidOperationException("Only the unconsumed sole source reference may decrement.");
            // No allocation, observer callback or fault between decrement and the
            // continuation commit. Both are under the same actual arena session.
            int remaining = body.NewDecrementInitialResourceReference();
            body.NewResourceRelease = NewAsyncReleaseProgress.Pending;
            if (!KG_AsyncSocketStream.Recovered_FinalizeForPostReleaseCount(remaining))
                throw new InvalidOperationException("Initial resource reference did not reach zero.");
        }
        internal bool NewReleaseNeedsUnInit { get { RequireActive(); return body.NewResourceRelease == NewAsyncReleaseProgress.Pending; } }
        internal void NewRecordReleaseUnInitReturned()
        {
            // Fixed caller invokes this immediately after actual UnInit returns.
            // No allocation, observer or fault can intervene. It is a NEW journal.
            body.NewResourceRelease = NewAsyncReleaseProgress.UnInitCompleted;
        }
        internal void NewFinishResourceRelease()
        {
            RequireActive();
            if (body.NewResourceRelease != NewAsyncReleaseProgress.UnInitCompleted || body.Recovered_ReferenceCountAt20 != 0 ||
                body.NewResourcePhase != NewAsyncResourcePhase.Uninitialized || body.NewOwnedReceiveBuffer is not null ||
                body.Recovered_BufferAt58 is not null || body.Recovered_DataAt68 is not null || body.Recovered_DescriptorAt28 != -1 ||
                !ReferenceEquals(arena.RequireLive(owner), body))
                throw new InvalidOperationException("Only completed actual UnInit may finish zero-reference release.");
            // Source: 0x4aa65e Destructor, then deallocation at 0x13543c0.
            // NEW bookkeeping removes this exact owner and drops the managed body;
            // it does not emulate a native allocator or claim a GC collection time.
            newCompletedReleaseCandidate = body.NewInitCandidateIdentity;
            body.Recovered_Destructor();
            arena.objects.Remove(owner);
            body.NewResourceRelease = NewAsyncReleaseProgress.Completed;
            body.NewDropOwnership();
            newReleaseCompleted = true;
            unchecked { arena.destructions++; }
        }
    }
}
