using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW authenticated officer lifecycle protocol, not original GS opcodes.
// ProfileGeneration/Revision are server-issued fences, never task/clock inputs.
public static class WantedLifecycleOp
{
    public const ushort StateRequest = 1950, Open = 1951, Choose = 1952, Close = 1953,
        Reply = 1954, Changed = 1955;
}
public sealed record WantedLifecycleStateRequest : Versioned;
public sealed record WantedLifecycleOpenRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
}
public sealed record WantedLifecycleChooseRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
    [JsonRequired] public string Session { get; init; } = "";
    [JsonRequired] public int DialogueRevision { get; init; }
    [JsonRequired] public string Option { get; init; } = "";
}
public sealed record WantedLifecycleCloseRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
}
public sealed record WantedLifecycleSelectionView(
    [property: JsonRequired] int SurnameId, [property: JsonRequired] int FirstnameId,
    [property: JsonRequired] int KillerId, [property: JsonRequired] int PositionId,
    [property: JsonRequired] string TargetName, [property: JsonRequired] string TemplateName,
    [property: JsonRequired] int Map, [property: JsonRequired] int RawWorldX,
    [property: JsonRequired] int RawWorldY);
public sealed record WantedLifecycleTriggerView(
    [property: JsonRequired] long Handle, [property: JsonRequired] int CustomId,
    [property: JsonRequired] int TriggerId, [property: JsonRequired] string State,
    [property: JsonRequired] DateTimeOffset? StartedAtUtc,
    [property: JsonRequired] DateTimeOffset? DeadlineUtc,
    [property: JsonRequired] string Callback);
public sealed record WantedLifecycleStateView(
    [property: JsonRequired] long ProfileGeneration, [property: JsonRequired] long Revision,
    [property: JsonRequired] string Provenance, [property: JsonRequired] bool CanOpen,
    [property: JsonRequired] string AvailabilityCode, [property: JsonRequired] long Cash,
    [property: JsonRequired] long Reputation, [property: JsonRequired] IReadOnlyDictionary<int, long> Tasks,
    [property: JsonRequired] IReadOnlyList<WantedTurnInItemView> InventoryItems,
    [property: JsonRequired] int FreeCells, [property: JsonRequired] long CurrentWeight,
    [property: JsonRequired] long MaxWeight, [property: JsonRequired] string PendingEntry,
    [property: JsonRequired] string Stage, [property: JsonRequired] WantedLifecycleSelectionView? Selection,
    [property: JsonRequired] WantedLifecycleTriggerView? Timer500,
    [property: JsonRequired] WantedLifecycleTriggerView? Region600);
public sealed record WantedLifecycleReply : Versioned
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long Revision { get; init; }
    [JsonRequired] public ushort RequestOpcode { get; init; }
    [JsonRequired] public bool ScriptSucceeded { get; init; }
    [JsonRequired] public bool Saved { get; init; }
    [JsonRequired] public string Code { get; init; } = "";
    [JsonRequired] public string Notice { get; init; } = "新增捕头任务生命周期：服务器执行原接受/取消/超时脚本；目标实体与NEW自有战斗以当前通缉目标快照为准。1800秒墙钟超时是新增策略，原生GS计时单位未知。";
    [JsonRequired] public WantedLifecycleStateView? State { get; init; }
    [JsonRequired] public BusinessDialogue? Dialogue { get; init; }
    [JsonRequired] public IReadOnlyList<WantedEventView> Events { get; init; } = [];
}
