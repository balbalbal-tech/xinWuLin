using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class StarterTrainingControllerScene:Node
{
    public override void _Ready()
    {
        try{var main=new BusinessMain{WantedEnvelopeProbeOnly=true,AdventureProbeEnabled=true};AddChild(main);main.RunStarterTrainingControllerAcceptance();GetTree().Quit();}
        catch(Exception error){GD.PrintErr("STARTER_TRAINING_CONTROLLER_FAILED "+error);GetTree().Quit(1);}
    }
}
