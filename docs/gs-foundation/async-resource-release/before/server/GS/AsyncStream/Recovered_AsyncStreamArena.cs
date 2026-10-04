using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.AsyncStream.Tests")]

namespace Jianxia2.Server.GS;

/// <summary>NEW per-arena limits on actual managed objects and total live references.</summary>
public sealed record Recovered_AsyncStreamBudget
{
    public int Objects { get; }
    public int References { get; }
    public Recovered_AsyncStreamBudget(int objects = 32, int references = 64)
    {
        if (objects < 1 || objects > 32) throw new ArgumentOutOfRangeException(nameof(objects));
        if (references < 1 || references > 64) throw new ArgumentOutOfRangeException(nameof(references));
        Objects = objects; References = references;
    }
}

public sealed class Recovered_AsyncStreamReference : IDisposable
{
    internal Recovered_AsyncStreamArena Owner { get; }
    internal Recovered_AsyncStreamReference(Recovered_AsyncStreamArena owner) => Owner = owner;
    public void Dispose() => Owner.NewRelease(this);
}
public enum Recovered_AsyncReleaseStatus { ReferenceReleased, AlreadyReleased, ArenaDisposed }
public readonly record struct Recovered_AsyncReleaseResult(Recovered_AsyncReleaseStatus Status, int? RemainingReferences);
public readonly record struct Recovered_AsyncStreamUsage(int Objects, int References);

/// <summary>
/// NEW CLR allocation and ownership for source-constructed fresh Async objects only.
/// No socket, receive buffer, callback, initialization or setup-admission API exists.
/// Operations are individually serialized; multi-operation transactions are not implied.
/// Native allocation size is provenance, not managed layout/heap accounting.
/// </summary>
public sealed class Recovered_AsyncStreamArena : IDisposable
{
    public const int SourceNativeObjectRequestBytes = 0xa0;
    private readonly object gate = new();
    private readonly Dictionary<Recovered_AsyncStreamReference, KG_AsyncSocketStream> references = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<KG_AsyncSocketStream> bodies = new(ReferenceEqualityComparer.Instance);
    private bool disposed;
    private long constructedObjects;
    public Recovered_AsyncStreamBudget Budget { get; }
    public Recovered_AsyncStreamArena(Recovered_AsyncStreamBudget? budget = null) => Budget = budget ?? new();
    public Recovered_AsyncStreamUsage NewUsage { get { lock (gate) return new(bodies.Count, references.Count); } }

