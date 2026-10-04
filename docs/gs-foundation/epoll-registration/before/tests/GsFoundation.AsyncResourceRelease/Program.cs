using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS;
using Core = Jianxia2.Server.GS.NewLinuxAsyncResourceCore;
using Release = Jianxia2.Server.GS.NewLinuxAsyncResourceRelease;

internal static class Program
{
    private static int checks, scenarios, candidates;
    private static void Check(bool yes, string why) { Interlocked.Increment(ref checks); if (!yes) throw new Exception(why); }
    private static void Throws<T>(Action f, string why) where T : Exception
    { try { f(); } catch (T) { Check(true, why); return; } throw new Exception("Expected " + typeof(T).Name + ": " + why); }
    private static void Run(string name, Action f) { f(); scenarios++; Console.WriteLine("PASS " + name); }
    [DllImport("libc.so.6", EntryPoint = "fcntl", SetLastError = true)]
    private static extern int Fcntl(int fd, int command, int value);
    private sealed class Pair : IDisposable
    {
        internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
        internal readonly Socket Client;
        internal readonly NewLinuxAcceptedCandidate Candidate;
        internal readonly NewAcceptCandidateProbe Probe = new();
        internal readonly int Fd;
        internal Pair()
        {
            Check(Recovered_KG_SocketServerAcceptor.Recovered_Init("127.0.0.1", 0, 8, 8192, 1048576, 0, 2, out var a) == 1, "own listener startup");
            Acceptor = a!;
            Client = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { ReceiveTimeout = 5000 };
            Client.Connect(Acceptor.New_CopyLocalEndPoint());
            Check(Acceptor.New_AcceptCandidate(out var c, out int error, Probe) == NewAcceptCandidateStatus.Candidate && error == 0, "native own accepted candidate");
            Candidate = c!; Fd = checked((int)Probe.AcceptedHandle!.DangerousGetHandle()); candidates++;
            Check(NewLinuxCandidateMode0Setup.SendOnce(Candidate, out _) == 1, "actual fixed setup");
            byte[] wire = new byte[44]; int n = 0;
            while (n < wire.Length) { int got = Client.Receive(wire.AsSpan(n)); if (got == 0) throw new Exception("early EOF"); n += got; }
            Check(wire[0] == 44 && wire[1] == 0, "own client read actual envelope");
        }
        public void Dispose() { Candidate.Dispose(); Client.Dispose(); Acceptor.Dispose(); }
    }
    private static void Normal()
    {
        using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(1);
        var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p); var body = p.Source.Captured!;
        using (var access = pair.Candidate.NewBorrowForAsyncResources())
        using (var session = arena.NewBorrowForResources(owner))
        {
            Check(Core.Recovered_Init(session, access) == 1, "actual Init");
            Check(body.Recovered_ReferenceCountAt20 == 1 && session.NewBufferUsageForTest == new Recovered_KgBufferUsage(1, 1, 8200), "same body initial reference and actual allocation");
            var r = new NewAsyncReleaseProbe();
            Check(Release.NewReleaseForTest(session, access, r) == new NewAsyncResourceReleaseResult(NewAsyncResourceReleaseStatus.Released, 0), "source first Release returns0");
            Check(body.Recovered_ReferenceCountAt20 == 0 && body.NewOwnershipDropped && body.NewResourceRelease == NewAsyncReleaseProgress.Completed, "actual count then drop");
            Check(body.Recovered_DescriptorAt28 == -1 && body.Recovered_BufferAt58 is null && body.Recovered_DataAt68 is null && body.Recovered_ValueAt98 == 0, "actual source UnInit prefix");
            Check(body.NewCopyKnownness().Sum(x => x) == 148 && body.Recovered_SourceVtableAt00 == 0x1c20790, "source vptr restoration and knownness");
            Check(arena.NewLiveObjects == 0 && pair.Probe.DisposeTransitions == 1 && pair.Probe.HandleClosed && Fcntl(pair.Fd, 1, 0) == -1, "same body removed, matching handle retired once");
            Check(r.Decrements == 1 && r.UnInitReturns == 1 && r.Completions == 1, "real fixed counters");
            var writes = p.Source.Writes.Take(p.Source.Count).ToArray();
            Check(writes.Length == 64 && !p.Source.Overflowed, "complete normal store sequence fits fixed witness");
            Check(writes[46] == new NewSourceStoreWitness(0x20, 4, 0) && writes[^2] == new NewSourceStoreWitness(0, 8, 0x1c20790) && writes[^1].Offset == -2, "decrement precedes UnInit, destructor precedes NEW Drop");
            Check(Release.NewReleaseForTest(session, access, r) == new NewAsyncResourceReleaseResult(NewAsyncResourceReleaseStatus.AlreadyReleased, null), "same still-valid private session reads only completion metadata");
            Check(r.Decrements == 1 && r.UnInitReturns == 1 && r.Completions == 1 && pair.Probe.DisposeTransitions == 1, "repeat no second source operation");
            Throws<ObjectDisposedException>(() => _ = session.NewSnapshotForTest, "ordinary resource read cannot access dropped body");
        }
        Throws<ObjectDisposedException>(() => arena.NewBorrowForResources(owner), "new borrow cannot revive released owner");
        Check(arena.NewDiscard(owner) == NewUnpublishedAsyncDiscardStatus.AlreadyDiscarded, "old public owner idempotent after removal");
        // Actual body and allocation budgets are returned, without resurrecting old identity.
        var replacement = arena.NewConstruct(); Check(arena.NewLiveObjects == 1, "object budget returned");
        using (var freshSession = arena.NewBorrowForResources(replacement))
            Check(freshSession.NewBufferUsageForTest == new Recovered_KgBufferUsage(0, 0, 0), "same actual allocator has returned all buffer and backing budget");
        replacement.Dispose();
    }
    private static void Admission()
    {
        using var pair = new Pair(); using var foreign = new Pair(); using var arena = new NewUnpublishedAsyncArena();
        var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p); var body = p.Source.Captured!;
        using var access = pair.Candidate.NewBorrowForAsyncResources(); using var other = foreign.Candidate.NewBorrowForAsyncResources();
        using var session = arena.NewBorrowForResources(owner);
        Throws<InvalidOperationException>(() => Release.Recovered_Release(session, access), "uninitialized source reference not admitted");
        Check(Core.Recovered_Init(session, access) == 1, "actual Init");
        int writes = p.Source.Count;
        Throws<InvalidOperationException>(() => Release.Recovered_Release(session, other), "foreign actual candidate rejected before decrement");
        Check(p.Source.Count == writes && body.Recovered_ReferenceCountAt20 == 1 && pair.Probe.DisposeTransitions == 0 && foreign.Probe.DisposeTransitions == 0, "foreign admission leaves both owners intact");
        foreach (int unsupported in new[] { -1, 0, 2 })
        {
            // Labelled internal invariant-corruption model, never a production setter.
            body.Recovered_ReferenceCountAt20 = unsupported;
            Throws<InvalidOperationException>(() => Release.Recovered_Release(session, access), "unsupported non1 source count with no committed continuation");
            Check(body.Recovered_ReferenceCountAt20 == unsupported && p.Source.Count == writes, "count refusal has no writes");
        }
        body.Recovered_ReferenceCountAt20 = 1;
        Check(Release.Recovered_Release(session, access).SourceReturn == 0, "supported actual sole reference released");
        Throws<InvalidOperationException>(() => Release.Recovered_Release(session, other), "foreign cannot inspect completed metadata");
    }
    private static void FaultPrefixes()
    {
        foreach (var fault in new[] { NewAsyncReleaseFault.BeforeCommit, NewAsyncReleaseFault.AfterCommit, NewAsyncReleaseFault.AfterUnInit })
        {
            using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(1); var p = new NewUnpublishedAsyncProbe();
            var owner = arena.NewConstructForTest(p); var body = p.Source.Captured!; var r = new NewAsyncReleaseProbe { Fault = fault };
            using (var access = pair.Candidate.NewBorrowForAsyncResources())
            using (var session = arena.NewBorrowForResources(owner))
            {
                Check(Core.Recovered_Init(session, access) == 1, "actual Init");
                Throws<NewAsyncReleaseInjectedException>(() => Release.NewReleaseForTest(session, access, r), "real operation boundary failure");
                Check(body.Recovered_ReferenceCountAt20 == (fault == NewAsyncReleaseFault.BeforeCommit ? 1 : 0), "exact committed count prefix");
                Check(!body.NewOwnershipDropped && arena.NewLiveObjects == 1, "failed cleanup retains same owner and budget");
            }
            // No active Monitor lease remains. This specifically exercises the
            // zero-count empty-resource prefix after successful UnInit.
            Throws<InvalidOperationException>(() => owner.Dispose(), "public direct destruction cannot bypass pending Release");
            Throws<InvalidOperationException>(() => arena.Dispose(), "arena shutdown cannot bypass pending Release");
            Check(arena.NewLiveObjects == 1 && !body.NewOwnershipDropped, "both refusals preserve actual owner");
            if (fault == NewAsyncReleaseFault.AfterUnInit)
                Check(body.Recovered_DescriptorAt28 == -1 && body.Recovered_BufferAt58 is null && body.Recovered_DataAt68 is null && pair.Probe.DisposeTransitions == 1, "empty resources still retain pending lifecycle");
            r.Fault = NewAsyncReleaseFault.None;
            using (var access = pair.Candidate.NewBorrowForAsyncResources())
            using (var session = arena.NewBorrowForResources(owner))
            {
                var result = Release.NewReleaseForTest(session, access, r);
                Check(result.Status == (fault == NewAsyncReleaseFault.BeforeCommit ? NewAsyncResourceReleaseStatus.Released : NewAsyncResourceReleaseStatus.CleanupResumed), "explicit first/resumed distinction");
                Check(result.SourceReturn == (fault == NewAsyncReleaseFault.BeforeCommit ? 0 : null), "resumed cleanup does not invent original call return");
                Check(r.Decrements == 1 && r.UnInitReturns == 1 && r.Completions == 1 && pair.Probe.DisposeTransitions == 1 && body.Recovered_ReferenceCountAt20 == 0, "no repeat decrement or actual close");
            }
        }
    }
    private static void ActualBufferRefusal()
    {
        using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe();
        var owner = arena.NewConstructForTest(p); var body = p.Source.Captured!;
        using (var access = pair.Candidate.NewBorrowForAsyncResources())
        using (var session = arena.NewBorrowForResources(owner))
        {
            Check(Core.Recovered_Init(session, access) == 1, "actual Init");
            var buffer = session.NewBufferIdentityForTest; var data = session.NewDataIdentityForTest;
            using (var borrow = session.NewBorrowDataForTest())
            {
                borrow.Bytes[4] = 0x62;
                Throws<InvalidOperationException>(() => Release.Recovered_Release(session, access), "actual allocator refuses Release with live data borrow");
                Check(body.Recovered_ReferenceCountAt20 == 0 && body.NewResourceRelease == NewAsyncReleaseProgress.Pending && !body.NewOwnershipDropped, "committed zero retained after real Release refusal");
                Check(ReferenceEquals(buffer, session.NewBufferIdentityForTest) && ReferenceEquals(data, session.NewDataIdentityForTest) && borrow.Bytes[4] == 0x62, "actual buffer/data ownership retained");
                Check(body.Recovered_TransformOutAt80 is null && body.m_uRecvBufferSize == 8192 && body.Recovered_DescriptorAt28 == pair.Fd, "partial source UnInit prefix preserved");
                Check(pair.Probe.DisposeTransitions == 0 && Fcntl(pair.Fd, 1, 0) != -1, "descriptor not closed after buffer refusal");
            }
        }
        Throws<InvalidOperationException>(() => owner.Dispose(), "pending buffer refusal cannot be direct destroyed");
        using (var access = pair.Candidate.NewBorrowForAsyncResources())
        using (var session = arena.NewBorrowForResources(owner))
            Check(Release.Recovered_Release(session, access) == new NewAsyncResourceReleaseResult(NewAsyncResourceReleaseStatus.CleanupResumed, null), "actual remaining resource cleanup resumes");
        Check(body.NewOwnershipDropped && pair.Probe.DisposeTransitions == 1, "actual one-shot completion");
    }
    private static void ThreadAndEnded()
    {
        using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p);
        var access = pair.Candidate.NewBorrowForAsyncResources(); var session = arena.NewBorrowForResources(owner);
        Check(Core.Recovered_Init(session, access) == 1, "actual Init");
        int count = p.Source.Count;
        Task.Run(() => Throws<InvalidOperationException>(() => Release.Recovered_Release(session, access), "wrong thread rejected before writes")).GetAwaiter().GetResult();
        Check(p.Source.Count == count && p.Source.Captured!.Recovered_ReferenceCountAt20 == 1, "wrong thread preserves source");
        session.Dispose(); access.Dispose();
        Throws<ObjectDisposedException>(() => Release.Recovered_Release(session, access), "ended sessions are not reusable identity tokens");
        using (var a = pair.Candidate.NewBorrowForAsyncResources())
        using (var s = arena.NewBorrowForResources(owner)) Check(Release.Recovered_Release(s, a).SourceReturn == 0, "new matched live session releases");
    }
    private static void ConcurrentAndAcceptor()
    {
        for (int i = 0; i < 12; i++)
        {
            using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p);
            using (var a = pair.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(owner)) Check(Core.Recovered_Init(s, a) == 1, "actual Init");
            pair.Acceptor.Dispose();
            int completed = 0, refused = 0;
            Parallel.For(0, 4, _ =>
            {
                // NEW fixed lock order is candidate then arena, as in the resource fixture.
                using var a = pair.Candidate.NewBorrowForAsyncResources();
                try
                {
                    using var s = arena.NewBorrowForResources(owner);
                    Check(Release.Recovered_Release(s, a).SourceReturn == 0, "winner source result"); Interlocked.Increment(ref completed);
                }
                catch (ObjectDisposedException) { Interlocked.Increment(ref refused); }
            });
            Check(completed == 1 && refused == 3 && p.Source.Captured!.Recovered_ReferenceCountAt20 == 0 && arena.NewLiveObjects == 0 && pair.Probe.DisposeTransitions == 1, "one actual decrement/cleanup despite concurrent callers after acceptor disposal");
        }
    }
    private static void DirectPathAndSurface()
    {
        using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p);
        owner.Dispose();
        Check(p.Source.Captured!.Recovered_ReferenceCountAt20 == 1 && p.Source.Captured.Recovered_ValueAt98 is null && p.Source.Captured.NewCopyKnownness().Sum(x => x) == 144, "unentered direct destructor unchanged");
        Check(typeof(Release).IsNotPublic && typeof(NewAsyncResourceReleaseResult).IsNotPublic, "new lifetime surface internal only");
        Check(typeof(KG_AsyncSocketStream).Assembly.GetName().Name == "GsFoundation.AsyncStream", "same actual single Async body assembly");
        Check(typeof(Release).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).Length == 0, "no public unregistered accept/ready API");
    }
    private static void PriorManualUnInit()
    {
        using var pair = new Pair(); using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p);
        using var a = pair.Candidate.NewBorrowForAsyncResources(); using var s = arena.NewBorrowForResources(owner);
        Check(Core.Recovered_Init(s, a) == 1 && Core.Recovered_UnInit(s, a) == 1, "actual prior explicit UnInit");
        Check(p.Source.Captured!.Recovered_ReferenceCountAt20 == 1 && p.Source.Captured.NewResourceRelease == NewAsyncReleaseProgress.None, "prior UnInit does not consume source reference or mark Release journal");
        p.Source.Count = 0; p.Source.Overflowed = false; // Only reset test observation storage.
        var probe = new NewAsyncReleaseProbe();
        Check(Release.NewReleaseForTest(s, a, probe).SourceReturn == 0, "first Release after manual UnInit");
        Check(probe.UnInitReturns == 1 && p.Source.Writes.Take(p.Source.Count).Any(x => x.Offset == 0x78), "Release still actually calls UnInit, irrespective of generic phase");
        Check(pair.Probe.DisposeTransitions == 1 && p.Source.Captured.Recovered_ReferenceCountAt20 == 0, "no second actual close, one source decrement");
    }
    private static void Main()
    {
        Run("real initial source reference to zero, actual UnInit and destruction", Normal);
        Run("paired admission and labelled unsupported-count models", Admission);
        Run("all injected lifecycle prefixes and retained empty-resource owner", FaultPrefixes);
        Run("actual buffer borrow refusal and matched continuation", ActualBufferRefusal);
        Run("thread and ended-session admission", ThreadAndEnded);
        Run("concurrent release after independent acceptor disposal", ConcurrentAndAcceptor);
        Run("unchanged direct destruction and internal type surface", DirectPathAndSurface);
        Run("first Release still calls UnInit after prior explicit UnInit", PriorManualUnInit);
        Console.WriteLine($"PASS {scenarios} scenarios / {checks} assertions / {candidates} actual own-loopback candidates");
    }
}
