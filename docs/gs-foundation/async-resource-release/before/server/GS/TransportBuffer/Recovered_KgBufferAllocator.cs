using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("GsFoundation.TransportBuffer.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.BufferDataAlias.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.AsyncStream")]
[assembly: InternalsVisibleTo("GsFoundation.SetupPayload")]
[assembly: InternalsVisibleTo("GsFoundation.SetupSend.LinuxX64.Tests")]

namespace Jianxia2.Server.GS;

/// <summary>NEW small managed budgets, including eight owned headroom bytes per body.</summary>
public sealed record Recovered_KgBufferBudget
{
    public const int NewMaximumPayloadBytes = 65536;
    public const int NewMaximumStorageBytes = 2 * 1024 * 1024;
    public const int NewMaximumBuffers = 32;
    public const int NewMaximumReferences = 64;
    public int PayloadBytes { get; }
    public int StorageBytes { get; }
    public int Buffers { get; }
    public int References { get; }

    public Recovered_KgBufferBudget(int payloadBytes = NewMaximumPayloadBytes,
        int storageBytes = NewMaximumStorageBytes, int buffers = NewMaximumBuffers,
        int references = NewMaximumReferences)
    {
        if (payloadBytes < 0 || payloadBytes > NewMaximumPayloadBytes) throw new ArgumentOutOfRangeException(nameof(payloadBytes));
        if (storageBytes < 8 || storageBytes > NewMaximumStorageBytes) throw new ArgumentOutOfRangeException(nameof(storageBytes));
        if (buffers < 1 || buffers > NewMaximumBuffers) throw new ArgumentOutOfRangeException(nameof(buffers));
        if (references < 1 || references > NewMaximumReferences) throw new ArgumentOutOfRangeException(nameof(references));
        PayloadBytes = payloadBytes; StorageBytes = storageBytes; Buffers = buffers; References = references;
    }
}

/// <summary>NEW opaque per-reference lifetime token. It never exposes the backing array.</summary>
public sealed class Recovered_KgBufferReference : IDisposable
{
    internal Recovered_KgBufferAllocator Owner { get; }
    internal Recovered_KgBufferReference(Recovered_KgBufferAllocator owner) => Owner = owner;
    public void Dispose() => Owner.NewRelease(this);
}

public enum Recovered_KgBufferReleaseStatus { ReferenceReleased, AlreadyReleased, AllocatorDisposed }
public readonly record struct Recovered_KgBufferReleaseResult(Recovered_KgBufferReleaseStatus Status, int? RemainingReferences);
public readonly record struct Recovered_KgBufferUsage(int Buffers, int References, long BackingBytes);

/// <summary>
/// Source-bounded KG_Buffer initial size/headroom/reference lifetime with a NEW real
/// managed allocator. It does not reproduce KG_Memory, object/vtable layout, native
/// pointer access, resize interfaces, setup, callbacks, sockets or packet validation.
/// Each operation is serialized. Multi-operation transactions require caller coordination.
/// Every allocated byte is explicitly NEW zero-initialized; native content is unknown.
/// </summary>
public sealed class Recovered_KgBufferAllocator : IDisposable
{
    public const int SourceHeadroomBytes = 8; // 0x4a3a22; object 0x28, data at allocation+0x30.
    private readonly object gate = new();
    private readonly Dictionary<Recovered_KgBufferReference, KG_Buffer> references = new(ReferenceEqualityComparer.Instance);
    private readonly HashSet<KG_Buffer> bodies = new(ReferenceEqualityComparer.Instance);
    private long ownedBytes;
    private bool disposed;
    private long storageAllocations;
    private int newActiveDataBorrows; // NEW exclusive synchronous mutable borrow, no source AddRef.
    private int newActiveMode0Borrows; // NEW synchronous lifetime guard, not native refcount.
    // Proven source class name; managed source-role representation, not native ABI.
    private sealed class KG_Buffer
    {
        internal byte[]? Bytes;
        internal readonly int RequestedSize; // source object+0x18
        internal readonly int ReportedSize;  // source object+0x1c, separately initialized
        internal NewBufferDataIdentity? DataIdentity; // NEW cached identity, not a source field.
        internal int References = 1;        // source object+0x10
        internal KG_Buffer(byte[] bytes, int size) { Bytes = bytes; RequestedSize = size; ReportedSize = size; }
    }

