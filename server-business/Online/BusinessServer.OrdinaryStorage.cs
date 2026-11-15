using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private readonly OrdinaryStorageService? _ordinaryStorage;
    internal OrdinaryStorageService? OrdinaryStorage=>_ordinaryStorage;
    private static bool OrdinaryStorageOpcode(ushort op)=>op is OrdinaryStorageOp.Open or OrdinaryStorageOp.Transfer or OrdinaryBagMoveOp.Move or OrdinaryBandageDiscardOp.Discard or OrdinaryBagEmptyMoveOp.Move;
    private StorageCaller? StorageCallerFor(Peer peer)=>CraftCaller(peer) is{} c?new(c.CharacterId,c.Generation,c.Account,c.OwnerToken):null;
    private string? StorageAdmission(StorageCaller c)
    {
        string? denied=CraftAdmission(new(c.CharacterId,c.Generation,c.Account,c.OwnerToken),true);
        if(denied is not null)return denied;
        if(_starterStory?.CanContactStorage(_store.State.AdventurePlayers[c.CharacterId].Position)!=true)return "storage_keeper_out_of_range";
        return null;
    }
    private void HandleOrdinaryStorage(Peer peer,Packet packet,string requestId)
    {
        if(packet.Opcode==OrdinaryBagEmptyMoveOp.Move){HandleOrdinaryBagEmptyMove(peer,packet,requestId);return;}
        if(packet.Opcode==OrdinaryBandageDiscardOp.Discard){HandleOrdinaryBandageDiscard(peer,packet,requestId);return;}
        if(packet.Opcode==OrdinaryBagMoveOp.Move){HandleOrdinaryBagMove(peer,packet,requestId);return;}
        if(packet.Opcode==OrdinaryStorageOp.Open)Read<EmptyRequest>(packet);
        var c=StorageCallerFor(peer);StorageResult result;
        if(_ordinaryStorage is null)result=new(false,AllBusinessSaved,"storage_not_enabled");
        else if(c is null)result=new(false,AllBusinessSaved,"storage_owner_required");
        else result=packet.Opcode==OrdinaryStorageOp.Open?_ordinaryStorage.Open(c):_ordinaryStorage.Transfer(c,Read<OrdinaryStorageRequest>(packet));
        Send(peer,OrdinaryStorageOp.Reply,new OrdinaryStorageReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=result.Accepted,Saved=result.Saved&&AllBusinessSaved,WasReplay=result.WasReplay,Code=result.Code,State=c is null?null:_ordinaryStorage?.View(c)});
        if(packet.Opcode==OrdinaryStorageOp.Transfer&&result.Accepted&&!result.WasReplay)PublishCraftMutation(peer);
    }
    private bool ReplayOrdinaryStorage(Peer peer,Packet packet,string id)
    {if(!OrdinaryStorageOpcode(packet.Opcode))return false;HandleOrdinaryStorage(peer,packet,id);return true;}
}
