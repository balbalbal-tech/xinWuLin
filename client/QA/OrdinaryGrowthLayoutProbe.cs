using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;

// LAYOUT ONLY: explicit display fixture. No network, account, save or progression.
public partial class OrdinaryGrowthLayoutProbe : Node
{
    public override async void _Ready()
    {
        string output = OS.GetEnvironment("ORDINARY_GROWTH_LAYOUT_OUTPUT");
        try
        {
            if (output.Length == 0 || Directory.Exists(output)) throw new InvalidOperationException("fresh_layout_output_required");
            Directory.CreateDirectory(output); var ui = new GameUi(); AddChild(ui);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            ui.ShowAdventureWorld(new BusinessActorState { CharacterId = 1, Generation = 1, Level = 8, Name = "LAYOUT ONLY", Revision = 20 });
            var state = new OrdinaryGrowthState(1, 1, 20, 20, 8, 146, 21, 643, false, "ordinary_growth_experience_insufficient", false, 0);
            ui.ShowOrdinaryGrowth(state, false, true, "");
            ui.ShowStarterInventory(new StarterStoryState(1, 1, 20, 8, 146, 850, 64, 0, 1000, 16, 0, [], [], 1, "layout-only", "layout-only"),
                new StarterStoryInventoryContext("layout-only", 1, 1, 20, long.MaxValue));
            for (int i = 0; i < 6; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            var panel = Find<SourcePrefabView>(ui).Last(p => p.Object("$CharmLabel") is not null);
            List<object> evidence = [];
            foreach (var field in new[] { (Name: "$FittingLabel", Value: "8"), (Name: "$CharmLabel", Value: "21") })
            {
                var label = panel.Component<Label>(field.Name)!; var rect = label.GetGlobalRect();
                if (!label.IsVisibleInTree() || label.Text != field.Value) throw new InvalidOperationException("layout_row_hidden:" + field.Name);
                evidence.Add(new { Field = field.Name, label.Text, Visible = label.IsVisibleInTree(), Bounds = new[] { rect.Position.X, rect.Position.Y, rect.Size.X, rect.Size.Y } });
            }
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var pixels = GetViewport().GetTexture().GetImage();
            if (pixels.SavePng(Path.Combine(output, "layout-only.png")) != Error.Ok) throw new IOException("layout_png");
            File.WriteAllText(Path.Combine(output, "report.json"), JsonSerializer.Serialize(new { Passed = true, Scope = "LAYOUT_ONLY explicit UI fixture, no account/network/save/progression evidence", Rows = evidence }, new JsonSerializerOptions { WriteIndented = true }));
            GD.Print("ORDINARY_GROWTH_LAYOUT_ONLY_PASS"); GetTree().Quit(0);
        }
        catch (Exception e) { GD.PrintErr("ORDINARY_GROWTH_LAYOUT_ONLY_FAILED " + e); GetTree().Quit(1); }
    }
    private static IEnumerable<T> Find<T>(Node root) where T : Node
    { if (root.IsQueuedForDeletion()) yield break; if (root is T item) yield return item; foreach (var child in root.GetChildren()) foreach (var nested in Find<T>(child)) yield return nested; }
}
