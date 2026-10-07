using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Real normal onboarding through the original UI and production TCP controller.
// Requires a separately launched empty production BusinessServer store.
public partial class AdventureLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main = null;
        try
        {
            main = new BusinessMain(); AddChild(main);
            await main.RunAdventureLiveAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error) { main?.WriteAdventureLiveFailure(error); GD.PrintErr("ADVENTURE_LIVE_FAILED " + error); GetTree().Quit(1); }
    }
}
