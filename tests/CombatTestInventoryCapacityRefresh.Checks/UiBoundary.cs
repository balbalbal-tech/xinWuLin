using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;
// Explicit test seam: no Godot, retained panel, original construction, request or socket.
// Open/current owner, Reset/Busy actions and render calls are controlled observations.
public partial class GameUi
{
    private CombatTestState? _combatItemsState;
    internal bool MobileOpen=true;
    private bool CombatTestItemsOpen=>MobileOpen;
    internal CombatTestState Rendered;
    internal string Summary;
    internal int RenderCalls,ResetCalls,BusyCalls;
    internal bool Busy;
    internal GameUi(CombatTestState state)
    { _combatItemsState=Rendered=state;Summary=CombatTestInventorySummary.Compact(state); }
    private void RenderCombatTestItems()
    { RenderCalls++;Rendered=_combatItemsState??throw new InvalidOperationException("render_before_state");Summary=CombatTestInventorySummary.Compact(Rendered); }
    private void ResetCombatTestItems()
    { ResetCalls++;_combatItemsState=null;MobileOpen=false; }
    private void SetCombatTestItemsBusy(bool busy){BusyCalls++;Busy=busy;}
}
