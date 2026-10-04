using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.AsyncUnpublished.Tests")]

namespace Jianxia2.Server.GS;

/// <summary>NEW opaque ownership of one actually constructed, unpublished Async object.</summary>
public sealed class NewUnpublishedAsyncObject : IDisposable
{
    internal NewUnpublishedAsyncArena Owner { get; }
    internal NewUnpublishedAsyncObject(NewUnpublishedAsyncArena owner) => Owner = owner;
    public void Dispose() => Owner.NewDiscard(this);
}

public enum NewUnpublishedAsyncDiscardStatus { DirectDestroyed, AlreadyDiscarded, ArenaDisposed }

/// <summary>
/// NEW bounded CLR ownership for the native caller's constructor/direct-destructor path.
/// ObjectLimit (1..32) is an implementation limit, not a recovered native capacity.
/// Every object has one owner; no reference-retain or resource-installation API exists.
/// Discard restores the source vtable and drops managed ownership without source Release
/// or UnInit. Source deallocation and CLR collection timing are not claimed equivalent.
/// </summary>
public sealed partial class NewUnpublishedAsyncArena : IDisposable
{
    private readonly object gate = new();
    private readonly Dictionary<NewUnpublishedAsyncObject, KG_AsyncSocketStream> objects = new(ReferenceEqualityComparer.Instance);
    private bool disposed;
    private long constructions, destructions;
    public int ObjectLimit { get; }
    public NewUnpublishedAsyncArena(int objectLimit = 32)
    {
        if (objectLimit < 1 || objectLimit > 32) throw new ArgumentOutOfRangeException(nameof(objectLimit));
        ObjectLimit = objectLimit;
    }
    public int NewLiveObjects { get { lock (gate) return objects.Count; } }
    public NewUnpublishedAsyncObject NewConstruct() => Construct(null);
    private NewUnpublishedAsyncObject Construct(NewUnpublishedAsyncProbe? probe)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (objects.Count >= ObjectLimit) throw new InvalidOperationException("NEW unpublished Async object budget exhausted.");
            Fail(probe, NewUnpublishedAsyncFault.BeforeConstruction);
            KG_AsyncSocketStream? body = null;
            NewUnpublishedAsyncObject? owner = null;
            try
            {
                body = new(probe?.Source);
                unchecked { constructions++; }
                Fail(probe, NewUnpublishedAsyncFault.AfterConstruction);
                owner = new(this);
                if (probe is not null) probe.CapturedOwner = owner;
                Fail(probe, NewUnpublishedAsyncFault.AfterOwnerAllocation);
                objects.Add(owner, body);
                Fail(probe, NewUnpublishedAsyncFault.AfterOwnerInsertion);
                Fail(probe, NewUnpublishedAsyncFault.BeforePublication);
                return owner;
            }
            catch
            {
                if (owner is not null) objects.Remove(owner);
                // A completed constructor is the only authority for this cleanup.
                // Failed allocation before constructor completion owns no source object.
                if (body is not null) DirectDestroy(body);
                throw;
            }
        }
    }

    public NewUnpublishedAsyncDiscardStatus NewDiscard(NewUnpublishedAsyncObject owner)
    {
        lock (gate)
        {
            RequireOwner(owner);
            if (newActiveResourceSessions != 0) throw new InvalidOperationException("Cannot discard while a resource session is active.");
            if (disposed) return NewUnpublishedAsyncDiscardStatus.ArenaDisposed;
            if (!objects.TryGetValue(owner, out KG_AsyncSocketStream? body)) return NewUnpublishedAsyncDiscardStatus.AlreadyDiscarded;
            RequireResourceEmpty(body); // Refusal retains this exact owner and its budget.
            DirectDestroy(body);
            objects.Remove(owner);
            return NewUnpublishedAsyncDiscardStatus.DirectDestroyed;
        }
    }
    private void DirectDestroy(KG_AsyncSocketStream body)
    {
        // 0x4ab73b -> 0x4aa2ae, then source deallocation at 0x13543c0. No refcount decrement or +0x98 write.
        body.Recovered_Destructor();
        body.NewDropOwnership();
        unchecked { destructions++; }
    }
    private static void RequireResourceEmpty(KG_AsyncSocketStream body)
    {
        if (body.NewInstalledOwnership is not null ||
            body.NewResourceRelease is NewAsyncReleaseProgress.Pending or NewAsyncReleaseProgress.UnInitCompleted ||
            body.Recovered_BufferAt58 is not null || body.Recovered_DataAt68 is not null || body.Recovered_DescriptorAt28 != -1 || body.NewOwnedReceiveBuffer is not null ||
            body.NewResourcePhase is NewAsyncResourcePhase.Initialized or NewAsyncResourcePhase.Uninitializing)
            throw new InvalidOperationException("NEW direct destruction requires no owned buffer/data or descriptor.");
    }
    public Recovered_FreshAsyncStreamState NewInspect(NewUnpublishedAsyncObject owner)
    {
        lock (gate) { KG_AsyncSocketStream body = RequireLive(owner); RequireResourceEmpty(body); return body.Snapshot(); }
    }
    /// <summary>NEW independent copy of source-byte knownness, including unknown +0x98.</summary>
    public byte[] NewCopySourceKnownness(NewUnpublishedAsyncObject owner)
    {
        lock (gate)
        {
            KG_AsyncSocketStream body = RequireLive(owner);
            if (body.NewInstalledOwnership is not null) throw new InvalidOperationException("Old owner observation authority has transferred.");
            return body.NewCopyKnownness();
        }
    }
    private void RequireOwner(NewUnpublishedAsyncObject owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (!ReferenceEquals(owner.Owner, this)) throw new ArgumentException("Object belongs to another unpublished arena.", nameof(owner));
    }
    private KG_AsyncSocketStream RequireLive(NewUnpublishedAsyncObject owner)
    {
        RequireOwner(owner);
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!objects.TryGetValue(owner, out KG_AsyncSocketStream? body)) throw new ObjectDisposedException(nameof(NewUnpublishedAsyncObject));
        return body;
    }
    /// <summary>NEW atomic admission: any unsupported resource refuses shutdown before ownership changes.</summary>
    public void Dispose()
    {
        lock (gate)
        {
            if (newActiveResourceSessions != 0) throw new InvalidOperationException("Cannot dispose arena while a resource session is active.");
            if (disposed) return;
            foreach (KG_AsyncSocketStream body in objects.Values) RequireResourceEmpty(body);
            foreach (KG_AsyncSocketStream body in objects.Values) DirectDestroy(body);
            objects.Clear();
            newResourceBuffers?.Dispose();
            disposed = true;
        }
    }
    private static void Fail(NewUnpublishedAsyncProbe? probe, NewUnpublishedAsyncFault boundary)
    {
        if (probe?.Fault == boundary) throw new NewUnpublishedAsyncInjectedException(boundary);
    }
    internal NewUnpublishedAsyncObject NewConstructForTest(NewUnpublishedAsyncProbe probe) => Construct(probe);
    internal KG_AsyncSocketStream NewBodyForTest(NewUnpublishedAsyncObject owner) { lock (gate) return RequireLive(owner); }
    internal (long Constructions, long Destructions) NewCountsForTest { get { lock (gate) return (constructions, destructions); } }
}

internal enum NewUnpublishedAsyncFault { None, BeforeConstruction, AfterConstruction, AfterOwnerAllocation, AfterOwnerInsertion, BeforePublication }
internal sealed class NewUnpublishedAsyncProbe
{
    internal readonly NewAsyncTestProbe Source = new();
    internal NewUnpublishedAsyncFault Fault;
    internal NewUnpublishedAsyncObject? CapturedOwner;
}
internal sealed class NewUnpublishedAsyncInjectedException(NewUnpublishedAsyncFault fault) : Exception("NEW unpublished Async fault: " + fault);
