using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
using System.Reflection;
using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.QA;

// QA-only presentation fixture. No network, task mutation, timer override or
// production state writes. The optional mobile branch only supplies an isolated
// page/modal shell, then uses the real read-only panel and projector.
public partial class JournalTextLayoutProbe : Node
{
    private const string TimeoutNotice = "任务响应超时，请重新打开窗口核对";
    private readonly List<string> _checks = [];
    private readonly List<object> _captures = [];
    private GameUi? _ui;
    private double _processSeconds, _largestDelta;

    public override void _Process(double delta)
    { _processSeconds += delta; _largestDelta = Math.Max(_largestDelta, delta); }

    private void Check(bool value, string name)
    {
        if (!value) throw new InvalidDataException(name);
        _checks.Add(name); GD.Print("PASS JOURNAL_TEXT " + name);
    }
    private async Task Frames(int count = 4)
    { for (int i = 0; i < count; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private static IEnumerable<Node> Walk(Node root)
    { yield return root; foreach (var child in root.GetChildren()) foreach (var item in Walk(child)) yield return item; }
    private SourcePrefabView Panel(string name) => Walk(_ui!).OfType<SourcePrefabView>()
        .Single(p => p.Name == name && !p.IsQueuedForDeletion());
    private static Rect2 Rect(Control widget) => widget.GetGlobalTransformWithCanvas() * new Rect2(Vector2.Zero, widget.Size);

    private void CheckJournal(StarterStoryTaskState task)
    {
        var panel = Panel("UnityLegacyQuestListForm");
        var status = panel.Component<Label>("$questStatus")!;
        var description = panel.Component<Label>("$questDesc")!;
        var reward = panel.Component<Label>("$chequeReward")!;
        Check(panel.SourcePath.EndsWith("QuestListForm.prefab", StringComparison.Ordinal), "original_journal_prefab");
        Check(_ui!.TaskJournalSelection == task.TaskId && _ui.TaskJournalRowCount == 1, "single_exact_selected_task");
        Check(status.Text == TaskJournalModel.Detail(task, []) && !status.Text.Contains(TimeoutNotice), "timeout_is_not_journal_content");
        Check(panel.Object("$questStatus")!.GetChildren().OfType<Label>().Count() == 1, "one_retained_status_label");
        Check(Rect(status).End.Y <= Rect(description).Position.Y + .5f, "status_does_not_overlap_description");
        Check(Rect(description).End.Y <= Rect(reward).Position.Y + .5f, "description_does_not_overlap_reward");
        Check(Walk(_ui).OfType<SourcePrefabView>().Count(p => p.Name == "UnityLegacyQuestListForm" && !p.IsQueuedForDeletion()) == 1,
            "single_live_journal_panel");
    }

    private async Task Capture(string name)
    {
        string output = OS.GetEnvironment("JOURNAL_TEXT_OUTPUT");
        if (output.Length == 0 || DisplayServer.GetName() == "headless") return;
        Directory.CreateDirectory(output); await Frames();
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var pixels = GetViewport().GetTexture().GetImage();
        var colors = new HashSet<uint>();
        for (int y = 0; y < pixels.GetHeight(); y += 8)
            for (int x = 0; x < pixels.GetWidth(); x += 8) colors.Add(pixels.GetPixel(x, y).ToRgba32());
        Check(colors.Count > 16, "rendered_pixels_" + name);
        Check(pixels.SavePng(Path.Combine(output, name + ".png")) == Error.Ok, "capture_" + name);
        _captures.Add(new { name, colors = colors.Count, processSeconds = _processSeconds,
            pixelSha256 = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels.GetData())).ToLowerInvariant() });
    }

