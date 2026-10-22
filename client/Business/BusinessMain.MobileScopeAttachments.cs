using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Geometry completion is independent of the source NPC roster. Source
    // begin/chunk/commit arrives only after45 ->42 ->hero82. Waiting for its
    // ordinary scope here deadlocks45 and leaves the earlier remote scope
    // unattached. Legacy profiles still require their already-created scope.
    private void MobileGeometryLoaded(MobileBootstrapViewBinding binding)
    {
        if (_mobile is not { } owner || !TryAttachMobileMapScopes(binding) || !ReferenceEquals(_mobile, owner)) return;
        owner.CompleteMapLoad(binding.ScopeEpoch); // Exact current owner; idempotent.
    }

    // Also called after Pump for source mode, so a delayed committed roster is
    // attached before the first NPC reconciliation. AdventureView owns adapter
    // identity/idempotence and clears both adapters when its binding retires.
    private bool TryAttachMobileMapScopes(MobileBootstrapViewBinding binding)
    {
        if (_mobile is not { } owner || owner.Presentation.Map is not { } map) return false;
        long authentication = owner.AuthenticationGeneration;
        bool Current() => !_mobileExiting && !_leaving && !_logoutPending && ReferenceEquals(_mobile, owner) &&
            owner.Connection.Connected && owner.InstanceId == binding.FacadeId &&
            owner.ConnectionGeneration == binding.ConnectionGeneration && owner.AuthenticationGeneration == authentication &&
            owner.ScopeEpoch == binding.ScopeEpoch && owner.Presentation.Map == map &&
            map.HeroGuid == binding.HeroGuid && map.InstanceGuid == binding.InstanceGuid &&
            owner.Phase is MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter or MobileBootstrapPhase.InMap &&
            _adventure.MobileBinding == binding && _adventure.MobileReadyFor(binding);
        if (!Current()) return false;
        bool ordinaryRequired = owner.HasOrdinaryNpcPresentation && (owner.EnableSourceWorld || map.Definition.AllowsOrdinaryCreature);
        var ordinary = ordinaryRequired ? owner.OrdinaryScope : null;
        var remote = owner.RemotePlayerScope;
        if (ordinaryRequired && ordinary is null && !owner.EnableSourceWorld ||
            ordinary is not null && !ordinary.Registry.Active || remote is not null && !remote.Registry.Active) return false;
        if (ordinary is not null)
        {
            _adventure.AttachOrdinaryObjects(ordinary, () => Current() && ReferenceEquals(owner.OrdinaryScope, ordinary));
            if (!Current()) return false;
        }
        if (remote is not null)
        {
            _adventure.AttachRemotePlayers(remote, () => Current() && ReferenceEquals(owner.RemotePlayerScope, remote));
            if (!Current()) return false;
        }
        return true;
    }

    // Allowlisted local codes only. Do not print arbitrary exception text,
    // authentication payloads or account data into a future GUI diagnostic.
    private static string MobileScopeFailureReason(Exception error) => error.Message switch
    {
        "ordinary_scope_not_attached" => "ordinary_scope_not_attached",
        "ordinary_scope_binding_invalid" => "ordinary_scope_binding_invalid",
        "ordinary_adapter_already_attached" => "ordinary_adapter_already_attached",
        "remote_actor_failed" => "remote_actor_failed",
        "mobile_ordinary_asset_failure" => "mobile_ordinary_asset_failure",
        _ => "unclassified_message_withheld"
    };
}
