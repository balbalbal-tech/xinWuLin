using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// Real retained source nodes and Viewport pointer dispatch; synthetic confirmed
// menu receipts only. No Host, RPC, map, gameplay state or pixel-render claim.
public partial class MobileNpcOptionDragProbe : Node
{
    private readonly List<string> _checks = [];
    private readonly List<object> _measurements = [];
    private GameUi _ui = null!;
    private int _choices;
    private bool _baseline;
    private string _phase = "initial";
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(_phase + ":" + name); _checks.Add(_phase + ":" + name); GD.Print("NPC_OPTION_DRAG_PASS " + _phase + ":" + name); }
    private async Task Frames(int count = 3)
    { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static IEnumerable<Node> Walk(Node root)
    { yield return root; foreach (var child in root.GetChildren()) foreach (var item in Walk(child)) yield return item; }
    private SourcePrefabView Panel => Walk(_ui).OfType<SourcePrefabView>().Single(p => !p.IsQueuedForDeletion());
    private SourceScrollRegion Scroll(string kind) => Walk(Panel).OfType<SourceScrollRegion>().Single(s => s.Name == (kind == "npc" ? "MobileNpcOptionsScroll" : "MobileStarter261OptionsScroll"));
    private Button Row(string kind) => Walk(Panel).OfType<Button>().Single(b => b.Name == (kind == "npc" ? "MobileNpcOption_0" : "MobileStarter261Accept"));
    private static Rect2 CanvasRect(Control c) => c.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, c.Size);
    private Vector2 Point(Button row, SourceScrollRegion scroll)
    {
        var clip = CanvasRect(row).Intersection(CanvasRect(scroll)).Intersection(GetViewport().GetVisibleRect());
        Check(clip.Size.X > 20 && clip.Size.Y > 20, "real_row_clip_hit_area");
        return clip.GetCenter();
    }
    private void Open(string kind)
    {
        _ui.CloseModal();
        if (kind == "npc")
        {
            var snapshot = new MobileNpcDialogueSnapshot(true, false, ObjGuid.Create(123, 3, 1), "原选项面板", "拖动检查",
                Enumerable.Range(0, 12).Select(i => new MobileNpcMenuOption(i, "原列表选项 " + i, i)).ToArray(), null, 1, 0, true, 0);
            Check(_ui.ShowMobileNpcMenu(snapshot, new object(), _ => { _choices++; return false; }), "confirmed_normal_menu_open");
        }
        else
        {
            var task = new StarterStoryTaskState(261, "任务261", "yesou", "yesou", false, false, false, true, false, "ok", "not_accepted", [], []);
            var menu = new StarterStoryMenu("synthetic-confirmed", 1, 1, 1, "yesou", "野叟", 1, 1, 1, [task]);
            var reply = new StarterStoryReply { Enabled = true, Accepted = true, Menu = menu };
            var snapshot = new MobileStarter261Snapshot(MobileStarter261LoadState.Ready, reply, null, "");
            Action optional = () => _choices++;
            _ui.ShowMobileStarter261(snapshot, new object(), "检查角色", _ => { _choices++; return false; }, optional,
                practice: optional, secondPractice: optional, fuhuPractice: optional, wenshuPractice: optional,
                medicine: optional, weituoPractice: optional, ironSpear: optional, daxumiPractice: optional,
                weaponSupply: true, equipmentInspection: optional, testPreparation: optional, testSupply: optional, mapGuide: optional);
            Check(_ui.MobileStarter261Open, "confirmed_starter_menu_open");
        }
    }
    private void Move(Vector2 point, bool down, Vector2 relative = default) => GetViewport().PushInput(new InputEventMouseMotion
    { Position = point, GlobalPosition = point, Relative = relative, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
    private void ButtonAt(Vector2 point, bool pressed) => GetViewport().PushInput(new InputEventMouseButton
    { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = pressed, ButtonMask = pressed ? MouseButtonMask.Left : 0 }, true);
    private async Task Gesture(Vector2 from, Vector2 delta)
    {
        GetViewport().GuiReleaseFocus(); Move(from, false); await Frames(1);
        ButtonAt(from, true); await Frames(1);
        Move(from + delta, true, delta); await Frames(1);
        ButtonAt(from + delta, false); await Frames();
    }
    private Vector2 ScreenDelta(Vector2 pixels) => GetViewport().GetScreenTransform().AffineInverse().BasisXform(pixels);
    private async Task RunPanel(string kind, Vector2I size)
    {
        _phase = kind + "_" + size.X + "x" + size.Y;
        GetWindow().Size = size; await Frames(); Open(kind); await Frames();
        Check(Panel.SourcePath == "Assets/Resources/NpcMainWindow.prefab", "actual_original_prefab");
        var scroll = Scroll(kind); var row = Row(kind);
        Check(scroll.Maximum > 100 && row.MouseFilter == Control.MouseFilterEnum.Stop, "real_overflow_and_stop_button");
        var point = Point(row, scroll); int before = _choices;
        await Gesture(point, Vector2.Zero);
        Check(_choices == before + 1, "short_click_original_callback_once");
        before = _choices; await Gesture(point, ScreenDelta(new Vector2(2, -2)));
        Check(_choices == before + 1 && scroll.Offset == 0, "subthreshold_click_once_without_scroll");
        before = _choices; float offset = scroll.Offset;
        // Twelve actual screen pixels stays inside the row at both test scales,
        // but is beyond the explicit six-pixel drag/click arbitration boundary.
        await Gesture(point, ScreenDelta(new Vector2(0, -12)));
        float expected = 12 / (GetViewport().GetScreenTransform() * scroll.GetGlobalTransformWithCanvas()).Scale.Y;
        _measurements.Add(new { phase = _phase, baseline = _baseline, row = CanvasRect(row).ToString(), clip = CanvasRect(scroll).ToString(), offsetBefore = offset, offsetAfter = scroll.Offset, expectedLocalDelta = expected, callbacks = _choices - before });
        if (_baseline)
        {
            Check(scroll.Offset == offset, "baseline_row_drag_does_not_reach_scroll");
            // Diagnostic only: native hover geometry can legitimately suppress
            // release. Missing scrolling is the concrete baseline assertion.
            GD.Print("NPC_OPTION_BASELINE callbacks=" + (_choices - before));
            _ui.CloseModal(); await Frames(); return;
        }
        Check(Math.Abs(scroll.Offset - expected) < .1f && _choices == before, "drag_uses_actual_scale_and_never_selects");
        scroll.SetOffset(0); await Frames(); point = Point(row, scroll);
        before = _choices; await Gesture(point, ScreenDelta(new Vector2(20, 0)));
        Check(_choices == before && scroll.Offset == 0, "horizontal_drag_does_not_select");
        // Real existing pending/Disabled APIs remain in charge of admission.
        if (kind == "npc") _ui.SetMobileNpcMenuPending(true);
        else _ui.ShowMobileStarter261LocalError("服务器请求待确认");
        Check(row.Disabled, "original_disabled_gate_applied");
        before = _choices; await Gesture(point, Vector2.Zero);
        Check(_choices == before && row.Disabled, "disabled_click_still_rejected");
        await Gesture(point, ScreenDelta(new Vector2(0, -12)));
        Check(scroll.Offset > 0 && _choices == before && row.Disabled, "disabled_row_can_scroll_without_rearming_action");
        Open(kind); await Frames(); scroll = Scroll(kind); row = Row(kind); point = Point(row, scroll);
        before = _choices; Move(point, false); ButtonAt(point, true); await Frames(1);
        Open(kind); await Frames(); ButtonAt(point, false); await Frames();
        Check(_choices == before, "replaced_panel_release_cannot_use_old_token");
        scroll = Scroll(kind); row = Row(kind); point = Point(row, scroll);
        before = _choices; await Gesture(point, Vector2.Zero);
        Check(_choices == before + 1, "new_panel_short_click_recovers");
        // A scale change cancels the old gesture rather than guessing its delta.
        before = _choices; Move(point, false); ButtonAt(point, true); await Frames(1);
        var canvas = Panel.GetNode<Control>("SourceCanvas"); canvas.Scale *= .9f; await Frames();
        Move(point + ScreenDelta(new Vector2(0, -12)), true); ButtonAt(point, false); await Frames();
        Check(_choices == before, "midgesture_scale_change_cancels_selection");
        Open(kind); await Frames(); scroll = Scroll(kind); row = Row(kind); point = Point(row, scroll);
        before = _choices;
        GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.WheelDown, Pressed = true }, true);
        await Frames(); Check(scroll.Offset > 0 && _choices == before, "original_wheel_route_preserved");
        _ui.CloseModal(); await Frames(); Check(!_ui.ModalOpen, "modal_closes_without_pending_gesture");
    }
    public override async void _Ready()
    {
        try
        {
            _baseline = OS.GetEnvironment("NPC_OPTION_DRAG_MODE") == "baseline";
            Check(DisplayServer.GetName() == "headless", "headless_actual_nodes_pointer_only");
            GetWindow().ContentScaleSize = Vector2I.Zero;
            _ui = new GameUi { WantedEnvelopeProbeOnly = true }; AddChild(_ui); _ui.SetProcess(false);
            _ui.PrepareCombatTestNpcUiFixture(); await Frames();
            foreach (var size in new[] { new Vector2I(1440, 900), new Vector2I(960, 600) })
                foreach (var kind in new[] { "npc", "starter" }) await RunPanel(kind, size);
            string output = OS.GetEnvironment("NPC_OPTION_DRAG_OUTPUT");
            if (output.Length > 0) { Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output, "result.json"), JsonSerializer.Serialize(new { passed = true, baseline = _baseline, checks = _checks, measurements = _measurements, scope = "Actual headless original nodes and Viewport pointer dispatch; synthetic receipts; no network, rendered pixels or historical screenshot claim" }, new JsonSerializerOptions { WriteIndented = true })); }
            GD.Print("NPC_OPTION_DRAG_COMPLETE mode=" + (_baseline ? "baseline" : "fixed") + " checks=" + _checks.Count);
            GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("NPC_OPTION_DRAG_FAILURE phase=" + _phase + " " + error); GetTree().Quit(1); }
    }
}
