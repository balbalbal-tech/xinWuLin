using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Threading;
using Jianxia2.Server.GS.Files;

namespace Jianxia2.Server.GS.PackFileRelease;

/// <summary>Opaque words not guessed from mount indices or filenames. Null is unknown.</summary>
public readonly record struct Recovered_PackFileOpaqueObservations(ushort? WordAt0c, uint? DwordAt10, uint? DwordAt1c);
public readonly record struct Recovered_PackFileNumerics(uint DwordAt08, ushort? WordAt0c,
    ushort? WordAt0e, uint? DwordAt10, int DwordAt14, uint DwordAt18, uint? DwordAt1c);
public enum Recovered_ManagedPackLeaseState { Active, ReturnedToPool, RetiredAfterFullPool }
public readonly record struct Recovered_ManagedReleaseReceipt(Recovered_ManagedPackLeaseState State,
    int? RecycleSlot, Recovered_PackFileNumerics ClosedNumerics, int ClosePasses,
    bool ManagedBufferOwnershipEnded, bool NativeCodeExecuted, string FinalTypeObservation);

internal sealed class PackBody
{
    internal byte[]? Bytes;
    internal Recovered_PackFileNumerics Numerics;
    internal long Generation;
    internal bool Retired;
    internal string TypeObservation = "KPackFile";
    internal PackBody()
    {
        // Complete fresh f5964c normal constructor, represented by typed references and words.
        Numerics = new(0, 0, ushort.MaxValue, 0, 0, 0, null);
    }
}

/// <summary>NEW single-owner lease over actual privately copied bytes. It is not an original
/// live KPackFile pointer. A released lease never regains access if its body is recycled.</summary>
public sealed class Recovered_OwnedPackFileLease : IDisposable
{
    internal readonly Recovered_ExclusivePackFilePool Pool;
    internal readonly PackBody Body;
    internal readonly long Generation;
    internal Recovered_OwnedFileHolder? Holder;
    internal bool Released;
    internal Recovered_ManagedReleaseReceipt? Receipt;
    public object ManagedObjectIdentity => Body;
    public Recovered_PackFileNumerics AcquiredNumericalObservation { get; }
    public int? AcquiredFromRecycleSlot { get; }
    public Recovered_FileOrigin Origin { get; }
    public string OriginalOwnedContentSha256 { get; }
    public Recovered_ManagedPackLeaseState ManagedState => Pool.ReadState(this);
    public Recovered_ManagedReleaseReceipt? ReleaseReceipt => Pool.ReadReceipt(this);
    public Recovered_PackFileNumerics NumericalObservation => Pool.ReadNumerics(this);
    public int OwnedByteCount => Pool.ReadOwnedCount(this);
    internal Recovered_OwnedPackFileLease(Recovered_ExclusivePackFilePool pool, PackBody body,
        Recovered_FileOrigin origin, string hash, Recovered_PackFileNumerics acquired, int? acquiredSlot)
    { Pool = pool; Body = body; Generation = body.Generation; Origin = origin; OriginalOwnedContentSha256 = hash; AcquiredNumericalObservation = acquired; AcquiredFromRecycleSlot = acquiredSlot; }
    public byte[] NewCopyOwnedBytes() => Pool.CopyBytes(this);
    public byte[] NewReadOwnedRange(int offset, int count) => Pool.CopyBytes(this, offset, count);
    public void Dispose() => Pool.Release(this, null);
}

/// <summary>Instance-owned mode1 four-slot pool. All operations are serialized by NEW locking;
/// equivalence is the exclusive normal domain, not original interleaved lock-free races.</summary>
public sealed class Recovered_ExclusivePackFilePool
{
    public const int MaximumMemberBytes = 8 * 1024 * 1024;
    public const long MaximumTotalOwnedBytes = 64L * 1024 * 1024;
    public const int MaximumActiveLeases = 1024;
    private readonly object sync = new();
    private readonly PackBody?[] slots = new PackBody?[4];
    private int active;
    private long ownedBytes;
    public int ModeAt20 => 1;
    public int ActiveLeaseCount { get { lock(sync) return active; } }
    public long OwnedBufferBytes { get { lock(sync) return ownedBytes; } }
    private Recovered_ExclusivePackFilePool() { } //f59dc2: four null slots and mode1.
    public static Recovered_ExclusivePackFilePool Recovered_ConstructAtF59dc2() => new();
    public ReadOnlyCollection<object?> CopySlotIdentities()
    { lock(sync) return Array.AsReadOnly(slots.Select(value => (object?)value).ToArray()); }

