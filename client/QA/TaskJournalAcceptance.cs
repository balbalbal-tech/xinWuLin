using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// Explicit presentation fixture only. Production TCP coverage is separate.
public partial class TaskJournalAcceptance : Node
{
    private readonly List<string> checks = [];
    private GameUi ui = null!;
    private static IEnumerable<Node> Walk(Node n) { yield return n; foreach (var c in n.GetChildren()) foreach (var d in Walk(c)) yield return d; }
    private Button FindButton(string name) => Walk(ui).OfType<Button>().Single(b => b.Name == name && !b.IsQueuedForDeletion() && b.IsVisibleInTree());
    private void Check(bool ok, string name) { if (!ok) throw new InvalidDataException(name); checks.Add(name); GD.Print("PASS JOURNAL " + name); }
    private async Task Frames() { for (int i = 0; i < 4; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Pointer(Button button)
    {
        var point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
        Check(button.IsVisibleInTree() && !button.Disabled && GetViewport().GetVisibleRect().HasPoint(point), "real pointer target visible");
        GetViewport().GuiReleaseFocus();
        GetViewport().PushInput(new InputEventMouseMotion { Position = point, GlobalPosition = point }, true);
        GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = true }, true); await Frames();
        GetViewport().PushInput(new InputEventMouseButton { Position = point, GlobalPosition = point, ButtonIndex = MouseButton.Left, Pressed = false }, true); await Frames();
    }
    private async Task SelectRow(int task)
    {
        var button = FindButton("TaskJournalRow_" + task);
        var scroll = Walk(ui).OfType<SourceScrollRegion>().Single(s => s.Name == "TaskJournalListScroll" && !s.IsQueuedForDeletion());
        var center = scroll.GetGlobalTransformWithCanvas().AffineInverse() * (button.GetGlobalTransformWithCanvas() * (button.Size / 2));
        scroll.SetOffset(scroll.Offset + center.Y - scroll.Size.Y / 2); await Frames();
        await Pointer(button);
        Check(ui.TaskJournalSelection == task, "real original row pointer selects " + task);
    }
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size = new(1440, 900); GetTree().Root.ContentScaleSize = new(1440, 900); GetTree().Root.ContentScaleMode = Window.ContentScaleModeEnum.CanvasItems;
            var ownership = new BusinessMain { WantedEnvelopeProbeOnly = true }; AddChild(ownership); ownership.RunTaskJournalPendingChecks(); ownership.QueueFree(); await Frames();
            Check(true, "journal blocks unsettled crafting RPC but allows acknowledged server timer");
            ui = new GameUi { BusinessUiEnabled = true, AdventureUiEnabled = true }; AddChild(ui); await Frames();
            var actor = new BusinessActorState { CharacterId = 1, Generation = 1, Name = "任务日志测试", Level = 1, Adventure = new() { CharacterId = 1, CharacterGeneration = 1, AppearanceId = 1011, Gender = "male", Hp = 100, MaxHp = 100 } };
            ui.ShowAdventureWorld(actor);
            var tasks = Enumerable.Range(261, 22).Where(id => id is not (265 or 267)).Select(id => new StarterStoryTaskState(id, TaskJournalSource.Name(id)!, "yesou", "weapons", id == 269, id <= 268, id == 269, false, false, "starter_wrong_npc", "starter_wrong_npc", ["来源对白\n" + new string('字', 180)], [])).ToArray();
            var state = new StarterStoryState(1, 1, 70, 1, 10, 0, 64, 0, 1000, 2, 0, tasks, [], 1, "qa-fixture", "qa-fixture")
            { JournalRewards = new(1, 1, 70, [new(264, 10, 7, 0, [new(1, 1, 253, "新手上衣包", 1)]),
              new(266, 30, 20, 0, [new(3, 1, 254, "新手玉佩", 1)]), new(268, 50, 40, 0, [new(5, 1, 255, "金创散", 20)])]) };
            AdventureVisibleNpc[] npcs = [new("weapons", "武器店老板", "", new(1, 0, 1), 0, false, true), new("yesou", "野叟", "", new(2, 0, 2), 0, false, true)];
            Check(TaskJournalModel.Status(tasks.Single(t => t.TaskId == 270)) == "未接取", "no inferred availability from absent NPC session");
            Check(TaskJournalModel.Contact(tasks.Single(t => t.TaskId == 269), []) is null, "missing scene NPC never fabricated");
            Check(TaskJournalModel.Contact(tasks.Single(t => t.TaskId == 261), npcs) is null, "completed source state has no contact target");
            int opens = 0, navigations = 0; ui.StarterJournalRequested += () => opens++;
            ui.StarterJournalNavigateRequested += (s, id) => { Check(ReferenceEquals(state, s) && id == 269, "navigation retains exact published state and selection"); navigations++; };
            await Frames(); await Pointer(FindButton("StarterOpenJournal")); Check(opens == 1, "original task HUD opens journal");
            ui.ShowTaskJournal(state, npcs); await Frames();
            Check(ui.TaskJournalSelection == 269 && ui.TaskJournalRowCount == 20, "accepted first with all finite tasks retained");
            var panel = Walk(ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityLegacyQuestListForm" && !p.IsQueuedForDeletion());
            Check(panel.SourcePath.EndsWith("QuestListForm.prefab"), "original quest prefab retained");
            Check(FindButton("TaskJournalNavigate").Disabled == false, "source status click bound to verified NPC");
            await Pointer(FindButton("TaskJournalNavigate")); Check(navigations == 1, "journal click emits one navigation intent");
            var callbacks = FindButton("TaskJournalNavigate").GetSignalConnectionList(Button.SignalName.Pressed).Select(c => c["callable"].AsCallable()).ToArray();
            await SelectRow(264);
            Check(ui.TaskJournalSelection == 264 && FindButton("TaskJournalNavigate").Disabled, "completed history cannot navigate or complete again");
            Check(TaskJournalModel.EarnedRewards(state, tasks.Single(t => t.TaskId == 264)).Contains("经验 +7"), "actual reduced receipt delta shown instead of source20");
            Check(TaskJournalModel.EarnedRewards(state, tasks.Single(t => t.TaskId == 261)).Contains("无法核实"), "unrecorded starter amount never invented");
            var historyPanel = Walk(ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityLegacyQuestListForm" && !p.IsQueuedForDeletion());
            Check(historyPanel.Component<Label>("$questDesc")!.Text.Contains("行走江湖"), "completed history renders exact pinned dialogue");
            Check(historyPanel.Component<Label>("$chequeReward")!.Text.Contains("经验 +7") && historyPanel.Component<Label>("$chequeReward")!.Text.Contains("新手上衣包 ×1"), "original reward label shows actual earned history");
            string capture = OS.GetEnvironment("TASK_JOURNAL_OUTPUT");
            if (capture.Length > 0 && DisplayServer.GetName() != "headless") { Directory.CreateDirectory(capture); await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw); using var shot = GetViewport().GetTexture().GetImage(); shot.SavePng(Path.Combine(capture, "task-journal-history.png")); }
            foreach (var callback in callbacks) callback.Call(); Check(navigations == 1, "retired row callback cannot navigate");
            ui.ShowTaskJournal(state, npcs); await Frames(); Check(ui.TaskJournalSelection == 264, "same owner publication preserves selection");
            await Pointer(Walk(ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityLegacyQuestListForm" && !p.IsQueuedForDeletion()).Component<Button>("$closeBtn")!); Check(!ui.ModalOpen, "close releases original modal");
            foreach (var callback in callbacks) callback.Call(); Check(navigations == 1, "dismissed callback cannot navigate");
            ui.ShowTaskJournal(state with { CharacterId = 2, Generation = 2, JournalRewards = null }, npcs); await Frames(); Check(ui.TaskJournalSelection == 269, "new owner resets selection");
            ui.ResetStarterStoryUi(); Check(ui.TaskJournalSelection == 0 && ui.TaskJournalRowCount == 0, "logout resets journal identity");
            ui.ShowTaskJournal(state with { Tasks = [] }, npcs); await Frames(); Check(ui.TaskJournalRowCount == 0, "empty log is safe");
            ui.ShowTaskJournal(state, npcs); await Frames();
            for (int n = 0; n < 4; ++n) { await SelectRow(280); await SelectRow(264); }
            Check(Walk(ui).OfType<SourcePrefabView>().Count(p => p.Name == "UnityLegacyQuestListForm" && !p.IsQueuedForDeletion()) == 1, "repeated selection owns one original panel");
            var longTasks = tasks.Select(t => t with { Accepted = t.TaskId == 281, Completed = t.TaskId <= 280 }).ToArray();
            var longReceipts = longTasks.Where(t => t.Completed && t.TaskId >= 264).Select((t, n) => new TaskJournalRewardReceipt(t.TaskId, 10 + n * 2,
                TaskJournalReceiptRules.MaximumExperience(t.TaskId), TaskJournalReceiptRules.ExpectedCash(t.TaskId),
                TaskJournalReceiptRules.ExpectedItem(t.TaskId) is { } reward ? [new(n + 1, 1, reward.PrizeId, reward.Name, reward.Quantity)] : [])).ToArray();
            ui.ShowTaskJournal(state with { Revision = 500, Tasks = longTasks, JournalRewards = new(1, 1, 500, longReceipts) }, npcs); await Frames();
            await SelectRow(280);
            var longPanel = Walk(ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityLegacyQuestListForm" && !p.IsQueuedForDeletion());
            Check(longPanel.Component<Label>("$questDesc")!.Text.Contains("原始交付对白") && longPanel.Component<Label>("$questDesc")!.Text.Length > 1000,
                "longest completed280 source history is retained");
            var rightScroll = Walk(ui).OfType<SourceScrollRegion>().Single(s => s.Name == "TaskJournalDetailScroll" && !s.IsQueuedForDeletion());
            Check(rightScroll.Maximum > 0 && rightScroll.Offset == 0, "new longest history starts at top and can scroll");
            rightScroll.SetOffset(rightScroll.Maximum); await Frames();
            Check(longPanel.Component<Label>("$chequeReward")!.Text.Contains("经验 +500") &&
                longPanel.Component<Label>("$chequeReward")!.GetGlobalRect().Intersection(rightScroll.GetGlobalRect()).Size.Y > 30,
                "longest history actual reward remains reachable at bottom");
            string output = OS.GetEnvironment("TASK_JOURNAL_OUTPUT");
            if (output.Length > 0 && DisplayServer.GetName() != "headless") { await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw); using var shot = GetViewport().GetTexture().GetImage(); shot.SavePng(Path.Combine(output, "task-journal-long-history-bottom.png")); }
            await SelectRow(264);
            Check(Walk(ui).OfType<SourceScrollRegion>().Single(s => s.Name == "TaskJournalDetailScroll" && !s.IsQueuedForDeletion()).Offset == 0,
                "reselecting short history resets detail scroll");
            if (output.Length > 0)
            {
                Directory.CreateDirectory(output);
                if (DisplayServer.GetName() != "headless") { await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw); using var image = GetViewport().GetTexture().GetImage(); image.SavePng(Path.Combine(output, "task-journal.png")); }
                File.WriteAllText(Path.Combine(output, "task-journal-ui.json"), JsonSerializer.Serialize(new { success = true, display = DisplayServer.GetName(), checks }, new JsonSerializerOptions { WriteIndented = true }));
            }
            // Let the rendered prefab/texture owners leave the tree before
            // shutting down the renderer, matching the role-preview fixture.
            ui.CloseModal(); ui.QueueFree(); await Frames();
            // The async fixture retains managed wrappers in its state machine.
            // Release those references and their texture finalizers before GL
            // shutdown; this is fixture teardown, never a gameplay GC policy.
            ui = null!; panel = null!; historyPanel = null!; longPanel = null!; rightScroll = null!; callbacks = [];
            GC.Collect(); GC.WaitForPendingFinalizers(); await Frames();
            GC.Collect(); GC.WaitForPendingFinalizers(); await Frames();
            GetTree().Quit(0);
        }
        catch (Exception e) { GD.PrintErr("TASK_JOURNAL_FAILED " + e); GetTree().Quit(1); }
    }
}
