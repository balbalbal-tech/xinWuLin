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
    private long _mobileBagInspectionTipEpoch;
    private bool MobileBagInspectionOpen => MobileEquipmentOpen && _mobileBagInspectionTip is { } tip &&
        GodotObject.IsInstanceValid(tip) && !tip.IsQueuedForDeletion() && ReferenceEquals(tip, _sourceItemTip);

    private void ResetMobileBagInspection()
    { CloseMobileBagInspection(); _mobileBagInspectionEnabled = false; }

    private void CloseMobileBagInspection()
    {
        ++_mobileBagInspectionTipEpoch; _mobileBagInspectionDisplay.Reset(); _mobileBagInspectionRefresh = null;
        if (_mobileBagInspectionTip is { } tip && GodotObject.IsInstanceValid(tip))
        {
            if (ReferenceEquals(tip, _sourceItemTip)) _sourceItemTip = null;
            if (!tip.IsQueuedForDeletion()) tip.QueueFree();
        }
        _mobileBagInspectionTip = null;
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
            button.Disabled = state.Busy; button.MouseFilter = MouseFilterEnum.Stop; button.FocusMode = FocusModeEnum.None;
            button.TooltipText = "查看测试属性（NEW只读）；仅本次服务器投影，换装后手动刷新";
        }
    }

    private void OpenMobileBagInspection(MobileEquipmentState state, SourcePrefabView bag, long bagEpoch)
    {
        CloseMobileMedicineTip(); CloseMobileBagInspection();
        if (_sourceItemTip is { } old && GodotObject.IsInstanceValid(old)) old.QueueFree();
        var tip = SourcePrefabView.Create(_modal, "LegacyItemTips", exclusiveTextureLifetime: true);
        _sourceItemTip = _mobileBagInspectionTip = tip; long epoch = _mobileBagInspectionTipEpoch;
        tip.ShowRoot(); tip.SetLegacyLayerOffset(1500); tip.MouseFilter = MouseFilterEnum.Stop;
        foreach (var (_, button) in tip.Buttons()) button.Disabled = true;
        if (tip.Bind("$closeBg", CloseMobileBagInspection, "MobileBagInspectionClose") is { } close) close.Disabled = false;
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
            var parent = (Control)detail.GetParent(); var position = detail.Position;
            var content = new Control { Name = "MobileBagInspectionText", Position = position, MouseFilter = MouseFilterEnum.Ignore };
            parent.AddChild(content); detail.Reparent(content, false); detail.Position = Vector2.Zero;
            tip.MakeScroll(parent, new(position, new(detail.Size.X, 220)), content, "MobileBagInspectionTextScroll");
        }
        var row = tip.CloneSubtree(template, grid); TextIn(row, "$name", "手动刷新属性");
        var refresh = FirstButton(row) ?? throw new InvalidDataException("mobile_bag_inspection_source_refresh_missing");
        _mobileBagInspectionRefresh = refresh; refresh.Name = "MobileBagInspectionRefresh";
        refresh.MouseFilter = MouseFilterEnum.Stop; refresh.FocusMode = FocusModeEnum.None;
        bool Current() => MobileBagInspectionOpen && epoch == _mobileBagInspectionTipEpoch &&
            ReferenceEquals(bag, _mobileEquipmentPanel) && bagEpoch == _mobileEquipmentEpoch &&
            ReferenceEquals(state, _mobileEquipment) && state.Active && !state.Busy && _mobileBagInspectionEnabled;
        void Request()
        {
            if (!Current() || TextFocused || _mobileBagInspectionDisplay.Waiting) return;
            bool queued = MobileBagInspectionRequested?.Invoke(state) == true;
            _mobileBagInspectionDisplay.Requested(state, state.Revision, queued); RefreshMobileBagInspectionText();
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
        tip.SetText("$itemDes", _mobileBagInspectionDisplay.Text);
        if (_mobileBagInspectionRefresh is { } button && GodotObject.IsInstanceValid(button))
            button.Disabled = _mobileBagInspectionDisplay.Waiting || !_mobileBagInspectionEnabled || _mobileEquipment is not { Active: true, Busy: false };
    }
}
