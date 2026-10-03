namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW budgets on logical native-request sizes, NOT CLR heap overhead.
/// Zero permits no storage. Failure ordinal 0 disables deterministic rejection.</summary>
public sealed record Recovered_Ef8ManagedLimits(
    int MaxAllocationRequests = 8,
    int MaxCumulativeLogicalBytes = 2264,
    int MaxLiveLogicalBytes = 1696,
    int FailBeforeAllocationRequest = 0)
{
    internal void Validate()
    {
        if (MaxAllocationRequests is < 0 or > 8 || MaxCumulativeLogicalBytes is < 0 or > 2264 ||
            MaxLiveLogicalBytes is < 0 or > 1696 || FailBeforeAllocationRequest is < 0 or > 8)
            throw new ArgumentOutOfRangeException(nameof(Recovered_Ef8ManagedLimits), "NEW bounds exceed this finite empty constructor's maximum requests.");
    }
}

public enum Recovered_Ef8AllocationRole { Temporary12, Held12, Temporary20, Held20 }
public enum Recovered_Ef8LifetimeAction { Allocate, NormalTemporaryRelease, RootScalarZero, NewRejectedRequest, NewFailureCleanup, NewOwnerDisposal }
public enum Recovered_Ef8Failure { None, NewInjectedFailure, NewRequestBudget, NewCumulativeBudget, NewLiveBudget, NewManagedAllocationUnavailable }
public readonly record struct Recovered_Ef8Counters(int AttemptedRequests, int SuccessfulAllocations,
    int CumulativeLogicalBytes, int PeakLiveLogicalBytes, int LiveLogicalBytes, int ReleasedRegions);

/// <summary>Opaque NEW identity for owned storage. No native pointer integer or pool identity.</summary>
public abstract class Recovered_Ef8Region
{
    private protected Recovered_Ef8Region(object owner, int requestOrdinal, int byteCount, Recovered_Ef8AllocationRole role)
    { Owner = owner; RequestOrdinal = requestOrdinal; LogicalByteCount = byteCount; Role = role; Storage = new byte[byteCount]; }
    internal object Owner { get; }
    internal byte[]? Storage { get; private set; }
    public int RequestOrdinal { get; }
    public int LogicalByteCount { get; }
    public Recovered_Ef8AllocationRole Role { get; }
    internal bool IsLive => Storage is not null;
    internal virtual void ReleaseStorage() => Storage = null;
}

public sealed class Recovered_Ef8MapRegion : Recovered_Ef8Region
{
    internal Recovered_Ef8MapRegion(object owner, int ordinal, Recovered_Ef8AllocationRole role) : base(owner, ordinal, 64, role) { }
    // The backing byte array is real storage but never serialized as native pointers.
    // Only these typed observations determine source-knownness, not CLR zero-fill.
    internal Recovered_Ef8NodeRegion? KnownSlot3 { get; set; }
    internal override void ReleaseStorage() { KnownSlot3 = null; base.ReleaseStorage(); }
}
public sealed class Recovered_Ef8NodeRegion : Recovered_Ef8Region
{
    internal Recovered_Ef8NodeRegion(object owner, int ordinal, int bytes, Recovered_Ef8AllocationRole role) : base(owner, ordinal, bytes, role) { }
}
public readonly record struct Recovered_Ef8MapSlotObservation(bool IsKnown, Recovered_Ef8NodeRegion? Node);

