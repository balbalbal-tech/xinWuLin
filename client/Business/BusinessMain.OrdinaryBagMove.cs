using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // Kept across panel closure / lost replies. Reopen retries the same operation,
    // never silently rebuilds it against the refreshed cells.
    private sealed record UnresolvedBagMove(uint Character,int Generation,OrdinaryBagMoveRequest Request);
    private readonly Dictionary<(uint Character,int Generation),UnresolvedBagMove> _bagMoveAttempts=[];
    private UnresolvedBagMove? _unresolvedBagMove {get=>_bagMoveAttempts.GetValueOrDefault((_selected,_cachedBusinessState?.Generation??0));set {var key=(_selected,_cachedBusinessState?.Generation??0);if(value is null)_bagMoveAttempts.Remove(key);else _bagMoveAttempts[key]=value;}}
    private bool BagMoveUnresolved=>_unresolvedBagMove is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
    private void MoveOrdinaryBag(OrdinaryStorageState context,int source,int target)
    {
        if(BagEmptyMoveUnresolved||BandageDiscardUnresolved||_unresolvedBagMove is not null||_bagMoveAttempts.Count>=32||!StorageOwner||!_storageOpen||!StorageContact||!StorageFresh||StorageForeignBusy||
            !context.BagMoveEnabled||!ReferenceEquals(context,_ordinaryStorageState)||_pendingOrdinaryStorage is not null||_pending.Count>=32)return;
        var first=context.Depositable.SingleOrDefault(i=>i.Slot==source);var second=context.BagItems.SingleOrDefault(i=>i.Slot==target);
        if(first is null||!context.BagMoveEligibleInstances.Contains(first.InstanceId)||second is not null&&(!context.Depositable.Contains(second)||!context.BagMoveEligibleInstances.Contains(second.InstanceId)))return;
        var command=new OrdinaryBagMoveCommand(context.Generation,context.ActorRevision,context.PlayerRevision,context.BagMoveRevision,source,target,
            first.InstanceId,first.Generation,second?.InstanceId??0,second?.Generation??0);
        if(!OrdinaryBagMoveRules.Shape(command))return;
        var request=new OrdinaryBagMoveRequest{RequestId=Guid.NewGuid().ToString("N"),Session=context.Session,Command=command};
        _unresolvedBagMove=new(_selected,context.Generation,request);
        QueueOrdinaryStorage(OrdinaryBagMoveOp.Move,request);
    }
    private void RetryOrdinaryBagMove()
    {
        if(!BagMoveUnresolved||!StorageOwner||!_storageOpen||!StorageContact||!StoragePositionCurrent||StorageForeignBusy||
            _pendingOrdinaryStorage is not null||_pending.Count>=32)return;
        _storageNextRefresh=Time.GetTicksMsec()+4000;
        QueueOrdinaryStorage(OrdinaryBagMoveOp.Move,_unresolvedBagMove!.Request);
    }
    private void HandleOrdinaryBagMovePacket(Packet packet)
    {
        if(!StorageOwner||!OrdinaryBagMoveEnvelope.TryReply(packet,out var reply)||!BagMoveUnresolved||_pendingOrdinaryStorage is not{} pending||
            !StorageCurrent(pending)||pending.Opcode!=OrdinaryBagMoveOp.Move||pending.Id!=reply.RequestId||
            pending.Request!=_unresolvedBagMove!.Request||!Match(reply.RequestId,pending.Opcode,out var owner)||owner.Character!=_selected)return;
        var q=_unresolvedBagMove.Request.Command;var s=reply.State;
        if(s is not null&&(s.CharacterId!=_selected||s.Generation!=q.Generation))return;
        if(reply.Accepted&&(reply.Acknowledgement is not{} ack||ack.Command!=q||!reply.Saved))return;
        if(s is not null&&reply.Accepted&&(s.ActorRevision<=q.ExpectedActorRevision||s.PlayerRevision<=q.ExpectedPlayerRevision||s.BagMoveRevision<=q.ExpectedMoveRevision))return;
        if(s is{} same&&_ordinaryStorageState is{} prior&&same.ActorRevision==prior.ActorRevision&&same.PlayerRevision==prior.PlayerRevision&&!OrdinaryStorageEnvelope.SameContents(same,prior))return;
        _pending.Remove(reply.RequestId);_pendingOrdinaryStorage=null;
        bool fresh=s is not null&&s.ActorRevision>=_ordinaryGrowthActorRevision&&s.PlayerRevision>=_ordinaryGrowthPlayerRevision&&
            (_ordinaryStorageState is not{} old||s.ActorRevision>=old.ActorRevision&&s.PlayerRevision>=old.PlayerRevision);
        if(fresh)_ordinaryStorageState=s;
        _storageConfirmed=fresh&&reply.Saved&&reply.Accepted;
        if(reply.Outcome is "committed" or "rejected")_unresolvedBagMove=null;
        _storageNotice=reply.Outcome=="unknown"?"整理结果待确认，请保持原操作；重新交谈后可继续核实":reply.Accepted?(reply.WasReplay?"原整理已确认保存；历史回执不保证当前位置。"+(fresh?"当前位置请查看上次确认行囊。":"当前行囊状态待同步。"):(fresh?"行囊位置已调整 · 已保存":"整理已确认保存；当前行囊状态待同步，不据旧回执判断位置。")):"整理未执行，请重新读取行囊后选择";
        _storageNextRefresh=Time.GetTicksMsec()+4000;
        if(reply.Accepted)InvalidateOrdinaryGrowthConditions();
        RefreshOrdinaryStorage();
    }
}
