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
    bool RootEndurance = false, Jianxia2.Shared.MobileBladeTargetHealthPolicy? TargetHealthPolicy = null,
    Jianxia2.Shared.MobileDachengPassiveGrant? DachengPassive = null,
    long? CurrentHp = null, long? CurrentMaxHp = null, long? CurrentMaxMp = null,
    bool? TargetLocallyInRange = null,
    Jianxia2.Client.Networking.MobileBootstrap.MobileBladeCooldownSnapshot Cooldown = default,
    Jianxia2.Shared.MobileBladeGasState? Gas = null,
    bool GasSupplyKnown = false, bool CanRefillGas = false, bool GasRefillPending = false, string GasRefillError = "", bool RootEnduranceCamp = false, Jianxia2.Shared.MobileAggregatedQiView? AggregatedQi = null)
{
    internal const string LegacyNotice = "旧屠魔v1已由刀法动作演示v2替代，请使用BladeActionDemo入口和独立新档；旧存档保留且不会迁移。";
    internal static string NameOf(int displaySkillId) => displaySkillId switch
    { 1038 => "屠魔刀法", 11027 => "无怖刀法", 11036 => "斩魔刀法", 11037 => "燃木刀法", 11040 => "封魔刀法", 11041 => "无常刀法", 11038 => "达摩武经", 11069 => "罗汉拳", 11070 => "迦叶腿", 11072 => "韦陀拳", 11073 => "文殊出云腿", 11075 => "大须弥掌", 11046 => "伏虎气功", 11076 => "无影脚", 11058 => "因陀罗雷印破", 11926 => "阳炎刀", 11931 => "烈炀斩", 11063 => "梅花拳法", 11065 => "金刚怒目", 11802 => "穷途棍法", 11803 => "棍扫六合", 11049 => "明镜非台", 11793 => "霸王拳", 11798 => "六合拳法", 11806 => "驱蛇棍法", 11026 => "杨家破风枪", _ => "尚未选择刀法" };
    internal static string IconOf(int displaySkillId) => displaySkillId switch
    { 1038 => "UI_Skill:tu_mo_dao_fa", 11027 => "UI_Skill:wu_bu_dao_fa", 11036 => "UI_Skill:zhan_mo_dao_fa", 11037 => "UI_Skill:ran_mu_dao_fa", 11040 => "UI_Skill:feng_mo_gun_fa", 11041 => "UI_Skill:wu_chang_gun_fa", 11038 => "UI_Skill:da_mo_wu_jing", 11069 => "UI_Skill:luo_han_quan", 11070 => "UI_Skill:jia_ye_tui", 11072 => "UI_Skill:wei_tuo_quan", 11073 => "UI_Skill:wen_shu_chu_yun_tui", 11075 => "UI_Skill:da_xu_mi_zhang", 11046 => "UI_Skill:fu_hu_qi_gong", 11076 => "UI_Skill:wu_ying_jiao", 11058 => "UI_Skill:yin_tuo_luo_lei_yin_po", 11926 => "UI_Skill:yang_yan_dao", 11931 => "UI_Skill:lie_yang_zhan", 11063 => "UI_Skill:mei_hua_quan_fa", 11065 => "UI_Skill:jin_gang_nu_mu", 11802 => "UI_Skill:qiong_tu_gun_fa", 11803 => "UI_Skill:gun_sao_liu_he", 11049 => "UI_Skill:ming_jing_fei_tai", 11793 => "UI_Skill:ba_wang_quan", 11798 => "UI_Skill:liu_he_zhang_fa", 11806 => "UI_Skill:qu_she_gun_fa", 11026 => "UI_Skill:yang_jia_po_feng_qiang", _ => "" };
    internal Jianxia2.Shared.MobileBladeActionDefinition? Selected => SourceKnown ? Definitions.SingleOrDefault(d => d.DisplaySkillId == SelectedDisplaySkillId) : null;
    internal string Name => Selected is { } d ? NameOf(d.DisplaySkillId) : RootCombat ? "尚未选择技能" : NameOf(0);
    internal long? ManaCost => Selected?.ManaCost;
    internal bool RequirementKnown => RootCombat && SourceKnown && Jianxia2.Shared.MobileLuohanRootContract.IsRequirementValid(Selected);
    internal bool GasKnown => RootCombat && SourceKnown && Jianxia2.Shared.MobileLuohanRootContract.IsGasStateValid(Gas);
    internal string GasText => !RootCombat ? "" : GasKnown ? "当前Gas：" + Gas!.Current + "/" + Gas.Maximum + "（服务器记录，不自动补充）" : "当前Gas未知，等待服务器同步。";
    internal bool AggregatedQiKnown => RootCombat && SourceKnown && Jianxia2.Shared.MobileAggregatedQiRecoveryContract.IsViewValid(AggregatedQi);
    internal string AggregatedQiText => !AggregatedQiKnown ? "聚气状态待服务器同步。" : AggregatedQi!.Activated ? "当前聚气：" + AggregatedQi.Current + "/" + AggregatedQi.Capacity + "（NEW独立资源，无自动恢复）" : "聚气尚未激活；首次授权技能接受时NEW初始1，上限3，旧余额不重置。";
    internal bool ShowGasRefill => RootCombat && SourceKnown && GasSupplyKnown;
    internal bool GasRefillReady => ShowGasRefill && GasKnown && CurrentHp is > 0 &&
        Gas!.Current < Gas.Maximum && !Pending && !GasRefillPending && CanRefillGas;
    internal static string GasRefillServerReason(string? error) => error switch
    {
        null or "" => "",
        "blade_root_gas_supply_pending" => "补气仍在等待服务器确认，请勿重复提交。",
        "blade_root_gas_supply_full" => "服务器确认当前测试气已满。",
        "blade_root_gas_supply_stale" => "补气依据的状态已变化，请等当前资源同步后再操作。",
        _ => "补气尚未得到服务器确认，请核对当前状态；不会自动重试。"
    };
    internal string GasRefillReason => GasRefillPending ? "正在等待服务器确认补气；不会自动重试。" :
        !ShowGasRefill || !GasKnown ? "补气资格与测试气状态待服务器同步。" :
        CurrentHp is null or <= 0 ? "当前角色状态未就绪，暂不能补气。" :
        Pending ? "请等待当前操作结束后再补气。" :
        Gas!.Current >= Gas.Maximum ? "当前测试气已满。" :
        GasRefillError.Length > 0 ? GasRefillServerReason(GasRefillError) :
        !CanRefillGas ? "请停止移动，并等待施法、换装及状态同步结束。" :
        "只将测试气补至服务器上限；不恢复生命或内力，不重置冷却、怪物或随机状态。";
    internal string CostText => RootCombat ? !RequirementKnown ? "技能消耗待服务器确认" :
        Selected!.AggregatedQiCost is{} qi ? "消耗聚气" + qi.Amount : Selected!.Requirement!.CostKind == "gas" ? "消耗Gas" + Selected.Requirement.Amount : "消耗内力" + Selected.Requirement.Amount :
        Selected is { ManaCost: >= 0 } d ? "消耗内力" + d.ManaCost : "内力消耗待选择已确认刀法";
    internal bool ResourcesEnough => CurrentMp is >= 0 && (RootCombat ? RequirementKnown && GasKnown &&
        (Jianxia2.Shared.MobileAggregatedQiRecoveryContract.IsResourceDefinition(Selected!.DefinitionId) ? Jianxia2.Shared.MobileAggregatedQiRecoveryContract.HasResources(Selected,AggregatedQi) && CurrentMp >= Selected.ManaCost : Selected!.Requirement!.CostKind == "gas" ? Gas!.Current >= Selected.Requirement.Amount : CurrentMp >= Selected.Requirement.Amount) :
        Selected is { ManaCost: >= 0 } d && CurrentMp >= d.ManaCost);
    internal string WeaponRequirementText => !RootCombat ? "须装备本模式服务器确认的真实戒刀。" :
        !RequirementKnown ? "装备要求待选择服务器已确认的技能。" : Selected!.Requirement!.WeaponType switch
        {
            1001 => "须装备本档服务器确认的真实戒刀；按I卸下当前武器，再装备戒刀。",
            1005 => "须装备本档服务器确认的飞鱼手；按I卸下当前武器，再装备飞鱼手。",
            1010 => "须装备本档服务器确认的锡杖；按I卸下当前武器，再装备锡杖。",
            1009 => "须先向泉州野叟领取本档水火棍，再按I装备。",
            1006 => "须先向泉州野叟领取本档铁枪，再按I装备。",
            _ => "装备要求尚未确认，等待服务器同步。"
        };
    internal string MpText => CurrentMp is >= 0 ? "当前内力：" + CurrentMp.Value : "当前内力未知";
    internal bool EndurancePolicyKnown => RootEndurance && SourceKnown &&
        Jianxia2.Shared.MobileBladeRootEnduranceContract.IsTargetHealthValid(TargetHealthPolicy);
    internal bool EnduranceHealthCurrent => EndurancePolicyKnown && TargetKnown && TargetSelected &&
        TargetHealth is >= 0 && TargetMaximumHealth == TargetHealthPolicy!.MaxHp && TargetHealth <= TargetMaximumHealth;
    internal string EndurancePolicyText => EndurancePolicyKnown && TargetHealthPolicy is { } policy ?
        "服务器确认NEW测试基准" + policy.BaseHp + "×" + policy.Multiplier + "，最大生命" + policy.MaxHp + (RootEnduranceCamp ? "；营地目标使用此耐打策略，原野外模式不变。" : "；仅单个无赖目标，不改变野外29目标血量。") :
        "等待服务器确认耐打测试血量策略；不从当前生命推算倍率。";
    // Read-only fresh-grant confirmation. Resource values below are the actual
    // current hero82/85 projection, never the grant's predicted resource totals.
    internal bool DachengPassiveKnown => RootCombat && SourceKnown &&
        Jianxia2.Shared.MobileDachengPassiveContract.IsGrantValid(DachengPassive);
    private static string CurrentResourceText(string name, long? current, long? maximum) =>
        current is null || maximum is null ? name + "未知" :
        current < 0 || maximum <= 0 || current > maximum ? name + "状态异常：" + current + "/" + maximum :
        name + current + "/" + maximum;
    internal string HeroResourceText => RootCombat ? CurrentResourceText("生命", CurrentHp, CurrentMaxHp) +
        "；" + CurrentResourceText("内力", CurrentMp, CurrentMaxMp) : "";
    internal string DachengPassiveText => !RootCombat ? "" :
        (DachengPassiveKnown ? "大乘如来心法" + DachengPassive!.Level + "级：NEW授予已启用。" :
            "大乘如来心法：等待服务器授予确认。") + "\n" + HeroResourceText +
        (DachengPassiveKnown && (CurrentMaxHp != DachengPassive!.MaxHp || CurrentMaxMp != DachengPassive.MaxMp) ?
            "（上限待同步）" : "") + "\n" + GasText + "\n" + AggregatedQiText;
    // Snapshot is the Networking projection for the current selection. A local
    // countdown never authorizes a cast or substitutes for the accepted server state.
    internal bool CooldownKnown => RootCombat && SourceKnown && Selected is { Cooldown: { } policy } d &&
        Jianxia2.Shared.MobileBladeCooldownContract.IsPolicyValid(d.DefinitionId, policy) &&
        Cooldown.Known && Cooldown.DurationMs == policy.DurationMs && Cooldown.RemainingMs >= 0;
    internal bool CooldownReady => !RootCombat || CooldownKnown && Cooldown.ClockValid && Cooldown.RemainingMs == 0;
    internal static string CooldownSeconds(long milliseconds) => (Math.Ceiling(milliseconds / 100d) / 10d).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
    internal string CooldownText => !RootCombat ? "" : Selected is null ? "冷却待选择已确认技能。" :
        !CooldownKnown ? "冷却状态待服务器同步。" : !Cooldown.ClockValid ? "服务器冷却时钟待同步，暂不能施放。" :
        (Cooldown.RemainingMs > 0 ? "独立冷却：约剩" + CooldownSeconds(Cooldown.RemainingMs) + "秒" : "独立冷却已就绪") +
        "（NEW " + CooldownSeconds(Cooldown.DurationMs) + "秒）；施放仍由服务器确认。";
    internal bool Ready => !GasRefillPending && (!RootEndurance || EnduranceHealthCurrent) && SourceKnown && Selected is { ManaCost: >= 0 } && ResourcesEnough &&
        WeaponKnown && WeaponEligible && TargetKnown && TargetSelected && !Pending && TargetLocallyInRange == true && CooldownReady && CanSubmit;
    internal string PendingText => Pending && SourceKnown && Definitions.SingleOrDefault(d => d.DefinitionId == PendingDefinitionId) is { } held ?
        "服务器在途：" + NameOf(held.DisplaySkillId) + "；改选仅影响下一次提交。" : "已提交，等待服务器确认；不会自动重发。";
    internal string Reason => GasRefillPending ? GasRefillReason : Pending ? PendingText :
        RootEndurance && !EndurancePolicyKnown ? EndurancePolicyText :
        !SourceKnown ? (RootCombat ? "等待服务器确认当前单主根试验战斗目录。" : "等待服务器确认两项刀法演示配置。") :
        Selected is null ? (RootCombat ? "先按K，用1–6选择编辑槽并绑定本档服务器已确认的技能，再使用对应快捷键。" : "先按K明确选择屠魔或无怖，再使用快捷1。") :
        RootCombat && !RequirementKnown ? "技能装备与资源要求尚待服务器确认。" :
        ManaCost is null or < 0 ? "内力消耗未知，暂不能提交。" :
        !WeaponKnown ? "当前装备资格未知，等待服务器确认。" :
        !WeaponEligible ? (RootCombat ? WeaponRequirementText : "请装备本模式服务器确认的真实戒刀；旧外观戒刀不能用于此演示。") :
        !TargetKnown ? (RootCombat ? "当前目标记录未就绪。若仍在泉州，请关闭K，在系统菜单点“地图说明”，按原门户位置前往泉州府西8；到达后等待当前目标同步。" : "等待当前练习目标的服务器记录。") :
        !TargetSelected ? (RootEnduranceCamp ? "点击附近测试营地中已确认的活目标；切换目标不会自动攻击。" : RootField ? "点击场景中服务器已确认的当前活目标；切换目标不会自动攻击，不能对空处或自身提交。" : RootCombat ? "点击场景中的真实无赖28732选中目标；不能对空处或自身提交。" : "点击场景中的真实无赖28732选中目标；不能对空处或自身演示。") :
        RootEndurance && !EnduranceHealthCurrent ? "当前目标生命尚未与服务器耐打策略同步，请等待当前状态。" :
        CurrentMp is null or < 0 ? "当前内力未知，暂不能提交。" :
        RootCombat && !GasKnown ? GasText :
        RootCombat && Selected!.Requirement!.CostKind == "gas" && Gas!.Current < Selected.Requirement.Amount ? "当前Gas不足，需要" + Selected.Requirement.Amount + "；不会自动补充。" :
        RootCombat && Jianxia2.Shared.MobileAggregatedQiRecoveryContract.IsResourceDefinition(Selected!.DefinitionId) && !AggregatedQiKnown ? AggregatedQiText :
        Selected!.AggregatedQiCost is not null && !ResourcesEnough ? "当前聚气不足；阳炎刀或梅花拳法提交主击可积累，取消不退款。" :
        CurrentMp.Value < ManaCost.Value ? "当前内力不足，需要" + ManaCost.Value + "。" :
        TargetLocallyInRange == false ? "目标超出当前可施放范围，请手动走近并停止后再操作。" :
        RootCombat && (!CooldownKnown || !Cooldown.ClockValid || Cooldown.RemainingMs > 0) ? CooldownText :
        !CanSubmit ? (string.IsNullOrWhiteSpace(Status) ? "当前操作尚不可提交，请等待服务器状态。" : Status) :
        TargetLocallyInRange is null ? "当前位置与目标距离待同步，请停止移动后再操作。" :
        "已选中" + TargetName + (RootCombat ? "，对应快捷槽将提交一次" : "，快捷1将提交一次") + Name + ModeName + "。";
    // Never expose an arbitrary server/internal exception or filesystem path.
    internal static string ServerReason(string? error, string? status, string? code, bool rootCombat = false, bool rootField = false) => (error is { Length: > 0 } ? error : code is { Length: > 0 } ? code : status) switch
    {
        "blade_root_catalog18_requires_new_fresh_save" => "当前为旧目录存档，请使用菜单23–25对应的目录18独立新档；旧档保留，须用原版本读取，不会迁移。",
        "ready" => "当前尚不可提交，请确认已停止移动并等待服务器状态。",
        "pending" or "tumo_demo_pending" => "正在等待本次服务器确认；不会自动重发。",
        "weapon_required" or "tumo_weapon_required" or "tumo_demo_weapon_required" => rootCombat ? "请按所选技能要求装备本档服务器确认的戒刀、飞鱼手或锡杖。" : "请装备本模式服务器确认的真实戒刀。",
        "mp_insufficient" or "mana_insufficient" or "tumo_demo_mp_insufficient" => "当前内力不足。",
        "aggregated_qi_insufficient" => "当前聚气不足；阳炎刀合法主击（含未命中）可积累聚气。",
        "blade_root_gas_insufficient" => "当前Gas不足；请读取服务器状态，不会自动补充。",
        "blade_root_definition_weapon_required" => "当前装备不符合所选技能；请按I按技能要求手动换装。",
        "target_unknown" or "target_invalid" or "tumo_demo_target_unknown" => rootField ? "当前目标未知或已失效，请重新选择场景中已确认的活目标。" : "当前目标未知或已失效，请重新选择场景中的无赖。",
        "out_of_range" or "tumo_demo_out_of_range" => "目标超出服务器允许范围，请手动走近并停止后再操作。",
        "mobile_tumo_position_or_range" => "当前位置或目标距离尚未符合施放要求，请手动走近目标、停止后等待位置同步。",
        "moving" => "请先停止移动并等待位置同步，再施放技能。",
        "blade_root_cooldown" => "当前技能仍在冷却，请等待服务器确认后再施放。",
        "blade_root_clock_rollback" => "服务器冷却时钟待同步，暂不能施放。",
        "scope_changed" or "tumo_demo_scope_changed" => "地图或角色作用域已变化，等待当前服务器状态。",
        "mobile_tumo_cast_write_unconfirmed" => "本次施放的网络写入未确认，执行结果未知；不会自动重发，请等待服务器响应或重新连接核对。",
        "tumo_demo_waiting_for_completion" or "response_timeout" or "tumo_demo_response_timeout" => "操作结果未知，等待迟到响应；长时间未恢复请重新连接核对，勿重复提交。",
        null or "" => "当前操作尚不可提交，请读取服务器状态。",
        _ => rootCombat ? "服务器尚未确认本次单主根战斗资格，请重新读取状态核对。" : "服务器尚未确认本次演示资格，请重新读取状态核对。"
    };
    internal string ModeName => RootEnduranceCamp ? "耐打测试营地" : RootEndurance ? "单个耐打目标试验" : RootField ? "野外29人形怪单主根试验" : RootCombat ? "单主根试验战斗" : "动作演示";
    internal string OpenLabel => RootEndurance ? "耐打试验 K" : RootField ? "野外试验 K" : RootCombat ? "主根试验 K" : "动作演示 K";
    internal string ModeSummary => RootEnduranceCamp ? "NEW耐打测试营地；只对当前已确认目标操作，非原版刷怪配置。" : RootEndurance ? (EndurancePolicyKnown ? "NEW单个耐打目标×" + TargetHealthPolicy!.Multiplier + "；仅本档无赖，非原版血量。" : "NEW单个耐打目标试验；血量策略待服务器确认。") : RootField ? "NEW野外29人形怪单主根试验；仅当前已确认目标，原机制未完整。" : RootCombat ? "NEW单主根试验战斗；原机制未完整。" : "NEW刀法动作演示，无伤害。";
    internal string TargetHealthText => RootEndurance && !EndurancePolicyKnown ? "当前目标生命未知，等待服务器确认耐打策略。" :
        RootEndurance && TargetKnown && TargetSelected && !EnduranceHealthCurrent ? "当前目标：" + TargetName + "；生命未知，等待当前目标与耐打策略同步。" :
        !TargetKnown || !TargetSelected ? "当前目标未选中或已失效，生命未知。" :
        TargetHealth is >= 0 && TargetMaximumHealth is > 0 && TargetHealth <= TargetMaximumHealth ?
        "当前目标：" + TargetName + "；已确认生命：" + TargetHealth.Value + "/" + TargetMaximumHealth.Value + "。" :
        "当前目标：" + TargetName + "；生命未知，等待当前服务器状态。";
    // One short, selected-skill scope hint. Technical source differences belong
    // in the coverage document; this text does not grant any capability.
    internal string SupportText => RootCombat && Selected is not null ? CostText + "；" + SupportScopeText : SupportScopeText;
    private string SupportScopeText => Selected?.DisplaySkillId switch
    {
        1038 => "已接原动作与声音；原配置没有起手、施放和命中特效。",
        11027 => "已接原动作与声音；命中特效尚未接入。",
        11036 => "已接原动作、刀光与声音；施放及命中特效尚未接入。",
        11037 => "已接原动作与刀光；原施放声、施放和命中特效为空。",
        11040 => "已接原动作、刀光与声音；施放、命中特效的依赖未齐。",
        11041 => "已接原动作、刀光与声音；施放、命中特效未齐，击退与其他后续招式未接。",
        11038 => "已接原动作、刀光与声音；施放特效未齐，原命中特效为空。",
        11069 => "本模式仅一次主击；原动作、命中特效与声可用，定身及177/178后续未接。",
        11070 => "本模式仅一次主击；原动作、命中特效与声可用，定身及179/180后续未接。",
        11072 => "已接原动作、起手与命中特效、正伤音；施放特效别名、定身及182/183后续未接。",
        11073 => "仅一次主击；已接原动作、命中特效与正伤音，原起手和施放特效为空，定身及184/185未接。",
        11075 => "NEW直选主击；原动作与声可用，原起手和命中特效为空；施放特效、连招及186/187未接。",
        11046 => "仅一次主击；已接原动作与正伤音，原起手和施放特效为空；命中特效Shape19、195/196及飞行未接。",
        11076 => "NEW受限L1三击42/188/189；逐段权威结算；原动作声音；不含190/191替代及组合前置。",
        11058 => "NEW单次主击；原动作声音及起手4/6系统；施放特效及201后续未恢复。",
        11926 => "原配置有633毫秒吟唱动作；原Hit特效与音效为空。NEW单主根试验在施放点为正伤主击显示可调金环（临时效果）；主击提交含未命中聚气+1、上限3；2481与2465未恢复。",
        11931 when Jianxia2.Shared.MobileAggregatedQiRecoveryContract.ExecutionFamilyId(Selected.DefinitionId) == Jianxia2.Shared.MobileAggregatedQiRecoveryContract.LieyangDefinitionId => "本重建聚气成本见当前技能要求；原1056/1069双段。NEW第二段正伤且存活的追击靶28732移速85%持续3秒，不刷新；原概率、1070/1201及飞行未接。",
        11931 => "本重建聚气成本见当前技能要求；原1056/1069伤害双段与动作声音；NEW 333/599毫秒结算，首击致死跳过。缓速、1070/1201及飞行未接。",
        11065 => "本重建独立聚气成本见当前技能要求；原金刚动作，NEW Cleanup第3阶段866毫秒单NPC结算，非266毫秒出招点；无原命中声效。2380概率子招未接。",
        11063 => "NEW单NPC主击；显式世界五属性、真实拳套、1秒冷却；原动作命中特效声音；NEW主击提交触发2377聚气+1，不执行Recovery或原Wait3时序。",
        11798 => "NEW单NPC主击；真实拳套1005、显式五属性、源伤害X200、NEW2秒冷却；原完整动作与lhqfA/C声音。Go/Hit特效、眩晕、子239、弹道与群攻未执行。",
        11793 => "NEW单NPC主击；真实拳套normal-attack与显式五属性，源伤害X180，1秒冷却；原完整动作、Sphere一层命中与bwqC。双手Ready及三null-Sprite层禁用；未执行眩晕、子236、弹道与群攻。",
        11802 => "NEW单NPC主击；真实水火棍、显式五属性、1秒冷却；原动作和命中声，194无声。导弹69、2340/2341、扇形群攻与命中特效未恢复。",
        11803 => "NEW单NPC主击；真实水火棍、显式五属性、1秒冷却；原动作和命中声，194无声。NEW停步可取消，与原可移不可取消不同；群攻、596/2342与原Go特效未恢复。",
        11049 => "NEW单NPC主击；真实锡杖、显式五属性、2秒冷却；原动作与194原声，176无声。NEW停步可47取消/1.2米，与原可移不可取消/6米不同；群攻与603/2372未恢复。",
        11806 => "NEW单次主击；真实水火棍、2秒冷却；原动作声音，242/243派生及棍影未恢复。",
        11026 => "NEW单次主击；真实铁枪、4秒冷却；原动作声音，746及原三飞行段未恢复。",
        _ => "先选择服务器已确认的技能，查看当前可用内容。"
    };
    // Display only a current, exactly admitted continuation descriptor. Neither
    // the selected icon nor a remembered prior catalog authorizes a follow-up.
    internal bool DamoFollowupKnown => RootCombat && SourceKnown && Selected is { SourceSkillId:31, DisplaySkillId:11038 } d &&
        Jianxia2.Shared.MobileBladeRootCombatContract.IsDefinitionShapeValid(d) &&
        d.Followup == Jianxia2.Shared.MobileBladeRootCombatContract.DamoFollowup;
    internal bool WuchangFollowupKnown => RootCombat && SourceKnown && Selected is { SourceSkillId:28, DisplaySkillId:11041 } d &&
        Jianxia2.Shared.MobileBladeRootCombatContract.IsDefinitionShapeValid(d) &&
        d.Followup == Jianxia2.Shared.MobileBladeRootCombatContract.WuchangFollowup;
    internal string FollowupText => Selected is { DisplaySkillId:11041 } ? WuchangFollowupKnown ?
        "无常追加一次追击，耗蓝一次" + ManaCost + "；首击致死跳过。击退和其他后续招式未接。" :
        "无常追击尚待服务器确认；击退尚未接入。" :
        Selected is { DisplaySkillId:11038 } ? DamoFollowupKnown ?
        "达摩追加一次追击；首击致死则跳过，眩晕和其他后续招式未接。" :
        "达摩追击尚待服务器确认；尚无眩晕。" : "";
    internal string Details => RootCombat ?
        (RootEndurance ? (RootEnduranceCamp ? "NEW耐打测试营地；" : "NEW单个耐打目标试验；") + EndurancePolicyText :
            RootField ? "NEW野外29人形怪单主根试验；当前目标目录最多29条，并非29同时战斗或完整AI。" :
            "NEW单主根试验战斗；可能未命中，非完整原版平衡。" + (DamoFollowupKnown || WuchangFollowupKnown || Selected?.DisplaySkillId == 11931 ? "" : "不执行其他子技能链。")) + "\n" +
        CostText + "；" + MpText + "。\n" + CooldownText + "\n" + TargetHealthText + "\n" +
        (FollowupText.Length == 0 ? "" : FollowupText + "\n") + Reason :
        // Keep menu22's two-action, no-damage presentation separate.
        "NEW动作演示，不造成伤害。\n" + CostText + "；" + MpText + "。\n" +
        "须装备本模式确认的真实戒刀。原新手限制在本独立测试档中采用明确例外。\n" +
        (Selected is { } d ? "服务器配置：原技能" + d.SourceSkillId + " / 显示" + d.DisplaySkillId + "，" + d.Level + "级。\n" : "尚未选择已确认刀法。\n") +
        "只演示原动作与声音，不播放伤害、飞行或命中特效，不执行无怖子技能。\n" + Reason;
}
