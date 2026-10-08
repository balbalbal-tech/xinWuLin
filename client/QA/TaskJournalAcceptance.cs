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
            var tasks = Enumerable.Range(261, 22).Select(id => new StarterStoryTaskState(id, "任务" + id, "yesou", "weapons", id == 262, id == 261, id == 262, false, false, "starter_wrong_npc", "starter_wrong_npc", ["来源对白\n" + new string('字', 180)], [])).ToArray();
            var state = new StarterStoryState(1, 1, 7, 1, 10, 0, 64, 0, 1000, 2, 0, tasks, [], 1, "qa-fixture", "qa-fixture");
            AdventureVisibleNpc[] npcs = [new("weapons", "武器店老板", "", new(1, 0, 1), 0, false, true), new("yesou", "野叟", "", new(2, 0, 2), 0, false, true)];
            Check(TaskJournalModel.Status(tasks.Single(t => t.TaskId == 263)) == "未接取", "no inferred availability from absent NPC session");
            Check(TaskJournalModel.Contact(tasks.Single(t => t.TaskId == 262), []) is null, "missing scene NPC never fabricated");
            Check(TaskJournalModel.Contact(tasks.Single(t => t.TaskId == 261), npcs) is null, "completed source state has no contact target");
            int opens = 0, navigations = 0; ui.StarterJournalRequested += () => opens++;
            ui.StarterJournalNavigateRequested += (s, id) => { Check(ReferenceEquals(state, s) && id == 262, "navigation retains exact published state and selection"); navigations++; };
            FindButton("StarterOpenJournal").EmitSignal(Button.SignalName.Pressed); Check(opens == 1, "original task HUD opens journal");
            ui.ShowTaskJournal(state, npcs); await Frames();
            Check(ui.TaskJournalSelection == 262 && ui.TaskJournalRowCount == 22, "accepted first with all finite tasks retained");
            var panel = Walk(ui).OfType<SourcePrefabView>().Single(p => p.Name == "UnityLegacyQuestListForm" && !p.IsQueuedForDeletion());
            Check(panel.SourcePath.EndsWith("QuestListForm.prefab"), "original quest prefab retained");
            Check(FindButton("TaskJournalNavigate").Disabled == false, "source status click bound to verified NPC");
            FindButton("TaskJournalNavigate").EmitSignal(Button.SignalName.Pressed); Check(navigations == 1, "journal click emits one navigation intent");
            var callbacks = FindButton("TaskJournalNavigate").GetSignalConnectionList(Button.SignalName.Pressed).Select(c => c["callable"].AsCallable()).ToArray();
            FindButton("TaskJournalRow_261").EmitSignal(Button.SignalName.Pressed); await Frames();
            Check(ui.TaskJournalSelection == 261 && FindButton("TaskJournalNavigate").Disabled, "completed history cannot navigate or complete again");
            foreach (var callback in callbacks) callback.Call(); Check(navigations == 1, "retired row callback cannot navigate");
            ui.ShowTaskJournal(state, npcs); await Frames(); Check(ui.TaskJournalSelection == 261, "same owner publication preserves selection");
            ui.CloseStarterStoryLocally(); await Frames(); Check(!ui.ModalOpen, "close releases original modal");
            foreach (var callback in callbacks) callback.Call(); Check(navigations == 1, "dismissed callback cannot navigate");
            ui.ShowTaskJournal(state with { CharacterId = 2, Generation = 2 }, npcs); await Frames(); Check(ui.TaskJournalSelection == 262, "new owner resets selection");
            ui.ResetStarterStoryUi(); Check(ui.TaskJournalSelection == 0 && ui.TaskJournalRowCount == 0, "logout resets journal identity");
            ui.ShowTaskJournal(state with { Tasks = [] }, npcs); await Frames(); Check(ui.TaskJournalRowCount == 0, "empty log is safe");
            ui.ShowTaskJournal(state, npcs); await Frames();
            string output = OS.GetEnvironment("TASK_JOURNAL_OUTPUT");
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
            ui = null!; panel = null!; callbacks = [];
            GC.Collect(); GC.WaitForPendingFinalizers(); await Frames();
            GC.Collect(); GC.WaitForPendingFinalizers(); await Frames();
            GetTree().Quit(0);
        }
        catch (Exception e) { GD.PrintErr("TASK_JOURNAL_FAILED " + e); GetTree().Quit(1); }
    }
}
