using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.PlayerTaskStateBinding;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private void BindMobilePlayerTasks(Peer peer,MobileSelection scope,NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle runtime)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_task_host_gate_required");
        var lease=scope.PlayerConnection??throw new InvalidOperationException("mobile_task_lease_missing");
        var configuration=MobileTaskConfiguration??throw new InvalidOperationException("mobile_task_configuration_missing");
        // Only key enumeration is captured for initial materialization. Every value
        // read resolves the current Store object/dictionary, never a captured copy.
        int[] keys=_store.State.AdventurePlayers[scope.Character].Tasks.Keys.Order().ToArray();
        int ReadCurrent(int key)
        {
            if(!Monitor.IsEntered(_gate)||_disposed||_stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||
                lease.Retired||!ReferenceEquals(lease.Host,this)||!ReferenceEquals(lease.Peer,peer)||!ReferenceEquals(lease.Selection,scope)||
                !ReferenceEquals(lease.Runtime,runtime)||!ReferenceEquals(scope.PlayerConnection,lease)||
                !ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
                !_peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                peer.WholeSelectionEpoch!=lease.SelectionEpoch||peer.Character!=scope.Character||lease.Character!=scope.Character||!MobileAuthority(peer)||
                !_store.State.Characters.TryGetValue(scope.Character,out var owned)||owned.Account!=peer.Account||
                runtime.Input.AccountId!=peer.Account||runtime.Input.PeerId!=peer.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)||
                !_store.State.AdventurePlayers.TryGetValue(scope.Character,out var current)||current.CharacterId!=scope.Character||current.CharacterGeneration!=lease.CharacterGeneration)
                throw new InvalidOperationException("mobile_task_owner_or_generation_stale");
            var identity=registry.InspectPlayerBacking(runtime);
            if(!ReferenceEquals(identity.PlayerLifetime,lease.PlayerLifetime)||identity.PlayerAddress!=lease.PlayerAddress||
                identity.SlotGeneration!=runtime.SlotGeneration||!identity.ConnectionRegistered)
                throw new InvalidOperationException("mobile_task_player_lifetime_stale");
            if(peer.MobileWorld is null)
            {
                if(!_mobilePlayerPreparing||registry.Inspect(runtime).Published)
                    throw new InvalidOperationException("mobile_task_not_in_exact_preparation");
            }
            else if(!ReferenceEquals(peer.MobileWorld,scope)||!TryValidateMobilePlayerSender(lease,out var recipient,requireReady:false)||!ReferenceEquals(recipient,peer))
                throw new InvalidOperationException("mobile_task_selection_stale");
            if(key<0||key>65535)throw new ArgumentOutOfRangeException(nameof(key));
            if(current.TaskInitializationVersion!=1)throw new InvalidDataException("mobile_task_initialization_version");
            if(!current.Tasks.TryGetValue(key,out long value))
            {
                // This persisted policy is data semantics, never an authorization token.
                // Exact live identity and lease checks above remain mandatory on every read.
                return 0;
            }
            if(value<int.MinValue||value>int.MaxValue)throw new New_PlayerTaskValueUnavailableException(key,"outside-signed32");
            return checked((int)value);
        }
        registry.BindPlayerTaskReadBridge(runtime,configuration,ReadCurrent,keys);
    }
}
