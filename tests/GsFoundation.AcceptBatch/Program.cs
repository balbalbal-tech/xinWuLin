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
    private sealed class Host : IDisposable
    {
        internal readonly Recovered_KG_SocketServerAcceptor Acceptor;
        internal readonly NewAcceptorProbe Probe = new();
        internal Host(int quota = 8)
        { Check(Recovered_KG_SocketServerAcceptor.New_InitForTest("127.0.0.1", 0, quota, 8192, 1048576, 0, 2, out var a, Probe) == 1, "actual loopback listener/epoll startup"); Acceptor = a!; }
        internal Socket Connect()
        {
            var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { ReceiveTimeout = 5000 };
            socket.Connect(Acceptor.New_CopyLocalEndPoint()); clients++; return socket;
        }
        public void Dispose() => Acceptor.Dispose();
    }
    private static void Read44(Socket client)
    {
        byte[] data = new byte[44]; int count = 0;
        while (count < data.Length) { int got = client.Receive(data.AsSpan(count)); if (got == 0) throw new Exception("setup EOF"); count += got; }
        Check(data[0] == 44 && data[1] == 0 && data[2] == 0x20 && data[3] == 0, "own client received actual source setup44");
    }
    private static NewLinuxOwnedAcceptBatch Accept(Host host, int capacity, NewAcceptBatchProbe probe)
    {
        Check(host.Acceptor.NewAcceptFreshBatch(capacity, out var batch, probe) == 1 && batch is not null, "source batch1 with actual owning result");
        return batch!;
    }
    private static KG_AsyncSocketStream Body(NewAcceptBatchProbe probe, int index) => probe.Formal[index].Construction.Source.Captured!;
    private static void ClearReleaseFaults(NewAcceptBatchProbe probe)
    { foreach (var formal in probe.Formal) formal.Release.Fault = NewAsyncReleaseFault.None; }

    private static void AdmissionsEmptyAndScope()
    {
        using var host = new Host();
        Check(host.Acceptor.New_SnapshotForTest.Field40 == 0 && host.Acceptor.New_SnapshotForTest.Field08 == 8, "actual source fields came from successful Init");
        foreach (int bad in new[] { -1, 0, 33 })
            Throws<ArgumentOutOfRangeException>(() => NewLinuxAcceptBatch.Recovered_AcceptFreshBatch(host.Acceptor, bad, out _), "NEW capacity bound before effects");
        using var constructor = Recovered_KG_SocketServerAcceptor.New_ConstructorForTest();
        Check(constructor.New_SnapshotForTest.Field40 is null, "actual constructor source40 remains Unknown, not CLR0");
        Throws<InvalidOperationException>(() => constructor.NewBorrowAcceptBatchScope(), "Unknown fields cannot create a batch scope");
        using (var scope = host.Acceptor.NewBorrowAcceptBatchScope())
        {
            Check(scope.SourceLimit08 == 8, "scope copies actual positive parameter08");
            Throws<InvalidOperationException>(() => host.Dispose(), "same-thread public shutdown explicitly refuses active batch");
            Throws<InvalidOperationException>(() => host.Acceptor.NewBorrowAcceptBatchScope(), "same-thread nested batch refuses");
            Task.Run(() => Throws<InvalidOperationException>(() => scope.Dispose(), "wrong-thread scope Dispose leaves state intact")).GetAwaiter().GetResult();
            scope.RequireActive();
        }
        var p = new NewAcceptBatchProbe(); using var empty = Accept(host, 4, p);
        Check(empty.Count == 0 && empty.NewRemainingOwners == 0 && p.Attempts == 1 && p.Formal[0].NativeError == 11, "actual EAGAIN ends normally with source batch1/count0");
        Check(!empty.NewTryTakeNext(out var none) && none is null && host.Acceptor.NewFormalOccupiedForTest == 0, "empty owning batch has no fabricated stream");
        empty.Dispose(); empty.Dispose();
        host.Dispose(); Check(host.Acceptor.New_SnapshotForTest.Field40 == 0, "known scalar persists after actual shutdown");
        Throws<ObjectDisposedException>(() => NewLinuxAcceptBatch.Recovered_AcceptFreshBatch(host.Acceptor, 1, out _), "Known0 alone is not live ownership");
    }
    private static void CapacityQuotaAndTake()
    {
        using var host = new Host(quota: 2); using var c0 = host.Connect(); using var c1 = host.Connect(); using var c2 = host.Connect(); using var c3 = host.Connect();
        var p = new NewAcceptBatchProbe(); var batch = Accept(host, 5, p); Read44(c0); Read44(c1);
        Check(batch.Count == 2 && p.Attempts == 2 && p.SuccessfulHelpers == 2, "actual source+08 limits successes independently of outputcapacity5");
        var rows = batch.NewRowsForTest;
        for (int index = 0; index < 2; index++)
        {
            var body = Body(p, index);
            Check(rows[index].FlagsKnown && rows[index].Flags == 0x800000 && rows[index].PointerKind == NewBatchPointerKind.ManagedBinding && ReferenceEquals(rows[index].BodyBinding, body),
                "source accepted row binds the exact actual body, not scalar0");
            Check(body.Recovered_ReferenceCountAt20 == 1 && body.Recovered_ValueAt98 == 0 && !body.NewOwnershipDropped, "same installed body has actual source40-derived store");
            Check(p.Formal[index].Construction.Source.Writes.Take(p.Formal[index].Construction.Source.Count).Count(x => x.Offset == 0x98 && x.Length == 4 && x.Value == 0) == 2,
                "batch performs an actual second+98 write after Init, despite both values0");
        }
        Check(rows.Skip(2).All(x => !x.FlagsKnown && x.PointerKind == NewBatchPointerKind.Unknown), "unused row CLR zeros are not source writes");
        Check(batch.NewTryTakeNext(out var taken) && ReferenceEquals(taken!.NewStateForTest, p.Formal[0].CapturedState), "one-shot take transfers exact first wrapper without AddRef");
        batch.Dispose();
        Check(Body(p, 0).Recovered_ReferenceCountAt20 == 1 && !Body(p, 0).NewOwnershipDropped && Body(p, 1).Recovered_ReferenceCountAt20 == 0 && Body(p, 1).NewOwnershipDropped,
            "batch releases only untaken owner; taken owner remains real and live");
        Check(batch.Count == 2 && batch.NewRemainingOwners == 0, "returned source history independent of current owning slots");
        Throws<InvalidOperationException>(() => batch.NewTryTakeNext(out _), "cannot take after cleanup admission");
        taken!.Dispose(); taken.Dispose();
        var q = new NewAcceptBatchProbe(); using var one = Accept(host, 1, q); Read44(c2);
        Check(one.Count == 1 && q.Attempts == 1, "outputcapacity1 independently stops before sourcequota2");
        var z = new NewAcceptBatchProbe(); using var last = Accept(host, 5, z); Read44(c3);
        Check(last.Count == 1 && z.Attempts == 2 && z.Formal[1].NativeError == 11, "partial successes followed by actual EAGAIN remain successful batch");
    }
    private static void ActualSetterAdmission()
    {
        using var host = new Host(); using var other = new Host(); using var client = host.Connect(); var p = new NewFormalAcceptProbe();
        Check(host.Acceptor.NewAcceptFormal(out var owner, p) == 1, "actual installed owner for isolated source setter fixture"); Read44(client);
        var state = owner!.NewStateForTest; var body = p.Construction.Source.Captured!;
        Throws<InvalidOperationException>(() => owner.NewApplyAcceptorBatchField98(host.Acceptor), "setter requires actual batch scope");
        using (var scope = host.Acceptor.NewBorrowAcceptBatchScope())
        {
            Throws<InvalidOperationException>(() => owner.NewApplyAcceptorBatchField98(other.Acceptor), "foreign real acceptor cannot provide setter input");
            Check(ReferenceEquals(owner.NewApplyAcceptorBatchField98(host.Acceptor), body), "source bridge reaches same actual installed body");
        }
        using (var access = state.Candidate!.NewBorrowInstalledResources(state.Ownership!))
        using (var stream = state.Ownership!.Borrow())
        {
            // Isolated actual body/store domain test, not a claim that this
            // acceptor's proved source40 was nonzero.
            foreach (int value in new[] { -1, int.MinValue, int.MaxValue, 0 })
            {
                Check(ReferenceEquals(stream.NewStoreInstalledBatchValue98(access.ActualCandidateIdentity, value), body) && body.Recovered_ValueAt98 == unchecked((uint)value), "actual DWORD store preserves all32 source bits");
            }
            Throws<InvalidOperationException>(() => stream.NewStoreInstalledBatchValue98(new object(), 0), "foreign candidate rejected before source store");
        }
        owner.Dispose(); Check(body.NewOwnershipDropped && body.Recovered_ReferenceCountAt20 == 0, "normal source Release follows actual setter");
    }
    private static void ActualLaterHelperFailure()
    {
        using var host = new Host(); using var c0 = host.Connect(); using var c1 = host.Connect(); using var c2 = host.Connect();
        var p = new NewAcceptBatchProbe(); p.Formal[2].Setup.PauseAfterService = true;
        var task = Task.Run(() => { int result = host.Acceptor.NewAcceptFreshBatch(3, out var batch, p); return (result, batch); });
        Check(p.Formal[2].Setup.AfterReached.Wait(TimeSpan.FromSeconds(5)), "third actual setup reached before ADD");
        int fd = checked((int)p.Formal[2].Accept.AcceptedHandle!.DangerousGetHandle());
        NewNativeEpollEvent external = new() { Events = 1, Key = 0x1234 };
        Check(Control(host.Probe.EpollDescriptor!.Value, 1, fd, ref external) == 0, "test-only real pre-existing own epoll entry");
        p.Formal[2].Setup.ContinueAfter.Set(); Check(task.Wait(TimeSpan.FromSeconds(10)), "batch completed after real later EEXIST");
        var actual = task.GetAwaiter().GetResult();
        Check(actual.result == 0 && actual.batch is null && p.Formal[2].LastRegistration!.AddError == 17, "actual helper-1 produces batch0 after rollback");
        Check(p.ReleaseAttempts.Take(p.ReleaseAttemptCount).SequenceEqual(new[] { 1, 0 }) && p.ReleaseReturns.Take(p.ReleaseReturnCount).SequenceEqual(new[] { 1, 0 }), "actual prior successes Release in reverse order");
        for (int i = 0; i < 2; i++) Check(Body(p, i).NewOwnershipDropped && Body(p, i).Recovered_ReferenceCountAt20 == 0 && p.Formal[i].Release.Decrements == 1, "earlier success uses source Release, never direct destructor");
        Check(Body(p, 2).NewOwnershipDropped && Body(p, 2).Recovered_ReferenceCountAt20 == 1 && p.Formal[2].Release.Decrements == 0, "failed helper retains its separate direct-destructor path");
        var snapshot = p.CapturedBatch!.NewSnapshotForTest;
        Check(snapshot.SourceCount == 0 && snapshot.ReturnedSourceResult == 0 && snapshot.HeldSlotOwners == 0 && !snapshot.HasCurrentOwner, "completed rollback reports source0 with no hidden owning output");
        Check(p.CapturedBatch.NewRowsForTest.Take(2).All(r => r.FlagsKnown && r.Flags == 0 && r.PointerKind == NewBatchPointerKind.SourceNull && r.BodyBinding is null), "source suffix clear-before-release effects preserved");
        Check(host.Acceptor.NewFormalOccupiedForTest == 0, "all three actual root budgets returned");
        // These failure peers were not read; do not claim wire byte counts.
        using var cleanupHost = new Host(); using var first = cleanupHost.Connect(); using var failed = cleanupHost.Connect();
        var q = new NewAcceptBatchProbe(); q.Formal[0].Release.Fault = NewAsyncReleaseFault.AfterCommit; q.Formal[1].Setup.PauseAfterService = true;
        int? returned = null; NewLinuxOwnedAcceptBatch? output = null;
        var interrupted = Task.Run(() => Throws<NewAsyncReleaseInjectedException>(() =>
            { returned = cleanupHost.Acceptor.NewAcceptFreshBatch(2, out output, q); }, "NEW cleanup failure cannot be returned as original batch0"));
        Check(q.Formal[1].Setup.AfterReached.Wait(TimeSpan.FromSeconds(5)), "second real helper reached actual ADD failure fixture");
        int secondFd = checked((int)q.Formal[1].Accept.AcceptedHandle!.DangerousGetHandle());
        NewNativeEpollEvent prior = new() { Events = 1, Key = 0x2345 };
        Check(Control(cleanupHost.Probe.EpollDescriptor!.Value, 1, secondFd, ref prior) == 0, "actual second EEXIST fixture");
        q.Formal[1].Setup.ContinueAfter.Set(); Check(interrupted.Wait(TimeSpan.FromSeconds(10)), "source-failure cleanup exception propagated");
        _ = interrupted.GetAwaiter().GetResult(); var retained = q.CapturedBatch!.NewSnapshotForTest;
        Check(returned is null && output is null && retained.ReturnedSourceResult is null && retained.InitiatingFailure is null &&
            retained.CleanupFailure is NewAsyncReleaseInjectedException && retained.SourceCount == 0 && retained.HeldSlotOwners == 1,
            "actual helper failure remains distinct from NEW uncompleted cleanup and no source0 is fabricated");
        Check(q.ReleaseAttemptCount == 1 && Body(q, 0).Recovered_ReferenceCountAt20 == 0 && !Body(q, 0).NewOwnershipDropped,
            "factory does not silently retry Release a second time while propagating its failure");
        ClearReleaseFaults(q); cleanupHost.Dispose();
        Check(NewLinuxFormalAccept.NewRetryPendingCleanup(cleanupHost.Acceptor) == 0 && Body(q, 0).NewOwnershipDropped && q.Formal[0].Release.Decrements == 1,
            "actual retained source-failure owner resumes later without another decrement");
    }
    private static void FixedPublicationPrefixes()
    {
        foreach (var fault in Enum.GetValues<NewAcceptBatchFault>().Where(x => x != NewAcceptBatchFault.None))
        {
            using var host = new Host(quota: 1); using var client = host.Connect(); var p = new NewAcceptBatchProbe { Fault = fault };
            NewLinuxOwnedAcceptBatch? output = null;
            Throws<NewAcceptBatchInjectedException>(() => host.Acceptor.NewAcceptFreshBatch(1, out output, p), "fixed batch boundary " + fault);
            var s = p.CapturedBatch!.NewSnapshotForTest;
            Check(output is null && s.SourceCount == 0 && s.ReturnedSourceResult is null && s.InitiatingFailure is NewAcceptBatchInjectedException && host.Acceptor.NewFormalOccupiedForTest == 0,
                "NEW exception has no fabricated source result and real cleanup completes");
            if (fault == NewAcceptBatchFault.BeforeHelper)
                Check(p.Attempts == 0 && p.ReleaseAttemptCount == 0, "prehelper failure owns no stream");
            else
            {
                Check(Body(p, 0).NewOwnershipDropped && Body(p, 0).Recovered_ReferenceCountAt20 == 0 && p.Formal[0].Release.Decrements == 1,
                    "successful helper owner is never lost before source count commits");
                int expected = fault is NewAcceptBatchFault.AfterAppend or NewAcceptBatchFault.BeforePublication ? 0 : -1;
                Check(p.ReleaseAttempts.Take(p.ReleaseAttemptCount).SequenceEqual(new[] { expected }), "cleanup distinguishes uncounted current from committed row");
            }
            var row = p.CapturedBatch.NewRowsForTest[0];
            if (fault == NewAcceptBatchFault.AfterSourceFlags)
                Check(row.FlagsKnown && row.Flags == 0x800000 && row.PointerKind == NewBatchPointerKind.Unknown, "uncounted source flags prefix retained without invented pointer/count");
            if (fault == NewAcceptBatchFault.AfterSourceBinding)
                Check(row.PointerKind == NewBatchPointerKind.ManagedBinding && ReferenceEquals(row.BodyBinding, Body(p, 0)), "uncounted source binding prefix remains observable without owning permission");
        }
    }
    private static void CurrentAndReverseCleanupFailures()
    {
        using (var host = new Host())
        using (var client = host.Connect())
        {
            var p = new NewAcceptBatchProbe { Fault = NewAcceptBatchFault.AfterHelper }; p.Formal[0].Release.Fault = NewAsyncReleaseFault.AfterCommit;
            Throws<NewAcceptBatchInjectedException>(() => host.Acceptor.NewAcceptFreshBatch(1, out _, p), "current owner remains held when Release fails before source count");
            var s = p.CapturedBatch!.NewSnapshotForTest;
            Check(s.HasCurrentOwner && s.SourceCount == 0 && s.HeldSlotOwners == 0 && s.CleanupFailure is NewAsyncReleaseInjectedException &&
                Body(p, 0).Recovered_ReferenceCountAt20 == 0 && !Body(p, 0).NewOwnershipDropped, "uncounted actual owner and zero-count journal retained");
            ClearReleaseFaults(p); host.Dispose();
            Check(NewLinuxFormalAccept.NewRetryPendingCleanup(host.Acceptor) == 0 && Body(p, 0).NewOwnershipDropped && p.Formal[0].Release.Decrements == 1,
                "existing root resumes actual current-owner cleanup after shutdown without second decrement");
        }
        using var many = new Host(); using var a = many.Connect(); using var b = many.Connect(); using var c = many.Connect();
        var q = new NewAcceptBatchProbe { Fault = NewAcceptBatchFault.BeforePublication };
        q.Formal[2].Release.Fault = NewAsyncReleaseFault.AfterCommit; q.Formal[1].Release.Fault = NewAsyncReleaseFault.BeforeCommit;
        Throws<NewAcceptBatchInjectedException>(() => many.Acceptor.NewAcceptFreshBatch(3, out _, q), "initiating exception survives multiple rollback failures");
        Check(q.ReleaseAttempts.Take(q.ReleaseAttemptCount).SequenceEqual(new[] { 2, 1, 0 }) && q.ReleaseReturns.Take(q.ReleaseReturnCount).SequenceEqual(new[] { 0 }), "cleanup continues all other actual owners despite failures");
        var snapshot = q.CapturedBatch!.NewSnapshotForTest;
        Check(snapshot.SourceCount == 0 && snapshot.HeldSlotOwners == 2 && snapshot.ReturnedSourceResult is null && many.Acceptor.NewFormalOccupiedForTest == 2,
            "cleared source rows do not erase retained actual owners or fabricate original0");
        Check(Body(q, 2).Recovered_ReferenceCountAt20 == 0 && Body(q, 1).Recovered_ReferenceCountAt20 == 1 && Body(q, 0).NewOwnershipDropped, "real per-owner failure prefixes differ and are preserved");
        ClearReleaseFaults(q); many.Dispose();
        Check(NewLinuxFormalAccept.NewRetryPendingCleanup(many.Acceptor) == 0, "all retained roots resume after closed acceptor");
        for (int i = 0; i < 3; i++) Check(Body(q, i).NewOwnershipDropped && q.Formal[i].Release.Decrements == 1 && q.Formal[i].Accept.DisposeTransitions == 1, "each source reference and descriptor retired exactly once");
    }
    private static void PublishedCleanupRetry()
    {
        using var host = new Host(); using var a = host.Connect(); using var b = host.Connect(); using var c = host.Connect();
        var p = new NewAcceptBatchProbe(); var batch = Accept(host, 3, p); Read44(a); Read44(b); Read44(c);
        p.Formal[2].Release.Fault = NewAsyncReleaseFault.AfterUnInit;
        Throws<NewAsyncReleaseInjectedException>(() => batch.Dispose(), "published batch retains actual cleanup failure");
        Check(batch.Count == 3 && batch.NewRemainingOwners == 1 && p.ReleaseAttempts.Take(3).SequenceEqual(new[] { 2, 1, 0 }), "source output history stable while untaken owners actually drain");
        Check(Body(p, 2).Recovered_ReferenceCountAt20 == 0 && !Body(p, 2).NewOwnershipDropped && Body(p, 2).Recovered_DescriptorAt28 == -1 && Body(p, 0).NewOwnershipDropped && Body(p, 1).NewOwnershipDropped,
            "failed zero-count empty-resource owner stays retained, others still complete");
        Throws<InvalidOperationException>(() => batch.NewTryTakeNext(out _), "cleanup admission permanently closes taking");
        ClearReleaseFaults(p); host.Dispose(); batch.Dispose(); batch.Dispose();
        Check(batch.NewRemainingOwners == 0 && Body(p, 2).NewOwnershipDropped && p.Formal[2].Release.Decrements == 1 && p.Formal[2].Release.UnInitReturns == 1,
            "batch retry completes only remaining Destructor/Drop after actual UnInit return");
        using var other = new Host(); using var client = other.Connect(); var q = new NewAcceptBatchProbe(); var again = Accept(other, 1, q); Read44(client);
        q.Formal[0].Release.Fault = NewAsyncReleaseFault.AfterCommit;
        Throws<NewAsyncReleaseInjectedException>(() => again.Dispose(), "second published batch retains pending actual source cleanup");
        ClearReleaseFaults(q);
        Check(NewLinuxFormalAccept.NewRetryPendingCleanup(other.Acceptor) == 0 && Body(q, 0).NewOwnershipDropped, "formal root can complete the same retained actual owner first");
        again.Dispose();
        Check(again.NewRemainingOwners == 0 && q.Formal[0].Release.Decrements == 1 && q.Formal[0].Accept.DisposeTransitions == 1, "later batch Dispose consumes only completion metadata, not another source reference");
    }
    private static void ConcurrentTakeAndShutdown()
    {
        using var host = new Host(); var sockets = Enumerable.Range(0, 8).Select(_ => host.Connect()).ToArray(); var p = new NewAcceptBatchProbe(); var batch = Accept(host, 8, p);
        foreach (var socket in sockets) Read44(socket);
        var taken = new System.Collections.Concurrent.ConcurrentBag<NewLinuxInstalledAsyncOwner>();
        Parallel.For(0, 8, _ => { if (batch.NewTryTakeNext(out var owner)) taken.Add(owner!); });
        Check(taken.Count == 8 && taken.Distinct(ReferenceEqualityComparer.Instance).Count() == 8 && batch.NewRemainingOwners == 0, "concurrent take grants each actual wrapper once");
        Parallel.For(0, 8, _ => batch.Dispose()); host.Dispose();
        Check(Enumerable.Range(0, 8).All(i => Body(p, i).Recovered_ReferenceCountAt20 == 1), "batch/acceptor shutdown do not release caller-taken owners");
        foreach (var owner in taken) owner.Dispose();
        Check(Enumerable.Range(0, 8).All(i => Body(p, i).NewOwnershipDropped && p.Formal[i].Accept.DisposeTransitions == 1), "all transferred owners remain independently releasable after shutdown");
        foreach (var socket in sockets) socket.Dispose();
        using var race = new Host(); var raceClients = Enumerable.Range(0, 8).Select(_ => race.Connect()).ToArray(); var r = new NewAcceptBatchProbe(); var raced = Accept(race, 8, r);
        foreach (var socket in raceClients) Read44(socket);
        var survivors = new System.Collections.Concurrent.ConcurrentBag<NewLinuxInstalledAsyncOwner>();
        Parallel.For(0, 16, index =>
        {
            if ((index & 1) == 0)
            {
                try { if (raced.NewTryTakeNext(out var owner)) survivors.Add(owner!); }
                catch (InvalidOperationException) { /* Actual cleanup admission won. */ }
            }
            else raced.Dispose();
        });
        raced.Dispose(); race.Dispose();
        Check(survivors.Distinct(ReferenceEqualityComparer.Instance).Count() == survivors.Count && raced.NewRemainingOwners == 0, "racing take/Dispose never duplicates or loses an owning slot");
        foreach (var owner in survivors) owner.Dispose();
        Check(Enumerable.Range(0, 8).All(i => Body(r, i).NewOwnershipDropped && r.Formal[i].Release.Decrements == 1 && r.Formal[i].Accept.DisposeTransitions == 1), "every raced actual owner is finally released exactly once");
        foreach (var socket in raceClients) socket.Dispose();
        using var waiting = new Host(quota: 1); using var client = waiting.Connect(); var q = new NewAcceptBatchProbe { PauseAfterFirstHelper = true };
        var accepting = Task.Run(() => { int result = waiting.Acceptor.NewAcceptFreshBatch(1, out var value, q); return (result, value); });
        Check(q.FirstHelperReached.Wait(TimeSpan.FromSeconds(5)), "helper owner is in reserved current holder before source append");
        Check(q.CapturedBatch!.NewSnapshotForTest.HasCurrentOwner && q.CapturedBatch.NewSnapshotForTest.SourceCount == 0, "actual current owner is retained before any batch source count");
        using var began = new ManualResetEventSlim(); var close = Task.Run(() => { began.Set(); waiting.Dispose(); });
        Check(began.Wait(TimeSpan.FromSeconds(5)) && !close.Wait(50), "other-thread shutdown waits for whole batch scope");
        q.ContinueFirstHelper.Set(); Check(accepting.Wait(TimeSpan.FromSeconds(10)) && close.Wait(TimeSpan.FromSeconds(10)), "batch returns before waiting shutdown completes");
        var actual = accepting.GetAwaiter().GetResult(); Check(actual.result == 1 && actual.value is not null, "real owning batch survives subsequent acceptor shutdown");
        Read44(client); actual.value!.Dispose(); Check(Body(q, 0).NewOwnershipDropped && q.Formal[0].Release.Decrements == 1, "untaken batch owner cleans up through matching closed-acceptor root");
    }
    private static void Main()
    {
        Run("Known source fields, NEW bounds, active scope and real empty exhaustion", AdmissionsEmptyAndScope);
        Run("separate capacity/quota bounds and one-shot owning take", CapacityQuotaAndTake);
        Run("actual matching field98 store and full DWORD domain", ActualSetterAdmission);
        Run("real later helper failure reverses earlier successful ownership", ActualLaterHelperFailure);
        Run("actual current-owner retention across all source publication prefixes", FixedPublicationPrefixes);
        Run("current and reverse cleanup failures preserve roots and continue other owners", CurrentAndReverseCleanupFailures);
        Run("published batch cleanup continuation after completed actual UnInit", PublishedCleanupRetry);
        Run("concurrent take, shutdown scope and post-shutdown actual Release", ConcurrentTakeAndShutdown);
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions / {clients} actual own-loopback clients");
    }
}
