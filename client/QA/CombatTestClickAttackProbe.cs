using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class CombatTestClickAttackProbe : BusinessMain
{
    public override async void _Ready() => await RunCombatTestClickAttackProbe();
    public override void _Process(double delta) { }
    public override void _ExitTree() => DisposeCombatTestClickAttackProbe();
}
