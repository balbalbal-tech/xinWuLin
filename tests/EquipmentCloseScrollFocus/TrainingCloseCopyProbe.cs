using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Actual NEW View/state; this local binding is not Main/auth/transport/Store.
// Only synthetic Read/prepared replies. Never a successful commit or refund.
public partial class TrainingCloseCopyProbe : Node
{
    private enum Phase { Ordinary, PreparePending, ConfirmPending, Unknown }
    private sealed class Clock : TimeProvider
    {
        public long Now;
        public override long TimestampFrequency => 1000;
        public override long GetTimestamp() => Now;
    }
    private const string Warning = "如已提交确认，关闭页面不会撤销该操作；结果未确认时请勿重复提交。";
    private Clock clock = null!;
    private NewTrainingEquipmentClientState state = null!;
    private NewTrainingEquipmentClientContext context = null!;
    private NewTrainingEquipmentView? view;
    private readonly List<NewTrainingEquipmentRequest> requests = new();
    private readonly List<string> checks = new();
    private readonly List<object> layouts = new();
    private int cases, mousePairs, closeCallbacks, wheelPairs, keyPairs;
    private readonly List<string> focusChecks = new();
    private readonly List<string> policyChecks = new();
    private void PolicyCheck(bool value,string name) { Need(value,name); policyChecks.Add(currentCase+":"+name); GD.Print("POLICY_CHECK CLOSE_SCROLL "+currentCase+" "+name); }
    private void FocusCheck(bool value,string name) { Need(value,name); focusChecks.Add(currentCase+":"+name); GD.Print("FOCUS_CHECK CLOSE_SCROLL "+currentCase+" "+name); }
    private string currentCase = "";
    private static string H(char c) => new(c, 64);
    private static void Need(bool value, string name) { if (!value) throw new InvalidDataException(name); }
    private void Check(bool value, string name)
    { Need(value, name); checks.Add(currentCase + ":" + name); GD.Print("CHECK CLOSE_COPY " + currentCase + " " + name); }
    private static IEnumerable<Node> Nodes(Node n) => new[] { n }.Concat(n.GetChildren().SelectMany(Nodes));
    private Button Button(string role) => Nodes(view!).OfType<Button>().Single(b => b.Name == "NewTrainingEquipment" + role && GodotObject.IsInstanceValid(b) && !b.IsQueuedForDeletion());
    private ScrollContainer Scroll => Nodes(view!).OfType<ScrollContainer>().Single(n => n.Name == "NewTrainingEquipmentScroll");
    private Label Notice => Nodes(view!).OfType<Label>().Single(n => n.Name == "NewTrainingEquipmentCloseNotice");
    private Label Body => Nodes(view!).OfType<Label>().Single(n => n.Name == "NewTrainingEquipmentBody" && GodotObject.IsInstanceValid(n) && !n.IsQueuedForDeletion());
    private static Rect2 Bounds(Control c) => c.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, c.Size);
    private static float[] Rect(Rect2 r) => new[] { r.Position.X, r.Position.Y, r.Size.X, r.Size.Y };
    private static bool Finite(Rect2 r) => float.IsFinite(r.Position.X) && float.IsFinite(r.Position.Y) && float.IsFinite(r.Size.X) && float.IsFinite(r.Size.Y) && r.Size.X > 0 && r.Size.Y > 0;
    private void Send(NewTrainingEquipmentRequest? request)
    {
        if (request is null) return;
        var decoded = NewTrainingEquipmentProtocol.DecodeRequest(NewTrainingEquipmentProtocol.EncodeRequest(request));
        Need(decoded == request, "controlled_recorder_codec"); requests.Add(decoded);
    }
    private void Pump()
    {
        var currentView = view; if (currentView is null || !GodotObject.IsInstanceValid(currentView)) return;
        state.Tick(context); long own = state.ViewGeneration;
        bool Current() => ReferenceEquals(view, currentView) && state.IsOpen && state.ViewGeneration == own;
        // Explicit test binding. No copied Main method or authority inferred from text.
        currentView.Present(state.IsOpen, own, state.Status, state.Display(context), !state.Pending && !state.OutcomeUnknown,
            state.CanPrepare(context, NewTrainingEquipmentAction.Claim, false), state.CanPrepare(context, NewTrainingEquipmentAction.Equip, false),
            state.CanPrepare(context, NewTrainingEquipmentAction.Unequip, false), state.CanConfirm(context), state.PromptAction,
            () => { if (Current()) Send(state.Read(context)); },
            action => { if (Current()) Send(state.Prepare(context, action, false, 0)); },
            () => { if (Current()) Send(state.Confirm(context, own)); },
            () => { if (Current()) { closeCallbacks++; Send(state.Close(context)); currentView.Retire(); } });
    }
    private async Task Frames(bool pump = true)
    { for (int i = 0; i < 4; i++) { if (pump) Pump(); await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); } }
    private bool Eligible(Button b, Vector2 p)
    {
        if (!GodotObject.IsInstanceValid(b) || b.IsQueuedForDeletion() || !b.IsVisibleInTree() || b.Disabled || b.MouseFilter == Control.MouseFilterEnum.Ignore) return false;
        var t = b.GetGlobalTransformWithCanvas();
        if (!float.IsFinite(t.Determinant()) || Mathf.Abs(t.Determinant()) < .000001f || !new Rect2(Vector2.Zero, b.Size).HasPoint(t.AffineInverse() * p)) return false;
        for (Node? n = b.GetParent(); n is not null; n = n.GetParent())
            if (n is Control c && c.ClipContents)
            {
                var ct = c.GetGlobalTransformWithCanvas();
                if (!float.IsFinite(ct.Determinant()) || Mathf.Abs(ct.Determinant()) < .000001f || !new Rect2(Vector2.Zero, c.Size).HasPoint(ct.AffineInverse() * p)) return false;
            }
        return GetViewport().GetVisibleRect().HasPoint(p);
    }
    private async Task<Vector2> Hover(Button b)
    {
        var rect = Bounds(b); Need(WholeButtonVisible(b) && Finite(rect) && GetViewport().GetVisibleRect().Encloses(rect), "whole_button_inside_viewport");
        var point = rect.GetCenter(); Need(Eligible(b, point), "before_motion_eligible");
        GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
        await Frames();
        Need(WholeButtonVisible(b) && ReferenceEquals(GetViewport().GuiGetHoveredControl(), b) && Eligible(b, point), "real_exact_hover_owner"); return point;
    }
    private void Mouse(Button b, Vector2 at, bool pressed)
    {
        Need(WholeButtonVisible(b) && ReferenceEquals(GetViewport().GuiGetHoveredControl(), b) && Eligible(b, at), "actual_input_gate");
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = MouseButton.Left, Pressed = pressed }, true);
    }
    private async Task Click(Button b,string? policy=null)
    {
        await Reach(b); var at = await Hover(b); Mouse(b, at, true);
        long priorGeneration=state.ViewGeneration; int priorSends=requests.Count;
        bool enabledFocused=!b.Disabled && ReferenceEquals(GetViewport().GuiGetFocusOwner(),b);
        Mouse(b, at, false); mousePairs++; await Frames();
        if(policy is not null)PolicyCheck(enabledFocused && state.ViewGeneration==priorGeneration && b.Disabled &&
            b.FocusMode==Control.FocusModeEnum.None && ReferenceEquals(GetViewport().GuiGetFocusOwner(),Button("Close")) &&
            requests.Count==priorSends+1,policy);
    }
    private void ReadReply(NewTrainingEquipmentRequest request, string code, NewTrainingEquipmentSnapshot snapshot, NewTrainingEquipmentPrompt? prompt = null)
    {
        var reply = new NewTrainingEquipmentReply(1, NewTrainingEquipmentProtocol.Mode, request.RequestId, true, code, snapshot, prompt);
        var decoded = NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(reply));
        Need(state.Receive(decoded, context, out bool acceptedCommit) && !acceptedCommit, "synthetic_read_or_prepared_only"); Pump();
    }
    private NewTrainingEquipmentSnapshot Snapshot() => new(context.Owner, NewTrainingEquipmentProtocol.SchemaVersion,
        NewTrainingEquipmentProtocol.StorageProfile, NewTrainingEquipmentProtocol.PolicySha256, 10, H('a'), H('c'),
        NewTrainingEquipmentProtocol.RawKey, NewTrainingEquipmentProtocol.DisplayItemType, 1, true, false, H('d'), H('e'),
        NewTrainingEquipmentProtocol.DamagePolicySha256, NewTrainingEquipmentProtocol.UnarmedBaseDamage,
        NewTrainingEquipmentProtocol.UnarmedBaseDamage, NewTrainingEquipmentProtocol.UnarmedBaseDamage);
    private Rect2 ContentClip()
    {
        var sc = Scroll; var r = Bounds(sc); var style = sc.GetThemeStylebox("panel");
        var transform = sc.GetGlobalTransformWithCanvas(); Need(transform.X == Vector2.Right && transform.Y == Vector2.Down, "unscaled_scroll_clip");
        float left = style.GetMargin(Side.Left), right = style.GetMargin(Side.Right), top = style.GetMargin(Side.Top), bottom = style.GetMargin(Side.Bottom);
        r = new Rect2(r.Position + new Vector2(left, top), r.Size - new Vector2(left + right, top + bottom));
        var vertical = sc.GetVScrollBar(); if (vertical.IsVisibleInTree()) { var b = Bounds(vertical); r.Size = new Vector2(Mathf.Max(0, b.Position.X - r.Position.X), r.Size.Y); }
        var horizontal = sc.GetHScrollBar(); if (horizontal.IsVisibleInTree()) { var b = Bounds(horizontal); r.Size = new Vector2(r.Size.X, Mathf.Max(0, b.Position.Y - r.Position.Y)); }
        for (Node? n = sc; n is not null; n = n.GetParent()) if (n is Control c && c.ClipContents) r = r.Intersection(Bounds(c));
        r = r.Intersection(GetViewport().GetVisibleRect()); Need(Finite(r), "positive_actual_content_clip"); return r;
    }
    // Empty intersection is invisible, not a footer occluder. Do not use this
    // partial-visibility helper to qualify a whole button or a whole glyph.
    private Rect2 VisibleBounds(Control c)
    {
        if (!c.IsVisibleInTree()) return default;
        var r = Bounds(c).Intersection(GetViewport().GetVisibleRect());
        if (Scroll.IsAncestorOf(c)) r = r.Intersection(ContentClip());
        for (Node? n = c.GetParent(); n is not null; n = n.GetParent())
            if (n is Control parent && parent.ClipContents) r = r.Intersection(Bounds(parent));
        return r;
    }
    private static bool VisibleOverlap(Rect2 a, Rect2 b) => Finite(a) && Finite(b) && a.Intersects(b);
    private bool InsideScroll(Control c) => ContentClip().Encloses(Bounds(c));
    private bool WholeButtonVisible(Button b) => GetViewport().GetVisibleRect().Encloses(Bounds(b)) && (b == Button("Close") || InsideScroll(b));
    private async Task HoverGeometry(Button b)
    {
        Need(WholeButtonVisible(b) && b.IsVisibleInTree(), "all_action_whole_visible_before_hover");
        var at = Bounds(b).GetCenter(); GetViewport().PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true); await Frames();
        Need(WholeButtonVisible(b) && ReferenceEquals(GetViewport().GuiGetHoveredControl(), b), "all_action_exact_hover_after_wait");
    }
    private async Task Wheel(bool down)
    {
        var sc = Scroll; var rect = ContentClip(); Need(Finite(rect) && GetViewport().GetVisibleRect().Encloses(rect), "scroll_clip_inside");
        var at = rect.GetCenter(); GetViewport().PushInput(new InputEventMouseMotion { Position = at, GlobalPosition = at }, true); await Frames();
        var hovered = GetViewport().GuiGetHoveredControl(); Need(hovered == sc || (hovered is not null && sc.IsAncestorOf(hovered)), "scroll_actual_hover");
        var button = down ? MouseButton.WheelDown : MouseButton.WheelUp;
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = button, Pressed = true }, true);
        GetViewport().PushInput(new InputEventMouseButton { Position = at, GlobalPosition = at, ButtonIndex = button, Pressed = false }, true);
        wheelPairs++; await Frames();
    }
    private async Task Top()
    {
        for (int i = 0; Scroll.ScrollVertical != 0 && i < 100; i++) await Wheel(false);
        Need(Scroll.ScrollVertical == 0, "wheel_top");
    }
    private async Task Reach(Button button)
    {
        if (button == Button("Close")) return;
        await Top();
        for (int i = 0; !InsideScroll(button) && i < 100; i++) await Wheel(true);
        Need(InsideScroll(button), "whole_action_reachable:" + button.Name);
    }
    private bool Layout(Button close, out object diagnostic)
    {
        var body = Body; var notice = Notice; var viewport = GetViewport().GetVisibleRect();
        var panel = Nodes(view!).OfType<PanelContainer>().Single(n => n.Name == "NewTrainingEquipmentPanel");
        var panelRect = Bounds(panel); var closeRect = Bounds(close); var noticeRect = Bounds(notice); var clip = ContentClip();
        float bodyFont = body.GetThemeFontSize("font_size") * body.GetGlobalTransformWithCanvas().Y.Length();
        float noticeFont = notice.GetThemeFontSize("font_size") * notice.GetGlobalTransformWithCanvas().Y.Length();
        var glyphs = Enumerable.Range(0, notice.Text.Length).Where(i => !char.IsWhiteSpace(notice.Text[i]))
            .Select(i => notice.GetGlobalTransformWithCanvas() * notice.GetCharacterBounds(i)).ToArray();
        bool ok = panel.Scale == Vector2.One && Finite(panelRect) && viewport.Encloses(panelRect) &&
            Finite(closeRect) && closeRect.Size.Y >= 28 && viewport.Encloses(closeRect) && panelRect.Encloses(closeRect) &&
            Finite(noticeRect) && viewport.Encloses(noticeRect) && panelRect.Encloses(noticeRect) &&
            notice.Text == Warning && noticeFont >= 12 && bodyFont >= 12 && glyphs.Length > 0 &&
            glyphs.All(r => Finite(r) && noticeRect.Encloses(r) && VisibleBounds(notice).Encloses(r) && viewport.Encloses(r) && Nodes(view!).OfType<Button>().All(b => !VisibleOverlap(r, VisibleBounds(b)))) &&
            notice.GetVisibleLineCount() == notice.GetLineCount() && !notice.ClipText && notice.VisibleCharacters == -1 &&
            body.GetVisibleLineCount() == body.GetLineCount() && !body.ClipText && body.VisibleCharacters == -1 &&
            !noticeRect.Intersects(closeRect) && !noticeRect.Intersects(clip) && !closeRect.Intersects(clip) &&
            Nodes(view!).OfType<Button>().Count() == 7 && Nodes(view!).OfType<Button>().All(b => !VisibleOverlap(VisibleBounds(body), VisibleBounds(b)) && !VisibleOverlap(VisibleBounds(notice), VisibleBounds(b)));
        diagnostic = new { testCase = currentCase, viewport = Rect(viewport), panel = Rect(panelRect), close = Rect(closeRect),
            notice = Rect(noticeRect), scrollClip = Rect(clip), fullBody = Rect(Bounds(body)), bodyFont, noticeFont, layoutAccepted = ok };
        GD.Print("LAYOUT CLOSE_COPY " + JsonSerializer.Serialize(diagnostic)); return ok;
    }
    private async Task ScrollCoverage()
    {
        int sends = requests.Count; var originalBody = Body.Text; var closeRect = Bounds(Button("Close")); var noticeRect = Bounds(Notice);
        await Top(); await HoverGeometry(Button("Close")); var bar = Scroll.GetVScrollBar(); Need(bar.MaxValue > bar.Page, "positive_scroll_range");
        var required = Enumerable.Range(0, Body.Text.Length).Where(i => !char.IsWhiteSpace(Body.Text[i])).ToHashSet();
        var covered = new HashSet<int>(); var reached = new HashSet<string>();
        for (int step = 0; step < 101; step++)
        {
            var clip = ContentClip(); var transform = Body.GetGlobalTransformWithCanvas();
            foreach (int i in required) { var rect = transform * Body.GetCharacterBounds(i); Need(Finite(rect), "body_character_geometry"); if (clip.Encloses(rect) && VisibleBounds(Body).Encloses(rect)) { Need(Nodes(view!).OfType<Button>().All(b => !VisibleOverlap(rect, VisibleBounds(b))), "visible_body_glyph_no_button_overlap"); covered.Add(i); } }
            foreach (var button in Nodes(view!).OfType<Button>().Where(b => b != Button("Close")))
                if (InsideScroll(button)) { await HoverGeometry(button); reached.Add(button.Name.ToString()); }
            Need(Body.Text == originalBody && Bounds(Button("Close")) == closeRect && Bounds(Notice) == noticeRect && requests.Count == sends, "scroll_no_content_request_or_footer_movement");
            if (Scroll.ScrollVertical + 1 >= bar.MaxValue - bar.Page) break;
            await Wheel(true);
        }
        Need(Scroll.ScrollVertical > 0 && Scroll.ScrollVertical + 1 >= bar.MaxValue - bar.Page, "wheel_bottom");
        await HoverGeometry(Button("Close"));
        Check(required.SetEquals(covered) && required.Count > 0 && reached.Count == 6, "05_complete_body_and_six_actions_wheel_reachable");
        int offset = Scroll.ScrollVertical; await Frames(); Need(Scroll.ScrollVertical == offset, "same_generation_present_keeps_scroll");
    }
    private async Task KeyboardCoverage()
    {
        int sends = requests.Count; bool closeSeen = false, innerSeen = false;
        bool innerEnabled = Nodes(view!).OfType<Button>().Any(b => b != Button("Close") && !b.Disabled);
        foreach (bool reverse in new[] { false, true })
        {
            bool directionClose = false, directionInner = false, enteredClose = false, leftClose = false; Control? previous = GetViewport().GuiGetFocusOwner();
            for (int i = 0; i < 16; i++)
            {
                GetViewport().PushInput(new InputEventKey { Keycode = Key.Tab, ShiftPressed = reverse, Pressed = true }, true);
                GetViewport().PushInput(new InputEventKey { Keycode = Key.Tab, ShiftPressed = reverse, Pressed = false }, true); keyPairs++; await Frames();
                var focused = GetViewport().GuiGetFocusOwner(); Need(focused is not null && view!.IsAncestorOf(focused), "keyboard_focus_stays_in_owned_view");
                if (focused is Button b) { Need(!b.Disabled, "disabled_button_not_keyboard_target"); if (b == Button("Close")) { closeSeen = true; directionClose = true; } else { Need(InsideScroll(b), "follow_focus_actual_visible"); innerSeen = true; directionInner = true; } }
                if (focused == Button("Close") && previous is not null && previous != focused) enteredClose = true;
                if (previous == Button("Close") && focused != previous) leftClose = true;
                previous = focused; Need(requests.Count == sends, "tab_no_request");
            }
            Need(directionClose && (!innerEnabled || (enteredClose && leftClose && directionInner)), innerEnabled ? "adjacent_button_enter_leave_close_each_direction" : "all_inner_disabled_close_reachable_no_fake_transition");
        }
        Check(closeSeen && (!innerEnabled || innerSeen) && requests.Count == sends, "06_keyboard_close_and_enabled_actions_no_send");
        var retainedFocus=GetViewport().GuiGetFocusOwner(); int retainedOffset=Scroll.ScrollVertical; await Frames();
        FocusCheck(retainedFocus is not null && ReferenceEquals(GetViewport().GuiGetFocusOwner(),retainedFocus) && Scroll.ScrollVertical==retainedOffset && requests.Count==sends,"02_same_generation_focus_scroll_preserved");
    }
    private async Task ResizeCoverage(Vector2I original)
    {
        int sends = requests.Count; var last = state.Last; bool mutation = state.MutationPending, confirm = state.ConfirmPending, unknown = state.OutcomeUnknown;
        foreach (var size in new[] { original.X == 960 ? new Vector2I(640,360) : new Vector2I(960,540), original })
        {
            GetWindow().Size = size; await Frames(); Need(GetViewport().GetVisibleRect() == new Rect2(Vector2.Zero,size), "actual_live_resize");
            Need(Layout(Button("Close"),out _), "resized_fixed_footer_geometry");
            foreach(var b in Nodes(view!).OfType<Button>().ToArray()) { await Reach(b); await HoverGeometry(b); }
            Need(requests.Count == sends && state.Last == last && state.MutationPending == mutation && state.ConfirmPending == confirm && state.OutcomeUnknown == unknown, "resize_state_request_unchanged");
        }
        Check(true,"07_same_live_view_two_size_footer_and_action_access");
    }
    private async Task Case(Vector2I resolution, Phase phase)
    {
        currentCase = resolution.X + "x" + resolution.Y + "_" + phase; GD.Print("CASE CLOSE_COPY " + currentCase);
        int priorChecks = checks.Count, priorMouse = mousePairs; requests.Clear(); closeCallbacks = 0;
        clock = new(); state = new(clock); context = new(new object(), 1, 1, new("synthetic-close-copy", 11, 25, 21, 31, 1));
        state.Authenticate(context, NewTrainingEquipmentProtocol.PolicySha256); // Controlled context, not server authentication.
        var layer = new CanvasLayer(); AddChild(layer); var currentView = new NewTrainingEquipmentView(); view = currentView; layer.AddChild(currentView);
        Exception? failure = null;
        try
        {
            Send(state.Open(context)); Pump(); Need(requests.Count == 1 && requests[0].Operation == NewTrainingEquipmentOperation.Read, "explicit_initial_read_setup");
            var before = Snapshot(); Need(NewTrainingEquipmentProtocol.SnapshotShape(before), "legal_controlled_snapshot");
            ReadReply(requests[0], "state", before); await Frames();
            FocusCheck(ReferenceEquals(GetViewport().GuiGetFocusOwner(),Button("Close")) && requests.Count==1, "01_safe_initial_close_no_extra_send");
            if (phase != Phase.Ordinary)
            {
                await Click(Button("Equip"),"02_focused_equip_disabled_safe_close_one_prepare");
                Need(requests.Count == 2 && requests[1].Operation == NewTrainingEquipmentOperation.Prepare && requests[1].Action == NewTrainingEquipmentAction.Equip && state.MutationPending && !state.ConfirmPending, "actual_prepare_input_setup");
                if (phase != Phase.PreparePending)
                {
                    var ticket = Guid.Parse("11111111-1111-4111-8111-111111111111");
                    ReadReply(requests[1], "prepared", before, new(ticket, NewTrainingEquipmentAction.Equip, 10000, NewTrainingEquipmentProtocol.Notice)); await Frames();
                    await Click(Button("Confirm"),"03_focused_confirm_disabled_safe_close_one_confirm");
                    Need(requests.Count == 3 && requests[2].Operation == NewTrainingEquipmentOperation.Confirm && requests[2].Ticket == ticket && state.ConfirmPending, "actual_confirm_input_setup");
                    if (phase == Phase.Unknown) { clock.Now = 31000; Pump(); await Frames(); }
                }
            }
            var body = Body; var close = Button("Close");
            var font = body.GetThemeFont("font"); Need(font is FontFile f && !f.AllowSystemFallback && f.GetMeta("source_font_sha256").AsString() == "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8", "original_font_identity");
            bool pending = phase != Phase.Ordinary; bool confirmPending = phase is Phase.ConfirmPending or Phase.Unknown;
            Check(close.Text == "关闭" && Notice.Text == Warning && !body.Text.Contains("取消 / 关闭", StringComparison.Ordinal) &&
                state.IsOpen && currentView.Visible && state.Last == before && state.MutationPending == pending && state.ConfirmPending == confirmPending && state.OutcomeUnknown == (phase == Phase.Unknown) &&
                !close.Disabled && Button("Claim").Disabled && Button("Unequip").Disabled && Button("Confirm").Disabled && Button("Read").Disabled == pending && Button("Equip").Disabled == pending,
                "01_copy_and_existing_state_gates");
            PolicyCheck(new[]{"Read","Claim","Equip","Unequip","Confirm","ReturnInventory"}.All(name=>
                Button(name).FocusMode==(Button(name).Disabled?Control.FocusModeEnum.None:Control.FocusModeEnum.All)) &&
                Button("Close").FocusMode==Control.FocusModeEnum.All && !Button("Close").Disabled,"01_disabled_actions_none_enabled_all");
            await ScrollCoverage(); await KeyboardCoverage(); await ResizeCoverage(resolution);
            bool layoutOk = Layout(close, out object diagnostic); layouts.Add(diagnostic);
            // No coordinate/scale override or minimum-size relaxation if this fails.
            Need(layoutOk, "close_28px_warning_readable_geometry"); await Hover(close);
            Check(layoutOk && ReferenceEquals(GetViewport().GuiGetHoveredControl(), close), "02_full_close_rect_and_warning_readable_actual_hover");
            var callbacks = close.GetSignalConnectionList(BaseButton.SignalName.Pressed).Select(d => d["callable"].AsCallable()).ToArray(); Need(callbacks.Length == 1, "one_current_close_signal");
            long generation = state.ViewGeneration; int beforeRequests = requests.Count;
            await Click(close);
            bool ordinaryCancel = phase == Phase.Ordinary && requests.Count == beforeRequests + 1 && requests[^1].Operation == NewTrainingEquipmentOperation.Cancel;
            bool keptFlight = phase != Phase.Ordinary && requests.Count == beforeRequests && !requests.Any(r => r.Operation == NewTrainingEquipmentOperation.Cancel);
            Check(closeCallbacks == 1 && !state.IsOpen && !currentView.Visible && state.ViewGeneration > generation && state.Last == before &&
                state.MutationPending == pending && state.ConfirmPending == confirmPending && state.OutcomeUnknown == (phase == Phase.Unknown) && (ordinaryCancel || keptFlight),
                "03_real_close_ordinary_cancel_or_pending_preserved");
            int recorded = requests.Count; foreach (var callback in callbacks) callback.Call(); await Frames();
            Check(closeCallbacks == 1 && requests.Count == recorded && !state.IsOpen && !currentView.Visible && !state.CanConfirm(context) && state.OutcomeUnknown == (phase == Phase.Unknown),
                "04_retired_callback_no_send_or_unlock");
            FocusCheck(GetViewport().GuiGetFocusOwner()!=close && !currentView.Visible && requests.Count==recorded,"03_closed_old_close_not_refocused");
            if (phase == Phase.Ordinary)
            {
                int beforeReopen=requests.Count;
                Send(state.Open(context)); Pump(); Need(state.IsOpen && state.ViewGeneration > generation && Scroll.ScrollVertical == 0, "real_new_generation_reopen_top");
                ReadReply(requests[^1], "state", before); await Frames();
                Check(Scroll.ScrollVertical == 0 && state.Last == before, "08_ordinary_new_generation_top_after_reply");
                FocusCheck(ReferenceEquals(GetViewport().GuiGetFocusOwner(),Button("Close")) && requests.Count==beforeReopen+1,"04_new_generation_safe_close_explicit_read_only");
                var oldClose=Button("Close"); int priorRetire=requests.Count;
                context=context with { Owner=context.Owner with { CharacterId="synthetic-other-owner" } }; Pump(); await Frames();
                FocusCheck(!state.IsOpen && !currentView.Visible && GetViewport().GuiGetFocusOwner()!=oldClose && requests.Count==priorRetire,"05_wrong_owner_retires_without_focus_or_send");
            }
        }
        catch (Exception ex) { failure = ex; }
        finally
        {
            var owned = Nodes(layer).ToArray(); view = null; layer.QueueFree(); await Frames(false);
            Need(owned.All(n => !GodotObject.IsInstanceValid(n)), "case_view_tree_freed");
        }
        if (failure is not null) throw failure;
        Need(checks.Count - priorChecks == (phase == Phase.Ordinary ? 8 : 7) && mousePairs - priorMouse == (phase == Phase.Ordinary ? 1 : phase == Phase.PreparePending ? 2 : 3), "exact_case_counts"); cases++;
    }
    public async Task RunVerified()
    {
        Need(DisplayServer.GetName() == "headless", "headless_required");
        foreach (var resolution in new[] { new Vector2I(960, 540), new Vector2I(640, 360) })
        {
            GetWindow().ContentScaleSize = Vector2I.Zero; GetWindow().Size = resolution; await Frames(false);
            Need(GetWindow().Size == resolution && GetWindow().ContentScaleSize == Vector2I.Zero && GetViewport().GetVisibleRect() == new Rect2(Vector2.Zero, resolution), "actual_resolution_no_content_scale");
            foreach (var phase in new[] { Phase.Ordinary, Phase.PreparePending, Phase.ConfirmPending, Phase.Unknown }) await Case(resolution, phase);
        }
        Need(cases == 8 && checks.Count == 58 && mousePairs == 18, "exact_total_counts");
        Need(focusChecks.Count==28,"exact_extra_focus_checks");
        Need(policyChecks.Count==18,"exact_extra_policy_checks");
        string path = OS.GetEnvironment("TRAINING_CLOSE_COPY_REPORT"); Need(Path.IsPathFullyQualified(path) && Path.GetFullPath(path) == path, "absolute_fresh_report");
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(new { scope = "REAL_NEW_VIEW_STATE_CONTROLLED_BINDING", cases, checks, focusChecks, policyChecks, mousePairs, wheelPairs, keyPairs, layouts, main = false, auth = false, transport = false, persistence = false, gpu = false });
        Need(bytes.Length <= 65536, "report_64KiB"); using (var output = new FileStream(path, FileMode.CreateNew, System.IO.FileAccess.Write)) output.Write(bytes);
        GD.Print("PASS TRAINING_CLOSE_SCROLL 8 58 18");
    }
}
