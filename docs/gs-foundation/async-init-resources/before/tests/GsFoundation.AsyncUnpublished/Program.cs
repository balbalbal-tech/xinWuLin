using System.Text.Json;
using Jianxia2.Server.GS;

internal static class Program
{
    private static int assertions, scenarios;
    private static NewSourceStoreWitness[] constructor = [];
    private static readonly NewSourceStoreWitness Dtor = new(0, 8, 0x1c20790);
    private static void Check(bool value, string why) { assertions++; if (!value) throw new Exception(why); }
    private static void Throws<T>(Action action, string why) where T : Exception
    {
        assertions++;
        try { action(); } catch (T) { return; }
        throw new Exception(why);
    }
    private static void Run(string name, Action test) { test(); scenarios++; Console.WriteLine("PASS " + name); }
    private static void Trace(NewUnpublishedAsyncProbe probe, bool destroyed)
    {
        Check(probe.Source.Count == constructor.Length + (destroyed ? 2 : 0), "exact real store count");
        for (int i = 0; i < constructor.Length; i++) Check(probe.Source.Writes[i] == constructor[i], "constructor source store " + i);
        if (destroyed)
        {
            Check(probe.Source.Writes[constructor.Length] == Dtor, "actual destructor vptr write");
            Check(probe.Source.Writes[constructor.Length + 1] == new NewSourceStoreWitness(-2, 0, 0), "actual managed drop after destructor");
        }
        Check(probe.Source.CleanupState is null && !probe.Source.CleanupObservedBeforeDrop, "no FreshCleanup path");
        Check(!probe.Source.Overflowed, "bounded probe trace");
    }
    private static void Preserved(KG_AsyncSocketStream body, Recovered_FreshAsyncStreamState before, byte[] known)
    {
        Check(body.Snapshot() == before, "all source scalar values preserved");
        Check(body.Recovered_ReferenceCountAt20 == 1, "source reference count remains one");
        Check(body.Recovered_ValueAt98 is null, "source +98 still unknown");
        Check(body.NewCopyKnownness().SequenceEqual(known), "knownness unchanged");
        Check(known.Sum(x => x) == 144 && known.Skip(0x98).All(x => x == 0), "constructor knownness 144");
        Check(body.NewOwnershipDropped, "actual body ownership dropped");
        Check(body.Recovered_SourceVtableAt00 == 0x1c20790, "destructor source vtable");
    }
    private static void Identity()
    {
        using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe();
        var owner = arena.NewConstructForTest(p); var body = arena.NewBodyForTest(owner);
        Check(ReferenceEquals(body, p.Source.Captured), "same constructed body");
        Check(ReferenceEquals(owner, p.CapturedOwner), "same opaque owner");
        var before = arena.NewInspect(owner); var known = arena.NewCopySourceKnownness(owner);
        Trace(p, false); Check(arena.NewCountsForTest == (1L, 0L) && arena.NewLiveObjects == 1, "real acquisition count");
        var copy = arena.NewCopySourceKnownness(owner); copy[0x98] = 1;
        Check(arena.NewCopySourceKnownness(owner)[0x98] == 0, "copied metadata isolated");
        // Model-only perturbation makes a real restoration observable, without any native pointer.
        body.Recovered_SourceVtableAt00 = 7;
        Check(arena.NewDiscard(owner) == NewUnpublishedAsyncDiscardStatus.DirectDestroyed, "direct discard status");
        Trace(p, true); Preserved(body, before, known);
        Check(arena.NewLiveObjects == 0 && arena.NewCountsForTest == (1L, 1L), "budget returned once");
        owner.Dispose(); owner.Dispose();
        Check(arena.NewDiscard(owner) == NewUnpublishedAsyncDiscardStatus.AlreadyDiscarded, "stale discard");
        Check(arena.NewCountsForTest == (1L, 1L), "repeat did not destroy");
        Throws<ObjectDisposedException>(() => arena.NewInspect(owner), "stale inspect");
        Throws<ObjectDisposedException>(() => arena.NewCopySourceKnownness(owner), "stale knownness");
    }
    private static void Failures()
    {
        foreach (var fault in Enum.GetValues<NewUnpublishedAsyncFault>().Where(x => x != NewUnpublishedAsyncFault.None))
        {
            using var arena = new NewUnpublishedAsyncArena(1); var p = new NewUnpublishedAsyncProbe { Fault = fault };
            Throws<NewUnpublishedAsyncInjectedException>(() => arena.NewConstructForTest(p), "injected " + fault);
            Check(arena.NewLiveObjects == 0, "failed publication budget returned");
            if (fault == NewUnpublishedAsyncFault.BeforeConstruction)
            {
                Check(p.Source.Captured is null && p.Source.Count == 0, "no object before constructor");
                Check(arena.NewCountsForTest == (0L, 0L), "no false destructor");
            }
            else
            {
                var body = p.Source.Captured!;
                Check(body is not null && body.NewOwnershipDropped, "completed constructor actually discarded");
                Trace(p, true); Check(body!.Recovered_ReferenceCountAt20 == 1 && body.Recovered_ValueAt98 is null, "failure source prefix retained");
                Check(body.NewCopyKnownness().Sum(x => x) == 144, "failure knownness");
                Check(arena.NewCountsForTest == (1L, 1L), "one actual failure destruction");
            }
            p.CapturedOwner?.Dispose();
            using var replacement = arena.NewConstruct(); Check(arena.NewLiveObjects == 1, "budget reusable after each failed prefix");
        }
    }
    private static void Budgets()
    {
        Throws<ArgumentOutOfRangeException>(() => new NewUnpublishedAsyncArena(0), "zero budget");
        Throws<ArgumentOutOfRangeException>(() => new NewUnpublishedAsyncArena(33), "high budget");
        using var arena = new NewUnpublishedAsyncArena(); var owners = Enumerable.Range(0, 32).Select(_ => arena.NewConstruct()).ToArray();
        Check(arena.ObjectLimit == 32 && arena.NewLiveObjects == 32, "exact budget boundary");
        Throws<InvalidOperationException>(() => arena.NewConstruct(), "budget exhaustion");
        Check(arena.NewCountsForTest == (32L, 0L), "no acquisition past budget");
        owners[13].Dispose(); using var replacement = arena.NewConstruct();
        Check(arena.NewLiveObjects == 32 && arena.NewCountsForTest == (33L, 1L), "one returned slot reused");
        arena.Dispose(); Check(arena.NewLiveObjects == 0 && arena.NewCountsForTest == (33L, 33L), "shutdown accounts all actual objects");
        Check(arena.NewDiscard(owners[0]) == NewUnpublishedAsyncDiscardStatus.ArenaDisposed, "shutdown status");
        Throws<ObjectDisposedException>(() => arena.NewConstruct(), "construction after shutdown");
    }
    private static void Ownership()
    {
        using var one = new NewUnpublishedAsyncArena(); using var two = new NewUnpublishedAsyncArena(); using var owner = one.NewConstruct();
        Throws<ArgumentNullException>(() => one.NewDiscard(null!), "null discard");
        Throws<ArgumentNullException>(() => one.NewInspect(null!), "null inspect");
        Throws<ArgumentException>(() => two.NewDiscard(owner), "foreign discard");
        Throws<ArgumentException>(() => two.NewInspect(owner), "foreign inspect");
        Throws<ArgumentException>(() => two.NewCopySourceKnownness(owner), "foreign knownness");
        Check(one.NewLiveObjects == 1 && one.NewInspect(owner).References == 1, "foreign rejection preserves true owner");
        two.Dispose(); Throws<ArgumentException>(() => two.NewDiscard(owner), "foreign check even after shutdown");
        Check(typeof(NewUnpublishedAsyncObject).GetConstructors().Length == 0, "owner cannot be forged publicly");
    }
    private static void ResourceRefusals()
    {
        for (int kind = 0; kind < 3; kind++)
        {
            using var arena = new NewUnpublishedAsyncArena(2); var p = new NewUnpublishedAsyncProbe(); var other = arena.NewConstruct();
            var owner = arena.NewConstructForTest(p); var body = arena.NewBodyForTest(owner); var otherBody = arena.NewBodyForTest(other);
            // MODEL ONLY: unsupported field metadata. These values never acquire a native fd or buffer.
            if (kind == 0) body.Recovered_DescriptorAt28 = 0;
            if (kind == 1) body.Recovered_BufferAt58 = new object();
            if (kind == 2) body.Recovered_DataAt68 = new object();
            Throws<InvalidOperationException>(() => owner.Dispose(), "resource discard refusal " + kind);
            Throws<InvalidOperationException>(() => arena.Dispose(), "shutdown preflight refusal " + kind);
            Check(arena.NewLiveObjects == 2 && arena.NewCountsForTest == (2L, 0L), "both owners retained on refusal");
            Check(ReferenceEquals(body, arena.NewBodyForTest(owner)) && !body.NewOwnershipDropped && !otherBody.NewOwnershipDropped, "same actual bodies retained");
            Trace(p, false);
            Throws<InvalidOperationException>(() => arena.NewConstruct(), "refused resource still consumes budget");
            body.Recovered_DescriptorAt28 = -1; body.Recovered_BufferAt58 = null; body.Recovered_DataAt68 = null;
            owner.Dispose(); Trace(p, true); arena.Dispose();
            Check(arena.NewCountsForTest == (2L, 2L), "restored model state permits actual cleanup");
        }
    }
    private static void ShutdownAndConcurrency()
    {
        for (int round = 0; round < 10; round++)
        {
            var arena = new NewUnpublishedAsyncArena(); var probes = Enumerable.Range(0, 32).Select(_ => new NewUnpublishedAsyncProbe()).ToArray();
            var owners = probes.Select(arena.NewConstructForTest).ToArray();
            Parallel.For(0, 128, i => { owners[i % 32].Dispose(); if (i % 3 == 0) arena.Dispose(); });
            arena.Dispose(); Check(arena.NewCountsForTest == (32L, 32L) && arena.NewLiveObjects == 0, "concurrent exact once real counters");
            foreach (var p in probes) { Trace(p, true); Check(p.Source.Captured!.Recovered_ReferenceCountAt20 == 1 && p.Source.Captured.Recovered_ValueAt98 is null, "concurrent source state preserved"); }
        }
    }
    private static void SaturatedProbe()
    {
        using var arena = new NewUnpublishedAsyncArena(); var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p);
        p.Source.Count = p.Source.Writes.Length;
        owner.Dispose(); Check(p.Source.Overflowed && p.Source.Captured!.NewOwnershipDropped, "full fixed observer cannot interrupt destruction");
        Check(arena.NewLiveObjects == 0 && arena.NewCountsForTest == (1L, 1L), "full observer cleanup still completes");
        Check(p.Source.Captured!.Recovered_ValueAt98 is null && p.Source.Captured.Recovered_ReferenceCountAt20 == 1, "observer saturation no source substitute");
        var failed = new NewUnpublishedAsyncProbe { Fault = NewUnpublishedAsyncFault.BeforePublication };
        failed.Source.Count = failed.Source.Writes.Length;
        Throws<NewUnpublishedAsyncInjectedException>(() => arena.NewConstructForTest(failed), "full probe failed publication");
        Check(failed.Source.Overflowed && failed.Source.Captured!.NewOwnershipDropped, "full probe failure cleanup completes");
        Check(arena.NewCountsForTest == (2L, 2L) && arena.NewLiveObjects == 0, "full probe failure budget returned");
    }
    private static void Churn()
    {
        using var arena = new NewUnpublishedAsyncArena(1);
        for (int i = 0; i < 256; i++)
        {
            var p = new NewUnpublishedAsyncProbe(); var owner = arena.NewConstructForTest(p); var body = arena.NewBodyForTest(owner);
            var before = body.Snapshot(); var known = body.NewCopyKnownness(); owner.Dispose(); Preserved(body, before, known);
            Check(arena.NewLiveObjects == 0, "churn returns budget");
        }
        Check(arena.NewCountsForTest == (256L, 256L), "churn counts real transitions");
    }
    private static int Main()
    {
        try
        {
            using var fixture = JsonDocument.Parse(File.ReadAllText("docs/gs-foundation/async-stream/evidence/source-checks.json"));
            constructor = fixture.RootElement.GetProperty("fieldWriteModel").GetProperty("constructor").EnumerateArray().Select(r => new NewSourceStoreWitness(r.GetProperty("offset").GetInt32(), r.GetProperty("length").GetInt32(), r.GetProperty("value").GetUInt64())).ToArray();
            Run("source construction and direct destruction", Identity); Run("every publication prefix", Failures); Run("budget and slot reuse", Budgets); Run("opaque owner admission", Ownership);
            Run("unsupported resource refusal model", ResourceRefusals); Run("concurrent object and arena disposal", ShutdownAndConcurrency); Run("nonthrowing full fixed probe", SaturatedProbe); Run("bounded actual owner churn", Churn);
            Console.WriteLine(JsonSerializer.Serialize(new { scenarios, assertions, nativeExecuted = false })); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