    public Recovered_KgBufferBudget Budget { get; }
    public Recovered_KgBufferAllocator(Recovered_KgBufferBudget? budget = null) => Budget = budget ?? new();
    public Recovered_KgBufferUsage NewUsage { get { lock (gate) return new(bodies.Count, references.Count, ownedBytes); } }

    /// <summary>
    /// NEW managed allocation, supporting size zero (source request becomes 0x30).
    /// Guards reject native wrapping and budget excess before allocation. The CLR
    /// supplies initialized storage; no native malloc-content equivalence is claimed.
    /// Allocation/ordinary exceptions propagate after unpublished storage is cleared.
    /// </summary>
    public Recovered_KgBufferReference NewAllocate(int requestedSize) => Allocate(requestedSize, null);

    private Recovered_KgBufferReference Allocate(int requestedSize, NewBufferTestProbe? probe)
    {
        lock (gate)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if (requestedSize < 0 || requestedSize > Budget.PayloadBytes) throw new ArgumentOutOfRangeException(nameof(requestedSize));
            int backingSize = checked(requestedSize + SourceHeadroomBytes);
            if (bodies.Count >= Budget.Buffers || references.Count >= Budget.References || ownedBytes + backingSize > Budget.StorageBytes)
                throw new InvalidOperationException("NEW managed buffer budget exhausted.");
            Fail(probe, NewBufferFault.BeforeStorageAllocation);
            byte[]? bytes = null;
            KG_Buffer? body = null;
            Recovered_KgBufferReference? reference = null;
            try
            {
                bytes = new byte[backingSize]; // NEW zero initialization of payload AND headroom.
                storageAllocations++;
                if (probe is not null)
                {
                    probe.CapturedStorage = bytes;
                    if (probe.FillForCleanupTest) Array.Fill(bytes, (byte)0xa5);
                }
                Fail(probe, NewBufferFault.AfterStorageAllocation);
                body = new(bytes, requestedSize);
                reference = new(this);
                Fail(probe, NewBufferFault.AfterBodyConstruction);
                bodies.Add(body);
                Fail(probe, NewBufferFault.AfterBodyInsertion);
                references.Add(reference, body);
                Fail(probe, NewBufferFault.BeforeAllocationPublication);
                ownedBytes += backingSize;
                return reference;
            }
            catch
            {
                if (reference is not null) references.Remove(reference);
                if (body is not null) { bodies.Remove(body); body.Bytes = null; body.References = 0; }
                if (bytes is not null) Array.Clear(bytes);
                throw;
            }
        }
    }

    /// <summary>
    /// NEW lease API for source AddRef's post-increment count. A live reference from
    /// this allocator is required. Fallible token work finishes before count commit;
    /// allocation failure cannot leave a phantom reference. No overflow/resurrection.
    /// </summary>
    public Recovered_KgBufferReference NewRetain(Recovered_KgBufferReference reference, out int resultingCount)
        => Retain(reference, out resultingCount, null);

    private Recovered_KgBufferReference Retain(Recovered_KgBufferReference reference, out int resultingCount, NewBufferTestProbe? probe)
    {
        lock (gate)
        {
            KG_Buffer body = RequireLive(reference);
            if (references.Count >= Budget.References) throw new InvalidOperationException("NEW managed reference budget exhausted.");
            Fail(probe, NewBufferFault.BeforeRetainAllocation);
            var retained = new Recovered_KgBufferReference(this);
            try
            {
                references.Add(retained, body);
                Fail(probe, NewBufferFault.BeforeRetainPublication);
                resultingCount = ++body.References;
                return retained;
            }
            catch { references.Remove(retained); throw; }
        }
    }

    /// <summary>
    /// A real decrement returns its post-decrement count. Last release clears and
    /// drops the backing. Repeated/forced-disposed release returns a distinct NEW
    /// status and no count; it does not emulate native negative-refcount destruction.
    /// Wrong-owner tokens throw before mutation, even if this allocator is disposed.
    /// </summary>
    public Recovered_KgBufferReleaseResult NewRelease(Recovered_KgBufferReference reference)
    {
        lock (gate)
        {
            RequireOwner(reference);
            if (disposed) return new(Recovered_KgBufferReleaseStatus.AllocatorDisposed, null);
            if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot release buffer references during a synchronous setup/data borrow.");
            if (!references.Remove(reference, out KG_Buffer? body)) return new(Recovered_KgBufferReleaseStatus.AlreadyReleased, null);
            int remaining = --body.References;
            if (remaining == 0) { ClearStorage(body); bodies.Remove(body); }
            return new(Recovered_KgBufferReleaseStatus.ReferenceReleased, remaining);
        }
    }

    public uint NewGetRequestedSize(Recovered_KgBufferReference reference) { lock (gate) return (uint)RequireLive(reference).RequestedSize; }
    public uint Recovered_GetSize(Recovered_KgBufferReference reference) { lock (gate) return (uint)RequireLive(reference).ReportedSize; }
    public int NewReferenceCount(Recovered_KgBufferReference reference) { lock (gate) return RequireLive(reference).References; }

    /// <summary>NEW bounded copy API; offset is payload-relative and excludes headroom.</summary>
    public void NewWrite(Recovered_KgBufferReference reference, int offset, ReadOnlySpan<byte> input)
    {
        lock (gate)
        {
            KG_Buffer body = RequireLive(reference);
            if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot write while this allocator has a synchronous setup/data borrow.");
            CheckRange(body, offset, input.Length);
            input.CopyTo(body.Bytes!.AsSpan(SourceHeadroomBytes + offset, input.Length));
        }
    }
    public void NewRead(Recovered_KgBufferReference reference, int offset, Span<byte> output)
    {
        lock (gate)
        {
            KG_Buffer body = RequireLive(reference);
            CheckRange(body, offset, output.Length);
            body.Bytes!.AsSpan(SourceHeadroomBytes + offset, output.Length).CopyTo(output);
        }
    }
    /// <summary>NEW caller-owned copy, outside allocator backing budgets.</summary>
    public byte[] NewCopyPayload(Recovered_KgBufferReference reference)
    {
        lock (gate) { KG_Buffer body = RequireLive(reference); return body.Bytes!.AsSpan(SourceHeadroomBytes, body.ReportedSize).ToArray(); }
    }
    /// <summary>NEW caller-owned copy of initialized headroom; no handshake is generated.</summary>
    public byte[] NewCopyHeadroom(Recovered_KgBufferReference reference)
    {
        lock (gate) return RequireLive(reference).Bytes!.AsSpan(0, SourceHeadroomBytes).ToArray();
    }
    /// <summary>
    /// Fixed mode0 subset of source0x4a78ca..0x4a78dc: write total length44
    /// in the last two existing headroom bytes. NEW valid-domain restriction:
    /// both independent size fields must be42. No allocation, size/reference
    /// mutation, payload write, socket operation or setup completion occurs.
    /// Repeating this same write is idempotent.
    /// </summary>
    public void Recovered_WriteMode0SetupHeader(Recovered_KgBufferReference reference)
    {
        lock (gate)
        {
            KG_Buffer body = RequireLive(reference);
            if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot rewrite a header while this allocator has a synchronous setup/data borrow.");
            if (body.RequestedSize != 42 || body.ReportedSize != 42)
                throw new InvalidOperationException("Mode0 setup header requires both KG_Buffer sizes to be42.");
            body.Bytes![SourceHeadroomBytes - 2] = 44;
            body.Bytes![SourceHeadroomBytes - 1] = 0;
        }
    }

    // NEW internal synchronous borrow. Only the source-mode0 producer can reach
    // it in production. No public span/pointer, new KG_Buffer reference or copy.
    internal NewMode0SetupBufferBorrow NewBorrowMode0SetupForSend(Recovered_KgBufferReference reference)
    {
        Monitor.Enter(gate);
        try
        {
            KG_Buffer body = RequireLive(reference);
            if (newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot start a mode0 borrow during an exclusive data borrow.");
            if (body.RequestedSize != 42 || body.ReportedSize != 42 || body.Bytes![6] != 44 || body.Bytes[7] != 0)
                throw new InvalidOperationException("Actual mode0 buffer and header are required for synchronous borrowing.");
            if (newActiveMode0Borrows >= Budget.Buffers) throw new InvalidOperationException("NEW synchronous borrow budget exhausted.");
            var result = new NewMode0SetupBufferBorrow(this, gate, body.Bytes);
            newActiveMode0Borrows++;
            return result;
        }
        catch { Monitor.Exit(gate); throw; }
    }

    // A sealed shared state makes aliases share disposal, unlike a copied bool
    // in a value-type token. Wrong-thread calls never change the owner's state.
    internal sealed class NewMode0SetupBufferBorrow : IDisposable
    {
        private readonly object gate;
        private readonly Recovered_KgBufferAllocator owner;
        private readonly int threadId = Environment.CurrentManagedThreadId;
        private byte[]? bytes;
        internal NewMode0SetupBufferBorrow(Recovered_KgBufferAllocator owner, object gate, byte[] bytes) { this.owner = owner; this.gate = gate; this.bytes = bytes; }
        private void RequireThread()
        {
            if (Environment.CurrentManagedThreadId != threadId) throw new InvalidOperationException("Synchronous buffer borrow belongs to its creating thread.");
        }
        internal ReadOnlySpan<byte> Bytes
        {
            get { RequireThread(); ObjectDisposedException.ThrowIf(bytes is null, this); return bytes.AsSpan(6, 44); }
        }
        public void Dispose()
        {
            RequireThread();
            if (bytes is null) return;
            bytes = null;
            owner.newActiveMode0Borrows--;
            Monitor.Exit(gate);
        }
    }

    // NEW managed identity corresponding to GetData's stored payload address.
    // Same actual KG_Buffer/backing; no copy or source AddRef. Future Async state
    // may retain this identity, never an array or a Span from an expired borrow.
    internal NewBufferDataIdentity NewGetDataIdentity(Recovered_KgBufferReference reference)
        => NewBufferDataIdentity.FromReference(this, reference, null);

    internal sealed class NewBufferDataIdentity
    {
        private readonly Recovered_KgBufferAllocator owner;
        private readonly KG_Buffer body;
        private NewBufferDataIdentity(Recovered_KgBufferAllocator owner, KG_Buffer body)
        { this.owner = owner; this.body = body; }

        // Even this friend-visible factory must prove a real live reference.
        internal static NewBufferDataIdentity FromReference(Recovered_KgBufferAllocator owner,
            Recovered_KgBufferReference reference, NewBufferDataProbe? probe)
        {
            ArgumentNullException.ThrowIfNull(owner);
            lock (owner.gate)
            {
                KG_Buffer body = owner.RequireLive(reference);
                if (body.DataIdentity is not null) return body.DataIdentity;
                FailData(probe, NewBufferDataFault.BeforeIdentityAllocation);
                var identity = new NewBufferDataIdentity(owner, body);
                probe?.IdentityAllocated(identity);
                FailData(probe, NewBufferDataFault.AfterIdentityAllocation);
                body.DataIdentity = identity;
                try
                {
                    FailData(probe, NewBufferDataFault.BeforeIdentityPublication);
                    return identity;
                }
                catch { body.DataIdentity = null; throw; }
            }
        }
        internal NewBufferDataBorrow NewBorrow() => NewBufferDataBorrow.Acquire(this, null);
        internal NewBufferDataBorrow NewBorrowForTest(NewBufferDataProbe probe) => NewBufferDataBorrow.Acquire(this, probe);

        // NEW thread-affine, synchronous, exclusive alias of the real payload.
        // Bytes is not a copy. Previously extracted Span values cannot be revoked
        // by CLR; trusted callers must use them only while this lease is live.
        internal sealed class NewBufferDataBorrow : IDisposable
        {
            private readonly Recovered_KgBufferAllocator owner;
            private readonly int threadId = Environment.CurrentManagedThreadId;
            private readonly int payloadSize;
            private readonly NewBufferDataProbe? probe;
            private byte[]? bytes;
            private bool registered;
            private NewBufferDataBorrow(Recovered_KgBufferAllocator owner, byte[] bytes, int size, NewBufferDataProbe? probe)
            { this.owner = owner; this.bytes = bytes; payloadSize = size; this.probe = probe; }

            internal static NewBufferDataBorrow Acquire(NewBufferDataIdentity identity, NewBufferDataProbe? probe)
            {
                ArgumentNullException.ThrowIfNull(identity);
                Recovered_KgBufferAllocator owner = identity.owner;
                Monitor.Enter(owner.gate);
                NewBufferDataBorrow? borrow = null;
                try
                {
                    ObjectDisposedException.ThrowIf(owner.disposed, owner);
                    if (identity.body.Bytes is null || !ReferenceEquals(identity.body.DataIdentity, identity))
                        throw new ObjectDisposedException(nameof(NewBufferDataIdentity));
                    if (owner.newActiveDataBorrows != 0 || owner.newActiveMode0Borrows != 0)
                        throw new InvalidOperationException("NEW data borrowing requires an exclusive synchronous allocator borrow.");
                    FailData(probe, NewBufferDataFault.BeforeBorrowAllocation);
                    borrow = new(owner, identity.body.Bytes, identity.body.ReportedSize, probe);
                    probe?.BorrowAllocated(borrow);
                    FailData(probe, NewBufferDataFault.AfterBorrowAllocation);
                    owner.newActiveDataBorrows++;
                    borrow.registered = true;
                    probe?.BorrowRegistered();
                    FailData(probe, NewBufferDataFault.BeforeBorrowPublication);
                    return borrow;
                }
                catch
                {
                    borrow?.RetireUnderGate();
                    Monitor.Exit(owner.gate);
                    throw;
                }
            }
            private void RequireThread()
            {
                if (Environment.CurrentManagedThreadId != threadId)
                    throw new InvalidOperationException("Data borrow belongs to its creating thread.");
            }
            internal Span<byte> Bytes
            {
                get
                {
                    RequireThread();
                    ObjectDisposedException.ThrowIf(bytes is null || !registered, this);
                    return bytes.AsSpan(SourceHeadroomBytes, payloadSize);
                }
            }
            private void RetireUnderGate()
            {
                if (bytes is null) return;
                bytes = null;
                if (registered)
                {
                    registered = false;
                    owner.newActiveDataBorrows--;
                    probe?.BorrowUnregistered();
                }
                probe?.BorrowRetired();
            }
            public void Dispose()
            {
                RequireThread();
                if (bytes is null) return;
                RetireUnderGate();
                Monitor.Exit(owner.gate);
            }
        }
    }
    private static void FailData(NewBufferDataProbe? probe, NewBufferDataFault point)
    {
        if (probe?.Fault == point) throw new NewBufferDataInjectedException(point);
    }
    internal NewBufferDataIdentity NewGetDataIdentityForTest(Recovered_KgBufferReference reference, NewBufferDataProbe probe)
        => NewBufferDataIdentity.FromReference(this, reference, probe);
    internal int NewActiveDataBorrowsForTest { get { lock (gate) return newActiveDataBorrows; } }

    private static void CheckRange(KG_Buffer body, int offset, int length)
    {
        if (offset < 0 || offset > body.ReportedSize || length > body.ReportedSize - offset)
            throw new ArgumentOutOfRangeException(nameof(offset));
    }
    private void RequireOwner(Recovered_KgBufferReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);
        if (!ReferenceEquals(reference.Owner, this)) throw new ArgumentException("Reference belongs to another allocator.", nameof(reference));
    }
    private KG_Buffer RequireLive(Recovered_KgBufferReference reference)
    {
        RequireOwner(reference);
        ObjectDisposedException.ThrowIf(disposed, this);
        if (!references.TryGetValue(reference, out KG_Buffer? body)) throw new ObjectDisposedException(nameof(Recovered_KgBufferReference));
        return body;
    }
    private void ClearStorage(KG_Buffer body)
    {
        byte[] bytes = body.Bytes!;
        Array.Clear(bytes); // NEW actual clearing, absent from the source destructor.
        ownedBytes -= bytes.Length;
        body.Bytes = null;
        body.References = 0;
    }
    /// <summary>NEW forced arena shutdown: clear all backing and invalidate all tokens.</summary>
    public void Dispose()
    {
        lock (gate)
        {
            if (disposed) return;
            if (newActiveMode0Borrows != 0 || newActiveDataBorrows != 0) throw new InvalidOperationException("Cannot dispose allocator during a synchronous setup/data borrow.");
            disposed = true;
            foreach (KG_Buffer body in bodies) ClearStorage(body);
            bodies.Clear();
            references.Clear();
        }
    }

    // NEW friend-only fault injection. It performs no native execution, replaces no
    // allocator with a success stub, and never labels an injected fault as real OOM.
    private static void Fail(NewBufferTestProbe? probe, NewBufferFault boundary)
    {
        if (probe?.Fault == boundary) throw new NewBufferInjectedException(boundary);
    }
    internal long NewStorageAllocationsForTest { get { lock (gate) return storageAllocations; } }
    internal byte[] NewBackingForTest(Recovered_KgBufferReference reference) { lock (gate) return RequireLive(reference).Bytes!; }
    internal Recovered_KgBufferReference NewAllocateForTest(int requestedSize, NewBufferTestProbe probe) => Allocate(requestedSize, probe);
    internal Recovered_KgBufferReference NewRetainForTest(Recovered_KgBufferReference reference, out int count, NewBufferTestProbe probe) => Retain(reference, out count, probe);
}

