using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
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
    // Optional NEW test tuning. Omission preserves historical serialized rules/hash.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestRetaliationRules? Retaliation { get; init; }
    // NEW projected-map XZ units, not original source units or metres.
    // Null preserves old JSON/hash. Nonnull limits can only narrow the old clamp.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public CombatTestTargetRangeRules? TargetRange { get; init; }
    private static readonly CombatTestTargetRangeRules LegacyTargetRange=new();
    internal double TargetRangeLimit(int sourceUseRange)
    {
        var policy=TargetRange??LegacyTargetRange;
        return Math.Clamp(sourceUseRange*SourceRangeScale,policy.Minimum,policy.Maximum);
    }
    private static readonly CombatTestRetaliationRules LegacyRetaliation=new();
    internal int RetaliationDamage(int hp,int physicalMin,int physicalMax,int level,int outerDefense)
    {
        var policy=Retaliation??LegacyRetaliation;
        return Math.Min(hp,Math.Max(policy.MinimumDamage,
            checked((physicalMin+physicalMax)/2+level*policy.LevelMultiplier-outerDefense)));
    }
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
        Retaliation?.Validate();
        TargetRange?.Validate();
    }
    internal string Sha256=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(this,BusinessStore.Json));
}

// Source attack bonuses and template level remain inputs to a NEW proxy formula,
// not an original monster stat evaluator, AI policy or scheduler.
internal sealed record CombatTestRetaliationRules
{
    public int MinimumDamage { get; init; } = 1;
    public int LevelMultiplier { get; init; } = 1;
    internal void Validate()
    {
        if(MinimumDamage is <1 or >100||LevelMultiplier is <0 or >10)
            throw new InvalidDataException("combat_test_retaliation_rules_domain");
    }
}

// Restricts the existing NEW test main-target distance clamp only. The existing
// navigation/LOS, projected-coordinate distance and source-scale gates still apply.
internal sealed record CombatTestTargetRangeRules
{
    public double Minimum { get; init; } = .5;
    public double Maximum { get; init; } = 12;
    internal void Validate()
    {
        if(!double.IsFinite(Minimum)||!double.IsFinite(Maximum)||
            Minimum is <.1 or >.5||Maximum<Minimum||Maximum>12)
            throw new InvalidDataException("combat_test_target_range_rules_domain");
    }
}
