using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void InitializeMobileEquipment()
    {
        _ui.MobileEquipmentToggleRequested += ToggleMobileEquipment;
        InitializeMobileBagInspection();
        _ui.MobileEquipmentRequested += (state, item) =>
        {
            if (_mobile is not { EquipmentInventoryEnabled: true } owner ||
                !ReferenceEquals(state, owner.EquipmentState) || !_ui.MobileEquipmentOpen) return;
            bool queued = owner.RequestEquipment(state, item);
            _ui.ObserveMobileEquipmentDispatch(state, item, queued);
            RefreshMobileEquipmentPresentation(owner, state);
        };
        _ui.MobileManualLevelUpRequested += (state, hero) =>
        {
            if (_mobile is not { EnableManualLevelUp: true, Phase: MobileBootstrapPhase.InMap } owner ||
                _mobileExiting || _leaving || _logoutPending || !_ui.MobileEquipmentOpen ||
                !ReferenceEquals(state, owner.EquipmentState) || !state.Active ||
                !ReferenceEquals(hero, owner.Presentation.Hero)) return;
            bool queued = owner.TryRequestManualLevelUp();
            _ui.ShowMobileManualLevelUpDispatch(hero, queued);
            RefreshMobileEquipmentPresentation(owner, state);
        };
    }
    private bool MobileManualLevelUpCanRequest(MobileBootstrapClient owner) =>
        !_mobileExiting && !_leaving && !_logoutPending && ReferenceEquals(owner, _mobile) &&
        owner.CanRequestManualLevelUp;
    private void RefreshMobileEquipmentPresentation(MobileBootstrapClient owner, MobileEquipmentState state)
    {
        _ui.ObserveMobileEquipment(state, owner.Presentation.CurrentCash, owner.Presentation,
            owner.EnableManualLevelUp, MobileManualLevelUpCanRequest(owner), owner.NextLevelExperienceCost,
            MobileBagInspectionAvailable(owner));
        _ui.ObserveMobileBagInspection(state, owner.CombatPractice.State, owner.EquipmentInspection);
    }
    private void ProcessMobileEquipment()
    {
        if (!_ui.MobileEquipmentOpen) return;
        if (_mobile is not { EquipmentInventoryEnabled: true, Phase: MobileBootstrapPhase.InMap, EquipmentState: { Active: true } state } owner ||
            _mobileExiting || _leaving || _logoutPending)
        { _ui.ResetMobileEquipment(); return; }
        RefreshMobileEquipmentPresentation(owner, state);
    }
    private bool _mobileInspectionEscapeHeld;
    private bool MobileEquipmentInput(InputEvent input)
    {
        // Do not let a repeat of the same Escape close the bag after closing its tip.
        if (input is InputEventKey { Keycode: Key.Escape } escape)
        {
            if (!escape.Pressed || !escape.Echo) _mobileInspectionEscapeHeld = false;
            else if (_mobileInspectionEscapeHeld)
            { GetViewport().SetInputAsHandled(); return true; }
        }
        if (_mobile is not { EquipmentInventoryEnabled: true } ||
            input is not InputEventKey { Pressed: true, Echo: false } key || _ui.TextFocused) return false;
        if (key.Keycode == Key.Escape && _ui.MobileEquipmentOpen)
        {
            if (_ui.TryCloseMobileBagInspection()) _mobileInspectionEscapeHeld = true;
            else _ui.ResetMobileEquipment();
            GetViewport().SetInputAsHandled(); return true;
        }
        if (key.Keycode is not (Key.I or Key.F4)) return false;
        if (!ToggleMobileEquipment()) return false;
        GetViewport().SetInputAsHandled(); return true;
    }
    private bool ToggleMobileEquipment()
    {
        // Keyboard and the original HUD bag icon use this same current-owner admission.
        if (_ui.TextFocused || _ui.ModalOpen && !_ui.MobileEquipmentOpen ||
            _mobileExiting || _leaving || _logoutPending ||
            _mobile is not { EquipmentInventoryEnabled: true, Phase: MobileBootstrapPhase.InMap,
                EquipmentState: { Active: true } state } owner || !owner.Connection.Connected) return false;
        if (_ui.MobileEquipmentOpen) _ui.ResetMobileEquipment();
        else
        {
            if (owner.CanUseCombatMedicine) owner.TryRequestMedicineState();
            ObserveMobileMedicineBag(owner);
            _ui.ShowMobileEquipment(state, owner.Presentation.CurrentCash, owner.Presentation,
                owner.EnableManualLevelUp, MobileManualLevelUpCanRequest(owner), owner.NextLevelExperienceCost,
                MobileBagInspectionAvailable(owner));
        }
        return true;
    }

}
