namespace Jianxia2.Shared;

// NEW isolated source-dialogue adapter; these are not original GS wire opcodes.
public static class WantedOp
{
    public const ushort StateRequest = 1940, Open = 1941, Choose = 1942, Close = 1943, Reply = 1944;
}
public sealed record WantedOpenRequest : Versioned
{
    public string AssignmentId { get; init; } = "";
    public long TargetGeneration { get; init; }
    public long Revision { get; init; }
}
public sealed record WantedChooseRequest : Versioned
{
    public string AssignmentId { get; init; } = "";
    public string Session { get; init; } = "";
    public int DialogueRevision { get; init; }
    public string Option { get; init; } = "";
}
public sealed record WantedTargetView(long Identity, long Generation, string Name, int Map,
    int RawWorldX, int RawWorldY, string ScriptBinding, long LifetimeSeconds, bool Active);
public sealed record WantedEventView(long Sequence, string Kind, string Text, int TaskId = 0, long Value = 0);
public sealed record WantedStateView(string AssignmentId, long Revision, string Provenance,
    IReadOnlyDictionary<int, long> Tasks, WantedTargetView Target, bool Timer500Active,
    bool CanOpen, string AvailabilityCode);
public sealed record WantedReply : Versioned
{
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public ushort RequestOpcode { get; init; }
    public bool ScriptSucceeded { get; init; }
    public bool Saved { get; init; }
    public string Code { get; init; } = "";
    public string Notice { get; init; } = "原通缉对话规则验收：可信导入的目标上下文；正式怪物战斗、移动、击杀和奖励尚未接通";
    public WantedStateView? State { get; init; }
    public BusinessDialogue? Dialogue { get; init; }
    public IReadOnlyList<WantedEventView> Events { get; init; } = [];
}
