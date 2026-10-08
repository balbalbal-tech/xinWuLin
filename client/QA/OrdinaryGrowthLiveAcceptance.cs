using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Fresh normal original261–278 journey, then real retained level-up mouse input.
public partial class OrdinaryGrowthLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main = null;
        try
        {
            main = new BusinessMain(); AddChild(main);
            await main.RunStarterTownLiveAcceptance(OS.GetEnvironment("STARTER_TOWN_FEMALE") == "1", ordinaryGrowth: true);
            GetTree().Quit(0);
        }
        catch (Exception error)
        { main?.WriteStarterTownLiveFailure(error); GD.PrintErr("ORDINARY_GROWTH_LIVE_FAILED " + error); GetTree().Quit(1); }
    }
}
