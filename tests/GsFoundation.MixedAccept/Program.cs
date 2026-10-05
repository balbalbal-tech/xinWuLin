using System.Net.Sockets;
using System.Runtime.InteropServices;
using Jianxia2.Server.GS;

internal static class Program
{
    private static int assertions, scenarios, clients;
    private static void Check(bool value, string why)
    { Interlocked.Increment(ref assertions); if (!value) throw new Exception(why); }
    private static T Throws<T>(Action action, string why) where T : Exception
    { try { action(); } catch (T error) { Check(true, why); return error; } throw new Exception("Expected " + typeof(T).Name + ": " + why); }
    private static void Run(string name, Action action) { action(); scenarios++; Console.WriteLine("PASS " + name); }
    [DllImport("libc.so.6", EntryPoint = "epoll_ctl", SetLastError = true)]
    private static extern int Control(int epoll, int command, int fd, ref NewNativeEpollEvent item);
    [DllImport("libc.so.6", EntryPoint = "fcntl", SetLastError = true)]
    private static extern int GetFd(int fd, int command);
    [StructLayout(LayoutKind.Sequential)]
    private struct PollFd { internal int Descriptor; internal short Events, Returned; }
    [DllImport("libc.so.6", EntryPoint = "poll", SetLastError = true)]
    private static extern int Poll(ref PollFd item, nuint count, int timeout);
    private sealed class Host : IDisposable
    {
        internal readonly NewAcceptorProbe Startup = new();
        internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
        internal Host(int quota = 8)
        { Check(Recovered_KG_SocketServerAcceptor.New_InitForTest("127.0.0.1", 0, quota, 8192, 1048576, 0, 2, out var owner, Startup) == 1, "actual own-loopback startup"); Acceptor = owner!; }
        internal Socket Connect(bool send = false)
        {
            var client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { ReceiveTimeout = 5000 };
            client.Connect(Acceptor.New_CopyLocalEndPoint()); clients++;
            if (send) Check(client.Send(new byte[] { 0x41 }) == 1, "own client queued a real readable byte before accept");
            return client;
        }
        public void Dispose() => Acceptor.Dispose();
    }
    private sealed class Peer : IDisposable
    {
        internal readonly Socket Client;
        internal readonly NewFormalAcceptProbe Probe = new();
        internal readonly NewLinuxInstalledAsyncOwner Owner;
        internal NewFormalOwnershipState State => Owner.NewStateForTest;
        internal int Descriptor => checked((int)Probe.Accept.AcceptedHandle!.DangerousGetHandle());
        internal Peer(Host host, bool send = false)
        { Client = host.Connect(send); Check(host.Acceptor.NewAcceptFormal(out var owner, Probe) == 1, "actual prior formal installed owner"); Owner = owner!; Read44(Client); }
        internal void Send()
        {
            Check(Client.Send(new byte[] { 0x42 }) == 1, "actual existing connection becomes readable");
            PollFd item = new() { Descriptor = Descriptor, Events = 1 };
            Check(Poll(ref item, 1, 1000) == 1 && (item.Returned & 1) != 0, "read-only test poll observes data without consuming epoll edge");
        }
        public void Dispose() { Owner.Dispose(); Client.Dispose(); }
    }
    private static void Read44(Socket client)
    {
        byte[] bytes = new byte[44]; int count = 0;
        while (count < bytes.Length) { int n = client.Receive(bytes.AsSpan(count)); if (n == 0) throw new Exception("setup EOF"); count += n; }
        Check(bytes[0] == 44 && bytes[1] == 0 && bytes[2] == 0x20 && bytes[3] == 0, "real mode0 setup44 observed");
    }
    private static NewFormalAcceptProbe Formal(NewMixedAcceptProbe probe, int index = 0) => probe.Batch.Formal[index];
    private static void AssertReleased(NewFormalAcceptProbe probe, int decrements)
    {
        Check(probe.CapturedState!.Released && !probe.CapturedState.PendingFailure && probe.Accept.AcceptedHandle!.IsClosed &&
            probe.Accept.DisposeTransitions == 1 && probe.Release.Decrements == decrements, "same actual state/handle completed through its correct one-time lifecycle");
    }

