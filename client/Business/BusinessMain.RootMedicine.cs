using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileBootstrapClient? _rootMedicineOwner;
    private object? _rootMedicineHero;
    private long _rootMedicineScope = -1;
    private bool _rootMedicineInitialRead;
    private bool MobileRootMedicineOwnerCurrent(MobileBootstrapClient owner) => MobileBladeDamageUiEnabled &&
        MobileBootstrapEnabled && !_worldProfileRejected && !_mobileExiting && !_leaving && !_logoutPending &&
        _ui.Page == "adventure" && ReferenceEquals(owner, _mobile) && owner.Phase == MobileBootstrapPhase.InMap &&
        owner.Connection.Connected && owner.CanUseBladeRootMedicine;
    private void ResetMobileRootMedicine()
    {
        _rootMedicineOwner = null; _rootMedicineHero = null; _rootMedicineScope = -1; _rootMedicineInitialRead = false;
        _ui?.ResetMobileRootMedicine();
    }
    private void ProcessMobileRootMedicine(MobileBootstrapClient owner)
    {
        if (owner.Presentation.Hero is not { } hero) { ResetMobileRootMedicine(); return; }
        if (!ReferenceEquals(owner, _rootMedicineOwner) || !ReferenceEquals(hero, _rootMedicineHero) || owner.ScopeEpoch != _rootMedicineScope)
        {
            ResetMobileRootMedicine(); CloseMobileMedicineClaim(); _ui.ResetMobileMedicineBag();
            _ui.ResetMobileMedicineShortcut(); _ui.ResetMobileHpMedicineShortcut();
            _rootMedicineOwner = owner; _rootMedicineHero = hero; _rootMedicineScope = owner.ScopeEpoch;
        }
        // At most one actually submitted initial read per current owner/scope.
        // Opening K or the existing bag explicitly requests a later refresh.
        if (!_rootMedicineInitialRead && !owner.RootMedicine.Pending)
            _rootMedicineInitialRead = owner.TryRequestRootMedicineState();
        ObserveMobileRootMedicine(owner);
    }
    private void ObserveMobileRootMedicine(MobileBootstrapClient owner)
    {
        if (!MobileRootMedicineOwnerCurrent(owner) || owner.Presentation.Hero is not { } hero)
        { _ui.ResetMobileRootMedicine(); return; }
        long scope = owner.ScopeEpoch;
        bool Current() => MobileRootMedicineOwnerCurrent(owner) && ReferenceEquals(hero, owner.Presentation.Hero) && owner.ScopeEpoch == scope;
        _ui.ObserveMobileRootMedicine(owner, hero, _mobileTumoUiIdentity, owner.RootMedicine, owner.CanSupplyRootMedicine||owner.CanSupplyConfiguredRootMedicine,
            owner.Presentation.CurrentHp, owner.Presentation.CurrentMaxHp, owner.Presentation.CurrentMp, owner.Presentation.CurrentMaxMp,
            item => Current() && owner.CanUseRootMedicine(item),
            () =>
            {
                if (!Current() || !_ui.MobileTumoDemoOpen) return false;
                bool queued = owner.CanSupplyConfiguredRootMedicine?owner.TrySupplyConfiguredRootMedicine():owner.TrySupplyRootMedicine(); ObserveMobileRootMedicine(owner); return queued;
            }, (item, revision) =>
            {
                if (!Current() || !_ui.MobileEquipmentOpen || owner.RootMedicine.Value is not { } state || state.Revision != revision ||
                    !state.Items.Any(current => ReferenceEquals(current, item))) return false;
                bool queued = owner.TryUseRootMedicine(item); ObserveMobileRootMedicine(owner); return queued;
            }, (item, revision) =>
            {
                if (!Current() || _ui.ModalOpen || _ui.TextFocused || owner.RootMedicine.Value is not { } state || state.Revision != revision ||
                    !state.Items.Any(current => ReferenceEquals(current, item))) return false;
                // Submit once through the existing authorization/88 receiver. Never send an extra88 or mutate local resources.
                bool queued = owner.TryUseRootMedicine(item); ObserveMobileRootMedicine(owner); return queued;
            });
    }
}
