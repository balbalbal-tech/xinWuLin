namespace Jianxia2.Client.Business;

internal sealed record CombatTestAttackChoice(int SkillId, int Level, string Name, string Basis);

/// <summary>NEW test-mode fallback, not the original server-owned normal-attack
/// slot. Only an already complete, validated learned collection is eligible.
/// Selection neither binds a HUD slot nor grants a skill or weapon permission.</summary>
internal static class CombatTestDefaultAttack
{
    internal static bool WeaponAllowed(int mask, int type) => type is >= -1 and <= 14 &&
        (mask == -1 || type >= 0 && (mask & (1 << type)) != 0 || type == -1 && (mask & (1 << 15)) != 0);

    internal static bool TryChoose(IReadOnlyList<CombatTestSkillView>? completeSkills,
        IReadOnlyList<CombatTestSkillBinding?> bindings, int weaponType,
        out CombatTestAttackChoice? choice, out string reason, CombatTestSkillBinding? preferred = null)
    {
        choice = null;
        reason = "等待服务器完整已学技能同步";
        if (completeSkills is null || completeSkills.Count > 4096 || bindings is null || bindings.Count > CombatTestSkillBook.SlotCount ||
            completeSkills.Any(s => s is null || s.SkillId <= 0 || s.Level <= 0 || s.MaximumLevel < s.Level || string.IsNullOrWhiteSpace(s.Name)) ||
            completeSkills.Select(s => s.SkillId).Distinct().Count() != completeSkills.Count) return false;
        reason = "当前没有与已装备武器相容的可执行主动技能";
        bool Eligible(CombatTestSkillView s, int level) => s.Supported && !s.Passive &&
            CombatTestSkillBook.IsSingleImpact(s.SkillId,s.ExecutionKind) && CombatTestSkillBook.SupportsLevel(s.SkillId,s.ExecutionKind,level) && level >= 1 && level <= s.Level &&
            level <= s.MaximumExecutableLevel && WeaponAllowed(s.WeaponRequirementMask, weaponType);
        var byId = completeSkills.ToDictionary(s => s.SkillId);
        if(preferred is{} selected)
        {
            if(!byId.TryGetValue(selected.SkillId,out var skill)||!Eligible(skill,selected.Level))
            {reason="选定的点击攻击技能当前不可执行或武器不符；不会自动换技能。请重新选择或恢复自动选择。";return false;}
            choice=new(skill.SkillId,selected.Level,skill.Name,"explicit_session_click_preference");reason="";return true;
        }
        foreach (var binding in bindings)
            if (binding is { } b && byId.TryGetValue(b.SkillId, out var skill) && Eligible(skill, b.Level))
            { choice = new(skill.SkillId, b.Level, skill.Name, "compatible_player_binding"); reason = ""; return true; }
        // Deterministic and explicit NEW fallback when the original slot-zero
        // assignment is absent from this test protocol. Never hardcode GS24/35/78.
        var fallback = completeSkills.Where(s => Eligible(s, 1)).OrderBy(s => s.SkillId).FirstOrDefault();
        if (fallback is null) return false;
        choice = new(fallback.SkillId, 1, fallback.Name, "new_first_compatible_learned_skill");
        reason = ""; return true;
    }
}
