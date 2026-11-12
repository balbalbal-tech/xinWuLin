using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.QA;

// Actual Fuhu donor helper/getter and GameUi. Snapshots/Ready/RootChant/learned/
// castable/MP are controlled inputs, not stages, authentication or a real clock.
public partial class FuhuWaitingGameUiProbe : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private const string WaitText = "伏虎气功：读条计时结束，等待服务器阶段确认。";
    private const string Context = "当前目标：受控目标。";
    private const string WarningCode = "combat_response_waiting_for_completion";
    private static readonly Guid ClientMvid = new("a4f4c1cf-4e79-49e8-80ee-42d74fe2333d");
    private readonly List<string> checks = new();
    private readonly List<int> casts = new();
    private readonly List<object> projections = new();
    private readonly List<object> visibleEvidence = new();
    private readonly List<object> hiddenEvidence = new();
    private GameUi ui = null!;
    private object owner = new();
    private int mousePairs;
    private Window? inputWindow;
    private string? routeFailure;
    private sealed record RoutedMouse(string Kind, float X, float Y, float GlobalX, float GlobalY, long WindowId, int Button, bool Pressed);
    private readonly List<RoutedMouse> submitted = new(), observed = new();
    private readonly List<object> hoverProofs = new();
    private static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, Private)!.GetValue(target)!;
    private Dictionary<int, Control> Slots => Field<Dictionary<int, Control>>(ui, "_mobileCombatSlots");
    private static IEnumerable<Node> Nodes(Node root) => new[] { root }.Concat(root.GetChildren().SelectMany(Nodes));
    private static void Need(bool condition, string name) { if (!condition) throw new InvalidDataException(name); }
    private void Check(bool condition, string label) { Need(condition, label); checks.Add(label); GD.Print("CHECK FUHU_WAIT_UI " + label); }
    private async Task Frames(int count = 3) { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static string Unwrap(string value) => value.Replace("\r", "").Replace("\n", "");
    private static bool HasWait(string value) => Unwrap(value).Contains(WaitText, StringComparison.Ordinal);
    private static bool Affirmative(string value) => value.Contains("本技能：点击提交一次施放。", StringComparison.Ordinal);
    private static readonly MethodInfo FeedbackMethod = typeof(BusinessMain).GetMethod("MobileFuhuWaitingFeedback",
        BindingFlags.Static | BindingFlags.NonPublic, null, new[] { typeof(MobileCombatFuhuCastbarSnapshot), typeof(bool), typeof(bool) }, null)
        ?? throw new InvalidDataException("exact_waiting_helper_signature");
    private static readonly MethodInfo ObserveMethod = typeof(GameUi).GetMethod("ObserveMobileCombatHud", Private, null,
        new[] { typeof(object), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(string), typeof(MobileCombatCooldownSnapshot), typeof(int?), typeof(bool), typeof(int?), typeof(bool), typeof(long?) }, null)
        ?? throw new InvalidDataException("exact_observe_signature");
    private static readonly MethodInfo ResetMethod = typeof(GameUi).GetMethod("ResetMobileCombatHud", Private, null, new[] { typeof(bool) }, null)
        ?? throw new InvalidDataException("exact_reset_signature");
    private static object? Invoke(MethodInfo method, object? target, params object?[] args)
    { try { return method.Invoke(target, args); } catch (TargetInvocationException ex) { throw ex.InnerException ?? ex; } }
    private static void VerifyHelperIdentity()
    {
        Need(typeof(BusinessMain).Assembly == typeof(GameUi).Assembly && FeedbackMethod.Module.ModuleVersionId == ClientMvid &&
            FeedbackMethod.MetadataToken == 0x06005cdb && FeedbackMethod.IsStatic && FeedbackMethod.IsPrivate && FeedbackMethod.ReturnType == typeof(string), "actual_new_Fuhu_helper_identity");
        var getter = typeof(MobileCombatFuhuCastbarSnapshot).GetProperty(nameof(MobileCombatFuhuCastbarSnapshot.AwaitingStage))!.GetMethod!;
        Need(getter.Module.ModuleVersionId == ClientMvid && getter.MetadataToken == 0x0600565d, "actual_new_snapshot_getter_identity");
        static string IlHash(MethodInfo m) => Convert.ToHexString(SHA256.HashData(m.GetMethodBody()!.GetILAsByteArray()!)).ToLowerInvariant();
        Need(IlHash(FeedbackMethod) == "c1c0f1eb6bca74f9de001c2b445c00e0d106267db0962f91370db447ae5f89d9" &&
            IlHash(getter) == "3b35cd260d8b84c42daa012e524a40227abbd992f2dee47b4c796c8144be05e2", "actual_helper_getter_IL");
    }
    private static string Feedback(MobileCombatFuhuCastbarSnapshot snapshot, bool ready = true, bool rootChant = false) =>
        (string)Invoke(FeedbackMethod, null, snapshot, ready, rootChant)!; // no BusinessMain instance, Ready, or Process
    private string Observe(string phase, MobileCombatFuhuCastbarSnapshot snapshot, bool ready = true, bool rootChant = false, string context = Context)
    {
        string explanation = Feedback(snapshot, ready, rootChant);
        // Mirrors only the explicitly source-bound handoff, not ProcessMobileCombat.
        int? learned = ready ? 1 : null; // same Ready-to-learned projection as the actual caller
        Invoke(ObserveMethod, ui, owner, learned, false, null, false, learned, false, null, false,
            context + explanation, new MobileCombatCooldownSnapshot(true, 0, 1000), null, false, null, false, 8L);
        projections.Add(new { phase, snapshot.Active, snapshot.CastSerial, snapshot.CastInstance, snapshot.DurationMs, snapshot.RemainingMs,
            actualAwaitingStage = snapshot.AwaitingStage, controlledReady = ready, controlledRootChant = rootChant, suppliedLearned = learned, context, actualHelperText = explanation, slotText = Slots[46].TooltipText });
        return explanation;
    }
    private void ResetActual() => Invoke(ResetMethod, ui, false);
    private Button FuhuButton()
    {
        var source = Field<SourcePrefabView>(ui, "_mobileCombatHud");
        Need(GodotObject.IsInstanceValid(source) && !source.IsQueuedForDeletion() && source.SourcePath == "Assets/Resources/MainWindow.prefab" && source.SourceNodeCount == 1085, "exact_current_MainWindow");
        var slot = source.Objects("BaseSkill3").Single();
        Need(ReferenceEquals(slot, Slots[46]) && slot.GetMeta("unity_file_id").AsString() == "1845193006668701", "exact_Fuhu_slot");
        Control Child(Control parent, string name, string id)
        {
            var c = parent.GetChildren().OfType<Control>().Single(x => x.HasMeta("unity_name") && x.GetMeta("unity_name").AsString() == name);
            Need(GodotObject.IsInstanceValid(c) && !c.IsQueuedForDeletion() && c.GetMeta("unity_file_id").AsString() == id, "exact_Fuhu_role:" + name); return c;
        }
        var bg = Child(slot, "iconBg", "1013535181430138");
        var mask = Child(bg, "iconMask", "1645275060585611");
        var icon = Child(mask, "$Icon", "1412776099439374");
        var serialized = source.SerializedNode(icon).GetProperty("components").EnumerateArray().Single(c => c.TryGetProperty("kind", out var k) && k.GetString() == "button");
        Need(serialized.GetProperty("id").GetString() == "114740308112412113", "exact_Fuhu_collider_component");
        var button = icon.GetChildren().OfType<Button>().Single(); var root = slot.GetChildren().OfType<Button>().Single();
        var buttons = Nodes(slot).OfType<Button>().ToArray();
        Need(buttons.Length == 2 && buttons.Contains(button) && buttons.Contains(root) && !ReferenceEquals(button, root) &&
            button is SourceDepthButton authored && ReferenceEquals(authored.SourceView, source) && button.Name == "MobileCombatCast46" &&
            button.IsVisibleInTree() && !button.Disabled && !button.IsQueuedForDeletion(), "exact_Fuhu_icon_button");
        return button;
    }
    private static MobileCombatHudHint Hint(Button b) => b.GetNode<MobileCombatHudHint>("MobileCombatLiveHint");
    private static PanelContainer Panel(Button b) => Hint(b).GetNode<PanelContainer>("SkillHintPanel");
    private static Label Text(Button b) => Panel(b).GetNode<Label>("SkillHintText");
    private static Rect2 Bounds(Control c) => c.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, c.Size);
    private static bool Positive(Rect2 r) => float.IsFinite(r.Position.X) && float.IsFinite(r.Position.Y) && float.IsFinite(r.Size.X) && float.IsFinite(r.Size.Y) && r.Size.X > 0 && r.Size.Y > 0;
    private Window CurrentWindow(Button b)
    {
        var root = GetTree().Root;
        Need(ReferenceEquals(inputWindow, root) && ReferenceEquals(GetViewport(), root) && ReferenceEquals(ui.GetParent(), this) &&
            ReferenceEquals(ui.GetViewport(), root) && ReferenceEquals(b.GetViewport(), root) && ReferenceEquals(Hint(b).GetViewport(), root) &&
            ReferenceEquals(Field<SourcePrefabView>(ui, "_mobileCombatHud").GetViewport(), root) && root.Size == new Vector2I(1440, 900) &&
            root.ContentScaleSize == Vector2I.Zero && root.GetVisibleRect() == new Rect2(Vector2.Zero, new Vector2(1440, 900)) &&
            root.GetFinalTransform() == Transform2D.Identity && root.GetScreenTransform() == Transform2D.Identity &&
            !DisplayServer.HasFeature(DisplayServer.Feature.Mouse) && !Input.EmulateTouchFromMouse && routeFailure is null, "headless_current_root_identity_transform");
        return root;
    }
    private static RoutedMouse Sample(InputEventMouse e) => e switch
    {
        InputEventMouseMotion => new("motion", e.Position.X, e.Position.Y, e.GlobalPosition.X, e.GlobalPosition.Y, e.WindowId, 0, false),
        InputEventMouseButton b => new("button", e.Position.X, e.Position.Y, e.GlobalPosition.X, e.GlobalPosition.Y, e.WindowId, (int)b.ButtonIndex, b.Pressed),
        _ => throw new InvalidDataException("unexpected_mouse_type")
    };
    private void ObserveInput(InputEvent e)
    {
        if (e is not InputEventMouse mouse) return;
        try { if (observed.Count >= 6 || observed.Count >= submitted.Count || Sample(mouse) != submitted[observed.Count]) { routeFailure = "extra_or_changed_input"; return; } observed.Add(Sample(mouse)); }
        catch (Exception ex) { routeFailure = ex.GetType().Name + ":" + ex.Message; }
        // Read-only samples: no marking handled or reinjection.
    }
    private void Inject(Button b, InputEventMouse e)
    { var root = CurrentWindow(b); Need(submitted.Count < 6, "six_public_events_max"); e.WindowId = root.GetWindowId(); submitted.Add(Sample(e)); Input.ParseInputEvent(e); }
    private void Routed() => Need(routeFailure is null && submitted.SequenceEqual(observed), "exact_selected_field_public_route");
    private void ExactPointer(Button b, Vector2 point)
    {
        var root = CurrentWindow(b); var rect = Bounds(b);
        var viewportRect = root.GetVisibleRect(); var mouse = root.GetMousePosition(); var hovered = root.GuiGetHoveredControl();
        bool positive = Positive(rect), enclosed = viewportRect.Encloses(rect), contains = rect.HasPoint(point),
            mouseMatches = mouse == point, sameHovered = ReferenceEquals(hovered, b);
        if (!(positive && enclosed && contains && mouseMatches && sameHovered))
        {
            // Failure-only, read-only scalars. Never repair pointer, hover, focus, layout or visibility.
            string diagnostic = JsonSerializer.Serialize(new { positive, enclosed, contains, mouseMatches, sameHovered,
                rectX = rect.Position.X, rectY = rect.Position.Y, rectW = rect.Size.X, rectH = rect.Size.Y,
                viewX = viewportRect.Position.X, viewY = viewportRect.Position.Y, viewW = viewportRect.Size.X, viewH = viewportRect.Size.Y,
                pointX = point.X, pointY = point.Y, mouseX = mouse.X, mouseY = mouse.Y,
                expectedButtonId = b.GetInstanceId(), hoveredId = hovered?.GetInstanceId(), buttonVisible = b.IsVisibleInTree() },
                new JsonSerializerOptions { NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals });
            // Scalars only; retain a hard diagnostic cap even if a serializer changes later.
            GD.PrintErr("DIAG FUHU_WAIT_UI pointer " + (diagnostic.Length <= 2048 ? diagnostic : diagnostic[..2048]));
        }
        Need(positive && enclosed && contains && mouseMatches && sameHovered, "whole_current_button_hover_and_mouse");
        for (Node? n = b.GetParent(); n is not null && n is not Viewport; n = n.GetParent())
            if (n is Control { ClipContents: true } clip) Need(Bounds(clip).Encloses(rect), "whole_button_in_ancestor_clip");
    }
    private async Task Hover(Button b)
    {
        var point = Bounds(b).GetCenter(); Inject(b, new InputEventMouseMotion { Position = point, GlobalPosition = point });
        await Frames(); Routed(); ExactPointer(b, point);
        hoverProofs.Add(new { target = b.GetPath().ToString(), targetId = b.GetInstanceId(), roleId = "1412776099439374", viewport = CurrentWindow(b).GetInstanceId(),
            hintViewport = Hint(b).GetViewport().GetInstanceId(), rootWindow = GetTree().Root.GetInstanceId(), windowId = (long)GetTree().Root.GetWindowId(),
            submittedCount = submitted.Count, observedCount = observed.Count, x = point.X, y = point.Y, mouseX = GetViewport().GetMousePosition().X, mouseY = GetViewport().GetMousePosition().Y });
    }
    private async Task ClickGrey(Button b)
    {
        await Hover(b); var point = Bounds(b).GetCenter(); ExactPointer(b, point);
        Inject(b, new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true });
        await Frames(1); ExactPointer(b, point);
        Inject(b, new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false });
        mousePairs++; await Frames(); Routed();
    }
    private bool VisibleText(Button b, bool expectedWait, string? contains = null)
    {
        ExactPointer(b, Bounds(b).GetCenter()); var panel = Panel(b); var label = Text(b); var viewport = GetViewport().GetVisibleRect();
        Need(panel.Visible && panel.IsVisibleInTree() && label.IsVisibleInTree() && Positive(Bounds(panel)) && viewport.Encloses(Bounds(panel)), "actual_current_visible_hint");
        Need(label.GetVisibleLineCount() == label.GetLineCount() && !label.ClipText && label.VisibleCharacters == -1 &&
            label.GetThemeFontSize("font_size") * label.GetGlobalTransformWithCanvas().Y.Length() >= 12, "whole_hint_lines_font");
        var glyphs = Enumerable.Range(0, label.Text.Length).Where(i => !char.IsWhiteSpace(label.Text[i])).Select(i => label.GetGlobalTransformWithCanvas() * label.GetCharacterBounds(i)).ToArray();
        Need(glyphs.Length > 0 && glyphs.All(r => Positive(r) && Bounds(panel).Encloses(r) && Bounds(label).Encloses(r) && viewport.Encloses(r)), "all_visible_hint_glyphs");
        string display = label.Text;
        Need(visibleEvidence.Count < 16, "bounded_visible_evidence");
        var panelRect = Bounds(panel);
        visibleEvidence.Add(new { projection = projections.Count, expectedWait, contains, slot = Slots[46].TooltipText, displayed = display,
            fullGlyphCount = glyphs.Length, fontSize = label.GetThemeFontSize("font_size"), panelX = panelRect.Position.X, panelY = panelRect.Position.Y,
            panelWidth = panelRect.Size.X, panelHeight = panelRect.Size.Y, currentButton = b.GetInstanceId(), exactHover = true, completeGlyphGeometryChecked = true });
        return HasWait(display) == expectedWait && HasWait(Slots[46].TooltipText) == expectedWait && !Affirmative(display) &&
            (contains is null || Unwrap(display).Contains(Unwrap(contains), StringComparison.Ordinal));
    }
    public override async void _Ready()
    {
        bool passed = false;
        try
        {
            Need(DisplayServer.GetName() == "headless", "headless_only"); VerifyHelperIdentity();
            GetWindow().ContentScaleSize = Vector2I.Zero; GetWindow().Size = new Vector2I(1440, 900);
            ProjectSettings.SetSetting("gui/timers/tooltip_delay_sec", 0.0); await Frames(); // controlled tooltip delay, not Fuhu time
            ui = new GameUi(); typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, true); AddChild(ui);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, false); typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui, "adventure");
            ui.Theme = Ui.MakeTheme(); Ui.Fill(ui); var page = new Control { MouseFilter = Control.MouseFilterEnum.Ignore }; var modal = new Control { Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
            ui.AddChild(page); Ui.Fill(page); ui.AddChild(modal); Ui.Fill(modal);
            typeof(GameUi).GetField("_page", Private)!.SetValue(ui, page); typeof(GameUi).GetField("_modal", Private)!.SetValue(ui, modal);
            typeof(GameUi).GetEvent("MobileCombatCastRequested", Private)!.GetAddMethod(true)!.Invoke(ui, new object[] { (Action<int>)(id => casts.Add(id)) });
            inputWindow = GetTree().Root; inputWindow.WindowInput += ObserveInput;
            var waiting = new MobileCombatFuhuCastbarSnapshot(false, 7, 55, 633, 0);
            GD.Print("CASE FUHU_WAIT_UI waiting");
            Check(waiting.AwaitingStage && Feedback(waiting) == "\n" + WaitText, "actual_new_helper_exact_wait");
            Observe("waiting", waiting); await Frames(); var button = FuhuButton();
            var icon = SourcePrefabView.ChildComponent<SourcePrefabImage>(Slots[46], "$Icon")!;
            Check(HasWait(Slots[46].TooltipText) && !Affirmative(Slots[46].TooltipText) && icon.Modulate == new Color(.45f, .45f, .45f, 1) && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0, "real_slot_wait_grey_without_grant");
            await Hover(button); Check(VisibleText(button, true), "real_hover_wait_sentence_readable");
            await ClickGrey(button); Check(casts.Count == 0 && HasWait(ui.AdventureNotice) && !Affirmative(ui.AdventureNotice), "real_grey_click_notice_not_cast");
            GD.Print("CASE FUHU_WAIT_UI priority");
            foreach (var snapshot in new[] { new MobileCombatFuhuCastbarSnapshot(true, 7, 55, 633, 1), new MobileCombatFuhuCastbarSnapshot(false, 7, 55, 0, 0) })
            { Need(Observe("active_or_zero", snapshot) == "", "active_or_zero_helper_empty"); await Frames(); Need(VisibleText(button, false), "active_or_zero_visible_current"); }
            Check(!HasWait(Slots[46].TooltipText), "active_and_zero_duration_no_wait");
            Need(Observe("controlled_not_ready_warning", waiting, ready: false, context: WarningCode) == "", "not_ready_helper_empty"); await Frames();
            bool hudVisible = Field<SourcePrefabView>(ui, "_mobileCombatHud").IsVisibleInTree(), buttonVisible = button.IsVisibleInTree(), hintVisible = Panel(button).Visible;
            hiddenEvidence.Add(new { projection = projections.Count, hudVisible, buttonVisible, hintVisible, castableCount = Field<HashSet<int>>(ui, "_mobileCombatCastable").Count, castCount = casts.Count, retainedSlotText = Slots[46].TooltipText });
            Check(!hudVisible && !buttonVisible && !hintVisible && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0 && casts.Count == 0, "not_ready_hides_hud_without_new_wait");
            Need(Observe("controlled_RootChant", waiting, rootChant: true) == "", "root_helper_empty"); await Frames();
            // Explicit user re-hover after hidden -> shown, not automatic stationary-hover restoration.
            await Hover(button);
            Check(VisibleText(button, false), "controlled_root_priority_no_wait");
            Observe("waiting_again", waiting); await Frames(); Need(VisibleText(button, true), "wait_again_visible");
            Need(Observe("ended_snapshot", default) == "", "ended_helper_empty"); Need(!Panel(button).Visible, "old_open_wait_hidden_immediately"); await Frames();
            Check(VisibleText(button, false), "ended_snapshot_retires_open_wait_text");
            Check(casts.Count == 0 && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0, "all_projections_leave_cast_permission_empty");
            GD.Print("CASE FUHU_WAIT_UI retirement");
            Observe("waiting_before_reset", waiting); await Frames(); Need(VisibleText(button, true), "wait_before_reset_visible");
            var staleHint = Hint(button); var callbacks = button.GetSignalConnectionList(BaseButton.SignalName.Pressed).Select(d => d["callable"].AsCallable()).ToArray(); Need(callbacks.Length > 0, "real_callbacks_captured");
            string priorNotice = ui.AdventureNotice; var oldSlot = Slots[46];
            ResetActual(); Need(Slots.Count == 0 && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0, "real_reset_clears_slot_and_castable");
            owner = new object(); Observe("replacement", default, context: "新受控owner。");
            Need(GodotObject.IsInstanceValid(button) && !ReferenceEquals(Slots[46], oldSlot), "replacement_before_old_deferred_free");
            foreach (var callback in callbacks) callback.Call();
            // A misrouted old callback would show the NEW slot denial. No cast alone
            // is insufficient because this fixture intentionally keeps all slots grey.
            Check(casts.Count == 0 && ui.AdventureNotice == priorNotice && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0, "retired_callback_no_cast");
            await Frames(); Check(!GodotObject.IsInstanceValid(button) && !GodotObject.IsInstanceValid(staleHint), "retired_actual_hint_owner_freed");
            var replacement = FuhuButton(); await Hover(replacement);
            Check(VisibleText(replacement, false, "新受控owner。") && casts.Count == 0, "replacement_current_text_no_wait");
            Need(checks.Count == 12 && mousePairs == 1 && projections.Count == 9 && visibleEvidence.Count == 8 && hiddenEvidence.Count == 1 && hoverProofs.Count == 4, "exact_business_counts"); Routed();
            Need(submitted.Count == 6 && submitted.Select(e => e.Kind == "motion" ? "motion" : e.Pressed ? "down" : "up").SequenceEqual(new[] { "motion", "motion", "down", "up", "motion", "motion" }), "exact_four_motion_two_button_route");
            string path = OS.GetEnvironment("FUHU_WAIT_UI_REPORT"); Need(Path.IsPathRooted(path) && Path.GetFullPath(path) == path, "absolute_fresh_report");
            byte[] report = JsonSerializer.SerializeToUtf8Bytes(new { scope = "ACTUAL_FUHU_HELPER_GAMEUI_CONTROLLED_SNAPSHOT_HEADLESS_ROOT", cases = 3, checks, mousePairs, casts, projections, visibleEvidence, hiddenEvidence, hoverProofs,
                inputRoute = new { api = "Input.ParseInputEvent", osInput = false, submitted, observed }, actualStagePackets = false, actualClock = false, actualRootChant = false, fullMain = false, serverAdmission = false, persistence = false });
            Need(report.Length <= 65536, "report_64KiB"); using (var f = new FileStream(path, FileMode.CreateNew, System.IO.FileAccess.Write)) f.Write(report);
            passed = true;
        }
        catch (Exception ex) { GD.PrintErr("FAIL FUHU_WAIT_UI " + ex); }
        finally
        {
            try { if (inputWindow is not null && GodotObject.IsInstanceValid(inputWindow)) inputWindow.WindowInput -= ObserveInput; if (ui is not null && GodotObject.IsInstanceValid(ui)) { var owned = Nodes(ui).ToArray(); ResetActual(); ui.Free(); await Frames(); Need(owned.All(n => !GodotObject.IsInstanceValid(n)), "final_owned_ui_nodes_freed"); } }
            catch (Exception ex) { passed = false; GD.PrintErr("FAIL FUHU_WAIT_UI cleanup " + ex); }
        }
        if (passed) { GD.Print("PASS FUHU_WAIT_UI 3 12 1"); GetTree().Quit(0); } else GetTree().Quit(1);
    }
}
