using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class CombatTestNpcClickProbe : BusinessMain
{
    public override async void _Ready()=>await RunCombatTestNpcClickProbe();
    public override void _Process(double delta){}
    public override void _ExitTree()=>FinishCombatTestNpcRebuildProbe();
}