    /// <summary>NEW owned-source adoption. It does not execute f59772/KPackList open or infer
    /// native C/10/1c fields. Explicit opaque observations may be supplied; otherwise unknown.</summary>
    public Recovered_OwnedPackFileLease NewOwnPackageBytes(Recovered_FileRead read,
        Recovered_PackFileOpaqueObservations opaque = default)
    {
        ArgumentNullException.ThrowIfNull(read); ArgumentNullException.ThrowIfNull(read.Origin);
        ArgumentNullException.ThrowIfNull(read.Bytes);
        if (read.Origin.Kind != Recovered_FileOriginKind.Package || read.Origin.PackageFileId is null)
            throw new ArgumentException("NEW adapter accepts an explicit package origin only.");
        if (string.IsNullOrWhiteSpace(read.Origin.SourceId) || read.Origin.SourceId.Length > 256)
            throw new ArgumentException("Bounded source label required.");
        if (read.Bytes.Length > MaximumMemberBytes) throw new ArgumentException("NEW owned member byte limit exceeded.");
        lock(sync)
        {
            if (active >= MaximumActiveLeases || read.Bytes.Length > MaximumTotalOwnedBytes - ownedBytes)
                throw new InvalidOperationException("NEW active lease/owned byte budget exceeded.");
            // Input copies and hashing precede pool mutation. Managed allocation failure is not
            // claimed as native allocation/constructor-unwind equivalence.
            byte[] copy = read.Bytes.ToArray();
            string hash = Convert.ToHexString(SHA256.HashData(copy)).ToLowerInvariant();
            PackBody? body = null; int? acquiredSlot = null;
            //f59edc examines slots0..3; bd393b atomically exchanges the selected slot with null.
            for (int i = 0; i < 4; i++)
            {
                if (slots[i] is null) continue;
                if (slots[i]!.Generation == long.MaxValue)
                    throw new InvalidOperationException("NEW generation budget exhausted before slot exchange.");
                if ((body = Interlocked.Exchange(ref slots[i], null)) is not null) { acquiredSlot = i; break; }
            }
            body ??= new PackBody(); //NEW managed allocation in place of _Znam/f5964c.
            var acquired = body.Numerics;
            body.Generation = checked(body.Generation + 1);
            body.Bytes = copy; body.Retired = false; body.TypeObservation = "KPackFile";
            // NEW managed-byte profile. This is not a claimed original engine open observation.
            body.Numerics = new(read.Origin.PackageFileId.Value, opaque.WordAt0c, null,
                opaque.DwordAt10, 0, (uint)copy.Length, opaque.DwordAt1c);
            var lease = new Recovered_OwnedPackFileLease(this, body, read.Origin, hash, acquired, acquiredSlot);
            active++; ownedBytes += copy.Length;
            return lease;
        }
    }

    internal Recovered_ManagedReleaseReceipt Release(Recovered_OwnedPackFileLease lease, Recovered_OwnedFileHolder? holder)
    {
        lock(sync)
        {
            ValidateActive(lease);
            if (!ReferenceEquals(lease.Holder, holder))
                throw new InvalidOperationException("NEW ownership: only the current holder may release this lease.");
            PackBody body = lease.Body;
            int oldBytes = body.Bytes!.Length;
            CloseAtF59b3e(body); //Always precedes recycle insertion.
            int? slot = null;
            PackBody? remaining = body;
            for (int i = 0; i < 4; i++)
            {
                if (slots[i] is not null) continue;
                //Source put uses XCHG(candidate), not compare-exchange. Under NEW serialization
                //the observed empty slot remains empty. Native concurrent displacement is excluded.
                remaining = Interlocked.Exchange(ref slots[i], remaining);
                if (remaining is null) { slot = i; break; }
            }
            int closes = 1;
            var resultState = Recovered_ManagedPackLeaseState.ReturnedToPool;
            if (remaining is not null)
            {
                //Known mode1, exact sealed KPackFile: +70=f5973c ->f596c4 closes again,
                //then basef59ce0 changes the type observation before the final native delete.
                remaining.TypeObservation = "KPackFile";
                CloseAtF59b3e(remaining); closes++;
                remaining.TypeObservation = "IFile";
                remaining.Retired = true; //NEW tombstone instead of freeing native object memory.
                resultState = Recovered_ManagedPackLeaseState.RetiredAfterFullPool;
            }
            var receipt = new Recovered_ManagedReleaseReceipt(resultState, slot, body.Numerics,
                closes, true, false, body.TypeObservation);
            lease.Receipt = receipt; lease.Released = true; lease.Holder = null;
            active--; ownedBytes -= oldBytes;
            return receipt;
        }
    }
    private static void CloseAtF59b3e(PackBody body)
    {
        if (body.Bytes is not null)
        {
            //NEW actual resource disposal drops this body's strong ownership. No native delete
            //is invoked, bytes are not zeroed, and upstream immutable sources/caller copies survive.
            body.Bytes = null;
        }
        var prior = body.Numerics;
        //Exact source store order: +08, WORD+0e, +14, +18. +0c/+10/+1c retained.
        body.Numerics = prior with { DwordAt08 = 0 };
        body.Numerics = body.Numerics with { WordAt0e = ushort.MaxValue };
        body.Numerics = body.Numerics with { DwordAt14 = 0 };
        body.Numerics = body.Numerics with { DwordAt18 = 0 };
    }

