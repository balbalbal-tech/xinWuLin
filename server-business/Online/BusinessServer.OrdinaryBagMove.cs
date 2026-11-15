using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private void HandleOrdinaryBagMove(Peer peer,Packet packet,string requestId)
    {
        var request=Read<OrdinaryBagMoveRequest>(packet);var caller=StorageCallerFor(peer);
        BagMoveResult result=_ordinaryStorage is null?new(false,AllBusinessSaved,"storage_not_enabled"):
            peer.MobileBootstrap||caller is null?new(false,AllBusinessSaved,"bag_move_owner_unsupported"):
            _ordinaryStorage.MoveBag(caller,request);
        Send(peer,OrdinaryBagMoveOp.Reply,new OrdinaryBagMoveReply{RequestId=requestId,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,
            WasReplay=result.WasReplay,Outcome=result.Outcome,Code=result.Code,Acknowledgement=result.Ack,State=caller is null?null:_ordinaryStorage?.View(caller)});
        if(result.Accepted&&!result.WasReplay)PublishCraftMutation(peer);
    }
}
