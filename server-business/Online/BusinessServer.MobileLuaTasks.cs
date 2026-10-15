using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Trusted server-only read, never a C2S operation or authorization boolean.
    internal int ReadMobileLuaTask(MobilePlayerSenderLease lease,New_FixedLuaModuleLoader vm,int module,int key)
    {
        lock(_gate)
        {
            var peer=ValidateMobilePlayerSender(lease);
            var scope=peer.MobileWorld!;var runtime=scope.Runtime!;
            int index=scope.Registry.InspectPlayerBacking(runtime).PlayerPoolIndex;
            void Validate()
            {
                if(!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||!ReferenceEquals(peer.MobileWorld,scope)||
                    !ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(scope.Registry,lease.Registry))
                    throw new InvalidOperationException("mobile_lua_task_scope_stale");
                var p=scope.Registry.InspectPlayerBacking(runtime);
                if(!ReferenceEquals(p.PlayerLifetime,lease.PlayerLifetime)||p.PlayerAddress!=lease.PlayerAddress||p.PlayerPoolIndex!=index)
                    throw new InvalidOperationException("mobile_lua_task_player_stale");
            }
            Validate();
            int result=vm.ReadCurrentPlayerTask(module,index,key,k=>
            {
                Validate();int value=scope.Registry.InspectPlayerCurrentTaskValue(runtime,k);Validate();return value;
            });
            Validate();return result;
        }
    }
}
