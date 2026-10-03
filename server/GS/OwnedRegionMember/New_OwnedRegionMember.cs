using Jianxia2.GS;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.PackFileRelease;
using Jianxia2.Server.GS.PathContext;
using Jianxia2.Server.GS.RegionConstruction;
using Jianxia2.Server.GS.RegionMemberLoading;

namespace Jianxia2.Server.GS.OwnedRegionMember;

public enum New_OwnedRegionMemberState
{
    RunningSourcePrefix, PendingNpcRecord, PendingObjectRecord, PendingManagedRelease,
    UnsupportedSourceInput, SuppliedSourceUnobserved, SourceReturnedAfterObservedOpenFailure,
    ManagedAdaptedCompletion, Cancelled
}

/// <summary>Source result and NEW lifetime result are independent. OriginalOuterReturn remains
/// null after positive managed completion. Byte counts mean current ownership, not GC residency.</summary>
public sealed record New_OwnedRegionMemberSnapshot(
    New_OwnedRegionMemberState State, Recovered_RegionMemberPhase SourcePhase,
    int WorldField08Operand, int RegionXOperand, int RegionYOperand, string RequestedPathHex,
    Recovered_FileOrigin? Origin, string? ContentSha256,
    int? OriginalBarrierLoaderReturn, int? OriginalTrapLoaderReturn,
    int? OriginalNpcLoaderReturn, int? OriginalObjectLoaderReturn, int? OriginalOuterReturn,
    int? LastCompletedSourceCheckpoint, int? UnsupportedSourceBoundary, string? NewUnsupportedReason,
    int? PendingNpcCount, uint? PendingObjectCount,
    int LeaseOwnedBytes, int ObservationOwnedBytes, bool RetainsLoader,
    Recovered_ManagedReleaseReceipt? ManagedReleaseReceipt);

/// <summary>NEW accountable limits. Steady bytes count both private input copies; admission peak
/// includes one temporary snapshot copy. Region storage, caller inputs and CLR overhead excluded.</summary>
public sealed record New_OwnedRegionMemberLimits(int MaximumMemberBytes = 8 * 1024 * 1024,
    long MaximumSteadyInputBytes = 64L * 1024 * 1024,
    long MaximumAdmissionInputBytes = 72L * 1024 * 1024, int MaximumSessions = 256);

/// <summary>NEW instance ownership and serialized admission. Holds no filesystem authority.
/// Callers must serialize external mutations of the supplied region and path context.</summary>
public sealed class New_OwnedRegionMemberOwner
{
    internal readonly object Sync = new();
    internal readonly Recovered_ExclusivePackFilePool Pool;
    private readonly New_OwnedRegionMemberLimits limits;
    private readonly HashSet<Recovered_RegionConstructionState> regions = new(ReferenceEqualityComparer.Instance);
    private long steadyBytes;
    public long SteadyOwnedInputBytes { get { lock(Sync) return steadyBytes; } }
    public int ActiveSessions { get { lock(Sync) return regions.Count; } }

    public New_OwnedRegionMemberOwner(Recovered_ExclusivePackFilePool explicitPool,
        New_OwnedRegionMemberLimits? explicitLimits = null)
    {
        ArgumentNullException.ThrowIfNull(explicitPool); Pool = explicitPool;
        limits = explicitLimits ?? new();
        if (limits.MaximumMemberBytes is < 0 or > Recovered_RegionOpenObservation.MaximumBytes ||
            limits.MaximumSteadyInputBytes is < 0 or > 128L * 1024 * 1024 ||
            limits.MaximumAdmissionInputBytes is < 0 or > 136L * 1024 * 1024 ||
            limits.MaximumSessions is < 1 or > 1024)
            throw new ArgumentOutOfRangeException(nameof(explicitLimits), "NEW bounded ownership limits required.");
    }

