using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileCombatSkillPanel;
    private readonly List<Control> _mobileCombatSkillRows = [];
    private readonly Dictionary<Button, Action> _mobileCombatSkillClicks = [];
    private SourceScrollRegion? _mobileCombatSkillScroll;
    internal bool MobileCombatSkillsOpen => Page == "adventure" && ModalOpen && _section == "mobile-combat-skills" &&
        _mobileCombatSkillPanel is { } panel && GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion() && ReferenceEquals(panel, _sourcePanel);

    internal void CloseMobileCombatSkills()
    {
        if (MobileCombatSkillsOpen) CloseModal();
        _mobileCombatSkillPanel = null; _mobileCombatSkillRows.Clear(); _mobileCombatSkillClicks.Clear(); _mobileCombatSkillScroll = null;
    }
    internal bool ToggleMobileCombatSkills()
    {
        if (MobileCombatSkillsOpen) { CloseMobileCombatSkills(); return true; }
        if (Page != "adventure" || ModalOpen || !_mobileCombatShortcuts.Ready || _mobileCombatHudOwner is null) return false;
        var panel = OpenRetainedPanel("LegacySkillForm", "mobile-combat-skills", exclusiveTextureLifetime: true);
        _mobileCombatSkillPanel = panel; _mobileCombatSkillRows.Clear(); _mobileCombatSkillClicks.Clear();
        panel.SetLegacyLayerOffset(1500);
        foreach (var (_, button) in panel.Buttons()) button.Disabled = true;
        foreach (var close in panel.Objects("$closeBtn")) if (FirstButton(close) is { } button) button.Disabled = false;
        foreach (var page in new[] { "$jinJiePage?", "$miJiPage?", "$fuMiJiPage?", "$shengHuoPage?" }) panel.SetVisible(page, false);
        panel.SetVisible("$jiBenPage?", true);
        var basic = panel.Object("$jiBenPage?") ?? throw new InvalidDataException("mobile_combat_skill_page_missing");
        VisibleIn(basic, "$icon", false); VisibleIn(basic, "$Tips", false);
        panel.SetRichTextWithin(basic, "$info", "已确认学会且本连接支持的战斗技能。点击技能后选择快捷槽。\nNEW本会话换位；换角色、断线或重建场景后恢复默认。\n数字键1—6与鼠标图标使用同一绑定。生活技能仍使用F5。");
        var list = SourcePrefabView.ChildNamed(basic, "ItemsView") ?? throw new InvalidDataException("mobile_combat_skill_scroll_missing");
        _mobileCombatSkillScroll = panel.MakePanelScroll(list, "MobileCombatSkillsScroll") ?? throw new InvalidDataException("mobile_combat_skill_clip_missing");
        RenderMobileCombatSkillRows(); return true;
    }
    private bool MobileCombatSkillPanelCurrent(SourcePrefabView panel, object owner, long epoch) =>
        MobileCombatSkillsOpen && ReferenceEquals(_mobileCombatSkillPanel, panel) && ReferenceEquals(_mobileCombatHudOwner, owner) &&
        _mobileCombatShortcuts.Current(owner, epoch);
    private void BindMobileCombatSkillClick(Button button, Action action)
    {
        if (_mobileCombatSkillClicks.Remove(button, out var previous)) button.Pressed -= previous;
        _mobileCombatSkillClicks[button] = action; button.Pressed += action;
        button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
    }
    private void RenderMobileCombatSkillRows()
    {
        if (!MobileCombatSkillsOpen || _mobileCombatSkillPanel is not { } panel || _mobileCombatHudOwner is not { } owner) return;
        foreach (var old in _mobileCombatSkillRows)
        {
            foreach (var button in Tree(old).OfType<Button>()) _mobileCombatSkillClicks.Remove(button);
            old.GetParent()?.RemoveChild(old); old.QueueFree();
        }
        _mobileCombatSkillRows.Clear();
        var page = panel.Object("$jiBenPage?")!;
        var grid = SourcePrefabView.ChildNamed(page, "$skillGrid?") ?? throw new InvalidDataException("mobile_combat_skill_grid_missing");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_combat_skill_template_missing");
        template.Visible = false;
        var choice = SourcePrefabView.ChildNamed(page, "$SpellChoseForm?") ?? throw new InvalidDataException("mobile_combat_skill_choice_missing");
        choice.Visible = false;
        foreach (var close in Tree(choice).Where(c => c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() == "$CloseBtn"))
            if (FirstButton(close) is { } button)
            {
                button.SetMeta("combat_test_choice_close", true); button.Disabled = false;
                BindMobileCombatSkillClick(button, () => { if (MobileCombatSkillsOpen && ReferenceEquals(_mobileCombatSkillPanel, panel)) choice.Visible = false; });
            }
        long epoch = _mobileCombatShortcuts.Epoch; int rowIndex = 0; var cell = panel.GridCell(grid);
        foreach (var skill in MobileCombatShortcutBook.Skills.Where(s => _mobileCombatShortcuts.Learned(s.Id)))
        {
            var row = panel.CloneSubtree(template, grid); _mobileCombatSkillRows.Add(row); row.Visible = true;
            row.Position = template.Position + new Vector2(0, rowIndex++ * cell.Y);
            TextIn(row, "$skillName", skill.Name); TextIn(row, "$skillInfo", "1级 · 快捷" + (_mobileCombatShortcuts.SlotOf(skill.Id) + 1) + MobileCombatResourceSummary(skill.Id));
            SpriteIn(row, "$skillIcon", SourceIcons.Get(skill.Icon));
            foreach (var button in Tree(row).OfType<Button>())
            {
                button.Disabled = false; button.Name = "MobileLearnedSkill" + skill.Id;
                button.TooltipText = skill.Name + " · 已学1级；点击选择快捷槽，不会施放" + MobileCombatResourceDetail(skill.Id);
                BindMobileCombatSkillClick(button, () =>
                {
                    if (!MobileCombatSkillPanelCurrent(panel, owner, epoch) || !row.IsVisibleInTree() || !button.IsVisibleInTree()) return;
                    ShowMobileCombatSkillDestinations(panel, page, choice, owner, epoch, skill);
                });
            }
        }
        _mobileCombatSkillScroll?.RefreshBounds();
    }
    private void ShowMobileCombatSkillDestinations(SourcePrefabView panel, Control page, Control choice,
        object owner, long epoch, MobileCombatShortcutSkill skill)
    {
        VisibleIn(page, "$Tips", true);
        TextIn(page, "$SpellName", skill.Name); TextIn(page, "$SpellUseLevel", "已学1级");
        TextIn(page, "$UpdataNeed", "选择快捷槽，只交换本会话排列；关闭面板后施放");
        panel.SetRichTextWithin(page, "$SpellDesc", "施放仍由服务器判断目标、距离、资源与冷却。");
        panel.SetRichTextWithin(page, "$SpellDetail", "本次选择不会学习、升级、自动攻击或写入存档。" + MobileCombatResourceDetail(skill.Id));
        VisibleIn(page, "$SpellSkillTable", false); VisibleIn(page, "$NextDetail", false);
        choice.Visible = true;
        VisibleIn(choice, "$canUseSkillGrid?", false);
        var destinations = SourcePrefabView.ChildNamed(choice, "$equipSkillGrid?") ?? throw new InvalidDataException("mobile_combat_skill_destinations_missing");
        destinations.Visible = true;
        foreach (int hidden in new[] { 0, 7, 8, 9 }) VisibleIn(destinations, "BaseSkill" + hidden, false);
        for (int slot = 0; slot < 6; slot++)
        {
            int destination = slot;
            var cell = SourcePrefabView.ChildNamed(destinations, "BaseSkill" + (slot + 1)) ?? throw new InvalidDataException("mobile_combat_skill_destination_missing");
            cell.Visible = true;
            var current = MobileCombatShortcutBook.Skills.Single(s => s.Id == _mobileCombatShortcuts.Slots[destination]);
            SpriteIn(cell, "$Icon", _mobileCombatShortcuts.Learned(current.Id) ? SourceIcons.Get(current.Icon) : null);
            TextIn(cell, "$level", (destination + 1).ToString());
            foreach (var button in Tree(cell).OfType<Button>())
            {
                button.Name = "MobileCombatBindSlot" + (destination + 1); button.Disabled = false;
                button.TooltipText = "快捷" + (destination + 1) + "：" + (_mobileCombatShortcuts.Learned(current.Id) ? current.Name : "尚无已学技能") + "\n换为" + skill.Name;
                BindMobileCombatSkillClick(button, () =>
                {
                    if (!MobileCombatSkillPanelCurrent(panel, owner, epoch) || !choice.Visible || !button.IsVisibleInTree()) return;
                    if (!_mobileCombatShortcuts.Swap(owner, epoch, skill.Id, destination)) return;
                    RenderMobileCombatSkillRows(); FitMobileCombatHud();
                });
            }
        }
        FitCombatTestChoice(choice);
    }
    internal bool TryCastMobileCombatShortcut(int slot)
    {
        if (Page != "adventure" || ModalOpen || TextFocused || _mobileCombatHudOwner is null ||
            _mobileCombatShortcuts.Resolve(slot) is not { } skill || !_mobileCombatCastable.Contains(skill)) return false;
        MobileCombatCastRequested?.Invoke(skill); return true;
    }
}
