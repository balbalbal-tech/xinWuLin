using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private void LegacyMobileGeometryLoaded(MobileBootstrapViewBinding binding)
    {
        if (_mobileExiting || _leaving || _logoutPending || _mobile is not { } owner ||
            owner.InstanceId != binding.FacadeId || owner.ConnectionGeneration != binding.ConnectionGeneration ||
            owner.ScopeEpoch != binding.ScopeEpoch || owner.Presentation.Map is not { } map ||
            map.HeroGuid != binding.HeroGuid || map.InstanceGuid != binding.InstanceGuid ||
            _adventure.MobileBinding != binding || !_adventure.MobileReadyFor(binding)) return;
        if (owner.HasOrdinaryNpcPresentation && map.Definition.AllowsOrdinaryCreature)
        {
            if (owner.OrdinaryScope is not { } scope || !scope.Registry.Active) return;
            long authentication = owner.AuthenticationGeneration;
            _adventure.AttachOrdinaryObjects(scope, () => ReferenceEquals(_mobile, owner) &&
                owner.Connection.Connected && owner.ConnectionGeneration == binding.ConnectionGeneration &&
                owner.AuthenticationGeneration == authentication && owner.ScopeEpoch == binding.ScopeEpoch &&
                ReferenceEquals(owner.OrdinaryScope, scope));
        }
        if(owner.RemotePlayerScope is { } remote)
            _adventure.AttachRemotePlayers(remote,()=>ReferenceEquals(_mobile,owner)&&owner.Connection.Connected&&ReferenceEquals(owner.RemotePlayerScope,remote)&&owner.Presentation.Map==map);
        owner.CompleteMapLoad(binding.ScopeEpoch); // Idempotent; empty45 on this exact owner only.
    }
}
