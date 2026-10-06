using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW authenticated owned-world-combat protocol, not recovered GS opcodes.
// No mutation accepts character identity, position, amount, clock, task or RNG.
public static class WantedCombatOp
{
    public const ushort StateRequest = 1960, OpenTarget = 1961, ChooseTarget = 1962,
        Attack = 1963, Reply = 1964, Changed = 1965, CloseTarget = 1966;
}
public sealed record WantedCombatStateRequest : Versioned;
public record WantedCombatTargetRequest : Versioned
{
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long ProfileRevision { get; init; }
    [JsonRequired] public long CombatRevision { get; init; }
    [JsonRequired] public long EntityId { get; init; }
    [JsonRequired] public long EntityGeneration { get; init; }
}
public sealed record WantedCombatChooseRequest : WantedCombatTargetRequest
{
    [JsonRequired] public string Session { get; init; } = "";
    [JsonRequired] public int DialogueRevision { get; init; }
    [JsonRequired] public string Option { get; init; } = "";
}
public sealed record WantedCombatStatsView(
    [property: JsonRequired] int MaxHp,
    [property: JsonRequired] int AttackMinimum,
    [property: JsonRequired] int AttackMaximumExclusive,
    [property: JsonRequired] int Hit,
    [property: JsonRequired] int Dodge,
    [property: JsonRequired] int FixedDefense,
    [property: JsonRequired] int PercentDefense,
    [property: JsonRequired] int PenetrationPercent,
    [property: JsonRequired] int Series);
public sealed record WantedCombatPlayerView(
    [property: JsonRequired] string ProfileId,
    [property: JsonRequired] int ProfileRevision,
    [property: JsonRequired] string Provenance,
    [property: JsonRequired] WantedCombatStatsView Stats,
    [property: JsonRequired] int Hp,
    [property: JsonRequired] int MaxHp,
    [property: JsonRequired] int SourceMap,
    [property: JsonRequired] int RawWorldX,
    [property: JsonRequired] int RawWorldY,
    [property: JsonRequired] int Level,
    [property: JsonRequired] long Experience,
    [property: JsonRequired] long NextLevelExperience,
    [property: JsonRequired] string ExperiencePolicy);
public sealed record WantedCombatEntityView(
    [property: JsonRequired] long EntityId,
    [property: JsonRequired] long EntityGeneration,
    [property: JsonRequired] int TemplateId,
    [property: JsonRequired] string Kind,
    [property: JsonRequired] string Name,
    [property: JsonRequired] string ProfileId,
    [property: JsonRequired] int ProfileRevision,
    [property: JsonRequired] string Provenance,
    [property: JsonRequired] WantedCombatStatsView Stats,
    [property: JsonRequired] int SourceMap,
    [property: JsonRequired] int RawWorldX,
    [property: JsonRequired] int RawWorldY,
    [property: JsonRequired] string Status,
    [property: JsonRequired] int Hp,
    [property: JsonRequired] int MaxHp,
    [property: JsonRequired] DateTimeOffset? DeadlineUtc,
    [property: JsonRequired] bool CanTalk,
    [property: JsonRequired] bool CanAttack);
public sealed record WantedCombatSnapshot(
    [property: JsonRequired] long ProfileGeneration,
    [property: JsonRequired] long ProfileRevision,
    [property: JsonRequired] long CombatRevision,
    [property: JsonRequired] string ProfileSetId,
    [property: JsonRequired] int ConfigurationRevision,
    [property: JsonRequired] string ConfigurationSha256,
    [property: JsonRequired] WantedCombatPlayerView? Player,
    [property: JsonRequired] IReadOnlyList<WantedCombatEntityView> Entities,
    [property: JsonRequired] long LastEventSequence);
// Attack/miss carries one resolved authoritative strike. Additional hurt/death
// events are audit facts; the client must not apply their damage a second time.
public sealed record WantedCombatEventView(
    [property: JsonRequired] long Sequence,
    [property: JsonRequired] string Kind,
    [property: JsonRequired] long EntityId,
    [property: JsonRequired] long EntityGeneration,
    [property: JsonRequired] string Actor,
    [property: JsonRequired] string Target,
    [property: JsonRequired] bool Hit,
    [property: JsonRequired] int Damage,
    [property: JsonRequired] int HpBefore,
    [property: JsonRequired] int HpAfter,
    [property: JsonRequired] string Text);
public sealed record WantedCombatReply : Versioned
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int Generation { get; init; }
    [JsonRequired] public ushort RequestOpcode { get; init; }
    [JsonRequired] public bool Accepted { get; init; }
    [JsonRequired] public bool Saved { get; init; }
    [JsonRequired] public string Code { get; init; } = "";
    [JsonRequired] public string Notice { get; init; } = "NEW自有通缉战斗；源任务与奖励按实际源回调执行。临时player1011外观及展示位置不是原NPC模型或GS坐标投影。";
    [JsonRequired] public WantedCombatSnapshot? Snapshot { get; init; }
    [JsonRequired] public BusinessDialogue? Dialogue { get; init; }
    [JsonRequired] public IReadOnlyList<WantedCombatEventView> Events { get; init; } = [];
}
