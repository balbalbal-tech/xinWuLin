using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS;
using Core = Jianxia2.Server.GS.NewLinuxAsyncResourceCore;
using Release = Jianxia2.Server.GS.NewLinuxAsyncResourceRelease;

internal static class Program
{
    private static int assertions, scenarios, clients;
    private static void Check(bool value, string why)
    { Interlocked.Increment(ref assertions); if (!value) throw new Exception(why); }
    private static T Throws<T>(Action work, string why) where T : Exception
    { try { work(); } catch (T error) { Check(true, why); return error; } throw new Exception("Expected " + typeof(T).Name + ": " + why); }
    private static void Run(string name, Action action)
    { action(); scenarios++; Console.WriteLine("PASS " + name); }
    [DllImport("libc.so.6", EntryPoint = "fcntl", SetLastError = true)]
    private static extern int Fcntl(int fd, int command, int value);
    [DllImport("libc.so.6", EntryPoint = "epoll_ctl", SetLastError = true)]
    private static extern int Control(int epoll, int command, int fd, ref NewNativeEpollEvent item);
    [DllImport("libc.so.6", EntryPoint = "epoll_wait", SetLastError = true)]
    private static extern int Wait(int epoll, [Out] NewNativeEpollEvent[] items, int count, int timeout);
    private sealed class Host : IDisposable
    {
        internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
        internal readonly NewAcceptorProbe Probe = new();
        internal int Epoll => Probe.EpollDescriptor!.Value;
        internal Host(int receive = 8192, int mode = 0)
        {
            Check(Recovered_KG_SocketServerAcceptor.New_InitForTest("127.0.0.1", 0, 64, receive, 1048576, mode, 2,
                out var value, Probe) == 1, "actual private listener and epoll"); Acceptor = value!;
        }
        internal Socket Connect()
        {
            var value = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { ReceiveTimeout = 5000 };
            value.Connect(Acceptor.New_CopyLocalEndPoint()); clients++; return value;
        }
        public void Dispose() => Acceptor.Dispose();
    }
    private static byte[] Read44(Socket client)
    {
        byte[] wire = new byte[44]; int n = 0;
        while (n < wire.Length) { int got = client.Receive(wire.AsSpan(n)); if (got == 0) throw new Exception("setup EOF"); n += got; }
        Check(wire[0] == 44 && wire[1] == 0 && wire[2] == 0x20 && wire[3] == 0, "actual peer received fixed source setup44");
        return wire;
    }
    private static NewLinuxInstalledAsyncOwner Accept(Host host, NewFormalAcceptProbe probe)
    {
        int result = host.Acceptor.NewAcceptFormal(out var owner, probe);
        Check(result == 1 && owner is not null, "actual formal helper returns1 with installed owner");
        return owner!;
    }
    private static void ClearFaults(NewFormalAcceptProbe probe)
    {
        probe.Fault = NewFormalAcceptFault.None; probe.CleanupFault = NewFormalCleanupFault.None;
        probe.Init.Fault = NewAsyncResourceFault.None; probe.UnInit.Fault = NewAsyncResourceFault.None;
        probe.Release.Fault = NewAsyncReleaseFault.None; probe.Setup.Fault = NewCandidateSetupFault.None;
        probe.Construction.Fault = NewUnpublishedAsyncFault.None; probe.Accept.Fault = NewAcceptCandidateFault.None;
    }
    private static void CheckEmptyBuffers(NewUnpublishedAsyncArena arena)
    {
        var owner = arena.NewConstruct();
        using (var session = arena.NewBorrowForResources(owner))
            Check(session.NewBufferUsageForTest == new Recovered_KgBufferUsage(0, 0, 0), "actual allocator budget restored");
        owner.Dispose();
    }
    private static void EmptyAndDomains()
    {
        using var host = new Host(); var p = new NewFormalAcceptProbe();
        Check(host.Acceptor.NewAcceptFormal(out var owner, p) == -2 && owner is null && p.NativeError == 11, "real EAGAIN is helper-2, never0");
        Check(host.Acceptor.NewFormalOccupiedForTest == 0 && p.Construction.Source.Captured is null, "empty accept acquired no body or slot");
        Check(NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 0, "NEW cleanup count independent of source helper domain");
        Check(NewNativeAccept.ClassifyError(4) == NewAcceptErrorDisposition.Retry && NewNativeAccept.ClassifyError(11) == NewAcceptErrorDisposition.WouldBlock &&
            NewNativeAccept.ClassifyError(9) == NewAcceptErrorDisposition.Fatal, "MODEL ONLY rare EINTR/fatal errno classification");
        NewNativeAccept.Reset(out var peer, out uint length);
        Check(length == 16 && peer.Family == 0 && peer.PortNetworkOrder == 0 && peer.AddressNetworkOrder == 0 && peer.Zero == 0, "actual per-attempt sockaddr reset primitive");
        using var wrong = new Host(mode: 1);
        Throws<InvalidOperationException>(() => NewLinuxFormalAccept.Recovered_AcceptOne(wrong.Acceptor, out _), "NEW fixed mode refusal precedes accept");
        Check(wrong.Acceptor.NewFormalOccupiedForTest == 0, "NEW admission did not reserve resources");
        Check(typeof(NewLinuxInstalledAsyncOwner).GetMethods().All(m => m.Name is not "GetSocket" and not "GetDescriptor" and not "Ready"), "no public socket/descriptor/ready surface");
    }
    private static void NormalPublicAndObserved()
    {
        using var host = new Host(); using var plain = host.Connect();
        Check(NewLinuxFormalAccept.Recovered_AcceptOne(host.Acceptor, out var publicOwner) == 1 && publicOwner is not null, "public no-probe path executes actual chain");
        Read44(plain); publicOwner!.Dispose(); publicOwner.Dispose();
        using var client = host.Connect(); var p = new NewFormalAcceptProbe(); var owner = Accept(host, p);
        try
        {
            byte[] wire = Read44(client); var state = owner.NewStateForTest; var body = p.Construction.Source.Captured!;
            var record = state.Registration!; int fd = body.Recovered_DescriptorAt28;
            Check(p.Setups == 1 && p.Adds == 1 && p.Inits == 1 && record.AddReturned && record.AddResult == 0, "one real setup, ADD and Init");
            Check(record.State == NewEpollRegistrationState.Installed && !record.DeleteCallStarted && !record.DeleteReturned, "successful session exit did not retire registration");
            Check(ReferenceEquals(record.Body, body) && ReferenceEquals(record.Candidate, state.Candidate) &&
                ReferenceEquals(state.Ownership!.BodyIdentity, body) && ReferenceEquals(state.Ownership.CandidateIdentity, state.Candidate), "same actual body and candidate across ADD/Init/output");
            Check(state.SourceCallerDescriptor == -1 && state.SourceInitializedLocal && body.Recovered_ReferenceCountAt20 == 1 &&
                body.NewResourcePhase == NewAsyncResourcePhase.Initialized && body.Recovered_ValueAt98 == 0 && !body.NewOwnershipDropped, "source locals distinct from actual live ownership");
            Check((Fcntl(fd, 3, 0) & 0x800) != 0 && body.Recovered_BufferAt58 is not null && body.Recovered_DataAt68 is not null, "actual Init made accepted fd nonblocking and acquired actual buffer/data");
            Check(Recovered_Mode0SetupFields.Recovered_TryProjectPeerFields(wire.AsSpan(2), out var peer) &&
                peer.Outgoing == body.Recovered_TransformInStateAt7c && peer.Incoming == body.Recovered_TransformOutStateAt78, "wire projection matches actual complementary transport states");
            var actualPeer = p.Accept.ActualPeer;
            Check(body.Recovered_PeerLowAt40 == (actualPeer.Family | ((ulong)actualPeer.PortNetworkOrder << 16) | ((ulong)actualPeer.AddressNetworkOrder << 32)) && body.Recovered_PeerHighAt48 == actualPeer.Zero,
                "source peer16 retained from actual accept metadata");
            Check(owner.CopyLocalEndPoint().Equals(client.RemoteEndPoint) && owner.CopyPeerEndPoint().Equals(client.LocalEndPoint), "independent endpoints describe same actual connection");
            Throws<InvalidOperationException>(() => state.Candidate!.Dispose(), "old public candidate close authority consumed");
            Throws<InvalidOperationException>(() => state.BodyOwner!.Dispose(), "old direct destruction authority consumed");
            Throws<InvalidOperationException>(() => state.Arena!.Dispose(), "old arena shutdown cannot bypass source Release");
            Throws<InvalidOperationException>(() => state.Arena!.NewCopySourceKnownness(state.BodyOwner!), "old public source observation authority consumed");
            Throws<InvalidOperationException>(() => state.Candidate!.NewBorrowForAsyncResources(), "old candidate ordinary borrow refused");
            Throws<InvalidOperationException>(() => state.Arena!.NewBorrowForResources(state.BodyOwner!), "old body ordinary borrow refused");
            Check(client.Send(new byte[] { 0x71 }) == 1, "own client creates real edge");
            NewNativeEpollEvent[] events = new NewNativeEpollEvent[4];
            Check(Wait(host.Epoll, events, events.Length, 1000) > 0 && events[0].Key == (ulong)record.Key, "kernel copied installed key after formal out");
            owner.Dispose();
            Check(body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 0 && body.NewResourceRelease == NewAsyncReleaseProgress.Completed, "same body completed actual Release1->0/UnInit/Destructor/Drop");
            Check(record.DeleteReturned && record.DeleteResult == 0 && p.Accept.DisposeTransitions == 1 && Fcntl(fd, 1, 0) == -1, "one actual candidate close after real DEL");
            Check(p.Release.Decrements == 1 && p.Release.UnInitReturns == 1 && p.Release.Completions == 1, "true source lifecycle counters");
            Check(state.Arena!.NewLiveObjects == 0 && host.Acceptor.NewFormalOccupiedForTest == 0, "actual body/root budgets returned");
            CheckEmptyBuffers(state.Arena);
            owner.Dispose(); Check(p.Release.Decrements == 1 && p.Accept.DisposeTransitions == 1, "repeat dispose reads only NEW completion metadata");
        }
        finally { ClearFaults(p); owner.Dispose(); }
    }
    private static void SetupFailureRetries()
    {
        using var host = new Host(); using var first = host.Connect(); using var second = host.Connect();
        var p = new NewFormalAcceptProbe { PauseFirstAccepted = true };
        var task = Task.Run(() => { int r = host.Acceptor.NewAcceptFormal(out var o, p); return (r, o); });
        Check(p.FirstAccepted.Wait(TimeSpan.FromSeconds(5)), "first actual accept reached fixed barrier");
        // Only the actual owned first accepted Socket is affected; no fake result.
        p.Accept.WrappedSocket!.Shutdown(SocketShutdown.Send);
        p.ContinueFirst.Set();
        Check(task.Wait(TimeSpan.FromSeconds(10)), "formal helper completed after real first setup failure");
        var result = task.GetAwaiter().GetResult();
        Check(result.r == 1 && result.o is not null && p.Accepts == 2 && p.Setups == 2 && p.Setup.ServiceReturns == 2, "setup failure closed first candidate and performed next real accept");
        try
        {
            Read44(second);
            Check(p.FirstCandidate!.New_SetupSnapshotForTest.ActualSetupReturn == 0 && p.FirstCandidate.New_SetupSnapshotForTest.Closed, "first actual service returned0 and retired its owner");
            Check(p.Accept.DisposeTransitions == 1 && p.Inits == 1 && p.Adds == 1, "failed first candidate never constructed/installed a stream");
        }
        finally { result.o!.Dispose(); }
        Check(p.Accept.DisposeTransitions == 2, "both actual candidates eventually close exactly once");
        // No claim about the failed peer's wire length: it was not read.
    }
    private static void ActualAddFailure()
    {
        using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe(); p.Setup.PauseAfterService = true;
        var task = Task.Run(() => { int r = host.Acceptor.NewAcceptFormal(out var owner, p); return (r, owner); });
        Check(p.Setup.AfterReached.Wait(TimeSpan.FromSeconds(5)), "actual setup completed before fixture registration");
        int fd = checked((int)p.Accept.AcceptedHandle!.DangerousGetHandle());
        NewNativeEpollEvent external = new() { Events = 1, Key = 0x1234 };
        Check(Control(host.Epoll, 1, fd, ref external) == 0, "fixture owns real pre-existing epoll registration");
        p.Setup.ContinueAfter.Set(); Check(task.Wait(TimeSpan.FromSeconds(10)), "real failed ADD branch completed");
        var result = task.GetAwaiter().GetResult(); Read44(client); var body = p.Construction.Source.Captured!;
        Check(result.r == -1 && result.owner is null && p.LastRegistration!.AddReturned && p.LastRegistration.AddResult == -1 && p.LastRegistration.AddError == 17,
            "actual EEXIST gives helper-1 without installed output");
        Check(!p.LastRegistration!.DeleteCallStarted && p.Inits == 0 && body.Recovered_ReferenceCountAt20 == 1 && body.NewOwnershipDropped && body.Recovered_ValueAt98 is null,
            "failed ADD uses direct Destructor and never full UnInit/Release/DEL of prior registration");
        Check(p.Accept.DisposeTransitions == 1 && host.Acceptor.NewFormalOccupiedForTest == 0, "actual failure closes candidate and frees bounded root");
    }
    private static void PrefixFailures()
    {
        foreach (var fault in Enum.GetValues<NewFormalAcceptFault>().Where(f => f != NewFormalAcceptFault.None))
        {
            using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe { Fault = fault };
            NewLinuxInstalledAsyncOwner? output = null;
            Throws<NewFormalInjectedException>(() => host.Acceptor.NewAcceptFormal(out output, p), "formal prefix " + fault);
            Check(output is null && host.Acceptor.NewFormalOccupiedForTest == 0, "failed prefix published no owner and completed cleanup");
            var body = p.Construction.Source.Captured;
            if (body is not null)
            {
                Check(body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 1, "unpublished direct destruction preserves source count1");
                Check(body.Recovered_ValueAt98 == (fault is NewFormalAcceptFault.AfterInit or NewFormalAcceptFault.BeforeCommit ? 0U : null), "failure preserves actual Init/+98 prefix");
            }
            Check(p.Release.Decrements == 0 && p.Accept.DisposeTransitions == (fault == NewFormalAcceptFault.BeforeAccept ? 0 : 1), "no source Release before output");
        }
        foreach (var fault in new[] { NewUnpublishedAsyncFault.AfterConstruction, NewUnpublishedAsyncFault.AfterOwnerAllocation, NewUnpublishedAsyncFault.AfterOwnerInsertion, NewUnpublishedAsyncFault.BeforePublication })
        {
            using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe(); p.Construction.Fault = fault;
            Throws<NewUnpublishedAsyncInjectedException>(() => host.Acceptor.NewAcceptFormal(out _, p), "actual constructor/publication prefix");
            var body = p.Construction.Source.Captured!;
            Check(body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 1 && p.Accept.DisposeTransitions == 1 && host.Acceptor.NewFormalOccupiedForTest == 0, "completed ctor actually destroyed and candidate closed");
        }
        foreach (var fault in new[] { NewAsyncResourceFault.BeforeAdmission, NewAsyncResourceFault.AfterSourcePrefix, NewAsyncResourceFault.AfterNonblocking,
            NewAsyncResourceFault.AfterBuffer, NewAsyncResourceFault.AfterSize, NewAsyncResourceFault.AfterData, NewAsyncResourceFault.AfterSymbols, NewAsyncResourceFault.AfterSendBuffer })
        {
            using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe(); p.Init.Fault = fault;
            Throws<NewAsyncResourceInjectedException>(() => host.Acceptor.NewAcceptFormal(out _, p), "actual Init resource prefix " + fault);
            var body = p.Construction.Source.Captured!;
            Check(body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 1 && body.Recovered_ValueAt98 is null && p.Release.Decrements == 0 && p.RollbackUnInitReturns == 0,
                "failed Init releases only real acquired buffer before direct destruction");
            Check(p.LastRegistration!.DeleteReturned && p.LastRegistration.DeleteResult == 0 && p.Accept.DisposeTransitions == 1 && host.Acceptor.NewFormalOccupiedForTest == 0, "NEW DEL and source direct/close failure chain actually completed");
            CheckEmptyBuffers(p.CapturedState!.Arena!);
        }
    }
    private static void RollbackReturnJournal()
    {
        foreach (var fault in new[] { NewFormalCleanupFault.BeforeSourceCleanup, NewFormalCleanupFault.AfterUnInit, NewFormalCleanupFault.BeforeDirectDestructor })
        {
            using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe { Fault = NewFormalAcceptFault.AfterInit, CleanupFault = fault };
            Throws<NewFormalInjectedException>(() => host.Acceptor.NewAcceptFormal(out _, p), "initiating exception preserved through cleanup failure");
            var state = p.CapturedState!; var body = p.Construction.Source.Captured!;
            Check(state.InitiatingFailure is NewFormalInjectedException && state.CleanupFailure is NewFormalInjectedException && state.PendingFailure &&
                host.Acceptor.NewFormalOccupiedForTest == 1 && !body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 1, "preallocated failure row retains actual untransferred owner");
            int expected = fault == NewFormalCleanupFault.BeforeSourceCleanup ? 0 : 1;
            Check(p.RollbackUnInitReturns == expected && (state.Rollback == NewFormalRollbackProgress.UnInitReturned) == (expected == 1), "journal records actual return only");
            int retryWithoutClearing = NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor);
            Check(retryWithoutClearing == (fault == NewFormalCleanupFault.AfterUnInit ? 0 : 1),
                "returned UnInit skips its passed fault; still-unreached cleanup faults remain pending");
            ClearFaults(p);
            Check(NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 0 && p.RollbackUnInitReturns == 1 && body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 1,
                "retry completes remaining direct chain and never repeats a returned UnInit");
            Check(p.Release.Decrements == 0 && p.Accept.DisposeTransitions == 1, "rollback never consumes source reference or repeats close");
        }
        foreach (var fault in new[] { NewAsyncResourceFault.BeforeUnInit, NewAsyncResourceFault.AfterBufferRelease, NewAsyncResourceFault.BeforeOwnedClose })
        {
            using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe { Fault = NewFormalAcceptFault.AfterInit }; p.UnInit.Fault = fault;
            Throws<NewFormalInjectedException>(() => host.Acceptor.NewAcceptFormal(out _, p), "first formal failure retained over interrupted UnInit");
            var state = p.CapturedState!; var body = p.Construction.Source.Captured!;
            Check(state.CleanupFailure is NewAsyncResourceInjectedException && state.Rollback == NewFormalRollbackProgress.NotStarted &&
                p.RollbackUnInitReturns == 0 && body.Recovered_ReferenceCountAt20 == 1 && p.Accept.DisposeTransitions == 0 && !body.NewOwnershipDropped,
                "partial actual UnInit did not claim a return or retire fd early");
            ClearFaults(p); Check(NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 0 && p.RollbackUnInitReturns == 1 && body.NewOwnershipDropped,
                "retry performs real not-yet-returned UnInit before direct destruction");
        }
    }
    private static void InstalledReleaseRetries()
    {
        foreach (var fault in new[] { NewAsyncReleaseFault.BeforeCommit, NewAsyncReleaseFault.AfterCommit, NewAsyncReleaseFault.AfterUnInit })
        {
            using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe(); var owner = Accept(host, p); Read44(client);
            var state = owner.NewStateForTest; var body = p.Construction.Source.Captured!; p.Release.Fault = fault;
            Throws<NewAsyncReleaseInjectedException>(() => owner.Dispose(), "actual source Release failure prefix");
            Check(state.PendingFailure && !state.Released && !body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == (fault == NewAsyncReleaseFault.BeforeCommit ? 1 : 0), "actual decrement prefix retained");
            Throws<InvalidOperationException>(() => state.BodyOwner!.Dispose(), "old direct discard cannot bypass pending installed cleanup");
            Throws<InvalidOperationException>(() => state.Arena!.Dispose(), "arena cannot bypass even emptied zero-count pending body");
            p.Release.Fault = NewAsyncReleaseFault.None; host.Dispose();
            Check(NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 0 && body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 0 &&
                p.Release.Decrements == 1 && p.Release.UnInitReturns == 1 && p.Release.Completions == 1, "shutdown-compatible continuation decrements once and returns once");
            owner.Dispose(); Check(p.Accept.DisposeTransitions == 1, "repeat owner is retired without bare fd retry");
        }
        using var live = new Host(); using var peer = live.Connect(); var probe = new NewFormalAcceptProbe(); var installed = Accept(live, probe); Read44(peer);
        var actual = installed.NewStateForTest; var captured = probe.Construction.Source.Captured!;
        NewUnpublishedAsyncArena.NewAsyncResourceSession.NewDataInspection data;
        using (var session = actual.Ownership!.Borrow()) data = session.NewBorrowDataForTest();
        Throws<InvalidOperationException>(() => installed.Dispose(), "actual active buffer borrow interrupts Release after source decrement");
        Check(captured.Recovered_ReferenceCountAt20 == 0 && captured.NewResourceRelease == NewAsyncReleaseProgress.Pending && captured.NewOwnedReceiveBuffer is not null &&
            captured.Recovered_DescriptorAt28 != -1 && probe.Accept.DisposeTransitions == 0, "real allocator refusal retains buffer/fd/zero-count prefix");
        data.Dispose(); installed.Dispose();
        Check(captured.NewOwnershipDropped && probe.Release.Decrements == 1 && probe.Release.UnInitReturns == 1 && probe.Accept.DisposeTransitions == 1,
            "actual buffer-borrow release permits the same owner to finish without re-decrement");
    }
    private static void LiveTransferRevocationFixture()
    {
        using var host = new Host(); using var client = host.Connect(); var observed = new NewAcceptCandidateProbe();
        Check(host.Acceptor.New_AcceptCandidate(out var accepted, out _, observed) == NewAcceptCandidateStatus.Candidate, "fixture actual candidate");
        Check(NewLinuxCandidateMode0Setup.SendOnce(accepted!, out _) == 1, "fixture real setup"); Read44(client);
        using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe(); var previous = arena.NewConstructForTest(p); var body = p.Source.Captured!;
        var ep = host.Acceptor.New_BorrowEpollRegistrationSession(); var access = accepted!.NewBorrowForAsyncResources(); var stream = arena.NewBorrowForResources(previous);
        var authority = NewInstalledAsyncOwnership.Prepare(stream, accepted); var record = ep.AddUnpublished(stream, access);
        Check(record.AddResult == 0 && Core.Recovered_Init(stream, access) == 1, "fixture real ADD then same-body Init");
        int fd = access.NewValidateInstalledTransfer(authority, stream.ActualBodyIdentity);
        stream.NewValidateInstalledTransfer(authority, accepted, fd, access.Inputs); ep.NewValidateTransfer(record, stream, access, authority);
        stream.NewCommitInstalledTransfer(authority); access.NewCommitInstalledTransfer(authority); ep.NewCommitTransfer(record, authority);
        // The same real sessions are still active here. Refusals cannot be due to
        // ended=true, and production commit->out contains no test observer.
        Throws<InvalidOperationException>(() => { _ = stream.ActualBodyIdentity; }, "live old body session is revoked before Dispose");
        Throws<InvalidOperationException>(() => { _ = access.ActualCandidateIdentity; }, "live old candidate access is revoked before Dispose");
        Throws<InvalidOperationException>(() => { _ = ep.NewGenerationForTest; }, "live old registration session is revoked before Dispose");
        Throws<InvalidOperationException>(() => previous.Dispose(), "same-thread old owner cannot direct destroy");
        Throws<InvalidOperationException>(() => accepted.Dispose(), "same-thread old candidate cannot close");
        stream.Dispose(); access.Dispose(); ep.Dispose();
        Check(!record.DeleteCallStarted && arena.NewLiveObjects == 1 && !body.NewOwnershipDropped, "revoked Dispose unlocks without auto-retirement or arena removal");
        Throws<InvalidOperationException>(() => previous.Dispose(), "old direct owner stays revoked after unlock");
        Throws<InvalidOperationException>(() => arena.NewCopySourceKnownness(previous), "old copy observation stays revoked after unlock");
        using (var retirement = host.Acceptor.New_BorrowEpollRegistrationSession())
        {
            record.Registry.Retire(record);
            using (var ownedAccess = accepted.NewBorrowInstalledResources(authority))
            using (var ownedBody = authority.Borrow())
                Check(Core.Recovered_UnInit(ownedBody, ownedAccess) == 1, "matching authority fixture performs actual manual UnInit");
            Check(body.Recovered_ReferenceCountAt20 == 1 && body.Recovered_BufferAt58 is null && body.Recovered_DataAt68 is null && body.Recovered_DescriptorAt28 == -1,
                "manual UnInit empties resources without consuming source reference");
            Throws<InvalidOperationException>(() => previous.Dispose(), "transferred authority still blocks direct destruction of empty count1 body");
            Throws<InvalidOperationException>(() => arena.Dispose(), "transferred authority blocks arena shutdown even before any Release journal");
            using var releaseAccess = accepted.NewBorrowInstalledResources(authority); using var releaseBody = authority.Borrow();
            Check(Release.Recovered_Release(releaseBody, releaseAccess).SourceReturn == 0, "same authority really finishes source Release after prior manual UnInit");
        }
        Check(body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 0 && observed.DisposeTransitions == 1 && arena.NewLiveObjects == 0, "isolated authority fixture returns actual resources");
    }
    private static void ShutdownConcurrencyAndReuse()
    {
        using var host = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe(); var owner = Accept(host, p); Read44(client);
        var state = owner.NewStateForTest; var record = state.Registration!; int fd = p.Construction.Source.Captured!.Recovered_DescriptorAt28;
        host.Dispose();
        Check(record.State == NewEpollRegistrationState.RetiredUncertain && record.Retirement == NewEpollRetirementReason.EpollShutdown &&
            record.EpollClose.Returned && record.EpollClose.Result == 0 && p.Accept.DisposeTransitions == 0, "actual acceptor shutdown retires event identity but preserves installed candidate");
        Check(owner.CopyPeerEndPoint().Equals(client.LocalEndPoint), "installed owner remains independently usable after acceptor shutdown");
        Parallel.For(0, 16, _ => owner.Dispose());
        Check(!record.DeleteCallStarted && p.Accept.DisposeTransitions == 1 && p.Release.Decrements == 1 && p.Construction.Source.Captured.NewOwnershipDropped,
            "concurrent installed Dispose after shutdown performs one matching Release with no stale DEL");
        var sockets = new List<Socket>(); Socket? reused = null;
        try
        {
            for (int i = 0; i < 64; i++)
            { var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); sockets.Add(socket); if ((int)socket.SafeHandle.DangerousGetHandle() == fd) { reused = socket; break; } }
            Check(reused is not null, "OS naturally reused closed candidate integer without closing stdin");
            owner.Dispose(); host.Dispose();
            Check(!reused!.SafeHandle.IsClosed && Fcntl(fd, 1, 0) != -1 && p.Accept.DisposeTransitions == 1, "old installed owner cannot close a later actual fd owner");
        }
        finally { foreach (var socket in sockets) socket.Dispose(); }
        using var racing = new Host(); using var other = racing.Connect(); var q = new NewFormalAcceptProbe(); var result = Accept(racing, q); Read44(other);
        Task.WaitAll(Task.Run(() => racing.Dispose()), Task.Run(() => result.Dispose()), Task.Run(() => result.Dispose()));
        Check(q.Accept.DisposeTransitions == 1 && q.Release.Decrements == 1 && racing.Probe.CloseCalls == 1, "concurrent shutdown/Release preserve actual single-owner retirement");
        using var during = new Host(); using var waitingClient = during.Connect(); var paused = new NewFormalAcceptProbe { PauseFirstAccepted = true };
        var installing = Task.Run(() => { int r = during.Acceptor.NewAcceptFormal(out var o, paused); return (r, o); });
        Check(paused.FirstAccepted.Wait(TimeSpan.FromSeconds(5)), "actual acceptance paused while holding original gate");
        using var closingBegan = new ManualResetEventSlim();
        var closing = Task.Run(() => { closingBegan.Set(); during.Dispose(); });
        Check(closingBegan.Wait(TimeSpan.FromSeconds(5)) && !closing.Wait(50), "concurrent shutdown waits across actual setup/install/output scope");
        paused.ContinueFirst.Set();
        Check(installing.Wait(TimeSpan.FromSeconds(10)) && closing.Wait(TimeSpan.FromSeconds(10)), "installation and waiting shutdown finish in order");
        var completed = installing.GetAwaiter().GetResult(); Check(completed.r == 1 && completed.o is not null, "successful out survived subsequent acceptor close");
        Read44(waitingClient); completed.o!.Dispose();
        Check(paused.Release.Decrements == 1 && paused.Accept.DisposeTransitions == 1, "matching output owner releases after the waiting shutdown");
    }
    private static void CopiedKeysAndForeignOwner()
    {
        using var host = new Host(); using var foreign = new Host(); using var first = host.Connect();
        var p = new NewFormalAcceptProbe(); var oldOwner = Accept(host, p); Read44(first); var old = oldOwner.NewStateForTest; var row = old.Registration!;
        Check(first.Send(new byte[] { 0x42 }) == 1, "real installed event is generated before retirement");
        NewNativeEpollEvent[] events = new NewNativeEpollEvent[4];
        Check(Wait(host.Epoll, events, events.Length, 1000) > 0 && events[0].Key == (ulong)row.Key, "fixture holds actual kernel-copied old key");
        ulong stale = events[0].Key;
        Throws<InvalidOperationException>(() => foreign.Acceptor.NewReleaseInstalled(old), "foreign actual acceptor cannot consume another installed owner");
        Check(p.Accept.DisposeTransitions == 0 && p.Construction.Source.Captured!.Recovered_ReferenceCountAt20 == 1 && !row.DeleteCallStarted, "foreign refusal preceded all effects");
        oldOwner.Dispose();
        using var next = host.Connect(); var q = new NewFormalAcceptProbe(); var newOwner = Accept(host, q); Read44(next); var current = newOwner.NewStateForTest;
        try
        {
            using var ep = host.Acceptor.New_BorrowEpollRegistrationSession();
            using var other = foreign.Acceptor.New_BorrowEpollRegistrationSession();
            using var access = current.Candidate!.NewBorrowInstalledResources(current.Ownership!);
            using var stream = current.Ownership!.Borrow();
            Check(current.Registration!.Key > row.Key && !ReferenceEquals(current.Ownership.BodyIdentity, old.Ownership!.BodyIdentity), "new actual body has a new nonreused process key");
            Check(ep.NewObserveCopiedKeyForTest(row.Registry.Generation, stale, stream, access) == NewEpollKeyObservation.Unknown, "actual copied stale key cannot resolve to new connection");
            Check(other.NewObserveCopiedKeyForTest(row.Registry.Generation, stale, stream, access) == NewEpollKeyObservation.ForeignGeneration, "foreign actual epoll generation refuses copied key");
            Check(ep.NewObserveCopiedKeyForTest(current.Registration.Registry.Generation, (ulong)current.Registration.Key, stream, access) == NewEpollKeyObservation.WrongBinding,
                "old unpublished diagnostic does not become an installed event-dispatch API");
            ep.Dispose();
            Check(current.Registration.State == NewEpollRegistrationState.Installed && !current.Registration.DeleteCallStarted,
                "an unrelated ordinary registration session exit preserves already installed records");
        }
        finally { newOwner.Dispose(); }
    }
    private static void BoundedOwnership()
    {
        using var host = new Host(); var peers = new List<Socket>(); var owners = new List<NewLinuxInstalledAsyncOwner>(); var probes = new List<NewFormalAcceptProbe>();
        try
        {
            for (int i = 0; i < 32; i++) { var peer = host.Connect(); peers.Add(peer); var p = new NewFormalAcceptProbe(); probes.Add(p); owners.Add(Accept(host, p)); Read44(peer); }
            using var queued = host.Connect();
            Throws<InvalidOperationException>(() => NewLinuxFormalAccept.Recovered_AcceptOne(host.Acceptor, out _), "NEW32 owner limit refuses before accepting queued connection");
            Check(host.Acceptor.NewFormalOccupiedForTest == 32, "all32 real owner slots retained");
            owners[0].Dispose(); var next = new NewFormalAcceptProbe(); using var replacement = Accept(host, next); Read44(queued);
            Check(next.LastRegistration!.Key > probes[^1].LastRegistration!.Key, "freed owner slot never reuses a process event key");
        }
        finally { foreach (var owner in owners) owner.Dispose(); foreach (var peer in peers) peer.Dispose(); }
        Check(host.Acceptor.NewFormalOccupiedForTest == 0, "all active owner budget returned");
        using var bounded = new Host(receive: 65536); peers.Clear(); owners.Clear();
        try
        {
            for (int i = 0; i < 31; i++) { var peer = bounded.Connect(); peers.Add(peer); owners.Add(Accept(bounded, new NewFormalAcceptProbe())); Read44(peer); }
            using var excess = bounded.Connect(); var p = new NewFormalAcceptProbe();
            Throws<InvalidOperationException>(() => bounded.Acceptor.NewAcceptFormal(out _, p), "actual2MiB backing limit refuses32nd65536 payload plus8 overhead");
            Check(p.Construction.Source.Captured!.NewOwnershipDropped && p.Construction.Source.Captured.Recovered_ReferenceCountAt20 == 1 && p.Accept.DisposeTransitions == 1 &&
                bounded.Acceptor.NewFormalOccupiedForTest == 31, "real buffer admission failure unwinds ADD/body/candidate and frees only failed slot");
        }
        finally { foreach (var owner in owners) owner.Dispose(); foreach (var peer in peers) peer.Dispose(); }
    }
    private static void BoundedPendingFailures()
    {
        using var host = new Host(); var probes = new List<NewFormalAcceptProbe>();
        for (int i = 0; i < 32; i++)
        {
            using var peer = host.Connect(); var p = new NewFormalAcceptProbe { Fault = NewFormalAcceptFault.AfterInit, CleanupFault = NewFormalCleanupFault.BeforeSourceCleanup }; probes.Add(p);
            Throws<NewFormalInjectedException>(() => host.Acceptor.NewAcceptFormal(out _, p), "fixed post-Init cleanup retention");
        }
        Check(host.Acceptor.NewFormalOccupiedForTest == 32 && NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 32, "pending failures stay charged to the same bounded slots");
        Throws<InvalidOperationException>(() => NewLinuxFormalAccept.Recovered_AcceptOne(host.Acceptor, out _), "retained failures refuse new acquisition at32");
        foreach (var p in probes) ClearFaults(p); host.Dispose();
        Check(NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 0 && host.Acceptor.NewFormalOccupiedForTest == 0, "explicit matching pending cleanup works after acceptor closes");
        foreach (var p in probes) Check(p.Construction.Source.Captured!.NewOwnershipDropped && p.Construction.Source.Captured.Recovered_ReferenceCountAt20 == 1 && p.Accept.DisposeTransitions == 1,
            "every retained pretransfer body follows direct path, not Release");
    }
    private static void Main()
    {
        Run("real EAGAIN and labelled rare errno models / NEW profile admission", EmptyAndDomains);
        Run("public and observed real setup/construct/ADD/Init/transfer/Release", NormalPublicAndObserved);
        Run("real failed first setup closes then accepts successful second connection", SetupFailureRetries);
        Run("actual ADD EEXIST returns-1 and uses unpublished direct cleanup", ActualAddFailure);
        Run("actual fixed acquisition/constructor/Init failure prefixes", PrefixFailures);
        Run("partial versus returned UnInit rollback journals", RollbackReturnJournal);
        Run("actual source Release interruption and real allocator-borrow refusal", InstalledReleaseRetries);
        Run("actual live sessions lose authority before their Dispose", LiveTransferRevocationFixture);
        Run("shutdown/concurrent Dispose and natural descriptor reuse", ShutdownConcurrencyAndReuse);
        Run("actual copied stale key and foreign installed-owner refusal", CopiedKeysAndForeignOwner);
        Run("actual bounded owner and receive backing budgets", BoundedOwnership);
        Run("bounded retained cleanup failure and post-shutdown retry", BoundedPendingFailures);
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions / {clients} actual own-loopback clients");
    }
}
