using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.MovementProbe;
using Jianxia2.Server.GS.MovementOccupancy;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>NEW immutable same-region observation. Nullable cells are unknown, never zero.
/// Version and provenance are host attestations, not recovered GS fields. All arrays copy in.
/// Static/trigger cells are X-major; byte overlays are Y-major. No live adapter exists here.</summary>
public sealed class WalkWorldSnapshot
{
    private readonly uint?[] staticCells;
    private readonly int?[] triggerCells;
    private readonly byte?[] overlay1170, overlay1370, overlay1570;
    public int Map { get; }
    public int Region { get; }
    public int RegionCount { get; }
    public int OriginX { get; }
    public int OriginY { get; }
    public long Revision { get; }
    public string Identity { get; }
    public string Provenance { get; }
    public WalkWorldSnapshot(string identity, long revision, int map, int region, int regionCount,
        int originX, int originY, ReadOnlySpan<uint?> staticCells, ReadOnlySpan<int?> triggerCells,
        ReadOnlySpan<byte?> overlay1170, ReadOnlySpan<byte?> overlay1370,
        ReadOnlySpan<byte?> overlay1570, string provenance)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identity); ArgumentException.ThrowIfNullOrWhiteSpace(provenance);
        if (staticCells.Length != 512 || triggerCells.Length != 512 || overlay1170.Length != 512 ||
            overlay1370.Length != 512 || overlay1570.Length != 512)
            throw new ArgumentException("Five explicitly observed 512-cell planes are required.");
        Identity=identity; Revision=revision; Map=map; Region=region; RegionCount=regionCount;
        OriginX=originX; OriginY=originY; Provenance=provenance;
        this.staticCells=staticCells.ToArray(); this.triggerCells=triggerCells.ToArray();
        this.overlay1170=overlay1170.ToArray(); this.overlay1370=overlay1370.ToArray(); this.overlay1570=overlay1570.ToArray();
    }
    internal uint? Static(int x, int y) => staticCells[x*32+y];
    internal int? Trigger(int x, int y) => triggerCells[x*32+y];
    internal New_OwnedOccupancyState CreateShadow() => new(overlay1170,overlay1370,overlay1570,Provenance);
    public uint?[] CopyStaticCells() => (uint?[])staticCells.Clone();
    public int?[] CopyTriggerCells() => (int?[])triggerCells.Clone();
    internal WalkWorldSnapshot WithOccupancy(ReadOnlySpan<byte?> p1170,ReadOnlySpan<byte?> p1370,ReadOnlySpan<byte?> p1570)
        =>new(Identity,Revision,Map,Region,RegionCount,OriginX,OriginY,staticCells,triggerCells,p1170,p1370,p1570,Provenance);
    internal bool EqualAll(WalkWorldSnapshot other) =>
        Identity==other.Identity && Revision==other.Revision && Map==other.Map && Region==other.Region &&
        RegionCount==other.RegionCount && OriginX==other.OriginX && OriginY==other.OriginY && Provenance==other.Provenance &&
        staticCells.SequenceEqual(other.staticCells) && triggerCells.SequenceEqual(other.triggerCells) &&
        overlay1170.SequenceEqual(other.overlay1170) && overlay1370.SequenceEqual(other.overlay1370) && overlay1570.SequenceEqual(other.overlay1570);
    public byte?[] CopyOverlay(int plane) => (byte?[])(plane switch {
        0x1170=>overlay1170, 0x1370=>overlay1370, 0x1570=>overlay1570,
        _=>throw new ArgumentOutOfRangeException(nameof(plane)) }).Clone();
}