/// <summary>Typed node position; Offset may be one-past-end for the source last field.</summary>
public sealed record Recovered_Ef8NodePosition
{
    internal Recovered_Ef8NodePosition(Recovered_Ef8NodeRegion region, int offset) { Region = region; Offset = offset; }
    public Recovered_Ef8NodeRegion Region { get; }
    public int Offset { get; }
}
/// <summary>A map-slot address, deliberately a different type from a node address.</summary>
public sealed record Recovered_Ef8MapPosition
{
    internal Recovered_Ef8MapPosition(Recovered_Ef8MapRegion region, int slot) { Region = region; SlotIndex = slot; }
    public Recovered_Ef8MapRegion Region { get; }
    public int SlotIndex { get; }
    public int ByteOffset => SlotIndex * 8;
}
public sealed class Recovered_Ef8Iterator
{
    internal Recovered_Ef8Iterator(Recovered_Ef8MapRegion map, Recovered_Ef8NodeRegion node)
    {
        CurrentAt00 = new(node, 0); FirstAt08 = new(node, 0); LastAt10 = new(node, node.LogicalByteCount);
        MapPositionAt18 = new(map, 3);
    }
    public Recovered_Ef8NodePosition CurrentAt00 { get; }
    public Recovered_Ef8NodePosition FirstAt08 { get; }
    public Recovered_Ef8NodePosition LastAt10 { get; }
    public Recovered_Ef8MapPosition MapPositionAt18 { get; }
}

/// <summary>Immutable constructor observation. Retaining it does not extend storage lifetime;
/// all live storage access must use the owning state's checked methods.</summary>
public sealed class Recovered_Ef8EmptyHeader
{
    internal Recovered_Ef8EmptyHeader(int width, bool copied, Recovered_Ef8MapRegion map, Recovered_Ef8NodeRegion node)
    {
        ElementWidth = width; SourceHeaderEntry = width == 12 ? (copied ? 0x593632 : 0x59280a) : (copied ? 0x5939d6 : 0x592c7c);
        MapAt00 = map; StartAt10 = new(map, node); FinishAt30 = new(map, node);
    }
    public int ElementWidth { get; }
    public int SourceHeaderEntry { get; }
    public Recovered_Ef8MapRegion MapAt00 { get; }
    public ulong MapEntriesAt08 => 8;
    public Recovered_Ef8Iterator StartAt10 { get; }
    public Recovered_Ef8Iterator FinishAt30 { get; }
}

public readonly record struct Recovered_Ef8LifetimeEvent(Recovered_Ef8LifetimeAction Action,
    Recovered_Ef8AllocationRole? Role, Recovered_Ef8Region? Region, int LogicalBytes,
    int? SourceSite, int? ScalarOffset);

/// <summary>Owned immutable audit; CopyEvents returns a fresh array. No live-resource grant.</summary>
public sealed class Recovered_Ef8Audit
{
    private readonly Recovered_Ef8LifetimeEvent[] events;
    internal Recovered_Ef8Audit(Recovered_Ef8Counters counters, Recovered_Ef8LifetimeEvent[] events)
    { Counters = counters; this.events = (Recovered_Ef8LifetimeEvent[])events.Clone(); }
    public Recovered_Ef8Counters Counters { get; }
    public Recovered_Ef8LifetimeEvent[] CopyEvents() => (Recovered_Ef8LifetimeEvent[])events.Clone();
    /// <summary>The source-mapped allocation/release subsequence only: 12 events on normal
    /// construction, a prefix on failure. Excludes scalar stores and every NEW cleanup event.</summary>
    public Recovered_Ef8LifetimeEvent[] CopySourceMappedStorageEvents() => events.Where(e =>
        e.Action is Recovered_Ef8LifetimeAction.Allocate or Recovered_Ef8LifetimeAction.NormalTemporaryRelease).ToArray();
}

public sealed class Recovered_Ef8ConstructionResult
{
    internal Recovered_Ef8ConstructionResult(Recovered_Ef8ManagedStorage? state, Recovered_Ef8Failure failure, Recovered_Ef8Audit audit)
    { State = state; Failure = failure; ConstructionAudit = audit; }
    public Recovered_Ef8ManagedStorage? State { get; }
    public Recovered_Ef8Failure Failure { get; }
    public bool HasHeldState => State is not null;
    public Recovered_Ef8Audit ConstructionAudit { get; }
}
