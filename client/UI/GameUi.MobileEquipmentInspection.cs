using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Func<MobileEquipmentState, bool>? MobileBagInspectionRequested;
    private bool _mobileBagInspectionEnabled;
    private readonly MobileBagInspectionDisplay _mobileBagInspectionDisplay = new();
    private SourcePrefabView? _mobileBagInspectionTip;
    private Button? _mobileBagInspectionRefresh;
    private Label? _mobileBagInspectionText;
    private SourceScrollRegion? _mobileBagInspectionTextScroll;
    private long _mobileBagInspectionTipEpoch;
    private bool MobileBagInspectionOpen => MobileEquipmentOpen && _mobileBagInspectionTip is { } tip &&
        GodotObject.IsInstanceValid(tip) && !tip.IsQueuedForDeletion() && ReferenceEquals(tip, _sourceItemTip);

    private void ResetMobileBagInspection()
    { CloseMobileBagInspection(); _mobileBagInspectionEnabled = false; }

    private void CloseMobileBagInspection()
    {
        ++_mobileBagInspectionTipEpoch; _mobileBagInspectionDisplay.Reset(); _mobileBagInspectionRefresh = null;
        _mobileBagInspectionText = null; _mobileBagInspectionTextScroll = null;
        if (_mobileBagInspectionTip is { } tip && GodotObject.IsInstanceValid(tip))
        {
            if (ReferenceEquals(tip, _sourceItemTip)) _sourceItemTip = null;
            if (!tip.IsQueuedForDeletion()) tip.QueueFree();
        }
        _mobileBagInspectionTip = null;
    }

    // NEW layered Escape: use the same retirement path as the tip close button.
    internal bool TryCloseMobileBagInspection()
    {
        if (!MobileBagInspectionOpen) return false;
        CloseMobileBagInspection();
        return true;
    }

    private void CloseMobileBagInspectionFromTip(SourcePrefabView tip, long epoch)
    {
        // A late close from an older tip must not clear a replacement query or tip.
        if (!ReferenceEquals(tip, _mobileBagInspectionTip) || epoch != _mobileBagInspectionTipEpoch) return;
        CloseMobileBagInspection();
    }

    private void BindMobileBagInspection(SourcePrefabView panel, MobileEquipmentState state, long bagEpoch)
    {
        if (!_mobileBagInspectionEnabled) return; // Ordinary profiles retain the original hidden row button.
        panel.SetVisible("$FightingBtn", true); panel.SetText("$FightingBtn", "测试属性");
        if (panel.Component<Label>("$FightingBtn") is { } label)
        {
            // Keep the text inside the exact original 76x30 hit rectangle.
            label.SetMeta("unity_fixed_layout", true); label.Position = new(-38, -15); label.Size = new(76, 30);
            label.AddThemeFontSizeOverride("font_size", 18);
        }
        if (panel.Bind("$FightingBtn", () =>
        {
            if (!MobileEquipmentOpen || TextFocused || !_mobileBagInspectionEnabled ||
                !ReferenceEquals(panel, _mobileEquipmentPanel) || bagEpoch != _mobileEquipmentEpoch ||
                !ReferenceEquals(state, _mobileEquipment) || !state.Active || state.Busy) return;
            OpenMobileBagInspection(state, panel, bagEpoch);
        }, "MobileBagInspectionOpen") is { } button)
        {
            button.Disabled = state.Busy; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.All;
            BindMobileBagInspectionTooltip(button, panel, state, bagEpoch);
        }
    }

    private void BindMobileBagInspectionTooltip(Button button, SourcePrefabView panel,
        MobileEquipmentState state, long bagEpoch)
    {
        // Bind once for this native entry. The original Stop hit target is unchanged.
        if (button.HasMeta("mobile_bag_inspection_tooltip_bound")) return;
        button.SetMeta("mobile_bag_inspection_tooltip_bound", true);
        const string text = "查看测试属性（NEW只读）；仅本次服务器投影，换装后手动刷新";
        var viewport = button.GetViewport(); var theme = button.Theme ??= Ui.MakeTheme();
        void Refresh()
        {
            float width = Mathf.Max(1, Mathf.Min(480, viewport.GetVisibleRect().Size.X - 32));
            var output = new System.Text.StringBuilder(); string line = "";
            var elements = System.Globalization.StringInfo.GetTextElementEnumerator(text);
            while (elements.MoveNext())
            {
                string element = elements.GetTextElement(); string next = line + element;
                if (line.Length > 0 && theme.DefaultFont.GetStringSize(next, HorizontalAlignment.Left, -1, theme.DefaultFontSize).X > width)
                { output.Append(line).Append('\n'); line = element; }
                else line = next;
            }
            button.TooltipText = output.Append(line).ToString();
        }
        void Resized()
        {
            if (!ReferenceEquals(panel, _mobileEquipmentPanel) || bagEpoch != _mobileEquipmentEpoch ||
                !ReferenceEquals(state, _mobileEquipment) || !GodotObject.IsInstanceValid(button) || !button.IsInsideTree()) return;
            bool wasVisible = button.Visible;
            button.Hide(); Refresh(); if (wasVisible) button.Show();
        }
        Refresh(); viewport.SizeChanged += Resized;
        button.TreeExiting += () => { if (GodotObject.IsInstanceValid(viewport)) viewport.SizeChanged -= Resized; };
    }

    private void OpenMobileBagInspection(MobileEquipmentState state, SourcePrefabView bag, long bagEpoch)
    {
        CloseMobileMedicineTip(); CloseMobileBagInspection();
        if (_sourceItemTip is { } old && GodotObject.IsInstanceValid(old)) old.QueueFree();
        var tip = SourcePrefabView.Create(_modal, "LegacyItemTips", exclusiveTextureLifetime: true);
        _sourceItemTip = _mobileBagInspectionTip = tip; long epoch = _mobileBagInspectionTipEpoch;
        tip.ShowRoot(); tip.SetLegacyLayerOffset(1500); tip.MouseFilter = MouseFilterEnum.Stop;
        foreach (var (_, button) in tip.Buttons()) button.Disabled = true;
        if (tip.Bind("$closeBg", () => CloseMobileBagInspectionFromTip(tip, epoch), "MobileBagInspectionClose") is { } close)
        { close.Disabled = false; close.FocusMode = FocusModeEnum.All; }
        tip.SetText("$itemName", "测试属性 · 只读"); tip.SetText("$itemClass", "NEW");
        foreach (string name in new[] { "$itemDurable", "$itemCount_Bag", "$itemCount_Bank", "$itemStack", "$gold", "$sliver", "$coin" }) tip.SetText(name, "—");
        foreach (string name in new[] { "$miJiAttr", "$LinshiEquipInfo", "$itemIcon" }) tip.SetVisible(name, false);
        tip.SetText("$itemFlagInfo", "NEW只读查询；以本次服务器回复为准");
        var grid = tip.Object("$btnGrid?") ?? throw new InvalidDataException("mobile_bag_inspection_source_actions_missing");
        var template = tip.GridTemplate(grid) ?? throw new InvalidDataException("mobile_bag_inspection_source_action_template_missing");
        template.Visible = false;
        if (tip.Component<Label>("$itemDes") is { } detail)
        {
            // Preserve the original description anchor/width; use a bounded scroll for the NEW read-only text.
            _mobileBagInspectionText = detail;
            var parent = (Control)detail.GetParent(); var position = detail.Position;
            var content = new Control { Name = "MobileBagInspectionText", Position = position, MouseFilter = MouseFilterEnum.Ignore };
            parent.AddChild(content); detail.Reparent(content, false); detail.Position = Vector2.Zero;
            _mobileBagInspectionTextScroll = tip.MakeScroll(parent, new(position, new(detail.Size.X, 220)), content, "MobileBagInspectionTextScroll");
        }
        var row = tip.CloneSubtree(template, grid); TextIn(row, "$name", "手动刷新属性");
        var refresh = FirstButton(row) ?? throw new InvalidDataException("mobile_bag_inspection_source_refresh_missing");
        _mobileBagInspectionRefresh = refresh; refresh.Name = "MobileBagInspectionRefresh";
        refresh.MouseFilter = MouseFilterEnum.Stop; refresh.FocusMode = FocusModeEnum.All;
        bool Current() => MobileBagInspectionOpen && epoch == _mobileBagInspectionTipEpoch &&
            ReferenceEquals(bag, _mobileEquipmentPanel) && bagEpoch == _mobileEquipmentEpoch &&
            ReferenceEquals(state, _mobileEquipment) && state.Active && !state.Busy && _mobileBagInspectionEnabled;
        bool dispatching = false;
        void Request()
        {
            if (dispatching || !Current() || TextFocused || _mobileBagInspectionDisplay.Waiting) return;
            long revision = state.Revision;
            dispatching = true;
            try
            {
                bool queued = MobileBagInspectionRequested?.Invoke(state) == true;
                // The callback may retire/rebuild this tip or change equipment.
                // Never write an old request's waiting state into its replacement.
                if (!Current() || state.Revision != revision) return;
                _mobileBagInspectionDisplay.Requested(state, revision, queued); RefreshMobileBagInspectionText();
            }
            finally { dispatching = false; } // This closure's latch, not the new tip's.
        }
        refresh.Pressed += Request;
        Request(); // One explicit opening click, never a timer/frame poll.
    }

    internal void ObserveMobileBagInspection(MobileEquipmentState state, MobileCombatPracticeLoadState load,
        MobileEquipmentInspection? value)
    {
        if (!MobileBagInspectionOpen)
        { if (_mobileBagInspectionTip is not null) CloseMobileBagInspection(); return; }
        _mobileBagInspectionDisplay.Observe(state, state.Revision,
            _mobileBagInspectionEnabled && state.Active && !state.Busy && ReferenceEquals(state, _mobileEquipment), load, value);
        RefreshMobileBagInspectionText();
    }

    private void RefreshMobileBagInspectionText()
    {
        if (!MobileBagInspectionOpen || _mobileBagInspectionTip is not { } tip) return;
        // The source label is reparented into the scroll content. Keep its native
        // reference: the original direct-child lookup no longer finds it.
        if (_mobileBagInspectionText is { } detail && GodotObject.IsInstanceValid(detail) &&
            detail.Text != _mobileBagInspectionDisplay.Text)
        {
            SourcePrefabView.SetSourceText(detail, _mobileBagInspectionDisplay.Text);
            if (_mobileBagInspectionTextScroll is { } scroll && GodotObject.IsInstanceValid(scroll))
            {
                scroll.RefreshBounds(); scroll.SetOffset(0);
            }
        }
        if (_mobileBagInspectionRefresh is { } button && GodotObject.IsInstanceValid(button))
            button.Disabled = _mobileBagInspectionDisplay.Waiting || !_mobileBagInspectionEnabled || _mobileEquipment is not { Active: true, Busy: false };
    }
}
