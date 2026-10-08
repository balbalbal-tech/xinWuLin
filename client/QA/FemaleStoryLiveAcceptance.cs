using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Runs the same real ordinary entry and city route checks with female selections.
public partial class FemaleStoryLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main=null;
        try { main=new BusinessMain();AddChild(main);await main.RunCityTourLiveAcceptance(female:true);GetTree().Quit(); }
        catch(Exception error){main?.WriteCityTourLiveFailure(error);GD.PrintErr("FEMALE_STORY_LIVE_FAILED "+error);GetTree().Quit(1);}
    }
}
