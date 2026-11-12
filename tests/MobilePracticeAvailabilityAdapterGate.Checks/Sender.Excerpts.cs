namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool TryValidateMobilePlayerSender(MobilePlayerSenderLease lease,out Peer validatedPeer,bool requireReady=true)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_player_sender_gate_required");
        ObjectDisposedException.ThrowIf(_disposed,this);
        if(!MobileMetricEnabled||lease.Retired||!ReferenceEquals(lease.Host,this)||lease.Link<0||lease.Link>=1800||
            !ReferenceEquals(_mobilePlayerLinks[lease.Link],lease)||
            !_peers.TryGetValue(lease.PeerId,out var peer)||!ReferenceEquals(peer,lease.Peer)||
            peer.WholeSelectionEpoch!=lease.SelectionEpoch||!MobileAuthority(peer)||
            peer.MobileWorld is not{Runtime:{} runtime} selection||(requireReady&&!selection.Ready)||!ReferenceEquals(selection,lease.Selection)||
            selection.Character!=lease.Character||!ReferenceEquals(selection.Registry,lease.Registry)||!ReferenceEquals(runtime,lease.Runtime)||!ReferenceEquals(selection.PlayerConnection,lease)||
            _store.State.AdventurePlayers[lease.Character].CharacterGeneration!=lease.CharacterGeneration||
            !lease.Registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
            throw new InvalidOperationException("mobile_player_sender_stale_registration");
        var identity=lease.Registry.InspectPlayerBacking(runtime);
        if(!ReferenceEquals(identity.PlayerLifetime,lease.PlayerLifetime)||identity.PlayerAddress!=lease.PlayerAddress||
            identity.SlotGeneration!=runtime.SlotGeneration)throw new InvalidOperationException("mobile_player_sender_stale_player");
        // Closing is an ordinary asynchronous lifecycle outcome only after all
        // exact identity/backing invariants passed. Those failures still throw.
        validatedPeer=peer;return !peer.Stop.IsCancellationRequested;
    }
    private Peer ValidateMobilePlayerSender(MobilePlayerSenderLease lease,bool requireReady=true)
    {
        if(!TryValidateMobilePlayerSender(lease,out var peer,requireReady))
            throw new InvalidOperationException("mobile_player_sender_closing");
        return peer;
    }
}
