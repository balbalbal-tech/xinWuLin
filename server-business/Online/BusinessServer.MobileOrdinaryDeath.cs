using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private void PublishMobileOrdinaryDeath(New_CanonicalCreatureState.DeathNotice notice)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("ordinary_death_host_gate");
        if(!MobileOrdinaryCreatureEnabled||!MobileMap.AllowsOrdinaryCreature||
            !ReferenceEquals(_mobileOrdinaryCreature,notice.Owner)||!notice.Owner.Live||
            !ReferenceEquals(_mobileOrdinaryRegionOwner,notice.RegionOwner)||_mobileOrdinarySubject is not{} subject||
            subject.SourceNpcId!=notice.Source.SourceId)
            throw new InvalidOperationException("ordinary_death_current_owner");
        // Explicit PC26 command8 -> mobile171 payload adaptation. Source event
        // timing is retained; no fabricated killer and no HP/sampling trigger.
        var writer=new PacketWriter();writer.Guid(notice.Guid);writer.String16(notice.Name);
        var packet=new MobilePacket(171,writer.ToArray());
        _mobileSampler!.VisitOrdinaryCommandReceivers(subject,receiver=>
        {
            var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==receiver.PlayerIndex);
            if(peer is null||!MobileAuthority(peer)||peer.MobileWorld is not{Ready:true,CreatureKnown:true} scope||
                scope.Instance!=notice.Instance||scope.PlayerConnection is not{} lease||lease.Link!=receiver.Link)return;
            if(!TryValidateMobilePlayerSender(lease,out var recipient)||!ReferenceEquals(recipient,peer))return;
            SendMobile(peer,packet); // exact lease validation + enqueue in the same Host gate
        });
    }
}
