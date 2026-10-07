using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// The real controller connects to a separately launched production BusinessHost.
// No protocol replies or saved player state are fabricated by this scene.
public partial class StarterStoryLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main = null;
        try
        {
            main = new BusinessMain(); AddChild(main);
            await main.RunStarterStoryLiveAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error)
        {
            main?.WriteStarterStoryLiveFailure(error);
            GD.PrintErr("STARTER_STORY_LIVE_FAILED " + error); GetTree().Quit(1);
        }
    }
}
