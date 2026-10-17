using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.HeartbeatMaintenance;
using Jianxia2.Server.GS.IdleContinuation;
namespace Jianxia2.Server.GS.WalkStep;

/// <summary>NEW external CURRENT observations held stable by the host for this serialized
/// invocation. A provenance string is an attestation, not proof of gameplay admission.</summary>
public sealed record FiniteHeartbeatObservations
{
    public required Recovered_NpcFreshConstruction RootLifetime { get; init; }
    public required long ExpectedRevision { get; init; }
    public required string Provenance { get; init; }
    public Known<ulong> RootAddress { get; init; }
    public Known<int> GlobalR12EF08 { get; init; }
    // NEW optional observation; default unknown, never invent a timeout config.
    public Known<int> GlobalAiTimeout126F94 { get; init; }
    public FiniteHeartbeatPlayerObservations? Player { get; init; }
}
public sealed record FiniteHeartbeatPlayerObservations
{
    public required object PlayerLifetime { get; init; }
    public required object PoolSlotPlayerLifetime { get; init; }
    public Known<int> Index13C { get; init; }
    public Known<int> PoolCount { get; init; }
    public Known<int> Field6008 { get; init; }
    public Known<int> Field6010 { get; init; }
    public Known<uint> Flags8720C { get; init; }
    public Known<uint> Flags8721C { get; init; }
    public Known<int> Active0C { get; init; }
}
public enum FiniteHeartbeatDisposition { SourceReturned, UnsupportedPrefixOrAction, UnsupportedIdle, UnsupportedMaintenance, UnsupportedOuterTail, NewPracticeDeadHold }
public sealed record FiniteHeartbeatTrace(uint PC,string Operation,int Offset,long? Value=null);
public sealed record FiniteHeartbeatResult(FiniteHeartbeatDisposition Disposition,uint BoundaryPc,string Reason,
    HeldPrefixResult? Prefix,IdlePlan? Idle,MaintenancePlan? Maintenance,IReadOnlyList<FiniteHeartbeatTrace> TailTrace,WalkAuthoritySnapshot Snapshot)
{
    public bool FullHeartbeatCompleted=>Disposition==FiniteHeartbeatDisposition.SourceReturned;
}