internal enum NewBufferFault { None, BeforeStorageAllocation, AfterStorageAllocation, AfterBodyConstruction, AfterBodyInsertion, BeforeAllocationPublication, BeforeRetainAllocation, BeforeRetainPublication }
internal sealed class NewBufferTestProbe { internal NewBufferFault Fault; internal bool FillForCleanupTest; internal byte[]? CapturedStorage; }
internal sealed class NewBufferInjectedException(NewBufferFault boundary) : Exception("NEW injected managed buffer fault: " + boundary);

internal enum NewBufferDataFault { None, BeforeIdentityAllocation, AfterIdentityAllocation, BeforeIdentityPublication, BeforeBorrowAllocation, AfterBorrowAllocation, BeforeBorrowPublication }
internal sealed class NewBufferDataProbe
{
    internal NewBufferDataFault Fault;
    internal Recovered_KgBufferAllocator.NewBufferDataIdentity? Identity;
    internal Recovered_KgBufferAllocator.NewBufferDataIdentity.NewBufferDataBorrow? Borrow;
    internal int IdentityAllocations, BorrowAllocations, BorrowRegistrations, BorrowUnregistrations, BorrowRetirements;
    internal void IdentityAllocated(Recovered_KgBufferAllocator.NewBufferDataIdentity value) { Identity = value; unchecked { IdentityAllocations++; } }
    internal void BorrowAllocated(Recovered_KgBufferAllocator.NewBufferDataIdentity.NewBufferDataBorrow value) { Borrow = value; unchecked { BorrowAllocations++; } }
    internal void BorrowRegistered() { unchecked { BorrowRegistrations++; } }
    internal void BorrowUnregistered() { unchecked { BorrowUnregistrations++; } }
    internal void BorrowRetired() { unchecked { BorrowRetirements++; } }
}
internal sealed class NewBufferDataInjectedException(NewBufferDataFault point) : Exception("NEW data identity/borrow fault: " + point);
