using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    internal int ReadMobileIsolateBitTask(MobilePlayerSenderLease lease,IsolatePreExportScope isolate,int bitIndex)
    {
        lock(_gate)
        {
            var peer=ValidateMobilePlayerSender(lease);var scope=peer.MobileWorld!;var runtime=scope.Runtime!;
            int index=scope.Registry.InspectPlayerBacking(runtime).PlayerPoolIndex;
            void Validate()
            {
                if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!ReferenceEquals(peer.MobileWorld,scope)||
                    !ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.Registry,lease.Registry))
                    throw new InvalidOperationException("mobile_isolate_player_scope_stale");
                var p=scope.Registry.InspectPlayerBacking(runtime);
                if(!ReferenceEquals(p.PlayerLifetime,lease.PlayerLifetime)||p.PlayerAddress!=lease.PlayerAddress||p.PlayerPoolIndex!=index)
                    throw new InvalidOperationException("mobile_isolate_player_lifetime_stale");
            }
            Validate();
            int value=isolate.ReadCurrentPlayerBit(index,bitIndex,key=>
            {
                Validate();int result=scope.Registry.InspectPlayerCurrentTaskValue(runtime,key);Validate();return result;
            });
            Validate();return value;
        }
    }
}
