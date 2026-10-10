using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;
public partial class CombatTestSkillBridgeProbe : BusinessMain
{
    public override async void _Ready()=>await RunCombatTestSkillBridgeProbe();
    public override void _Process(double delta){}
    public override void _ExitTree()=>FinishCombatTestNpcRebuildProbe();
}
