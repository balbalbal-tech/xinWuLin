using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class LiveRabbitAcceptance : Node
{
    public override async void _Ready()
    {
        BusinessMain? main=null;
        try { main=new BusinessMain();AddChild(main);await main.RunLiveRabbitAcceptance();GetTree().Quit(0); }
        catch(Exception error) { main?.WriteLiveRabbitFailure(error);GD.PrintErr("LIVE_RABBIT_NATIVE_FAIL "+error);GetTree().Quit(1); }
    }
}
