namespace Jianxia2.Shared;

// NEW opt-in business gameplay protocol. These are not recovered original GS opcodes.
// A destination is an intent; it never commits a client supplied current position.
public static class AdventureMovementOp
{
    public const ushort StateRequest = 2010, Move = 2011, Stop = 2012, Reply = 2013, Changed = 2014;
}
public record AdventureMovementCommand : Versioned
{
    public uint CharacterId { get; init; }
    public int CharacterGeneration { get; init; }
    public string Session { get; init; } = "";
    public long Sequence { get; init; }
    public string PolicyId { get; init; } = "";
    public int PolicyVersion { get; init; }
}
public sealed record AdventureMoveRequest : AdventureMovementCommand
{
    public double TargetX { get; init; }
    public double TargetZ { get; init; }
}
public sealed record AdventureStopRequest : AdventureMovementCommand;
public sealed record AdventureMovementState
{
    public uint CharacterId { get; init; }
    public int CharacterGeneration { get; init; }
    public long PositionRevision { get; init; }
    public string Session { get; init; } = "";
    public long LastSequence { get; init; }
    public string PolicyId { get; init; } = "";
    public int PolicyVersion { get; init; }
    public string NavigationSha256 { get; init; } = "";
    public int GsMap { get; init; }
    public int ClientMap { get; init; }
    public long XQ16 { get; init; }
    public long YQ16 { get; init; }
    public Vec3 Position { get; init; }
    public Vec3 Destination { get; init; }
    public bool Moving { get; init; }
    public bool Saved { get; init; }
    public double Speed { get; init; }
    public string Code { get; init; } = "";
}
public sealed record AdventureMovementReply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public string Code { get; init; } = "";
    public AdventureMovementState? State { get; init; }
}

