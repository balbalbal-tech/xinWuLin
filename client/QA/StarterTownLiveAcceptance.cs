using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Reconstructed QA: normal fresh account, real controller/host/source UI.
// No player import, synthetic packet or direct actor-state mutation occurs.
public partial class StarterTownLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main = null;
        try
        {
            main = new BusinessMain(); AddChild(main);
            await main.RunStarterTownLiveAcceptance(OS.GetEnvironment("STARTER_TOWN_FEMALE") == "1",noviceHunting:OS.GetEnvironment("NOVICE_HUNTING_LIVE")=="1");
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            main?.WriteStarterTownLiveFailure(error);
            GD.PrintErr("STARTER_TOWN_LIVE_FAILED " + error); GetTree().Quit(1);
        }
    }
}
