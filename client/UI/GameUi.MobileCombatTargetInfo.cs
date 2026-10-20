using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileCombatTargetInfoSource, _mobileCombatTargetInfoOwnerHud;
    private Control? _mobileCombatTargetInfoBar;
    internal void ClearMobileCombatTargetInfo()
    {
        if (_mobileCombatTargetInfoBar is { } bar && GodotObject.IsInstanceValid(bar) && !bar.IsQueuedForDeletion())
        {
            bar.Visible = false;
            if (_mobileCombatTargetInfoSource is { } source && GodotObject.IsInstanceValid(source) && !source.IsQueuedForDeletion())
            { source.Visible = false; source.SetText("$BossNamelab", ""); source.SetText("$boxmpLbl", ""); }
        }
    }
    internal void ObserveMobileCombatTargetInfo(MobileCombatTargetInfo? info)
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure" || _mobileHudMap is null || info is null ||
            _adventureHud is not { } hud || !GodotObject.IsInstanceValid(hud) || hud.IsQueuedForDeletion())
        { ClearMobileCombatTargetInfo(); return; }
        if (!ReferenceEquals(_mobileCombatTargetInfoOwnerHud, hud) || _mobileCombatTargetInfoSource is not { } held ||
            !GodotObject.IsInstanceValid(held) || held.IsQueuedForDeletion())
        {
            ClearMobileCombatTargetInfo();
            if (_mobileCombatTargetInfoSource is { } old && GodotObject.IsInstanceValid(old) && !old.IsQueuedForDeletion())
            { old.GetParent()?.RemoveChild(old); old.QueueFree(); }
            // The active mobile HUD is the separate UGUI MainWindow and has
            // no Boss bar. Own an independent retained legacy view, exactly as
            // the mobile skill HUD does; never modify another Boss consumer.
            var view = SourcePrefabView.Create(_page, "LegacyMainWindow", exclusiveTextureLifetime: true);
            _mobileCombatTargetInfoSource = view; _mobileCombatTargetInfoOwnerHud = hud;
            view.RetainOnlySubtrees("$myBossSlider");
            var legacyRoot = view.Object("MainWindow") ?? throw new InvalidDataException("mobile_target_info_legacy_root_missing");
            var bar = view.Object("$myBossSlider") ?? throw new InvalidDataException("mobile_target_info_bar_missing");
            foreach (var (_, button) in view.Buttons())
            { button.Disabled = true; button.MouseFilter = MouseFilterEnum.Ignore; button.FocusMode = FocusModeEnum.None; }
            bar.Reparent(legacyRoot, false); bar.Rotation = 0; bar.SetAnchorsPreset(LayoutPreset.TopLeft);
            bar.MouseFilter = MouseFilterEnum.Ignore; _mobileCombatTargetInfoBar = bar;
            if (view.Object("$BossNamelab") is { } name) name.Position = new Vector2(0, -132);
            if (view.Object("$boxmpLbl") is { } health) health.Position = new Vector2(0, -87);
        }
        var pane = _mobileCombatTargetInfoSource!;
        var root = pane.Object("MainWindow")!;
        var current = _mobileCombatTargetInfoBar!;
        pane.SetVisible("$BossNamelab", true); pane.SetVisible("$boxmpLbl", true);
        pane.SetText("$BossNamelab", MobileCombatTargetFeedbackText.Name(info));
        pane.SetText("$boxmpLbl", MobileCombatTargetFeedbackText.Health(info));
        pane.SetFill("$myBossSlider/fg", info.Ratio);
        current.TooltipText = info.Name + " · 气血 " + info.HealthText + "（服务器当前记录）\nNEW所选战斗目标信息栏，复用原Boss外观；目标死亡或离场即解除，重生后须重新选择。";
        var toScreen = GetViewport().GetScreenTransform();
        var viewport = toScreen * GetViewport().GetVisibleRect();
        var source = toScreen * root.GetGlobalTransformWithCanvas();
        float sourceScale = source.X.Length();
        if (!float.IsFinite(sourceScale) || sourceScale <= 0 || viewport.Size.X <= 48)
        { ClearMobileCombatTargetInfo(); return; }
        // NEW desktop placement below the existing owner/resource HUD. The
        // original bar/text art is reused, not the original Boss eligibility.
        float scale = Math.Min(560, viewport.Size.X - 48) / (738 * sourceScale);
        current.Scale = Vector2.One * scale;
        current.Position = source.AffineInverse() * new Vector2(viewport.Position.X + viewport.Size.X / 2, viewport.Position.Y + 280)
            - new Vector2(0, -90) * scale;
        pane.Visible = true; current.Visible = true;
    }
}
