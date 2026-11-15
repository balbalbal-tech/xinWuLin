using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    // Retained across panel closure/lost reply. Only an explicit check retries this
    // exact request; a refreshed view never becomes a replacement mutation.
    private sealed record UnresolvedBagEmptyMove(uint Character,int Generation,OrdinaryBagEmptyMoveRequest Request);
    private readonly Dictionary<(uint Character,int Generation),UnresolvedBagEmptyMove> _bagEmptyMoveAttempts=[];
    private UnresolvedBagEmptyMove? _unresolvedBagEmptyMove {get=>_bagEmptyMoveAttempts.GetValueOrDefault((_selected,_cachedBusinessState?.Generation??0));set {var key=(_selected,_cachedBusinessState?.Generation??0);if(value is null)_bagEmptyMoveAttempts.Remove(key);else _bagEmptyMoveAttempts[key]=value;}}
    private bool BagEmptyMoveUnresolved=>_unresolvedBagEmptyMove is{} u&&u.Character==_selected&&u.Generation==_cachedBusinessState?.Generation;
    private void MoveOrdinaryBagToEmpty(OrdinaryStorageState context,int source,int target)
    {
        if(BandageDiscardUnresolved||BagMoveUnresolved||BagEmptyMoveUnresolved||_bagEmptyMoveAttempts.Count>=32||!StorageOwner||!_storageOpen||!StorageContact||!StorageFresh||StorageForeignBusy||
           !ReferenceEquals(context,_ordinaryStorageState)||_pendingOrdinaryStorage is not null||_pending.Count>=32||!context.BagEmptyMoveEligibleCells.Contains(target))return;
        var item=context.Depositable.SingleOrDefault(i=>i.Slot==source);
        if(item is null||!context.BagMoveEligibleInstances.Contains(item.InstanceId)||context.BagItems.Any(i=>i.Slot==target))return;
        var command=new OrdinaryBagEmptyMoveCommand(context.Generation,context.ActorRevision,context.PlayerRevision,context.BagEmptyMoveRevision,source,target,item.InstanceId,item.Generation);
        if(!OrdinaryBagEmptyMoveRules.Shape(command))return;
        var request=new OrdinaryBagEmptyMoveRequest{RequestId=Guid.NewGuid().ToString("N"),Session=context.Session,Command=command};
        _unresolvedBagEmptyMove=new(_selected,context.Generation,request);QueueOrdinaryStorage(OrdinaryBagEmptyMoveOp.Move,request);
    }
    private void RetryOrdinaryBagEmptyMove()
    {
        if(!BagEmptyMoveUnresolved||!StorageOwner||!_storageOpen||!StorageContact||!StoragePositionCurrent||StorageForeignBusy||
            _pendingOrdinaryStorage is not null||_pending.Count>=32)return;
        _storageNextRefresh=Time.GetTicksMsec()+4000;
        QueueOrdinaryStorage(OrdinaryBagEmptyMoveOp.Move,_unresolvedBagEmptyMove!.Request);
    }
    private void HandleOrdinaryBagEmptyMovePacket(Packet packet)
    {
        if(!StorageOwner||!OrdinaryBagEmptyMoveEnvelope.TryReply(packet,out var reply)||!BagEmptyMoveUnresolved||_pendingOrdinaryStorage is not{} pending||
            !StorageCurrent(pending)||pending.Opcode!=OrdinaryBagEmptyMoveOp.Move||pending.Id!=reply.RequestId||
            pending.Request!=_unresolvedBagEmptyMove!.Request||!Match(reply.RequestId,pending.Opcode,out var owner)||owner.Character!=_selected)return;
        var q=_unresolvedBagEmptyMove.Request.Command;var s=reply.State;
        if(s is not null&&(s.CharacterId!=_selected||s.Generation!=q.Generation))return;
        if(reply.Accepted&&(reply.Acknowledgement is not{} ack||ack.Command!=q||!reply.Saved))return;
        if(s is not null&&reply.Accepted&&(s.ActorRevision<=q.ExpectedActorRevision||s.PlayerRevision<=q.ExpectedPlayerRevision||s.BagEmptyMoveRevision<=q.ExpectedMoveRevision))return;
        if(s is{} same&&_ordinaryStorageState is{} prior&&same.ActorRevision==prior.ActorRevision&&same.PlayerRevision==prior.PlayerRevision&&!OrdinaryStorageEnvelope.SameContents(same,prior))return;
        _pending.Remove(reply.RequestId);_pendingOrdinaryStorage=null;
        bool fresh=s is not null&&s.ActorRevision>=_ordinaryGrowthActorRevision&&s.PlayerRevision>=_ordinaryGrowthPlayerRevision&&
            (_ordinaryStorageState is not{} old||s.ActorRevision>=old.ActorRevision&&s.PlayerRevision>=old.PlayerRevision);
        if(fresh)_ordinaryStorageState=s;
        _storageConfirmed=fresh&&reply.Saved&&reply.Accepted;
        if(reply.Outcome is "committed" or "rejected")_unresolvedBagEmptyMove=null;
        _storageNotice=reply.Outcome=="unknown"?"移位结果待确认；请手动核实原操作":reply.Accepted?(reply.WasReplay?"原移位已确认保存；历史回执不保证当前位置。"+(fresh?"当前位置请查看上次确认行囊。":"当前行囊状态待同步。"):(fresh?"物品已移至见证空格 · 已保存":"移位已确认保存；当前行囊状态待同步，不据旧回执判断位置。")):"移位未执行，请重新读取行囊后选择";
        _storageNextRefresh=Time.GetTicksMsec()+4000;
        if(reply.Accepted)InvalidateOrdinaryGrowthConditions();
        RefreshOrdinaryStorage();
    }
}
