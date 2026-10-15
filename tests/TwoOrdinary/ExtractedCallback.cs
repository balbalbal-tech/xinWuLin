using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
internal sealed record MobileBootstrapViewBinding(Guid FacadeId,long ConnectionGeneration,long ScopeEpoch,ObjGuid HeroGuid,InstGuid InstanceGuid);
internal sealed class ReadyView { public MobileBootstrapViewBinding? MobileBinding; public bool Ready=true; public int AttachCount; public bool MobileReadyFor(MobileBootstrapViewBinding b)=>Ready&&MobileBinding==b; public void AttachOrdinaryObjects(New_OrdinaryRenderScope s,Func<bool> current){if(current())AttachCount++;} }
internal sealed class CallbackHarness {
 private bool _mobileExiting=false,_leaving=false,_logoutPending=false;
 private MobileBootstrapClient? _mobile;private ReadyView _adventure=new();
 public CallbackHarness(MobileBootstrapClient c,MobileBootstrapViewBinding b){_mobile=c;_adventure.MobileBinding=b;}
 public int AttachCount => _adventure.AttachCount;
 public void Invoke(MobileBootstrapViewBinding b)=>MobileGeometryLoaded(b);
    private void MobileGeometryLoaded(MobileBootstrapViewBinding binding)
    {
        if (_mobileExiting || _leaving || _logoutPending || _mobile is not { } owner ||
            owner.InstanceId != binding.FacadeId || owner.ConnectionGeneration != binding.ConnectionGeneration ||
            owner.ScopeEpoch != binding.ScopeEpoch || owner.Presentation.Map is not { } map ||
            map.HeroGuid != binding.HeroGuid || map.InstanceGuid != binding.InstanceGuid ||
            _adventure.MobileBinding != binding || !_adventure.MobileReadyFor(binding)) return;
        if (owner.EnableOrdinaryCreature && map.Definition.AllowsOrdinaryCreature)
        {
            if (owner.OrdinaryScope is not { } scope || !scope.Registry.Active) return;
            long authentication = owner.AuthenticationGeneration;
            _adventure.AttachOrdinaryObjects(scope, () => ReferenceEquals(_mobile, owner) &&
                owner.Connection.Connected && owner.ConnectionGeneration == binding.ConnectionGeneration &&
                owner.AuthenticationGeneration == authentication && owner.ScopeEpoch == binding.ScopeEpoch &&
                ReferenceEquals(owner.OrdinaryScope, scope));
        }
        owner.CompleteMapLoad(binding.ScopeEpoch); // Idempotent; empty45 on this exact owner only.
    }
}
