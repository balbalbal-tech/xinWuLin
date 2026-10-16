using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileLifePanel, _mobileLifeHud;
    internal void BindMobileLifeSkillJournalHud()
    {
        if (_adventureHud is not {} hud || ReferenceEquals(hud, _mobileLifeHud)) return;
        _mobileLifeHud = hud;
        if (hud.Bind("$skillFormBtn", () => OrdinarySkillsOpenRequested?.Invoke(), "MobileLifeSkillJournalOpen") is {} button)
        { button.Disabled = false; button.TooltipText = "生活技能 · F5"; }
    }
    private string _mobileLifeSignature = "";
    internal string MobileLifeSkillJournalText { get; private set; } = "";
    internal bool MobileLifeSkillJournalOpen => _section == "mobile-life-skills" && ModalOpen &&
        _mobileLifePanel is {} panel && GodotObject.IsInstanceValid(panel) && ReferenceEquals(panel, _sourcePanel);

    internal void OpenMobileLifeSkillJournal(MobileLifeSkillSnapshot snapshot)
    {
        if (Page != "adventure" || ModalOpen && !MobileLifeSkillJournalOpen) return;
        var p = OpenRetainedPanel("LegacySkillForm", "mobile-life-skills");
        _mobileLifePanel = p; _mobileLifeSignature = "";
        p.SetLegacyLayerOffset(1500);
        foreach (var (_, button) in p.Buttons()) button.Disabled = true;
        foreach (string page in new[] { "$jiBenPage?", "$jinJiePage?", "$miJiPage?", "$fuMiJiPage?" }) p.SetVisible(page, false);
        p.SetVisible("$shengHuoPage?", true);
        p.SetVisible("$ShengHuoFuskillPage?", true);
        foreach (string name in new[] { "$SkiiShengcanPage?", "$SkiiCaijiPage?", "$caijiDashi?", "$shengchanDashi?", "$lastBtn", "$nextBtn" }) p.SetVisible(name, false);
        // No ordinary-crafting initialization: a mobile empty response must not create a family/recipe row.
        if (p.Object("$fuSkillGrid?") is {} grid && p.GridTemplate(grid) is {} template) template.Visible = false;
        foreach (var close in p.Objects("$closeBtn")) if (FirstButton(close) is {} button) button.Disabled = false;
        UpdateMobileLifeSkillJournal(snapshot);
    }
    internal void UpdateMobileLifeSkillJournal(MobileLifeSkillSnapshot snapshot)
    {
        if (!MobileLifeSkillJournalOpen || _mobileLifePanel is not {} p) return;
        string text = snapshot.State switch
        {
            MobileLifeSkillLoadState.Loading => "正在同步生活技能…",
            MobileLifeSkillLoadState.Loaded when snapshot.Records.Count == 0 => "尚未学习生活技能",
            MobileLifeSkillLoadState.Loaded => "生活技能来源待核实",
            MobileLifeSkillLoadState.Error => "生活技能加载失败，请关闭后重试",
            _ => "生活技能尚未加载"
        };
        string signature = $"{snapshot.State}:{snapshot.Records.Count}:{snapshot.Error}:{text}";
        if (_mobileLifeSignature == signature) return;
        _mobileLifeSignature = signature; MobileLifeSkillJournalText = text;
        if (p.Object("$ShengHuoFuskillPage?") is not {} details) return;
        SetLifeSkillDetailTitle(details, text);
        if (SourcePrefabView.ChildComponent<Label>(details, "$titleName") is {} label)
        {
            string heading = snapshot.State switch
            {
                MobileLifeSkillLoadState.Loaded when snapshot.Records.Count == 0 => "未学习",
                MobileLifeSkillLoadState.Loaded => "待核实",
                MobileLifeSkillLoadState.Error => "加载失败",
                MobileLifeSkillLoadState.Loading => "同步中",
                _ => "未加载"
            };
            SourcePrefabView.SetSourceText(label, heading); label.TooltipText = text;
        }
    }
    internal void CloseMobileLifeSkillJournal()
    {
        if (MobileLifeSkillJournalOpen) CloseModal();
        _mobileLifePanel = null; _mobileLifeSignature = ""; MobileLifeSkillJournalText = "";
    }
}
