using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;

public partial class WeituoCombatNodesProbe : Node3D
{
    public override async void _Ready()
    {
        var assertions = new List<string>(); string? error = null; bool passed = false;
        try
        {
            assertions.AddRange(WeituoSchedulingChecks.Run(this));
            for (int i = 0; i < 4; i++) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            passed = true;
        }
        catch (Exception e) { error = e.ToString(); GD.PushError(error); }
        var report = new { passed, assertions, checks = assertions.Count, error,
            scope = "real-native-actor-synthetic-saved-receipt-lifecycle-negatives", actualTcp = false,
            actualPixels = false, audibleOutput = false, defaultVisualClockMs = 166, goBound = false };
        string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
        string output = OS.GetEnvironment("WEITUO_NODES_RESULT"); if (!string.IsNullOrWhiteSpace(output)) File.WriteAllText(output, json);
        GD.Print("WEITUO_COMBAT_NODES " + (passed ? "PASS" : "FAIL") + " checks=" + assertions.Count);
        SourceModelLoader.Clear(); GetTree().Quit(passed ? 0 : 1);
    }
}
