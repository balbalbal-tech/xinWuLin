using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA;

// QA-only: synthetic authoritative replies, real retained controls and outbound
// GameConnection. The production process loop is invoked explicitly when needed.
public partial class CombatTestItemsBoundaryProbe : BusinessMain
{
    public override async void _Ready()=>await RunCombatTestItemsBoundaryProbe();
    public override void _Process(double delta){}
    internal void C2RunProductionProcessOnce()=>base._Process(0);
    public override void _ExitTree()=>FinishCombatTestItemsBoundaryTransport();
}
