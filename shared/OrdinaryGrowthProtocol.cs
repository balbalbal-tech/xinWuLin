using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW intent protocol. The authenticated selected character is the only target;
// costs, awards, source callbacks, clock and timer handles are server-owned.
public static class OrdinaryGrowthOp
{
    public const ushort StateRequest = 2400, Upgrade = 2401, Reply = 2402, Changed = 2403;
}
public sealed record OrdinaryGrowthRequest : Versioned
{
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public long ExpectedActorRevision { get; init; }
    [JsonRequired] public long ExpectedPlayerRevision { get; init; }
}
public sealed record OrdinaryGrowthState(uint CharacterId, int Generation, long ActorRevision,
    long PlayerRevision, int Level, long Experience, long Potential, long? NextCost,
    bool CanUpgrade, string Code, bool PendingTimer, long TimerDueUnixMs);
public sealed record OrdinaryGrowthReply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public OrdinaryGrowthState? State { get; init; }
}
