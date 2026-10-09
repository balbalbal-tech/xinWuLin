using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class HeadgearStorageLiveAcceptance : Node
{
    public override async void _Ready()
    {
        try{var main=new BusinessMain();AddChild(main);await main.RunHeadgearStorageLiveAcceptance();GetTree().Quit();}
        catch(Exception error){GD.PushError("HEADGEAR_STORAGE_UI_FAIL "+error);GetTree().Quit(1);}
    }
}
