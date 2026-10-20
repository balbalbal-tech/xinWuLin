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
        var distance = MobileCombatTargetDistance.Unknown;
        if (selected.Owner.RepeatedPath is { IsRetired: false } path)
        {
            // Use the same current predictor/snapshot pair as Networking, not
            // an actor transform, remembered UID, or an inferred skill range.
            var self = path.Motion.Position;
            var target = selected.Entry.Snapshot().Body.Locatable.Position;
            distance = MobileCombatTargetDistance.Observe(selected.Owner.BladeTargetLocallyInRange(selected.Entry),
                self.X, self.Y, self.Z, target.X, target.Y, target.Z);
        }
        _ui.ObserveMobileCombatTargetInfo(MobileCombatTargetInfo.Observe(true, actual.Dead,
            actual.Name, actual.Health64, actual.MaximumHealth64, distance));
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
