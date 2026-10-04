using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using Jianxia2.Server.GS;
using Core = Jianxia2.Server.GS.NewLinuxAsyncResourceCore;
using Release = Jianxia2.Server.GS.NewLinuxAsyncResourceRelease;

internal static class Program
{
    private static int assertions, scenarios, actualCandidates;
    private static void Check(bool ok, string why) { Interlocked.Increment(ref assertions); if (!ok) throw new Exception(why); }
    private static void Throws<T>(Action work, string why) where T : Exception
    { try { work(); } catch (T) { Check(true, why); return; } throw new Exception("Expected " + typeof(T).Name + ": " + why); }
    private static void Run(string name, Action test) { test(); scenarios++; Console.WriteLine("PASS " + name); }
    [DllImport("libc.so.6", EntryPoint = "epoll_wait", SetLastError = true)]
    private static extern int Wait(int fd, [Out] NewNativeEpollEvent[] items, int count, int timeout);
    [DllImport("libc.so.6", EntryPoint = "epoll_ctl", SetLastError = true)]
    private static extern int Control(int epoll, int op, int fd, ref NewNativeEpollEvent item);
    [DllImport("libc.so.6", EntryPoint = "fcntl", SetLastError = true)]
    private static extern int Fcntl(int fd, int command, int value);
    private sealed class Host : IDisposable
    {
        internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
        internal readonly NewAcceptorProbe Probe = new();
        internal int Epoll => Probe.EpollDescriptor!.Value;
        internal Host()
        { Check(Recovered_KG_SocketServerAcceptor.New_InitForTest("127.0.0.1", 0, 8, 8192, 1048576, 0, 2, out var a, Probe) == 1, "real own listener and epoll"); Acceptor = a!; }
        public void Dispose() => Acceptor.Dispose();
    }
    private sealed class Peer : IDisposable
    {
        internal readonly Socket Client;
        internal readonly NewLinuxAcceptedCandidate Candidate;
        internal readonly NewAcceptCandidateProbe Probe = new();
        internal readonly int Fd;
        internal Peer(Host host)
        {
            Client = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { ReceiveTimeout = 5000 };
            Client.Connect(host.Acceptor.New_CopyLocalEndPoint());
            Check(host.Acceptor.New_AcceptCandidate(out var c, out int error, Probe) == NewAcceptCandidateStatus.Candidate && error == 0, "actual accepted candidate");
            Candidate = c!; Fd = checked((int)Probe.AcceptedHandle!.DangerousGetHandle()); actualCandidates++;
            Check(NewLinuxCandidateMode0Setup.SendOnce(Candidate, out _) == 1, "actual setup completed");
            byte[] wire = new byte[44]; int n = 0;
            while (n != wire.Length) { int got = Client.Receive(wire.AsSpan(n)); if (got == 0) throw new Exception("setup EOF"); n += got; }
            Check(wire[0] == 44 && wire[1] == 0, "own client received setup44");
        }
        public void Dispose() { Candidate.Dispose(); Client.Dispose(); }
    }
    private static NewNativeEpollEvent ReadActualEvent(Host host, Peer peer)
    {
        Check(peer.Client.Send(new byte[] { 0x6d }) == 1, "own byte creates real readiness");
        var items = new NewNativeEpollEvent[16];
        int count = Wait(host.Epoll, items, items.Length, 1000);
        Check(count > 0, "actual system epoll_wait returned an event");
        return items[0];
    }
    private static void NormalAndSourceOrder()
    {
        using var host = new Host(); using var peer = new Peer(host); using var arena = new NewUnpublishedAsyncArena();
        var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p); var body = p.Source.Captured!;
        NewEpollRegistration record;
        using (var ep = host.Acceptor.New_BorrowEpollRegistrationSession())
        using (var candidate = peer.Candidate.NewBorrowForAsyncResources())
        using (var stream = arena.NewBorrowForResources(owner))
        {
            int flags = Fcntl(peer.Fd, 3, 0);
            record = ep.AddUnpublished(stream, candidate);
            Check(record.AddReturned && record.AddResult == 0 && record.State == NewEpollRegistrationState.AddedUnpublished, "actual ADD0 establishes unpublished registration");
            Check(record.Key > 0 && record.Registry.Generation == ep.NewGenerationForTest && ReferenceEquals(record.Body, stream.ActualBodyIdentity) && ReferenceEquals(record.Candidate, candidate.ActualCandidateIdentity), "same actual three-party binding");
            Check(body.Recovered_ReferenceCountAt20 == 1 && body.Recovered_DescriptorAt28 == -1 && body.Recovered_ValueAt98 is null && Fcntl(peer.Fd, 3, 0) == flags && (flags & 0x800) == 0, "ADD precedes Init and changes neither source reference nor blocking flag");
            Check(record.EpollClose == new NewEpollCloseObservation(false, false, null, null), "default zero is not observed close success");
            var actual = ReadActualEvent(host, peer);
            Check(actual.Key == checked((ulong)record.Key) && (actual.Events & 1) != 0, "kernel copied the real packed userdata key");
            Check(Wait(host.Epoll, new NewNativeEpollEvent[1], 1, 0) == 0, "actual EPOLLET does not repeat the same unread edge");
            Check(ep.NewObserveCopiedKeyForTest(ep.NewGenerationForTest, actual.Key, stream, candidate) == NewEpollKeyObservation.BoundButUnpublished, "actual event matches binding but grants no publish/ready authority");
            Check(Core.Recovered_Init(stream, candidate) == 1 && body.Recovered_DescriptorAt28 == peer.Fd && (Fcntl(peer.Fd, 3, 0) & 0x800) != 0, "actual Init occurs only after fixture's real ADD");
            ep.RetireUnpublished(record, stream, candidate);
            Check(record.DeleteReturned && record.DeleteResult == 0 && record.State == NewEpollRegistrationState.RetiredRemoved && record.Body is null && record.Candidate is null, "NEW actual DEL then retirement drops non-owning bindings");
            Check(ep.NewObserveCopiedKeyForTest(ep.NewGenerationForTest, actual.Key, stream, candidate) == NewEpollKeyObservation.Unknown, "already copied old event cannot resolve after successful DEL");
            Check(body.Recovered_ReferenceCountAt20 == 1 && peer.Probe.DisposeTransitions == 0, "registration retirement neither decrements source reference nor closes candidate");
            Throws<InvalidOperationException>(() => ep.RetireUnpublished(record, stream, candidate), "one-shot retirement refuses duplicate native DEL");
            Check(Release.Recovered_Release(stream, candidate).SourceReturn == 0 && body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 0, "success resource follows real source Release lifetime");
        }
        host.Dispose();
        Check(record.EpollClose == new NewEpollCloseObservation(true, true, 0, 0), "actual epoll close returned0 observation retained after owner field cleared");
        var steps = host.Probe.Steps.Take(host.Probe.Count).ToArray();
        Check(Array.IndexOf(steps, NewAcceptorStep.EpollClosed) < Array.IndexOf(steps, NewAcceptorStep.ListenerCleanup) && host.Probe.CloseCalls == 1, "real epoll close remains before listener close");
        host.Dispose(); Check(host.Probe.CloseCalls == 1, "no repeated raw close");
    }
    private static void StaleAndForeign()
    {
        using var host = new Host(); using var foreign = new Host(); using var peer = new Peer(host); using var other = new Peer(host);
        using var arena = new NewUnpublishedAsyncArena(); var one = arena.NewConstruct(); var two = arena.NewConstruct();
        ulong saved; long oldGeneration;
        using (var ep = host.Acceptor.New_BorrowEpollRegistrationSession())
        using (var a = peer.Candidate.NewBorrowForAsyncResources())
        using (var s = arena.NewBorrowForResources(one))
        {
            var row = ep.AddUnpublished(s, a); saved = checked((ulong)row.Key); oldGeneration = ep.NewGenerationForTest;
            var copied = ReadActualEvent(host, peer); Check(copied.Key == saved, "first actual event key");
            using (var b = other.Candidate.NewBorrowForAsyncResources())
            {
                Check(ep.NewObserveCopiedKeyForTest(oldGeneration, saved, s, b) == NewEpollKeyObservation.WrongBinding, "foreign real candidate cannot match");
                Throws<InvalidOperationException>(() => ep.RetireUnpublished(row, s, b), "foreign candidate cannot retire");
                Throws<InvalidOperationException>(() => ep.AddUnpublished(s, b), "same actual body cannot bind a second candidate");
                using var fe = foreign.Acceptor.New_BorrowEpollRegistrationSession();
                Throws<InvalidOperationException>(() => fe.AddUnpublished(s, b), "same actual body cannot bind across epoll owners");
            }
            using (var otherArena = new NewUnpublishedAsyncArena())
            {
                var different = otherArena.NewConstruct();
                using (var otherBody = otherArena.NewBorrowForResources(different))
                    Throws<InvalidOperationException>(() => ep.RetireUnpublished(row, otherBody, a), "foreign actual body cannot retire matching candidate");
                different.Dispose();
            }
            ep.RetireUnpublished(row, s, a);
            var next = ep.AddUnpublished(s, a); Check(checked((ulong)next.Key) != saved, "successful DEL never permits key reuse, even same body/fd");
            Check(ep.NewObserveCopiedKeyForTest(oldGeneration, saved, s, a) == NewEpollKeyObservation.Unknown, "saved old event cannot resolve to new record");
            using (var fe = foreign.Acceptor.New_BorrowEpollRegistrationSession())
            {
                Check(fe.NewGenerationForTest != oldGeneration, "distinct actual epoll owner generation");
                Check(fe.NewObserveCopiedKeyForTest(oldGeneration, checked((ulong)next.Key), s, a) == NewEpollKeyObservation.ForeignGeneration, "foreign owner/generation rejects copied event");
                Throws<InvalidOperationException>(() => fe.RetireUnpublished(next, s, a), "foreign registry cannot DEL another owner");
            }
            ep.RetireUnpublished(next, s, a);
        }
        one.Dispose(); two.Dispose();
    }
    private static void ActualNativeErrors()
    {
        using var host = new Host(); using var peer = new Peer(host); using var arena = new NewUnpublishedAsyncArena(); var owner = arena.NewConstruct();
        using var ep = host.Acceptor.New_BorrowEpollRegistrationSession(); using var a = peer.Candidate.NewBorrowForAsyncResources(); using var s = arena.NewBorrowForResources(owner);
        NewNativeEpollEvent external = new() { Events = 1, Key = 0x1234 };
        Check(Control(host.Epoll, 1, peer.Fd, ref external) == 0, "test-only real pre-existing own registration");
        var failed = ep.AddUnpublished(s, a);
        Check(failed.AddReturned && failed.AddResult == -1 && failed.AddError == 17 && failed.State == NewEpollRegistrationState.AddFailed && !failed.DeleteCallStarted && ep.NewOccupiedForTest == 0, "real EEXIST recorded and no DEL of registration not acquired");
        var copied = ReadActualEvent(host, peer); Check(copied.Key == external.Key, "failed ADD left the actual prior kernel registration intact");
        Check(Control(host.Epoll, 2, peer.Fd, ref external) == 0, "fixture removes its own pre-existing registration");
        var row = ep.AddUnpublished(s, a);
        Check(Control(host.Epoll, 2, peer.Fd, ref external) == 0, "fixture actually removes acquired entry to exercise real DEL error");
        ep.RetireUnpublished(row, s, a);
        Check(row.DeleteReturned && row.DeleteResult == -1 && row.DeleteError == 2 && row.State == NewEpollRegistrationState.RetiredUncertain && row.Body is null && row.Candidate is null && ep.NewOccupiedForTest == 1, "real ENOENT retained as bounded uncertain diagnostic");
        Check(ep.NewObserveCopiedKeyForTest(ep.NewGenerationForTest, checked((ulong)row.Key), s, a) == NewEpollKeyObservation.Retired, "DEL failure still rejects old event");
        Throws<InvalidOperationException>(() => ep.AddUnpublished(s, a), "same candidate cannot acquire new key after uncertain DEL");
        // Explicitly unwind sessions before direct destructor; no source Init ran.
        s.Dispose(); a.Dispose(); ep.Dispose(); owner.Dispose();
        host.Dispose(); Check(row.EpollClose.Returned && row.EpollClose.Result == 0 && row.DeleteError == 2, "later actual epoll close does not erase prior DEL result");
    }
    private static void ReentryThreadAndFaults()
    {
        foreach (var fault in new[] { NewEpollRegistrationFault.BeforeReserve, NewEpollRegistrationFault.AfterReserve, NewEpollRegistrationFault.AfterActualAdd })
        {
            using var host = new Host(); using var peer = new Peer(host); using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p);
            var probe = new NewEpollRegistrationProbe { Fault = fault };
            using (var ep = host.Acceptor.New_BorrowEpollRegistrationForTest(probe))
            using (var a = peer.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(owner))
            {
                Throws<InvalidOperationException>(() => host.Dispose(), "same-thread public acceptor Dispose explicitly refuses reentry");
                Throws<InvalidOperationException>(() => host.Acceptor.New_BorrowEpollRegistrationSession(), "exclusive session despite reentrant Monitor");
                Task.Run(() => Throws<InvalidOperationException>(() => ep.AddUnpublished(s, a), "wrong thread rejected before registration")).GetAwaiter().GetResult();
                Throws<NewEpollRegistrationInjectedException>(() => ep.AddUnpublished(s, a), "fixed injected prefix");
                Check(ep.NewOccupiedForTest == 0 && peer.Probe.DisposeTransitions == 0 && p.Source.Captured!.Recovered_ReferenceCountAt20 == 1 && p.Source.Captured.Recovered_ValueAt98 is null, "all registered failure prefixes retire without changing source owner lifetime");
                if (fault == NewEpollRegistrationFault.AfterActualAdd)
                    Check(probe.LastReturned!.AddReturned && probe.LastReturned.DeleteReturned && probe.LastReturned.DeleteResult == 0, "post-ADD failure actually unregisters same candidate");
                probe.Fault = NewEpollRegistrationFault.None;
                var row = ep.AddUnpublished(s, a); ep.RetireUnpublished(row, s, a);
            }
            owner.Dispose(); Check(p.Source.Captured!.Recovered_ReferenceCountAt20 == 1 && p.Source.Captured.NewOwnershipDropped && p.Source.Captured.Recovered_ValueAt98 is null, "failed/unentered Init fixture keeps direct Destructor semantics");
        }
    }
    private static void SessionExitAndFdReuse()
    {
        using var host = new Host(); using var peer = new Peer(host); using var arena = new NewUnpublishedAsyncArena(); var owner = arena.NewConstruct();
        NewEpollRegistration row;
        using (var ep = host.Acceptor.New_BorrowEpollRegistrationSession())
        {
            using (var a = peer.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(owner)) row = ep.AddUnpublished(s, a);
        }
        Check(row.DeleteReturned && row.DeleteResult == 0 && row.Body is null && row.Candidate is null && peer.Probe.DisposeTransitions == 0, "session exit actually retires unpublished registration only");
        owner.Dispose();
        var second = arena.NewConstruct();
        using (var ep = host.Acceptor.New_BorrowEpollRegistrationSession())
        {
            using (var a = peer.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(second)) row = ep.AddUnpublished(s, a);
            peer.Candidate.Dispose();
            var sockets = new List<Socket>(); Socket? reused = null;
            try
            {
                for (int i = 0; i < 64; i++)
                {
                    var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); sockets.Add(socket);
                    if (checked((int)socket.SafeHandle.DangerousGetHandle()) == peer.Fd) { reused = socket; break; }
                }
                Check(reused is not null, "OS naturally reused retired candidate integer without closing stdin");
                ep.Dispose();
                Check(!row.DeleteCallStarted && !row.DeleteReturned && row.State == NewEpollRegistrationState.RetiredUncertain && row.Retirement == NewEpollRetirementReason.CandidateRetired, "retired actual owner never authorizes DEL by stale fd");
                Check(!reused!.SafeHandle.IsClosed && Fcntl(peer.Fd, 1, 0) != -1 && row.Body is null && row.Candidate is null, "new actual fd owner remains open and old strong bindings cleared");
            }
            finally { foreach (var socket in sockets) socket.Dispose(); }
        }
        second.Dispose();
    }
    private static void BoundedUncertainRecords()
    {
        using var host = new Host(); using var arena = new NewUnpublishedAsyncArena();
        using var ep = host.Acceptor.New_BorrowEpollRegistrationSession(); var keys = new HashSet<long>();
        for (int i = 0; i < NewEpollRegistry.Limit; i++)
        {
            using var peer = new Peer(host); var owner = arena.NewConstruct();
            using (var a = peer.Candidate.NewBorrowForAsyncResources())
            using (var s = arena.NewBorrowForResources(owner))
            {
                var row = ep.AddUnpublished(s, a); Check(keys.Add(row.Key), "every actual key remains unique");
                NewNativeEpollEvent unused = default;
                Check(Control(host.Epoll, 2, peer.Fd, ref unused) == 0, "test removes own entry");
                ep.RetireUnpublished(row, s, a);
                Check(row.DeleteReturned && row.DeleteError == 2 && row.Body is null && row.Candidate is null, "actual failed DEL retained without strong source owners");
            }
            owner.Dispose();
        }
        Check(ep.NewOccupiedForTest == 32 && arena.NewLiveObjects == 0, "uncertain diagnostics count while source body budget is returned");
        using var extra = new Peer(host); var last = arena.NewConstruct();
        using (var a = extra.Candidate.NewBorrowForAsyncResources())
        using (var s = arena.NewBorrowForResources(last))
        {
            Throws<InvalidOperationException>(() => ep.AddUnpublished(s, a), "32 retained records refuse before ADD");
            Check(s.NewSnapshotForTest.References == 1 && s.NewSnapshotForTest.Descriptor == -1 && extra.Probe.DisposeTransitions == 0, "budget refusal preserves actual caller resources");
        }
        last.Dispose();
    }
    private static void SurfaceAndDefaultContext()
    {
        Check(Marshal.SizeOf<NewNativeEpollEvent>() == 12 && Marshal.OffsetOf<NewNativeEpollEvent>(nameof(NewNativeEpollEvent.Key)).ToInt32() == 4, "actual packed event ABI");
        Check(typeof(NewEpollRegistry).IsNotPublic && typeof(NewEpollRegistration).IsNotPublic && typeof(Recovered_KG_SocketServerAcceptor).GetMethod("New_BorrowEpollRegistrationSession") is null, "no public registration/ready entry");
        var other = new AssemblyLoadContext("epoll refusal fixture", isCollectible: true);
        try
        {
            var assembly = other.LoadFromAssemblyPath(typeof(NewEpollIdentitySequence).Assembly.Location);
            var method = assembly.GetType(typeof(NewEpollIdentitySequence).FullName!)!.GetMethod("RequireDefaultAssembly", BindingFlags.Static | BindingFlags.NonPublic)!;
            try { method.Invoke(null, null); throw new Exception("Expected nondefault refusal"); }
            catch (TargetInvocationException e) { Check(e.InnerException is PlatformNotSupportedException, "nondefault context refuses before key allocation or native registration"); }
        }
        finally { other.Unload(); }
        // Labelled arithmetic model only. Never reset or backdate the actual counter.
        Check(long.MaxValue > 0 && checked(long.MaxValue - 1 + 1) == long.MaxValue, "last representable positive identity model");
        Throws<OverflowException>(() => { long value = long.MaxValue; _ = checked(value + 1); }, "identity overflow model must refuse, never wrap");
    }
    private static void ConcurrentAcceptorClose()
    {
        using var host = new Host(); using var peer = new Peer(host); using var arena = new NewUnpublishedAsyncArena(); var owner = arena.NewConstruct();
        var ep = host.Acceptor.New_BorrowEpollRegistrationSession(); NewEpollRegistration row;
        using (var a = peer.Candidate.NewBorrowForAsyncResources())
        using (var s = arena.NewBorrowForResources(owner)) row = ep.AddUnpublished(s, a);
        using var began = new ManualResetEventSlim();
        var close = Task.Run(() => { began.Set(); host.Dispose(); });
        Check(began.Wait(TimeSpan.FromSeconds(5)), "other thread entered actual acceptor Dispose");
        Check(!close.Wait(TimeSpan.FromMilliseconds(50)), "actual registration session gate prevents concurrent close");
        ep.Dispose();
        Check(close.Wait(TimeSpan.FromSeconds(5)), "actual close completes after session retirement and release");
        Check(row.DeleteReturned && row.DeleteResult == 0 && row.EpollClose.Returned && row.EpollClose.Result == 0, "session retires before actual epoll close, no long-lived syscall borrow");
        Check(peer.Probe.DisposeTransitions == 0 && Fcntl(peer.Fd, 1, 0) != -1, "acceptor close does not own accepted candidate lifetime");
        owner.Dispose();
    }
    private static void Main()
    {
        Run("actual ADD, copied kernel identity, Init and source Release order", NormalAndSourceOrder);
        Run("successful DEL stale events and foreign actual owners", StaleAndForeign);
        Run("real EEXIST and ENOENT preserve native provenance", ActualNativeErrors);
        Run("reentry, wrong thread and acquisition failure prefixes", ReentryThreadAndFaults);
        Run("session cleanup and natural fd reuse protection", SessionExitAndFdReuse);
        Run("bounded uncertain records without source owner retention", BoundedUncertainRecords);
        Run("internal surface, packed ABI and default-context refusal", SurfaceAndDefaultContext);
        Run("concurrent acceptor close waits for actual registration scope", ConcurrentAcceptorClose);
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions / {actualCandidates} actual own-loopback candidates");
    }
}
