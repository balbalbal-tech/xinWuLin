using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class FemaleStoryControllerProbe : Node
{
    public override async void _Ready()
    {
        try{var main=new BusinessMain{WantedEnvelopeProbeOnly=true,AdventureProbeEnabled=true};AddChild(main);await main.RunFemaleStoryControllerAcceptance();GetTree().Quit();}
        catch(Exception error){GD.PrintErr("FEMALE_STORY_CONTROLLER_FAILED "+error);GetTree().Quit(1);}
    }
}
