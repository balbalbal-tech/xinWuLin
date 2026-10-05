using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Explicit live QA scene. Uses production connection/controller and a separately
// launched real BusinessHost. No scripted peer, injected packets or fake HP.
public partial class TrainingLiveAcceptance : Node
{
    public override async void _Ready()
    {
        var main = new BusinessMain(); AddChild(main);
        try { await main.RunTrainingLiveAcceptance(); GetTree().Quit(0); }
        catch (Exception ex)
        {
            // Do not log arbitrary exception messages, environment, credentials
            // or packet data. The bounded safe report records the failing stage.
            GD.PrintErr("TRAINING_LIVE_FAILED " + ex.GetType().Name);
            GetTree().Quit(1);
        }
    }
}
