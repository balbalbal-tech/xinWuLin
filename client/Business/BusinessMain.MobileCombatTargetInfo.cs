namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private void SyncMobileBladeTargetInfo()
    {
        // NEW menu25/root-combat presentation. This mode owns a different
        // selection from practice; never substitute a same-UID lookup or keep
        // the previous HP when its exact owner/scope/creation/death gate fails.
        // Non-blade modes leave the practice consumer alone.
        if (!MobileBladeUiEnabled) return;
        if (!MobileBladeDamageUiEnabled || _mobileTumoSelected is not { } selected ||
            !MobileTumoSelectionCurrent(selected))
        { _ui.ClearMobileCombatTargetInfo(); return; }
        var actual = selected.Scope.Project(selected.Entry);
        _ui.ObserveMobileCombatTargetInfo(MobileCombatTargetInfo.Observe(true, actual.Dead,
            actual.Name, actual.Health64, actual.MaximumHealth64));
    }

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
