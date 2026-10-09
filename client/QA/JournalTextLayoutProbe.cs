using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;

namespace Jianxia2.Client.QA;

// QA-only presentation fixture. No network, task mutation, timer override or
// private-field writes. Run in the existing composed client/resource tree.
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

    public override async void _Ready()
    {
        try
        {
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
