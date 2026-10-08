using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class OrdinaryStorageBoundaryProbe:Node
{
    public override async void _Ready(){try{var main=new BusinessMain{WantedEnvelopeProbeOnly=true};AddChild(main);main.SetProcess(false);await main.RunOrdinaryStorageControllerAcceptance();GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
