using Jianxia2.MobileAttributeProtocol;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW post-durable-growth observer bridge, using the existing exact-known
    // same-instance audience. This is not a reconstructed GS region/AOI producer.
    private void PublishMobileRemoteLevel(Peer sourcePeer,MobilePlayerSenderLease lease)
    {
        if(!Monitor.IsEntered(_gate)||!AllBusinessSaved||
            !ReferenceEquals(ValidateMobilePlayerSender(lease),sourcePeer))
            throw new InvalidOperationException("mobile_remote_level_publication_owner");
        if(!ReadyRemoteRecipient(sourcePeer,out var source)||!ReferenceEquals(source.PlayerConnection,lease))return;
        var actor=_store.State.Gameplay.Actors[lease.Character];
        if(actor.Id!=lease.Character||actor.Generation!=lease.CharacterGeneration||actor.Level!=2||
            !(HasMobileTaskFlow(sourcePeer)?MobileTaskFlowPolicy.Eligible(_store.State,lease.Character):MobileMetricGrowthPolicy.Eligible(_store.State,lease.Character)))
            throw new InvalidOperationException("mobile_remote_level_publication_domain");
        var update=AttributeCodec.Encode(AttributeCodec.CreateMasked(84,source.Hero,ObjectPropertyType.Player,
            [new(4,checked((ulong)actor.Level))]));
        foreach(var recipient in _peers.Values)
        {
            // The existing explicit growth negotiation also gates the finite
            // receiver extension. Other profiles retain their initial82 contract.
            if(ReferenceEquals(recipient,sourcePeer)||!recipient.ManualLevelUpAccepted||
                !ReadyRemoteRecipient(recipient,out var observer)||observer.Instance!=source.Instance||
                !observer.KnownPlayers.TryGetValue(source.Character,out var known)||!ReferenceEquals(known,source))continue;
            SendMobile(recipient,update);
        }
    }
}
