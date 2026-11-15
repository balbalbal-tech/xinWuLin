using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action? OrdinaryGrowthUpgradeRequested;
    private OrdinaryGrowthState? _ordinaryGrowthHudState;
    private Button? _ordinaryGrowthUpgrade;
    private SourcePrefabView? _ordinaryGrowthBag;
    private Button? _ordinaryGrowthBagUpgrade;
    private bool _ordinaryGrowthBusy, _ordinaryGrowthFresh;
    private long _ordinaryGrowthUiActorRevision, _ordinaryGrowthUiPlayerRevision, _ordinaryGrowthUiExperience;
    private int _ordinaryGrowthUiLevel;
    private string _ordinaryGrowthNotice = "正在同步升级条件";
    public string OrdinaryGrowthText { get; private set; } = "";
    public bool OrdinaryGrowthCanUpgrade { get; private set; }
    private void BindOrdinaryGrowthHud()
    {
        if (_adventureHud is null || WantedEnvelopeProbeOnly) return;
        // Bind the actual recovered MainWindow control and its original image.
        _adventureHud.SetVisible("$Manuallevelup", true);
        _ordinaryGrowthUpgrade = _adventureHud.Bind("$Manuallevelup", () =>
        {
            if (OrdinaryGrowthCanUpgrade) OrdinaryGrowthUpgradeRequested?.Invoke();
        }, "OrdinaryManualLevelUp");
        RefreshOrdinaryGrowthHud();
    }
    public void ShowOrdinaryGrowth(OrdinaryGrowthState? state, bool busy, bool fresh, string notice)
    {
        _ordinaryGrowthHudState = state; _ordinaryGrowthBusy = busy; _ordinaryGrowthFresh = fresh;
        if (state is null) { _ordinaryGrowthUiActorRevision = _ordinaryGrowthUiPlayerRevision = _ordinaryGrowthUiExperience = 0; _ordinaryGrowthUiLevel = 0; }
        else
        {
            if (state.ActorRevision >= _ordinaryGrowthUiActorRevision) { _ordinaryGrowthUiActorRevision = state.ActorRevision; _ordinaryGrowthUiLevel = state.Level; }
            if (state.PlayerRevision >= _ordinaryGrowthUiPlayerRevision) { _ordinaryGrowthUiPlayerRevision = state.PlayerRevision; _ordinaryGrowthUiExperience = state.Experience; }
        }
        _ordinaryGrowthNotice = notice; RefreshOrdinaryGrowthHud();
    }
    private void BindOrdinaryGrowthBag(SourcePrefabView panel, StarterStoryState inventory)
    {
        _ordinaryGrowthBag = panel;
        panel.SetVisible("$ManuallevelupBtn", true);
        _ordinaryGrowthBagUpgrade = panel.Bind("$ManuallevelupBtn", () =>
        { if (OrdinaryGrowthCanUpgrade && !_starterBusy) OrdinaryGrowthUpgradeRequested?.Invoke(); }, "OrdinaryBagLevelUp");
        // NEW ordinary-only projection in two inactive source display rows.
        // Original 战力/魅力 semantics remain unimplemented; geometry/assets stay intact.
        panel.SetVisible("fighting", false); panel.SetVisible("charm", false);
        panel.SetVisible("$FightingBtn", false); panel.SetVisible("$CharmBtn", false);
        panel.SetText("$FittingLabel", inventory.Level.ToString());
        RefreshOrdinaryGrowthHud();
    }
    private void RefreshOrdinaryGrowthHud()
    {
        var state = _ordinaryGrowthHudState;
        OrdinaryGrowthCanUpgrade = !_ordinaryGrowthBusy && !_starterBusy && _ordinaryGrowthFresh && state is { CanUpgrade: true, PendingTimer: false };
        string condition = _ordinaryGrowthBusy ? "等待服务器确认…" : !_ordinaryGrowthFresh ? "正在同步升级条件…" :
            state is { PendingTimer: true } ? "升级计时中…" : state is { CanUpgrade: true } ? "点击箭头升级" : OrdinaryGrowthCondition(state?.Code ?? "");
        string costText = !_ordinaryGrowthFresh ? "同步中" : state?.NextCost?.ToString() ?? "已达上限";
        string potentialText = state is not null && state.ActorRevision >= _ordinaryGrowthUiActorRevision ? state.Potential.ToString() : "同步中";
        OrdinaryGrowthText = state is null ? condition : $"等级 {_ordinaryGrowthUiLevel} · 潜能 {potentialText}\n经验 {_ordinaryGrowthUiExperience} · 升级所需 {costText}\n{condition}";
        if (_ordinaryGrowthNotice.Length > 0 && _ordinaryGrowthNotice != condition) OrdinaryGrowthText += "\n" + _ordinaryGrowthNotice;
        if (_ordinaryGrowthUpgrade is not null && GodotObject.IsInstanceValid(_ordinaryGrowthUpgrade))
        {
            _ordinaryGrowthUpgrade.Disabled = !OrdinaryGrowthCanUpgrade;
            _ordinaryGrowthUpgrade.TooltipText = OrdinaryGrowthText;
            if (_adventureHud?.Component<SourcePrefabImage>("$Manuallevelup") is { } upgradeArt)
                upgradeArt.Modulate = OrdinaryGrowthCanUpgrade ? Colors.White : new Color(.45f, .45f, .45f, .85f);
        }
        if (_section == "starter-inventory" && _ordinaryGrowthBag is { } bag && GodotObject.IsInstanceValid(bag))
        {
            bool mapped = state is { Level: >= 1 and <= OrdinaryGrowthWire.ExtendedMaximumLevel } && state.Code is not ("ordinary_growth_profile_unsupported" or "ordinary_growth_history_unknown");
            bag.SetVisible("fighting", mapped); bag.SetVisible("charm", mapped);
            bag.SetText("fighting", mapped ? "等级" : "战力："); bag.SetText("charm", mapped ? "潜能" : "魅力：");
            if (state is not null)
            {
                bag.SetText("$FittingLabel", _ordinaryGrowthUiLevel.ToString()); bag.SetText("$CharmLabel", potentialText);
                bag.SetText("$PresentExpLabel", _ordinaryGrowthUiExperience.ToString()); bag.SetText("$NeedExpLabel", costText);
            }
            if (_ordinaryGrowthBagUpgrade is not null && GodotObject.IsInstanceValid(_ordinaryGrowthBagUpgrade))
            { _ordinaryGrowthBagUpgrade.Disabled = !OrdinaryGrowthCanUpgrade; _ordinaryGrowthBagUpgrade.TooltipText = OrdinaryGrowthText; }
        }
        if (Page != "adventure" || WantedEnvelopeProbeOnly || _adventureHud is null) return;
        if (_adventureHud.Object("$Manuallevelup") is { } root)
        { root.TooltipText = OrdinaryGrowthText; root.MouseFilter = MouseFilterEnum.Pass; }
        if (state is not null)
        {
            _adventureHud.SetText("$HeroLevel", _ordinaryGrowthUiLevel.ToString());
            _adventureHud.SetText("$lblexp", _ordinaryGrowthUiExperience.ToString());
            _adventureHud.SetFill("$expSlider/Foreground", _ordinaryGrowthFresh && state.NextCost is > 0 ? _ordinaryGrowthUiExperience / (double)state.NextCost.Value : 0);
        }
        foreach (string name in new[] { "$HeroLevel", "$lblexp", "$expSlider" })
            if (_adventureHud.Object(name) is { } control) { control.TooltipText = OrdinaryGrowthText; control.MouseFilter = MouseFilterEnum.Pass; }
        if (_adventureHud.Component<Label>("$lblexp") is { } experience)
        { experience.TooltipText = OrdinaryGrowthText; experience.MouseFilter = MouseFilterEnum.Pass; }
    }
    private int OrdinaryGrowthDisplayedLevel(BusinessActorState actor)
    {
        if (actor.Revision >= _ordinaryGrowthUiActorRevision) { _ordinaryGrowthUiActorRevision = actor.Revision; _ordinaryGrowthUiLevel = actor.Level; }
        return _ordinaryGrowthUiLevel;
    }
    private long OrdinaryGrowthDisplayedExperience(AdventurePlayerSummary player)
    {
        if (player.Revision >= _ordinaryGrowthUiPlayerRevision) { _ordinaryGrowthUiPlayerRevision = player.Revision; _ordinaryGrowthUiExperience = player.Experience; }
        return _ordinaryGrowthUiExperience;
    }
    private void ResetOrdinaryGrowthHud()
    {
        _ordinaryGrowthHudState = null; _ordinaryGrowthUpgrade = _ordinaryGrowthBagUpgrade = null; _ordinaryGrowthBag = null; _ordinaryGrowthBusy = _ordinaryGrowthFresh = false;
        _ordinaryGrowthNotice = "正在同步升级条件"; OrdinaryGrowthText = ""; OrdinaryGrowthCanUpgrade = false;
        _ordinaryGrowthUiActorRevision = _ordinaryGrowthUiPlayerRevision = _ordinaryGrowthUiExperience = 0; _ordinaryGrowthUiLevel = 0;
    }
    private static string OrdinaryGrowthCondition(string code) => code switch
    {
        "ordinary_growth_experience_insufficient" => "经验不足",
        "ordinary_growth_level_cap" => "已达开放等级上限",
        "ordinary_growth_progression_required" => "继续升到13级前，请先完成现有入门流程；不会自动入派或授予技能。",
        "ordinary_growth_profile_unsupported" or "ordinary_growth_history_unknown" => "当前角色暂不支持普通升级",
        "ordinary_growth_save_pending" => "保存待确认",
        "ordinary_growth_movement_active" or "adventure_movement_active" => "请先停止行走",
        "ordinary_growth_actor_unavailable" => "当前状态无法升级",
        _ => "升级条件待确认"
    };
}