/// <summary>Explicit supplemental observations absent from the frozen dispatcher checkpoint.
/// RootIdentity/Revision and WorldIdentity/Revision are NEW preconditions for a FUTURE apply adapter.
/// Context owner and pool slot identities must identify this same root. DispatchVisit must be the
/// matching immutable dispatcher ActionStep boundary. This is a host attestation, not admission.</summary>
public sealed record WalkStepEvidence
{
    public required WalkVisitResult DispatchVisit { get; init; }
    public required string RootIdentity { get; init; }
    public required long RootRevision { get; init; }
    public required string WorldIdentity { get; init; }
    public required long WorldRevision { get; init; }
    public required string Basis { get; init; }
    public Known<int> RootPoolIndex0C { get; init; }
    public Known<int> PoolCount { get; init; }
    public Known<string> PoolSlotRootIdentity { get; init; }
    public Known<string> ContextOwnerRootIdentity { get; init; }
    public Known<bool> OwnsCurrentOccupancy { get; init; }
    public Known<int> TriggerCache110C { get; init; }
}
public enum StepPlanStatus { Moved, StoppedNearTarget, StoppedSourceFailure, NoSubstepsSpeedZero, Unsupported }
public enum StepUnsupportedKind { MissingKnownValue, Boundary, Profile, Arithmetic, ObstacleBranch, CrossRegion, TriggerScript, Occupancy }
public sealed record StepUnsupported(uint PC, StepUnsupportedKind Kind, string Reason, int? SourceCode=null);
/// <summary>Immutable source-order proposed effect/read trace. These effects are NOT applied.</summary>
public sealed record StepTraceEvent(string Stage, uint PC, WalkInitialState Root,
    int SubstepIndex, int? SourceReturn=null, ProbeResult? Probe=null,
    Recovered_OccupancyResult? Occupancy=null, int? TriggerBefore=null, int? TriggerAfter=null);
public sealed class StepPlan
{
    public StepPlanStatus Status { get; }
    public bool CanApply => Status != StepPlanStatus.Unsupported;
    public WalkSnapshot ExpectedRoot { get; }
    // Exact input objects are internal provenance anchors; public root observations are defensive.
    internal WalkSnapshot BoundarySnapshot { get; }
    internal WalkWorldSnapshot BoundaryWorld { get; }
    internal WalkWorldSnapshot ExpectedWorld => BoundaryWorld;
    public WalkWorldSnapshot FinalWorld { get; }
    public IReadOnlyList<WalkStepEffect> Effects { get; }
    public string RootIdentity { get; }
    public long ExpectedRootRevision { get; }
    public string WorldIdentity { get; }
    public long ExpectedWorldRevision { get; }
    public long Frame { get; }
    public int SelectedSpeed { get; }
    public int SuccessfulSubsteps { get; }
    public WalkInitialState FinalRoot { get; }
    public Known<int> InitialTriggerCache110C { get; }
    public Known<int> FinalTriggerCache110C { get; }
    public StepUnsupported? Unsupported { get; }
    public IReadOnlyList<StepTraceEvent> Trace { get; }
    internal StepPlan(StepPlanStatus status, WalkSnapshot initial, WalkStepEvidence evidence,
        int speed, int successful, WalkInitialState finalRoot, Known<int> finalTrigger,
        StepUnsupported? unsupported, List<StepTraceEvent> trace,
        WalkWorldSnapshot world,WalkWorldSnapshot finalWorld,List<WalkStepEffect> effects,WalkSnapshot? expectedRoot=null)
    {
        Status=status; BoundarySnapshot=initial; BoundaryWorld=world;
        ExpectedRoot=WalkRootComparison.CopySnapshot(expectedRoot??initial); RootIdentity=evidence.RootIdentity;
        FinalWorld=finalWorld; Effects=Array.AsReadOnly(effects.ToArray());
        ExpectedRootRevision=evidence.RootRevision; WorldIdentity=evidence.WorldIdentity;
        ExpectedWorldRevision=evidence.WorldRevision; Frame=evidence.DispatchVisit.Frame;
        SelectedSpeed=speed; SuccessfulSubsteps=successful; FinalRoot=WalkRootComparison.Copy(finalRoot,ExpectedRoot.Attributes);
        InitialTriggerCache110C=evidence.TriggerCache110C; FinalTriggerCache110C=finalTrigger;
        Unsupported=unsupported; Trace=Array.AsReadOnly(trace.Select(item=>item with { Root=WalkRootComparison.Copy(item.Root,ExpectedRoot.Attributes) }).ToArray());
    }
}
