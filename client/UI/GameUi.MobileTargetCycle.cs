using Godot;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Action? MobileTargetCycleRequested;
    private SourcePrefabView? _mobileTargetCycleHud;
    private Control? _mobileTargetCycleRoot;
    private Button? _mobileTargetCycleButton;
    private bool _mobileTargetCycleAvailable;
    private void BindMobileTargetCycle(SourcePrefabView hud, Control regions)
    {
        ResetMobileTargetCycleHud();
        if (hud.Object("$TargetBtn") is not { } root || hud.Component<Button>("$TargetBtn") is not { } button ||
            hud.Component<SourcePrefabImage>("$TargetOff")?.Texture is null) return;
        _mobileTargetCycleHud = hud; _mobileTargetCycleRoot = root; _mobileTargetCycleButton = button;
        root.Reparent(regions, false); root.Scale = Vector2.One; root.Rotation = 0;
        Ui.Anchor(root, LayoutPreset.BottomRight, new(-184, -230), new(160, 100));
        foreach (string name in new[] { "$TargetOff", "$TargetOn" })
        {
            if (hud.Object(name) is { } graphic) Ui.Anchor(graphic, LayoutPreset.TopLeft, new(48, 0), new(64, 64));
            if (hud.Component<SourcePrefabImage>(name) is { } image) image.PreserveAspect = true;
        }
        var caption = new Label { Name = "MobileTargetCycleCaption", Text = "切换练习目标", Position = new(0, 70), Size = new(160, 28),
            HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        caption.AddThemeFontOverride("font", hud.Component<Label>("$playerName")!.GetThemeFont("font"));
        caption.AddThemeFontSizeOverride("font_size", 20); caption.AddThemeColorOverride("font_outline_color", Colors.Black);
        caption.AddThemeConstantOverride("outline_size", 3); root.AddChild(caption);
        button.Name = "MobilePracticeTargetCycle"; button.FocusMode = FocusModeEnum.None;
        button.MouseFilter = MouseFilterEnum.Stop; button.TooltipText = "NEW测试便利：循环当前视野已同步、存活的练习怪；仅选择，不移动、不攻击。";
        button.Pressed += () =>
        {
            if (!ReferenceEquals(_mobileTargetCycleHud, hud) || !ReferenceEquals(_adventureHud, hud) ||
                !_mobileTargetCycleAvailable || Page != "adventure" || ModalOpen || TextFocused || !button.IsVisibleInTree()) return;
            MobileTargetCycleRequested?.Invoke();
        };
        ObserveMobileTargetCycle(false, false);
    }
    internal void ObserveMobileTargetCycle(bool available, bool selected)
    {
        _mobileTargetCycleAvailable = available && Page == "adventure" && !ModalOpen && !TextFocused &&
            _adventureHudMenu?.Visible != true && ReferenceEquals(_mobileTargetCycleHud, _adventureHud);
        if (_mobileTargetCycleRoot is { } root && GodotObject.IsInstanceValid(root)) root.Visible = _mobileTargetCycleAvailable;
        if (_mobileTargetCycleButton is { } button && GodotObject.IsInstanceValid(button)) button.Disabled = !_mobileTargetCycleAvailable;
        if (_mobileTargetCycleHud is { } hud && GodotObject.IsInstanceValid(hud) && !hud.IsQueuedForDeletion())
        { hud.SetVisible("$TargetOff", !selected); hud.SetVisible("$TargetOn", selected); }
    }
    private void ResetMobileTargetCycleHud()
    {
        if (_mobileTargetCycleRoot is { } root && GodotObject.IsInstanceValid(root)) root.Visible = false;
        _mobileTargetCycleHud = null; _mobileTargetCycleRoot = null; _mobileTargetCycleButton = null; _mobileTargetCycleAvailable = false;
    }
}
