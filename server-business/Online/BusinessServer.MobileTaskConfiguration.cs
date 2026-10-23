using Jianxia2.Server.GS.PlayerTaskStateBinding;
using Recovered.GS.Configuration;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private New_FixedPlayerTaskConfiguration? _mobileTaskConfiguration;
    internal New_FixedChatControllerConfiguration? MobileChatConfiguration {get;private set;}
    // The future pre-checker provider borrows this same normally loaded object.
    // No Player task values, setters or update callbacks are inferred here.
    internal Recovered_PlayerTaskConfiguration? MobileTaskConfiguration=>_mobileTaskConfiguration?.Configuration;

    private void InitializeMobileTaskConfiguration()
    {
        if(!MobileMetricEnabled)return;
        try
        {
            _mobileTaskConfiguration=New_FixedPlayerTaskConfiguration.Load();
            MobileChatConfiguration=New_FixedChatControllerConfiguration.Load();
        }
        catch(Exception failure)
        {
            if(UsesSharedFixedProfile)throw; // The externally held startup scope owns all cleanup/retry.
            // NEW constructor failure cleanup, before any listener/timer starts.
            // Load itself releases its table and partial configuration on error.
            // Keep the original failure and continue cleanup after any other fault.
            var errors=new List<Exception>{failure};
            void Clean(Action action){try{action();}catch(Exception cleanup){errors.Add(cleanup);}}
            Clean(()=>_listener.Stop());
            Clean(()=>_mobileTaskConfiguration?.Dispose());
            Clean(()=>{if(_mobileOrdinaryMaps is not null)_mobileOrdinaryMaps.Dispose();else _mobileOrdinaryCreature?.Dispose();});
            if(_mobilePortalRegistries.Count>0)
                foreach(var registry in _mobilePortalRegistries.Values)Clean(registry.Dispose);
            else Clean(()=>_mobileRegistry?.Dispose());
            Clean(()=>_mobilePortalPlayerPool?.Dispose());
            Clean(()=>_wantedWarrant?.Dispose());Clean(()=>_wantedLifecycle?.Dispose());
            Clean(()=>_wantedTurnIn?.Dispose());Clean(()=>_wanted?.Dispose());
            Clean(_npc.Dispose);Clean(_store.Dispose);Clean(_worlds.Dispose);Clean(_stop.Dispose);
            if(errors.Count>1)throw new AggregateException("mobile_task_configuration_initialization_cleanup",errors);
            throw;
        }
    }
}
