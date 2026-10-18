using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void InitializeMobileEquipment()
    {
        _ui.MobileEquipmentRequested += (state, item) =>
        {
            if (_mobile is not { EnableEquipmentPreview: true } owner ||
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
    private void RefreshMobileEquipmentPresentation(MobileBootstrapClient owner, MobileEquipmentState state) =>
        _ui.ObserveMobileEquipment(state, owner.Presentation.CurrentCash, owner.Presentation,
            owner.EnableManualLevelUp, MobileManualLevelUpCanRequest(owner), owner.NextLevelExperienceCost);
    private void ProcessMobileEquipment()
    {
        if (!_ui.MobileEquipmentOpen) return;
        if (_mobile is not { EnableEquipmentPreview: true, Phase: MobileBootstrapPhase.InMap, EquipmentState: { Active: true } state } owner ||
            _mobileExiting || _leaving || _logoutPending)
        { _ui.ResetMobileEquipment(); return; }
        RefreshMobileEquipmentPresentation(owner, state);
    }
    private bool MobileEquipmentInput(InputEvent input)
    {
        if (_mobile is not { EnableEquipmentPreview: true } owner ||
            input is not InputEventKey { Pressed: true, Echo: false } key || _ui.TextFocused) return false;
        if (key.Keycode == Key.Escape && _ui.MobileEquipmentOpen)
        { _ui.ResetMobileEquipment(); GetViewport().SetInputAsHandled(); return true; }
        if (key.Keycode is not (Key.I or Key.F4)) return false;
        if (_ui.MobileEquipmentOpen) _ui.ResetMobileEquipment();
        else if (!_mobileExiting && !_leaving && !_logoutPending &&
            owner.Phase == MobileBootstrapPhase.InMap && owner.EquipmentState is { Active: true } state)
        {
            if (owner.CanUseCombatMedicine) owner.TryRequestMedicineState();
            ObserveMobileMedicineBag(owner);
            _ui.ShowMobileEquipment(state, owner.Presentation.CurrentCash, owner.Presentation,
                owner.EnableManualLevelUp, MobileManualLevelUpCanRequest(owner), owner.NextLevelExperienceCost);
        }
        GetViewport().SetInputAsHandled(); return true;
    }
}
