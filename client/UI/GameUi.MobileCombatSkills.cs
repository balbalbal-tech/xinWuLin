using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileCombatSkillPanel;
    private int? _mobileCombatSkillDetailId;
    private const int MobileCombatSkillRowCapacity = 6;
    private readonly List<Control> _mobileCombatSkillRows = [];
    private readonly Dictionary<int, Control> _mobileCombatSkillRowPool = [];
    private long _mobileCombatSkillRowsRevision;
    private readonly Dictionary<Button, Action> _mobileCombatSkillClicks = [];
    private SourceScrollRegion? _mobileCombatSkillScroll, _mobileCombatSkillStatusScroll;
    internal bool MobileCombatSkillsOpen => Page == "adventure" && ModalOpen && _section == "mobile-combat-skills" &&
        _mobileCombatSkillPanel is { } panel && GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion() && ReferenceEquals(panel, _sourcePanel);

    internal void CloseMobileCombatSkills()
    {
        try { if (MobileCombatSkillsOpen) CloseModal(); }
        finally { ClearMobileCombatSkillPanelState(); }
    }
    private void ClearMobileCombatSkillPanelState()
    {
        ++_mobileCombatSkillRowsRevision;
        _mobileCombatSkillPanel = null; _mobileCombatSkillDetailId = null;
        _mobileCombatSkillRows.Clear(); _mobileCombatSkillRowPool.Clear(); _mobileCombatSkillClicks.Clear();
        _mobileCombatSkillScroll = null; _mobileCombatSkillStatusScroll = null;
    }
    internal bool ToggleMobileCombatSkills()
    {
        if (MobileCombatSkillsOpen) { CloseMobileCombatSkills(); return true; }
        if (Page != "adventure" || ModalOpen || !_mobileCombatShortcuts.Ready || _mobileCombatHudOwner is null) return false;
        var panel = OpenRetainedPanel("LegacySkillForm", "mobile-combat-skills", exclusiveTextureLifetime: true);
        ClearMobileCombatSkillPanelState(); _mobileCombatSkillPanel = panel;
        panel.TreeExiting += () =>
        {
            // Generic CloseModal also destroys this view. A late old view must
            // never clear the pool belonging to a newly opened panel.
            if (ReferenceEquals(_mobileCombatSkillPanel, panel)) ClearMobileCombatSkillPanelState();
        };
        panel.SetLegacyLayerOffset(1500);
        foreach (var (_, button) in panel.Buttons()) button.Disabled = true;
        foreach (var close in panel.Objects("$closeBtn")) if (FirstButton(close) is { } button) button.Disabled = false;
        foreach (var page in new[] { "$jinJiePage?", "$miJiPage?", "$fuMiJiPage?", "$shengHuoPage?" }) panel.SetVisible(page, false);
        panel.SetVisible("$jiBenPage?", true);
        var basic = panel.Object("$jiBenPage?") ?? throw new InvalidDataException("mobile_combat_skill_page_missing");
        VisibleIn(basic, "$icon", false); VisibleIn(basic, "$Tips", false);
        var status = panel.SetRichTextWithin(basic, "$info", MobileCombatSkillsStatusText) ?? throw new InvalidDataException("mobile_combat_skill_status_missing");
        var list = SourcePrefabView.ChildNamed(basic, "ItemsView") ?? throw new InvalidDataException("mobile_combat_skill_scroll_missing");
        _mobileCombatSkillScroll = panel.MakePanelScroll(list, "MobileCombatSkillsScroll") ?? throw new InvalidDataException("mobile_combat_skill_clip_missing");
        BindMobileCombatSkillScrollCancellation(panel, _mobileCombatSkillScroll);
        // Keep the original status origin, width and font. Its NEW long text
        // scrolls inside the existing space above the authored item-list clip.
        var statusOwner = (Control)status.GetParent();
        var statusHost = (Control)statusOwner.GetParent();
        var statusBounds = SourcePrefabView.BoundsIn(status, statusHost);
        float listTop = (statusHost.GetGlobalTransform().AffineInverse() * _mobileCombatSkillScroll.GetGlobalTransform()).Origin.Y;
        var statusRect = new Rect2(statusBounds.Position, new Vector2(statusBounds.Size.X, listTop - statusBounds.Position.Y));
        if (statusRect.Size.Y <= 0) throw new InvalidDataException("mobile_combat_skill_status_bounds");
        _mobileCombatSkillStatusScroll = panel.MakeScroll(statusHost, statusRect, statusOwner, "MobileCombatSkillStatusScroll");
        RefreshMobileCombatSkillStatusBounds();
        BindMobileCombatSkillSlider(panel, basic, list, _mobileCombatSkillScroll);
        RenderMobileCombatSkillRows(); return true;
    }
    private void BindMobileCombatSkillScrollCancellation(SourcePrefabView panel, SourceScrollRegion scroll)
    {
        float previousOffset = scroll.Offset;
        void Changed()
        {
            float offset = scroll.Offset;
            bool moved = offset != previousOffset;
            previousOffset = offset;
            if (!moved || !MobileCombatSkillsOpen || !ReferenceEquals(_mobileCombatSkillPanel, panel) ||
                !ReferenceEquals(_mobileCombatSkillScroll, scroll)) return;
            // NEW desktop guard: any real list movement retires the held row's
            // native click attempt. Bounds refreshes at the same offset retain it.
            foreach (var row in _mobileCombatSkillRows)
                foreach (var button in Tree(row).OfType<Button>())
                    if (button.ButtonPressed) button.Notification((int)Control.NotificationScrollBegin);
        }
        scroll.Changed += Changed;
        scroll.TreeExiting += () => scroll.Changed -= Changed;
    }
    private void RefreshMobileCombatSkillStatusBounds()
    {
        _mobileCombatSkillStatusScroll?.RefreshBounds();
        if (_mobileCombatSkillPanel is not { } panel || _mobileCombatSkillStatusScroll is not { } scroll) return;
        Callable.From(() =>
        {
            if (MobileCombatSkillsOpen && ReferenceEquals(_mobileCombatSkillPanel, panel) &&
                ReferenceEquals(_mobileCombatSkillStatusScroll, scroll)) scroll.RefreshBounds();
        }).CallDeferred();
    }
    private static void ReflowMobileCombatSkillDetails(SourcePrefabView panel, Control table)
    {
        // Bind the same one-column text sequence as JiBenPage, using source
        // widths/font sizes and the current text rather than dormant widgets.
        string[] names = ["$SpellName", "$SpellDesc", "$SpellUseLevel", "$SpellDetail", "$UpdataNeed"];
        var labels = names.Select(name => SourcePrefabView.ChildComponent<Label>(table, name)!).ToArray();
        foreach (var unused in SourcePrefabView.Descendants(table).OfType<Label>().Except(labels)) unused.Visible = false;
        float nextY = 1; // Authored source table top padding.
        foreach (var label in labels)
        {
            var owner = (Control)label.GetParent();
            var component = panel.SerializedNode(owner).GetProperty("components").EnumerateArray()
                .First(c => c.TryGetProperty("kind", out var kind) && kind.GetString() == "text");
            var rect = component.GetProperty("rect"); float width = rect[2].GetSingle();
            int fontSize = component.GetProperty("fontSize").GetInt32();
            var font = label.GetThemeFont("font");
            float height = Math.Max(rect[3].GetSingle(), font.GetMultilineStringSize(label.Text, HorizontalAlignment.Left, width, fontSize).Y);
            var size = new Vector2(width, height); var origin = new Vector2(rect[0].GetSingle(), rect[1].GetSingle());
            label.SetMeta("unity_bound_text_rect", size); label.AddThemeFontSizeOverride("font_size", fontSize);
            label.Position = origin; label.Size = size; label.VerticalAlignment = VerticalAlignment.Top;
            if (owner.GetChildren().OfType<RichTextLabel>().FirstOrDefault() is { } rich)
            {
                rich.AddThemeFontSizeOverride("normal_font_size", fontSize); rich.Position = origin; rich.Size = size;
            }
            owner.Position = new Vector2(owner.Position.X, nextY - origin.Y); nextY += height + 2;
        }
    }
    private bool MobileCombatSkillPanelCurrent(SourcePrefabView panel, object owner, long epoch) =>
        MobileCombatSkillsOpen && ReferenceEquals(_mobileCombatSkillPanel, panel) && ReferenceEquals(_mobileCombatHudOwner, owner) &&
        _mobileCombatShortcuts.Current(owner, epoch);
    private void BindMobileCombatSkillClick(Button button, Action action)
    {
        if (_mobileCombatSkillClicks.Remove(button, out var previous)) button.Pressed -= previous;
        long revision = _mobileCombatSkillRowsRevision;
        Action current = () => { if (revision == _mobileCombatSkillRowsRevision) action(); };
        _mobileCombatSkillClicks[button] = current; button.Pressed += current;
        button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
    }
    private void RenderMobileCombatSkillRows(bool preserveChoice = false)
    {
        if (!MobileCombatSkillsOpen || _mobileCombatSkillPanel is not { } panel || _mobileCombatHudOwner is not { } owner) return;
        if (preserveChoice && RefreshMobileCombatSkillResources(panel, owner)) return;
        var page = panel.Object("$jiBenPage?")!;
        var grid = SourcePrefabView.ChildNamed(page, "$skillGrid?") ?? throw new InvalidDataException("mobile_combat_skill_grid_missing");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("mobile_combat_skill_template_missing");
        template.Visible = false;
        if (!RetireMobileCombatSkillRows(grid)) return;
        var choice = SourcePrefabView.ChildNamed(page, "$SpellChoseForm?") ?? throw new InvalidDataException("mobile_combat_skill_choice_missing");
        bool restoreChoice = preserveChoice && choice.Visible;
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
            var row = GetMobileCombatSkillRow(panel, template, grid, skill.Id);
            _mobileCombatSkillRows.Add(row); row.Visible = true;
            row.SetMeta("mobile_combat_skill_id", skill.Id);
            row.Position = template.Position + new Vector2(0, rowIndex++ * cell.Y);
            TextIn(row, "$skillName", skill.Name); TextIn(row, "$skillInfo", "1级 · 快捷" + (_mobileCombatShortcuts.SlotOf(skill.Id) + 1) + MobileCombatResourceSummary(skill.Id));
            SpriteIn(row, "$skillIcon", SourceIcons.Get(skill.Icon));
            foreach (var button in Tree(row).OfType<Button>())
            {
                button.Disabled = false; button.Name = "MobileLearnedSkill" + skill.Id;
                SetMobileCombatSkillRowTooltip(panel, button, skill.Name + " · 已学1级；点击选择快捷槽，不会施放" + MobileCombatResourceDetail(skill.Id));
                BindMobileCombatSkillClick(button, () =>
                {
                    if (!MobileCombatSkillPanelCurrent(panel, owner, epoch) || !row.IsVisibleInTree() || !button.IsVisibleInTree()) return;
                    ShowMobileCombatSkillDestinations(panel, page, choice, owner, epoch, skill);
                });
            }
        }
        _mobileCombatSkillScroll?.RefreshBounds();
        if (_mobileCombatSkillDetailId is { } selected)
        {
            if (!_mobileCombatShortcuts.Learned(selected))
            { _mobileCombatSkillDetailId = null; VisibleIn(page, "$Tips", false); }
            else if (SourcePrefabView.ChildNamed(page, "$Tips") is { Visible: true })
            {
                var skill = MobileCombatShortcutBook.Skills.Single(value => value.Id == selected);
                if (restoreChoice) ShowMobileCombatSkillDestinations(panel, page, choice, owner, epoch, skill);
                else RenderMobileCombatSkillDetail(panel, page, owner, epoch, skill);
            }
        }
    }
    private bool RetireMobileCombatSkillRows(Control grid)
    {
        // A broken pool is not repaired by allocating replacements in the same
        // view: that would again retain old graphics and hit-test entries.
        foreach (var row in _mobileCombatSkillRowPool.Values)
            if (!GodotObject.IsInstanceValid(row) || row.IsQueuedForDeletion() ||
                !row.IsInsideTree() || !ReferenceEquals(row.GetParent(), grid))
            { CloseMobileCombatSkills(); return false; }
        ++_mobileCombatSkillRowsRevision;
        foreach (var row in _mobileCombatSkillRowPool.Values)
        {
            row.Visible = false;
            foreach (var button in Tree(row).OfType<Button>())
            {
                if (_mobileCombatSkillClicks.Remove(button, out var previous)) button.Pressed -= previous;
                // Retire a press before rebinding the same native button. The
                // resource-only fast path deliberately never reaches here.
                button.Notification((int)Control.NotificationScrollBegin);
                button.Disabled = true; button.TooltipText = "";
                button.GetNodeOrNull<MobileCombatHudHint>("MobileCombatLiveHint")?.Present("", true);
                _mobileCombatSkillTooltipRows.Remove(button);
            }
        }
        _mobileCombatSkillRows.Clear(); return true;
    }
    private Control GetMobileCombatSkillRow(SourcePrefabView panel, Control template, Control grid, int skillId)
    {
        if (_mobileCombatSkillRowPool.TryGetValue(skillId, out var existing)) return existing;
        try
        {
            if (_mobileCombatSkillRowPool.Count >= MobileCombatSkillRowCapacity)
                throw new InvalidDataException("mobile_combat_skill_row_capacity");
            var row = panel.CloneSubtree(template, grid);
            _mobileCombatSkillRowPool.Add(skillId, row); return row;
        }
        catch (Exception creationFailure)
        {
            // CloneSubtree can attach partial nodes before throwing. Retire the
            // entire panel rather than retrying another clone in that view.
            try { CloseMobileCombatSkills(); }
            catch (Exception cleanupFailure)
            {
                try { creationFailure.Data["MobileCombatSkillRowCleanupFailure"] = cleanupFailure; }
                catch { }
            }
            throw;
        }
    }
    private bool RefreshMobileCombatSkillResources(SourcePrefabView panel, object owner)
    {
        var learned = MobileCombatShortcutBook.Skills.Where(s => _mobileCombatShortcuts.Learned(s.Id)).ToArray();
        if (_mobileCombatSkillRows.Count != learned.Length) return false;
        for (int i = 0; i < learned.Length; i++)
        {
            var row = _mobileCombatSkillRows[i];
            if (!GodotObject.IsInstanceValid(row) || row.IsQueuedForDeletion() || !row.IsInsideTree() ||
                !row.HasMeta("mobile_combat_skill_id") || row.GetMeta("mobile_combat_skill_id").AsInt32() != learned[i].Id) return false;
        }
        // Only the unchanged-book resource path reaches here. Keep the current
        // row, pointer press and callbacks; no new selection or swap is admitted.
        for (int i = 0; i < learned.Length; i++)
        {
            var skill = learned[i]; var row = _mobileCombatSkillRows[i];
            TextIn(row, "$skillInfo", "1级 · 快捷" + (_mobileCombatShortcuts.SlotOf(skill.Id) + 1) + MobileCombatResourceSummary(skill.Id));
            foreach (var button in Tree(row).OfType<Button>())
                SetMobileCombatSkillRowTooltip(panel, button, skill.Name + " · 已学1级；点击选择快捷槽，不会施放" + MobileCombatResourceDetail(skill.Id));
        }
        _mobileCombatSkillScroll?.RefreshBounds();
        var page = panel.Object("$jiBenPage?")!;
        if (_mobileCombatSkillDetailId is { } selected && _mobileCombatShortcuts.Learned(selected) &&
            SourcePrefabView.ChildNamed(page, "$Tips") is { Visible: true })
            RenderMobileCombatSkillDetail(panel, page, owner, _mobileCombatShortcuts.Epoch,
                MobileCombatShortcutBook.Skills.Single(skill => skill.Id == selected));
        return true;
    }
    private void RenderMobileCombatSkillDetail(SourcePrefabView panel, Control page,
        object owner, long epoch, MobileCombatShortcutSkill skill)
    {
        TextIn(page, "$SpellName", skill.Name); TextIn(page, "$SpellUseLevel", "已学1级");
        TextIn(page, "$UpdataNeed", "选择快捷槽，只交换本会话排列；关闭面板后施放");
        panel.SetRichTextWithin(page, "$SpellDesc", MobileCombatGsSkillReference.Format(skill.Id));
        panel.SetRichTextWithin(page, "$SpellDetail", "施放仍由服务器判断目标、距离、资源与冷却。本次选择只调整快捷槽，不会学习、升级、自动攻击或写入存档。" + MobileCombatResourceDetail(skill.Id));
        VisibleIn(page, "$SpellSkillTable", false); VisibleIn(page, "$NextDetail", false);
        if (SourcePrefabView.ChildNamed(page, "$infoTable") is { } details)
        {
            ReflowMobileCombatSkillDetails(panel, details);
            Callable.From(() =>
            {
                if (MobileCombatSkillPanelCurrent(panel, owner, epoch) && _mobileCombatSkillDetailId == skill.Id)
                    ReflowMobileCombatSkillDetails(panel, details);
            }).CallDeferred();
        }
    }
    private void ShowMobileCombatSkillDestinations(SourcePrefabView panel, Control page, Control choice,
        object owner, long epoch, MobileCombatShortcutSkill skill)
    {
        _mobileCombatSkillDetailId = skill.Id;
        VisibleIn(page, "$Tips", true);
        RenderMobileCombatSkillDetail(panel, page, owner, epoch, skill);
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
                    if (!MobileCombatSkillPanelCurrent(panel, owner, epoch) || _mobileCombatSkillDetailId != skill.Id || !choice.Visible || !button.IsVisibleInTree()) return;
                    if (!_mobileCombatShortcuts.Swap(owner, epoch, skill.Id, destination)) return;
                    RenderMobileCombatSkillRows(); FitMobileCombatHud();
                });
            }
        }
        FitCombatTestChoice(choice);
    }
}
