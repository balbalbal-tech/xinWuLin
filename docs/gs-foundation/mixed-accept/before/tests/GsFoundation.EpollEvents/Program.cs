using System.Net.Sockets;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS;
using Scope = Jianxia2.Server.GS.Recovered_KG_SocketServerAcceptor.NewEpollEventScope;

internal static class Program
{
    private static int assertions, scenarios, clients;
    private static bool naturalDescriptorReuse;
    private static void Check(bool value, string why)
    { Interlocked.Increment(ref assertions); if (!value) throw new Exception(why); }
    private static void Run(string name, Action action) { action(); scenarios++; Console.WriteLine("PASS " + name); }
    private static T Throws<T>(Action action, string why) where T : Exception
    { try { action(); } catch (T failure) { Check(true, why); return failure; } throw new Exception("Expected " + typeof(T).Name + ": " + why); }
    [DllImport("libc.so.6", EntryPoint = "epoll_ctl", SetLastError = true)]
    private static extern int Control(int epoll, int command, int fd, ref NewNativeEpollEvent item);
    [StructLayout(LayoutKind.Sequential)]
    private struct PollFd { internal int Descriptor; internal short Events, Returned; }
    [DllImport("libc.so.6", EntryPoint = "poll", SetLastError = true)]
    private static extern int Poll(ref PollFd item, nuint count, int timeout);

    private sealed class Host : IDisposable
    {
        internal readonly NewAcceptorProbe Startup = new();
        internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
        internal Host()
        { Check(Recovered_KG_SocketServerAcceptor.New_InitForTest("127.0.0.1", 0, 8, 8192, 1048576, 0, 2, out var a, Startup) == 1, "actual own loopback listener and epoll"); Acceptor = a!; }
        internal Socket Connect()
        {
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { ReceiveTimeout = 5000 };
            socket.Connect(Acceptor.New_CopyLocalEndPoint()); clients++; return socket;
        }
        public void Dispose() => Acceptor.Dispose();
    }
    private sealed class Peer : IDisposable
    {
        internal readonly Socket Client;
        internal readonly NewFormalAcceptProbe Probe = new();
        internal readonly NewLinuxInstalledAsyncOwner Owner;
        internal NewFormalOwnershipState State => Owner.NewStateForTest;
        internal KG_AsyncSocketStream Body => Probe.Construction.Source.Captured!;
        internal int Descriptor => checked((int)Probe.Accept.AcceptedHandle!.DangerousGetHandle());
        internal Peer(Host host)
        {
            Client = host.Connect();
            Check(host.Acceptor.NewAcceptFormal(out var owner, Probe) == 1 && owner is not null, "real formal accept/setup/ADD/samebodyInit/transfer"); Owner = owner!;
            byte[] setup = new byte[44]; int read = 0;
            while (read < setup.Length) { int n = Client.Receive(setup.AsSpan(read)); if (n == 0) throw new Exception("setup EOF"); read += n; }
            Check(setup[0] == 44 && setup[1] == 0 && setup[2] == 0x20 && setup[3] == 0, "actual mode0 setup44 on own peer");
        }
        internal void SendByte()
        {
            Check(Client.Send(new byte[] { 0x41 }) == 1, "real own-loopback readable edge");
            PollFd item = new() { Descriptor = Descriptor, Events = 1 };
            Check(Poll(ref item, 1, 1000) == 1 && (item.Returned & 1) != 0, "test-only poll observes actual data without consuming epoll edge");
        }
        public void Dispose() { Owner.Dispose(); Client.Dispose(); }
    }
    private static byte[] Bytes(NewNativeEpollEvent[] values) => MemoryMarshal.AsBytes(values.AsSpan()).ToArray();
    private static Scope Readable(Host host, int capacity, NewEpollEventProbe? probe = null)
    {
        for (int i = 0; i < 200; i++)
        {
            var scope = probe is null ? host.Acceptor.NewBorrowEpollEvents() : host.Acceptor.NewBorrowEpollEventsForTest(probe);
            try { if (scope.Recovered_ReadFresh(capacity) != 1) throw new Exception("unexpected actual wait error"); if (scope.Count > 0) return scope; }
            catch { scope.Dispose(); throw; }
            scope.Dispose(); Thread.Sleep(1); // Test deadline only; actual native timeout stays0.
        }
        throw new TimeoutException("Own loopback never became readable");
    }

