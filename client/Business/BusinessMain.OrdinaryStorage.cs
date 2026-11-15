using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private OrdinaryStorageState? _ordinaryStorageState;
    private StoragePending? _pendingOrdinaryStorage;
    private bool _storageOpen,_storageConfirmed,_storageUnavailable;
    private long _storageEpoch;
    private string _storageNotice="",_storageMovementSession="",_storageNpcKey="";
    private AdventureMovementState? _storagePosition;
    private ulong _storageNextRefresh;
    private sealed record StoragePending(string Id,ushort Opcode,long Epoch,long Connection,long Authentication,uint Character,int Generation,Versioned Request,ulong Sent);
    internal Action<OrdinaryStorageReply>? OrdinaryStorageObservedForQa{get;set;}
    private static bool IsOrdinaryStorageRequest(ushort op)=>op is OrdinaryStorageOp.Open or OrdinaryStorageOp.Transfer or OrdinaryBagMoveOp.Move or OrdinaryBandageDiscardOp.Discard or OrdinaryBagEmptyMoveOp.Move;
    private void InitializeOrdinaryStorage()
    {
        _ui.OrdinaryBagEmptyMoveRequested+=MoveOrdinaryBagToEmpty;
        _ui.OrdinaryBagEmptyMoveCheckRequested+=RetryOrdinaryBagEmptyMove;
        _ui.OrdinaryBandageDiscardRequested+=DiscardOrdinaryBandage;
        _ui.OrdinaryBandageDiscardCheckRequested+=RetryOrdinaryBandageDiscard;
        _ui.OrdinaryBagMoveRequested+=MoveOrdinaryBag;
        _ui.OrdinaryStorageOpenRequested+=OpenOrdinaryStorage;
        _ui.OrdinaryStorageTransferRequested+=TransferOrdinaryStorage;
        _ui.OrdinaryStorageCloseRequested+=RetireOrdinaryStorage;
    }
    private bool StorageForeignBusy=>PocketDiscardBlocksWrites||_bandagePending is not null||_bandageUnknown is not null||_pendingStarterStory is not null||_pendingStarterTraining is not null||_pendingNoviceHunting is not null||_pendingOrdinaryGrowth is not null||_pendingOrdinaryCrafting is not null||_ordinaryCraftingState?.Pending is not null;
    private bool StorageOwner=>QuanzhouGameplayReady&&OrdinaryGrowthOwnerCurrent&&_inAdventure&&_ui.Page=="adventure";
    private bool StorageContactFor(string key)=>OrdinaryStorageNpcIdentity.IsKeeperKey(key)&&
        _adventureMovement is {Moving:false,Saved:true}&&_pendingAdventureMovement is null&&
        _adventureWorld?.Npcs.Any(n=>n.Key==key&&n.CanContact&&n.InteractionImplemented)==true;
    private bool StorageContact=>_storageNpcKey.Length>0?StorageContactFor(_storageNpcKey):
        StorageContactFor(OrdinaryStorageNpcIdentity.WestKey)||StorageContactFor(OrdinaryStorageNpcIdentity.NorthKey)||StorageContactFor(OrdinaryStorageNpcIdentity.EastKey);
    private bool StoragePositionCurrent=>_adventureMovement is {Moving:false,Saved:true} m&&m.Session==_storageMovementSession&&_storagePosition is {} p&&m.GsMap==p.GsMap&&m.ClientMap==p.ClientMap&&m.XQ16==p.XQ16&&m.YQ16==p.YQ16&&m.Position==p.Position;
    private bool StorageCurrent(StoragePending p)=>StorageOwner&&_storageOpen&&p.Epoch==_storageEpoch&&p.Connection==_connectionGeneration&&
        p.Authentication==_authenticationGeneration&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&StoragePositionCurrent;
    private bool StorageFresh=>_storageConfirmed&&_ordinaryStorageState is {} s&&s.CharacterId==_selected&&s.Generation==_cachedBusinessState?.Generation&&
        s.ActorRevision>=_ordinaryGrowthActorRevision&&s.PlayerRevision>=_ordinaryGrowthPlayerRevision&&StoragePositionCurrent;
    private void RetireOrdinaryStorage()
    {
        _storageOpen=false;_storageEpoch++;
        if(_pendingOrdinaryStorage is {} p)_pending.Remove(p.Id);
        _pendingOrdinaryStorage=null;_ordinaryStorageState=null;_storageConfirmed=false;_storageUnavailable=false;
        _storageNotice=_storageMovementSession=_storageNpcKey="";_storageNextRefresh=0;_storagePosition=null;_ui?.ResetOrdinaryStorage();
    }
    private void OpenOrdinaryStorage(StarterStoryMenu menu)
    {
        if(!StorageOwner||!StorageContactFor(menu.NpcKey)||!CurrentStarterMenuMatches(menu)||_starterStoryReply?.Menu?.NpcKey!=menu.NpcKey||
            menu.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()||_pendingStarterStory is not null||_pendingOrdinaryStorage is not null)return;
        CloseStarterStory();CloseCombatSkills();CloseActiveSkills();RetireOrdinaryStorage();
        _storageOpen=true;_storageNpcKey=menu.NpcKey;_storageMovementSession=_adventureMovement!.Session;_storagePosition=_adventureMovement;
        _ui.OpenOrdinaryStorage();SendOrdinaryStorageOpen();RefreshOrdinaryStorage();
    }
    private void SendOrdinaryStorageOpen()
    {
        if(!StorageOwner||!_storageOpen||!StorageContact||!StoragePositionCurrent||_pendingOrdinaryStorage is not null||_pending.Count>=32)return;
        QueueOrdinaryStorage(OrdinaryStorageOp.Open,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")});
    }
    private void TransferOrdinaryStorage(OrdinaryStorageState context,OrdinaryStorageItem item,bool deposit)
    {
        if(BagEmptyMoveUnresolved||BandageDiscardUnresolved||BagMoveUnresolved||!StorageOwner||!_storageOpen||!StorageContact||!StorageFresh||!ReferenceEquals(context,_ordinaryStorageState)||_pendingOrdinaryStorage is not null||
            _pending.Count>=32||StorageForeignBusy||item.Quantity!=1||
            !(deposit?context.Depositable:context.Stored).Contains(item))return;
        QueueOrdinaryStorage(OrdinaryStorageOp.Transfer,new OrdinaryStorageRequest{RequestId=Guid.NewGuid().ToString("N"),Session=context.Session,
            Generation=context.Generation,ExpectedActorRevision=context.ActorRevision,ExpectedPlayerRevision=context.PlayerRevision,
            InstanceId=item.InstanceId,ItemGeneration=item.Generation,Quantity=1,Deposit=deposit});
    }
    private void QueueOrdinaryStorage(ushort op,Versioned request)
    {
        if(LoafBlocksItemOpcode(op))return;
        if (!LegacyGameplayEnabled) return;
        if(op!=OrdinaryStorageOp.Open&&(PocketDiscardBlocksWrites||_bandagePending is not null||_bandageUnknown is not null))return;
        if(!_connection.Connected){ConnectionLost();return;}
        _pendingOrdinaryStorage=new(request.RequestId,op,_storageEpoch,_connectionGeneration,_authenticationGeneration,_selected,_cachedBusinessState!.Generation,request,Time.GetTicksMsec());
        _pending.Add(request.RequestId,new(op,_connectionGeneration,_authenticationGeneration,_selected));
        var pending=_pendingOrdinaryStorage;var connection=_connection;
        _storageNotice="等待服务器确认…";RefreshOrdinaryStorage();
        if(pending is null||!ReferenceEquals(pending,_pendingOrdinaryStorage)||!ReferenceEquals(connection,_connection)||!connection.Connected||
           LoafBlocksItemOpcode(op)||!StorageCurrent(pending)||!_pending.ContainsKey(request.RequestId)||op!=OrdinaryStorageOp.Open&&(PocketDiscardBlocksWrites||_bandagePending is not null||_bandageUnknown is not null))return;
        _=connection.SendAsync(op,request);
    }
    private void HandleOrdinaryStoragePacket(Packet packet)
    {
        if(!StorageOwner||!OrdinaryStorageEnvelope.TryReply(packet,out var reply)||_pendingOrdinaryStorage is not {} pending||!StorageCurrent(pending)||
            pending.Id!=reply.RequestId||pending.Opcode!=reply.RequestOpcode||!Match(reply.RequestId,reply.RequestOpcode,out var owner)||owner.Character!=_selected)return;
        var s=reply.State;
        if(s is not null&&(s.CharacterId!=_selected||s.Generation!=_cachedBusinessState?.Generation))return;
        if(s is not null&&pending.Request is OrdinaryStorageRequest q&&
            (s.Session!=q.Session&&!(reply.WasReplay&&StorageContact&&s.ActorRevision>=_ordinaryGrowthActorRevision&&s.PlayerRevision>=_ordinaryGrowthPlayerRevision)||reply.Accepted&&(s.ActorRevision<=q.ExpectedActorRevision||s.PlayerRevision<=q.ExpectedPlayerRevision)))return;
        if(s is {} same&&_ordinaryStorageState is {} prior&&same.ActorRevision==prior.ActorRevision&&same.PlayerRevision==prior.PlayerRevision&&!OrdinaryStorageEnvelope.SameContents(same,prior))return;
        _pending.Remove(reply.RequestId);_pendingOrdinaryStorage=null;
        bool fresh=s is not null&&s.ActorRevision>=_ordinaryGrowthActorRevision&&s.PlayerRevision>=_ordinaryGrowthPlayerRevision&&
            (_ordinaryStorageState is not {} old||s.ActorRevision>=old.ActorRevision&&s.PlayerRevision>=old.PlayerRevision);
        _storageConfirmed=fresh&&reply.Saved&&reply.Accepted;
        if(fresh)_ordinaryStorageState=s;
        _storageUnavailable=reply.Code is "storage_locked" or "storage_not_enabled" or "storage_contact_required" or "storage_keeper_out_of_range" or "storage_actor_unavailable";
        _storageNextRefresh=Time.GetTicksMsec()+1000;
        _storageNotice=!reply.Accepted?StorageNotice(reply.Code):!reply.Saved?"保存待确认":!fresh?"状态已变化，正在同步…":
            reply.RequestOpcode==OrdinaryStorageOp.Transfer?(pending.Request is OrdinaryStorageRequest{Deposit:true}?"已存入储物箱 · 已保存":"已取回行囊 · 已保存"):"点击行囊物品存入，点击箱中物品取出";
        OrdinaryStorageObservedForQa?.Invoke(reply);RefreshOrdinaryStorage();
        if(reply.Accepted&&reply.RequestOpcode==OrdinaryStorageOp.Transfer)InvalidateOrdinaryGrowthConditions();
    }
    private void RefreshOrdinaryStorage()
    {
        long epoch=_storageEpoch;
        _ui.ShowOrdinaryStorage(_ordinaryStorageState,_pendingOrdinaryStorage is not null||StorageForeignBusy||BagMoveUnresolved||BandageDiscardUnresolved||BagEmptyMoveUnresolved,StorageFresh&&StorageContact&&_pending.Count<32,_storageNotice);
        if(epoch==_storageEpoch&&_storageOpen)_ui.ShowStorageEmptyMoveCheck(BagEmptyMoveUnresolved,_pendingOrdinaryStorage is null&&StorageOwner&&StorageContact&&StoragePositionCurrent&&!StorageForeignBusy&&_pending.Count<32);
        if(epoch==_storageEpoch&&_storageOpen)_ui.ShowBandageDiscardCheck(BandageDiscardUnresolved,_pendingOrdinaryStorage is null&&StorageOwner&&StorageContact&&StoragePositionCurrent&&!StorageForeignBusy&&_pending.Count<32);
    }
    private void ProcessOrdinaryStorage()
    {
        if (!LegacyGameplayEnabled) return;
        if(!_storageOpen)return;
        if(!StorageOwner||!StoragePositionCurrent||!StorageContact){RetireOrdinaryStorage();return;}
        ulong now=Time.GetTicksMsec();
        if(_pendingOrdinaryStorage is {} p)
        {
            if(!StorageCurrent(p)){RetireOrdinaryStorage();return;}
            if((p.Opcode is OrdinaryBandageDiscardOp.Discard or OrdinaryBagEmptyMoveOp.Move)&&now-p.Sent>=4000)
            {_pending.Remove(p.Id);_pendingOrdinaryStorage=null;_storageConfirmed=false;_storageNotice="物品操作结果未知，请手动核实原操作";RefreshOrdinaryStorage();return;}
            if(now-p.Sent>=4000&&_connection.Connected&&!LoafBlocksItemOpcode(p.Opcode)){_pendingOrdinaryStorage=p with{Sent=now};_=_connection.SendAsync(p.Opcode,p.Request);}
        }
        else if(BagMoveUnresolved&&now>=_storageNextRefresh)RetryOrdinaryBagMove();
        else if(!_storageUnavailable&&!StorageFresh&&now>=_storageNextRefresh)SendOrdinaryStorageOpen();
        RefreshOrdinaryStorage();
    }
    private bool OrdinaryStorageInput(InputEvent input)
    {
        if(!_storageOpen||input is not InputEventKey{Pressed:true,Echo:false} key)return false;
        if(key.Keycode!=Key.Escape)return false;
        RetireOrdinaryStorage();GetViewport().SetInputAsHandled();return true;
    }
    private bool OrdinaryStorageActionMatches(ActionResult result)=>_pendingOrdinaryStorage is {} p&&StorageCurrent(p)&&p.Id==result.RequestId&&p.Opcode==result.RequestOpcode;
    private void OrdinaryStorageActionFailure(ActionResult result)
    {
        if(!IsOrdinaryStorageRequest(result.RequestOpcode)||!OrdinaryStorageActionMatches(result))return;
        _pendingOrdinaryStorage=null;_storageConfirmed=false;_storageNextRefresh=Time.GetTicksMsec()+1000;_storageNotice=StorageNotice(result.Error);RefreshOrdinaryStorage();
    }
    private static string StorageNotice(string code)=>code switch
    {
        "storage_locked"=>"先完成279储物箱任务，才可存取物品",
        "storage_not_enabled"=>"普通储物箱尚未开放",
        "storage_contact_required" or "storage_keeper_out_of_range"=>"请靠近储物箱管理员后重新交谈",
        "storage_full"=>"储物箱24格已满（NEW临时规则）",
        "storage_bag_full"=>"行囊已满，请先腾出一格",
        "storage_weight_exceeded"=>"行囊负重不足，暂不能取回",
        "storage_item_unsupported"=>"此物品暂不支持存取",
        "craft_movement_active"=>"请先停止行走，再与保管人交谈",
        "craft_save_pending" or "storage_save_pending"=>"正在保存，请稍候",
        "craft_owner_required" or "storage_owner_required"=>"角色会话已变化，请重新交谈",
        "storage_craft_pending"=>"请先完成或取消制造",
        "storage_growth_pending"=>"请等待升级完成",
        "storage_history_capacity"=>"暂不能继续存入；箱内物品仍可取回",
        "storage_session_stale" or "storage_revision_stale"=>"状态已变化，正在重新同步…",
        _=>"储物箱条件待确认："+code
    };
}
