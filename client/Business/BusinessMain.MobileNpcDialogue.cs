using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileBootstrapClient? _mobileNpcViewOwner;
    private New_OrdinaryRenderScope? _mobileNpcViewScope;
    private New_OrdinaryObject? _mobileNpcViewTarget;
    private object? _mobileNpcViewCreation, _mobileNpcViewToken;
    private ulong? _mobileNpcViewSequence, _mobileNpcHiddenSequence;
    private bool _mobileNpcViewWasOpen;
    private readonly MobileNpcRequestFeedback _mobileNpcRequestFeedback = new();
    private MobileBootstrapClient? _mobileNpcFeedbackOwner;
    private New_OrdinaryRenderScope? _mobileNpcFeedbackScope;

    private void ResetMobileNpcRequestFeedback()
    {
        _mobileNpcRequestFeedback.Reset();
        _mobileNpcFeedbackOwner = null; _mobileNpcFeedbackScope = null;
    }
    private void ShowMobileNpcRequestFeedback(MobileBootstrapClient owner)
    {
        if (!ReferenceEquals(owner, _mobile) || owner.Phase != MobileBootstrapPhase.InMap ||
            !owner.Connection.Connected || owner.OrdinaryScope is not { Registry.Active: true } scope) return;
        if (!ReferenceEquals(owner, _mobileNpcFeedbackOwner) || !ReferenceEquals(scope, _mobileNpcFeedbackScope))
        {
            ResetMobileNpcRequestFeedback();
            _mobileNpcFeedbackOwner = owner; _mobileNpcFeedbackScope = scope;
        }
        if (_mobileNpcRequestFeedback.Observe(owner.NpcDialogue) is { } notice)
            _ui.SetAdventureNotice(notice, prominent: true);
    }

    private void ResetMobileNpcDialogueView()
    {
        _ui.CloseMobileNpcMenu();
        _mobileNpcViewOwner = null; _mobileNpcViewScope = null; _mobileNpcViewTarget = null;
        _mobileNpcViewCreation = _mobileNpcViewToken = null;
        _mobileNpcViewSequence = _mobileNpcHiddenSequence = null; _mobileNpcViewWasOpen = false;
    }
    private void ProcessMobileNpcDialogue()
    {
        ProcessMobileStarter261();
        if (!_mobileNpcDialogueEnabled || _mobile is not { EnableNpcDialogue: true, Phase: MobileBootstrapPhase.InMap } owner ||
            _leaving || _logoutPending || _mobileExiting || !owner.Connection.Connected ||
            owner.OrdinaryScope is not { Registry.Active: true } scope)
        { ResetMobileNpcDialogueView(); ResetMobileNpcRequestFeedback(); return; }
        // Observe before the inactive-owner early return: timeout retires the menu
        // while its original missing-41 safety fence still blocks another request.
        ShowMobileNpcRequestFeedback(owner);
        var snapshot = owner.NpcDialogue;
        var target = scope.Registry.FindController(snapshot.Npc);
        if (!snapshot.Active || target is null || !scope.Current(target)) { ResetMobileNpcDialogueView(); return; }
        if (!ReferenceEquals(owner, _mobileNpcViewOwner) || !ReferenceEquals(scope, _mobileNpcViewScope) ||
            !ReferenceEquals(target, _mobileNpcViewTarget) || !ReferenceEquals(target.CreationIdentity, _mobileNpcViewCreation))
        {
            ResetMobileNpcDialogueView();
            _mobileNpcViewOwner = owner; _mobileNpcViewScope = scope; _mobileNpcViewTarget = target; _mobileNpcViewCreation = target.CreationIdentity;
        }
        // Closing a window is local. In-flight packets still synchronize the facade,
        // but their completion must not reopen a window the player dismissed.
        if (_mobileNpcViewWasOpen && !_ui.MobileNpcMenuOpen)
        { _mobileNpcHiddenSequence = snapshot.PendingSequence ?? snapshot.CompletedSequence; _mobileNpcViewWasOpen = false; }
        if (snapshot.Pending) { _ui.SetMobileNpcMenuPending(true); return; }
        if (!snapshot.EndOfResponse || snapshot.CompletedSequence is not { } sequence || sequence == _mobileNpcViewSequence) return;
        _mobileNpcViewSequence = sequence;
        if (sequence == _mobileNpcHiddenSequence || _ui.ModalOpen && !_ui.MobileNpcMenuOpen) return;
        if (snapshot.Options.Count == 0 && string.IsNullOrEmpty(snapshot.Text))
        { _ui.CloseMobileNpcMenu(); _mobileNpcViewWasOpen = false; return; }
        var token = new object(); _mobileNpcViewToken = token;
        _mobileNpcViewWasOpen = _ui.ShowMobileNpcMenu(snapshot, token, index =>
        {
            if (!_mobileNpcDialogueEnabled || !ReferenceEquals(_mobile, owner) || !ReferenceEquals(owner.OrdinaryScope, scope) ||
                !scope.Current(target) || !ReferenceEquals(target.CreationIdentity, _mobileNpcViewCreation) ||
                !_ui.MobileNpcMenuCurrent(token) || !ReferenceEquals(_mobileNpcViewToken, token)) return false;
            var current = owner.NpcDialogue;
            return current.Active && !current.Pending && current.CompletedSequence == sequence && current.Error == 0 &&
                current.Options.Any(option => option.Index == index) && owner.TryReplyNpc(index, out _);
        });
    }
}
