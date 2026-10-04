using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS;
using A = Jianxia2.Server.GS.Recovered_KgBufferAllocator;
using I = Jianxia2.Server.GS.Recovered_KgBufferAllocator.NewBufferDataIdentity;

internal static class Program
{
    private static int checks, scenarios;
    private static void Check(bool ok, string why) { Interlocked.Increment(ref checks); if (!ok) throw new Exception(why); }
    private static void Throws<T>(Action action, string why) where T : Exception
    { try { action(); } catch (T) { Check(true, why); return; } throw new Exception("Expected " + typeof(T).Name + ": " + why); }
    private static void Run(string name, Action test) { test(); scenarios++; Console.WriteLine("PASS " + name); }
    private static void Empty(A a) => Check(a.NewUsage == new Recovered_KgBufferUsage(0, 0, 0), "actual storage/reference budget empty");
    private static void Alias()
    {
        using var a = new A();
        foreach (int size in new[] { 0, 1, 42, 8192, 65536 })
        {
            var r = a.NewAllocate(size); var backing = a.NewBackingForTest(r); var usage = a.NewUsage;
            I identity = a.NewGetDataIdentity(r);
            Check(ReferenceEquals(identity, a.NewGetDataIdentity(r)), "same actual body caches one identity");
            Check(a.NewReferenceCount(r) == 1 && a.NewUsage == usage, "GetData identity adds no source reference/storage");
            var probe = new NewBufferDataProbe(); var b = identity.NewBorrowForTest(probe);
            Check(b.Bytes.Length == size && a.NewActiveDataBorrowsForTest == 1, "actual payload length and active lifetime");
            Check(a.Recovered_GetSize(r) == size && a.NewGetRequestedSize(r) == size, "actual independent source sizes");
            Check(a.NewReferenceCount(r) == 1 && a.NewUsage == usage, "borrow adds no source reference");
            if (size != 0)
            {
                Check(b.Bytes.Overlaps(backing.AsSpan(8), out int offset) && offset == 0, "same actual backing at payload+8, not copy");
                b.Bytes[0] = 0x73; b.Bytes[^1] = 0x91;
                Check(backing[8] == (size == 1 ? 0x91 : 0x73) && backing[^1] == 0x91, "alias writes actual storage");
                byte[] observed = new byte[size]; a.NewRead(r, 0, observed);
                Check(observed[0] == backing[8] && observed[^1] == 0x91, "copy read observes alias mutation");
                observed[0] = 7; Check(backing[8] != 7, "copy observation is independent");
            }
            Check(backing.AsSpan(0, 8).IndexOfAnyExcept((byte)0) == -1, "headroom is excluded");
            var alias = b; b.Dispose(); alias.Dispose();
            Check(probe.BorrowAllocations == 1 && probe.BorrowRegistrations == 1 && probe.BorrowUnregistrations == 1 && probe.BorrowRetirements == 1, "shared actual retirement counted once");
            Throws<ObjectDisposedException>(() => _ = b.Bytes.Length, "retired borrow property refuses");
            Check(a.NewActiveDataBorrowsForTest == 0 && a.NewReferenceCount(r) == 1, "borrow ends without source Release");
            Check(a.NewRelease(r).RemainingReferences == 0, "actual final source Release");
            Check(backing.All(x => x == 0), "actual storage cleared by existing release policy");
            Throws<ObjectDisposedException>(() => identity.NewBorrow(), "identity invalid after final release"); Empty(a);
        }
    }
    private static void RetainedBody()
    {
        using var a = new A(); var first = a.NewAllocate(8192); var identity = a.NewGetDataIdentity(first);
        var retained = a.NewRetain(first, out int count); Check(count == 2, "explicit source retain only");
        Check(ReferenceEquals(identity, a.NewGetDataIdentity(retained)), "retained reference points to same data identity");
        Check(a.NewRelease(first).RemainingReferences == 1, "first release preserves true body");
        Throws<ObjectDisposedException>(() => a.NewGetDataIdentity(first), "released token cannot get identity again");
        using (var b = identity.NewBorrow()) { b.Bytes[19] = 0xa4; Check(a.NewBackingForTest(retained)[27] == 0xa4, "old identity remains actual alias while source ref exists"); }
        Check(a.NewReferenceCount(retained) == 1, "borrow neither retained nor released");
        retained.Dispose(); Throws<ObjectDisposedException>(() => identity.NewBorrow(), "last retained release invalidates identity"); Empty(a);
    }
    private static void NeverResurrect()
    {
        using var a = new A(new(buffers: 1, references: 1)); I? previous = null;
        for (int n = 0; n < 64; n++)
        {
            var r = a.NewAllocate(42); var identity = a.NewGetDataIdentity(r);
            if (previous is not null)
            {
                Check(!ReferenceEquals(previous, identity), "new actual body receives a new identity");
                Throws<ObjectDisposedException>(() => previous.NewBorrow(), "old identity cannot borrow later allocation");
            }
            using (var b = identity.NewBorrow()) { b.Bytes[0] = (byte)n; }
            r.Dispose(); previous = identity;
        }
        Empty(a);
        var forced = new A(); var reference = forced.NewAllocate(8192); var id = forced.NewGetDataIdentity(reference); var bytes = forced.NewBackingForTest(reference);
        forced.Dispose(); Check(bytes.All(x => x == 0), "forced shutdown clears real backing");
        Throws<ObjectDisposedException>(() => id.NewBorrow(), "forced shutdown invalidates old identity");
        reference.Dispose(); forced.Dispose(); Empty(forced);
    }
    private static void ReentrantGuards()
    {
        using var a = new A(); var r = a.NewAllocate(8192); var other = a.NewAllocate(42); a.Recovered_WriteMode0SetupHeader(other);
        var id = a.NewGetDataIdentity(r); var otherId = a.NewGetDataIdentity(other); var before = a.NewUsage;
        using (var b = id.NewBorrow())
        {
            b.Bytes[7] = 0x6b;
            Throws<InvalidOperationException>(() => a.NewRelease(r), "same-thread same-body Release is refused");
            Throws<InvalidOperationException>(() => a.NewRelease(other), "same-allocator other Release is refused");
            Throws<InvalidOperationException>(() => a.Dispose(), "same-thread forced Dispose is refused");
            Throws<InvalidOperationException>(() => a.NewWrite(r, 0, new byte[] { 2 }), "same-body write conflicts");
            Throws<InvalidOperationException>(() => a.NewWrite(other, 0, new byte[] { 2 }), "same-allocator write conflicts");
            Throws<InvalidOperationException>(() => a.Recovered_WriteMode0SetupHeader(other), "header write conflicts");
            Throws<InvalidOperationException>(() => a.NewBorrowMode0SetupForSend(other), "mode0 borrowing conflicts");
            Throws<InvalidOperationException>(() => id.NewBorrow(), "nested mutable borrowing conflicts");
            Throws<InvalidOperationException>(() => otherId.NewBorrow(), "other-body mutable borrowing conflicts");
            Check(a.NewUsage == before && a.NewReferenceCount(r) == 1 && a.NewReferenceCount(other) == 1, "all refusals preserve source refs and storage");
            Check(a.NewActiveDataBorrowsForTest == 1 && b.Bytes[7] == 0x6b, "all refusals preserve actual current borrow");
        }
        using (var send = a.NewBorrowMode0SetupForSend(other)) Check(send.Bytes.Length == 44, "mode0 works after data borrow finishes");
        a.NewWrite(r, 0, new byte[] { 3 }); Check(a.NewBackingForTest(r)[8] == 3, "ordinary write resumes");
        r.Dispose(); other.Dispose(); Empty(a);
    }
    private static void Mode0Conflict()
    {
        using var a = new A(); var r = a.NewAllocate(42); a.Recovered_WriteMode0SetupHeader(r); var id = a.NewGetDataIdentity(r); var usage = a.NewUsage;
        using (var send = a.NewBorrowMode0SetupForSend(r))
        {
            Throws<InvalidOperationException>(() => id.NewBorrow(), "data borrower cannot overlap real mode0 borrow");
            Check(send.Bytes.Length == 44 && send.Bytes[0] == 44 && a.NewUsage == usage, "mode0 backing/header retained on refusal");
            Check(a.NewActiveDataBorrowsForTest == 0, "failed conflict does not reserve data lease");
        }
        using (var data = id.NewBorrow()) Check(data.Bytes.Length == 42, "data borrower enters after mode0 disposal");
        r.Dispose(); Empty(a);
    }
    private static void ThreadAffinity()
    {
        using var a = new A(); var r = a.NewAllocate(8192); var probe = new NewBufferDataProbe(); var b = a.NewGetDataIdentity(r).NewBorrowForTest(probe); var usage = a.NewUsage;
        var wrong = Task.Run(() => { Throws<InvalidOperationException>(() => _ = b.Bytes.Length, "wrong-thread Bytes"); Throws<InvalidOperationException>(() => b.Dispose(), "wrong-thread Dispose"); });
        Check(wrong.Wait(2000), "wrong-thread calls refuse without waiting for creator lock"); wrong.GetAwaiter().GetResult();
        Check(a.NewUsage == usage && a.NewActiveDataBorrowsForTest == 1 && b.Bytes.Length == 8192 && probe.BorrowRetirements == 0, "wrong-thread operations change no lifetime");
        b.Dispose(); b.Dispose();
        Task.Run(() => Throws<InvalidOperationException>(() => b.Dispose(), "wrong-thread repeated Dispose still rejects")).GetAwaiter().GetResult();
        Check(probe.BorrowRetirements == 1 && probe.BorrowUnregistrations == 1, "one creator retirement"); r.Dispose(); Empty(a);
    }
    private static void OtherThreadsAndAllocators()
    {
        using var a = new A(); var r = a.NewAllocate(42); var id = a.NewGetDataIdentity(r); var b = id.NewBorrow();
        using var started = new ManualResetEventSlim(); using var ended = new ManualResetEventSlim();
        var waiter = Task.Run(() => { started.Set(); a.NewRelease(r); ended.Set(); });
        Check(started.Wait(2000) && !ended.Wait(50), "other thread remains pending while synchronous borrow is held");
        var independent = Task.Run(() => { using var different = new A(); using var own = different.NewAllocate(1); using var borrow = different.NewGetDataIdentity(own).NewBorrow(); borrow.Bytes[0] = 9; });
        Check(independent.Wait(2000), "other allocator is independent"); independent.GetAwaiter().GetResult();
        b.Dispose(); Check(waiter.Wait(2000), "pending real Release finishes after borrow"); waiter.GetAwaiter().GetResult();
        Check(ended.IsSet, "actual other-thread Release completed"); Throws<ObjectDisposedException>(() => id.NewBorrow(), "other-thread final release invalidates identity"); Empty(a);
    }
    private static void FaultPrefixes()
    {
        foreach (var fault in Enum.GetValues<NewBufferDataFault>().Where(x => x != NewBufferDataFault.None))
        {
            using var a = new A(); using var r = a.NewAllocate(8192); var usage = a.NewUsage; var p = new NewBufferDataProbe { Fault = fault };
            if (fault <= NewBufferDataFault.BeforeIdentityPublication)
            {
                Throws<NewBufferDataInjectedException>(() => a.NewGetDataIdentityForTest(r, p), "identity failure " + fault);
                Check(p.IdentityAllocations == (fault == NewBufferDataFault.BeforeIdentityAllocation ? 0 : 1), "actual identity allocation prefix");
                if (p.Identity is not null) Throws<ObjectDisposedException>(() => p.Identity.NewBorrow(), "unpublished failed identity cannot borrow");
                var good = a.NewGetDataIdentity(r); Check(!ReferenceEquals(good, p.Identity), "failed identity never reactivates");
            }
            else
            {
                var id = a.NewGetDataIdentity(r);
                Throws<NewBufferDataInjectedException>(() => id.NewBorrowForTest(p), "borrow failure " + fault);
                int allocated = fault == NewBufferDataFault.BeforeBorrowAllocation ? 0 : 1;
                int registered = fault == NewBufferDataFault.BeforeBorrowPublication ? 1 : 0;
                Check(p.BorrowAllocations == allocated && p.BorrowRetirements == allocated, "actual borrow allocation retired");
                Check(p.BorrowRegistrations == registered && p.BorrowUnregistrations == registered, "registered prefix undone exactly");
                if (p.Borrow is not null) { Throws<ObjectDisposedException>(() => _ = p.Borrow.Bytes.Length, "failed borrow refuses access"); p.Borrow.Dispose(); }
                using var retry = id.NewBorrow(); Check(retry.Bytes.Length == 8192, "same real identity remains usable after borrow fault");
            }
            Check(a.NewActiveDataBorrowsForTest == 0 && a.NewUsage == usage && a.NewReferenceCount(r) == 1, "all NEW failures preserve actual source owner");
            var work = Task.Run(() => { using var recovered = a.NewGetDataIdentity(r).NewBorrow(); Check(recovered.Bytes.Length == 8192, "another thread borrows after failed prefix"); });
            Check(work.Wait(2000), "every failure releases all monitor recursion levels"); work.GetAwaiter().GetResult();
        }
    }
    private static void ConcurrentReuse()
    {
        using var a = new A(); using var r = a.NewAllocate(8192); var identity = a.NewGetDataIdentity(r); var usage = a.NewUsage;
        Parallel.For(0, 400, i =>
        {
            Check(ReferenceEquals(identity, a.NewGetDataIdentity(r)), "concurrent callers get same body identity");
            var p = new NewBufferDataProbe(); using (var b = identity.NewBorrowForTest(p))
            { b.Bytes[i] = (byte)(i % 256); Check(a.NewBackingForTest(r)[8 + i] == (byte)(i % 256), "serialized actual alias mutation"); }
            Check(p.BorrowRegistrations == 1 && p.BorrowUnregistrations == 1 && p.BorrowRetirements == 1, "concurrent per-borrow transitions");
        });
        Check(a.NewUsage == usage && a.NewReferenceCount(r) == 1 && a.NewActiveDataBorrowsForTest == 0, "concurrency adds no source refs or storage");
    }
    private static void FixedObservations()
    {
        using var a = new A(); using var r = a.NewAllocate(42); var id = a.NewGetDataIdentity(r); var p = new NewBufferDataProbe();
        for (int i = 0; i < 4; i++) { var b = id.NewBorrowForTest(p); b.Dispose(); b.Dispose(); }
        Check(p.BorrowAllocations == 4 && p.BorrowRegistrations == 4 && p.BorrowUnregistrations == 4 && p.BorrowRetirements == 4, "shared probe accumulates four real retirements");
        var last = id.NewBorrowForTest(p);
        // MODEL ONLY: observation-counter wrap cannot interrupt actual monitor/lifetime cleanup.
        p.BorrowUnregistrations = int.MaxValue; p.BorrowRetirements = int.MaxValue;
        last.Dispose();
        Check(p.BorrowUnregistrations == int.MinValue && p.BorrowRetirements == int.MinValue, "fixed observations wrap without throwing");
        Check(a.NewActiveDataBorrowsForTest == 0 && a.NewReferenceCount(r) == 1, "counter wrap cannot retain borrow or alter source owner");
        Task.Run(() => { using var next = id.NewBorrow(); Check(next.Bytes.Length == 42, "counter wrap releases monitor"); }).GetAwaiter().GetResult();
    }
    private static void Admission()
    {
        using var a = new A(); using var foreign = new A(); using var r = a.NewAllocate(1);
        Throws<ArgumentNullException>(() => a.NewGetDataIdentity(null!), "null reference");
        Throws<ArgumentException>(() => foreign.NewGetDataIdentity(r), "foreign source reference");
        Check(a.NewReferenceCount(r) == 1 && a.NewUsage.Buffers == 1, "admission refusals preserve owner");
        Check(typeof(A).GetMethod("NewGetDataIdentity", BindingFlags.Public | BindingFlags.Instance) is null, "no public data identity API");
        Check(typeof(I).GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).All(x => x.IsPrivate), "identity cannot wrap arbitrary storage");
        Check(typeof(I.NewBufferDataBorrow).GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).All(x => x.IsPrivate), "borrow construction is private");
        var cached = a.NewGetDataIdentity(r); var probe = new NewBufferDataProbe { Fault = NewBufferDataFault.BeforeIdentityAllocation };
        Check(ReferenceEquals(cached, a.NewGetDataIdentityForTest(r, probe)) && probe.IdentityAllocations == 0, "cached GetData does not allocate another identity");
    }
    private static int Main()
    {
        try
        {
            Run("same real backing and bounded payload alias", Alias); Run("retained source reference preserves data identity", RetainedBody); Run("last release and forced shutdown never resurrect", NeverResurrect);
            Run("reentrant allocator guards preserve state", ReentrantGuards); Run("mode0 borrowed storage conflict", Mode0Conflict); Run("thread-affine shared disposal", ThreadAffinity);
            Run("cross-thread lifetime and independent allocators", OtherThreadsAndAllocators); Run("all injected identity and borrow prefixes", FaultPrefixes); Run("concurrent cached identity reuse", ConcurrentReuse); Run("friend-only live owner admission", Admission); Run("nonthrowing fixed observations", FixedObservations);
            Console.WriteLine(JsonSerializer.Serialize(new { scenarios, assertions = checks, sourceAddRefsByIdentityOrBorrow = 0, originalGsExecuted = false })); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
