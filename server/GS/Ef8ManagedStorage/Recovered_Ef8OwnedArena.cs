using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.Ef8ManagedStorage.Tests")]
namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW finite managed backend. No native allocator/hook callback or fake hook result.</summary>
internal sealed class Recovered_Ef8OwnedArena
{
    private readonly Recovered_Ef8ManagedLimits limits;
    private readonly Recovered_Ef8Region?[] allocated = new Recovered_Ef8Region?[8];
    private readonly Recovered_Ef8LifetimeEvent[] events = new Recovered_Ef8LifetimeEvent[24];
    private int eventCount, requests, allocations, cumulative, peak, live, releases;
    internal object Sync { get; } = new();
    internal Recovered_Ef8OwnedArena(Recovered_Ef8ManagedLimits limits) { limits.Validate(); this.limits = limits; }
    internal Recovered_Ef8Counters Counters => new(requests, allocations, cumulative, peak, live, releases);
    internal Recovered_Ef8Audit Audit() => new(Counters, events.AsSpan(0, eventCount).ToArray());
    internal void Log(Recovered_Ef8LifetimeEvent value) => events[eventCount++] = value;

    internal Recovered_Ef8Region Allocate(bool map, int width, Recovered_Ef8AllocationRole role)
    {
        if (width is not (12 or 20)) throw new ArgumentOutOfRangeException(nameof(width));
        if (requests >= 8) throw new InvalidOperationException("NEW finite constructor request limit.");
        int bytes = map ? 64 : checked((int)Recovered_BufferElementCount.Recovered_ComputeAt591bf9((ulong)width) * width);
        int site = width == 12 ? (map ? 0x593c7e : 0x593c29) : (map ? 0x593dae : 0x594126);
        requests++;
        Recovered_Ef8Failure failure = requests == limits.FailBeforeAllocationRequest ? Recovered_Ef8Failure.NewInjectedFailure :
            requests > limits.MaxAllocationRequests ? Recovered_Ef8Failure.NewRequestBudget :
            cumulative + bytes > limits.MaxCumulativeLogicalBytes ? Recovered_Ef8Failure.NewCumulativeBudget :
            live + bytes > limits.MaxLiveLogicalBytes ? Recovered_Ef8Failure.NewLiveBudget : Recovered_Ef8Failure.None;
        if (failure != Recovered_Ef8Failure.None) Stop(failure, bytes, role, site);
        Recovered_Ef8Region region;
        try { region = map ? new Recovered_Ef8MapRegion(this, requests, role) : new Recovered_Ef8NodeRegion(this, requests, bytes, role); }
        catch (OutOfMemoryException) { Stop(Recovered_Ef8Failure.NewManagedAllocationUnavailable, bytes, role, site); throw; }
        allocated[allocations++] = region;
        cumulative += bytes; live += bytes; peak = Math.Max(peak, live);
        Log(new(Recovered_Ef8LifetimeAction.Allocate, role, region, bytes, site, null));
        return region;
    }
    private void Stop(Recovered_Ef8Failure failure, int bytes, Recovered_Ef8AllocationRole role, int site)
    {
        Log(new(Recovered_Ef8LifetimeAction.NewRejectedRequest, role, null, bytes, site, null));
        throw new Recovered_Ef8AllocationStopped(failure);
    }
    internal void RequireLive(Recovered_Ef8Region region)
    {
        ArgumentNullException.ThrowIfNull(region);
        if (!ReferenceEquals(region.Owner, this)) throw new ArgumentException("NEW wrong-owner storage guard.", nameof(region));
        if (!region.IsLive) throw new ObjectDisposedException(nameof(region), "NEW released-region guard.");
    }
    internal void Release(Recovered_Ef8Region region, Recovered_Ef8LifetimeAction action, int? site = null)
    {
        RequireLive(region); // Same check rejects double release; never mutates another owner.
        region.ReleaseStorage(); live -= region.LogicalByteCount; releases++;
        Log(new(action, region.Role, region, region.LogicalByteCount, site, null));
    }
    internal void CleanupFailure()
    {
        // NEW reverse-acquisition rollback, not a claim about the C++ unwind ABI.
        for (int i = allocations - 1; i >= 0; --i)
            if (allocated[i]!.IsLive) Release(allocated[i]!, Recovered_Ef8LifetimeAction.NewFailureCleanup);
    }
    internal Recovered_Ef8LifetimeEvent[] CopyEventsFrom(int skip) => events.AsSpan(skip, eventCount - skip).ToArray();
}
internal sealed class Recovered_Ef8AllocationStopped(Recovered_Ef8Failure failure) : Exception
{
    internal Recovered_Ef8Failure Failure { get; } = failure;
}