    private async Task CloseByPointer()
    {
        var button = Panel("UnityLegacyQuestListForm").Component<Button>("$closeBtn")!;
        var point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
        Check(button.IsVisibleInTree() && GetViewport().GetVisibleRect().HasPoint(point), "source_close_pointer_in_viewport");
        GetViewport().GuiReleaseFocus();
        GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
        GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true }, true);
        await Frames(1);
        GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, true);
        await Frames(); Check(!_ui!.ModalOpen, "source_close_releases_modal");
    }


    private async Task CheckMobileJournal()
    {
        Check(DisplayServer.GetName() == "headless", "mobile_headless_actual_nodes_only");
        GetWindow().ContentScaleSize = Vector2I.Zero;
        GetWindow().Size = new Vector2I(1440, 900); await Frames();
        Check(GetViewport().GetVisibleRect().Size == new Vector2(1440, 900), "mobile_actual_viewport");
        // QA shell only: skip login/map assets. No server state or task store is
        // created. Open/Update below are the production mobile presentation.
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        _ui = new GameUi { WantedEnvelopeProbeOnly = true }; AddChild(_ui);
        typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", flags)!.SetValue(_ui, false);
        typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(_ui, "adventure");
        _ui.Theme = Ui.MakeTheme(); Ui.Fill(_ui);
        var page = new Control { Name = "ProbePage", MouseFilter = Control.MouseFilterEnum.Ignore };
        var modal = new Control { Name = "ProbeModal", Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
        _ui.AddChild(page); Ui.Fill(page); _ui.AddChild(modal); Ui.Fill(modal);
        typeof(GameUi).GetField("_page", flags)!.SetValue(_ui, page);
        typeof(GameUi).GetField("_modal", flags)!.SetValue(_ui, modal);
        int refreshes = 0;
        var task = new StarterStoryTaskState(261, TaskJournalSource.Name(261)!, "yesou", "yesou",
            false, true, false, false, false, "", "", [], []);
        var state = new StarterStoryState(7, 1, 22, 1, 0, 0, 10, 0, 100, 0, 0, [task], [], 0, "fixture", "fixture");
        var reply = new StarterStoryReply { Enabled = true, Accepted = true, RequestOpcode = StarterStoryOp.StateRequest, State = state };
        var snapshot = new MobileStarter261Snapshot(MobileStarter261LoadState.Ready, reply, null, "");
        var known = MobileTaskJournalDisplay.Project(snapshot, 7, 25, true, true);
        _ui.OpenMobileTaskJournal(() => refreshes++); _ui.UpdateMobileTaskJournal(known); await Frames();
        var panel = Panel("UnityLegacyQuestListForm");
        Check(panel.SourcePath.EndsWith("QuestListForm.prefab", StringComparison.Ordinal), "mobile_original_journal_prefab");
        Check(_ui.MobileTaskJournalOpen && known.Known, "mobile_confirmed_fixture_open");
        var measurements = new List<object>();
        void Measure(MobileTaskJournalDisplay view, string phase)
        {
            var name = panel.Component<Label>("$questName")!;
            var status = panel.Component<Label>("$questStatus")!;
            var description = panel.Component<Label>("$questDesc")!;
            var refresh = Walk(panel).OfType<Button>().Single(b => b.Name == "MobileTaskJournalRefresh");
            var scroll = Walk(panel).OfType<SourceScrollRegion>().Single(r => r.Name == "MobileTaskJournalDetailScroll");
            Check(name.Text == view.Name && status.Text == view.Status &&
                description.Text == "NEW mobile只读任务记录\n" + view.Detail, phase + "_exact_projected_text");
            Check(!panel.Object("questReward")!.IsVisibleInTree() && !panel.Object("$rewardTable")!.IsVisibleInTree(),
                phase + "_reward_heading_and_content_hidden");
            Check(Rect(name).End.X <= Rect(refresh).Position.X + .5f, phase + "_name_clear_of_refresh");
            Check(Rect(status).End.Y <= Rect(description).Position.Y + .5f, phase + "_status_clear_of_description");
            foreach (var label in new[] { name, status, description })
            {
                var measured = label.GetThemeFont("font").GetMultilineStringSize(label.Text,
                    HorizontalAlignment.Left, label.Size.X, label.GetThemeFontSize("font_size"));
                Check(label.Size.Y + 1 >= measured.Y, phase + "_text_height_" + label.GetParent().Name);
                measurements.Add(new { phase, node = label.GetParent().Name.ToString(), text = label.Text,
                    rect = Rect(label).ToString(), allocatedHeight = label.Size.Y, measuredHeight = measured.Y });
            }
            var viewport = GetViewport().GetVisibleRect().Grow(.5f);
            Check(viewport.Encloses(Rect(refresh)) && viewport.Encloses(Rect(scroll)), phase + "_refresh_and_clip_in_viewport");
            // Do not repair scroll bounds from the fixture. A stale bound must
            // fail if it makes the actual current text tail unreachable.
            float originalOffset = scroll.Offset;
            scroll.SetOffset(scroll.Maximum);
            Check(Rect(description).End.Y <= Rect(scroll).End.Y + .5f, phase + "_full_detail_tail_reachable");
            scroll.SetOffset(originalOffset);
            Check(refresh.Disabled == !view.CanRefresh, phase + "_real_refresh_eligibility");
            GD.Print("MOBILE_JOURNAL_MEASURE " + phase + " status=" + Rect(status) + " detail=" + Rect(description) +
                " clip=" + Rect(scroll) + " maximum=" + scroll.Maximum);
        }
        Measure(known, "known");
        Check(refreshes == 0, "mobile_open_does_not_query");
        var refreshButton = Walk(panel).OfType<Button>().Single(b => b.Name == "MobileTaskJournalRefresh");
        refreshButton.EmitSignal(Button.SignalName.Pressed);
        Check(refreshes == 1, "mobile_refresh_only_explicit_read_callback");
        var unknown = MobileTaskJournalDisplay.Project(snapshot, 7, 8, true, true);
        _ui.UpdateMobileTaskJournal(unknown); await Frames(); Measure(unknown, "unknown_map8");
        Check(!unknown.Known && !panel.Component<Label>("$questDesc")!.Text.Contains("记录修订 22"), "mobile_map8_drops_old_receipt");
        Check(panel.Buttons().All(p => p.Item2.Disabled || p.Item1 is "$closeBtn"), "mobile_unknown_only_close_enabled");
        _ui.UpdateMobileTaskJournal(known); await Frames(); Measure(known, "known_return");
        Check(refreshes == 1, "mobile_scope_projection_does_not_query");
        panel.Component<Button>("$closeBtn")!.EmitSignal(Button.SignalName.Pressed); await Frames();
        Check(!_ui.MobileTaskJournalOpen && !_ui.ModalOpen, "mobile_original_close_releases_modal");
        string output = OS.GetEnvironment("JOURNAL_TEXT_OUTPUT");
        if (output.Length > 0)
        {
            Directory.CreateDirectory(output);
            File.WriteAllText(Path.Combine(output, "mobile-journal-layout.json"), JsonSerializer.Serialize(new
            { passed = true, display = DisplayServer.GetName(), checks = _checks, measurements,
                scope = "Actual headless original nodes and production read-only display; synthetic receipt, no RPC, render or pointer claim" },
                new JsonSerializerOptions { WriteIndented = true }));
        }
        _ui.QueueFree(); await Frames(); _ui = null;
        GD.Print("MOBILE_JOURNAL_LAYOUT_PASS checks=" + _checks.Count); GetTree().Quit(0);
    }

    public override async void _Ready()
    {
        try
        {
            if (OS.GetEnvironment("MOBILE_JOURNAL_LAYOUT") == "1") { await CheckMobileJournal(); return; }
            GetTree().Root.Size = new(1440, 900); GetTree().Root.ContentScaleSize = new(1440, 900);
            GetTree().Root.ContentScaleMode = Window.ContentScaleModeEnum.CanvasItems;
            _ui = new GameUi { BusinessUiEnabled = true, AdventureUiEnabled = true }; AddChild(_ui); await Frames();
            var actor = new BusinessActorState { CharacterId = 1, Generation = 1, Name = "日志布局测试", Level = 1,
                Adventure = new() { CharacterId = 1, CharacterGeneration = 1, AppearanceId = 1011, Gender = "male", Hp = 100, MaxHp = 100 } };
            _ui.ShowAdventureWorld(actor); await Frames();
            var task = new StarterStoryTaskState(261, TaskJournalSource.Name(261)!, "yesou", "yesou", false, true, false,
                false, false, "", "", [], []);
            var state = new StarterStoryState(1, 1, 70, 1, 0, 0, 64, 0, 1000, 2, 0, [task], [], 1, "qa-fixture", "qa-fixture");
            _ui.SetAdventureNotice(TimeoutNotice, true);
            _largestDelta = 0;
            double started = _processSeconds;
            _ui.ShowTaskJournal(state, []); await Frames(); CheckJournal(task);
            var toast = Panel("UnityLegacyPromptBubblingBox");
            var toastText = toast.Component<Label>("Label")!;
            var background = toast.Component<SourcePrefabImage>("Bg")!;
            var status = Panel("UnityLegacyQuestListForm").Component<Label>("$questStatus")!;
            Check(toast.IsVisibleInTree() && toastText.Text == TimeoutNotice, "separate_transient_timeout_visible");
            Check(!Panel("UnityLegacyQuestListForm").IsAncestorOf(toastText), "notice_owned_outside_journal");
            Check(toastText.ZIndex == 3501 && background.ZIndex == 3500, "original_notice_foreground_order");
            Check(Math.Abs(background.Tint.A - .6156863f) < .00001f, "original_translucent_background_retained");
            Check(Rect(background).Intersects(Rect(status)), "original_notice_can_cross_status_region");
            await Capture("01-original-transient-over-journal");

            // Opening/closing the journal must not hide, renew or replace a
            // current notice merely to make a screenshot cleaner.
            await CloseByPointer(); _ui.ShowTaskJournal(state, []); await Frames();
            Check(ReferenceEquals(toast, Panel("UnityLegacyPromptBubblingBox")), "reopen_keeps_notice_owner");
            CheckJournal(task);
            ulong wallDeadline = Time.GetTicksMsec() + 20000;
            while (toast.Visible)
            {
                if (Time.GetTicksMsec() >= wallDeadline) throw new TimeoutException("notice_natural_process_expiry");
                await Frames(1);
            }
            double elapsed = _processSeconds - started;
            // ProcessFrame resumes before node _Process. Allow two actual
            // sampled deltas; this asserts elapsed simulation time, not an
            // assumed 8 seconds of wall time while rendering may be paused.
            Check(elapsed >= 8 - 2 * _largestDelta - .01 && elapsed <= 8 + 2 * _largestDelta + .1,
                "notice_expires_after_eight_process_seconds");
            Check(!_ui.TextFocused && _ui.ModalOpen, "natural_expiry_keeps_journal_open");
            CheckJournal(task); await Capture("02-journal-after-natural-expiry");

            for (int i = 0; i < 3; i++)
            { await CloseByPointer(); _ui.ShowTaskJournal(state, []); await Frames(); CheckJournal(task); }
            Check(!toast.Visible, "expired_notice_does_not_return_on_reopen");
            _ui.SetAdventureNotice("角色切换前提示", true); Check(toast.Visible, "new_notice_can_reuse_original_owner");
            _ui.ResetStarterStoryUi(); _ui.ResetAdventureWorld(); await Frames();
            Check(!toast.Visible && !_ui.ModalOpen && _ui.TaskJournalSelection == 0, "role_reset_retires_notice_and_journal");

            string output = OS.GetEnvironment("JOURNAL_TEXT_OUTPUT");
            if (output.Length > 0)
            {
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "journal-text.json"), JsonSerializer.Serialize(new
                { passed = true, display = DisplayServer.GetName(), noticeProcessElapsed = elapsed, largestProcessDelta = _largestDelta,
                    checks = _checks, captures = _captures, scope = "QA presentation only; no production or task changes" }, new JsonSerializerOptions { WriteIndented = true }));
            }
            _ui.QueueFree(); await Frames(); _ui = null;
            toast = null!; toastText = null!; background = null!; status = null!;
            GC.Collect(); GC.WaitForPendingFinalizers(); await Frames();
            GC.Collect(); GC.WaitForPendingFinalizers(); await Frames();
            GD.Print("JOURNAL_TEXT_PASS checks=" + _checks.Count); GetTree().Quit(0);
        }
        catch (Exception e) { GD.PrintErr("JOURNAL_TEXT_FAILED " + e); GetTree().Quit(1); }
    }
}
