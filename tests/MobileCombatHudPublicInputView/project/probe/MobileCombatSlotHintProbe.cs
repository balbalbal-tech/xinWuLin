using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.QA;

// Real GameUi/HUD/hint/input methods, controlled learned/allowed/MP observations.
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
    { if (!value) throw new InvalidDataException(name); checks.Add(name); GD.Print("CHECK SLOT_HINT " + name); }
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
            if (observedInputs.Count >= 11 || observedInputs.Count >= submittedInputs.Count || Sample(mouse) != submittedInputs[observedInputs.Count])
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
            root.Size != new Vector2I(1440, 900) || root.ContentScaleSize != Vector2I.Zero ||
            root.GetVisibleRect() != new Rect2(Vector2.Zero, new Vector2(1440, 900)) ||
            root.GetFinalTransform() != Transform2D.Identity || root.GetScreenTransform() != Transform2D.Identity ||
            DisplayServer.HasFeature(DisplayServer.Feature.Mouse) || Input.EmulateTouchFromMouse || inputRouteFailure is not null)
            throw new InvalidDataException("exact_root_window_public_input_context");
        return root;
    }
    private void InjectMouse(Button button, InputEventMouse mouse)
    {
        var root = CurrentInputWindow(button); mouse.WindowId = root.GetWindowId();
        if (submittedInputs.Count >= 11) throw new InvalidDataException("bounded_public_input_count");
        submittedInputs.Add(Sample(mouse)); Input.ParseInputEvent(mouse);
    }
    private void RequireRouted()
    {
        if (inputRouteFailure is not null || observedInputs.Count != submittedInputs.Count || !observedInputs.SequenceEqual(submittedInputs))
            throw new InvalidDataException("single_normal_window_dispatch:" + inputRouteFailure);
    }
    private int diagnosticBytes;
    // Observation only: never calls _Process/Present, changes focus, or moves input.
    private void HintDiagnostic(Button button, Vector2 submitted)
    {
        var hint = Hint(button); var panel = Panel(button);
        var text = panel.GetNode<Label>("SkillHintText"); var viewport = CurrentInputWindow(button);
        var currentMouse = viewport.GetMousePosition();
        var blocked = (Func<bool>?)typeof(MobileCombatHudHint).GetProperty("PresentationBlocked", Private)!.GetValue(hint);
        var contains = typeof(MobileCombatHudHint).GetMethod("PointerInsideCurrentOwner", Private, null,
            new[] { typeof(Vector2) }, null) ?? throw new InvalidDataException("exact_readonly_pointer_signature");
        bool inside = (bool)contains.Invoke(hint, new object[] { currentMouse })!;
        static float[] Point(Vector2 p) => new[] { p.X, p.Y };
        static float[] Rect(Rect2 r) => new[] { r.Position.X, r.Position.Y, r.Size.X, r.Size.Y };
        var clips = new List<object>();
        for (Node? n = button.GetParent(); n is not null && n is not Viewport; n = n.GetParent())
            if (n is Control { ClipContents: true } clip)
                clips.Add(new { path = clip.GetPath().ToString(), rect = Rect(clip.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, clip.Size)) });
        var parent = (Control)button.GetParent(); var source = Field<SourcePrefabView>(ui, "_mobileCombatHud");
        string row = JsonSerializer.Serialize(new {
            phase = "after_original_hover_gate", processFrame = Engine.GetProcessFrames(),
            target = button.GetPath().ToString(), targetInstance = button.GetInstanceId(), name = button.Name.ToString(),
            sourcePath = source.SourcePath, roleName = parent.GetMeta("unity_name").AsString(), roleId = parent.GetMeta("unity_file_id").AsString(),
            currentSourceInstance = source.GetInstanceId(), currentSourceMatches = ReferenceEquals(((SourceDepthButton)button).SourceView, source),
            inputScope = "HEADLESS_ROOT_WINDOW_PUBLIC_PARSE_INPUT_NOT_OS",
            viewportType = viewport.GetClass().ToString(), viewportInstance = viewport.GetInstanceId(),
            rootWindowInstance = GetTree().Root.GetInstanceId(), rootWindowSize = new[] { GetTree().Root.Size.X, GetTree().Root.Size.Y },
            hintViewportInstance = hint.GetViewport().GetInstanceId(), hintViewportMatches = ReferenceEquals(hint.GetViewport(), viewport),
            windowId = viewport.GetWindowId(), submittedEventCount = submittedInputs.Count, observedEventCount = observedInputs.Count,
            inputRouteValid = inputRouteFailure is null && observedInputs.SequenceEqual(submittedInputs),
            inputAccumulated = Input.UseAccumulatedInput, emulateTouchFromMouse = Input.EmulateTouchFromMouse,
            displayMouseFeature = DisplayServer.HasFeature(DisplayServer.Feature.Mouse),
            submitted = Point(submitted), viewportMouse = Point(currentMouse), hovered = viewport.GuiGetHoveredControl()?.GetPath().ToString(),
            exactHover = ReferenceEquals(viewport.GuiGetHoveredControl(), button), viewport = Rect(viewport.GetVisibleRect()),
            globalRect = Rect(button.GetGlobalRect()), transformedRect = Rect(button.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, button.Size)),
            clips, actualReadonlyPointerInside = inside, button.Disabled, buttonVisible = button.IsVisibleInTree(), buttonQueued = button.IsQueuedForDeletion(),
            hintVisible = hint.IsVisibleInTree(), hintProcessing = hint.IsProcessing(), processMode = hint.ProcessMode.ToString(), treePaused = GetTree().Paused,
            applicationFocused = Field<bool>(hint, "_applicationFocused"), windowFocused = Field<bool>(hint, "_windowFocused"),
            presentationBlocked = blocked?.Invoke(), showWhenDisabled = (bool)typeof(MobileCombatHudHint).GetProperty("ShowWhenDisabled", Private)!.GetValue(hint)!,
            raw = Field<string>(hint, "_raw"), dirty = Field<bool>(hint, "_dirty"), fits = Field<bool>(hint, "_fits"),
            elapsed = Field<double>(hint, "_elapsed"), delay = ProjectSettings.GetSetting("gui/timers/tooltip_delay_sec", .5).AsDouble(),
            trackedViewport = Point(Field<Vector2>(hint, "_viewportSize")), panelVisible = panel.Visible, panelVisibleInTree = panel.IsVisibleInTree(),
            panelRect = Rect(panel.GetGlobalRect()), panelMinimum = Point(panel.GetCombinedMinimumSize()),
            displayed = text.Text, labelVisible = text.IsVisibleInTree(), labelFontSize = text.GetThemeFontSize("font_size"),
            displayedHasDenial = text.Text.Contains("本技能当前不可提交"), displayedAffirmative = Affirmative(text.Text),
            waiting = "original Frames(3), no added wait; no observed _Process invocation count"
        });
        int bytes = System.Text.Encoding.UTF8.GetByteCount(row) + 1;
        diagnosticBytes = checked(diagnosticBytes + bytes);
        if (bytes > 8192 || diagnosticBytes > 24576) throw new InvalidDataException("bounded_hint_diagnostics");
        GD.Print("DIAG SLOT_HINT " + row);
    }
    private async Task Hover(Button button)
    {
        var viewport = CurrentInputWindow(button); var point = button.GetGlobalRect().GetCenter();
        if (!viewport.GetVisibleRect().HasPoint(point)) throw new InvalidDataException("input_off_viewport");
        InjectMouse(button, new InputEventMouseMotion { Position = point, GlobalPosition = point });
        await Frames(); RequireRouted();
        if (!ReferenceEquals(viewport.GuiGetHoveredControl(), button)) throw new InvalidDataException("actual_hover_owner");
        HintDiagnostic(button, point);
        if (viewport.GetMousePosition() != point) throw new InvalidDataException("public_input_current_mouse_matches_submitted");
    }
    private async Task Click(Button button)
    {
        await Hover(button); var point = button.GetGlobalRect().GetCenter();
        InjectMouse(button, new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true });
        await Frames(1);
        InjectMouse(button, new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false });
        mousePairs++; await Frames(); RequireRouted();
    }
    public override async void _Ready()
    {
        try
        {
            // Initial setup gates are not counted as business assertions.
            if (DisplayServer.GetName() != "headless") throw new InvalidDataException("headless_required");
            GetWindow().ContentScaleSize = Vector2I.Zero; GetWindow().Size = new Vector2I(1440, 900);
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
            var owner = new object();
            const string status = "当前目标：受控目标。\nNEW练习资源 Gas：1/10（服务器记录）\nNEW大须弥窗口未确认或已关闭。";
            Observe(owner, new HashSet<int> { 35 }, status); await Frames();
            var hud = Field<SourcePrefabView>(ui, "_mobileCombatHud");
            if (hud.SourcePath != "Assets/Resources/MainWindow.prefab" || hud.SourceNodeCount != 1085 || Slots.Count != 6)
                throw new InvalidDataException("original_MainWindow_identity");
            GD.Print("CASE SLOT_HINT mixed");
            Check(Affirmative(Slots[35].TooltipText) && !Affirmative(Slots[41].TooltipText), "mixed35_ready41_blocked");
            Check(new[] { 38, 39 }.All(id => Slots[id].TooltipText.Contains("本技能当前不可提交") && !Affirmative(Slots[id].TooltipText)), "controlled_gas_denials_are_nonaffirmative");
            Check(Slots[46].TooltipText.Contains("MP不足（服务器记录7，需要8）") && !Affirmative(Slots[46].TooltipText), "fuhu_existing_MP_detail_kept");
            await Hover(ButtonFor(41));
            Check(Panel(ButtonFor(41)).Visible && Displayed(ButtonFor(41)).Contains("本技能当前不可提交") && !Affirmative(Displayed(ButtonFor(41))), "actual_hover_shows_blocked_slot_hint");
            await Click(ButtonFor(41));
            Check(casts.Count == 0 && ui.AdventureNotice.Contains("本技能当前不可提交") && !Affirmative(ui.AdventureNotice), "blocked_mouse_pair_gives_notice_not_cast");
            await Click(ButtonFor(35));
            Check(casts.SequenceEqual(new[] { 35 }), "ready_mouse_pair_uses_existing_cast_event");
            GD.Print("CASE SLOT_HINT state_changes");
            Observe(owner, new HashSet<int> { 41 }, "当前目标：受控目标。窗口当前已知。", 8); await Frames(); await Hover(ButtonFor(41));
            Check(Panel(ButtonFor(41)).Visible && Affirmative(Displayed(ButtonFor(41))), "same_owner_new_allowed_hint");
            var changing = ButtonFor(41);
            Observe(owner, new HashSet<int>(), "当前服务器状态待确认", null, default(MobileCombatCooldownSnapshot));
            Check(!Panel(changing).Visible && !Affirmative(Slots[41].TooltipText), "present_hides_stale_open_affirmation_immediately");
            await Frames();
            Check(Panel(changing).Visible && !Affirmative(Displayed(changing)) && Displayed(changing).Contains("本技能当前不可提交"), "stationary_hover_refreshes_current_denial");
            Check(Slots.Values.All(s => !Affirmative(s.TooltipText)) && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0, "all_disabled_unknown_cooldown_no_grant");
            modal.Visible = true; Observe(owner, new HashSet<int> { 35 }, "受控模态期间"); await Frames();
            Check(Slots.Values.All(s => !s.Visible) && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0 && !Panel(changing).Visible, "modal_hides_and_retires_slot_hints");
            modal.Visible = false; Observe(owner, new HashSet<int> { 35 }, status); await Frames();
            GD.Print("CASE SLOT_HINT retirement");
            var staleButton = ButtonFor(35);
            var staleCallbacks = staleButton.GetSignalConnectionList(BaseButton.SignalName.Pressed).Select(d => d["callable"].AsCallable()).ToArray();
            if (staleCallbacks.Length == 0) throw new InvalidDataException("production_pressed_callback_missing");
            int before = casts.Count; ResetActual();
            foreach (var callback in staleCallbacks) callback.Call();
            Check(casts.Count == before && Slots.Count == 0 && Field<HashSet<int>>(ui, "_mobileCombatCastable").Count == 0, "retired_production_callback_cannot_cast");
            await Frames();
            Check(!GodotObject.IsInstanceValid(staleButton), "retired_real_hint_owner_freed");
            Observe(new object(), new HashSet<int> { 35 }, "新受控owner"); await Frames();
            Check(Slots.Count == 6 && Slots[35].TooltipText.Contains("新受控owner") && !Slots[35].TooltipText.Contains("窗口当前已知"), "replacement_has_only_current_context");
            await Click(ButtonFor(35));
            Check(casts.SequenceEqual(new[] { 35, 35 }), "replacement_real_mouse_uses_new_callback");
            Check(!Slots.ContainsKey(42) && !Affirmative(Slots[39].TooltipText), "no_extra_skill_or_unavailable39_permission");
            if (checks.Count != 16 || mousePairs != 3) throw new InvalidDataException("business_count");
            RequireRouted();
            var expectedRoute = new[] { "motion", "motion", "down", "up", "motion", "down", "up", "motion", "motion", "down", "up" };
            if (submittedInputs.Count != 11 || !submittedInputs.Select(x => x.Kind == "motion" ? "motion" : x.Pressed ? "down" : "up").SequenceEqual(expectedRoute) ||
                submittedInputs.Any(x => x.X != x.GlobalX || x.Y != x.GlobalY || x.WindowId != inputWindow!.GetWindowId() || (x.Kind == "button" && x.Button != (int)MouseButton.Left)))
                throw new InvalidDataException("exact_single_route_5motions_6buttons");
            string report = OS.GetEnvironment("MOBILE_SLOT_HINT_REPORT");
            if (!System.IO.Path.IsPathRooted(report) || System.IO.Path.GetFullPath(report) != report) throw new InvalidDataException("absolute_report_required");
            System.IO.File.WriteAllText(report, JsonSerializer.Serialize(new { scope = "REAL_HUD_WITH_CONTROLLED_OBSERVATIONS_HEADLESS_ROOT_PUBLIC_INPUT", cases = 3, checks, mousePairs, mainExecuted = false, serverAdmission = false, persistence = false,
                inputRoute = new { api = "Input.ParseInputEvent", osInput = false, submitted = submittedInputs, observed = observedInputs } }));
            GD.Print("PASS MOBILE_COMBAT_SLOT_HINT_VIEW 3 16 3"); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("FAIL MOBILE_COMBAT_SLOT_HINT_VIEW " + error); GetTree().Quit(1); }
        finally
        {
            try { if (inputWindow is not null && GodotObject.IsInstanceValid(inputWindow)) inputWindow.WindowInput -= ObserveRootInput; }
            finally { if (ui is not null && GodotObject.IsInstanceValid(ui)) { ResetActual(); ui.Free(); } }
        }
    }
}
