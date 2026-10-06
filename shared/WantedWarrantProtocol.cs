using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW item-use authority protocol; no raw destination, entitlement or callback input.
public static class WantedWarrantOp
{
    public const ushort StateRequest = 1970, Use = 1971, Choose = 1972, Close = 1973, Reply = 1974, Changed = 1975;
}
public sealed record WantedWarrantStateRequest : Versioned;
public sealed record WantedWarrantUseRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long LifecycleRevision { get; init; }
    [JsonRequired] public long ActorRevision { get; init; }
    [JsonRequired] public long Revision { get; init; }
    [JsonRequired] public int ItemIndex { get; init; }
}
public sealed record WantedWarrantChooseRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
    [JsonRequired] public string Session { get; init; } = "";
    [JsonRequired] public int DialogueRevision { get; init; }
    [JsonRequired] public string Option { get; init; } = "";
}
public sealed record WantedWarrantCloseRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
}
public sealed record WantedWarrantStateView(
    [property: JsonRequired] long ProfileGeneration, [property: JsonRequired] long Revision,
    [property: JsonRequired] long LifecycleRevision, [property: JsonRequired] long ActorRevision,
    [property: JsonRequired] bool CanUse, [property: JsonRequired] string AvailabilityCode,
    [property: JsonRequired] string VipStatus, [property: JsonRequired] bool RecoveryBlocked,
    [property: JsonRequired] IReadOnlyList<int> HeldItemIndexes,
    [property: JsonRequired] string Phase, [property: JsonRequired] bool ArrivalPending);
public sealed record WantedWarrantReply : Versioned
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
    [JsonRequired] public ushort RequestOpcode { get; init; }
    [JsonRequired] public bool Accepted { get; init; }
    [JsonRequired] public bool ScriptSucceeded { get; init; }
    [JsonRequired] public bool NewWorldApplied { get; init; }
    [JsonRequired] public bool FightApplied { get; init; }
    [JsonRequired] public bool Saved { get; init; }
    [JsonRequired] public string Code { get; init; } = "";
    [JsonRequired] public string Notice { get; init; } = "原通缉令VIP传送：服务器核验实际物品与可信VIP记录，原脚本决定目的地；非自由行走。";
    [JsonRequired] public WantedWarrantStateView? State { get; init; }
    [JsonRequired] public BusinessDialogue? Dialogue { get; init; }
    [JsonRequired] public BusinessActorState? Actor { get; init; }
    [JsonRequired] public WantedLifecycleStateView? Lifecycle { get; init; }
    [JsonRequired] public IReadOnlyList<WantedEventView> Events { get; init; } = [];
}
