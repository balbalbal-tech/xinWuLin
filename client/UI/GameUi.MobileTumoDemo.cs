using Godot;
using Jianxia2.Client.Business;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Action<int>? MobileTumoDemoRequested;
    internal event Action<int>? MobileTumoDemoSelectionRequested;
    internal event Action<int>? MobileTumoDemoSlotRequested;
    internal event Action? MobileTumoDemoRefreshRequested;
    internal event Action? MobileBladeGasRefillRequested;
    private object? _mobileTumoOwner;
    private long _mobileTumoEpoch;
    private MobileTumoDemoView? _mobileTumoView;
    private SourcePrefabView? _mobileTumoHud, _mobileTumoPanel;
    private Control? _mobileTumoSlot;
    private readonly List<Control> _mobileRootSlots = [];
    private IReadOnlyList<MobileTumoDemoView> _mobileRootSlotViews = Array.Empty<MobileTumoDemoView>();
    private int _mobileRootEditingSlot;
    private Button? _mobileRootBindingButton;
    private Button? _mobileTumoOpen, _mobileBladeGasRefill;
    private SourceScrollRegion? _mobileBladeScroll;
    private readonly List<(int Id, Control Row)> _mobileBladeRows = [];
    internal bool MobileTumoDemoOpen => Page == "adventure" && ModalOpen && _section == "mobile-tumo-demo" &&
        _mobileTumoPanel is { } panel && GodotObject.IsInstanceValid(panel) && !panel.IsQueuedForDeletion() && ReferenceEquals(panel, _sourcePanel);

    internal void ResetMobileTumoDemo()
    {
        ResetMobileRootChant();
        ResetMobileRootProtection();
        ++_mobileTumoEpoch; _mobileTumoOwner = null; _mobileTumoView = null;
        _mobileChanyuan=null;_mobileChanyuanReady=false;_mobileChanyuanPending=false;
        _mobileSelfSupport=null;_mobileSelfSupportReady=false;_mobileSelfSupportPending=false;
        _mobileWuxiang=null;_mobileWuxiangReady=false;_mobileWuxiangPending=false;
        CloseMobileTumoDemo(); _mobileBladeRows.Clear(); _mobileTumoSlot = null; _mobileTumoOpen = null;
        if (_mobileTumoHud is { } old && GodotObject.IsInstanceValid(old))
        { old.Visible = false; old.GetParent()?.RemoveChild(old); old.QueueFree(); }
        _mobileTumoHud = null; _mobileRootSlots.Clear(); _mobileRootSlotViews = Array.Empty<MobileTumoDemoView>();
    }
    internal void CloseMobileTumoDemo()
    { if (MobileTumoDemoOpen) CloseModal(); _mobileTumoPanel = null; _mobileRootBindingButton = null; _mobileBladeGasRefill = null; _mobileRootMedicineSupply = null; _mobileBladeScroll = null; _mobileBladeRows.Clear(); }
    private bool TumoOwnerCurrent(object owner, long epoch) => ReferenceEquals(owner, _mobileTumoOwner) && epoch == _mobileTumoEpoch &&
        Page == "adventure" && _mobileTumoView is not null;

    internal void ObserveMobileTumoDemo(object owner, MobileTumoDemoView state, IReadOnlyList<MobileTumoDemoView>? slotViews = null, int editingSlot = 0)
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
            var template = source.Object("BaseSkill1") ?? throw new InvalidDataException("tumo_demo_original_slot_missing");
            template.Reparent(root, false);
            int count = state.RootCombat ? 6 : 1;
            long epoch = _mobileTumoEpoch;
            for (int index = 0; index < count; index++)
            {
                // Clone before wiring callbacks; no handler or skill identity is inherited.
                var slot = index == 0 ? template : source.CloneSubtree(template, root);
                _mobileRootSlots.Add(slot);
            }
            _mobileTumoSlot = template;
            for (int index = 0; index < count; index++)
            {
                int slotIndex = index; var slot = _mobileRootSlots[index];
                slot.Rotation = 0; slot.SetAnchorsPreset(LayoutPreset.TopLeft);
                foreach (string hidden in new[] { "SpellJoyStick", "$OnClicksfx", "$SpellCD", "BackGround" }) VisibleIn(slot, hidden, false);
                VisibleIn(slot, "$Icon", false); TextIn(slot, "$level", ""); TextIn(slot, "$CDTime", "");
                if (slot.GetChildren().OfType<Button>().FirstOrDefault() is { } collider)
                {
                    var key = Ui.Label((index + 1).ToString(), 18, Ui.Gold);
                    key.Name = "MobileRootShortcutKey"; key.MouseFilter = MouseFilterEnum.Ignore;
                    key.Position = collider.Position + new Vector2(4, 2); key.ZAsRelative = false;
                    key.ZIndex = Math.Min(4000, Tree(slot).OfType<CanvasItem>().Select(c => c.ZIndex).DefaultIfEmpty(0).Max() + 1);
                    slot.AddChild(key);
                }
                foreach (var button in Tree(slot).OfType<Button>())
                {
                    button.Name = "MobileTumoDemoShortcut" + (index + 1); button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
                    button.Pressed += () =>
                    {
                        if (TumoOwnerCurrent(owner, epoch) && ReferenceEquals(_mobileTumoHud, source) &&
                            slotIndex < _mobileRootSlots.Count && ReferenceEquals(_mobileRootSlots[slotIndex], slot) &&
                            GodotObject.IsInstanceValid(slot) && slot.IsVisibleInTree() && button.IsVisibleInTree() && !button.Disabled)
                            HandleMobileTumoDemoShortcut(slotIndex);
                    };
                }
            }
            _mobileTumoOpen = Ui.Button(state.OpenLabel, () => { if (TumoOwnerCurrent(owner, epoch)) ToggleMobileTumoDemo(); }, new Vector2(168, 36));
            _mobileTumoOpen.Name = "MobileTumoDemoSkillsOpen"; root.AddChild(_mobileTumoOpen);
        }
        bool changed = _mobileTumoView != state || _mobileRootEditingSlot != editingSlot;
        bool catalogChanged = _mobileTumoView?.SourceKnown != state.SourceKnown || _mobileTumoView?.Definitions.SequenceEqual(state.Definitions) != true;
        _mobileTumoView = state;
        _mobileRootSlotViews = slotViews ?? new[] { state }; _mobileRootEditingSlot = editingSlot;
        for (int i = 0; i < _mobileRootSlots.Count; i++)
        {
            if (i < _mobileRootSlotViews.Count) RenderMobileRootSlot(_mobileRootSlots[i], _mobileRootSlotViews[i], i);
            else _mobileRootSlots[i].Visible = false;
        }
        if (_mobileTumoOpen is { } open) { open.Text = state.OpenLabel; open.Visible = !ModalOpen; open.Disabled = false; }
        if (changed && MobileTumoDemoOpen)
        {
            if (catalogChanged) RenderMobileBladeActionRows();
            RenderMobileTumoDemoDetails();
        }
        FitMobileTumoDemoHud();
    }
    private void RenderMobileRootSlot(Control current, MobileTumoDemoView state, int slotIndex)
    {
        current.Visible = !ModalOpen;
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
        string tooltip = "快捷" + (slotIndex + 1) + " · " + state.Name + " · NEW" + state.ModeName + "\n" + state.CostText + "；" + state.MpText + "\n" + state.Reason;
        if (state.RootCombat && state.Selected is not null) tooltip += "\n" + state.SupportText + (state.FollowupText.Length == 0 ? "" : "\n" + state.FollowupText);
        if (state.RootCombat) tooltip += "\n" + state.CooldownText + "\n" + state.GasText + "\n" + state.WeaponRequirementText;
        current.TooltipText = tooltip;
        foreach (var button in Tree(current).OfType<Button>()) { button.Disabled = !current.Visible; RefreshMobileCombatLiveHudHint(button, tooltip); }
        if (SourcePrefabView.ChildComponent<SourcePrefabImage>(current, "$Icon") is { } icon)
            icon.Modulate = state.Ready ? Colors.White : new Color(.45f, .45f, .45f, 1);
    }
    internal bool HandleMobileTumoDemoShortcut(int slotIndex = 0)
    {
        if (Page != "adventure" || ModalOpen || TextFocused || _mobileTumoOwner is null || slotIndex < 0 || slotIndex >= _mobileRootSlotViews.Count || slotIndex >= _mobileRootSlots.Count) return false;
        var state = _mobileRootSlotViews[slotIndex]; var slot = _mobileRootSlots[slotIndex];
        if ( !GodotObject.IsInstanceValid(slot) || slot.IsQueuedForDeletion() || !slot.IsVisibleInTree()) return false;
        if (state.Ready) MobileTumoDemoRequested?.Invoke(state.SelectedDisplaySkillId);
        else SetAdventureNotice(state.Reason, prominent: true);
        return true;
    }
    internal bool ToggleMobileTumoDemo()
    {
        if (MobileTumoDemoOpen) { CloseMobileTumoDemo(); return true; }
        if (Page != "adventure" || ModalOpen || TextFocused || _mobileTumoOwner is not { } owner || _mobileTumoView is null) return false;
        long epoch = _mobileTumoEpoch;
        MobileTumoDemoRefreshRequested?.Invoke(); // Explicit K/open read; no timer or retry.
        // A synchronous refresh callback can retire this owner or open another UI.
        if (!TumoOwnerCurrent(owner, epoch) || ModalOpen || TextFocused) return false;
        var panel = OpenRetainedPanel("LegacySkillForm", "mobile-tumo-demo", exclusiveTextureLifetime: true);
        _mobileTumoPanel = panel; panel.SetLegacyLayerOffset(1500);
        foreach (var (_, button) in panel.Buttons()) button.Disabled = true;
        foreach (var close in panel.Objects("$closeBtn")) if (FirstButton(close) is { } button) button.Disabled = false;
        foreach (var page in new[] { "$jinJiePage?", "$miJiPage?", "$fuMiJiPage?", "$shengHuoPage?" }) panel.SetVisible(page, false);
        panel.SetVisible("$jiBenPage?", true);
        var basic = panel.Object("$jiBenPage?") ?? throw new InvalidDataException("tumo_demo_skill_page_missing");
        VisibleIn(basic, "$icon", false); VisibleIn(basic, "$Tips", true);
        panel.SetRichTextWithin(basic, "$info", _mobileTumoView.ModeSummary + (_mobileTumoView.RootCombat ? "按1–6选编辑槽，再点技能绑定；关闭后按1–6提交对应技能。" : "点击一项作为下一次快捷1；关闭后按1提交。"));
        var list = SourcePrefabView.ChildNamed(basic, "ItemsView") ?? throw new InvalidDataException("tumo_demo_list_missing");
        var scroll = panel.MakePanelScroll(list, "MobileTumoDemoSkillScroll") ?? throw new InvalidDataException("tumo_demo_list_clip_missing");
        _mobileBladeScroll = scroll;
        BindMobileRootSkillScrollCancellation(panel, scroll);
        MobileCombatSkillSlider.Bind(panel, basic, list, scroll,
            () => TumoOwnerCurrent(owner, epoch) && MobileTumoDemoOpen && ReferenceEquals(panel, _mobileTumoPanel), () => _mobileTumoEpoch);
        CreateMobileBladeGasRefill(panel, basic, owner, epoch);
        CreateMobileRootMedicineSupply(panel, basic, owner, epoch);
        if (_mobileTumoView.RootCombat)
        {
            var button = Ui.Button("", () =>
            {
                if (TumoOwnerCurrent(owner, epoch) && MobileTumoDemoOpen && ReferenceEquals(panel, _mobileTumoPanel))
                    MobileTumoDemoSlotRequested?.Invoke((_mobileRootEditingSlot + 1) % 6);
            }, new Vector2(435, 54));
            button.Name = "MobileRootChooseBindingSlot"; button.FocusMode = FocusModeEnum.None;
            var table = SourcePrefabView.ChildNamed(basic, "$infoTable")!;
            table.AddChild(button); _mobileRootBindingButton = button;
        }
        RenderMobileBladeActionRows();
        VisibleIn(basic, "$SpellChoseForm?", false); scroll.RefreshBounds(); RenderMobileTumoDemoDetails(); return true;
    }
    private void BindMobileRootSkillScrollCancellation(SourcePrefabView panel, SourceScrollRegion scroll)
    {
        float previousOffset = scroll.Offset;
        void Changed()
        {
            float offset = scroll.Offset;
            bool moved = offset != previousOffset;
            previousOffset = offset;
            if (!moved || !MobileTumoDemoOpen || !ReferenceEquals(_mobileTumoPanel, panel) ||
                !ReferenceEquals(_mobileBladeScroll, scroll)) return;
            // NEW desktop guard: list movement retires held binding attempts,
            // including support rows; unchanged-offset resource refresh does not.
            foreach (var (_, row) in _mobileBladeRows)
                foreach (var button in Tree(row).OfType<Button>())
                    if (button.ButtonPressed) button.Notification((int)Control.NotificationScrollBegin);
        }
        scroll.Changed += Changed;
        scroll.TreeExiting += () => scroll.Changed -= Changed;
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
                button.TooltipText = "选择" + MobileTumoDemoView.NameOf(id) + "到当前编辑的快捷槽；不立即施放或学习。";
                button.Pressed += () =>
                {
                    if (TumoOwnerCurrent(owner, epoch) && MobileTumoDemoOpen && ReferenceEquals(panel, _mobileTumoPanel) &&
                        GodotObject.IsInstanceValid(row) && row.IsVisibleInTree() && !button.Disabled &&
                        _mobileTumoView is { SourceKnown: true } current && current.Definitions.Any(d => d.DisplaySkillId == id))
                        MobileTumoDemoSelectionRequested?.Invoke(id);
                };
            }
        }
        AddMobileSelfSupportRow(panel,template,grid,owner,epoch,rowIndex,cell);
        AddMobileWuxiangRow(panel,template,grid,owner,epoch,rowIndex+(_mobileSelfSupport is{Granted:true}?1:0),cell);
        AddMobileChanyuanRow(panel,template,grid,owner,epoch,rowIndex+(_mobileSelfSupport is{Granted:true}?1:0)+(_mobileWuxiang is{Granted:true}?1:0),cell);
        _mobileBladeScroll?.RefreshBounds();
    }
    private void RenderMobileTumoDemoDetails()
    {
        if (!MobileTumoDemoOpen || _mobileTumoPanel is not { } panel || _mobileTumoView is not { } state) return;
        var basic = panel.Object("$jiBenPage?")!;
        foreach (var (id, row) in _mobileBladeRows)
            if (GodotObject.IsInstanceValid(row)) TextIn(row, "$skillInfo", id == state.SelectedDisplaySkillId ? "已绑定快捷" + (_mobileRootEditingSlot + 1) : "点击选择 · NEW" + state.ModeName);
        TextIn(basic, "$SpellName", state.Name);
        TextIn(basic, "$SpellUseLevel", state.RootCombat ? state.WeaponRequirementText : "NEW" + state.ModeName + "资格");
        TextIn(basic, "$UpdataNeed", state.RootCombat ? state.DachengPassiveText : "不学习、不升级、不写正常六技快捷排列。");
        panel.SetRichTextWithin(basic, "$SpellDesc", state.RootCombat ? state.SupportText : "本独立测试只演示原动作与声音，不造成伤害。");
        panel.SetRichTextWithin(basic, "$SpellDetail", state.Details);
        VisibleIn(basic, "$SpellSkillTable", false); VisibleIn(basic, "$NextDetail", false);
        if (SourcePrefabView.ChildNamed(basic, "$infoTable") is { } details)
        {
            ReflowMobileCombatSkillDetails(panel, details);
            if (_mobileRootBindingButton is not null)
                foreach (string name in new[] { "$SpellName", "$SpellDesc", "$SpellUseLevel", "$SpellDetail", "$UpdataNeed" })
                    if (SourcePrefabView.ChildComponent<Label>(details, name)?.GetParent() is Control line)
                        line.Position += new Vector2(0, 62);
        }
        RenderMobileBladeGasRefill(panel, basic, state);
        RenderMobileRootMedicineSupply();
        RenderMobileWuxiangDetails();
        RenderMobileSelfSupportDetails();
        RenderMobileChanyuanDetails();
        if (_mobileRootBindingButton is { } binding && GodotObject.IsInstanceValid(binding))
        {
            binding.Text = "编辑快捷" + (_mobileRootEditingSlot + 1) + " · 按1–6或点击切换";
            binding.TooltipText = "选择编辑槽后点击左侧技能；可重复绑定，不会改变已提交施法或当前目标。本次地图会话内有效。";
            if (SourcePrefabView.ChildComponent<Label>(basic, "$SpellName") is { } title)
            {
                var table = (Control)binding.GetParent(); var bounds = SourcePrefabView.BoundsIn(title, table);
                binding.Position = new Vector2(bounds.Position.X, bounds.Position.Y - 62);
                binding.CustomMinimumSize = new Vector2(435, 54); binding.Size = binding.CustomMinimumSize;
                binding.ZAsRelative = false; binding.ZIndex = Math.Clamp(title.ZIndex + 1, -4000, 4000);
            }
        }
    }
    private void FitMobileTumoDemoHud()
    {
        if (_mobileTumoHud?.Object("MainWindow") is not { } root || _mobileTumoSlot is not { } slot || _mobileTumoOpen is not { } open) return;
        var toScreen = GetViewport().GetScreenTransform(); var viewport = toScreen * GetViewport().GetVisibleRect();
        var source = toScreen * root.GetGlobalTransformWithCanvas(); float scale = source.X.Length();
        if (!float.IsFinite(scale) || scale <= 0) return;
        open.Scale = Vector2.One / scale; open.Position = source.AffineInverse() * new Vector2(viewport.GetCenter().X, viewport.End.Y - 125) - new Vector2(84, 18) / scale;
        for (int i = 0; i < _mobileRootSlots.Count; i++)
        {
            var current = _mobileRootSlots[i];
            if (current.GetChildren().OfType<Button>().FirstOrDefault() is not { Size.X: > 0 } collider) continue;
            float width = Math.Min(64f, Math.Max(28f, (viewport.Size.X - 24) / _mobileRootSlots.Count - 8));
            current.Scale = Vector2.One * (width / scale / collider.Size.X);
            float x = viewport.GetCenter().X + (i - (_mobileRootSlots.Count - 1) / 2f) * (width + 8);
            current.Position = source.AffineInverse() * new Vector2(x, viewport.End.Y - 60) - (collider.Position + collider.Size / 2) * current.Scale;
        }
    }
}
