using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private MobileBootstrapClient? _remoteCombatReceiptOwner;
    private long _remoteCombatReceiptCursor;
    private void ProcessRemoteCombatPreview(MobileBootstrapClient owner)
    {
        if (!ReferenceEquals(owner, _remoteCombatReceiptOwner))
        { _remoteCombatReceiptOwner = owner; _remoteCombatReceiptCursor = 0; _adventure.ClearRemoteCombatPreview(); }
        // Retire an old full82/death epoch before a new193 in the same Pump can
        // bind a fresh root on the same rendered actor.
        _adventure.ReconcileRemoteCombatPreview(owner);
        foreach (var receipt in owner.RemoteCombatEvents)
        {
            if (receipt.Sequence <= _remoteCombatReceiptCursor) continue;
            _remoteCombatReceiptCursor = receipt.Sequence;
            if (!_mobileExiting && !_leaving && !_logoutPending && !_worldProfileRejected && _ui.Page == "adventure" &&
                ReferenceEquals(owner, _mobile) && owner.CanUseRemoteCombatPreview)
                _adventure.ObserveRemoteCombatEvent(owner, receipt);
        }
        _adventure.ReconcileRemoteCombatPreview(owner);
    }
}
