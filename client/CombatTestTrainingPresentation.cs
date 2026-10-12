using Jianxia2.Shared;
namespace Jianxia2.Client;

// Presentation only. The server still owns every manual training/travel command.
internal static class CombatTestTrainingPresentation
{
    internal static bool Ready(CombatTestState state) => state.Level == 60 && state.LearnedSkillCount > 0;

    internal static string Status(CombatTestState state) =>
        $"当前等级：{state.Level}；已学测试技能：{state.LearnedSkillCount} 项。\n" +
        (Ready(state) ? "进入条件已完成，可选择“前往野外测试区”。" : Requirements(state));

    internal static string Requirements(CombatTestState? state)
    {
        if (state is null) return "请先在战斗测试员处选择“提升到60级”和“学习所有门派技能（1级）”，各等保存确认后再前往。";
        if (state.Level > 60) return "测试区要求角色为60级；当前等级异常，请保留存档并反馈当前菜单，勿删档。";
        if (state.Level != 60 && state.LearnedSkillCount <= 0)
            return "请先选择“提升到60级”，再选择“学习所有门派技能（1级）”，各等保存确认后再前往。";
        if (state.Level != 60) return "技能已学，请先选择“提升到60级”，等保存确认后再前往。";
        if (state.LearnedSkillCount <= 0) return "已到60级，请再选择“学习所有门派技能（1级）”，等保存确认后再前往。";
        return "当前显示已满足条件，请重新打开战斗测试员菜单核对服务器状态；若仍失败，请保留存档并反馈。";
    }

    internal static string Explain(string code, CombatTestState? state) =>
        code == "combat_test_training_required" ? Requirements(state) : code;
}