    public Recovered_AsyncStreamReference NewConstruct() => Construct(null);
    private Recovered_AsyncStreamReference Construct(NewAsyncTestProbe? probe)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (bodies.Count >= Budget.Objects || references.Count >= Budget.References)
                throw new InvalidOperationException("NEW managed Async arena budget exhausted.");
            Fail(probe, NewAsyncFault.BeforeObjectAllocation);
            KG_AsyncSocketStream? body = null;
            Recovered_AsyncStreamReference? reference = null;
            try
            {
                body = new(probe);
                constructedObjects++;
                Fail(probe, NewAsyncFault.AfterConstruction);
                reference = new(this);
                bodies.Add(body);
                Fail(probe, NewAsyncFault.AfterBodyInsertion);
                references.Add(reference, body);
                Fail(probe, NewAsyncFault.BeforeConstructionPublication);
                return reference;
            }
            catch
            {
                if (reference is not null) references.Remove(reference);
                // Any actually completed constructor owns its initial reference,
                // even when managed token/body publication subsequently failed.
                if (body is not null) ReleaseBody(body);
                throw;
            }
        }
    }

    public Recovered_AsyncStreamReference NewRetain(Recovered_AsyncStreamReference reference, out int resultingCount)
        => Retain(reference, out resultingCount, null);
    private Recovered_AsyncStreamReference Retain(Recovered_AsyncStreamReference reference, out int resultingCount, NewAsyncTestProbe? probe)
    {
        lock (gate)
        {
            KG_AsyncSocketStream body = RequireLive(reference);
            if (references.Count >= Budget.References) throw new InvalidOperationException("NEW managed Async reference budget exhausted.");
            Fail(probe, NewAsyncFault.BeforeRetainAllocation);
            var retained = new Recovered_AsyncStreamReference(this);
            try
            {
                references.Add(retained, body);
                Fail(probe, NewAsyncFault.BeforeRetainPublication);
                resultingCount = ++body.Recovered_ReferenceCountAt20;
                return retained;
            }
            catch { references.Remove(retained); throw; }
        }
    }

    public Recovered_AsyncReleaseResult NewRelease(Recovered_AsyncStreamReference reference)
    {
        lock (gate)
        {
            RequireOwner(reference);
            if (disposed) return new(Recovered_AsyncReleaseStatus.ArenaDisposed, null);
            if (!references.Remove(reference, out KG_AsyncSocketStream? body))
                return new(Recovered_AsyncReleaseStatus.AlreadyReleased, null);
            return new(Recovered_AsyncReleaseStatus.ReferenceReleased, ReleaseBody(body));
        }
    }
    private int ReleaseBody(KG_AsyncSocketStream body)
    {
        // NEW lock serialization, source post-decrement ordering. Live tokens and
        // small budgets keep the public API in the positive-reference domain.
        int remaining = --body.Recovered_ReferenceCountAt20;
        if (KG_AsyncSocketStream.Recovered_FinalizeForPostReleaseCount(remaining))
        {
            body.Recovered_FreshCleanup();
            body.Recovered_Destructor();
            bodies.Remove(body);
            body.NewDropOwnership();
        }
        return remaining;
    }
    public Recovered_FreshAsyncStreamState NewInspect(Recovered_AsyncStreamReference reference)
    {
        lock (gate) return RequireLive(reference).Snapshot();
    }
    /// <summary>NEW copied source-knownness mask: one byte per source byte, 1 known/0 unknown.</summary>
    public byte[] NewCopySourceKnownness(Recovered_AsyncStreamReference reference)
    {
        lock (gate) return RequireLive(reference).NewCopyKnownness();
    }
    private void RequireOwner(Recovered_AsyncStreamReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);
        if (!ReferenceEquals(reference.Owner, this)) throw new ArgumentException("Reference belongs to another arena.", nameof(reference));
    }
    private KG_AsyncSocketStream RequireLive(Recovered_AsyncStreamReference reference)
    {
        RequireOwner(reference);
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!references.TryGetValue(reference, out KG_AsyncSocketStream? body)) throw new ObjectDisposedException(nameof(Recovered_AsyncStreamReference));
        return body;
    }
    /// <summary>NEW shutdown releases every tracked reference through the zero-count path.</summary>
    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            disposed = true;
            while (references.Count != 0)
            {
                var cursor = references.GetEnumerator();
                cursor.MoveNext(); var current = cursor.Current;
                references.Remove(current.Key);
                ReleaseBody(current.Value);
            }
        }
    }

    private static void Fail(NewAsyncTestProbe? probe, NewAsyncFault boundary)
    {
        if (probe?.Fault == boundary) throw new NewAsyncInjectedException(boundary);
    }
    internal Recovered_AsyncStreamReference NewConstructForTest(NewAsyncTestProbe probe) => Construct(probe);
    internal Recovered_AsyncStreamReference NewRetainForTest(Recovered_AsyncStreamReference reference, out int count, NewAsyncTestProbe probe)
        => Retain(reference, out count, probe);
    internal KG_AsyncSocketStream NewBodyForTest(Recovered_AsyncStreamReference reference) { lock (gate) return RequireLive(reference); }
    internal long NewConstructedObjectsForTest { get { lock (gate) return constructedObjects; } }
}
internal sealed class NewAsyncInjectedException(NewAsyncFault fault) : Exception("NEW injected managed Async fault: " + fault);
