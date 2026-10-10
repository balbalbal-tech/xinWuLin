using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// NEW live entry. The normal BusinessMain owns Ready, Process, Input and network.
public partial class CombatTestC2FxLiveProbe : Node
{
    public override async void _Ready()
    {
        var main=new BusinessMain();AddChild(main);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await main.RunCombatTestC2FxLiveProbe();
    }
}
