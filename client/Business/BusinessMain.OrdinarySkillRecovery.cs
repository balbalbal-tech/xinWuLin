using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW transport policy, not an original skill/cooldown rule. A timeout says
    // nothing about commit success. Never replay the expired cast or debit locally.
    private const ulong OrdinarySkillReplyWaitMs=10000,OrdinarySkillRecoveryWaitMs=10000;
    internal Func<ulong>? OrdinarySkillClockForQa {get;set;}
    private ulong OrdinarySkillNow=>OrdinarySkillClockForQa?.Invoke()??Time.GetTicksMsec();
    private static bool OrdinarySkillWaitExpired(ulong now,ulong sent,ulong limit)=>now>=sent&&now-sent>=limit;
    private OrdinarySkillRecovery? _ordinarySkillRecovery,_ordinarySkillRetired;
    private enum OrdinarySkillRecoveryStage {World,Ordinary,Active}
    private sealed record OrdinarySkillRecovery(ActiveSkillPending Retired,long Connection,long Authentication,
        long AdventureEpoch,long ActiveEpoch,long OrdinaryEpoch,uint Character,int Generation,string Session,
        int GsMap,int ClientMap,string MapEpoch,ulong Started,
        OrdinarySkillRecoveryStage Stage=OrdinarySkillRecoveryStage.World,string? WorldId=null,string? OrdinaryId=null,string? ActiveId=null);

    private bool OrdinarySkillRecoveryCurrent(OrdinarySkillRecovery r)=>OrdinaryCombatOwner&&
        r.Connection==_connectionGeneration&&r.Authentication==_authenticationGeneration&&r.AdventureEpoch==_adventureEpoch&&
        r.ActiveEpoch==_activeSkillEpoch&&r.OrdinaryEpoch==_ordinaryCombatEpoch&&r.Character==_selected&&
        r.Generation==_cachedBusinessState?.Generation&&_adventureMovement is {} m&&r.Session==m.Session&&
        r.GsMap==m.GsMap&&r.ClientMap==m.ClientMap&&r.MapEpoch==(_travelState?.MapEpoch??"");
    private bool OrdinarySkillPendingCurrent(ActiveSkillPending p)=>_ordinaryActiveSkill&&OrdinaryCombatOwner&&
        p.Epoch==_activeSkillEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&
        p.MovementSession==_adventureMovement?.Session&&Match(p.Id,p.Opcode,out var owner)&&owner.Character==_selected;
    private bool OrdinarySkillRecoveryAllowsWorld=>_ordinarySkillRecovery is not {} r||
        OrdinarySkillRecoveryCurrent(r)&&r.Stage==OrdinarySkillRecoveryStage.World&&r.WorldId is null;
    private void RetireOrdinarySkillWait(){_ordinarySkillRecovery=null;_ordinarySkillRetired=null;}
    private bool OrdinarySkillRecoveryAllowsCombat(ushort opcode)=>_ordinarySkillRecovery is not {} r||
        OrdinarySkillRecoveryCurrent(r)&&r.Stage==OrdinarySkillRecoveryStage.Ordinary&&r.OrdinaryId is null&&opcode==OrdinaryCombatOp.StateRequest;
    private bool OrdinarySkillRecoveryAllowsActive(ushort opcode)=>_ordinarySkillRecovery is not {} r||
        OrdinarySkillRecoveryCurrent(r)&&r.Stage==OrdinarySkillRecoveryStage.Active&&r.ActiveId is null&&opcode==ActiveSkillOp.StateRequest;
    private string OrdinarySkillRecoveryNotice=>_ordinarySkillRecovery?.Retired.Opcode==ActiveSkillOp.Cast?
        "施放结果未确认，正在重新读取服务器状态；不会自动重复施放":"战斗状态回复未取得，正在重新读取服务器状态";

    private bool HandleOrdinarySkillWaitBeforePacket(Packet packet)
    {
        // A current physical connection's fatal owner result wins even at the
        // deadline. A retired request is remembered only for fatal authority,
        // never to admit its late success/rejection or re-enable its old cast.
        if(packet.Opcode==Op.Result&&TryDecodeWantedLifecycleAction(packet,out var result)&&!result.Success&&_authenticated&&
            (_ordinaryActiveSkill||_ordinarySkillRecovery is not null||_ordinarySkillRetired is not null))
        {
            bool sessionReplaced=result.RequestId.Length==0&&result.Error=="session_replaced";
            bool current=_pendingActiveSkill is {} p&&result.RequestId==p.Id&&result.RequestOpcode==p.Opcode&&OrdinarySkillPendingCurrent(p);
            bool recovering=(_ordinarySkillRecovery??_ordinarySkillRetired) is {} r&&OrdinarySkillRecoveryCurrent(r)&&
                (result.RequestId==r.Retired.Id&&result.RequestOpcode==r.Retired.Opcode||
                 result.RequestId==r.WorldId&&result.RequestOpcode==AdventureOp.WorldRequest||
                 result.RequestId==r.OrdinaryId&&result.RequestOpcode==OrdinaryCombatOp.StateRequest||
                 result.RequestId==r.ActiveId&&result.RequestOpcode==ActiveSkillOp.StateRequest);
            if(sessionReplaced||(current||recovering)&&result.Error is ("session_expired_or_revoked" or "authentication_required" or "cold_reload_required" or "business_cold_reload_required"))
            {
                EndOrdinarySkillRecoveryConnection("服务器会话或保存状态已失效；施放结果未确认，请正常登录后核对服务器状态");return true;
            }
        }
        return ProcessOrdinarySkillWait();
    }

    private bool ProcessOrdinarySkillWait()
    {
        ulong now=OrdinarySkillNow;
        if(_ordinarySkillRecovery is {} recovery)
        {
            if(!OrdinarySkillRecoveryCurrent(recovery)){_ordinarySkillRecovery=null;return false;}
            if(ObserveOrdinaryCombatWorldLife()){_ordinarySkillRecovery=null;return false;}
            if(OrdinarySkillWaitExpired(now,recovery.Started,OrdinarySkillRecoveryWaitMs))
            {
                EndOrdinarySkillRecoveryConnection("战斗状态仍未确认，已停止等待。先前施放可能已提交，请正常登录后核对服务器状态；不会自动重复施放");return true;
            }
            if(recovery.Stage==OrdinarySkillRecoveryStage.World&&recovery.WorldId is null&&_pendingAdventureWorld is null)
            {
                // Existing older world reads may finish, but are never this
                // recovery's barrier. Issue exactly one new correlated read.
                RequestAdventureWorld();
                if(_pendingAdventureWorld is {} id&&OrdinarySkillRecoveryCurrent(recovery))
                    _ordinarySkillRecovery=recovery with{WorldId=id};
            }
            else if(recovery.Stage==OrdinarySkillRecoveryStage.Ordinary&&recovery.OrdinaryId is null)
            {_ordinaryCombatNextRead=0;RequestOrdinaryCombatState();}
            RefreshOrdinaryCombatCast();return false;
        }
        if(_pendingActiveSkill is not {} pending||!OrdinarySkillPendingCurrent(pending)||!OrdinarySkillWaitExpired(now,pending.Sent,OrdinarySkillReplyWaitMs))return false;
        if(ObserveOrdinaryCombatWorldLife())return false;
        var movement=_adventureMovement!;
        // Invalidate clears only client authority/presentation. It preserves the
        // observed life fence and never adjusts gas, rewards, HP or server data.
        InvalidateOrdinaryCombat();
        _activeSkillOpen=_ordinaryActiveSkill=true;
        _ordinarySkillRecovery=new(pending,_connectionGeneration,_authenticationGeneration,_adventureEpoch,
            _activeSkillEpoch,_ordinaryCombatEpoch,_selected,_cachedBusinessState!.Generation,movement.Session,
            movement.GsMap,movement.ClientMap,_travelState?.MapEpoch??"",now);
        _ui.SetAdventureNotice(OrdinarySkillRecoveryNotice);RefreshOrdinaryCombatCast();
        return ProcessOrdinarySkillWait();
    }

    private void OrdinarySkillRecoveryWorldObserved(AdventureWorldState world)
    {
        if(_ordinarySkillRecovery is not {Stage:OrdinarySkillRecoveryStage.World,WorldId:not null} r||
            !OrdinarySkillRecoveryCurrent(r)||world.RequestId!=r.WorldId||!world.Saved||world.Self.Hp<=0||
            world.Movement is not {Saved:true,Moving:false} movement||_adventureMovement!=movement||
            !_ordinaryCombatLife.AllowsSnapshot(OrdinaryCombatLifeOwner,world.Self.Revision))return;
        _ordinarySkillRecovery=r with{Stage=OrdinarySkillRecoveryStage.Ordinary};
        _ordinaryCombatNeedsRefresh=true;_ordinaryCombatNextRead=0;
    }
    private void TrackOrdinarySkillRecoveryCombat(string id,ushort opcode)
    {
        if(_ordinarySkillRecovery is {Stage:OrdinarySkillRecoveryStage.Ordinary,OrdinaryId:null} r&&opcode==OrdinaryCombatOp.StateRequest)
            _ordinarySkillRecovery=r with{OrdinaryId=id};
    }
    private void OrdinarySkillRecoveryCombatObserved(OrdinaryCombatState? state,OrdinaryCombatPending? pending)
    {
        if(_ordinarySkillRecovery is not {Stage:OrdinarySkillRecoveryStage.Ordinary} r||!OrdinarySkillRecoveryCurrent(r)||
            pending is not {Opcode:OrdinaryCombatOp.StateRequest}||pending.Id!=r.OrdinaryId||state is null||state.RequestId!=r.OrdinaryId||
            !HasOrdinaryCombatOwnership||state.Combat is not {Saved:true,Hp:>0})return;
        _ordinarySkillRecovery=r with{Stage=OrdinarySkillRecoveryStage.Active};
    }
    private void TrackOrdinarySkillRecoveryActive(string id,ushort opcode)
    {
        if(_ordinarySkillRecovery is {Stage:OrdinarySkillRecoveryStage.Active,ActiveId:null} r&&opcode==ActiveSkillOp.StateRequest)
            _ordinarySkillRecovery=r with{ActiveId=id};
    }
    private bool CompleteOrdinarySkillRecovery(ActiveSkillState state,ActiveSkillPending? pending)
    {
        if(_ordinarySkillRecovery is not {Stage:OrdinarySkillRecoveryStage.Active} r||!OrdinarySkillRecoveryCurrent(r)||
            pending is not {Opcode:ActiveSkillOp.StateRequest}||pending.Id!=r.ActiveId||state.RequestId!=r.ActiveId||
            !state.Saved||state.Hp<=0||!OrdinaryActiveSkillCurrent(state)||OrdinaryCombatDeathBlocked)return false;
        _ordinarySkillRetired=r;_ordinarySkillRecovery=null;
        _ui.SetAdventureNotice("服务器战斗状态已重新同步；先前施放结果以当前状态为准，请重新选中目标");
        return true;
    }
    private void EndOrdinarySkillRecoveryConnection(string message)
    {
        RetireOrdinarySkillWait();
        // No resume token or stored password: uncertain combat ends at normal
        // login. Do not let an unrelated travel intent start automatic recovery.
        CancelFactionTravelRecovery(true);ConnectionLost(message);
    }
}
