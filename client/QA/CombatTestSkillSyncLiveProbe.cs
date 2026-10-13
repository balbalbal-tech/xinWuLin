using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class CombatTestSkillSyncLiveProbe : Node
{
    public override async void _Ready()
    {
        var main = new BusinessMain(); AddChild(main);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        int exit = await main.RunCombatTestSkillSyncLiveProbe();
        main.QueueFree(); await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        GetTree().Quit(exit);
    }
}
