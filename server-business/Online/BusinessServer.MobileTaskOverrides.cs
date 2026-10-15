namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Trusted server-only NEW durable override. No socket command, Lua binding or
    // Player runner calls this. Source mission/event/sender prerequisites remain closed.
    internal void CommitMobileTaskOverride(MobilePlayerSenderLease lease,int key,int expected,int value)
    {
        lock(_gate)
        {
            var peer=ValidateMobilePlayerSender(lease);
            if(!AllBusinessSaved||_store.HasPreparedWholeHold)throw new InvalidOperationException("mobile_task_write_pending");
            var scope=peer.MobileWorld!;var runtime=scope.Runtime!;
            var live=_store.State.AdventurePlayers[lease.Character];long revision=live.Revision;
            // Resolve the actual task read bridge now. It independently checks all
            // live owner bindings and fresh persistent version/value semantics.
            if(scope.Registry.InspectPlayerCurrentTaskValue(runtime,key)!=expected)
                throw new InvalidOperationException("mobile_task_write_stale_value");
            void ValidateOwner()
            {
                // During this method's synchronous Store hold, MobileAuthority would
                // reject the unpublished snapshot. Check captured identities directly;
                // never grant other operations a publication bypass.
                if(!Monitor.IsEntered(_gate)||_disposed||_stop.IsCancellationRequested||peer.Stop.IsCancellationRequested||peer.IsClosing||
                    !HasLiveIdentity(peer)||peer.TravelTerminal||lease.Retired||!ReferenceEquals(lease.Host,this)||
                    !_selected.TryGetValue(lease.Character,out var owner)||owner!=peer.Id||
                    !_peers.TryGetValue(peer.Id,out var actual)||!ReferenceEquals(actual,peer)||
                    !ReferenceEquals(peer.MobileWorld,scope)||!scope.Ready||peer.WholeSelectionEpoch!=lease.SelectionEpoch||
                    peer.Character!=lease.Character||!ReferenceEquals(scope.PlayerConnection,lease)||
                    !ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||!ReferenceEquals(scope.Registry,lease.Registry)||
                    !ReferenceEquals(scope.Runtime,runtime)||!ReferenceEquals(lease.Runtime,runtime)||
                    !_store.State.Characters.TryGetValue(lease.Character,out var owned)||owned.Account!=peer.Account||
                    !ReferenceEquals(_store.State.AdventurePlayers[lease.Character],live)||live.Revision!=revision||
                    live.CharacterGeneration!=lease.CharacterGeneration||live.TaskInitializationVersion!=1||
                    !scope.Registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                    throw new InvalidOperationException("mobile_task_write_owner_stale");
                var p=scope.Registry.InspectPlayerBacking(runtime);
                if(!ReferenceEquals(p.PlayerLifetime,lease.PlayerLifetime)||p.PlayerAddress!=lease.PlayerAddress||p.SlotGeneration!=runtime.SlotGeneration)
                    throw new InvalidOperationException("mobile_task_write_lifetime_stale");
            }
            _store.CommitMobileTaskOverride(lease.Character,lease.CharacterGeneration,revision,key,expected,value,ValidateOwner);
        }
    }
}
