using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Scripted transport and actual engine models. Real server/mouse acceptance is
// separate; this scene deliberately isolates matching and navigation races.
public partial class TrainingAcceptance : Node
{
    public override async void _Ready()
    {
        var main = new BusinessMain(); AddChild(main);
        try { if (OS.GetEnvironment("TRAINING_QA_BOUNDARY_ONLY") == "1") await main.RunTrainingBoundaryAcceptance(); else await main.RunTrainingAcceptance(); GetTree().Quit(0); }
        catch (Exception ex) { GD.PrintErr("TRAINING_ACCEPTANCE_FAILED " + ex); GetTree().Quit(1); }
    }
}
