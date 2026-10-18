using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Authentication already requires EquipmentCombatAccepted == EnableEquipmentCombat.
    // CanUseCombatPractice additionally checks the current admitted connection/world owner.
    private bool MobileBagInspectionAvailable(MobileBootstrapClient owner) =>
        ReferenceEquals(_mobile, owner) && owner.EnableEquipmentCombat && owner.CanUseCombatPractice &&
        !_mobileExiting && !_leaving && !_logoutPending;

    private void InitializeMobileBagInspection()
    {
        _ui.MobileBagInspectionRequested += state =>
        {
            if (_mobile is not { } owner || !MobileBagInspectionAvailable(owner) ||
                _ui.TextFocused || !_ui.MobileEquipmentOpen || !ReferenceEquals(state, owner.EquipmentState) ||
                !state.Active || state.Busy) return false;
            // Explicit click only. Existing service keeps its current-scope/GUID/Serial/revision gates.
            return owner.TryRequestEquipmentInspection();
        };
    }
}
