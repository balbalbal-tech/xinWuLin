using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileHeroLifePanel;
    private MobileBootstrapClient? _mobileHeroLifePanelOwner;
    private object? _mobileHeroLifePanelHero, _mobileHeroLifePanelDeath;
    private Button? _mobileHeroReviveButton, _mobileHeroLeaveButton;
    private bool _mobileHeroLifeHasLeave;
    private bool MobileHeroLifeOpen => Page == "adventure" && _section == "mobile-hero-life" && ModalOpen &&
        _mobileHeroLifePanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal void CloseMobileHeroLife()
    {
        if (MobileHeroLifeOpen) CloseModal();
        _mobileHeroLifePanel = null; _mobileHeroLifePanelOwner = null;
        _mobileHeroLifePanelHero = _mobileHeroLifePanelDeath = null; _mobileHeroReviveButton = _mobileHeroLeaveButton = null;
        _mobileHeroLifeHasLeave = false;
    }
    internal void ObserveMobileHeroLife(MobileBootstrapClient owner, MobileHeroLifeSnapshot life, bool canRequest, Func<bool> request, int? bladeReviveHp = null, Func<bool>? leave = null, bool canLeave = false)
    {
        if (Page != "adventure" || life.HeroCreation is null || life.DeathIdentity is null ||
            life.State is not (MobileHeroLifeState.Dead or MobileHeroLifeState.Reviving or MobileHeroLifeState.AwaitingHealth))
        { CloseMobileHeroLife(); return; }
        bool root = owner.EnableBladeRootCombat || owner.EnableBladeRootField || owner.EnableBladeRootEndurance;
        // The launch mode chooses wording only. The current accepted server
        // policy, projected by Business, supplies the recovery value and gate.
        bool policyKnown = !root || bladeReviveHp == MobileBladeEnemyCombatContract.ReviveHp;
        string health = root && policyKnown ? $"{bladeReviveHp}/{MobileBladeEnemyCombatContract.MaximumHp}" : "50/100";
        if (!MobileHeroLifeOpen || !ReferenceEquals(owner, _mobileHeroLifePanelOwner) ||
            !ReferenceEquals(life.HeroCreation, _mobileHeroLifePanelHero) || !ReferenceEquals(life.DeathIdentity, _mobileHeroLifePanelDeath) ||
            _mobileHeroLifeHasLeave != (leave is not null))
        {
            CloseMobileHeroLife();
            var panel = OpenRetainedPanel("LegacyRelifeForm", "mobile-hero-life", exclusiveTextureLifetime: true);
            _mobileHeroLifePanel = panel; _mobileHeroLifePanelOwner = owner;
            _mobileHeroLifePanelHero = life.HeroCreation; _mobileHeroLifePanelDeath = life.DeathIdentity;
            _mobileHeroLifeHasLeave = leave is not null;
            // Reuse the authored two-button layout for NEW revive/leave actions.
            // Its legacy cost labels do not enable rune spending or another revive mode.
            panel.SetVisible("$costReviveObj", _mobileHeroLifeHasLeave); panel.SetVisible("$defaultObj", !_mobileHeroLifeHasLeave);
            foreach (var (_, button) in panel.Buttons()) { button.Disabled = true; button.FocusMode = FocusModeEnum.None; }
            // The existing Default request remains the only revive action.
            string reviveControl = _mobileHeroLifeHasLeave ? "$cost_Btn" : "$relife_Btn";
            SourceCaption(panel, reviveControl, root ? "原地复活\n（NEW）" : "原地复活\n（练习）");
            object hero = life.HeroCreation, death = life.DeathIdentity;
            _mobileHeroReviveButton = panel.Bind(reviveControl, () =>
            {
                if (!MobileHeroLifeOpen || !ReferenceEquals(panel, _mobileHeroLifePanel) ||
                    !ReferenceEquals(owner, _mobileHeroLifePanelOwner) || !ReferenceEquals(hero, _mobileHeroLifePanelHero) ||
                    !ReferenceEquals(death, _mobileHeroLifePanelDeath) || _mobileHeroReviveButton is not { Disabled: false }) return;
                if (request() && _mobileHeroReviveButton is { } current) current.Disabled = true;
            }, "MobileHeroDefaultRevive") ?? throw new InvalidDataException("hero_life_original_default_button_missing");
            if (leave is not null)
            {
                SourceCaption(panel, "$noCost_Btn", "返回角色\n列表");
                _mobileHeroLeaveButton = panel.Bind("$noCost_Btn", () =>
                {
                    if (!MobileHeroLifeOpen || !ReferenceEquals(panel, _mobileHeroLifePanel) ||
                        !ReferenceEquals(owner, _mobileHeroLifePanelOwner) || !ReferenceEquals(hero, _mobileHeroLifePanelHero) ||
                        !ReferenceEquals(death, _mobileHeroLifePanelDeath) || _mobileHeroLeaveButton is not { Disabled: false } current) return;
                    // Block double clicks synchronously. Business rechecks the live owner
                    // and uses the existing real CharacterLeave retirement fence.
                    current.Disabled = true;
                    if (_mobileHeroReviveButton is { } pendingRevive) pendingRevive.Disabled = true;
                    leave();
                }, "MobileHeroLeaveCharacter") ?? throw new InvalidDataException("hero_life_original_second_button_missing");
            }
        }
        if (_mobileHeroLifePanel is not { } view || _mobileHeroReviveButton is not { } revive) return;
        revive.Disabled = !canRequest || !policyKnown || life.State != MobileHeroLifeState.Dead;
        if (_mobileHeroLeaveButton is { } exit)
        {
            exit.Disabled = !canLeave;
            exit.TooltipText = "返回角色列表后重新选择角色，核对服务器保存的状态。不会撤销服务器已处理的复活，也不会再次提交复活。Esc同样可返回。";
        }
        revive.TooltipText = root ? policyKnown ?
            $"NEW测试原地复活：服务器恢复{health}生命。内力、Gas、冷却及怪物状态保持；死亡前消耗不返还。等待真实生命85与复活172。Esc返回角色列表。" :
            "正在等待服务器确认当前角色的复活规则；不会自动复活。Esc返回角色列表。" :
            "NEW练习原地复活；服务器恢复50/100生命，内力和AP保持原值。等待真实172与生命85。Esc返回角色列表。";
        string status = life.State switch
        {
            MobileHeroLifeState.Dead => root ? policyKnown ? $"你已死亡。\nNEW原地复活：{health}生命。" :
                "你已死亡。\n正在等待服务器复活规则…" : "你已死亡。\nNEW原地复活练习：50/100生命。",
            MobileHeroLifeState.Reviving => "等待服务器确认，结果未确认。\n可返回角色列表核对。",
            MobileHeroLifeState.AwaitingHealth => "等待真实生命状态。\n可返回角色列表核对。",
            _ => "正在等待当前角色状态…"
        };
        // Keep the authored hint and button positions; no extra dialog or automatic retry.
        view.SetRichText("$hint", status + (root ? "\n内力、Gas及冷却不变。\nEsc返回角色列表。" : "\n内力/AP不变；Esc返回角色列表。"));
    }
}