    public New_OwnedRegionMemberSession NewBeginPackage(Recovered_RegionConstructionState region,
        Recovered_PathContext context, int worldField08Operand, int regionX, int regionY,
        Recovered_FileRead explicitPackageRead, Recovered_PackFileOpaqueObservations opaque = default)
    {
        ArgumentNullException.ThrowIfNull(explicitPackageRead);
        ArgumentNullException.ThrowIfNull(explicitPackageRead.Bytes);
        ArgumentNullException.ThrowIfNull(explicitPackageRead.Origin);
        var origin = explicitPackageRead.Origin;
        // All predictable provenance/path/budget rejections precede lease acquisition or region writes.
        byte[] path = ValidateContext(region, context, regionX, regionY);
        if (origin.Kind != Recovered_FileOriginKind.Package || origin.PackageFileId is null ||
            origin.PackageFileId != Recovered_KapkArchive.FilenameHash(path))
            throw new ArgumentException("NEW admission requires explicit Package origin and matching original filename hash.");
        if (string.IsNullOrWhiteSpace(origin.SourceId) || origin.SourceId.Length > 256 ||
            !string.Equals(origin.RequestedPathHex, Convert.ToHexString(path), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("NEW admission requires bounded provenance and this exact raw request.");
        int size = explicitPackageRead.Bytes.Length;
        lock(Sync)
        {
            Admit(region, size);
            // First snapshot owns caller bytes. The pool copies a temporary copy of this same
            // snapshot, so both long-lived layers match even if caller bytes subsequently change.
            var observation = Recovered_RegionOpenObservation.OpenedBytes(explicitPackageRead);
            var loader = new Recovered_RegionMemberLoading(region, context, worldField08Operand,
                regionX, regionY, observation);
            var holder = Recovered_OwnedFileHolder.Recovered_ConstructAt6d869e(Pool);
            Recovered_OwnedPackFileLease? lease = null;
            try
            {
                lease = Pool.NewOwnPackageBytes(new(observation.CopyBytes(), origin), opaque);
                holder.Recovered_AssignAt6d86ce(lease, Pool);
                var session = new New_OwnedRegionMemberSession(this, region, loader, holder, lease, size);
                regions.Add(region); steadyBytes += checked(2L * size);
                return session;
            }
            catch
            {
                // NEW managed construction cleanup, not native exception unwinding. Never
                // pretend a cleanup succeeded: a concrete release failure propagates.
                if (holder.HeldLease is not null) holder.Recovered_ReleaseAt6d8722(Pool);
                else if (lease is not null && lease.ManagedState == Recovered_ManagedPackLeaseState.Active) lease.Dispose();
                throw;
            }
        }
    }

    public New_OwnedRegionMemberSession NewBeginUnobserved(Recovered_RegionConstructionState region,
        Recovered_PathContext context, int worldField08Operand, int regionX, int regionY, string profileId)
        => BeginWithoutBytes(region, context, worldField08Operand, regionX, regionY,
            Recovered_RegionOpenObservation.Unobserved(profileId));

    public New_OwnedRegionMemberSession NewBeginObservedWholeOpenFailure(Recovered_RegionConstructionState region,
        Recovered_PathContext context, int worldField08Operand, int regionX, int regionY, string observationId)
        => BeginWithoutBytes(region, context, worldField08Operand, regionX, regionY,
            Recovered_RegionOpenObservation.WholeOpenFailed(observationId));

    private New_OwnedRegionMemberSession BeginWithoutBytes(Recovered_RegionConstructionState region,
        Recovered_PathContext context, int rawWorld08, int x, int y, Recovered_RegionOpenObservation observation)
    {
        ValidateContext(region, context, x, y);
        lock(Sync)
        {
            Admit(region, 0);
            var loader = new Recovered_RegionMemberLoading(region, context, rawWorld08, x, y, observation);
            var session = new New_OwnedRegionMemberSession(this, region, loader, null, null, 0);
            regions.Add(region); return session;
        }
    }
    private static byte[] ValidateContext(Recovered_RegionConstructionState region, Recovered_PathContext context, int x, int y)
    {
        ArgumentNullException.ThrowIfNull(region); ArgumentNullException.ThrowIfNull(context);
        return Recovered_RegionMemberLoading.Recovered_FormatFilenameAt6cdf81(context, x, y);
    }
    private void Admit(Recovered_RegionConstructionState region, int size)
    {
        if (regions.Contains(region)) throw new InvalidOperationException("NEW ownership: region already has an active session in this owner.");
        if (size > limits.MaximumMemberBytes || regions.Count >= limits.MaximumSessions ||
            2L * size > limits.MaximumSteadyInputBytes - steadyBytes ||
            3L * size > limits.MaximumAdmissionInputBytes - steadyBytes)
            throw new InvalidOperationException("NEW dual-copy/admission/session budget exceeded.");
    }
    internal void End(New_OwnedRegionMemberSession session, Recovered_RegionConstructionState region, int size)
    {
        // Called only after actual release and private reference dropping while owner lock held.
        if (!ReferenceEquals(session.Owner, this) || !regions.Remove(region))
            throw new InvalidOperationException("NEW ownership bookkeeping mismatch.");
        steadyBytes -= checked(2L * size);
    }
}

/// <summary>Concrete NEW lifetime composition. No raw loader, observation or lease escapes.
/// Nonempty callbacks and unsupported reads retain resources until explicit cancellation.</summary>
public sealed class New_OwnedRegionMemberSession : IDisposable
{
    internal readonly New_OwnedRegionMemberOwner Owner;
    private Recovered_RegionConstructionState? region;
    private Recovered_RegionMemberLoading? loader;
    private Recovered_OwnedFileHolder? holder;
    private Recovered_OwnedPackFileLease? lease;
    private readonly int memberBytes;
    private New_OwnedRegionMemberSnapshot snapshot;
    public New_OwnedRegionMemberSnapshot Snapshot { get { lock(Owner.Sync) return snapshot; } }
    internal New_OwnedRegionMemberSession(New_OwnedRegionMemberOwner owner,
        Recovered_RegionConstructionState heldRegion, Recovered_RegionMemberLoading load,
        Recovered_OwnedFileHolder? heldFile, Recovered_OwnedPackFileLease? file, int size)
    {
        Owner = owner; region = heldRegion; loader = load; holder = heldFile; lease = file; memberBytes = size;
        snapshot = Capture(New_OwnedRegionMemberState.RunningSourcePrefix);
    }
    public New_OwnedRegionMemberSnapshot NewAdvanceSourcePrefix(New_OwnedRegionMemberOwner explicitOwner)
    {
        lock(Owner.Sync)
        {
            CheckOwnerAndLive(explicitOwner);
            if (loader!.IsTerminal) throw new InvalidOperationException("Source prefix already stopped; use explicit release/cancel.");
            loader.Recovered_AdvanceObservedPrefix();
            var state = loader.Phase switch
            {
                Recovered_RegionMemberPhase.PendingNpcRecordAt6ce51e => New_OwnedRegionMemberState.PendingNpcRecord,
                Recovered_RegionMemberPhase.PendingObjectRecordAt7b2fe4 => New_OwnedRegionMemberState.PendingObjectRecord,
                Recovered_RegionMemberPhase.PendingFileReleaseAt6ce270 => New_OwnedRegionMemberState.PendingManagedRelease,
                Recovered_RegionMemberPhase.NewUnsupportedInput => New_OwnedRegionMemberState.UnsupportedSourceInput,
                Recovered_RegionMemberPhase.SuppliedSourceUnobserved => New_OwnedRegionMemberState.SuppliedSourceUnobserved,
                Recovered_RegionMemberPhase.SourceReturned1AfterWholeOpenFailure => New_OwnedRegionMemberState.SourceReturnedAfterObservedOpenFailure,
                _ => New_OwnedRegionMemberState.RunningSourcePrefix
            };
            snapshot = Capture(state);
            if (state is New_OwnedRegionMemberState.SuppliedSourceUnobserved or New_OwnedRegionMemberState.SourceReturnedAfterObservedOpenFailure)
                EndPrivateOwnership(state, null);
            return snapshot;
        }
    }
    public New_OwnedRegionMemberSnapshot NewRunToSourceBoundary(New_OwnedRegionMemberOwner explicitOwner)
    {
        lock(Owner.Sync)
        {
            CheckOwnerAndLive(explicitOwner);
            if (snapshot.State != New_OwnedRegionMemberState.RunningSourcePrefix)
                throw new InvalidOperationException("Source prefix already stopped.");
            while (snapshot.State == New_OwnedRegionMemberState.RunningSourcePrefix) NewAdvanceSourcePrefix(explicitOwner);
            return snapshot;
        }
    }
    public New_OwnedRegionMemberSnapshot NewCompleteManagedRelease(New_OwnedRegionMemberOwner explicitOwner,
        Recovered_ExclusivePackFilePool explicitReleasePool)
    {
        lock(Owner.Sync)
        {
            CheckOwnerAndLive(explicitOwner);
            if (snapshot.State != New_OwnedRegionMemberState.PendingManagedRelease)
                throw new InvalidOperationException("Adapted completion requires the exact pending file-release boundary.");
            var receipt = ReleaseConcreteResource(explicitReleasePool);
            EndPrivateOwnership(New_OwnedRegionMemberState.ManagedAdaptedCompletion, receipt);
            return snapshot;
        }
    }
    public New_OwnedRegionMemberSnapshot NewCancel(New_OwnedRegionMemberOwner explicitOwner,
        Recovered_ExclusivePackFilePool explicitReleasePool)
    {
        lock(Owner.Sync)
        {
            CheckOwnerAndLive(explicitOwner);
            if (!ReferenceEquals(explicitReleasePool, Owner.Pool)) throw new InvalidOperationException("NEW ownership: foreign cancellation pool.");
            Recovered_ManagedReleaseReceipt? receipt = lease is null ? null : ReleaseConcreteResource(explicitReleasePool);
            EndPrivateOwnership(New_OwnedRegionMemberState.Cancelled, receipt);
            return snapshot;
        }
    }
    public void Dispose() => NewCancel(Owner, Owner.Pool); //Explicit NEW cancellation, strict repeated/stale rejection.
    private Recovered_ManagedReleaseReceipt ReleaseConcreteResource(Recovered_ExclusivePackFilePool explicitPool)
    {
        if (holder is null || lease is null) throw new InvalidOperationException("No concrete positive resource is held.");
        holder.Recovered_ReleaseAt6d8722(explicitPool); //Failure retains holder, loader, accounting and snapshot.
        return lease.ReleaseReceipt ?? throw new InvalidOperationException("Concrete release returned without its receipt.");
    }
    private void EndPrivateOwnership(New_OwnedRegionMemberState state, Recovered_ManagedReleaseReceipt? receipt)
    {
        var oldRegion = region!;
        snapshot = snapshot with { State = state, LeaseOwnedBytes = 0, ObservationOwnedBytes = 0,
            RetainsLoader = false, ManagedReleaseReceipt = receipt };
        // Drop both ownership layers and held-region reference; actual region writes survive in caller object.
        loader = null; holder = null; lease = null; region = null;
        Owner.End(this, oldRegion, memberBytes);
    }
    private void CheckOwnerAndLive(New_OwnedRegionMemberOwner explicitOwner)
    {
        if (!ReferenceEquals(explicitOwner, Owner)) throw new InvalidOperationException("NEW ownership: foreign session owner.");
        if (loader is null) throw new ObjectDisposedException(nameof(New_OwnedRegionMemberSession));
    }
    private New_OwnedRegionMemberSnapshot Capture(New_OwnedRegionMemberState state)
    {
        var l = loader!;
        return new(state, l.Phase, l.WorldField08Operand, l.RegionXOperand, l.RegionYOperand,
            Convert.ToHexString(l.CopyRequestedPathBytes()), l.SuppliedOrigin, l.SuppliedContentSha256,
            l.OriginalBarrierLoaderReturn, l.OriginalTrapLoaderReturn, l.OriginalNpcLoaderReturn,
            l.OriginalObjectLoaderReturn, l.OriginalOuterReturn, l.LastCompletedSourceCheckpoint,
            l.UnsupportedSourceBoundary, l.NewUnsupportedReason, l.PendingNpcCount, l.PendingObjectCount,
            lease?.OwnedByteCount ?? 0, memberBytes, true, null);
    }
}
