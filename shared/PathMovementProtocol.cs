namespace Jianxia2.Shared;

// NEW negotiated mapping of canonical client semantics. These are NOT original
// 47/48/49/56 wire packets. Production capability defaults off until end-to-end QA.
public static class PathMovementOp
{
    public const ushort Negotiate=2600, Negotiated=2601, Intent=2602, Accepted=2603,
        Correction=2604, Stop=2605, Stopped=2606, Rejected=2607, Reset=2608, Heartbeat=2609, HeartbeatAck=2610;
}
public static class PathMovementLimits
{
    public const int LeaseMilliseconds=5000, HeartbeatMilliseconds=1000;
    public const int Version=1, MaximumPoints=256, MaximumPayloadBytes=48*1024;
    public const double MaximumPathLength=256, MaximumSpeed=100;
    public const string Mode="predicted-path-v1", Coordinates="quanzhou-q16-v1";
}
public sealed record PathBinding
{
    public required uint CharacterId {get;init;}
    public required int Generation {get;init;}
    public required string Session {get;init;}
    public required string WorldEpoch {get;init;}
    public required int GsMap {get;init;}
    public required int ClientMap {get;init;}
    public required string Coordinates {get;init;}
    // Negotiated effective navigation structure/planner version, NOT asset bytes.
    public required string NavigationSemantics {get;init;}
}
public readonly record struct PathPoint
{
    public required double X {get;init;}
    public required double Z {get;init;}
}
public sealed record PathAuthorityCursor
{
    public required long ServerSequence {get;init;}
    public required long ServerTimeMilliseconds {get;init;}
    public required long PositionRevision {get;init;}
    public required long XQ16 {get;init;}
    public required long YQ16 {get;init;}
    public required PathPoint Position {get;init;}
    public required int PathIndex {get;init;}
    public required double SegmentDistance {get;init;}
    public required long SpeedEpoch {get;init;}
    public required double Speed {get;init;}
    public required bool Moving {get;init;}
    public required bool Saved {get;init;}
}
public abstract record PathWireMessage
{
    public required int Version {get;init;}
    public required string RequestId {get;init;}
    public required PathBinding Binding {get;init;}
}
public sealed record PathNegotiate : PathWireMessage
{
    public required string RequestedMode {get;init;}
}
public sealed record PathNegotiated : PathWireMessage
{
    public required bool Enabled {get;init;}
    public required string SelectedMode {get;init;}
    public required string Code {get;init;}
}
// No client current position, elapsed budget or trusted path in a move intent.
public sealed record PathIntent : PathWireMessage
{
    public required long InputSequence {get;init;}
    public required long LastAcknowledgedServerSequence {get;init;}
    public required PathPoint Destination {get;init;}
}
public abstract record PathServerMessage : PathWireMessage
{
    public required long InputSequence {get;init;}
    public required string RouteId {get;init;}
    public required long RouteGeneration {get;init;}
    public required PathAuthorityCursor Cursor {get;init;}
}
public sealed record PathAccepted : PathServerMessage
{
    // Origin is separate: retain all 256 waypoints allowed by the current server.
    public required PathPoint Origin {get;init;}
    public required PathPoint[] Points {get;init;}
    public required PathPoint Destination {get;init;}
}
public sealed record PathCorrection : PathServerMessage;
public sealed record PathStop : PathWireMessage
{
    public required long InputSequence {get;init;}
    public required long CancelThroughInputSequence {get;init;}
}
public sealed record PathStopped : PathServerMessage
{
    public required long CancelThroughInputSequence {get;init;}
    public required string Code {get;init;}
}
public sealed record PathRejected : PathWireMessage
{
    public required long InputSequence {get;init;}
    public required PathAuthorityCursor Cursor {get;init;}
    public required string Code {get;init;}
}

// NEW transport lifecycle barrier. The binding identifies a single negotiated
// epoch, not just a process lifetime. No nullable cursor authorizes movement.
public sealed record PathReset : PathWireMessage
{
    public required long ServerSequence {get;init;}
    public required long CancelThroughInputSequence {get;init;}
    public required string Code {get;init;}
    public required PathAuthorityCursor? Cursor {get;init;}
}
public sealed record PathHeartbeat : PathWireMessage
{
    public required long LastAcknowledgedServerSequence {get;init;}
    public required long LastInputSequence {get;init;}
}
public sealed record PathHeartbeatAck : PathWireMessage
{
    public required long ServerSequence {get;init;}
    public required long LastInputSequence {get;init;}
    public required int LeaseMilliseconds {get;init;}
}
