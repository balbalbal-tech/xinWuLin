using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

public partial class JournalHarness : Node
{
    NewRecordedQuestJournalView view = null!;
    int checks, navigation;
    bool valid = true;
    static IEnumerable<Node> Nodes(Node node)
    {
        yield return node;
        foreach (var child in node.GetChildren()) foreach (var nested in Nodes(child)) yield return nested;
    }
    Button Button(string name) => Nodes(view).OfType<Button>().Single(b => b.Name == name);
    string Text() => string.Join("\n", Nodes(view).OfType<Label>().Where(x => x.IsVisibleInTree()).Select(x => x.Text));
    void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        GD.Print($"PASS {++checks}: {label}");
    }
    NewRecordedQuestLogReply Snapshot(params uint[] ids) => new(1, "synthetic-view-fixture", 1, 1, true, "observed-recorded-quests", null,
        ids.Select(id => new NewRecordedQuestLogRow(id, "Talk", "Accepted", 0, 1, new string('a', 64), false, "fixture")).ToArray());
    void Open() => view.Open(() => valid, id => $"Quest {id}", () => {}, () => view.Retire(), (_, _) => true, (_, _) => navigation++);
    async Task Frame() { await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    public override async void _Ready()
    {
        try
        {
            view = new(); AddChild(view); Open();
            view.Present("Confirmed", Snapshot(1204, 1205, 1206), true);
            Button("SourceQuestJournalRow1206").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(Text().Contains("任务 1206 ·"), "explicit row selection drives detail");
            var retiredRow = Button("SourceQuestJournalRow1205");
            view.Present("Loading", null, false);
            Check(!Text().Contains("任务 1206 ·") && Button("SourceQuestJournalNavigate").Disabled, "pending refresh removes stale detail and navigation");
            retiredRow.EmitSignal(Godot.Button.SignalName.Pressed);
            Button("SourceQuestJournalNavigate").EmitSignal(Godot.Button.SignalName.Pressed);
            Check(navigation == 0, "stale row and disabled destination cannot navigate");
            view.Present("Confirmed", Snapshot(1205, 1206, 1204), true);
            Check(Text().Contains("任务 1206 ·"), "confirmed reordered refresh restores selected identity");
            view.Present("Confirmed", Snapshot(1204, 1205), true);
            Check(Text().Contains("任务 1204 ·"), "missing selected identity falls back to first current task");
            view.Present("Confirmed", Snapshot(), true);
            Check(Text().Contains("当前没有已记录任务") && Button("SourceQuestJournalNavigate").Disabled, "confirmed empty has no selection or navigation");
            view.Present("Confirmed", Snapshot(1204, 1206), true);
            Button("SourceQuestJournalRow1206").EmitSignal(Godot.Button.SignalName.Pressed);
            view.Retire(); Open(); view.Present("Confirmed", Snapshot(1204, 1206), true);
            Check(Text().Contains("任务 1204 ·"), "close and reopen clear prior reading preference");
            valid = false; view.Present("Confirmed", Snapshot(1204), true);
            Check(!view.IsOpen && navigation == 0, "owner retirement closes view without side effects");
            await Frame(); GD.Print($"PASS TOTAL {checks}: original journal widgets, synthetic snapshots; no Main/Host acceptance"); GetTree().Quit();
        }
        catch (Exception e) { GD.PrintErr(e); GetTree().Quit(1); }
    }
}
