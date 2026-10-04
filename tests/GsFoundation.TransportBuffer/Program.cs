using Jianxia2.Server.GS;
using System.Collections.Concurrent;
using A = Jianxia2.Server.GS.Recovered_KgBufferAllocator;
using R = Jianxia2.Server.GS.Recovered_KgBufferReference;
using S = Jianxia2.Server.GS.Recovered_KgBufferReleaseStatus;

static class Program
{
    static int checks, scenarios, failureCases, capturedArrays, concurrentOperations;
    static void Check(bool condition, string why) { Interlocked.Increment(ref checks); if (!condition) throw new Exception(why); }
    static void Reject<T>(Action action) where T : Exception { try { action(); } catch (T) { Check(true, typeof(T).Name); return; } throw new Exception("Expected " + typeof(T).Name); }
    static void Test(string name, Action action) { action(); scenarios++; Console.WriteLine("PASS " + name); }
    static void Empty(A a) => Check(a.NewUsage == new Recovered_KgBufferUsage(0, 0, 0), "no owned backing/references");
    static void Cleared(byte[] bytes) { Check(bytes.All(x => x == 0), "actual captured backing scrubbed"); capturedArrays++; }
    static void Main()
    {
        Test("zero and boundary sizes own exact initialized backing and independent size fields", () =>
        {
            using var a = new A();
            foreach (int size in new[] { 0, 1, 7, 8, 8192, 65535, 65536 })
            {
                var r = a.NewAllocate(size); var physical = a.NewBackingForTest(r);
                Check(a.NewGetRequestedSize(r) == size && a.Recovered_GetSize(r) == size, "separate source size values initialized");
                Check(physical.Length == size + 8 && a.NewUsage.BackingBytes == size + 8, "headroom counted, CLR object overhead excluded");
                Check(a.NewCopyPayload(r).Length == size && a.NewCopyPayload(r).All(x => x == 0), "NEW explicit zero initialization");
                Check(a.NewCopyHeadroom(r).SequenceEqual(new byte[8]), "NEW initialized eight-byte headroom");
                byte[] data = Enumerable.Range(0, size).Select(i => (byte)((i * 19 + 3) & 255)).ToArray();
                a.NewWrite(r, 0, data); Check(a.NewCopyPayload(r).SequenceEqual(data), "all actual written bytes exposed");
                Check(physical.AsSpan(8).SequenceEqual(data) && physical.AsSpan(0, 8).SequenceEqual(new byte[8]), "payload starts after separate headroom");
                byte[] detached = a.NewCopyPayload(r); if (size != 0) detached[0] ^= 0xff;
                Check(a.NewCopyPayload(r).SequenceEqual(data), "public copy cannot mutate owned bytes");
                a.NewWrite(r, size, []); a.NewRead(r, size, Span<byte>.Empty);
                Reject<ArgumentOutOfRangeException>(() => a.NewWrite(r, -1, []));
                Reject<ArgumentOutOfRangeException>(() => a.NewWrite(r, int.MaxValue, []));
                Reject<ArgumentOutOfRangeException>(() => a.NewWrite(r, size, [1]));
                Reject<ArgumentOutOfRangeException>(() => a.NewRead(r, size, new byte[1]));
                Check(a.NewRelease(r) == new Recovered_KgBufferReleaseResult(S.ReferenceReleased, 0), "one reference reaches zero");
                Cleared(physical); Empty(a);
            }
        });
        Test("two real references retain shared bytes until final release", () =>
        {
            using var a = new A(); var first = a.NewAllocate(16); a.NewWrite(first, 0, [3, 1, 4, 1, 5]);
            byte[] backing = a.NewBackingForTest(first); var second = a.NewRetain(first, out int count);
            Check(!ReferenceEquals(first, second) && count == 2 && a.NewReferenceCount(second) == 2, "distinct tokens and post-increment count");
            Check(ReferenceEquals(backing, a.NewBackingForTest(second)), "same actual backing");
            Check(a.NewRelease(first) == new Recovered_KgBufferReleaseResult(S.ReferenceReleased, 1), "first release decrements without clearing");
            Check(backing[8] == 3 && a.NewCopyPayload(second)[4] == 5 && a.NewUsage == new Recovered_KgBufferUsage(1, 1, 24), "surviving real reference retains data");
            Check(a.NewRelease(first) == new Recovered_KgBufferReleaseResult(S.AlreadyReleased, null), "duplicate release is visibly NEW no decrement");
            first.Dispose(); Check(a.NewReferenceCount(second) == 1, "duplicate Dispose cannot release another token");
            a.NewWrite(second, 15, [9]); Check(backing[23] == 9, "retained token remains writable");
            second.Dispose(); Cleared(backing); Empty(a);
            Reject<ObjectDisposedException>(() => a.NewRetain(second, out _));
            Reject<ObjectDisposedException>(() => a.NewCopyPayload(second));
        });
        Test("cross-owner and stale capabilities reject without mutation", () =>
        {
            using var a = new A(); using var b = new A(); var r = a.NewAllocate(3); a.NewWrite(r, 0, [7, 8, 9]);
            Reject<ArgumentException>(() => b.NewRetain(r, out _)); Reject<ArgumentException>(() => b.NewRelease(r));
            Reject<ArgumentException>(() => b.NewWrite(r, 0, [0])); Reject<ArgumentException>(() => b.NewRead(r, 0, new byte[3]));
            Reject<ArgumentException>(() => b.Recovered_GetSize(r)); Empty(b);
            Check(a.NewReferenceCount(r) == 1 && a.NewCopyPayload(r).SequenceEqual(new byte[] { 7, 8, 9 }), "cross-owner attempts leave original intact");
            byte[] output = [42, 42, 42]; r.Dispose();
            Reject<ObjectDisposedException>(() => a.NewRead(r, 0, output)); Check(output.All(x => x == 42), "stale read leaves destination intact");
            Reject<ObjectDisposedException>(() => a.NewWrite(r, 0, [1])); Reject<ObjectDisposedException>(() => a.NewRetain(r, out _));
            var replacement = a.NewAllocate(3); Reject<ObjectDisposedException>(() => a.NewRetain(r, out _));
            Check(a.NewReferenceCount(replacement) == 1 && a.NewCopyPayload(replacement).All(x => x == 0), "new allocation does not resurrect old token");
            b.Dispose(); Reject<ArgumentException>(() => b.NewRelease(replacement));
        });
        Test("aggregate backing buffer and reference budgets refuse before allocation", () =>
        {
            using var a = new A(); var held = new List<R>();
            for (int i = 0; i < 31; i++) held.Add(a.NewAllocate(65536));
            Check(a.NewUsage == new Recovered_KgBufferUsage(31, 31, 31L * 65544), "31 maximum payloads fit including headroom");
            long allocations = a.NewStorageAllocationsForTest;
            Reject<InvalidOperationException>(() => a.NewAllocate(65536));
            Check(a.NewStorageAllocationsForTest == allocations, "32nd maximum payload refused before allocating");
            foreach (R r in held) r.Dispose(); Empty(a);
            using var b = new A(new(payloadBytes: 4, storageBytes: 32, buffers: 2, references: 3));
            var zero = b.NewAllocate(0); var other = b.NewAllocate(4); var alias = b.NewRetain(zero, out _);
            Check(b.NewUsage == new Recovered_KgBufferUsage(2, 3, 20), "total reference budget spans different bodies");
            Reject<InvalidOperationException>(() => b.NewRetain(other, out _)); Reject<InvalidOperationException>(() => b.NewAllocate(0));
            Check(b.NewUsage.References == 3, "ref refusal did not increment"); alias.Dispose();
            var otherAlias = b.NewRetain(other, out int count); Check(count == 2 && b.NewUsage.References == 3, "released reference budget is reusable");
            otherAlias.Dispose(); zero.Dispose(); var reuse = b.NewAllocate(0); reuse.Dispose(); other.Dispose(); Empty(b);
            using var c = new A(new(payloadBytes: 0, storageBytes: 256, buffers: 32, references: 64));
            var zeros = Enumerable.Range(0, 32).Select(_ => c.NewAllocate(0)).ToArray();
            Check(c.NewUsage == new Recovered_KgBufferUsage(32, 32, 256), "zero payloads still consume body/headroom budgets");
            Reject<InvalidOperationException>(() => c.NewAllocate(0)); foreach (var r in zeros) r.Dispose(); Empty(c);
            using var d = new A(new(payloadBytes: 0, storageBytes: 16, buffers: 2, references: 64));
            var root = d.NewAllocate(0); var refs = Enumerable.Range(0, 63).Select(_ => d.NewRetain(root, out _)).ToArray();
            Check(d.NewUsage.References == 64 && d.NewReferenceCount(root) == 64, "actual 64-reference total limit");
            Reject<InvalidOperationException>(() => d.NewRetain(root, out _)); Reject<InvalidOperationException>(() => d.NewAllocate(0));
            foreach (var r in refs) r.Dispose(); root.Dispose(); Empty(d);
            using var bodyOnly = new A(new(payloadBytes: 4, storageBytes: 1024, buffers: 1, references: 10));
            var soleBody = bodyOnly.NewAllocate(4);
            var usageBeforeBodyRefusal = bodyOnly.NewUsage;
            long allocationsBeforeBodyRefusal = bodyOnly.NewStorageAllocationsForTest;
            Check(usageBeforeBodyRefusal.BackingBytes + 8 < bodyOnly.Budget.StorageBytes && usageBeforeBodyRefusal.References + 1 < bodyOnly.Budget.References,
                "only body capacity exhausted; byte and reference budgets remain ample");
            Reject<InvalidOperationException>(() => bodyOnly.NewAllocate(0));
            Check(bodyOnly.NewUsage == usageBeforeBodyRefusal && bodyOnly.NewStorageAllocationsForTest == allocationsBeforeBodyRefusal,
                "body-only refusal precedes allocation and leaves all accounting unchanged");
            soleBody.Dispose(); var recoveredBodySlot = bodyOnly.NewAllocate(0); recoveredBodySlot.Dispose(); Empty(bodyOnly);
        });
        Test("negative overflow and malformed budgets refuse before byte allocation", () =>
        {
            using var a = new A();
            foreach (int size in new[] { -1, int.MinValue, 65537, int.MaxValue }) Reject<ArgumentOutOfRangeException>(() => a.NewAllocate(size));
            Check(a.NewStorageAllocationsForTest == 0, "invalid size allocates no storage"); Empty(a);
            foreach (int n in new[] { -1, int.MinValue, 65537, int.MaxValue }) Reject<ArgumentOutOfRangeException>(() => new Recovered_KgBufferBudget(payloadBytes: n));
            foreach (int n in new[] { -1, 0, 7, 2097153, int.MaxValue }) Reject<ArgumentOutOfRangeException>(() => new Recovered_KgBufferBudget(storageBytes: n));
            foreach (int n in new[] { -1, 0, 33, int.MaxValue }) Reject<ArgumentOutOfRangeException>(() => new Recovered_KgBufferBudget(buffers: n));
            foreach (int n in new[] { -1, 0, 65, int.MaxValue }) Reject<ArgumentOutOfRangeException>(() => new Recovered_KgBufferBudget(references: n));
            using var exact = new A(new(payloadBytes: 3, storageBytes: 11, buffers: 2, references: 2));
            var r = exact.NewAllocate(3); Reject<InvalidOperationException>(() => exact.NewAllocate(0)); r.Dispose(); Empty(exact);
        });
        Test("NEW injected failures clear unpublished bytes and preserve retained count", () =>
        {
            using var a = new A();
            foreach (NewBufferFault fault in new[] { NewBufferFault.BeforeStorageAllocation, NewBufferFault.AfterStorageAllocation,
                NewBufferFault.AfterBodyConstruction, NewBufferFault.AfterBodyInsertion, NewBufferFault.BeforeAllocationPublication })
            for (int iteration = 0; iteration < 12; iteration++)
            {
                var probe = new NewBufferTestProbe { Fault = fault, FillForCleanupTest = true };
                long before = a.NewStorageAllocationsForTest;
                Reject<NewBufferInjectedException>(() => a.NewAllocateForTest(16, probe)); failureCases++;
                if (fault == NewBufferFault.BeforeStorageAllocation) Check(probe.CapturedStorage is null && a.NewStorageAllocationsForTest == before, "preallocation fault allocates nothing");
                else { Check(probe.CapturedStorage is { Length: 24 } && a.NewStorageAllocationsForTest == before + 1, "postallocation fault used actual backing"); Cleared(probe.CapturedStorage!); }
                Empty(a); var r = a.NewAllocate(16); Check(a.NewReferenceCount(r) == 1, "failure capacity recovers"); r.Dispose();
            }
            var live = a.NewAllocate(16); a.NewWrite(live, 0, [9]);
            foreach (NewBufferFault fault in new[] { NewBufferFault.BeforeRetainAllocation, NewBufferFault.BeforeRetainPublication })
            for (int iteration = 0; iteration < 12; iteration++)
            {
                Reject<NewBufferInjectedException>(() => a.NewRetainForTest(live, out _, new() { Fault = fault })); failureCases++;
                Check(a.NewReferenceCount(live) == 1 && a.NewUsage.References == 1 && a.NewCopyPayload(live)[0] == 9, "failed retain cannot lose or invent ownership");
            }
            live.Dispose(); Empty(a);
        });
        Test("randomized real aliases agree with independent reference identities", () =>
        {
            using var a = new A(new(payloadBytes: 16, storageBytes: 128, buffers: 4, references: 64));
            var roots = Enumerable.Range(0, 4).Select(_ => a.NewAllocate(16)).ToArray();
            var refs = new List<(R Reference, int Body)>(); for (int i = 0; i < roots.Length; i++) refs.Add((roots[i], i));
            var expected = new byte[4]; var random = new Random(71287);
            for (int step = 0; step < 4000; step++)
            {
                int at = random.Next(refs.Count); var selected = refs[at]; int action = random.Next(3);
                if (action == 0 && refs.Count < 63) { var copy = a.NewRetain(selected.Reference, out int n); refs.Add((copy, selected.Body)); Check(n == refs.Count(x => x.Body == selected.Body), "post-retain count matches independent identity ledger"); }
                else if (action == 1 && !roots.Contains(selected.Reference)) { int expectedCount = refs.Count(x => x.Body == selected.Body) - 1; Check(a.NewRelease(selected.Reference).RemainingReferences == expectedCount, "post-release count matches ledger"); refs.RemoveAt(at); }
                else { expected[selected.Body] = (byte)random.Next(256); a.NewWrite(selected.Reference, 7, [expected[selected.Body]]); }
                foreach (var item in refs) Check(a.NewCopyPayload(item.Reference)[7] == expected[item.Body], "all actual aliases see their own body data");
                Check(a.NewUsage == new Recovered_KgBufferUsage(4, refs.Count, 96), "whole arena matches independent identity ledger");
            }
            var captured = roots.Select(a.NewBackingForTest).ToArray(); foreach (var item in refs) item.Reference.Dispose();
            foreach (var bytes in captured) Cleared(bytes); Empty(a);
        });
        Test("concurrent per-operation retain write read and release remain coherent", () =>
        {
            using var a = new A(); var root = a.NewAllocate(32); byte[] physical = a.NewBackingForTest(root);
            Parallel.For(0, 8, worker =>
            {
                for (int i = 0; i < 250; i++)
                {
                    var r = a.NewRetain(root, out int count); Check(count >= 2 && count <= 9, "bounded real concurrent refs");
                    byte value = (byte)((i + worker) & 255); a.NewWrite(r, worker, [value]);
                    byte[] output = new byte[1]; a.NewRead(r, worker, output); Check(output[0] == value, "each worker owns a distinct payload byte");
                    r.Dispose(); Interlocked.Increment(ref concurrentOperations);
                }
            });
            Check(a.NewReferenceCount(root) == 1 && a.NewUsage.References == 1, "concurrent refs all released"); root.Dispose(); Cleared(physical); Empty(a);
            using var b = new A(); var r2 = b.NewAllocate(1); byte[] backing = b.NewBackingForTest(r2); b.NewWrite(r2, 0, [99]);
            var results = new ConcurrentBag<Recovered_KgBufferReleaseResult>(); Parallel.For(0, 32, _ => results.Add(b.NewRelease(r2)));
            Check(results.Count(x => x.Status == S.ReferenceReleased && x.RemainingReferences == 0) == 1 && results.Count(x => x.Status == S.AlreadyReleased && x.RemainingReferences is null) == 31, "concurrent repeated release decrements once");
            Cleared(backing); Empty(b);
        });
        Test("forced disposal invalidates remaining leases and clears every actual body", () =>
        {
            var a = new A(); var first = a.NewAllocate(9); var second = a.NewAllocate(0); var retained = a.NewRetain(first, out _);
            byte[] one = a.NewBackingForTest(first), two = a.NewBackingForTest(second); Array.Fill(one, (byte)0xa5); Array.Fill(two, (byte)0xa5);
            a.Dispose(); a.Dispose(); Cleared(one); Cleared(two); Empty(a);
            foreach (var r in new[] { first, second, retained })
            {
                Check(a.NewRelease(r) == new Recovered_KgBufferReleaseResult(S.AllocatorDisposed, null), "forced disposal no fabricated decrement");
                Reject<ObjectDisposedException>(() => a.NewRetain(r, out _)); Reject<ObjectDisposedException>(() => a.NewCopyPayload(r)); r.Dispose();
            }
            Reject<ObjectDisposedException>(() => a.NewAllocate(0));
        });
        // BEGIN SETUP_HEADROOM_TESTS
        Test("mode0 header writes the same backing and survives a real retained reference", () =>
        {
            using var a = new A(); var first = a.NewAllocate(42); var physical = a.NewBackingForTest(first);
            Array.Fill(physical, (byte)0xa5, 0, 8); // NEW synthetic headroom poison, never native contents.
            byte[] payload = Enumerable.Range(0, 42).Select(i => (byte)(i * 5 + 1)).ToArray(); a.NewWrite(first, 0, payload);
            var second = a.NewRetain(first, out int count); var usage = a.NewUsage; long allocations = a.NewStorageAllocationsForTest;
            a.Recovered_WriteMode0SetupHeader(first);
            Check(ReferenceEquals(physical, a.NewBackingForTest(first)) && ReferenceEquals(physical, a.NewBackingForTest(second)), "header uses original shared physical backing");
            Check(physical.AsSpan(0, 6).SequenceEqual(Enumerable.Repeat((byte)0xa5, 6).ToArray()) && physical[6] == 44 && physical[7] == 0, "only last two headroom bytes become little-endian44");
            Check(physical.AsSpan(8).SequenceEqual(payload) && a.NewCopyPayload(second).SequenceEqual(payload), "all42 payload bytes remain exact");
            Check(a.NewGetRequestedSize(second) == 42 && a.Recovered_GetSize(second) == 42 && count == 2 && a.NewReferenceCount(second) == 2, "independent size fields and actual two references unchanged");
            Check(a.NewUsage == usage && a.NewStorageAllocationsForTest == allocations, "header does not allocate backing or change any budget");
            byte[] prepared = (byte[])physical.Clone(); a.Recovered_WriteMode0SetupHeader(second);
            Check(physical.SequenceEqual(prepared), "repeated same header write is idempotent");
            Check(a.NewRelease(first).RemainingReferences == 1 && physical.SequenceEqual(prepared), "early dispose preserves header and payload held by second reference");
            Reject<ObjectDisposedException>(() => a.Recovered_WriteMode0SetupHeader(first)); Check(physical.SequenceEqual(prepared), "stale header refusal cannot affect surviving alias");
            second.Dispose(); Cleared(physical); Empty(a);
        });
        Test("fixed42 header domain and owner lifetime refuse before any write", () =>
        {
            using var a = new A();
            foreach (int size in new[] { 0, 1, 32, 41, 43, 65536 })
            {
                var r = a.NewAllocate(size); var bytes = a.NewBackingForTest(r); Array.Fill(bytes, (byte)0xa5);
                byte[] before = (byte[])bytes.Clone(); var usage = a.NewUsage; long allocations = a.NewStorageAllocationsForTest;
                Reject<InvalidOperationException>(() => a.Recovered_WriteMode0SetupHeader(r));
                Check(bytes.SequenceEqual(before) && a.NewUsage == usage && a.NewStorageAllocationsForTest == allocations, "wrong-size refusal preserves every byte and ownership counter");
                r.Dispose(); Cleared(bytes);
            }
            Reject<ArgumentNullException>(() => a.Recovered_WriteMode0SetupHeader(null!));
            using var b = new A(); var live = a.NewAllocate(42); byte[] physical = a.NewBackingForTest(live); Array.Fill(physical, (byte)0xa5);
            Reject<ArgumentException>(() => b.Recovered_WriteMode0SetupHeader(live));
            Check(physical.All(x => x == 0xa5) && a.NewReferenceCount(live) == 1, "foreign writer does not alter actual owner"); Empty(b);
            b.Dispose(); Reject<ArgumentException>(() => b.Recovered_WriteMode0SetupHeader(live));
            a.Recovered_WriteMode0SetupHeader(live); a.Dispose(); Cleared(physical);
            Reject<ObjectDisposedException>(() => a.Recovered_WriteMode0SetupHeader(live)); Empty(a);
        });
        // END SETUP_HEADROOM_TESTS
        Console.WriteLine($"RESULT scenarios={scenarios} assertions={checks} injectedFailures={failureCases} capturedBackingScrubs={capturedArrays} concurrentIterations={concurrentOperations}; original GS/native/Lua never executed; no sockets opened");
    }
}
