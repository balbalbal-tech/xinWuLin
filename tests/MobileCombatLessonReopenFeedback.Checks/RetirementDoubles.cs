#pragma warning disable CS0649, CS0414
// Direct actual retirement method boundary. NOT a whole map dispatcher fixture.
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    private CancellationTokenSource _combatCancellation=new();
    private readonly List<object> _combatRebuildTargets=[],_combatRetaliationEvents=[];
    private int _combatPendingDisplay,_combatImpactOrdinal;
    private bool _combatHasSpeed,_combatWenshuCastConfirmed;
    public int RegisteredPendingForChecks=>_pending.Count;
    public bool DeadlineCompletedForChecks(string id)=>_controlDeadline.Completed.Contains(id);
    public void RetirePracticeForChecks()=>RetireCombatPractice();
    // Explicit excluded sibling cleanup domains; only correlation/cache retirement tested.
    private void ClearPracticeStopRoot(){}
    private void ClearCombatPracticeCooldown(){}
    private void ClearCombatDaxumiWindow(){}
    private void ClearFuhuTiming(){}
    private void ClearLuohanTiming(){}
    private void ClearJiayeTiming(){}
    private void RetireBasicAttack(){}
    private void RetireLethalRetaliation(){}
}
