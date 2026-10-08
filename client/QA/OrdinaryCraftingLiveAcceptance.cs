using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class OrdinaryCraftingLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try {var main=new BusinessMain();AddChild(main);await main.RunOrdinaryCraftingLiveAcceptance();GetTree().Quit();}
        catch(Exception e){GD.PrintErr("ORDINARY_CRAFTING_LIVE_FAILED "+e);GetTree().Quit(1);}
    }
}
