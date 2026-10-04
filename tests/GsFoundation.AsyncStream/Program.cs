using Jianxia2.Server.GS;
using System.Collections.Concurrent;
using System.Text.Json;
using A = Jianxia2.Server.GS.Recovered_AsyncStreamArena;
using R = Jianxia2.Server.GS.Recovered_AsyncStreamReference;
using S = Jianxia2.Server.GS.Recovered_AsyncReleaseStatus;

static class Program
{
    static int checks, scenarios, injected, concurrent;
    static readonly JsonDocument Source = JsonDocument.Parse(File.ReadAllText("docs/gs-foundation/async-stream/evidence/source-checks.json"));
    static void Check(bool ok, string why) { Interlocked.Increment(ref checks); if (!ok) throw new Exception(why); }
    static void Reject<T>(Action action) where T : Exception { try { action(); } catch (T) { Check(true, typeof(T).Name); return; } throw new Exception("Expected " + typeof(T).Name); }
    static void Test(string name, Action action) { action(); scenarios++; Console.WriteLine("PASS " + name); }
    static void Empty(A a) => Check(a.NewUsage == new Recovered_AsyncStreamUsage(0, 0), "actual arena ownership empty");
    static Recovered_FreshAsyncStreamState Expected(int refs, uint? value98) => new(refs, -1, -1, -1, 0, 0, 0, false, 0, false, 0, 0, 0, 0, false, false, false, false, 0, 0, 4, value98);
    static List<NewSourceStoreWitness> Writes(string kind) => Source.RootElement.GetProperty("fieldWriteModel").GetProperty(kind).EnumerateArray()
        .Select(row => new NewSourceStoreWitness(row.GetProperty("offset").GetInt32(), row.GetProperty("length").GetInt32(), row.GetProperty("value").GetUInt64())).ToList();
    static byte[] ModelKnown(bool cleaned)
    {
        byte[] result = new byte[160]; var writes = Writes("constructor"); if (cleaned) writes.AddRange(Writes("freshCleanup"));
        foreach (var w in writes) for (int i = w.Offset; i < w.Offset + w.Length; i++) result[i] = 1;
        return result;
    }
    static void Trace(NewAsyncTestProbe probe, bool cleaned)
    {
        var expected = Writes("constructor");
        if (cleaned) { expected.AddRange(Writes("freshCleanup")); expected.Add(new(-1, 0, 1)); expected.AddRange(Writes("destructor")); expected.Add(new(-2, 0, 0)); }
        Check(!probe.Overflowed && probe.Count == expected.Count, "bounded real write trace count");
        for (int i = 0; i < expected.Count; i++) Check(probe.Writes[i] == expected[i], "actual constructor/cleanup order matches independent source fixture at " + i);
    }
    static void FinalBody(NewAsyncTestProbe p)
    {
        Check(p.Captured is not null && p.Captured.NewOwnershipDropped, "captured real object relinquished after cleanup");
        Check(p.Captured!.Snapshot() == Expected(0, 0), "exact final fresh field values, no blanket sentinel/width reset");
        Check(p.CleanupState == Expected(0, 0) && p.CleanupObservedBeforeDrop, "actual fresh cleanup observed before managed ownership removal");
        Check(p.Captured.NewCopyKnownness().SequenceEqual(ModelKnown(true)), "padding and unknown tail stay unknown after cleanup");
        Trace(p, true);
    }
    static void Main()
    {
        Test("real constructor hierarchy fields order and complete source knownness", () =>
        {
            using var a = new A(); var p = new NewAsyncTestProbe(); var r = a.NewConstructForTest(p); var body = a.NewBodyForTest(r);
            Check(body.GetType().Name == "KG_AsyncSocketStream" && body.GetType().BaseType!.Name == "IKG_SocketStream" && body.GetType().BaseType!.BaseType!.Name == "IUnknown", "proved source class names retained in actual managed hierarchy");
            Check(A.SourceNativeObjectRequestBytes == 160, "native request provenance only");
            Check(a.NewInspect(r) == Expected(1, null), "all actual known fields; source98 unknown");
            Check(body.Recovered_SourceVtableAt00 == 0x1c20790 && !body.NewOwnershipDropped, "source identity witness and live managed ownership");
            var known = a.NewCopySourceKnownness(r); Check(known.SequenceEqual(ModelKnown(false)), "full160-byte source knownness mask");
            Check(known.Count(x => x == 1) == 144 && ModelKnown(true).Count(x => x == 1) == 148, "exact fresh and cleaned known-byte counts");
            Array.Fill(known, (byte)1); Check(a.NewCopySourceKnownness(r).SequenceEqual(ModelKnown(false)), "public knownness copy cannot mutate object");
            Trace(p, false); Check(p.CleanupState is null, "no cleanup fabricated on construction");
            r.Dispose(); FinalBody(p); Empty(a);
        });
        Test("multiple actual references survive until exact final release", () =>
        {
            using var a = new A(); var p = new NewAsyncTestProbe(); var first = a.NewConstructForTest(p);
            var second = a.NewRetain(first, out int count); Check(count == 2 && ReferenceEquals(a.NewBodyForTest(first), a.NewBodyForTest(second)), "two tokens share one actual source-role instance");
            Check(a.NewRelease(first) == new Recovered_AsyncReleaseResult(S.ReferenceReleased, 1), "first release returns postdecrement1");
            Check(a.NewInspect(second) == Expected(1, null) && p.CleanupState is null && !p.Captured!.NewOwnershipDropped, "no premature cleanup or unknown98 assignment");
            Check(a.NewRelease(first) == new Recovered_AsyncReleaseResult(S.AlreadyReleased, null), "duplicate release has no fabricated source count");
            first.Dispose(); Check(a.NewInspect(second).References == 1, "idempotent Dispose cannot consume another token");
            Check(a.NewRelease(second) == new Recovered_AsyncReleaseResult(S.ReferenceReleased, 0), "last reference reaches zero");
            FinalBody(p); Empty(a);
        });
        Test("independent source zero branch covers negative boundaries without corrupting live objects", () =>
        {
            // Native witness at4aa167 is JE. This pure recovered decision is used by
            // real Release; negative values are NOT reachable through live public tokens.
            foreach (int value in new[] { int.MinValue, -65536, -2, -1, 0, 1, 2, 64, int.MaxValue })
                Check(KG_AsyncSocketStream.Recovered_FinalizeForPostReleaseCount(value) == (value == 0), "source equal-zero branch decision");
            for (int value = -1024; value <= 1024; value++) Check(KG_AsyncSocketStream.Recovered_FinalizeForPostReleaseCount(value) == (value == 0), "bounded signed branch model");
            using var a = new A(); var r = a.NewConstruct(); Check(a.NewInspect(r).References == 1, "source-model tests created no negative live reference state");
        });
        Test("actual32 objects and64 total references are independently bounded", () =>
        {
            using var a = new A(); var all = Enumerable.Range(0, 32).Select(_ => a.NewConstruct()).ToArray();
            Check(a.NewUsage == new Recovered_AsyncStreamUsage(32, 32), "32 actual constructed objects with reference capacity available");
            long before = a.NewConstructedObjectsForTest; Reject<InvalidOperationException>(() => a.NewConstruct());
            Check(a.NewConstructedObjectsForTest == before && a.NewUsage == new Recovered_AsyncStreamUsage(32, 32), "body-only refusal before actual construction");
            foreach (var r in all) r.Dispose(); Empty(a); var recovered = a.NewConstruct(); recovered.Dispose(); Empty(a);
            using var b = new A(); var root = b.NewConstruct(); var refs = Enumerable.Range(0, 63).Select(_ => b.NewRetain(root, out _)).ToArray();
            Check(b.NewUsage == new Recovered_AsyncStreamUsage(1, 64) && b.NewInspect(root).References == 64, "64 actual references with object capacity available");
            Reject<InvalidOperationException>(() => b.NewRetain(root, out _)); before = b.NewConstructedObjectsForTest;
            Reject<InvalidOperationException>(() => b.NewConstruct()); Check(b.NewConstructedObjectsForTest == before, "reference-only refusal before construction");
            foreach (var r in refs) r.Dispose(); root.Dispose(); Empty(b);
            using var c = new A(new(objects: 4, references: 3)); var one = c.NewConstruct(); var two = c.NewConstruct(); var alias = c.NewRetain(one, out _);
            Check(c.NewInspect(two).References == 1 && c.NewUsage.References == 3, "total ref budget spans actual separate objects");
            Reject<InvalidOperationException>(() => c.NewRetain(two, out _)); Check(c.NewInspect(two).References == 1, "per-body space cannot bypass total cap");
            alias.Dispose(); var reusable = c.NewRetain(two, out _); reusable.Dispose(); one.Dispose(); two.Dispose(); Empty(c);
        });
        Test("invalid budget cross-owner stale and repeated operations refuse without mutation", () =>
        {
            foreach (int n in new[] { int.MinValue, -1, 0, 33, int.MaxValue }) Reject<ArgumentOutOfRangeException>(() => new Recovered_AsyncStreamBudget(objects: n));
            foreach (int n in new[] { int.MinValue, -1, 0, 65, int.MaxValue }) Reject<ArgumentOutOfRangeException>(() => new Recovered_AsyncStreamBudget(references: n));
            using var a = new A(); using var b = new A(); var r = a.NewConstruct();
            Reject<ArgumentException>(() => b.NewRetain(r, out _)); Reject<ArgumentException>(() => b.NewRelease(r)); Reject<ArgumentException>(() => b.NewInspect(r));
            Reject<ArgumentException>(() => b.NewCopySourceKnownness(r)); Check(a.NewInspect(r) == Expected(1, null), "foreign attempts cannot alter lifetime"); Empty(b);
            r.Dispose(); Reject<ObjectDisposedException>(() => a.NewRetain(r, out _)); Reject<ObjectDisposedException>(() => a.NewInspect(r));
            var next = a.NewConstruct(); Reject<ObjectDisposedException>(() => a.NewRetain(r, out _)); Check(a.NewInspect(next) == Expected(1, null), "new instance cannot resurrect stale token");
            b.Dispose(); Reject<ArgumentException>(() => b.NewRelease(next)); next.Dispose(); Empty(a);
        });
        Test("NEW publication failures clean completed constructors and preserve retained references", () =>
        {
            using var a = new A();
            foreach (var fault in new[] { NewAsyncFault.BeforeObjectAllocation, NewAsyncFault.AfterConstruction, NewAsyncFault.AfterBodyInsertion, NewAsyncFault.BeforeConstructionPublication })
            for (int i = 0; i < 12; i++)
            {
                var p = new NewAsyncTestProbe { Fault = fault }; long before = a.NewConstructedObjectsForTest;
                Reject<NewAsyncInjectedException>(() => a.NewConstructForTest(p)); injected++;
                if (fault == NewAsyncFault.BeforeObjectAllocation) Check(p.Captured is null && p.Count == 0 && a.NewConstructedObjectsForTest == before, "preallocation injected failure constructs nothing");
                else { Check(a.NewConstructedObjectsForTest == before + 1, "actually completed constructor before injection"); FinalBody(p); }
                Empty(a); var retry = a.NewConstruct(); retry.Dispose(); Empty(a);
            }
            var live = a.NewConstruct();
            foreach (var fault in new[] { NewAsyncFault.BeforeRetainAllocation, NewAsyncFault.BeforeRetainPublication })
            for (int i = 0; i < 12; i++)
            {
                Reject<NewAsyncInjectedException>(() => a.NewRetainForTest(live, out _, new() { Fault = fault })); injected++;
                Check(a.NewUsage == new Recovered_AsyncStreamUsage(1, 1) && a.NewInspect(live) == Expected(1, null), "failed retain leaves actual count and constructor fields intact");
            }
            live.Dispose(); Empty(a);
        });
        Test("concurrent per-operation lifetime and duplicate release remain coherent", () =>
        {
            using var a = new A(); var p = new NewAsyncTestProbe(); var root = a.NewConstructForTest(p);
            Parallel.For(0, 8, worker =>
            {
                for (int i = 0; i < 200; i++)
                {
                    var r = a.NewRetain(root, out int n); Check(n >= 2 && n <= 9, "bounded concurrent retained count");
                    var state = a.NewInspect(r); Check(state.Descriptor == -1 && state.ValueAt98 is null && !state.HasBufferAt58, "actual live fresh state under concurrency");
                    r.Dispose(); Interlocked.Increment(ref concurrent);
                }
            });
            Check(a.NewInspect(root) == Expected(1, null), "all concurrent temporary references released");
            var results = new ConcurrentBag<Recovered_AsyncReleaseResult>(); Parallel.For(0, 32, _ => results.Add(a.NewRelease(root)));
            Check(results.Count(x => x == new Recovered_AsyncReleaseResult(S.ReferenceReleased, 0)) == 1 && results.Count(x => x == new Recovered_AsyncReleaseResult(S.AlreadyReleased, null)) == 31, "only one actual final release");
            FinalBody(p); Empty(a);
        });
        Test("first and last object shutdown preserves source cleanup before NEW ownership drop", () =>
        {
            var a = new A(); var probes = Enumerable.Range(0, 32).Select(_ => new NewAsyncTestProbe()).ToArray();
            var roots = probes.Select(a.NewConstructForTest).ToArray(); var aliases = roots.Select(r => a.NewRetain(r, out _)).ToArray();
            Check(a.NewUsage == new Recovered_AsyncStreamUsage(32, 64), "actual maximum body/reference combination");
            a.Dispose(); a.Dispose(); Empty(a); foreach (var p in probes) FinalBody(p);
            foreach (var r in roots.Concat(aliases))
            {
                Check(a.NewRelease(r) == new Recovered_AsyncReleaseResult(S.ArenaDisposed, null), "forced invalidation no fabricated extra count");
                Reject<ObjectDisposedException>(() => a.NewRetain(r, out _)); r.Dispose();
            }
            Reject<ObjectDisposedException>(() => a.NewConstruct());
            using var b = new A(); var fullObserver = new NewAsyncTestProbe(); var live = b.NewConstructForTest(fullObserver);
            fullObserver.Count = fullObserver.Writes.Length; live.Dispose();
            Check(fullObserver.Overflowed && fullObserver.Captured!.Snapshot() == Expected(0, 0) && fullObserver.Captured.NewOwnershipDropped && fullObserver.CleanupObservedBeforeDrop,
                "full NEW observation buffer cannot interrupt real cleanup or ownership removal"); Empty(b);
        });
        Console.WriteLine($"RESULT scenarios={scenarios} assertions={checks} injectedFailures={injected} concurrentIterations={concurrent}; original GS/native/Lua never executed; no buffers or sockets installed");
    }
}
