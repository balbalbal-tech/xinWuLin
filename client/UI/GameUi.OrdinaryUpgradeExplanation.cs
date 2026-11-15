using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // Display only. Menu and movement sessions are different token domains.
    private string OrdinaryUpgradeExplanation(StarterStoryMenu menu, OrdinaryCombatState? state, int skill)
    {
        const string absent = "\n升级详情：当前没有匹配的已保存快照；不判断付费资格。";
        if (state is not { Enabled: true, Saved: true } || !OrdinaryCombatEnvelope.Valid(state) ||
            _ordinaryCombatUi is not { Enabled: true, Saved: true } current ||
            state.CharacterId != menu.CharacterId || state.Generation != menu.Generation ||
            current.CharacterId != state.CharacterId || current.Generation != state.Generation ||
            current.MovementSession != state.MovementSession || current.ActorRevision != state.ActorRevision ||
            current.PlayerRevision != state.PlayerRevision || string.IsNullOrEmpty(state.MovementSession)) return absent;
        if (skill == 35 && state.Upgrade35 is {} first)
            return DescribeOrdinaryUpgradeSnapshot(first.RequiredPlayerLevel, first.ExperienceCost, first.CashCost, first.Completed, first.Code);
        if (skill == 36 && state.Upgrade36 is {} second)
            return DescribeOrdinaryUpgradeSnapshot(second.RequiredPlayerLevel, second.ExperienceCost, second.CashCost, second.Completed, second.Code);
        return absent;
    }
    private static string DescribeOrdinaryUpgradeSnapshot(int level, long experience, long cash, bool completed, string code)
    {
        string reason = completed ? "此快照已确认升级完成。" : code switch
        {
            "ordinary35_player_level_required" or "ordinary36_player_level_required" => "服务器本次首先报告：角色等级未满足要求。",
            "ordinary35_experience_required" or "ordinary36_experience_required" => "服务器本次首先报告：可用经验未满足要求。",
            "ordinary35_cash_required" or "ordinary36_cash_required" => "服务器本次首先报告：现金未满足要求。",
            "ordinary35_two_lessons_required" or "ordinary36_two_lessons_required" => "服务器本次首先报告：两课学习记录未满足要求。",
            "ordinary36_paid35_owner_required" => "服务器本次首先报告：罗汉拳2级及对应学习/现金记录前置未满足要求。",
            "ordinary_combat_cast_pending" or "active_cast_pending" => "服务器本次首先报告：存在尚未完成的动作或活动。",
            "" => "此快照未给出阻碍代码；能否付款仍以现有按钮及服务器核验为准。",
            _ => "服务器本次返回：" + code
        };
        return $"\n服务器快照条件：角色{level}级，经验{experience}、现金{cash}。\n" + reason +
            "\n此快照未提供余额；首个阻碍不等于全部缺项，不保证后续条件已满足。";
    }
}
