namespace Jianxia2.Shared;
public record Versioned { public int Version {get;init;}=1; public string RequestId {get;init;}=""; }
public sealed record CombatTestSkillSnapshot
{
    public int SkillId { get; init; }
    public string Name { get; init; } = "";
    public int Faction { get; init; }
    public int Route { get; init; }
    public int Level { get; init; }
    public int MaxLevel { get; init; }
    public int Type { get; init; }
    public string Classification { get; init; } = "";
    public bool Executable { get; init; }
    public string ExecutionKind { get; init; } = "unsupported";
    public string VisualCoverage { get; init; } = "unbound";
    public string UnavailableCode { get; init; } = "combat_test_executor_unimplemented";
    public int? SourceClientSkillId { get; init; }
    public string? IconKey { get; init; }
    public int WeaponRequirement { get; init; }
    public int? CooldownMs { get; init; }
}
