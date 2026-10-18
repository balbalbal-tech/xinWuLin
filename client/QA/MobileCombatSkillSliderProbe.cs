using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using System.Reflection;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Actual original SkillForm nodes and Viewport pointer dispatch. The six-skill
// book is synthetic already-confirmed input; no Host/RPC or rendered pixels.
public partial class MobileCombatSkillSliderProbe : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private readonly List<string> _checks = [];
    private readonly List<object> _measurements = [];
    private GameUi _ui = null!;
    private object _owner = new();
    private bool _baseline;
    private string _phase = "initial";
    private int _casts;
    private static T Field<T>(object obj, string name) => (T)obj.GetType().GetField(name, Private)!.GetValue(obj)!;
    private static void SetField(object obj, string name, object value) => obj.GetType().GetField(name, Private)!.SetValue(obj, value);
    private static IEnumerable<Node> Walk(Node root) => new[] { root }.Concat(root.GetChildren().SelectMany(Walk));
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(_phase + ":" + name); _checks.Add(_phase + ":" + name); GD.Print("SKILL_SLIDER_PASS " + _phase + ":" + name); }
    private async Task Frames(int count = 3)
    { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private void Observe(object owner) => _ui.ObserveMobileCombatHud(owner, 1, false, 1, false, 1, false, 1, false,
        "请选择当前可攻击目标", default, 1, false, 1, false, 7);
    private SourcePrefabView Panel => Field<SourcePrefabView>(_ui, "_mobileCombatSkillPanel");
    private SourceScrollRegion Scroll => Field<SourceScrollRegion>(_ui, "_mobileCombatSkillScroll");
    private static Control SourceId(SourcePrefabView panel, string id) => Walk(panel).OfType<Control>().Single(c =>
        c.HasMeta("unity_file_id") && c.GetMeta("unity_file_id").AsString() == id);
    private Control Thumb => SourceId(Panel, "1062737349233234");
    private static Vector2 Center(Control c) => c.GetGlobalTransformWithCanvas() * (c.Size / 2);
    private Vector2 ThumbPoint => Center(Thumb.GetChildren().OfType<SourcePrefabImage>().Single());
    private void Move(Vector2 point, bool down, Vector2 relative = default) => GetViewport().PushInput(new InputEventMouseMotion
    { Position = point, GlobalPosition = point, Relative = relative, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
    private void Press(Vector2 point, bool down) => GetViewport().PushInput(new InputEventMouseButton
    { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = down, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
    private Vector2 ScreenDelta(Vector2 pixels) => GetViewport().GetScreenTransform().AffineInverse().BasisXform(pixels);
    private async Task Drag(Vector2 from, Vector2 delta)
    {
        GetViewport().GuiReleaseFocus(); Move(from, false); await Frames(1); Press(from, true); await Frames(1);
        Move(from + delta, true, delta); await Frames(1); Press(from + delta, false); await Frames();
    }
    private async Task Open()
    { _ui.CloseMobileCombatSkills(); Check(_ui.ToggleMobileCombatSkills(), "production_K_toggle"); await Frames(); }
    private Vector2 RowPoint(int index)
    {
        var row = Field<List<Control>>(_ui, "_mobileCombatSkillRows")[index];
        var button = Walk(row).OfType<Button>().First(b => b.Name.ToString().StartsWith("MobileLearnedSkill", StringComparison.Ordinal));
        var rect = button.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, button.Size);
        var clip = Scroll.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, Scroll.Size);
        var hit = rect.Intersection(clip).Intersection(GetViewport().GetVisibleRect());
        Check(hit.Size.X > 20 && hit.Size.Y > 20, "actual_clipped_row_hit"); return hit.GetCenter();
    }
    private void Wheel(Vector2 point)
    {
        // Match a complete OS wheel event pair. Godot Viewport keeps each
        // pressed mouse mask until its matching release; an unpaired synthetic
        // wheel would keep the next left press captured by the old row.
        foreach (bool pressed in new[] { true, false }) GetViewport().PushInput(new InputEventMouseButton
        { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.WheelDown, Pressed = pressed }, true);
    }
    private async Task Run(Vector2I size)
    {
        _phase = size.X + "x" + size.Y; GetWindow().Size = size; await Frames(); await Open();
        Check(Panel.SourceNodeCount == 3903, "original_3903_nodes");
        var thumb = Thumb; var graphic = thumb.GetChildren().OfType<SourcePrefabImage>().Single();
        Check(graphic.Texture is AtlasTexture { Atlas: { } atlas } && atlas.GetWidth() > 0 && graphic.Size == new Vector2(32,32), "actual_original_thumb_texture_32");
        var fg = SourceId(Panel, "1621432279273718");
        var raw = Panel.SerializedNode(fg).GetProperty("components")[0].GetProperty("rect");
        Check(raw[3].GetSingle() == 390 && Scroll.Maximum > 0, "original_390_travel_and_real_overflow");
        Check(GetViewport().GetVisibleRect().HasPoint(ThumbPoint), "thumb_in_actual_viewport");
        var original = thumb.Position; var point = ThumbPoint; float maximum = Scroll.Maximum;
        float scale = (GetViewport().GetScreenTransform() * thumb.GetGlobalTransformWithCanvas()).Scale.Y;
        await Drag(point, ScreenDelta(new Vector2(0, -12)));
        Check(_ui.MobileCombatSkillsOpen, "thumb_gesture_keeps_panel_open");
        float expected = maximum * 12 / (scale * 390);
        _measurements.Add(new { size = size.ToString(), baseline = _baseline, maximum, scale, expectedOffset = expected,
            actualOffset = Scroll.Offset, thumbBefore = original.ToString(), thumbAfter = thumb.Position.ToString() });
        if (_baseline)
        {
            Check(Scroll.Offset == 0 && thumb.Position == original, "baseline_real_thumb_drag_unbound");
            Wheel(RowPoint(0)); await Frames();
            Check(Scroll.Offset > 0 && thumb.Position == original, "baseline_wheel_scroll_does_not_update_original_thumb");
            _ui.CloseMobileCombatSkills(); await Frames(); return;
        }
        Check(Math.Abs(Scroll.Offset - expected) < .2f && thumb.Position.Y < original.Y, "foreground_drag_matches_actual_scale_and_source_direction");
        var page = Panel.Object("$jiBenPage?")!; var choice = SourcePrefabView.ChildNamed(page, "$SpellChoseForm?")!;
        Check(!choice.Visible && _casts == 0, "thumb_does_not_select_or_cast");
        point = ThumbPoint; float offset = Scroll.Offset;
        await Drag(point + ScreenDelta(new Vector2(2, 2)), Vector2.Zero);
        Check(Scroll.Offset == offset, "foreground_press_preserves_grab_offset");
        Wheel(RowPoint(0)); await Frames();
        float value = Scroll.Offset / Scroll.Maximum;
        Check(Scroll.Offset > offset && Math.Abs(thumb.Position.Y - MathF.Round(178 - 390 * value)) < .1f,
            "wheel_updates_same_original_thumb_bidirectionally");
        // Use actual original mFG endpoints, five source units beyond the
        // travel for clamping, while remaining inside this real viewport.
        // An arbitrary 500-screen-pixel gesture can leave the OS/window area.
        var topPoint = fg.GetGlobalTransformWithCanvas() * new Vector2(0, -200);
        var bottomPoint = fg.GetGlobalTransformWithCanvas() * new Vector2(0, 200);
        var legacyTarget = ThumbPoint + ScreenDelta(new Vector2(0, -500));
        GD.Print($"SKILL_SLIDER_ENDPOINT_INPUT from={ThumbPoint} old500Target={legacyTarget} oldInside={GetViewport().GetVisibleRect().HasPoint(legacyTarget)} top={topPoint} bottom={bottomPoint} viewport={GetViewport().GetVisibleRect()}");
        Check(GetViewport().GetVisibleRect().HasPoint(topPoint) && GetViewport().GetVisibleRect().HasPoint(bottomPoint), "source_endpoint_pointer_stays_inside_viewport");
        await Drag(ThumbPoint, topPoint - ThumbPoint);
        GD.Print($"SKILL_SLIDER_ENDPOINT_RESULT top offset={Scroll.Offset} maximum={Scroll.Maximum} thumb={thumb.Position}");
        Check(Scroll.AtBottom && thumb.Position.Y == -212, "thumb_clamps_to_source_top_at_list_bottom");
        await Drag(ThumbPoint, bottomPoint - ThumbPoint);
        GD.Print($"SKILL_SLIDER_ENDPOINT_RESULT bottom offset={Scroll.Offset} maximum={Scroll.Maximum} thumb={thumb.Position}");
        Check(Scroll.Offset == 0 && thumb.Position.Y == 178, "thumb_clamps_to_source_bottom_at_list_top");
        // Keep the current skill choice and shortcut epoch callbacks unchanged.
        await Drag(RowPoint(0), Vector2.Zero); Check(choice.Visible, "original_row_short_click_opens_choice");
        var destination = Walk(choice).OfType<Button>().Single(b => b.Name == "MobileCombatBindSlot2");
        var book = Field<MobileCombatShortcutBook>(_ui, "_mobileCombatShortcuts"); long epoch = book.Epoch;
        await Drag(Center(destination), Vector2.Zero);
        Check(book.Epoch > epoch && book.Resolve(1) == 35 && _casts == 0, "original_destination_click_swaps_without_cast");
        Check(!choice.Visible && _ui.MobileCombatSkillsOpen, "confirmed_swap_rebuild_closes_choice_and_keeps_panel");
        await Drag(ThumbPoint, ScreenDelta(new Vector2(0, -12)));
        Check(Scroll.Offset > 0 && _casts == 0, "binding_survives_real_row_rebuild_and_new_epoch");
        // A scale change must cancel a gesture instead of reinterpreting pixels.
        point = ThumbPoint; Move(point, false); Press(point, true); await Frames(1); offset = Scroll.Offset;
        Panel.GetNode<Control>("SourceCanvas").Scale *= .9f; await Frames();
        Move(point + ScreenDelta(new Vector2(0,-12)), true); Press(point, false); await Frames();
        Check(Scroll.Offset == offset, "midgesture_transform_change_cancels");
        await Open(); point = ThumbPoint; Move(point, false); Press(point, true); await Frames(1);
        _ui.CloseMobileCombatSkills(); await Frames(); Press(point, false); await Frames();
        Check(!_ui.MobileCombatSkillsOpen && !_ui.ModalOpen, "close_revokes_captured_thumb");
        await Open(); point = ThumbPoint; Move(point, false); Press(point, true); await Frames(1);
        _owner = new object(); Observe(_owner); await Frames(); Move(point, true); Press(point, false); await Frames();
        Check(!_ui.MobileCombatSkillsOpen && _casts == 0 && book.Resolve(0) == 35, "owner_change_revokes_old_thumb_and_shortcut_epoch");
    }
    public override async void _Ready()
    {
        try
        {
            _baseline = OS.GetEnvironment("MOBILE_SKILL_SLIDER_MODE") == "baseline";
            Check(DisplayServer.GetName() == "headless", "actual_headless_nodes_only"); GetWindow().ContentScaleSize = Vector2I.Zero;
            _ui = new GameUi { WantedEnvelopeProbeOnly = true }; AddChild(_ui); _ui.SetProcess(false);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(_ui, false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(_ui, "adventure"); _ui.Theme = Ui.MakeTheme(); Ui.Fill(_ui);
            var page = new Control { Name = "ProbePage", MouseFilter = Control.MouseFilterEnum.Ignore };
            var modal = new Control { Name = "ProbeModal", Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
            _ui.AddChild(page); Ui.Fill(page); _ui.AddChild(modal); Ui.Fill(modal); SetField(_ui, "_page", page); SetField(_ui, "_modal", modal);
            _ui.MobileCombatCastRequested += _ => _casts++; Observe(_owner); await Frames();
            foreach (var size in new[] { new Vector2I(1440, 900), new Vector2I(960, 600) }) await Run(size);
            _ui.ResetMobileCombatHud(); await Frames(); Check(_casts == 0, "no_casts_from_slider_checks");
            string output = OS.GetEnvironment("MOBILE_SKILL_SLIDER_OUTPUT");
            if (output.Length > 0) { Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "result.json"), JsonSerializer.Serialize(new { passed = true, baseline = _baseline, checks = _checks, measurements = _measurements, scope = "Original retained nodes, Viewport pointer; synthetic learned book; no network or pixels" }, new JsonSerializerOptions { WriteIndented = true })); }
            GD.Print("SKILL_SLIDER_COMPLETE mode=" + (_baseline ? "baseline" : "fixed") + " checks=" + _checks.Count); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("SKILL_SLIDER_FAILURE phase=" + _phase + " " + error); GetTree().Quit(1); }
    }
}
