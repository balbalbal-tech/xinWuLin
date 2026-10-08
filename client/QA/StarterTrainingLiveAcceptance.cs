using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

public partial class StarterTrainingLiveAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main=null;
        try{main=new BusinessMain();AddChild(main);await main.RunCityTourLiveAcceptance(OS.GetEnvironment("STARTER_TRAINING_FEMALE")=="1",training:true);GetTree().Quit();}
        catch(Exception error){main?.WriteCityTourLiveFailure(error);GD.PrintErr("STARTER_TRAINING_LIVE_FAILED "+error);GetTree().Quit(1);}
    }
}