    private static void PackedStorage()
    {
        Check(Marshal.SizeOf<NewNativeEpollEvent>() == 12 && Marshal.OffsetOf<NewNativeEpollEvent>(nameof(NewNativeEpollEvent.Key)).ToInt32() == 4, "packed12 actual ABI and unaligned data64");
        var vector = new NewAcceptorContainer();
        vector.NewResizeEvents(4, null); Check(vector.Count == 4 && vector.Capacity == 4 && vector.NewCopyKnownForTest().All(x => x == 1), "fresh real allocation and source zero-fill");
        vector.Storage[0] = new() { Events = 0x11223344, Key = 0x8877665544332211 };
        byte[] expected = [0x44,0x33,0x22,0x11,0x11,0x22,0x33,0x44,0x55,0x66,0x77,0x88];
        Check(Bytes(vector.Storage).Take(12).SequenceEqual(expected), "actual packed bytes retain all high key bits");
        var backing = vector.Storage; var prior = Bytes(backing);
        vector.NewResizeEvents(4, null); Check(ReferenceEquals(backing, vector.Storage) && Bytes(backing).SequenceEqual(prior), "equal resize preserves existing event bytes");
        vector.NewResizeEvents(1, null); Check(vector.Count == 1 && vector.Capacity == 4 && Bytes(backing).SequenceEqual(prior), "shrink retains allocation and dropped bytes");
        vector.Storage[2] = new() { Events = uint.MaxValue, Key = ulong.MaxValue };
        vector.NewResizeEvents(3, null); Check(ReferenceEquals(backing, vector.Storage) && Bytes(backing).Take(12).SequenceEqual(expected) && vector.Storage[2].Events == 0 && vector.Storage[2].Key == 0, "in-place regrowth fills only new tail");
        vector.Clear(); Check(vector.Count == 0 && vector.Capacity == 4 && Bytes(backing).Take(12).SequenceEqual(expected), "Clear retains real packed backing and bytes");
        vector.NewResizeEvents(2, null); Check(Bytes(backing).Take(24).All(x => x == 0), "regrowth after Clear reinitializes new logical elements");
        var large = new NewAcceptorContainer(); large.NewResizeEvents(31, null); var old = large.Storage;
        large.Storage[0] = new() { Events = 7, Key = 0xfedcba9876543210 }; large.NewResizeEvents(32, null);
        Check(large.Count == 32 && large.Capacity == 62 && Bytes(large.Storage).Length == 744 && !ReferenceEquals(old, large.Storage), "31-to32 has actual capacity62/backing744");
        Check(large.Storage[0].Key == 0xfedcba9876543210 && large.Storage[31].Key == 0 && large.NewCopyKnownForTest().Take(384).All(x => x == 1) && large.NewCopyKnownForTest().Skip(384).All(x => x == 0), "copied prefix, filled tail, unused capacity unknown");
        Throws<ArgumentOutOfRangeException>(() => large.NewResizeEvents(33, null), "NEW logical limit distinct from retained capacity62");
        Check(large.Count == 32 && large.Capacity == 62, "unsupported growth preserves actual state");
    }
    private static void ScratchFailurePrefixes()
    {
        foreach (var fault in new[] { NewEpollEventFault.BeforeScratchAllocation, NewEpollEventFault.AfterScratchAllocation,
            NewEpollEventFault.BeforeTailFill, NewEpollEventFault.AfterTailFill, NewEpollEventFault.AfterPrefixCopy, NewEpollEventFault.AfterScratchCommit })
        {
            var vector = new NewAcceptorContainer(); vector.NewResizeEvents(2, null); vector.Storage[0] = new() { Events = 17, Key = 29 };
            var old = vector.Storage; var probe = new NewEpollEventProbe { Fault = fault };
            Throws<NewEpollEventInjectedException>(() => vector.NewResizeEvents(3, probe), "actual scratch allocation/fill/copy boundary " + fault);
            bool committed = fault == NewEpollEventFault.AfterScratchCommit;
            Check(vector.Count == (committed ? 3 : 2) && vector.Capacity == (committed ? 4 : 2) && ReferenceEquals(vector.Storage, old) != committed, "scratch preserves actual commit prefix");
            Check(vector.Storage[0].Events == 17 && vector.Storage[0].Key == 29, "failed growth retains the same original prefix");
        }
        var inPlace = new NewAcceptorContainer(); inPlace.NewResizeEvents(4, null); inPlace.NewResizeEvents(1, null); inPlace.Storage[1].Key = ulong.MaxValue;
        Throws<NewEpollEventInjectedException>(() => inPlace.NewResizeEvents(2, new() { Fault = NewEpollEventFault.AfterTailFill }), "in-place fill completed before end update");
        Check(inPlace.Count == 1 && inPlace.Capacity == 4 && inPlace.Storage[1].Key == 0, "filled bytes remain real even while logical count preserves old end");
    }
    private static void EmptyAndAdmission()
    {
        using var host = new Host(); using var scope = host.Acceptor.NewBorrowEpollEvents();
        foreach (int bad in new[] { -1, 0, 33 }) Throws<ArgumentOutOfRangeException>(() => scope.Recovered_ReadFresh(bad), "NEW capacity admission before actual attempt");
        Check(!scope.NewSnapshotForTest.Attempted, "admission does not consume the read attempt");
        Check(scope.Recovered_ReadFresh(7) == 1 && scope.Count == 0, "real timeout0 returns empty source success1");
        var snapshot = scope.NewSnapshotForTest;
        Check(snapshot.WaitStarted && snapshot.WaitReturned && snapshot.NativeResult == 0 && snapshot.SourceReturn == 1 && snapshot.ScratchCount == 7 && snapshot.ScratchCapacity == 7, "scratch Count stays7 while native N0/outputcount0");
        Check(scope.NewCopyScratchKnownForTest().All(x => x == 0), "native write region stays conservative unknown beyond returned events");
        Throws<InvalidOperationException>(() => scope.Recovered_ReadFresh(3), "second wait cannot overwrite this scope's buffer");
        Check(scope.NewSnapshotForTest == snapshot, "repeat admission preserves prior result and scratch");
        Throws<ArgumentOutOfRangeException>(() => scope.GetBorrowed(0), "empty output grants no body token");
    }
    private static void RealReadAndNoOwnership()
    {
        using var host = new Host(); using var peer = new Peer(host); var before = peer.Body.Snapshot(); var known = peer.Body.NewCopyKnownness(); peer.SendByte();
        Scope.NewBorrowedEpollEvent item; NewCopiedEpollEvent copied;
        using (var scope = Readable(host, 5))
        {
            Check(scope.Count == 1 && scope.NewSnapshotForTest.NativeResult == 1 && scope.NewSnapshotForTest.ScratchCount == 5, "actual N1 independent of scratch Count5");
            item = scope.GetBorrowed(0); copied = item.CopyRaw();
            Check((copied.Flags & 1) != 0 && copied.Key == unchecked((ulong)peer.State.Registration!.Key), "actual kernel flags/key identify the registered peer");
            Check(item.InspectLive(out var facts) == NewEpollEventObservation.LiveInstalled && facts.ReceiveBufferSize == 8192 && facts.Consumed == 0 && facts.Received == 0, "fixed inspection observes the actual still-unread initialized stream");
            Check(peer.Body.Snapshot() == before && peer.Body.NewCopyKnownness().SequenceEqual(known), "event inspection creates no source writes or reference changes");
            var mask = scope.NewCopyScratchKnownForTest(); Check(mask.Take(12).All(x => x == 1) && mask.Skip(12).All(x => x == 0), "only returned packed entry becomes known");
        }
        Throws<ObjectDisposedException>(() => item.CopyRaw(), "old record cannot read through ended scope");
        Throws<ObjectDisposedException>(() => item.InspectLive(out _), "old record cannot borrow body after scope Dispose");
        Check(copied.Key != 0 && peer.Body.Recovered_ReferenceCountAt20 == 1 && peer.State.Registration!.State == NewEpollRegistrationState.Installed && peer.Probe.Release.Decrements == 0, "copied scalar survives; scope Dispose performs no Release/DEL");
        using var again = host.Acceptor.NewBorrowEpollEvents(); Check(again.Recovered_ReadFresh(5) == 1 && again.Count == 0, "actual EPOLLET unread edge is not a fabricated repeated event");
    }
    private static void ReentrancyAndThreadRules()
    {
        using var host = new Host(); using var peer = new Peer(host); using var queued = host.Connect(); peer.SendByte();
        using (var scope = Readable(host, 2))
        {
            var record = peer.State.Registration!; int descriptor = peer.Descriptor;
            Throws<InvalidOperationException>(() => peer.Owner.Dispose(), "installed Release refuses before retirement");
            Check(record.State == NewEpollRegistrationState.Installed && !record.DeleteCallStarted && !peer.State.PendingFailure && peer.State.CleanupFailure is null && peer.Body.Recovered_ReferenceCountAt20 == 1 && peer.Descriptor == descriptor, "admission leaves registration/ref/fd and failure journal unchanged");
            Throws<InvalidOperationException>(() => host.Dispose(), "same-thread shutdown refuses before closed state");
            Throws<InvalidOperationException>(() => host.Acceptor.NewBorrowEpollEvents(), "no nested event scope");
            Throws<InvalidOperationException>(() => host.Acceptor.New_BorrowEpollRegistrationSession(), "no registration during event borrow");
            Throws<InvalidOperationException>(() => NewLinuxFormalAccept.Recovered_AcceptOne(host.Acceptor, out _), "formal admission refuses before new reservation");
            Throws<InvalidOperationException>(() => NewLinuxAcceptCandidate.TryAccept(host.Acceptor, out _, out _), "raw candidate admission refuses before accept");
            Throws<InvalidOperationException>(() => NewLinuxAcceptBatch.Recovered_AcceptFreshBatch(host.Acceptor, 1, out _), "batch admission refuses");
            Throws<InvalidOperationException>(() => NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor), "retry refuses without changing pending ownership");
            Task.Run(() => Throws<InvalidOperationException>(() => scope.Dispose(), "wrong-thread Dispose leaves active scope intact")).GetAwaiter().GetResult();
            Check(scope.GetBorrowed(0).InspectLive(out _) == NewEpollEventObservation.LiveInstalled && host.Acceptor.NewFormalOccupiedForTest == 1, "original thread still has same live event and no phantom reservation");
        }
        Check(NewLinuxAcceptCandidate.TryAccept(host.Acceptor, out var accepted, out _) == NewAcceptCandidateStatus.Candidate && accepted is not null, "queued own client was not consumed by rejected admission"); accepted!.Dispose();
    }
    private static void MultipleActualEntries()
    {
        using var host = new Host(); using var first = new Peer(host); using var second = new Peer(host); using var third = new Peer(host);
        Peer[] peers = [first, second, third]; foreach (var peer in peers) peer.SendByte();
        var actualKeys = new HashSet<ulong>();
        using (var scope = Readable(host, 2))
        {
            Check(scope.Count == 2 && scope.NewSnapshotForTest.NativeResult == 2 && scope.NewSnapshotForTest.ScratchCount == 2, "real maxevents2 writes two adjacent packed12 entries");
            for (int i = 0; i < 2; i++)
            {
                var item = scope.GetBorrowed(i); actualKeys.Add(item.CopyRaw().Key);
                Check(item.InspectLive(out var facts) == NewEpollEventObservation.LiveInstalled && facts.ReceiveBufferSize == 8192, "each adjacent entry resolves its actual same body");
            }
            Check(scope.NewCopyRowsForTest().Skip(2).All(row => !row.FlagsKnown && !row.KeyKnown), "uncounted output slots remain source-unknown");
        }
        using (var tail = Readable(host, 4))
        {
            Check(tail.Count == 1 && tail.NewSnapshotForTest.NativeResult == 1 && tail.NewSnapshotForTest.ScratchCount == 4, "remaining real edge keeps outputN1 separate from resized Count4");
            actualKeys.Add(tail.GetBorrowed(0).CopyRaw().Key);
        }
        Check(actualKeys.SetEquals(peers.Select(peer => unchecked((ulong)peer.State.Registration!.Key))), "actual ordered copies contain each of the three unique owning bindings once");
        Check(peers.All(peer => peer.Body.Recovered_ReferenceCountAt20 == 1 && peer.Probe.Release.Decrements == 0), "multiple borrowed records consume no installed source references");
    }
    private static void CopiedIdentityAndUnknownKernelKey()
    {
        using var host = new Host(); using var peer = new Peer(host); using var other = new Host(); using var otherPeer = new Peer(other); peer.SendByte(); otherPeer.SendByte();
        NewCopiedEpollEvent foreign;
        using (var first = Readable(other, 2)) foreign = first.GetBorrowed(0).CopyRaw();
        using (var scope = Readable(host, 2))
        {
            var own = scope.GetBorrowed(0).CopyRaw();
            Check(scope.NewObserveCopiedForTest(foreign) == NewEpollEventObservation.ForeignOwner, "copied event from another actual acceptor refuses");
            Check(scope.NewObserveCopiedForTest(own with { Generation = foreign.Generation }) == NewEpollEventObservation.ForeignGeneration, "other actual generation cannot resolve same-owner key");
            Check(scope.NewObserveCopiedForTest(own with { Key = foreign.Key }) == NewEpollEventObservation.Unknown, "process-unique foreign key cannot alias this body");
        }
        // Test-only real MOD of this owned registration, producing a kernel event
        // with high key bits; no public raw fd or replacement ownership exists.
        NewNativeEpollEvent item = new() { Events = 0x80000001, Key = 0xfedcba9876543210 };
        Check(Control(host.Startup.EpollDescriptor!.Value, 3, peer.Descriptor, ref item) == 0, "real own-registration MOD creates opaque unknown key");
        using (var unknown = Readable(host, 3))
        {
            var record = unknown.GetBorrowed(0);
            Check(record.CopyRaw().Key == item.Key && unknown.Count == 1, "native unknown key and actual event count preserved");
            Check(record.InspectLive(out _) == NewEpollEventObservation.Unknown && peer.Body.Recovered_ReferenceCountAt20 == 1, "unknown key does not mint live access or ownership");
        }
    }
    private static void ActualCleanedBodyAndForeignPair()
    {
        using var host = new Host(); using var peer = new Peer(host); using var second = new Peer(host); peer.SendByte(); NewCopiedEpollEvent old;
        using (var scope = Readable(host, 2)) old = scope.GetBorrowed(0).CopyRaw();
        using (var access = second.State.Candidate!.NewBorrowInstalledResources(second.State.Ownership!))
        using (var body = second.State.Ownership!.Borrow())
        {
            Throws<InvalidOperationException>(() => access.NewRequireLiveEvent(peer.State.Ownership!, peer.State.Registration!), "actual foreign installed candidate/authority refuses");
            Throws<InvalidOperationException>(() => body.NewInspectLiveEvent(second.State.Ownership, peer.State.Candidate!, second.Descriptor), "actual foreign candidate/body pair refuses");
        }
        // Isolated internal resource fixture: execute actual matching UnInit,
        // preserving ref1 so the unchanged installed Release can still finish.
        using (var access = peer.State.Candidate!.NewBorrowInstalledResources(peer.State.Ownership!))
        using (var body = peer.State.Ownership!.Borrow())
            Check(NewLinuxAsyncResourceCore.Recovered_UnInit(body, access) == 1, "actual completed UnInit fixture");
        using (var scope = host.Acceptor.NewBorrowEpollEvents())
        {
            Throws<InvalidOperationException>(() => scope.NewObserveCopiedForTest(old), "cleanup-capable owner cannot become live event body again");
            Check(peer.Body.Recovered_ReferenceCountAt20 == 1 && peer.Body.Recovered_DescriptorAt28 == -1 && peer.Body.NewOwnedReceiveBuffer is null, "rejected event observation does not mutate cleanup prefix");
        }
        peer.Owner.Dispose(); Check(peer.Body.NewOwnershipDropped && peer.Probe.Release.Decrements == 1, "cleanup authority remains usable after live-event refusal");
    }
    private static void ReadFailurePrefixes()
    {
        foreach (var fault in new[] { NewEpollEventFault.AfterResize, NewEpollEventFault.BeforeWait, NewEpollEventFault.AfterWaitReturned,
            NewEpollEventFault.AfterOutputFlags, NewEpollEventFault.AfterOutputKey, NewEpollEventFault.AfterOutputCount, NewEpollEventFault.BeforeReadReturn })
        {
            using var host = new Host(); using var peer = new Peer(host); peer.SendByte(); var probe = new NewEpollEventProbe { Fault = fault };
            using var scope = host.Acceptor.NewBorrowEpollEventsForTest(probe);
            Throws<NewEpollEventInjectedException>(() => scope.Recovered_ReadFresh(3), "actual event read prefix " + fault);
            var snapshot = scope.NewSnapshotForTest; bool returned = fault >= NewEpollEventFault.AfterWaitReturned;
            bool counted = fault >= NewEpollEventFault.AfterOutputCount;
            Check(snapshot.ScratchCount == 3 && snapshot.SourceReturn is null && snapshot.SourceCount == (counted ? 1 : 0) && snapshot.WaitReturned == returned, "failure preserves exact real scratch/read/output prefix without source success");
            if (returned)
            {
                Check(snapshot.NativeResult == 1 && scope.NewCopyScratchForTest()[0].Key == unchecked((ulong)peer.State.Registration!.Key), "actual kernel result retained before injected failure");
                Check(scope.NewCopyScratchKnownForTest().Take(12).All(x => x == 1) && scope.NewCopyScratchKnownForTest().Skip(12).All(x => x == 0), "actual successful returned-byte knownness committed before observation fault");
            }
            var row = scope.NewCopyRowsForTest()[0];
            Check(row.FlagsKnown == (fault >= NewEpollEventFault.AfterOutputFlags) && row.KeyKnown == (fault >= NewEpollEventFault.AfterOutputKey), "source flags/key writes remain distinct before count");
            if (counted) Check(scope.GetBorrowed(0).InspectLive(out _) == NewEpollEventObservation.LiveInstalled, "fully counted prefix remains actual nonowning access inside its scope");
            else Throws<ArgumentOutOfRangeException>(() => scope.GetBorrowed(0), "uncounted partial row grants no event token");
            Throws<InvalidOperationException>(() => scope.Recovered_ReadFresh(2), "failed admitted attempt cannot overwrite actual prefix");
            Check(scope.NewSnapshotForTest == snapshot && peer.Body.Recovered_ReferenceCountAt20 == 1 && peer.Probe.Release.Decrements == 0, "retry admission and scope failure do not consume source ownership");
        }
    }
    private static void ConcurrentShutdownAndRelease()
    {
        using var host = new Host(); using var peer = new Peer(host); peer.SendByte(); var scope = Readable(host, 2); var record = scope.GetBorrowed(0);
        using var began = new ManualResetEventSlim(); var release = Task.Run(() => { began.Set(); peer.Owner.Dispose(); });
        Check(began.Wait(TimeSpan.FromSeconds(5)) && !release.Wait(50), "other-thread Release waits for actual event scope");
        Check(!peer.State.PendingFailure && record.InspectLive(out _) == NewEpollEventObservation.LiveInstalled, "blocked release has not retired current event");
        scope.Dispose(); Check(release.Wait(TimeSpan.FromSeconds(5)), "Release completes after borrow ends"); release.GetAwaiter().GetResult();
        Check(peer.Body.NewOwnershipDropped && peer.Probe.Release.Decrements == 1, "source reference released once after actual borrow lifetime");
        Throws<ObjectDisposedException>(() => record.InspectLive(out _), "ended borrowed record refuses after real Drop");
        using var next = new Peer(host); next.SendByte(); var second = Readable(host, 2); var copied = second.GetBorrowed(0).CopyRaw();
        using var starting = new ManualResetEventSlim(); var shutdown = Task.Run(() => { starting.Set(); host.Dispose(); });
        Check(starting.Wait(TimeSpan.FromSeconds(5)) && !shutdown.Wait(50), "other-thread epoll shutdown waits for event scope");
        second.Dispose(); Check(shutdown.Wait(TimeSpan.FromSeconds(5)), "shutdown proceeds after event scope unlock"); shutdown.GetAwaiter().GetResult();
        Check(next.Body.Recovered_ReferenceCountAt20 == 1 && copied.Key != 0, "shutdown invalidates event generation without consuming installed reference");
        Throws<ObjectDisposedException>(() => host.Acceptor.NewBorrowEpollEvents(), "closed generation refuses new read");
        next.Owner.Dispose(); Check(next.Body.NewOwnershipDropped && next.Probe.Release.Decrements == 1, "matching installed cleanup still works after epoll shutdown");
    }
    private static void StaleKeyAndFdReuse()
    {
        using var host = new Host(); var old = new Peer(host); old.SendByte(); NewCopiedEpollEvent copied;
        using (var scope = Readable(host, 1)) copied = scope.GetBorrowed(0).CopyRaw();
        int descriptor = old.Descriptor; old.Dispose();
        for (int i = 0; i < 8; i++)
        {
            using var peer = new Peer(host); naturalDescriptorReuse |= peer.Descriptor == descriptor; peer.SendByte();
            using (var scope = Readable(host, 2))
            {
                var item = scope.GetBorrowed(0); Check(item.CopyRaw().Key != copied.Key && item.InspectLive(out _) == NewEpollEventObservation.LiveInstalled, "new actual body has a never-reused key");
                Check(scope.NewObserveCopiedForTest(copied) is NewEpollEventObservation.Unknown or NewEpollEventObservation.Retired, "late old copied event never resolves into new connection");
                old.Owner.Dispose(); // Completed wrapper metadata only; cannot reclose a reused integer.
                Check(item.InspectLive(out _) == NewEpollEventObservation.LiveInstalled && peer.Probe.Accept.DisposeTransitions == 0, "old completed owner cannot close the new event body");
            }
        }
        Check(old.Probe.Release.Decrements == 1 && old.Probe.Accept.DisposeTransitions == 1, "old descriptor/reference retired exactly once");
    }
    private static void Main()
    {
        Run("packed storage, source resize, unknown capacity bytes", PackedStorage);
        Run("actual allocation/fill/copy failure prefixes", ScratchFailurePrefixes);
        Run("real empty wait, scratch Count and repeat admission", EmptyAndAdmission);
        Run("real returned event and nonowning scoped observation", RealReadAndNoOwnership);
        Run("multiple actual packed entries and independent maxevents", MultipleActualEntries);
        Run("reentrant cleanup/admission and creating-thread rules", ReentrancyAndThreadRules);
        Run("foreign identity and real opaque high-bit kernel key", CopiedIdentityAndUnknownKernelKey);
        Run("actual cleaned body and foreign pair refusal", ActualCleanedBodyAndForeignPair);
        Run("real wait and source-row failure prefixes", ReadFailurePrefixes);
        Run("concurrent Release/shutdown and post-shutdown cleanup", ConcurrentShutdownAndRelease);
        Run("late copied keys and natural descriptor reuse", StaleKeyAndFdReuse);
        Console.WriteLine($"OBSERVED naturalDescriptorReuse={naturalDescriptorReuse}; native negative wait/EINTR not forced");
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions / {clients} actual own-loopback clients");
    }
}
