using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.QA;

// Independent resize fixture. Same old HUD donor, same controlled snapshot/owner.
// Existing published 3/16/3 is not included in this new 2/14/4 proposal.
// Skips GameUi login construction, not HUD construction. No BusinessMain, packets,
// real account state, authoritative resource calculation, Store or GPU claim.
public partial class MobileCombatSlotHintProbe : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private readonly List<string> checks = new();
    private GameUi ui = null!;
    private Control modal = null!;
    private readonly List<int> casts = new();
    private int mousePairs;
    private static T Field<T>(object value, string name) => (T)value.GetType().GetField(name, Private)!.GetValue(value)!;
    private static IEnumerable<Node> Nodes(Node node) => new[] { node }.Concat(node.GetChildren().SelectMany(Nodes));
    private Dictionary<int, Control> Slots => Field<Dictionary<int, Control>>(ui, "_mobileCombatSlots");
    // The source slot has both its root collider and an icon collider. Production
    // intentionally gives both the same cast name/callback. Select the exact
    // authored icon role, never the first match or a button with expected text.
    private Button ButtonFor(int id)
    {
        var role = id switch
        {
            35 => ("BaseSkill1", "1568766027493991", "1332188777777029", "1703365900011871", "1323043809134354", "114441698080873712"),
            36 => ("BaseSkill2", "1248336973270442", "1991048215088151", "1653795794159909", "1028421144141930", "114749325240967367"),
            46 => ("BaseSkill3", "1845193006668701", "1013535181430138", "1645275060585611", "1412776099439374", "114740308112412113"),
            39 => ("BaseSkill4", "1070172822830370", "1705126508864512", "1014393275767046", "1808890765933261", "114540125570297286"),
            38 => ("BaseSkill5", "1312836910133749", "1965742239548656", "1239683773158412", "1453792231252287", "114481627686467846"),
            41 => ("BaseSkillT1", "1931112279414853", "1305602796544144", "1409697078222538", "1697390079980026", "114471713566475744"),
            _ => throw new InvalidDataException("unexpected_source_slot_id")
        };
        var source = Field<SourcePrefabView>(ui, "_mobileCombatHud");
        if (!GodotObject.IsInstanceValid(source) || source.IsQueuedForDeletion() ||
            source.SourcePath != "Assets/Resources/MainWindow.prefab" || source.SourceNodeCount != 1085)
            throw new InvalidDataException("current_source_slot_owner");
        var slot = source.Objects(role.Item1).Single();
        if (!ReferenceEquals(slot, Slots[id]) || slot.GetMeta("unity_file_id").AsString() != role.Item2)
            throw new InvalidDataException("current_exact_source_slot");
        Control Child(Control parent, string name, string fileId)
        {
            var child = parent.GetChildren().OfType<Control>().Single(c =>
                c.HasMeta("unity_name") && c.GetMeta("unity_name").AsString() == name);
            if (!GodotObject.IsInstanceValid(child) || child.IsQueuedForDeletion() ||
                child.GetMeta("unity_file_id").AsString() != fileId)
                throw new InvalidDataException("exact_source_role:" + name);
            return child;
        }
        var background = Child(slot, "iconBg", role.Item3);
        var mask = Child(background, "iconMask", role.Item4);
        var icon = Child(mask, "$Icon", role.Item5);
        var serializedButton = source.SerializedNode(icon).GetProperty("components").EnumerateArray().Single(c =>
            c.TryGetProperty("kind", out var kind) && kind.GetString() == "button");
        if (serializedButton.GetProperty("id").GetString() != role.Item6)
            throw new InvalidDataException("exact_icon_collider_component");
        var button = icon.GetChildren().OfType<Button>().Single();
        var rootButton = slot.GetChildren().OfType<Button>().Single();
        var allButtons = Nodes(slot).OfType<Button>().ToArray();
        if (allButtons.Length != 2 || !allButtons.Contains(rootButton) || !allButtons.Contains(button) ||
            ReferenceEquals(rootButton, button) || button is not SourceDepthButton authored ||
            !ReferenceEquals(authored.SourceView, source) || !GodotObject.IsInstanceValid(button) ||
            button.IsQueuedForDeletion() || button.Name != "MobileCombatCast" + id ||
            !button.IsVisibleInTree() || button.Disabled)
            throw new InvalidDataException("two_original_colliders_exact_current_icon_button");
        return button;
    }
    private static MobileCombatHudHint Hint(Button button) => button.GetNode<MobileCombatHudHint>("MobileCombatLiveHint");
    private static PanelContainer Panel(Button button) => Hint(button).GetNode<PanelContainer>("SkillHintPanel");
    private static string Displayed(Button button) => Panel(button).GetNode<Label>("SkillHintText").Text;
    private static bool Affirmative(string text) => text.Contains("本技能：点击提交一次施放。");
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); checks.Add(name); GD.Print("CHECK HUD_RESIZE " + name); }
    private async Task Frames(int count = 3)
    { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static readonly MethodInfo ObserveMethod = typeof(GameUi).GetMethod("ObserveMobileCombatHud", Private, null,
        new[] { typeof(object), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(string), typeof(MobileCombatCooldownSnapshot), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(long?) }, null)
        ?? throw new InvalidDataException("exact_observe_signature");
    private static readonly MethodInfo ResetMethod = typeof(GameUi).GetMethod("ResetMobileCombatHud", Private, null, new[] { typeof(bool) }, null)
        ?? throw new InvalidDataException("exact_reset_signature");
    private static void InvokeActual(MethodInfo method, GameUi target, params object?[] values)
    { try { method.Invoke(target, values); } catch (TargetInvocationException e) { throw e.InnerException ?? e; } }
    private void ResetActual() => InvokeActual(ResetMethod, ui, false);
    private void Observe(object owner, IReadOnlySet<int> allowed, string status, long? mp = 7, MobileCombatCooldownSnapshot? cooldown = null) =>
        InvokeActual(ObserveMethod, ui, owner, 1, allowed.Contains(35), 1, allowed.Contains(36), 1, allowed.Contains(46),
            1, allowed.Contains(39), status, cooldown ?? new MobileCombatCooldownSnapshot(true, 0, 1000), 1, allowed.Contains(38), 1, allowed.Contains(41), mp);
    // Public engine input path, once per event. No direct PushInput mirror.
    private sealed record RoutedMouse(string Kind, float X, float Y, float GlobalX, float GlobalY, long WindowId, int Button, bool Pressed);
    private readonly List<RoutedMouse> submittedInputs = new(), observedInputs = new();
    private Window? inputWindow;
    private string? inputRouteFailure;
    private static RoutedMouse Sample(InputEventMouse mouse) => mouse switch
    {
        InputEventMouseMotion => new("motion", mouse.Position.X, mouse.Position.Y, mouse.GlobalPosition.X, mouse.GlobalPosition.Y, mouse.WindowId, 0, false),
        InputEventMouseButton b => new("button", b.Position.X, b.Position.Y, b.GlobalPosition.X, b.GlobalPosition.Y, b.WindowId, (int)b.ButtonIndex, b.Pressed),
        _ => throw new InvalidDataException("unexpected_mouse_event_type")
    };
    private void ObserveRootInput(InputEvent value)
    {
        if (value is not InputEventMouse mouse) return;
        try
        {
            if (observedInputs.Count >= 16 || observedInputs.Count >= submittedInputs.Count || Sample(mouse) != submittedInputs[observedInputs.Count])
            { inputRouteFailure = "duplicate_unsubmitted_or_changed_root_mouse"; return; }
            observedInputs.Add(Sample(mouse));
        }
        catch (Exception e) { inputRouteFailure = e.GetType().Name + ":" + e.Message; }
        // Observer only: never handles, forwards or injects an event.
    }
    private Window CurrentInputWindow(Button button)
    {
        var root = GetTree().Root;
        if (!ReferenceEquals(inputWindow, root) || !ReferenceEquals(GetViewport(), root) ||
            !ReferenceEquals(ui.GetParent(), this) || !ReferenceEquals(ui.GetViewport(), root) ||
            !ReferenceEquals(button.GetViewport(), root) || !ReferenceEquals(Hint(button).GetViewport(), root) ||
            !ReferenceEquals(Field<SourcePrefabView>(ui, "_mobileCombatHud").GetViewport(), root) ||
            root.Size != expectedWindowSize || root.ContentScaleSize != Vector2I.Zero ||
            root.GetVisibleRect() != new Rect2(Vector2.Zero, new Vector2(expectedWindowSize.X, expectedWindowSize.Y)) ||
            root.GetFinalTransform() != Transform2D.Identity || root.GetScreenTransform() != Transform2D.Identity ||
            DisplayServer.HasFeature(DisplayServer.Feature.Mouse) || Input.EmulateTouchFromMouse || inputRouteFailure is not null)
            throw new InvalidDataException("exact_root_window_public_input_context");
        return root;
    }
    private void InjectMouse(Button button, InputEventMouse mouse)
    {
        var root = CurrentInputWindow(button); mouse.WindowId = root.GetWindowId();
        if (submittedInputs.Count >= 16) throw new InvalidDataException("bounded_public_input_count");
        submittedInputs.Add(Sample(mouse)); Input.ParseInputEvent(mouse);
    }
    private void RequireRouted()
    {
        if (inputRouteFailure is not null || observedInputs.Count != submittedInputs.Count || !observedInputs.SequenceEqual(submittedInputs))
            throw new InvalidDataException("single_normal_window_dispatch:" + inputRouteFailure);
    }

    private static readonly Vector2I OriginalSize = new(1440, 900), SmallSize = new(960, 540);
    private Vector2I expectedWindowSize = OriginalSize;
    private readonly object owner = new();
    private readonly HashSet<int> allowed = new() { 35 };
    private const string Status = "当前目标：resize受控目标。\nNEW练习资源 Gas：1/10（受控显示输入）\nNEW大须弥窗口未确认或已关闭。";
    private readonly MobileCombatCooldownSnapshot cooldown = new(true, 0, 1000);
    private string phase = "setup";
    private readonly List<object> resizeSignals = new(), observations = new();
    private SourcePrefabView originalSource = null!;
    private Button originalBlocked = null!;
    private MobileCombatHudHint originalHint = null!;
    private int observationBytes;
    private bool inputUnsubscribed, resizeUnsubscribed, uiFreed;
    private static readonly MethodInfo PointerInsideMethod = typeof(MobileCombatHudHint).GetMethod("PointerInsideCurrentOwner", Private, null,
        new[] { typeof(Vector2) }, null) ?? throw new InvalidDataException("exact_readonly_pointer_signature");
    private void ProjectCurrent() => Observe(owner, allowed, Status, 7, cooldown);
    private bool PointerInside(Button button) => (bool)PointerInsideMethod.Invoke(Hint(button), new object[] { GetTree().Root.GetMousePosition() })!;
    private static float[] Point(Vector2 p) => new[] { p.X, p.Y };
    private static float[] Rect(Rect2 r) => new[] { r.Position.X, r.Position.Y, r.Size.X, r.Size.Y };
    private static Rect2 ActualRect(Control c) => c.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, c.Size);
    private static bool Finite(Rect2 r) => float.IsFinite(r.Position.X) && float.IsFinite(r.Position.Y) &&
        float.IsFinite(r.Size.X) && float.IsFinite(r.Size.Y) && r.Size.X > 0 && r.Size.Y > 0;
    private static bool Bounded(Rect2 outer, Rect2 inner, float margin = 0) => Finite(inner) &&
        inner.Position.X >= outer.Position.X + margin && inner.Position.Y >= outer.Position.Y + margin &&
        inner.End.X <= outer.End.X - margin && inner.End.Y <= outer.End.Y - margin;
    private bool SameOwnerAndSnapshot() => ReferenceEquals(Field<object>(ui, "_mobileCombatHudOwner"), owner) &&
        ReferenceEquals(Field<SourcePrefabView>(ui, "_mobileCombatHud"), originalSource) &&
        ReferenceEquals(ButtonFor(41), originalBlocked) && ReferenceEquals(Hint(originalBlocked), originalHint) &&
        Slots.Count == 6 && Field<HashSet<int>>(ui, "_mobileCombatCastable").SetEquals(allowed) &&
        Affirmative(Slots[35].TooltipText) && !Affirmative(Slots[41].TooltipText) &&
        Slots[41].TooltipText.Contains("本技能当前不可提交") && Slots[46].TooltipText.Contains("MP不足（服务器记录7，需要8）") &&
        Slots.Values.All(slot => slot.TooltipText.Contains("resize受控目标")) &&
        Field<string>(originalHint, "_raw") == Slots[41].TooltipText;
    private bool CurrentEligibility(Button button)
    {
        var hint = Hint(button);
        var blocked = (Func<bool>?)typeof(MobileCombatHudHint).GetProperty("PresentationBlocked", Private)!.GetValue(hint);
        return ReferenceEquals(GetTree().Root.GuiGetHoveredControl(), button) && PointerInside(button) &&
            button.IsVisibleInTree() && hint.IsVisibleInTree() && !button.Disabled && !button.IsQueuedForDeletion() &&
            Field<bool>(hint, "_applicationFocused") && Field<bool>(hint, "_windowFocused") &&
            Field<string>(hint, "_raw").Length > 0 && blocked?.Invoke() != true;
    }
    private sealed record GlyphRect(int Position, int CodePoint, float[] Bounds);
    private sealed record TextProof(string CurrentRaw, string ExpectedDisplay, string Displayed,
        bool ExactCurrentText, bool FullLabelLines, bool AllGlyphsBounded, bool FontMatches,
        int FontSize, float[] LabelRect, List<GlyphRect> Glyphs)
    {
        public bool Safe => ExactCurrentText && FullLabelLines && AllGlyphsBounded && FontMatches && Glyphs.Count > 0;
    }
    private readonly List<object> visibleTextEvidence = new();
    private string ExpectedCurrentDisplay(Button button, string raw, int size)
    {
        // Exact published MobileCombatHudHint.Fit wrapping rule, evaluated read-only
        // at the actually selected font/size and current viewport. Does not call Fit.
        var panel = Panel(button); var viewport = GetTree().Root.GetVisibleRect();
        var font = button.GetThemeFont("font", "TooltipLabel");
        float contentWidth = viewport.Size.X - 16 - panel.GetThemeStylebox("panel").GetMinimumSize().X;
        float width = Math.Max(1, Math.Min(480, Math.Min(viewport.Size.X - 32, contentWidth)));
        var output = new System.Text.StringBuilder(); string line = "";
        var elements = System.Globalization.StringInfo.GetTextElementEnumerator(raw);
        while (elements.MoveNext())
        {
            string element = elements.GetTextElement();
            if (element is "\n" or "\r" or "\r\n") { output.Append(line).Append('\n'); line = ""; continue; }
            string next = line + element;
            if (line.Length > 0 && font.GetStringSize(next, HorizontalAlignment.Left, -1, size).X > width)
            { output.Append(line).Append('\n'); line = element; }
            else line = next;
        }
        return output.Append(line).ToString();
    }
    private TextProof InspectVisibleText(Button button)
    {
        // Scope is the exact current skill41 target in this finite resize fixture.
        // GetCharacterBounds uses label-local positions. These controlled strings
        // are BMP-only; fail closed on surrogates instead of guessing UTF-32 indices.
        if (!ReferenceEquals(button, ButtonFor(41)) || !Panel(button).Visible || !Field<bool>(Hint(button), "_fits"))
            throw new InvalidDataException("visible_current41_text_proof_only");
        var panel = Panel(button); var label = panel.GetNode<Label>("SkillHintText");
        string raw = Slots[41].TooltipText; string displayed = label.Text;
        if (raw.Length > 1024 || displayed.Length > 1024 || raw.Any(char.IsSurrogate) || displayed.Any(char.IsSurrogate))
            throw new InvalidDataException("bounded_BMP_text_index_scope");
        int size = label.GetThemeFontSize("font_size");
        string expected = ExpectedCurrentDisplay(button, raw, size);
        var transform = label.GetGlobalTransformWithCanvas();
        var labelRect = ActualRect(label); var panelRect = ActualRect(panel); var viewport = GetTree().Root.GetVisibleRect();
        var glyphs = new List<GlyphRect>(); bool allBounded = Finite(labelRect) && Bounded(panelRect, labelRect) && Bounded(viewport, labelRect);
        for (int i = 0; i < displayed.Length; i++)
        {
            if (char.IsWhiteSpace(displayed[i])) continue;
            var local = label.GetCharacterBounds(i); var global = transform * local;
            bool contained = Finite(local) && Bounded(labelRect, global) && Bounded(panelRect, global) && Bounded(viewport, global);
            allBounded &= contained; glyphs.Add(new GlyphRect(i, displayed[i], Rect(global)));
        }
        int originalSize = Math.Max(1, button.GetThemeFontSize("font_size", "TooltipLabel"));
        bool fontMatches = label.GetThemeFont("font").GetInstanceId() == button.GetThemeFont("font", "TooltipLabel").GetInstanceId() &&
            size >= Math.Min(originalSize, 12) && size <= originalSize;
        return new TextProof(raw, expected, displayed,
            Field<string>(Hint(button), "_raw") == raw && displayed == expected,
            !label.ClipText && label.VisibleCharacters == -1 && label.GetLineCount() > 0 && label.GetVisibleLineCount() == label.GetLineCount(),
            allBounded, fontMatches, size, Rect(labelRect), glyphs);
    }
    private bool CurrentHintSafe(Button button, bool affirmative, bool requireVisible = false)
    {
        var hint = Hint(button); var panel = Panel(button); bool eligible = CurrentEligibility(button);
        if (requireVisible && (!eligible || !Field<bool>(hint, "_fits") || !panel.Visible)) return false;
        if (!eligible) return !panel.Visible;
        if (!Field<bool>(hint, "_fits")) return !panel.Visible && Displayed(button).Length == 0;
        var label = panel.GetNode<Label>("SkillHintText");
        string displayed = Displayed(button);
        return panel.Visible && panel.IsVisibleInTree() && label.IsVisibleInTree() &&
            Bounded(GetTree().Root.GetVisibleRect(), ActualRect(panel), 7.5f) && InspectVisibleText(button).Safe &&
            displayed.Length > 0 && Affirmative(displayed) == affirmative &&
            (affirmative || displayed.Contains("本技能当前不可提交"));
    }
    private void ObserveResizeSignal()
    {
        // Passive observer. It neither refits nor reprojects nor injects input.
        if (resizeSignals.Count >= 8) { inputRouteFailure = "bounded_resize_signal_count"; return; }
        var root = GetTree().Root;
        resizeSignals.Add(new { phase, processFrame = Engine.GetProcessFrames(), size = new[] { root.Size.X, root.Size.Y }, viewport = Rect(root.GetVisibleRect()) });
    }
    private void Snapshot(string label, Button button)
    {
        var root = CurrentInputWindow(button); var hint = Hint(button); var panel = Panel(button);
        var currentMouse = root.GetMousePosition(); var source = Field<SourcePrefabView>(ui, "_mobileCombatHud");
        TextProof? proof = panel.Visible && Field<bool>(hint, "_fits") ? InspectVisibleText(button) : null;
        if (proof is not null)
        {
            if (visibleTextEvidence.Count >= 8) throw new InvalidDataException("bounded_visible_text_evidence");
            visibleTextEvidence.Add(new { label, proof.CurrentRaw, proof.ExpectedDisplay, proof.Displayed,
                proof.ExactCurrentText, proof.FullLabelLines, proof.AllGlyphsBounded, proof.FontMatches, proof.FontSize, proof.LabelRect,
                glyphRects = proof.Glyphs.Select(g => new float[] { g.Position, g.CodePoint, g.Bounds[0], g.Bounds[1], g.Bounds[2], g.Bounds[3] }).ToArray() });
        }
        var item = new {
            label, phase, processFrame = Engine.GetProcessFrames(), viewportType = root.GetClass().ToString(),
            viewportInstance = root.GetInstanceId(), hintViewportInstance = hint.GetViewport().GetInstanceId(),
            rootSize = new[] { root.Size.X, root.Size.Y }, viewport = Rect(root.GetVisibleRect()),
            identityFinalTransform = root.GetFinalTransform() == Transform2D.Identity,
            identityScreenTransform = root.GetScreenTransform() == Transform2D.Identity,
            sourceInstance = source.GetInstanceId(), sourcePath = source.SourcePath, sourceNodeCount = source.SourceNodeCount,
            targetInstance = button.GetInstanceId(), hintInstance = hint.GetInstanceId(), panelInstance = panel.GetInstanceId(),
            target = button.GetPath().ToString(), targetRect = Rect(ActualRect(button)),
            mouse = Point(currentMouse), exactHover = ReferenceEquals(root.GuiGetHoveredControl(), button),
            hovered = root.GuiGetHoveredControl()?.GetPath().ToString(), pointerInside = PointerInside(button),
            hintEligible = CurrentEligibility(button), sameOwnerSnapshot = SameOwnerAndSnapshot(),
            trackedViewport = Point(Field<Vector2>(hint, "_viewportSize")), dirty = Field<bool>(hint, "_dirty"), fits = Field<bool>(hint, "_fits"),
            elapsed = Field<double>(hint, "_elapsed"), delay = ProjectSettings.GetSetting("gui/timers/tooltip_delay_sec", .5).AsDouble(),
            applicationFocused = Field<bool>(hint, "_applicationFocused"), windowFocused = Field<bool>(hint, "_windowFocused"),
            panelVisible = panel.Visible, panelVisibleInTree = panel.IsVisibleInTree(), panelRect = Rect(ActualRect(panel)),
            displayed = Displayed(button), raw = Field<string>(hint, "_raw"),
            fontSize = panel.GetNode<Label>("SkillHintText").GetThemeFontSize("font_size"),
            textProof = proof is null ? null : new { proof.ExactCurrentText, proof.FullLabelLines, proof.AllGlyphsBounded,
                proof.FontMatches, proof.FontSize, proof.LabelRect, nonWhitespaceGlyphs = proof.Glyphs.Count },
            submittedCount = submittedInputs.Count, observedCount = observedInputs.Count, resizeSignalCount = resizeSignals.Count
        };
        string row = JsonSerializer.Serialize(item); string line = "OBS HUD_RESIZE " + row;
        int bytes = System.Text.Encoding.UTF8.GetByteCount(line) + 1;
        observationBytes = checked(observationBytes + bytes);
        if (observations.Count >= 8 || bytes > 4096 || observationBytes > 24576)
            throw new InvalidDataException("bounded_resize_observations_including_prefix_newline");
        observations.Add(item); GD.Print(line);
    }
    private async Task Hover(Button button)
    {
        var root = CurrentInputWindow(button); var rect = ActualRect(button); var point = button.GetGlobalRect().GetCenter();
        if (!Bounded(root.GetVisibleRect(), rect) || !rect.HasPoint(point)) throw new InvalidDataException("current_button_full_rect_inside_viewport");
        InjectMouse(button, new InputEventMouseMotion { Position = point, GlobalPosition = point });
        await Frames(); RequireRouted();
        if (!ReferenceEquals(root.GuiGetHoveredControl(), button) || root.GetMousePosition() != point || !PointerInside(button))
            throw new InvalidDataException("actual_hover_current_mouse_and_readonly_pointer");
    }
    private async Task Click(Button button)
    {
        await Hover(button); var point = button.GetGlobalRect().GetCenter();
        InjectMouse(button, new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true });
        await Frames(1);
        InjectMouse(button, new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false });
        mousePairs++; await Frames(); RequireRouted();
    }
    private async Task ResizeAndExercise(Vector2I requested, string name, int expectedCasts)
    {
        phase = name; GD.Print("CASE HUD_RESIZE " + name);
        var previousRect = ActualRect(originalBlocked); var previousMouse = GetTree().Root.GetMousePosition();
        int signalsBefore = resizeSignals.Count, inputsBefore = submittedInputs.Count;
        expectedWindowSize = requested; GetTree().Root.Size = requested; await Frames();
        CurrentInputWindow(originalBlocked);
        if (resizeSignals.Count <= signalsBefore) throw new InvalidDataException("actual_size_changed_signal_missing");
        Snapshot(name + "_resized_before_observe", originalBlocked);
        // Real projection entry; same owner and exact snapshot. Fit is never called directly.
        ProjectCurrent(); await Frames(); CurrentInputWindow(originalBlocked); RequireRouted();
        Snapshot(name + "_observed_stationary", originalBlocked);
        Check(SameOwnerAndSnapshot(), name + "_same_owner_source_hint_snapshot");
        Check(previousRect != ActualRect(originalBlocked) && Bounded(GetTree().Root.GetVisibleRect(), ActualRect(originalBlocked)) &&
            submittedInputs.Count == inputsBefore && GetTree().Root.GetMousePosition() == previousMouse,
            name + "_actual_resize_reprojection_moves_slot_without_input");
        // Retire if no longer eligible. Legitimate same-frame/refitted re-show is accepted.
        Check(CurrentHintSafe(originalBlocked, false), name + "_stationary_hint_current_or_retired");
        await Hover(originalBlocked); Snapshot(name + "_current_denial", originalBlocked);
        Check(CurrentHintSafe(originalBlocked, false, requireVisible: requested == OriginalSize) && CurrentEligibility(originalBlocked), name + "_current_denial_bounded_or_fail_closed");
        int before = casts.Count; await Click(originalBlocked);
        Check(casts.Count == before && ui.AdventureNotice.Contains("本技能当前不可提交") && !Affirmative(ui.AdventureNotice),
            name + "_blocked_current_mouse_pair_no_cast");
        await Click(ButtonFor(35));
        Check(casts.Count == expectedCasts && casts.All(id => id == 35), name + "_enabled_current_mouse_pair_once");
    }
    private async Task Run()
    {
        // Initial setup/helper gates do not count as the 14 new business checks.
        if (DisplayServer.GetName() != "headless") throw new InvalidDataException("headless_required");
        GetWindow().ContentScaleSize = Vector2I.Zero; GetWindow().Size = OriginalSize;
        ProjectSettings.SetSetting("gui/timers/tooltip_delay_sec", 0.0); await Frames();
        ui = new GameUi();
        typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, true); AddChild(ui);
        typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, false);
        typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui, "adventure");
        ui.Theme = Ui.MakeTheme(); Ui.Fill(ui);
        var page = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        modal = new Control { Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
        ui.AddChild(page); Ui.Fill(page); ui.AddChild(modal); Ui.Fill(modal);
        typeof(GameUi).GetField("_page", Private)!.SetValue(ui, page);
        typeof(GameUi).GetField("_modal", Private)!.SetValue(ui, modal);
        var castEvent = typeof(GameUi).GetEvent("MobileCombatCastRequested", Private) ?? throw new InvalidDataException("actual_cast_event");
        castEvent.GetAddMethod(true)!.Invoke(ui, new object[] { (Action<int>)(id => casts.Add(id)) });
        inputWindow = GetTree().Root; inputWindow.WindowInput += ObserveRootInput;
        ProjectCurrent(); await Frames();
        originalSource = Field<SourcePrefabView>(ui, "_mobileCombatHud"); originalBlocked = ButtonFor(41); originalHint = Hint(originalBlocked);
        inputWindow.SizeChanged += ObserveResizeSignal;
        await Hover(originalBlocked); Snapshot("original_open", originalBlocked);
        if (!SameOwnerAndSnapshot() || !Panel(originalBlocked).Visible || !CurrentHintSafe(originalBlocked, false))
            throw new InvalidDataException("actual_initial_open_blocked_hint");
        await ResizeAndExercise(SmallSize, "shrink", 1);
        // Reacquire current blocked owner before restoring. At 960x540, hidden/no-fit
        // is permitted only by the production fit predicate, not by forced geometry.
        await Hover(originalBlocked);
        if (!CurrentHintSafe(originalBlocked, false)) throw new InvalidDataException("current_small_hint_safe_before_restore");
        await ResizeAndExercise(OriginalSize, "restore", 2);
        Snapshot("before_retirement", originalBlocked);
        ResetActual();
        Check(Slots.Count == 0 && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0 &&
            !originalSource.IsInsideTree() && !originalBlocked.IsVisibleInTree(), "retirement_detaches_current_owner_and_clears_castable");
        await Frames();
        Check(!GodotObject.IsInstanceValid(originalSource) && !GodotObject.IsInstanceValid(originalBlocked) && !GodotObject.IsInstanceValid(originalHint) && casts.SequenceEqual(new[] { 35, 35 }),
            "retirement_frees_observed_source_button_hint");
        RequireRouted();
        string[] expectedRoute = { "motion", "motion", "motion", "down", "up", "motion", "down", "up", "motion", "motion", "motion", "down", "up", "motion", "down", "up" };
        if (checks.Count != 14 || mousePairs != 4 || observations.Count != 8 || submittedInputs.Count != 16 ||
            !submittedInputs.Select(x => x.Kind == "motion" ? "motion" : x.Pressed ? "down" : "up").SequenceEqual(expectedRoute) ||
            submittedInputs.Any(x => x.X != x.GlobalX || x.Y != x.GlobalY || x.WindowId != inputWindow.GetWindowId() || (x.Kind == "button" && x.Button != (int)MouseButton.Left)))
            throw new InvalidDataException("exact_independent_2cases14checks4pairs8motions8buttons");
    }
    public override async void _Ready()
    {
        Exception? failure = null;
        try { await Run(); }
        catch (Exception error) { failure = error; }
        finally
        {
            try
            {
                if (inputWindow is not null && GodotObject.IsInstanceValid(inputWindow))
                { inputWindow.WindowInput -= ObserveRootInput; inputUnsubscribed = true; inputWindow.SizeChanged -= ObserveResizeSignal; resizeUnsubscribed = true; }
            }
            catch (Exception error) { failure = failure is null ? error : new AggregateException(failure, error); }
            finally
            {
                try
                {
                    if (ui is not null && GodotObject.IsInstanceValid(ui)) { try { ResetActual(); } finally { ui.Free(); } }
                    uiFreed = ui is not null && !GodotObject.IsInstanceValid(ui);
                    if (GodotObject.IsInstanceValid(GetTree().Root) && GetTree().Root.Size != OriginalSize) GetTree().Root.Size = OriginalSize;
                }
                catch (Exception error) { failure = failure is null ? error : new AggregateException(failure, error); }
            }
        }
        try
        {
            if (failure is not null) throw failure;
            if (!inputUnsubscribed || !resizeUnsubscribed || !uiFreed) throw new InvalidDataException("local_finally_cleanup_incomplete");
            string report = OS.GetEnvironment("MOBILE_HUD_RESIZE_REPORT");
            if (!System.IO.Path.IsPathRooted(report) || System.IO.Path.GetFullPath(report) != report) throw new InvalidDataException("absolute_report_required");
            string reportJson = JsonSerializer.Serialize(new {
                scope = "OLD_HUD_CONTROLLED_SAME_OWNER_REAL_ROOT_RESIZE_PUBLIC_ENGINE_INPUT_NOT_OS", cases = 2, checks, mousePairs,
                observations, resizeSignals, visibleTextEvidence, inputRoute = new { api = "Input.ParseInputEvent", osInput = false, submitted = submittedInputs, observed = observedInputs },
                cleanup = new { inputUnsubscribed, resizeUnsubscribed, uiFreed, observedSourceButtonHintFreed = true, blanketResourceReleaseClaim = false },
                old3x16Included = false, fullMain = false, fuhuNewUi = false, auth = false, persistence = false });
            if (System.Text.Encoding.UTF8.GetByteCount(reportJson) > 65536) throw new InvalidDataException("bounded_complete_resize_report");
            System.IO.File.WriteAllText(report, reportJson);
            GD.Print("PASS MOBILE_COMBAT_HUD_RESIZE 2 14 4"); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("FAIL MOBILE_COMBAT_HUD_RESIZE " + error); GetTree().Quit(1); }
    }
}
