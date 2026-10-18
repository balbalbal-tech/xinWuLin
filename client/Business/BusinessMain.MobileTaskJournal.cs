using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileBootstrapClient? _mobileTaskJournalOwner;
    private MobileMapPresentation? _mobileTaskJournalMap;
    private object? _mobileTaskJournalScope;
    private uint _mobileTaskJournalCharacter;
    private long _mobileTaskJournalConnection, _mobileTaskJournalAuthentication;
    private bool _mobileTaskJournalRequestRejected;

    private void InitializeMobileTaskJournal() => _ui.MobileTaskJournalToggleRequested += ToggleMobileTaskJournal;

    private bool MobileTaskJournalOwnerCurrent(MobileBootstrapClient owner) => MobileBootstrapEnabled &&
        ReferenceEquals(owner, _mobile) && owner.Connection.Connected && owner.Phase == MobileBootstrapPhase.InMap &&
        !_mobileExiting && !_leaving && !_logoutPending && _ui.Page == "adventure" && _selected != 0;

    private bool MobileTaskJournalScopeCurrent(MobileBootstrapClient owner) => MobileTaskJournalOwnerCurrent(owner) &&
        _selected == _mobileTaskJournalCharacter && owner.ConnectionGeneration == _mobileTaskJournalConnection &&
        owner.AuthenticationGeneration == _mobileTaskJournalAuthentication &&
        ReferenceEquals(owner.Presentation.Map, _mobileTaskJournalMap) &&
        ReferenceEquals(owner.OrdinaryScope, _mobileTaskJournalScope);

    private bool ToggleMobileTaskJournal()
    {
        if (_ui.TextFocused || _ui.ModalOpen && !_ui.MobileTaskJournalOpen) return false;
        if (_ui.MobileTaskJournalOpen) { CloseMobileTaskJournal(); return true; }
        if (_mobile is not { } owner || !MobileTaskJournalOwnerCurrent(owner) || !_adventure.HeroReady ||
            MobileHeroActionsBlocked || owner.RepeatedPath is { ActiveOperation: not null } ||
            !owner.MovementWritesCompleted || owner.MovementWritesFailed) return false;
        _mobileTaskJournalOwner = owner; _mobileTaskJournalMap = owner.Presentation.Map;
        _mobileTaskJournalScope = owner.OrdinaryScope; _mobileTaskJournalCharacter = _selected;
        _mobileTaskJournalConnection = owner.ConnectionGeneration;
        _mobileTaskJournalAuthentication = owner.AuthenticationGeneration;
        _mobileTaskJournalRequestRejected = false;
        _ui.OpenMobileTaskJournal(RefreshMobileTaskJournal);
        RenderMobileTaskJournal(owner); // Reads an already received snapshot. Opening sends no request.
        return true;
    }

    private void RefreshMobileTaskJournal()
    {
        if (_mobileTaskJournalOwner is not { } owner || !MobileTaskJournalScopeCurrent(owner) ||
            !_ui.MobileTaskJournalOpen) return;
        var snapshot = owner.Starter261;
        if (!owner.CanUseStarter261 || snapshot.State == MobileStarter261LoadState.Loading || snapshot.PendingOpcode is not null)
        { RenderMobileTaskJournal(owner); return; }
        _mobileTaskJournalRequestRejected = !owner.TryRequestStarter261State();
        RenderMobileTaskJournal(owner);
    }

    private void ProcessMobileTaskJournal()
    {
        if (_mobileTaskJournalOwner is not { } owner) return;
        if (!MobileTaskJournalScopeCurrent(owner) || !_ui.MobileTaskJournalOpen)
        { CloseMobileTaskJournal(); return; }
        RenderMobileTaskJournal(owner);
    }

    private void RenderMobileTaskJournal(MobileBootstrapClient owner) => _ui.UpdateMobileTaskJournal(
        MobileTaskJournalDisplay.Project(owner.Starter261, _mobileTaskJournalCharacter,
            owner.EnteredMap?.InstanceGuid.MapId ?? 0, MobileTaskJournalScopeCurrent(owner),
            owner.CanUseStarter261, _mobileTaskJournalRequestRejected));

    private void CloseMobileTaskJournal()
    {
        _mobileTaskJournalOwner = null; _mobileTaskJournalMap = null; _mobileTaskJournalScope = null;
        _mobileTaskJournalCharacter = 0; _mobileTaskJournalRequestRejected = false;
        _ui.CloseMobileTaskJournal(); // Local dismissal only, never StarterStory Close or another mutation.
    }

    private bool MobileTaskJournalInput(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Echo: false } key) return false;
        if (key.Keycode == Key.Escape && _ui.MobileTaskJournalOpen)
        { CloseMobileTaskJournal(); GetViewport().SetInputAsHandled(); return true; }
        if (key.Keycode != Key.F6 || !ToggleMobileTaskJournal()) return false;
        GetViewport().SetInputAsHandled(); return true;
    }
}
