using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.CombatTest;

// Adjustable NEW sandbox semantics. Source table units do not prove milliseconds,
// native damage formulas, collision or weapon-mask behavior.
internal sealed record CombatTestCombatRules
{
    public string PolicyId { get; init; } = CombatTestCombatService.PolicyId;
    public int HitPercent { get; init; } = 90;
    public int CooldownMs { get; init; } = 1000;
    public int ManaCost { get; init; } = 1;
    public int StaminaCost { get; init; } = 1;
    public int LevelDamage { get; init; } = 2;
    public int SkillLevelPercent { get; init; } = 5;
    public double SourceRangeScale { get; init; } = .01;
    public int MaximumTargets { get; init; } = 16;
    public int RetainedEvents { get; init; } = 24;
    public bool MonsterRetaliates { get; init; } = true;
    internal static CombatTestCombatRules Load(string? path)
    {
        var rules=path is null?new():JsonSerializer.Deserialize<CombatTestCombatRules>(File.ReadAllText(path),BusinessStore.Json)
            ??throw new InvalidDataException("combat_test_rules_null");
        rules.Validate();return rules;
    }
    internal void Validate()
    {
        if(PolicyId!=CombatTestCombatService.PolicyId||HitPercent is <0 or >100||CooldownMs is <100 or >60000||
            ManaCost is <0 or >1000||StaminaCost is <0 or >1000||LevelDamage is <1 or >100||SkillLevelPercent is <0 or >100||
            !double.IsFinite(SourceRangeScale)||SourceRangeScale is <.001 or >.1||MaximumTargets is <1 or >16||RetainedEvents is <4 or >32)
            throw new InvalidDataException("combat_test_rules_domain");
    }
    internal string Sha256=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(this,BusinessStore.Json));
}
