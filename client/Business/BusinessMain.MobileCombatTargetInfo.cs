namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private void SyncMobileCombatTargetInfo(MobileCombatSelection selected)
    {
        // Reuse the exact existing owner/scope/creation/death selection gate.
        // Looking up a matching UID never selects a replacement creation.
        if (!MobileCombatTargetCurrent(selected)) { _ui.ClearMobileCombatTargetInfo(); return; }
        var actual = selected.Scope.Project(selected.Entry);
        _ui.ObserveMobileCombatTargetInfo(MobileCombatTargetInfo.Observe(true, actual.Dead,
            actual.Name, actual.Health64, actual.MaximumHealth64));
    }
}
