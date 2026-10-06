using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW authenticated manual 86→87 action. These are not recovered GS opcodes.
public static class PlayerGrowthOp
{
    public const ushort StateRequest = 1990, Upgrade = 1991, Reply = 1992, Changed = 1993;
}
public sealed record PlayerGrowthStateRequest : Versioned;
public sealed record PlayerGrowthRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long LifecycleRevision { get; init; }
    [JsonRequired] public long CombatRevision { get; init; }
    [JsonRequired] public long ActorRevision { get; init; }
    [JsonRequired] public long Revision { get; init; }
}
public sealed record PlayerGrowthEffectView(
    [property: JsonRequired] string Name, [property: JsonRequired] long Amount,
    [property: JsonRequired] int SourceId, [property: JsonRequired] string Policy);
public sealed record PlayerGrowthTimerView(
    [property: JsonRequired] long Handle, [property: JsonRequired] string Phase,
    [property: JsonRequired] DateTimeOffset? DueUtc, [property: JsonRequired] string Policy,
    [property: JsonRequired] bool ReadSpeedApplied, [property: JsonRequired] bool TaskApplied);
public sealed record PlayerGrowthStateView
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
    [JsonRequired] public long LifecycleRevision { get; init; }
    [JsonRequired] public long CombatRevision { get; init; }
    [JsonRequired] public long ActorRevision { get; init; }
    [JsonRequired] public string PolicyId { get; init; } = "";
    [JsonRequired] public string Provenance { get; init; } = "";
    [JsonRequired] public bool CanUpgrade { get; init; }
    [JsonRequired] public string AvailabilityCode { get; init; } = "";
    [JsonRequired] public string Phase { get; init; } = "Unknown";
    [JsonRequired] public bool Blocked { get; init; }
    [JsonRequired] public int Level { get; init; }
    [JsonRequired] public long Experience { get; init; }
    [JsonRequired] public long NextLevelExperience { get; init; }
    [JsonRequired] public long? Potential { get; init; }
    [JsonRequired] public bool? UpgradeForbidden { get; init; }
    [JsonRequired] public string RefreshPolicy { get; init; } = "";
    [JsonRequired] public string EffectPolicy { get; init; } = "";
    [JsonRequired] public string SetBytePolicy { get; init; } = "";
    [JsonRequired] public bool ArithmeticApplied { get; init; }
    [JsonRequired] public bool CallbackCompleted { get; init; }
    [JsonRequired] public IReadOnlyList<PlayerGrowthEffectView> Effects { get; init; } = [];
    [JsonRequired] public IReadOnlyDictionary<int, long> Tasks { get; init; } = new Dictionary<int, long>();
    [JsonRequired] public int? ReadSpeed { get; init; }
    [JsonRequired] public PlayerGrowthTimerView? Timer { get; init; }
    [JsonRequired] public IReadOnlyList<string> SourceReceipts { get; init; } = [];
}
public sealed record PlayerGrowthReply : Versioned
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public ushort RequestOpcode { get; init; }
    [JsonRequired] public bool Accepted { get; init; }
    [JsonRequired] public bool Saved { get; init; }
    [JsonRequired] public string Code { get; init; } = "";
    [JsonRequired] public string Notice { get; init; } = "NEW手动86→87：原表经验成本477764379、潜能+11；属性与状态效果采用显式NEW规则。保持当前生命，不自动连续升级；执行已核验源回调和NEW一次性计时。";
    [JsonRequired] public PlayerGrowthStateView? State { get; init; }
    [JsonRequired] public BusinessActorState? Actor { get; init; }
    [JsonRequired] public WantedLifecycleStateView? Lifecycle { get; init; }
    [JsonRequired] public WantedCombatSnapshot? Combat { get; init; }
}
