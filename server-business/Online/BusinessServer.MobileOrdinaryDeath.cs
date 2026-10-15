using Jianxia2.MobileWorldProtocol;
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private void PublishMobileOrdinaryDeath(New_CanonicalCreatureState.DeathNotice notice)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("ordinary_death_host_gate");
        var entry=_mobileOrdinaryMaps?.Find(notice);
        if(_mobileOrdinaryMaps is not null&&entry is null)throw new InvalidOperationException("ordinary_death_unowned_entry");
        var creature=entry?.Creature??_mobileOrdinaryCreature;var owner=entry?.RegionOwner??_mobileOrdinaryRegionOwner;
        var subject=entry?.Subject??_mobileOrdinarySubject;
        if(!MobileOrdinaryCreatureEnabled||(entry is null&&!MobileMap.AllowsOrdinaryCreature)||!ReferenceEquals(creature,notice.Owner)||!notice.Owner.Live||
            !ReferenceEquals(owner,notice.RegionOwner)||subject is null||subject.SourceNpcId!=notice.Source.SourceId)
            throw new InvalidOperationException("ordinary_death_current_owner");
        // Explicit PC26 command8 -> mobile171 payload adaptation. Source event
        // timing is retained; no fabricated killer and no HP/sampling trigger.
        var writer=new PacketWriter();writer.Guid(notice.Guid);writer.String16(notice.Name);
        var packet=new MobilePacket(171,writer.ToArray());
        (entry?.Sampler??_mobileSampler!).VisitOrdinaryCommandReceivers(subject,receiver=>
        {
            var peer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==receiver.PlayerIndex);
            if(peer is null||!MobileAuthority(peer)||peer.MobileWorld is not{Ready:true} scope||!scope.Knows(notice.Guid.Uid,notice.CreationIdentity)||
                scope.Instance!=notice.Instance||entry is not null&&!scope.OrdinaryEntries.Any(e=>ReferenceEquals(e,entry))||scope.PlayerConnection is not{} lease||lease.Link!=receiver.Link)return;
            if(!TryValidateMobilePlayerSender(lease,out var recipient)||!ReferenceEquals(recipient,peer))return;
            SendMobile(peer,packet); // exact lease validation + enqueue in the same Host gate
        });
    }
}
