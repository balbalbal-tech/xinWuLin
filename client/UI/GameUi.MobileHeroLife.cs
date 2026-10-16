using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileHeroLifePanel;
    private MobileBootstrapClient? _mobileHeroLifePanelOwner;
    private object? _mobileHeroLifePanelHero, _mobileHeroLifePanelDeath;
    private Button? _mobileHeroReviveButton;
    private bool MobileHeroLifeOpen => Page == "adventure" && _section == "mobile-hero-life" && ModalOpen &&
        _mobileHeroLifePanel is { } panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);
    internal void CloseMobileHeroLife()
    {
        if (MobileHeroLifeOpen) CloseModal();
        _mobileHeroLifePanel = null; _mobileHeroLifePanelOwner = null;
        _mobileHeroLifePanelHero = _mobileHeroLifePanelDeath = null; _mobileHeroReviveButton = null;
    }
    internal void ObserveMobileHeroLife(MobileBootstrapClient owner, MobileHeroLifeSnapshot life, bool canRequest, Func<bool> request)
    {
        if (Page != "adventure" || life.HeroCreation is null || life.DeathIdentity is null) return;
        if (!MobileHeroLifeOpen || !ReferenceEquals(owner, _mobileHeroLifePanelOwner) ||
            !ReferenceEquals(life.HeroCreation, _mobileHeroLifePanelHero) || !ReferenceEquals(life.DeathIdentity, _mobileHeroLifePanelDeath))
        {
            CloseMobileHeroLife();
            var panel = OpenRetainedPanel("LegacyRelifeForm", "mobile-hero-life", exclusiveTextureLifetime: true);
            _mobileHeroLifePanel = panel; _mobileHeroLifePanelOwner = owner;
            _mobileHeroLifePanelHero = life.HeroCreation; _mobileHeroLifePanelDeath = life.DeathIdentity;
            panel.SetVisible("$costReviveObj", false); panel.SetVisible("$defaultObj", true);
            foreach (var (_, button) in panel.Buttons()) { button.Disabled = true; button.FocusMode = FocusModeEnum.None; }
            // Original Default control, explicit NEW policy: no town transfer or rune charge.
            SourceCaption(panel, "$relife_Btn", "原地复活\n（练习）");
            object hero = life.HeroCreation, death = life.DeathIdentity;
            _mobileHeroReviveButton = panel.Bind("$relife_Btn", () =>
            {
                if (!MobileHeroLifeOpen || !ReferenceEquals(panel, _mobileHeroLifePanel) ||
                    !ReferenceEquals(owner, _mobileHeroLifePanelOwner) || !ReferenceEquals(hero, _mobileHeroLifePanelHero) ||
                    !ReferenceEquals(death, _mobileHeroLifePanelDeath) || _mobileHeroReviveButton is not { Disabled: false }) return;
                if (request() && _mobileHeroReviveButton is { } current) current.Disabled = true;
            }, "MobileHeroDefaultRevive") ?? throw new InvalidDataException("hero_life_original_default_button_missing");
            _mobileHeroReviveButton.TooltipText = "NEW练习原地复活；服务器恢复50/100生命，内力和AP保持原值。等待真实172与生命85。Esc返回角色列表。";
        }
        if (_mobileHeroLifePanel is not { } view || _mobileHeroReviveButton is not { } revive) return;
        revive.Disabled = !canRequest || life.State != MobileHeroLifeState.Dead;
        string status = life.State switch
        {
            MobileHeroLifeState.Dead => "你已死亡。\nNEW原地复活练习：50/100生命。",
            MobileHeroLifeState.Reviving => "已提交复活请求。\n正在等待服务器确认…",
            MobileHeroLifeState.AwaitingHealth => "已收到服务器复活消息。\n正在等待真实生命状态…",
            _ => "正在等待当前角色状态…"
        };
        // Fit the authored 516px hint region without moving the original button.
        view.SetRichText("$hint", status + "\n内力/AP不变；Esc返回角色列表。");
    }
}
