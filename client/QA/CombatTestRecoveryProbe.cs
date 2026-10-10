using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class CombatTestRecoveryProbe : BusinessMain
{
    public override async void _Ready()=>await RunCombatTestRecoveryProbe();
    public override void _Process(double delta){}
    public override void _ExitTree()=>FinishCombatTestNpcRebuildProbe();
}
