namespace Jianxia2.Client.Business;

internal sealed record MobileCombatGsSkillFacts(int SkillId, int MaxLevel, string? GasCost,
    string? CastEffectTime, string? InterruptRate);

// Static field transcription from the pinned GS skills.txt rows. These values
// are reference only; they do not configure the current practice host.
internal static class MobileCombatGsSkillReference
{
    private static readonly IReadOnlyDictionary<int, MobileCombatGsSkillFacts> Facts =
        new Dictionary<int, MobileCombatGsSkillFacts>
        {
            [35] = new(35, 7, "1", "3", "-55"),
            [36] = new(36, 7, "1", "3", "-55"),
            [38] = new(38, 9, "2", "2", "-55"),
            [39] = new(39, 9, "2", "2", "-55"),
            [41] = new(41, 7, "2", "2", "-55"),
            [46] = new(46, 7, null, null, "25")
        };

    internal static MobileCombatGsSkillFacts? For(int skillId) => Facts.GetValueOrDefault(skillId);

    internal static string Format(int skillId)
    {
        if (For(skillId) is not { } facts)
            return "GS静态参考行不可用；没有对应技能施放规则。";

        var fields = new List<string> { $"MaxLevel={facts.MaxLevel}" };
        Add("cost_gas_point", facts.GasCost);
        Add("skill_cast_effect_time", facts.CastEffectTime);
        Add("skill_interrupt_rate", facts.InterruptRate);
        return $"GS静态表字段（skills.txt ID {facts.SkillId}）：{string.Join("；", fields)}。\n" +
            "这是原表参考，不代表当前练习服务器规则；缺失字段不按0处理，也不据此推断施放时长、冷却或伤害。";

        void Add(string key, string? value)
        {
            if (value is not null) fields.Add($"{key}={value}");
        }
    }
}
