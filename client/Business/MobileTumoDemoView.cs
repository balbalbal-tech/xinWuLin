namespace Jianxia2.Client.Business;

// Presentation-only input. The business adapter must obtain SourceKnown,
// weapon eligibility and target eligibility from the current accepted server
// demo state. This type cannot grant a weapon, skill or MP and sends no packet.
internal sealed record MobileTumoDemoView(
    bool SourceKnown, long? ManaCost, long? CurrentMp,
    bool WeaponKnown, bool WeaponEligible,
    bool TargetKnown, bool TargetSelected, string TargetName,
    bool Pending, bool CanSubmit, string Status)
{
    internal const int SourceSkillId = 2359, DisplaySkillId = 1038;
    internal const string Name = "屠魔刀法", Icon = "UI_Skill:tu_mo_dao_fa";
    internal string CostText => SourceKnown && ManaCost is >= 0 ? "消耗内力" + ManaCost.Value : "内力消耗待服务器确认";
    internal string MpText => CurrentMp is >= 0 ? "当前内力：" + CurrentMp.Value : "当前内力未知";
    internal bool Ready => SourceKnown && ManaCost is >= 0 && CurrentMp is >= 0 && CurrentMp.Value >= ManaCost.Value &&
        WeaponKnown && WeaponEligible && TargetKnown && TargetSelected && !Pending && CanSubmit;
    internal string Reason => Pending ? "已提交，等待服务器确认；不会自动重发。" :
        !SourceKnown || ManaCost is null or < 0 ? "等待服务器确认本次演示配置。" :
        !WeaponKnown ? "当前装备资格未知，等待服务器确认。" :
        !WeaponEligible ? "请装备本模式服务器确认的真实戒刀；旧外观戒刀不能用于此演示。" :
        !TargetKnown ? "等待当前练习目标的服务器记录。" :
        !TargetSelected ? "点击场景中的真实无赖28732选中目标；不能对空处或自身演示。" :
        CurrentMp is null or < 0 ? "当前内力未知，暂不能提交。" :
        CurrentMp.Value < ManaCost.Value ? "当前内力不足，需要" + ManaCost.Value + "。" :
        !CanSubmit ? (string.IsNullOrWhiteSpace(Status) ? "当前操作尚不可提交，请等待服务器状态。" : Status) :
        "已选中" + TargetName + "，点击原快捷图标或按1提交一次动作演示。";
    // Never expose an arbitrary server/internal exception or filesystem path.
    internal static string ServerReason(string? error, string? status, string? code) => (error is { Length: > 0 } ? error : code is { Length: > 0 } ? code : status) switch
    {
        "ready" => "当前尚不可提交，请确认已停止移动并等待服务器状态。",
        "pending" or "tumo_demo_pending" => "正在等待本次服务器确认；不会自动重发。",
        "weapon_required" or "tumo_weapon_required" or "tumo_demo_weapon_required" => "请装备本模式服务器确认的真实戒刀。",
        "mp_insufficient" or "mana_insufficient" or "tumo_demo_mp_insufficient" => "当前内力不足。",
        "target_unknown" or "target_invalid" or "tumo_demo_target_unknown" => "当前目标未知或已失效，请重新选择场景中的无赖。",
        "out_of_range" or "tumo_demo_out_of_range" => "目标超出服务器允许范围，请手动走近并停止后再操作。",
        "scope_changed" or "tumo_demo_scope_changed" => "地图或角色作用域已变化，等待当前服务器状态。",
        "tumo_demo_waiting_for_completion" or "response_timeout" or "tumo_demo_response_timeout" => "操作结果未知，等待迟到响应；长时间未恢复请重新连接核对，勿重复提交。",
        null or "" => "当前操作尚不可提交，请读取服务器状态。",
        _ => "服务器尚未确认本次演示资格，请重新读取状态核对。"
    };
    internal string Details => "NEW动作演示，不造成伤害。\n" + CostText + "；" + MpText + "。\n" +
        "须装备本模式确认的真实戒刀。原新手限制在本独立测试档中采用明确例外。\n" +
        "原屠魔1038的Ready/Go/Hit/飞行特效配置为空，不替用斩魔11036的特效。\n" + Reason;
}
