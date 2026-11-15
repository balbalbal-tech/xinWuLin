using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private void HandleOrdinaryBandageDiscard(Peer peer,Packet packet,string requestId)
    {
        var request=Read<OrdinaryBandageDiscardRequest>(packet);var caller=StorageCallerFor(peer);
        BandageDiscardResult result=_ordinaryStorage is null?new(false,AllBusinessSaved,"storage_not_enabled"):
            peer.MobileBootstrap||caller is null?new(false,AllBusinessSaved,"bandage_discard_owner_unsupported"):
            _ordinaryStorage.DiscardBandage(caller,request);
        Send(peer,OrdinaryBandageDiscardOp.Reply,new OrdinaryBandageDiscardReply{RequestId=requestId,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,
            WasReplay=result.WasReplay,Outcome=result.Outcome,Code=result.Code,Acknowledgement=result.Ack,State=caller is null?null:_ordinaryStorage?.View(caller)});
        if(result.Accepted&&!result.WasReplay)PublishCraftMutation(peer);
    }
}
