using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// The real controller connects to a separately launched production BusinessHost.
// No protocol replies or saved player state are fabricated by this scene.
public partial class CityTourLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main = null;
        try
        {
            main = new BusinessMain(); AddChild(main);
            await main.RunCityTourLiveAcceptance(); GetTree().Quit(0);
        }
        catch (Exception error)
        {
            main?.WriteCityTourLiveFailure(error);
            GD.PrintErr("CITY_TOUR_LIVE_FAILED " + error); GetTree().Quit(1);
        }
    }
}
