namespace Jianxia2.Server.GS.WalkDispatch;

/// <summary>NEW optional pure resolver seam; no WalkStep dependency or state mutation contract.</summary>
public interface IWalkEstablishmentResolver
{
    WalkEstablishmentResolution Resolve(WalkEstablishmentRequest request);
}
/// <summary>Exact post-pop, post-reset/mode/EFC prefix. Constructor is dispatcher-only.
/// Identity binding is NEW managed provenance, not native-memory authentication.</summary>
public sealed class WalkEstablishmentRequest
{
    internal WalkEstablishmentRequest(WalkSnapshot prefix, int fixedX, int fixedY, object visitToken,
        long queueMutationVersion)
    {
        PrefixSnapshot = prefix; FixedX = fixedX; FixedY = fixedY; VisitToken = visitToken;
        QueueMutationVersion = queueMutationVersion;
    }
    public WalkSnapshot PrefixSnapshot { get; }
    public int FixedX { get; }
    public int FixedY { get; }
    public int TargetX => PrefixSnapshot.C.Value.OperandAt0x04;
    public int TargetY => PrefixSnapshot.C.Value.OperandAt0x08;
    public sbyte PreservedDirection => PrefixSnapshot.Location.Value.Direction;
    public MovementContext ContextBefore => PrefixSnapshot.Context.Value;
    public int ProbeStep => 10;
    public object VisitToken { get; }
    public long QueueMutationVersion { get; }
}
/// <summary>Read-only establishment probe observation. The owner retains its world/binding proof.</summary>
public sealed record WalkEstablishmentProbeEvidence(int Step, int DeltaX, int DeltaY,
    int QueryResult, string Basis);
/// <summary>Closed response hierarchy, bound by exact request identity. Numeric return is not a success bool.</summary>
public abstract class WalkEstablishmentResolution
{
    private WalkEstablishmentResolution(WalkEstablishmentRequest request)
    { ArgumentNullException.ThrowIfNull(request); Request = request; }
    public WalkEstablishmentRequest Request { get; }
    public sealed class Supported : WalkEstablishmentResolution
    {
        public Supported(WalkEstablishmentRequest request, int sourceResult,
            MovementContext contextBefore, MovementContext contextAfter,
            sbyte directionBefore, sbyte directionAfter, WalkEstablishmentProbeEvidence probeEvidence)
            : base(request)
        {
            ArgumentNullException.ThrowIfNull(probeEvidence);
            SourceResult = sourceResult; ContextBefore = contextBefore; ContextAfter = contextAfter;
            DirectionBefore = directionBefore; DirectionAfter = directionAfter; ProbeEvidence = probeEvidence;
        }
        public int SourceResult { get; }
        public MovementContext ContextBefore { get; }
        public MovementContext ContextAfter { get; }
        public sbyte DirectionBefore { get; }
        public sbyte DirectionAfter { get; }
        public WalkEstablishmentProbeEvidence ProbeEvidence { get; }
    }
    public sealed class Unsupported : WalkEstablishmentResolution
    {
        public Unsupported(WalkEstablishmentRequest request, uint pc, string reason) : base(request)
        { PC = pc; Reason = reason; }
        public uint PC { get; }
        public string Reason { get; }
    }
}