    internal void Assign(Recovered_OwnedFileHolder holder, Recovered_OwnedPackFileLease? next,
        Recovered_ExclusivePackFilePool explicitPool)
    {
        if (!ReferenceEquals(this, explicitPool)) throw new InvalidOperationException("NEW ownership: wrong explicit release pool.");
        lock(sync)
        {
            //NEW guards precede source old-release. Native alias/double-ownership behavior is not reproduced.
            if (next is not null)
            {
                ValidateActive(next);
                if (next.Holder is not null) throw new InvalidOperationException("NEW ownership: candidate already has a holder.");
            }
            ReleaseHolder(holder, explicitPool);
            holder.Current = next;
            if (next is not null) next.Holder = holder;
        }
    }
    internal void ReleaseHolder(Recovered_OwnedFileHolder holder, Recovered_ExclusivePackFilePool explicitPool)
    {
        if (!ReferenceEquals(this, explicitPool)) throw new InvalidOperationException("NEW ownership: wrong explicit release pool.");
        lock(sync)
        {
            if (holder.Current is not null)
            {
                Release(holder.Current, holder);
                holder.Current = null; //6d875b only after concrete managed release returned normally.
            }
        }
    }
    private void ValidateActive(Recovered_OwnedPackFileLease lease)
    {
        if (!ReferenceEquals(lease.Pool, this)) throw new InvalidOperationException("NEW ownership: foreign pool lease.");
        if (lease.Released || lease.Body.Retired || lease.Generation != lease.Body.Generation || lease.Body.Bytes is null)
            throw new ObjectDisposedException(nameof(Recovered_OwnedPackFileLease));
    }
    internal byte[] CopyBytes(Recovered_OwnedPackFileLease lease, int? offset = null, int? count = null)
    {
        lock(sync)
        {
            ValidateActive(lease);var bytes = lease.Body.Bytes!;
            int at = offset ?? 0, n = count ?? bytes.Length;
            if (at < 0 || n < 0 || at > bytes.Length || n > bytes.Length - at) throw new ArgumentOutOfRangeException(nameof(offset));
            return bytes.AsSpan(at,n).ToArray(); //NEW bounded read; no original cursor semantics claimed.
        }
    }
    internal Recovered_OwnedPackFileLease? ReadHeld(Recovered_OwnedFileHolder holder)
    { lock(sync) return holder.Current; }
    internal Recovered_ManagedPackLeaseState ReadState(Recovered_OwnedPackFileLease lease)
    { lock(sync) return lease.Receipt?.State ?? Recovered_ManagedPackLeaseState.Active; }
    internal Recovered_ManagedReleaseReceipt? ReadReceipt(Recovered_OwnedPackFileLease lease)
    { lock(sync) return lease.Receipt; }
    internal Recovered_PackFileNumerics ReadNumerics(Recovered_OwnedPackFileLease lease)
    { lock(sync) return lease.Receipt?.ClosedNumerics ?? lease.Body.Numerics; }
    internal int ReadOwnedCount(Recovered_OwnedPackFileLease lease)
    { lock(sync) return lease.Released ? 0 : lease.Body.Bytes!.Length; }
}

/// <summary>Real nullable owned lease holder. NEW explicit pool replaces native globals.
/// No arbitrary close delegate is accepted, and a failed release leaves Current intact.</summary>
public sealed class Recovered_OwnedFileHolder
{
    private readonly Recovered_ExclusivePackFilePool pool;
    internal Recovered_OwnedPackFileLease? Current;
    public Recovered_OwnedPackFileLease? HeldLease => pool.ReadHeld(this);
    private Recovered_OwnedFileHolder(Recovered_ExclusivePackFilePool explicitPool) { pool = explicitPool; }
    public static Recovered_OwnedFileHolder Recovered_ConstructAt6d869e(Recovered_ExclusivePackFilePool explicitPool)
    { ArgumentNullException.ThrowIfNull(explicitPool);return new(explicitPool); }
    public Recovered_OwnedPackFileLease? Recovered_AssignAt6d86ce(Recovered_OwnedPackFileLease? next,
        Recovered_ExclusivePackFilePool explicitPool)
    { pool.Assign(this,next,explicitPool);return Current; }
    public void Recovered_ReleaseAt6d8722(Recovered_ExclusivePackFilePool explicitPool)
        => pool.ReleaseHolder(this,explicitPool);
    public void Recovered_DestroyAt6d86b4(Recovered_ExclusivePackFilePool explicitPool)
        => Recovered_ReleaseAt6d8722(explicitPool);
}
