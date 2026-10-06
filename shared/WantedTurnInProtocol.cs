using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW logical officer business handoff, not a GS opcode, map NPC or proximity contract.
// The authenticated server owns actor, held inventory and all reward inputs.
public static class WantedTurnInOp
{
    public const ushort StateRequest = 1945, Finish = 1946, Reply = 1947;
}
public sealed record WantedTurnInFinishRequest : Versioned
{
    public string AssignmentId { get; init; } = "";
    public long AssignmentRevision { get; init; }
    public long Revision { get; init; }
}
public sealed record WantedTurnInItemView(
    [property: JsonRequired] string Key, [property: JsonRequired] int Genre,
    [property: JsonRequired] int Detail, [property: JsonRequired] int Particular,
    [property: JsonRequired] int Quantity, [property: JsonRequired] int RawStatus,
    [property: JsonRequired] string Name, [property: JsonRequired] long UnitWeight);
public sealed record WantedTurnInStateView(
    [property: JsonRequired] string AssignmentId, [property: JsonRequired] long AssignmentRevision,
    [property: JsonRequired] long Revision, [property: JsonRequired] string Provenance,
    [property: JsonRequired] bool CanFinish, [property: JsonRequired] string AvailabilityCode,
    [property: JsonRequired] long Cash, [property: JsonRequired] long Reputation,
    [property: JsonRequired] IReadOnlyDictionary<int, long> Tasks,
    [property: JsonRequired] IReadOnlyList<WantedTurnInItemView> InventoryItems,
    [property: JsonRequired] int FreeCells, [property: JsonRequired] long CurrentWeight,
    [property: JsonRequired] long MaxWeight, [property: JsonRequired] string PendingEntry);
public sealed record WantedTurnInReply : Versioned
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public ushort RequestOpcode { get; init; }
    [JsonRequired] public bool ScriptSucceeded { get; init; }
    [JsonRequired] public bool Saved { get; init; }
    [JsonRequired] public string Code { get; init; } = "";
    [JsonRequired] public string Notice { get; init; } = "新增捕头逻辑交付：可信离线导入的实有物品、显式脚本变量与服务器日历；奖励和任务变更以服务器实际执行结果为准。尚未接通正式战斗、击杀或掉落。";
    [JsonRequired] public WantedTurnInStateView? State { get; init; }
    [JsonRequired] public IReadOnlyList<WantedEventView> Events { get; init; } = [];
}
