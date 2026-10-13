using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class AreaCombatLiveProbe : Node
{
    public override async void _Ready()
    {
        var main=new BusinessMain();AddChild(main);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        int code=await main.RunAreaCombatLiveProbe();main.QueueFree();
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);GetTree().Quit(code);
    }
}
