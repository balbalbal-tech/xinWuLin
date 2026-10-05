using NewAsyncResourceSession = Jianxia2.Server.GS.NewUnpublishedAsyncArena.NewAsyncResourceSession;
using NewAsyncCandidateAccess = Jianxia2.Server.GS.NewLinuxAcceptedCandidate.NewAsyncCandidateAccess;

namespace Jianxia2.Server.GS;

// Internal implementation of the Init/UnInit resource functions, exercised by
// explicitly isolated own-loopback fixtures. This is not a production accept
// route: the formal caller must still perform a real epoll ADD before Init.
internal static class NewLinuxAsyncResourceCore
{
    internal static int Recovered_Init(NewAsyncResourceSession stream, NewAsyncCandidateAccess accepted)
        => Init(stream, accepted, null);
    internal static int Recovered_UnInit(NewAsyncResourceSession stream, NewAsyncCandidateAccess accepted)
        => UnInit(stream, accepted, null);
    private static int Init(NewAsyncResourceSession stream, NewAsyncCandidateAccess accepted, NewAsyncResourceProbe? probe)
    {
        ArgumentNullException.ThrowIfNull(stream); ArgumentNullException.ThrowIfNull(accepted);
        // Pure admission before any source store, pairing, buffer allocation or syscall.
        stream.RequireFresh(); accepted.RequireCanPair(stream.ActualBodyIdentity);
        var input = accepted.Inputs;
        NewPinnedSystemLibc.EnsureAsyncResourceExports(); NewOriginalSymbolIdentity.Preflight();
        Inject(probe, NewAsyncResourceFault.BeforeAdmission);
        accepted.CommitPair(stream.ActualBodyIdentity);
        stream.BeginInit(accepted.ActualCandidateIdentity, input);
        try
        {
            Inject(probe, NewAsyncResourceFault.AfterSourcePrefix);
            var nonblock = accepted.SetNonBlocking(); probe?.Record(nonblock);
            if (nonblock.SourceReturn == 0) { stream.FailInit(); return 0; }
            Inject(probe, NewAsyncResourceFault.AfterNonblocking);
            stream.AllocateBuffer(input.ReceiveBytes);
            Inject(probe, NewAsyncResourceFault.AfterBuffer);
            stream.ReadAndStoreSize();
            Inject(probe, NewAsyncResourceFault.AfterSize);
            stream.ReadAndStoreData();
            Inject(probe, NewAsyncResourceFault.AfterData);
            stream.StoreSymbols();
            Inject(probe, NewAsyncResourceFault.AfterSymbols);
            var option = accepted.SetSendBuffer(); probe?.Record(option);
            if (option.Result == -1) { stream.FailInit(); return 0; }
            Inject(probe, NewAsyncResourceFault.AfterSendBuffer);
            // Final source stores and completion bookkeeping are nonthrowing;
            // there is no injected callback/allocation between these stores.
            stream.CommitInit(option.Descriptor);
            return 1;
        }
        catch
        {
            stream.FailInit();
            throw; // NEW managed failures are never fabricated source return0.
        }
    }
    private static int UnInit(NewAsyncResourceSession stream, NewAsyncCandidateAccess accepted, NewAsyncResourceProbe? probe)
    {
        ArgumentNullException.ThrowIfNull(stream); ArgumentNullException.ThrowIfNull(accepted);
        // Both actual identities must match before the first write or Release.
        stream.RequireUnInitPair(accepted.ActualCandidateIdentity);
        accepted.RequirePair(stream.ActualBodyIdentity);
        Inject(probe, NewAsyncResourceFault.BeforeUnInit);
        stream.BeginUnInit(accepted.ActualCandidateIdentity);
        Inject(probe, NewAsyncResourceFault.AfterBufferRelease);
        bool hadDescriptor = stream.SourceDescriptor != -1;
        if (hadDescriptor)
        {
            Inject(probe, NewAsyncResourceFault.BeforeOwnedClose);
            try { accepted.CloseMatchedOwner(stream.ActualBodyIdentity); }
            finally
            {
                // A source scalar never closes anything. Only the matching actual
                // owner's retirement permits the corresponding reset store.
                if (accepted.ActualOwnerRetired) stream.FinishUnInit(true);
            }
        }
        else stream.FinishUnInit(false);
        return 1;
    }
    private static void Inject(NewAsyncResourceProbe? probe, NewAsyncResourceFault fault)
    { if (probe?.Fault == fault) throw new NewAsyncResourceInjectedException(fault); }
    internal static int NewInitForTest(NewAsyncResourceSession stream, NewAsyncCandidateAccess accepted, NewAsyncResourceProbe probe)
        => Init(stream, accepted, probe);
    internal static int NewUnInitForTest(NewAsyncResourceSession stream, NewAsyncCandidateAccess accepted, NewAsyncResourceProbe probe)
        => UnInit(stream, accepted, probe);
}
internal enum NewAsyncResourceFault { None, BeforeAdmission, AfterSourcePrefix, AfterNonblocking, AfterBuffer, AfterSize, AfterData, AfterSymbols, AfterSendBuffer, BeforeUnInit, AfterBufferRelease, BeforeOwnedClose }
internal sealed class NewAsyncResourceProbe
{
    internal NewAsyncResourceFault Fault;
    internal NewAsyncNonblockResult? Nonblock;
    internal NewAsyncOptionResult? SendBuffer;
    internal int NonblockCalls, SendBufferCalls;
    internal void Record(NewAsyncNonblockResult value) { Nonblock = value; unchecked { NonblockCalls++; } }
    internal void Record(NewAsyncOptionResult value) { SendBuffer = value; unchecked { SendBufferCalls++; } }
}
internal sealed class NewAsyncResourceInjectedException(NewAsyncResourceFault fault) : Exception("NEW Async resource fault: " + fault);