    private static void PreparedAndAdmission()
    {
        using var host = new Host();
        foreach (int n in new[] { -1, 0, 33 }) Throws<ArgumentOutOfRangeException>(() => host.Acceptor.NewPrepareMixedAccept(n), "NEW bounded output admission");
        using var operation = host.Acceptor.NewPrepareMixedAccept(3);
        Check(operation.NewSnapshotForTest.Count is null && operation.NewSnapshotForTest.SourceReturn is null, "reserved CLR count is source Unknown");
        Throws<InvalidOperationException>(() => { _ = operation.SourceCount; }, "source count requires actual reset");
        using (var active = host.Acceptor.NewBorrowEpollEvents())
        {
            var before = operation.NewSnapshotForTest;
            Throws<InvalidOperationException>(() => operation.Recovered_RunOnce(), "existing event lease rejects before reset");
            Check(operation.NewSnapshotForTest == before, "pre-admission rejection leaves reserved operation untouched");
        }
        Check(operation.Recovered_RunOnce() == 1 && operation.SourceCount == 0 && operation.AcceptedPrefixCount == 0, "real empty accept then real empty wait returns source1");
        var snapshot = operation.NewSnapshotForTest;
        Check(snapshot.BatchReturn == 1 && snapshot.EventReturn == 1 && snapshot.HelperAttempts == 1 && snapshot.SourceReturn == 1 && operation.NewSameOutputForTest, "provider returns and the one actual output cell are distinct");
        Throws<InvalidOperationException>(() => operation.Recovered_RunOnce(), "repeat execution refuses before any reset/native step");
        Check(operation.NewSnapshotForTest == snapshot, "repeat refusal preserves actual completed prefix");
    }
    private static void FullCapacityShortcut()
    {
        using var host = new Host();
        NewNativeEpollEvent[] oldScratch; byte[] oldKnown;
        using (var warm = host.Acceptor.NewBorrowEpollEvents())
        {
            Check(warm.Recovered_ReadFresh(7) == 1 && warm.Count == 0, "actual retained scratch before full-capacity call");
            oldScratch = warm.NewCopyScratchForTest(); oldKnown = warm.NewCopyScratchKnownForTest();
        }
        using var client = host.Connect(send: true); var probe = new NewMixedAcceptProbe();
        using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(1, probe);
        Check(operation.Recovered_RunOnce() == 1 && operation.SourceCount == 1 && operation.AcceptedPrefixCount == 1, "batch fills actual shared output"); Read44(client);
        var state = operation.NewEventStateForTest!.Value;
        Check(state.Attempted && !state.WaitStarted && !state.WaitReturned && state.NativeResult is null && state.SourceReturn == 1 && state.ScratchCount == 7 && state.ScratchCapacity == 7, "full output returns1 without resize/wait/invalidation");
        Throws<InvalidOperationException>(() => operation.NewGetBorrowedEvent(0), "accepted row is not an event lease");
        operation.NewEndBorrow();
        Check(operation.NewCapturedEventForTest.ReadAttempted && operation.NewCapturedEventForTest.Remaining == 0 && !operation.NewCapturedEventForTest.WaitStarted, "full shortcut capture is not fake kernelN0");
        Check(operation.NewCopyCapturedNativeForTest().Take(oldScratch.Length).SequenceEqual(oldScratch) &&
            operation.NewCopyCapturedKnownForTest().Take(oldKnown.Length).SequenceEqual(oldKnown), "full shortcut preserves actual retained scratch bytes and knownness");
        using (var later = host.Acceptor.NewBorrowEpollEvents())
        {
            Check(later.Recovered_ReadFresh(2) == 1 && later.Count == 1, "full shortcut did not consume the real pending edge");
            Check(later.GetBorrowed(0).CopyRaw().Key == unchecked((ulong)Formal(probe).LastRegistration!.Key), "later actual edge belongs to same accepted body");
        }
        operation.Dispose(); AssertReleased(Formal(probe), 1);
    }
    private static void ExistingBorrowedOnly()
    {
        using var host = new Host(); using var peer = new Peer(host); peer.Send(); var probe = new NewMixedAcceptProbe();
        using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(3, probe);
        Check(operation.Recovered_RunOnce() == 1 && operation.SourceCount == 1 && operation.AcceptedPrefixCount == 0, "no accepted prefix plus actual existing readable event");
        Check(Formal(probe).NativeError == 11 && operation.NewCopyRow(0).Role == NewSocketRowRole.Event && operation.NewInspectBorrowedEvent(0) == NewEpollEventObservation.LiveInstalled, "real EAGAIN is followed by real live-event validation");
        Check(!operation.NewTryTakeAccepted(out var none) && none is null, "borrowed rows never provide owning wrappers");
        var borrowed = operation.NewGetBorrowedEvent(0); var raw = borrowed.CopyRaw();
        operation.Dispose();
        Throws<ObjectDisposedException>(() => borrowed.CopyRaw(), "ending mixed result permanently revokes old scope token");
        Check(raw.Key == unchecked((ulong)peer.State.Registration!.Key) && !peer.State.Released && peer.Probe.Release.Decrements == 0 && GetFd(peer.Descriptor, 1) >= 0, "mixed disposal leaves separately-owned existing connection live");
    }
    private static void SameBodyOwningAndBorrowed()
    {
        using var host = new Host(quota: 1); using var client = host.Connect(send: true); var probe = new NewMixedAcceptProbe();
        using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(3, probe);
        Check(operation.Recovered_RunOnce() == 1 && operation.SourceCount == 2 && operation.AcceptedPrefixCount == 1, "accepted prefix and event append share one actual count"); Read44(client);
        Check(operation.NewSameOutputForTest && probe.Batch.CapturedBatch!.NewSnapshotForTest.SourceCount == 2 && operation.NewEventStateForTest!.Value.SourceCount == 2, "both providers directly observe the same output cell");
        Check(operation.NewCopyRow(0).Role == NewSocketRowRole.Accepted && operation.NewCopyRow(0).Flags == 0x800000 && operation.NewCopyRow(1).Role == NewSocketRowRole.Event, "stage role remains independent of row flags");
        Check(operation.NewEventStateForTest!.Value.ScratchCount == 2 && operation.NewEventStateForTest.Value.NativeResult == 1, "wait receives capacity minus actual prefix");
        Check(operation.NewGetBorrowedEvent(1).CopyRaw().Key == unchecked((ulong)Formal(probe).LastRegistration!.Key) && operation.NewInspectBorrowedEvent(1) == NewEpollEventObservation.LiveInstalled, "same new connection occurs again without another source reference");
        Throws<InvalidOperationException>(() => { _ = probe.Batch.CapturedBatch!.Count; }, "mixed authority is not forged standalone publication");
        Check(operation.NewTryTakeAccepted(out var owner) && owner is not null && !operation.NewTryTakeAccepted(out _), "only the exact one accepted wrapper transfers");
        Throws<InvalidOperationException>(() => owner!.Dispose(), "full-frame observation still forbids caller-style Release");
        Check(!Formal(probe).CapturedState!.PendingFailure && Formal(probe).Release.Decrements == 0, "borrowed frame refusal precedes source cleanup journal");
        operation.NewEndBorrow(); owner!.Dispose(); operation.Dispose(); AssertReleased(Formal(probe), 1);
        Check(operation.SourceCount == 2, "historical combined output count survives container disposal");
    }
    private static void ActualBatchFailureAndRollback(bool injectReleaseFailure)
    {
        using var host = new Host(); using var first = host.Connect(); using var second = host.Connect(); var probe = new NewMixedAcceptProbe();
        Formal(probe, 1).Setup.PauseAfterService = true;
        if (injectReleaseFailure) Formal(probe).Release.Fault = NewAsyncReleaseFault.AfterCommit;
        var worker = Task.Run(() =>
        {
            using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(2, probe);
            if (injectReleaseFailure) Throws<NewAsyncReleaseInjectedException>(() => operation.Recovered_RunOnce(), "actual helper failure plus actual source Release interruption");
            else Check(operation.Recovered_RunOnce() == 0, "actual later helper-1 returns mixed0 after completed source rollback");
            var before = operation.NewSnapshotForTest;
            Check(before.Count == 0 && before.EventReturn is null && !before.EventLeaseActive && before.HelperCaptures == 0, "batch failure skips events and does not invent a helper state");
            Check(operation.NewCopyRow(0).Flags == 0 && operation.NewCopyRow(0).PointerKind == NewBatchPointerKind.SourceNull, "reverse source rollback writes remain in common output");
            if (injectReleaseFailure)
            {
                Check(before.SourceReturn is null && before.BatchReturn is null && before.HeldOwners == 1 && Formal(probe).Release.Decrements == 1, "count0 cannot erase the retained zero-reference cleanup holder");
                Throws<InvalidOperationException>(() => operation.NewTryTakeAccepted(out _), "rollback-pending holder cannot be handed out as a usable connection");
                Check(operation.NewSnapshotForTest.HeldOwners == 1, "rejected take keeps the actual pending-cleanup slot");
                Formal(probe).Release.Fault = NewAsyncReleaseFault.None; host.Dispose();
            }
            else Check(before.SourceReturn == 0 && before.BatchReturn == 0 && before.HeldOwners == 0, "source0 follows actual complete rollback only");
            operation.Dispose(); operation.Dispose();
            Check(operation.NewSnapshotForTest.HeldOwners == 0, "explicit cleanup drains every retained slot even after count0");
        });
        Check(Formal(probe, 1).Setup.AfterReached.Wait(TimeSpan.FromSeconds(5)), "second actual accepted candidate reached setup barrier");
        int fd = checked((int)Formal(probe, 1).Accept.AcceptedHandle!.DangerousGetHandle());
        NewNativeEpollEvent external = new() { Events = 1, Key = 0x7711 };
        Check(Control(host.Startup.EpollDescriptor!.Value, 1, fd, ref external) == 0, "real own-epoll duplicate ADD fixture");
        Formal(probe, 1).Setup.ContinueAfter.Set(); Check(worker.Wait(TimeSpan.FromSeconds(10)), "real source-failure operation finished"); worker.GetAwaiter().GetResult();
        AssertReleased(Formal(probe), 1); AssertReleased(Formal(probe, 1), 0);
        // Failure peers were not read; no failed wire-byte count is claimed.
    }
    private static void RetainedMixedBatchPrefixes()
    {
        foreach (var fault in new[] { NewAcceptBatchFault.AfterHelper, NewAcceptBatchFault.AfterField98, NewAcceptBatchFault.AfterSourceFlags,
            NewAcceptBatchFault.AfterSourceBinding, NewAcceptBatchFault.AfterAppend, NewAcceptBatchFault.BeforePublication })
        {
            using var host = new Host(quota: 1); using var client = host.Connect(); var probe = new NewMixedAcceptProbe(); probe.Batch.Fault = fault;
            using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(2, probe);
            Throws<NewAcceptBatchInjectedException>(() => operation.Recovered_RunOnce(), "mixed batch retains actual NEW failure prefix " + fault);
            bool counted = fault is NewAcceptBatchFault.AfterAppend or NewAcceptBatchFault.BeforePublication;
            var state = operation.NewSnapshotForTest;
            Check(state.Count == (counted ? 1 : 0) && state.AcceptedBoundary == state.Count && state.HasCurrentOwner != counted && state.HeldOwners == (counted ? 1 : 0), "counted/current actual owners remain distinct");
            Check(state.SourceReturn is null && state.BatchReturn is null && state.EventReturn is null && !Formal(probe).Accept.AcceptedHandle!.IsClosed && Formal(probe).Release.Decrements == 0, "mixed NEW exception does not inherit standalone auto-rollback");
            var row = operation.NewCopyRow(0);
            Check(row.FlagsKnown == (fault >= NewAcceptBatchFault.AfterSourceFlags) && (row.PointerKind == NewBatchPointerKind.ManagedBinding) == (fault >= NewAcceptBatchFault.AfterSourceBinding), "actual uncounted source writes remain observable");
            Throws<InvalidOperationException>(() => operation.NewGetBorrowedEvent(0), "accepted/current prefix cannot grant event access");
            probe.Batch.Fault = NewAcceptBatchFault.None; operation.Dispose(); AssertReleased(Formal(probe), 1);
            Check(operation.SourceCount == (counted ? 1 : 0), "NEW owning cleanup keeps retained source history");
        }
    }
    private static void MixedStageFaults()
    {
        foreach (var fault in new[] { NewMixedAcceptFault.AfterCountReset, NewMixedAcceptFault.AfterBatch, NewMixedAcceptFault.BeforeEventAcquire,
            NewMixedAcceptFault.AfterEventAcquire, NewMixedAcceptFault.BeforeRunReturn })
        {
            using var host = new Host(quota: 1); using var client = host.Connect(); var probe = new NewMixedAcceptProbe { Fault = fault };
            using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(3, probe);
            Throws<NewMixedAcceptInjectedException>(() => operation.Recovered_RunOnce(), "actual mixed stage boundary " + fault);
            bool accepted = fault != NewMixedAcceptFault.AfterCountReset;
            var state = operation.NewSnapshotForTest;
            Check(state.Count == (accepted ? 1 : 0) && state.SourceReturn is null && state.HeldOwners == (accepted ? 1 : 0), "stage exception preserves exact owning prefix with no fake combined return");
            Check(state.BatchReturn == (accepted ? 1 : null) && state.EventReturn == (fault == NewMixedAcceptFault.BeforeRunReturn ? 1 : null), "only provider calls that really returned have result values");
            probe.Fault = NewMixedAcceptFault.None; operation.Dispose();
            if (accepted) AssertReleased(Formal(probe), 1);
            if (fault == NewMixedAcceptFault.AfterEventAcquire)
                Check(!operation.NewCapturedEventForTest.ReadAttempted && operation.NewCapturedEventForTest.Remaining is null, "unentered event computation stays Unknown, not CLR0");
        }
    }
    private static void EventPartialWritesAndCapture()
    {
        foreach (var fault in new[] { NewEpollEventFault.AfterWaitReturned, NewEpollEventFault.AfterOutputFlags, NewEpollEventFault.AfterOutputKey,
            NewEpollEventFault.AfterOutputCount, NewEpollEventFault.BeforeReadReturn })
        {
            using var host = new Host(quota: 1); using var client = host.Connect(send: true); var probe = new NewMixedAcceptProbe(); probe.Events.Fault = fault;
            using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(3, probe);
            Throws<NewEpollEventInjectedException>(() => operation.Recovered_RunOnce(), "actual appended-event prefix " + fault);
            bool counted = fault >= NewEpollEventFault.AfterOutputCount;
            var snapshot = operation.NewSnapshotForTest; var row = operation.NewCopyRow(1);
            Check(snapshot.Count == (counted ? 2 : 1) && snapshot.AcceptedBoundary == 1 && snapshot.HeldOwners == 1 && snapshot.BatchReturn == 1 && snapshot.EventReturn is null && snapshot.SourceReturn is null, "NEW event error retains accepted owner and only actual count increments");
            Check(operation.NewCopyRow(0).Flags == 0x800000 && row.FlagsKnown == (fault >= NewEpollEventFault.AfterOutputFlags) && row.KeyKnown == (fault >= NewEpollEventFault.AfterOutputKey), "one shared array preserves accepted prefix and partial event writes");
            Check(operation.NewSameOutputForTest && probe.Batch.CapturedBatch!.NewSnapshotForTest.SourceCount == snapshot.Count, "partial writes are not copied from separate successful outputs");
            if (counted) Check(operation.NewInspectBorrowedEvent(1) == NewEpollEventObservation.LiveInstalled, "only fully counted event prefix can borrow its exact body");
            else Throws<ArgumentOutOfRangeException>(() => operation.NewGetBorrowedEvent(1), "uncounted event row grants no token");
            operation.NewEndBorrow(); var capture = operation.NewCapturedEventForTest;
            Check(capture.WaitReturned && capture.NativeResult == 1 && capture.Remaining == 2 && capture.ScratchCount == 2 && capture.EventSourceReturn is null, "actual native read journal stays distinct from failed source event return");
            ulong key = operation.NewCopyCapturedNativeForTest()[0].Key;
            Check(key == unchecked((ulong)Formal(probe).LastRegistration!.Key) && operation.NewCopyCapturedKnownForTest().Take(12).All(x => x == 1) && operation.NewCopyCapturedKnownForTest().Skip(12).All(x => x == 0), "real kernel bytes/knownness captured in pre-reserved diagnostic storage");
            Check(operation.NewCopyRow(1) == row && Formal(probe).Release.Decrements == 0, "ending borrow changes neither source output nor owning reference");
            if (fault == NewEpollEventFault.BeforeReadReturn)
            {
                using var other = new Peer(host, send: true);
                using (var overwrite = host.Acceptor.NewBorrowEpollEvents())
                    Check(overwrite.Recovered_ReadFresh(1) == 1 && overwrite.Count == 1 && overwrite.GetBorrowed(0).CopyRaw().Key != key, "later real poll overwrites acceptor scratch with another key");
                Check(operation.NewCopyCapturedNativeForTest()[0].Key == key, "previous failed-frame diagnostic does not alias reusable scratch");
                operation.Dispose(); Check(!other.State.Released && other.Probe.Release.Decrements == 0, "mixed disposal cannot consume an unrelated later owner");
            }
            else operation.Dispose();
            AssertReleased(Formal(probe), 1);
        }
    }
    private static void PendingHelperIdentityAndSlotReuse()
    {
        foreach (bool rootCompletesFirst in new[] { false, true })
        {
            using var host = new Host(); using var old = new Peer(host); using var first = host.Connect(); using var failed = host.Connect();
            var probe = new NewMixedAcceptProbe(); Formal(probe, 1).Fault = NewFormalAcceptFault.AfterConstruction; Formal(probe, 1).CleanupFault = NewFormalCleanupFault.BeforeDirectDestructor;
            using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(2, probe);
            Throws<NewFormalInjectedException>(() => operation.Recovered_RunOnce(), "real undisclosed helper state survives its cleanup exception");
            var held = operation.NewSnapshotForTest; var actual = Formal(probe, 1).CapturedState!;
            Check(held.Count == 1 && held.HeldOwners == 1 && held.HasPendingHelper && held.HelperAttempts == 2 && held.HelperCaptureAttempts == 1 && held.HelperCaptures == 1 && held.CapturedSlot == actual.Slot, "same locked call captures the actual new state object");
            Check(actual.PendingFailure && !actual.Released && !old.State.Released && old.Probe.Release.Decrements == 0 && host.Acceptor.NewFormalOccupiedForTest == 3, "other retained connection is not claimed by helper capture");
            Formal(probe, 1).CleanupFault = NewFormalCleanupFault.None;
            Peer? replacement = null;
            try
            {
                if (rootCompletesFirst)
                {
                    Check(NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 0 && actual.Released, "original formal root independently completes the exact failed state");
                    replacement = new Peer(host);
                    Check(replacement.State.Slot == actual.Slot && !ReferenceEquals(replacement.State, actual), "actual freed slot now belongs to a different state object");
                }
                operation.Dispose(); operation.Dispose();
                AssertReleased(Formal(probe), 1); AssertReleased(Formal(probe, 1), 0);
                Check(!operation.NewSnapshotForTest.HasPendingHelper && operation.NewSnapshotForTest.CapturedStateReleased && !old.State.Released && GetFd(old.Descriptor, 1) >= 0, "matched cleanup consumes only this captured state and its accepted prefix");
                if (replacement is not null)
                    Check(!replacement.State.Released && replacement.Probe.Release.Decrements == 0 && replacement.Probe.Accept.DisposeTransitions == 0 && GetFd(replacement.Descriptor, 1) >= 0, "old completed state metadata cannot Release the reused slot/descriptor");
            }
            finally { replacement?.Dispose(); }
        }
    }
    private static void NoRetainedHelperState()
    {
        using var host = new Host(); using var other = new Peer(host); var probe = new NewMixedAcceptProbe(); Formal(probe).Fault = NewFormalAcceptFault.BeforeAccept;
        using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(2, probe);
        Throws<NewFormalInjectedException>(() => operation.Recovered_RunOnce(), "actual helper attempt throws before native acquisition");
        var state = operation.NewSnapshotForTest;
        Check(state.HelperAttempts == 1 && state.HelperCaptureAttempts == 1 && state.HelperCaptures == 0 && state.CapturedSlot is null && !state.HasPendingHelper && state.SourceReturn is null && state.Count == 0, "no new retained state is observed; no success or fake ownership is generated");
        Check(Formal(probe).CapturedState!.Released && host.Acceptor.NewFormalOccupiedForTest == 1, "helper already completed its own temporary root state");
        operation.Dispose(); Check(!other.State.Released && other.Probe.Release.Decrements == 0, "absence of this helper state does not justify scanning/closing other roots");
    }
    private static void EndBorrowAndCleanupFailures()
    {
        using var host = new Host(quota: 1); using var client = host.Connect(send: true); var probe = new NewMixedAcceptProbe();
        using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(3, probe);
        Check(operation.Recovered_RunOnce() == 1, "actual mixed success before cleanup faults");
        var borrowed = operation.NewGetBorrowedEvent(1); probe.Fault = NewMixedAcceptFault.BeforeEndBorrow;
        Throws<NewMixedAcceptInjectedException>(() => operation.Dispose(), "borrow ending fails before any owner cleanup");
        Check(operation.NewSnapshotForTest.CleanupStarted && operation.NewSnapshotForTest.EventLeaseActive && operation.NewSnapshotForTest.CleanupFailure is NewMixedAcceptInjectedException && Formal(probe).Release.Decrements == 0 && !Formal(probe).Accept.AcceptedHandle!.IsClosed, "failed EndBorrow retains actual lease and real owners");
        Throws<InvalidOperationException>(() => operation.NewTryTakeAccepted(out _), "cleanup admission permanently stops taking");
        probe.Fault = NewMixedAcceptFault.None; Formal(probe).Release.Fault = NewAsyncReleaseFault.AfterUnInit;
        Throws<NewAsyncReleaseInjectedException>(() => operation.Dispose(), "after actual EndBorrow a real zero-count UnInit-completed cleanup can fail");
        Check(!operation.NewSnapshotForTest.EventLeaseActive && operation.NewSnapshotForTest.HeldOwners == 1 && Formal(probe).Release.Decrements == 1 && Formal(probe).Release.UnInitReturns == 1, "actual Release prefix stays retained without an active borrowed token");
        Throws<ObjectDisposedException>(() => borrowed.CopyRaw(), "original borrowed token stays invalid despite cleanup retry");
        Formal(probe).Release.Fault = NewAsyncReleaseFault.None; host.Dispose(); operation.Dispose(); operation.Dispose();
        AssertReleased(Formal(probe), 1);
        Check(Formal(probe).Release.UnInitReturns == 1 && Formal(probe).Release.Completions == 1 && operation.SourceCount == 2, "retry performs only remaining real cleanup after shutdown and preserves source output");
    }
    private static void ThreadAndShutdownRules()
    {
        using var host = new Host(quota: 1); using var client = host.Connect(send: true); var probe = new NewMixedAcceptProbe();
        using var operation = host.Acceptor.NewPrepareMixedAcceptForTest(3, probe);
        Check(operation.Recovered_RunOnce() == 1, "actual mixed output for thread rules"); var before = operation.NewSnapshotForTest;
        Task.Run(() => Throws<InvalidOperationException>(() => operation.Dispose(), "wrong-thread mixed Dispose refuses before mutation")).GetAwaiter().GetResult();
        Check(operation.NewSnapshotForTest == before, "wrong-thread refusal leaves frame and owners intact");
        Throws<InvalidOperationException>(() => operation.Recovered_RunOnce(), "repeated run cannot reset common source output");
        Check(operation.NewSnapshotForTest == before, "repeat-run admission makes no source or owner changes");
        using var began = new ManualResetEventSlim(); var shutdown = Task.Run(() => { began.Set(); host.Dispose(); });
        Check(began.Wait(TimeSpan.FromSeconds(5)) && !shutdown.Wait(50), "other-thread shutdown waits across the returned frame lease");
        operation.NewEndBorrow(); Check(shutdown.Wait(TimeSpan.FromSeconds(5)), "shutdown proceeds after real EndBorrow"); shutdown.GetAwaiter().GetResult();
        Throws<InvalidOperationException>(() => operation.NewTryTakeAccepted(out _), "retired epoll makes retained accepted ownership cleanup-only");
        Check(operation.NewSnapshotForTest.HeldOwners == 1 && Formal(probe).Release.Decrements == 0, "cleanup-only refusal consumes neither slot nor source reference");
        operation.Dispose(); AssertReleased(Formal(probe), 1);
    }
    private static void Main()
    {
        Run("prepared count Unknown, admission and exact shared empty result", PreparedAndAdmission);
        Run("actual full-capacity event shortcut", FullCapacityShortcut);
        Run("existing events remain borrowed without accepted ownership", ExistingBorrowedOnly);
        Run("same body as accepted owner and borrowed event", SameBodyOwningAndBorrowed);
        Run("real batch failure preserves reverse source rollback", () => ActualBatchFailureAndRollback(false));
        Run("count0 retains an interrupted actual Release owner", () => ActualBatchFailureAndRollback(true));
        Run("NEW mixed batch failures retain current and counted owners", RetainedMixedBatchPrefixes);
        Run("mixed stage errors retain actual provider results", MixedStageFaults);
        Run("partial appended event writes and retained native snapshot", EventPartialWritesAndCapture);
        Run("matched undisclosed helper state, other owners and slot reuse", PendingHelperIdentityAndSlotReuse);
        Run("no newly retained helper state is not fabricated", NoRetainedHelperState);
        Run("EndBorrow failure then actual Release continuation", EndBorrowAndCleanupFailures);
        Run("wrong-thread and concurrent shutdown boundaries", ThreadAndShutdownRules);
        Console.WriteLine("LIMIT native negative wait/source event0 not forced; whole-frame observation is not the original caller Release loop");
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions / {clients} actual own-loopback clients");
    }
}
