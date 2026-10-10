namespace Jianxia2.Shared;

// NEW bounded test-world authority. Damage, HP, RNG and deadlines are outputs only.
public sealed record CombatTestMonsterSnapshot
{
    public long EntityId { get; init; }
    public int Generation { get; init; }
    public long Revision { get; init; }
    public string TemplateKey { get; init; } = "";
    public string SourceKey { get; init; } = "";
    public string Name { get; init; } = "";
    public string ModelResource { get; init; } = "";
    public Vec3 Position { get; init; } = new();
    public int Level { get; init; }
    public int Hp { get; init; }
    public int MaxHp { get; init; }
    public string Lifecycle { get; init; } = "alive";
}
public sealed record CombatTestCombatEvent(long EventId,string OperationId,string Kind,int SkillId,int SkillLevel,
    long TargetId,int TargetGeneration,int Damage,int HpBefore,int HpAfter,int PlayerHpBefore,int PlayerHpAfter,
    int ManaBefore,int ManaAfter,long ServerTimeMs);
public sealed record CombatTestCombatSnapshot
{
    public string PolicyId { get; init; } = "new-source-monster-single-impact-five-models-v2";
    public string Epoch { get; init; } = "";
    public string RulesSha256 { get; init; } = "";
    public string SourceCatalogSha256 { get; init; } = "";
    public int GsMap { get; init; }
    public int ClientMap { get; init; }
    public long ServerTimeMs { get; init; }
    public long CooldownUntilMs { get; init; }
    public long LastEventId { get; init; }
    public IReadOnlyList<CombatTestMonsterSnapshot> Monsters { get; init; } = [];
    public IReadOnlyList<CombatTestCombatEvent> Events { get; init; } = [];
    public string Differences { get; init; } = "NEW单次即时伤害、命中、冷却和资源公式；不等同原版连招、飞弹、范围攻击、AI、掉落。怪物模板与基础属性来自原配置。";
}
