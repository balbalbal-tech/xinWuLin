namespace Jianxia2.Client.Business;

// Presentation-only input. The business adapter must obtain SourceKnown,
// weapon eligibility and target eligibility from the current accepted server
// demo state. This type cannot grant a weapon, skill or MP and sends no packet.
internal sealed record MobileTumoDemoView(
    bool SourceKnown, IReadOnlyList<Jianxia2.Shared.MobileBladeActionDefinition> Definitions,
    int SelectedDisplaySkillId, string PendingDefinitionId, long? CurrentMp,
    bool WeaponKnown, bool WeaponEligible,
    bool TargetKnown, bool TargetSelected, string TargetName,
    bool Pending, bool CanSubmit, string Status,
    bool RootCombat = false, long? TargetHealth = null, long? TargetMaximumHealth = null, bool RootField = false,
    bool RootEndurance = false, Jianxia2.Shared.MobileBladeTargetHealthPolicy? TargetHealthPolicy = null)
{
    internal const string LegacyNotice = "旧屠魔v1已由刀法动作演示v2替代，请使用BladeActionDemo入口和独立新档；旧存档保留且不会迁移。";
    internal static string NameOf(int displaySkillId) => displaySkillId switch
    { 1038 => "屠魔刀法", 11027 => "无怖刀法", 11036 => "斩魔刀法", 11037 => "燃木刀法", 11040 => "封魔刀法", 11041 => "无常刀法", 11038 => "达摩武经", _ => "尚未选择刀法" };
    internal static string IconOf(int displaySkillId) => displaySkillId switch
    { 1038 => "UI_Skill:tu_mo_dao_fa", 11027 => "UI_Skill:wu_bu_dao_fa", 11036 => "UI_Skill:zhan_mo_dao_fa", 11037 => "UI_Skill:ran_mu_dao_fa", 11040 => "UI_Skill:feng_mo_gun_fa", 11041 => "UI_Skill:wu_chang_gun_fa", 11038 => "UI_Skill:da_mo_wu_jing", _ => "" };
    internal Jianxia2.Shared.MobileBladeActionDefinition? Selected => SourceKnown ? Definitions.SingleOrDefault(d => d.DisplaySkillId == SelectedDisplaySkillId) : null;
    internal string Name => Selected is { } d ? NameOf(d.DisplaySkillId) : NameOf(0);
    internal long? ManaCost => Selected?.ManaCost;
    internal string CostText => Selected is { ManaCost: >= 0 } d ? "消耗内力" + d.ManaCost : "内力消耗待选择已确认刀法";
    internal string MpText => CurrentMp is >= 0 ? "当前内力：" + CurrentMp.Value : "当前内力未知";
    internal bool EndurancePolicyKnown => RootEndurance && SourceKnown &&
        Jianxia2.Shared.MobileBladeRootEnduranceContract.IsTargetHealthValid(TargetHealthPolicy);
    internal bool EnduranceHealthCurrent => EndurancePolicyKnown && TargetKnown && TargetSelected &&
        TargetHealth is >= 0 && TargetMaximumHealth == TargetHealthPolicy!.MaxHp && TargetHealth <= TargetMaximumHealth;
    internal string EndurancePolicyText => EndurancePolicyKnown && TargetHealthPolicy is { } policy ?
        "服务器确认NEW测试基准" + policy.BaseHp + "×" + policy.Multiplier + "，最大生命" + policy.MaxHp + "；仅单个无赖目标，不改变野外29目标血量。" :
        "等待服务器确认耐打测试血量策略；不从当前生命推算倍率。";
    internal bool Ready => (!RootEndurance || EnduranceHealthCurrent) && SourceKnown && Selected is { ManaCost: >= 0 } d && CurrentMp is >= 0 && CurrentMp.Value >= d.ManaCost &&
        WeaponKnown && WeaponEligible && TargetKnown && TargetSelected && !Pending && CanSubmit;
    internal string PendingText => Pending && SourceKnown && Definitions.SingleOrDefault(d => d.DefinitionId == PendingDefinitionId) is { } held ?
        "服务器在途：" + NameOf(held.DisplaySkillId) + "；改选仅影响下一次提交。" : "已提交，等待服务器确认；不会自动重发。";
    internal string Reason => Pending ? PendingText :
        RootEndurance && !EndurancePolicyKnown ? EndurancePolicyText :
        !SourceKnown ? (RootCombat ? "等待服务器确认当前单主根试验战斗目录。" : "等待服务器确认两项刀法演示配置。") :
        Selected is null ? (RootCombat ? "先按K选择本档服务器已确认的刀法，再使用快捷1。" : "先按K明确选择屠魔或无怖，再使用快捷1。") :
        ManaCost is null or < 0 ? "内力消耗未知，暂不能提交。" :
        !WeaponKnown ? "当前装备资格未知，等待服务器确认。" :
        !WeaponEligible ? (RootCombat ? "请装备本模式服务器确认的真实戒刀；旧外观戒刀不能用于本模式。" : "请装备本模式服务器确认的真实戒刀；旧外观戒刀不能用于此演示。") :
        !TargetKnown ? (RootCombat ? "当前目标记录未就绪。若仍在泉州，请关闭K，在系统菜单点“地图说明”，按原门户位置前往泉州府西8；到达后等待当前目标同步。" : "等待当前练习目标的服务器记录。") :
        !TargetSelected ? (RootField ? "点击场景中服务器已确认的当前活目标；切换目标不会自动攻击，不能对空处或自身提交。" : RootCombat ? "点击场景中的真实无赖28732选中目标；不能对空处或自身提交。" : "点击场景中的真实无赖28732选中目标；不能对空处或自身演示。") :
        RootEndurance && !EnduranceHealthCurrent ? "当前目标生命尚未与服务器耐打策略同步，请等待当前状态。" :
        CurrentMp is null or < 0 ? "当前内力未知，暂不能提交。" :
        CurrentMp.Value < ManaCost.Value ? "当前内力不足，需要" + ManaCost.Value + "。" :
        !CanSubmit ? (string.IsNullOrWhiteSpace(Status) ? "当前操作尚不可提交，请等待服务器状态。" : Status) :
        "已选中" + TargetName + "，快捷1将提交一次" + Name + ModeName + "。";
    // Never expose an arbitrary server/internal exception or filesystem path.
    internal static string ServerReason(string? error, string? status, string? code, bool rootCombat = false, bool rootField = false) => (error is { Length: > 0 } ? error : code is { Length: > 0 } ? code : status) switch
    {
        "blade_root_catalog8_requires_new_fresh_save" => "当前为旧目录存档，请使用菜单23–25对应的目录8独立新档；旧档保留，须用原版本读取，不会迁移。",
        "ready" => "当前尚不可提交，请确认已停止移动并等待服务器状态。",
        "pending" or "tumo_demo_pending" => "正在等待本次服务器确认；不会自动重发。",
        "weapon_required" or "tumo_weapon_required" or "tumo_demo_weapon_required" => "请装备本模式服务器确认的真实戒刀。",
        "mp_insufficient" or "mana_insufficient" or "tumo_demo_mp_insufficient" => "当前内力不足。",
        "target_unknown" or "target_invalid" or "tumo_demo_target_unknown" => rootField ? "当前目标未知或已失效，请重新选择场景中已确认的活目标。" : "当前目标未知或已失效，请重新选择场景中的无赖。",
        "out_of_range" or "tumo_demo_out_of_range" => "目标超出服务器允许范围，请手动走近并停止后再操作。",
        "scope_changed" or "tumo_demo_scope_changed" => "地图或角色作用域已变化，等待当前服务器状态。",
        "tumo_demo_waiting_for_completion" or "response_timeout" or "tumo_demo_response_timeout" => "操作结果未知，等待迟到响应；长时间未恢复请重新连接核对，勿重复提交。",
        null or "" => "当前操作尚不可提交，请读取服务器状态。",
        _ => rootCombat ? "服务器尚未确认本次单主根战斗资格，请重新读取状态核对。" : "服务器尚未确认本次演示资格，请重新读取状态核对。"
    };
    internal string ModeName => RootEndurance ? "单个耐打目标试验" : RootField ? "野外29人形怪单主根试验" : RootCombat ? "单主根试验战斗" : "动作演示";
    internal string OpenLabel => RootEndurance ? "耐打试验 K" : RootField ? "野外试验 K" : RootCombat ? "主根试验 K" : "动作演示 K";
    internal string ModeSummary => RootEndurance ? (EndurancePolicyKnown ? "NEW单个耐打目标×" + TargetHealthPolicy!.Multiplier + "；仅本档无赖，非原版血量。" : "NEW单个耐打目标试验；血量策略待服务器确认。") : RootField ? "NEW野外29人形怪单主根试验；仅当前已确认目标，原机制未完整。" : RootCombat ? "NEW单主根试验战斗；原机制未完整。" : "NEW刀法动作演示，无伤害。";
    internal string TargetHealthText => RootEndurance && !EndurancePolicyKnown ? "当前目标生命未知，等待服务器确认耐打策略。" :
        RootEndurance && TargetKnown && TargetSelected && !EnduranceHealthCurrent ? "当前目标：" + TargetName + "；生命未知，等待当前目标与耐打策略同步。" :
        !TargetKnown || !TargetSelected ? "当前目标未选中或已失效，生命未知。" :
        TargetHealth is >= 0 && TargetMaximumHealth is > 0 && TargetHealth <= TargetMaximumHealth ?
        "当前目标：" + TargetName + "；已确认生命：" + TargetHealth.Value + "/" + TargetMaximumHealth.Value + "。" :
        "当前目标：" + TargetName + "；生命未知，等待当前服务器状态。";
    internal string Details => (RootEndurance ? "NEW单个耐打目标试验；" + EndurancePolicyText + "\n" : RootField ? "NEW野外29人形怪单主根试验；当前目标目录最多29条，并非29同时战斗或完整AI。\n" : RootCombat ? "NEW单主根试验战斗；原机制未完整。\n" : "NEW动作演示，不造成伤害。\n") + CostText + "；" + MpText + "。\n" +
        "须装备本模式确认的真实戒刀。原新手限制在本独立测试档中采用明确例外。\n" +
        (Selected is { } d ? "服务器配置：原技能" + d.SourceSkillId + " / 显示" + d.DisplaySkillId + "，" + d.Level + "级。\n" : "尚未选择已确认刀法。\n") +
        (Selected is { DisplaySkillId: 11037 } ? "燃木原Channel声音、Go/Hit为空；未接missile与子技能链。\n" : "") +
        (Selected is { DisplaySkillId: 11040 } ? "封魔原Go地址与Hit依赖未闭；不补造命中特效，未接missile与子技能链。\n" : "") +
        (Selected is { DisplaySkillId: 11041 } ? "无常原UseAR0/TargetType1；本档采用NEW单个已确认敌人命中试验。未执行击退、Next1910、子168或missile58；Go/Hit网格身份未闭。\n" : "") +
        (Selected is { DisplaySkillId: 11038 } ? "达摩武经仅第一主根试验；原Go未闭、Hit为空。未执行Next172多段伤害与眩晕、子173/174或missile59；当前真刀资格为服务器确认的NEW唯一实例准入，非原学技。\n" : "") +
        (RootCombat ? "采用本模式NEW测试规则；可能未命中，不执行子技能链，非完整原版平衡。\n" + TargetHealthText + "\n" :
        "只演示原动作与声音，不播放伤害、飞行或命中特效，不执行无怖子技能。\n") + Reason;
}
