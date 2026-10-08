using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class OrdinaryCombatLiveAcceptance:Node
{
    public override async void _Ready()
    {
        try{var main=new BusinessMain();AddChild(main);await main.RunOrdinaryCombatLiveAcceptance();GetTree().Quit(0);}
        catch(Exception e){GD.PrintErr("ORDINARY_COMBAT_LIVE_FAIL "+e);GetTree().Quit(1);}
    }
}
