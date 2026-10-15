using Jianxia2.Server.GS.WalkStep;
using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.BusinessHost;

// NEW registration capability, containing actual object lifetimes. Never native
// 16-byte identity, source6487b8 success, a wire input, or a second Player authority.
internal sealed class MobilePlayerSenderLease
{
    internal readonly object Host,Peer,Selection,PlayerLifetime;
    internal readonly NewMobileRuntimeHandle Runtime;
    internal readonly NewMobileRuntimeRegistry Registry;
    internal readonly long PeerId,SelectionEpoch,CharacterGeneration,RegistrationGeneration;
    internal readonly int Link;
    internal readonly uint Character;
    internal readonly ulong PlayerAddress;
    internal bool Retired;
    internal MobilePlayerSenderLease(object host,object peer,object selection,NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle runtime,
        object playerLifetime,ulong playerAddress,long peerId,long selectionEpoch,long characterGeneration,
        long registrationGeneration,int link,uint character)
        =>(Host,Peer,Selection,Registry,Runtime,PlayerLifetime,PlayerAddress,PeerId,SelectionEpoch,CharacterGeneration,RegistrationGeneration,Link,Character)=
          (host,peer,selection,registry,runtime,playerLifetime,playerAddress,peerId,selectionEpoch,characterGeneration,registrationGeneration,link,character);
}
public sealed partial class BusinessServer
{
    private readonly MobilePlayerSenderLease?[] _mobilePlayerLinks=new MobilePlayerSenderLease?[1800];
    private long _mobilePlayerLinkGeneration;
    private bool _mobilePlayerRegistering,_mobilePlayerPreparing;
    // Fault-injection seam only; production never supplies a callback. The actual
    // Publish call follows this seam, allowing tests to provoke its failure too.
    internal Action<NewMobileRuntimeRegistry,NewMobileRuntimeHandle>? BeforeMobilePlayerPublishForTest {get;set;}
    // Internal deterministic test seam at the actual synchronous sample boundary.
    // Default null; no network/configuration surface and no production callback.
    internal Action? BeforeMobilePlayerSampleValidationForTest {get;set;}
    internal int MobilePlayerLinkCount {get{lock(_gate)return _mobilePlayerLinks.Count(x=>x is not null);}}
    private MobilePlayerSenderLease RegisterMobilePlayerConnection(Peer peer,MobileSelection selection,NewMobileRuntimeHandle runtime)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_player_registration_gate_required");
        if(_mobilePlayerRegistering)throw new InvalidOperationException("mobile_player_registration_reentry");
        _mobilePlayerRegistering=true;
        try
        {
            if(!MobileMetricEnabled||!MobileAuthority(peer)||peer.Stop.IsCancellationRequested||peer.MobileWorld is not null||
                !_peers.TryGetValue(peer.Id,out var current)||!ReferenceEquals(current,peer)||
                peer.Character!=selection.Character||runtime.Input.AccountId!=peer.Account||
                runtime.Input.CharacterId!=selection.Character.ToString(System.Globalization.CultureInfo.InvariantCulture)||
                runtime.Input.PeerId!=peer.Id.ToString(System.Globalization.CultureInfo.InvariantCulture)||
                runtime.Input.SelectionEpoch!=peer.WholeSelectionEpoch||
                runtime.Input.CharacterGeneration!=_store.State.AdventurePlayers[selection.Character].CharacterGeneration||
                _mobilePlayerLinks.Any(x=>x is not null&&(ReferenceEquals(x.Peer,peer)||ReferenceEquals(x.Runtime,runtime))))
                throw new InvalidOperationException("mobile_player_registration_identity");
            int link=Array.FindIndex(_mobilePlayerLinks,x=>x is null);
            if(link<0)throw new InvalidOperationException("mobile_player_link_domain_exhausted");
            long generation=checked(_mobilePlayerLinkGeneration+1);
            var identity=selection.Registry.InspectPlayerBacking(runtime);
            if(identity.ConnectionRegistered||identity.PlayerPoolIndex<=0||identity.NpcPoolIndex<=0)
                throw new InvalidOperationException("mobile_player_registration_backing");
            var lease=new MobilePlayerSenderLease(this,peer,selection,selection.Registry,runtime,identity.PlayerLifetime,identity.PlayerAddress,
                peer.Id,peer.WholeSelectionEpoch,runtime.Input.CharacterGeneration,generation,link,selection.Character);
            selection.Registry.BindPlayerConnection(runtime,lease,link);
            _mobilePlayerLinks[link]=lease;_mobilePlayerLinkGeneration=generation;
            return lease;
        }
        finally {_mobilePlayerRegistering=false;}
    }
    private void RetireMobilePlayerConnection(MobileSelection selection)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_player_retirement_gate_required");
        if(selection.PlayerConnection is not{} lease)return;
        selection.PlayerConnection=null;lease.Retired=true; // revoke before lookup/reuse/dispose
        if(ReferenceEquals(_mobilePlayerLinks[lease.Link],lease))_mobilePlayerLinks[lease.Link]=null;
        lease.Registry.UnbindPlayerConnection(lease.Runtime,lease);
    }
    private void RevokeMobilePlayerConnectionsForShutdown()
    {
        // Called under _gate immediately before registry.Dispose. This also
        // revokes entries left by an exceptional peer-cleanup path; no IO/callback.
        for(int i=0;i<_mobilePlayerLinks.Length;i++)
        {
            if(_mobilePlayerLinks[i] is not{} lease)continue;
            lease.Retired=true;_mobilePlayerLinks[i]=null;
            if(lease.Selection is MobileSelection selection&&ReferenceEquals(selection.PlayerConnection,lease))selection.PlayerConnection=null;
        }
    }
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
    internal MobilePlayerSenderLease CaptureMobilePlayerSender(uint character)
    {
        lock(_gate)
        {
            if(!_selected.TryGetValue(character,out long peerId)||!_peers.TryGetValue(peerId,out var peer)||
                peer.MobileWorld?.PlayerConnection is not{} lease)throw new InvalidOperationException("mobile_player_sender_unregistered");
            _=ValidateMobilePlayerSender(lease);return lease;
        }
    }
    // Real production enqueue boundary for future qualified packet producers.
    // No producer/timer/checker is installed by this batch. Existing allowed opcodes,
    // actor ticket and writer-time selection gates remain unchanged; no HP85 opt-in.
    internal void SendMobilePlayerPacket(MobilePlayerSenderLease lease,MobilePacket packet)
    {
        ArgumentNullException.ThrowIfNull(lease);ArgumentNullException.ThrowIfNull(packet);
        lock(_gate)
        {
            var peer=ValidateMobilePlayerSender(lease);
            if(!MobileOutboundAllowed(packet.Opcode,true,false)||packet.Opcode is not (42 or 43 or 44 or 49 or 56 or 82 or 83))
                throw new InvalidOperationException("mobile_player_sender_requires_existing_actor_packet");
            SendMobile(peer,packet); // same _gate as validation, retirement and reuse
        }
    }
}
