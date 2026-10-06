using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW manual downed-player policy; these are not recovered GS opcodes.
public static class WantedRecoveryOp
{
    public const ushort StateRequest = 1980, Recover = 1981, Reply = 1982, Changed = 1983;
}
public sealed record WantedRecoveryStateRequest : Versioned;
public sealed record WantedRecoveryRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long LifecycleRevision { get; init; }
    [JsonRequired] public long CombatRevision { get; init; }
    [JsonRequired] public long ActorRevision { get; init; }
    [JsonRequired] public long Revision { get; init; }
}
public sealed record WantedRecoveryReturnPointView(
    [property: JsonRequired] int SourceMap, [property: JsonRequired] int RawWorldX,
    [property: JsonRequired] int RawWorldY, [property: JsonRequired] string Provenance);
public sealed record WantedRecoveryStateView(
    [property: JsonRequired] long ProfileGeneration, [property: JsonRequired] long Revision,
    [property: JsonRequired] long LifecycleRevision, [property: JsonRequired] long CombatRevision,
    [property: JsonRequired] long ActorRevision, [property: JsonRequired] string PolicyId,
    [property: JsonRequired] bool CanRecover, [property: JsonRequired] string AvailabilityCode,
    [property: JsonRequired] string Phase, [property: JsonRequired] bool RecoveryBlocked,
    [property: JsonRequired] WantedRecoveryReturnPointView? TrustedReturnPoint,
    [property: JsonRequired] bool CancelApplied, [property: JsonRequired] bool CleanupApplied,
    [property: JsonRequired] bool ReturnApplied, [property: JsonRequired] bool HpRestored);
public sealed record WantedRecoveryReply : Versioned
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public ushort RequestOpcode { get; init; }
    [JsonRequired] public bool Accepted { get; init; }
    [JsonRequired] public bool Saved { get; init; }
    [JsonRequired] public string Code { get; init; } = "";
    [JsonRequired] public string Notice { get; init; } = "NEW手动倒地恢复v1：脱战后取消当前通缉并保留源取消声望惩罚，回本次任务真实记录的安全接取点，满血；不收费，不回收既得经验或奖励。";
    [JsonRequired] public WantedRecoveryStateView? State { get; init; }
    [JsonRequired] public BusinessActorState? Actor { get; init; }
    [JsonRequired] public WantedLifecycleStateView? Lifecycle { get; init; }
    [JsonRequired] public WantedCombatSnapshot? Combat { get; init; }
}
