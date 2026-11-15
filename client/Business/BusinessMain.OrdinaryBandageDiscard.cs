using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // Retained across panel closure/lost reply. Only an explicit check retries this
    // exact request; a refreshed view never becomes a replacement mutation.
    private sealed record UnresolvedBandageDiscard(uint Character,int Generation,OrdinaryBandageDiscardRequest Request);
    private readonly Dictionary<(uint Character,int Generation),UnresolvedBandageDiscard> _bandageDiscardAttempts=[];
    private UnresolvedBandageDiscard? _unresolvedBandageDiscard {get=>_bandageDiscardAttempts.GetValueOrDefault((_selected,_cachedBusinessState?.Generation??0));set {var key=(_selected,_cachedBusinessState?.Generation??0);if(value is null)_bandageDiscardAttempts.Remove(key);else _bandageDiscardAttempts[key]=value;}}
    private bool BandageDiscardUnresolved=>_unresolvedBandageDiscard is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
    private void DiscardOrdinaryBandage(OrdinaryStorageState context,OrdinaryStorageItem item)
    {
        if(BagEmptyMoveUnresolved||_unresolvedBandageDiscard is not null||BagMoveUnresolved||_bandageDiscardAttempts.Count>=32||!StorageOwner||!_storageOpen||!StorageContact||!StorageFresh||StorageForeignBusy||
           !ReferenceEquals(context,_ordinaryStorageState)||_pendingOrdinaryStorage is not null||_pending.Count>=32||!context.Depositable.Contains(item)||
           !context.BandageDiscardEligibleInstances.Contains(item.InstanceId))return;
        var command=new OrdinaryBandageDiscardCommand(context.Generation,context.ActorRevision,context.PlayerRevision,context.BandageDiscardRevision,item.Slot,item.InstanceId,item.Generation);
        if(!OrdinaryBandageDiscardRules.Shape(command))return;
        var request=new OrdinaryBandageDiscardRequest{RequestId=Guid.NewGuid().ToString("N"),Session=context.Session,Command=command};
        _unresolvedBandageDiscard=new(_selected,context.Generation,request);QueueOrdinaryStorage(OrdinaryBandageDiscardOp.Discard,request);
    }
    private void RetryOrdinaryBandageDiscard()
    {
        if(!BandageDiscardUnresolved||!StorageOwner||!_storageOpen||!StorageContact||!StoragePositionCurrent||StorageForeignBusy||
            _pendingOrdinaryStorage is not null||_pending.Count>=32)return;
        _storageNextRefresh=Time.GetTicksMsec()+4000;
        QueueOrdinaryStorage(OrdinaryBandageDiscardOp.Discard,_unresolvedBandageDiscard!.Request);
    }
    private void HandleOrdinaryBandageDiscardPacket(Packet packet)
    {
        if(!StorageOwner||!OrdinaryBandageDiscardEnvelope.TryReply(packet,out var reply)||!BandageDiscardUnresolved||_pendingOrdinaryStorage is not{} pending||
            !StorageCurrent(pending)||pending.Opcode!=OrdinaryBandageDiscardOp.Discard||pending.Id!=reply.RequestId||
            pending.Request!=_unresolvedBandageDiscard!.Request||!Match(reply.RequestId,pending.Opcode,out var owner)||owner.Character!=_selected)return;
        var q=_unresolvedBandageDiscard.Request.Command;var s=reply.State;
        if(s is not null&&(s.CharacterId!=_selected||s.Generation!=q.Generation))return;
        if(reply.Accepted&&(reply.Acknowledgement is not{} ack||ack.Command!=q||!reply.Saved))return;
        if(s is not null&&reply.Accepted&&(s.ActorRevision<=q.ExpectedActorRevision||s.PlayerRevision<=q.ExpectedPlayerRevision||s.BandageDiscardRevision<=q.ExpectedDiscardRevision))return;
        if(s is{} same&&_ordinaryStorageState is{} prior&&same.ActorRevision==prior.ActorRevision&&same.PlayerRevision==prior.PlayerRevision&&!OrdinaryStorageEnvelope.SameContents(same,prior))return;
        _pending.Remove(reply.RequestId);_pendingOrdinaryStorage=null;
        bool fresh=s is not null&&s.ActorRevision>=_ordinaryGrowthActorRevision&&s.PlayerRevision>=_ordinaryGrowthPlayerRevision&&
            (_ordinaryStorageState is not{} old||s.ActorRevision>=old.ActorRevision&&s.PlayerRevision>=old.PlayerRevision);
        if(fresh)_ordinaryStorageState=s;
        _storageConfirmed=fresh&&reply.Saved&&reply.Accepted;
        if(reply.Outcome is "committed" or "rejected")_unresolvedBandageDiscard=null;
        _storageNotice=reply.Outcome=="unknown"?"丢弃结果待确认；请点击核实原丢弃结果，不会改为新的物品":reply.Accepted?"绷带已丢弃 · 零返还 · 已保存":"丢弃未执行，请重新读取行囊后选择";
        _storageNextRefresh=Time.GetTicksMsec()+4000;
        if(reply.Accepted)InvalidateOrdinaryGrowthConditions();
        RefreshOrdinaryStorage();
    }
}
