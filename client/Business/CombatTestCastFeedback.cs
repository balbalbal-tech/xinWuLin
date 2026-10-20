using System;
using System.Globalization;
namespace Jianxia2.Client.Business;

// NEW presentation only: all numbers come from the admitted server snapshot.
// No reach, resource cost, cooldown policy or weapon rule is inferred here.
internal static class CombatTestCastFeedback
{
    internal static string Resources(int mana, int manaCost, int stamina, int staminaCost) =>
        $"内力 {mana}/{manaCost}，体力 {stamina}/{staminaCost}（当前/本次消耗）";

    internal static string InsufficientResources(int mana, int manaCost, int stamina, int staminaCost)
    {
        string missing = mana < manaCost && stamina < staminaCost ? "内力和体力不足" :
            mana < manaCost ? "内力不足" : stamina < staminaCost ? "体力不足" : "服务器资源状态待同步";
        return missing + "：" + Resources(mana, manaCost, stamina, staminaCost) + "。请恢复所需资源并等待服务器同步后重试。";
    }

    internal static long RemainingCooldown(long cooldownUntilMs, long serverTimeMs, long elapsedMs) =>
        Math.Max(0, Math.Max(0, cooldownUntilMs - serverTimeMs) - Math.Max(0, elapsedMs));

    internal static string Cooldown(long remainingMs) => remainingMs > 0
        ? "技能共用冷却中，约剩 " + (Math.Ceiling(remainingMs / 100d) / 10d).ToString("0.0", CultureInfo.InvariantCulture) + " 秒；请稍后再施放。"
        : "服务器冷却状态待同步，请稍候再施放。";

    // These codes are emitted by CombatTestCombatService.Cast. Unknown codes
    // deliberately remain unmapped so the existing diagnostic fallback survives.
    internal static string? Explain(string code) => code switch
    {
        "combat_test_cooldown" => "服务器确认技能仍在共用冷却中，请等待冷却更新后再施放。",
        "combat_test_resource_insufficient" => "服务器确认内力或体力不足，请恢复所需资源并等待状态同步后重试。",
        "combat_test_weapon_required" => "当前武器不符合此技能要求，请查看技能武器要求，在背包换装并等待服务器确认后重试。",
        "combat_test_out_of_range" => "目标超出施放距离，或当前位置、目标位置及路径不满足服务器要求。请手动走近目标、避开阻挡并停稳后重试。",
        "combat_test_target_stale" => "目标状态已变化，请重新选择当前存活的怪物后施放。",
        "combat_test_target_dead" => "目标已倒下，请选择其他存活的怪物。",
        "combat_test_caster_dead" => "角色已倒下，请使用测试返城恢复后再施放。",
        "combat_test_skill_not_learned" => "此技能或所选等级尚未学习，请等待技能列表同步并选择已学等级。",
        "combat_test_skill_family_not_implemented" => "此技能尚未接通服务器执行器，当前不能施放。",
        "combat_test_epoch_stale" or "combat_test_rules_changed" => "服务器战斗状态已变化，请等待重新同步后再施放。",
        "combat_test_field_required" => "当前不在可施放测试技能的野外区域，请通过战斗测试员前往。",
        _ => null
    };
}
