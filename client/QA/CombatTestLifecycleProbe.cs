using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class CombatTestLifecycleProbe : BusinessMain
{
    public override async void _Ready()=>await RunCombatTestLifecycleProbe();
    public override void _Process(double delta){}
    public override void _ExitTree()=>FinishCombatTestLifecycleProbe();
}
