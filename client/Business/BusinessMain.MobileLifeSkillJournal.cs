using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileBootstrapClient? _mobileLifeOwner;
    private uint _mobileLifeCharacter;
    private long _mobileLifeConnection, _mobileLifeAuthentication;
    private void InitializeMobileLifeSkillJournal()
    {
        _ui.OrdinarySkillsOpenRequested += OpenMobileLifeSkillJournal;
        _ui.MobileLifeCostPointQueryRequested += QueryMobileLifeCostPoints;
    }
    private bool MobileLifeOwnerCurrent(MobileBootstrapClient owner) => MobileBootstrapEnabled &&
        ReferenceEquals(owner, _mobile) && owner.CanQueryLifeSkills && owner.Phase == MobileBootstrapPhase.InMap &&
        !_mobileExiting && !_leaving && !_logoutPending && _adventure.HeroReady;
    private void OpenMobileLifeSkillJournal()
    {
        if (_mobile is not {} owner || !MobileLifeOwnerCurrent(owner)) return;
        if (_ui.MobileLifeSkillJournalOpen) { owner.CancelLifeCostPointQuery(); _ui.CloseMobileLifeSkillJournal(); return; }
        if (_ui.ModalOpen) return;
        owner.CancelLifeCostPointQuery();
        // A real RPC is issued for each opening. Loading and errors never imply an empty learned list.
        owner.TryRequestLifeSkills(out _);
        var snapshot = owner.LifeSkills;
        _mobileLifeOwner = owner; _mobileLifeCharacter = snapshot.CharacterId;
        _mobileLifeConnection = snapshot.ConnectionGeneration; _mobileLifeAuthentication = snapshot.AuthenticationGeneration;
        _ui.OpenMobileLifeSkillJournal(snapshot);
        _ui.UpdateMobileLifeCostPoints(owner.LifeCostPoints);
    }
    private void ProcessMobileLifeSkillJournal()
    {
        if (_mobile is {} current && MobileLifeOwnerCurrent(current)) _ui.BindMobileLifeSkillJournalHud();
        if (_mobileLifeOwner is not {} owner) return;
        var snapshot = owner.LifeSkills;
        if (!MobileLifeOwnerCurrent(owner) || snapshot.CharacterId != _mobileLifeCharacter ||
            snapshot.ConnectionGeneration != _mobileLifeConnection || snapshot.AuthenticationGeneration != _mobileLifeAuthentication)
        {
            owner.CancelLifeCostPointQuery(); _ui.CloseMobileLifeSkillJournal(); _mobileLifeOwner = null; return;
        }
        if (!_ui.MobileLifeSkillJournalOpen) { owner.CancelLifeCostPointQuery(); _mobileLifeOwner = null; return; }
        _ui.UpdateMobileLifeSkillJournal(snapshot);
        _ui.UpdateMobileLifeCostPoints(owner.LifeCostPoints);
    }
    private void QueryMobileLifeCostPoints()
    {
        if (_mobileLifeOwner is not {} owner || !MobileLifeOwnerCurrent(owner) || !_ui.MobileLifeSkillJournalOpen) return;
        var snapshot = owner.LifeSkills;
        if (snapshot.CharacterId != _mobileLifeCharacter || snapshot.ConnectionGeneration != _mobileLifeConnection ||
            snapshot.AuthenticationGeneration != _mobileLifeAuthentication) return;
        owner.TryRequestLifeCostPoints(out _);
        _ui.UpdateMobileLifeCostPoints(owner.LifeCostPoints);
    }
    private bool MobileLifeSkillJournalInput(InputEvent input)
    {
        if (input is not InputEventKey { Pressed: true, Echo: false } key) return false;
        if (key.Keycode == Key.Escape && _ui.MobileLifeSkillJournalOpen)
        { _mobileLifeOwner?.CancelLifeCostPointQuery(); _ui.CloseMobileLifeSkillJournal(); GetViewport().SetInputAsHandled(); return true; }
        if (key.Keycode != Key.F5 || _ui.TextFocused || _mobile is not {} owner || !MobileLifeOwnerCurrent(owner)) return false;
        OpenMobileLifeSkillJournal(); GetViewport().SetInputAsHandled(); return true;
    }
}
