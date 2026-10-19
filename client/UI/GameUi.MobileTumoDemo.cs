using Godot;
using Jianxia2.Client.Business;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Action<int>? MobileTumoDemoRequested;
    internal event Action<int>? MobileTumoDemoSelectionRequested;
    internal event Action? MobileTumoDemoRefreshRequested;
    internal event Action? MobileBladeGasRefillRequested;
    private object? _mobileTumoOwner;
    private long _mobileTumoEpoch;
    private MobileTumoDemoView? _mobileTumoView;
    private SourcePrefabView? _mobileTumoHud, _mobileTumoPanel;
    private Control? _mobileTumoSlot;
    private Button? _mobileTumoOpen, _mobileBladeGasRefill;
    private SourceScrollRegion? _mobileBladeScroll;
    private readonly List<(int Id, Control Row)> _mobileBladeRows = [];
    internal bool MobileTumoDemoOpen => Page == "adventure" && ModalOpen && _section == "mobile-tumo-demo" &&
        _mobileTumoPanel is { } panel && GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion() && ReferenceEquals(panel, _sourcePanel);

    internal void ResetMobileTumoDemo()
    {
        ++_mobileTumoEpoch; _mobileTumoOwner = null; _mobileTumoView = null;
        CloseMobileTumoDemo(); _mobileBladeRows.Clear(); _mobileTumoSlot = null; _mobileTumoOpen = null;
        if (_mobileTumoHud is { } old && GodotObject.IsInstanceValid(old))
        { old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree(); }
        _mobileTumoHud = null;
    }
    internal void CloseMobileTumoDemo()
    { if (MobileTumoDemoOpen) CloseModal(); _mobileTumoPanel = null; _mobileBladeGasRefill = null; _mobileRootMedicineSupply = null; _mobileBladeScroll = null; _mobileBladeRows.Clear(); }
    private bool TumoOwnerCurrent(object owner, long epoch) => ReferenceEquals(owner, _mobileTumoOwner) && epoch == _mobileTumoEpoch &&
        Page == "adventure" && _mobileTumoView is not null;

    internal void ObserveMobileTumoDemo(object owner, MobileTumoDemoView state)
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure") { ResetMobileTumoDemo(); return; }
        if (!ReferenceEquals(owner, _mobileTumoOwner) || _mobileTumoHud is not { } held ||
            !GodotObject.IsInstanceValid(held) || held.IsQueuedForDeletion())
        {
            ResetMobileTumoDemo(); _mobileTumoOwner = owner;
            var source = SourcePrefabView.Create(_page, "LegacyMainWindow", exclusiveTextureLifetime: true);
            _mobileTumoHud = source; source.RetainOnlySubtrees("BaseSkill1");
            var root = source.Object("MainWindow") ?? throw new InvalidDataException("tumo_demo_hud_root_missing");
            foreach (var (_, button) in source.Buttons()) button.Disabled = true;
            var slot = source.Object("BaseSkill1") ?? throw new InvalidDataException("tumo_demo_original_slot_missing");
            _mobileTumoSlot = slot; slot.Reparent(root, false); slot.Rotation = 0; slot.SetAnchorsPreset(LayoutPreset.TopLeft);
            foreach (string hidden in new[] { "SpellJoyStick", "$OnClicksfx", "$SpellCD", "BackGround" }) VisibleIn(slot, hidden, false);
            VisibleIn(slot, "$Icon", false); TextIn(slot, "$level", ""); TextIn(slot, "$CDTime", "");
            long epoch = _mobileTumoEpoch;
            foreach (var button in Tree(slot).OfType<Button>())
            {
                button.Name = "MobileTumoDemoShortcut1"; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
                button.Pressed += () =>
                {
                    if (TumoOwnerCurrent(owner, epoch) && ReferenceEquals(_mobileTumoHud, source) && ReferenceEquals(_mobileTumoSlot, slot) &&
                        GodotObject.IsInstanceValid(slot) && slot.IsVisibleInTree() && button.IsVisibleInTree() && !button.Disabled)
                        HandleMobileTumoDemoShortcut();
                };
            }
            _mobileTumoOpen = Ui.Button(state.OpenLabel, () => { if (TumoOwnerCurrent(owner, epoch)) ToggleMobileTumoDemo(); }, new Vector2(168, 36));
            _mobileTumoOpen.Name = "MobileTumoDemoSkillsOpen"; root.AddChild(_mobileTumoOpen);
        }
        bool changed = _mobileTumoView != state;
        bool catalogChanged = _mobileTumoView?.SourceKnown != state.SourceKnown || !ReferenceEquals(_mobileTumoView?.Definitions, state.Definitions);
        _mobileTumoView = state;
        var current = _mobileTumoSlot!; current.Visible = !ModalOpen;
        VisibleIn(current, "$Icon", state.Selected is not null);
        if (state.Selected is { } definition) SpriteIn(current, "$Icon", SourceIcons.Get(MobileTumoDemoView.IconOf(definition.DisplaySkillId)));
        TextIn(current, "$level", state.Selected?.Level.ToString() ?? "");
        bool cooldownKnown = state.RootCombat && state.CooldownKnown && state.Cooldown.ClockValid;
        long cooldownRemaining = cooldownKnown ? state.Cooldown.RemainingMs : 0;
        TextIn(current, "$CDTime", cooldownRemaining > 0 ? MobileTumoDemoView.CooldownSeconds(cooldownRemaining) :
            state.RootCombat && state.Selected is not null && !cooldownKnown ? "?" : "");
        VisibleIn(current, "$SpellCD", cooldownRemaining > 0);
        if (SourcePrefabView.ChildComponent<SourcePrefabImage>(current, "$SpellCD") is { } cd)
        {
            cd.Fill = cooldownKnown && state.Cooldown.DurationMs > 0 ? (float)Math.Clamp(cooldownRemaining / (double)state.Cooldown.DurationMs, 0, 1) : 0;
            cd.QueueRedraw();
        }
        string tooltip = "快捷1 · " + state.Name + " · NEW" + state.ModeName + "\n" + state.CostText + "；" + state.MpText + "\n" + state.Reason;
        if (state.RootCombat && state.Selected is not null) tooltip += "\n" + state.SupportText + (state.FollowupText.Length == 0 ? "" : "\n" + state.FollowupText);
        if (state.RootCombat) tooltip += "\n" + state.CooldownText + "\n" + state.GasText + "\n" + state.WeaponRequirementText;
        current.TooltipText = tooltip;
        foreach (var button in Tree(current).OfType<Button>()) { button.Disabled = !current.Visible; button.TooltipText = tooltip; }
        if (SourcePrefabView.ChildComponent<SourcePrefabImage>(current, "$Icon") is { } icon)
            icon.Modulate = state.Ready ? Colors.White : new Color(.45f, .45f, .45f, 1);
        if (_mobileTumoOpen is { } open) { open.Text = state.OpenLabel; open.Visible = !ModalOpen; open.Disabled = false; }
        if (changed && MobileTumoDemoOpen)
        {
            if (catalogChanged) RenderMobileBladeActionRows();
            RenderMobileTumoDemoDetails();
        }
        FitMobileTumoDemoHud();
    }
    internal bool HandleMobileTumoDemoShortcut()
    {
        if (Page != "adventure" || ModalOpen || TextFocused || _mobileTumoOwner is null || _mobileTumoView is not { } state ||
            _mobileTumoSlot is not { } slot || !GodotObject.IsInstanceValid(slot) || slot.IsQueuedForDeletion() || !slot.IsVisibleInTree()) return false;
        if (state.Ready) MobileTumoDemoRequested?.Invoke(state.SelectedDisplaySkillId);
        else SetAdventureNotice(state.Reason, prominent: true);
        return true;
    }
    internal bool ToggleMobileTumoDemo()
    {
        if (MobileTumoDemoOpen) { CloseMobileTumoDemo(); return true; }
        if (Page != "adventure" || ModalOpen || TextFocused || _mobileTumoOwner is not { } owner || _mobileTumoView is null) return false;
        MobileTumoDemoRefreshRequested?.Invoke(); // Explicit K/open read; no timer or retry.
        var panel = OpenRetainedPanel("LegacySkillForm", "mobile-tumo-demo", exclusiveTextureLifetime: true);
        _mobileTumoPanel = panel; panel.SetLegacyLayerOffset(1500);
        foreach (var (_, button) in panel.Buttons()) button.Disabled = true;
        foreach (var close in panel.Objects("$closeBtn")) if (FirstButton(close) is { } button) button.Disabled = false;
        foreach (var page in new[] { "$jinJiePage?", "$miJiPage?", "$fuMiJiPage?", "$shengHuoPage?" }) panel.SetVisible(page, false);
        panel.SetVisible("$jiBenPage?", true);
        var basic = panel.Object("$jiBenPage?") ?? throw new InvalidDataException("tumo_demo_skill_page_missing");
        VisibleIn(basic, "$icon", false); VisibleIn(basic, "$Tips", true);
        panel.SetRichTextWithin(basic, "$info", _mobileTumoView.ModeSummary + "点击一项作为下一次快捷1；关闭后按1提交。");
        var list = SourcePrefabView.ChildNamed(basic, "ItemsView") ?? throw new InvalidDataException("tumo_demo_list_missing");
        var scroll = panel.MakePanelScroll(list, "MobileTumoDemoSkillScroll") ?? throw new InvalidDataException("tumo_demo_list_clip_missing");
        _mobileBladeScroll = scroll;
        long epoch = _mobileTumoEpoch;
        MobileCombatSkillSlider.Bind(panel, basic, list, scroll,
            () => TumoOwnerCurrent(owner, epoch) && MobileTumoDemoOpen && ReferenceEquals(panel, _mobileTumoPanel), () => _mobileTumoEpoch);
        CreateMobileBladeGasRefill(panel, basic, owner, epoch);
        CreateMobileRootMedicineSupply(panel, basic, owner, epoch);
        RenderMobileBladeActionRows();
        VisibleIn(basic, "$SpellChoseForm?", false); scroll.RefreshBounds(); RenderMobileTumoDemoDetails(); return true;
    }
    private void CreateMobileBladeGasRefill(SourcePrefabView panel, Control basic, object owner, long epoch)
    {
        var table = SourcePrefabView.ChildNamed(basic, "$infoTable") ?? throw new InvalidDataException("blade_gas_source_status_missing");
        var button = Ui.Button("补满测试气（NEW）", () =>
        {
            if (!TumoOwnerCurrent(owner, epoch) || !MobileTumoDemoOpen || !ReferenceEquals(panel, _mobileTumoPanel) ||
                _mobileBladeGasRefill is not { } held || !GodotObject.IsInstanceValid(held) || !held.IsVisibleInTree() ||
                held.Disabled || _mobileTumoView is not { GasRefillReady: true }) return;
            held.Disabled = true;
            MobileBladeGasRefillRequested?.Invoke();
        }, new Vector2(435, 54));
        button.Name = "MobileBladeTestGasRefill"; button.FocusMode = FocusModeEnum.None;
        button.MouseFilter = MouseFilterEnum.Stop; button.Visible = false; button.Disabled = true;
        table.AddChild(button); _mobileBladeGasRefill = button;
    }
    private void RenderMobileBladeGasRefill(SourcePrefabView panel, Control basic, MobileTumoDemoView state)
    {
        if (_mobileBladeGasRefill is not { } button || !GodotObject.IsInstanceValid(button)) return;
        button.Visible = state.ShowGasRefill; button.Disabled = !state.GasRefillReady;
        button.TooltipText = state.GasRefillReason;
        if (!button.Visible || SourcePrefabView.ChildComponent<Label>(basic, "$UpdataNeed") is not { } status) return;
        var table = (Control)button.GetParent(); var bounds = SourcePrefabView.BoundsIn(status, table);
        button.ZAsRelative = false; button.ZIndex = Math.Clamp(status.ZIndex + 1, -4000, 4000);
        button.AddThemeFontOverride("font", status.GetThemeFont("font"));
        button.AddThemeFontSizeOverride("font_size", status.GetThemeFontSize("font_size"));
        button.Position = new Vector2(bounds.Position.X, bounds.End.Y + 8);
        button.CustomMinimumSize = new Vector2(bounds.Size.X, 54); button.Size = button.CustomMinimumSize;
    }
    private void RenderMobileBladeActionRows()
    {
        if (!MobileTumoDemoOpen || _mobileTumoPanel is not { } panel || _mobileTumoOwner is not { } owner || _mobileTumoView is not { } state) return;
        foreach (var (_, old) in _mobileBladeRows)
            if (GodotObject.IsInstanceValid(old)) { old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree(); }
        _mobileBladeRows.Clear();
        var basic = panel.Object("$jiBenPage?")!;
        var grid = SourcePrefabView.ChildNamed(basic, "$skillGrid?") ?? throw new InvalidDataException("blade_demo_grid_missing");
        var template = panel.GridTemplate(grid) ?? throw new InvalidDataException("blade_demo_template_missing"); template.Visible = false;
        long epoch = _mobileTumoEpoch; int rowIndex = 0; var cell = panel.GridCell(grid);
        if (state.SourceKnown) foreach (var definition in state.Definitions)
        {
            int id = definition.DisplaySkillId;
            var row = panel.CloneSubtree(template, grid); row.Visible = true;
            row.Position = template.Position + new Vector2(0, rowIndex++ * cell.Y); _mobileBladeRows.Add((id, row));
            TextIn(row, "$skillName", MobileTumoDemoView.NameOf(id));
            SpriteIn(row, "$skillIcon", SourceIcons.Get(MobileTumoDemoView.IconOf(id)));
            foreach (var button in Tree(row).OfType<Button>())
            {
                button.Disabled = false; button.Name = "MobileBladeActionSelect" + id; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
                button.TooltipText = "选择" + MobileTumoDemoView.NameOf(id) + "供下次快捷1使用；不立即施放或学习。";
                button.Pressed += () =>
                {
                    if (TumoOwnerCurrent(owner, epoch) && MobileTumoDemoOpen && ReferenceEquals(panel, _mobileTumoPanel) &&
                        GodotObject.IsInstanceValid(row) && row.IsVisibleInTree() && !button.Disabled &&
                        _mobileTumoView is { SourceKnown: true } current && current.Definitions.Any(d => d.DisplaySkillId == id))
                        MobileTumoDemoSelectionRequested?.Invoke(id);
                };
            }
        }
        _mobileBladeScroll?.RefreshBounds();
    }
    private void RenderMobileTumoDemoDetails()
    {
        if (!MobileTumoDemoOpen || _mobileTumoPanel is not { } panel || _mobileTumoView is not { } state) return;
        var basic = panel.Object("$jiBenPage?")!;
        foreach (var (id, row) in _mobileBladeRows)
            if (GodotObject.IsInstanceValid(row)) TextIn(row, "$skillInfo", id == state.SelectedDisplaySkillId ? "已选为下一次快捷1" : "点击选择 · NEW" + state.ModeName);
        TextIn(basic, "$SpellName", state.Name);
        TextIn(basic, "$SpellUseLevel", state.RootCombat ? state.WeaponRequirementText : "NEW" + state.ModeName + "资格");
        TextIn(basic, "$UpdataNeed", state.RootCombat ? state.DachengPassiveText : "不学习、不升级、不写正常六技快捷排列。");
        panel.SetRichTextWithin(basic, "$SpellDesc", state.RootCombat ? state.SupportText : "本独立测试只演示原动作与声音，不造成伤害。");
        panel.SetRichTextWithin(basic, "$SpellDetail", state.Details);
        VisibleIn(basic, "$SpellSkillTable", false); VisibleIn(basic, "$NextDetail", false);
        if (SourcePrefabView.ChildNamed(basic, "$infoTable") is { } details) ReflowMobileCombatSkillDetails(panel, details);
        RenderMobileBladeGasRefill(panel, basic, state);
        RenderMobileRootMedicineSupply();
    }
    private void FitMobileTumoDemoHud()
    {
        if (_mobileTumoHud?.Object("MainWindow") is not { } root || _mobileTumoSlot is not { } slot || _mobileTumoOpen is not { } open) return;
        var toScreen = GetViewport().GetScreenTransform(); var viewport = toScreen * GetViewport().GetVisibleRect();
        var source = toScreen * root.GetGlobalTransformWithCanvas(); float scale = source.X.Length();
        if (!float.IsFinite(scale) || scale <= 0) return;
        open.Scale = Vector2.One / scale; open.Position = source.AffineInverse() * new Vector2(viewport.GetCenter().X, viewport.End.Y - 125) - new Vector2(84, 18) / scale;
        if (slot.GetChildren().OfType<Button>().FirstOrDefault() is not { Size.X: > 0 } collider) return;
        slot.Scale = Vector2.One * (64f / scale / collider.Size.X);
        slot.Position = source.AffineInverse() * new Vector2(viewport.GetCenter().X, viewport.End.Y - 60) - (collider.Position + collider.Size / 2) * slot.Scale;
    }
}
