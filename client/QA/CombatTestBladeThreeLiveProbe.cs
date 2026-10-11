using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// Main retains its normal Ready/Process/Input/network lifecycle. This parent
// samples existing pending requests before Main drains its real reply queue.
public partial class CombatTestBladeThreeLiveProbe : Node
{
    private BusinessMain? _main;
    public override async void _Ready()
    {
        ProcessPriority=-1000;
        _main=new BusinessMain();AddChild(_main);
        await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
        await _main.RunCombatTestBladeThreeLiveProbe();
    }
    public override void _Process(double delta)=>_main?.ObserveCombatTestBladeThreeLive();
}
