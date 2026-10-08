using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private ActiveSkillState? _activeSkillState;
    private ActiveSkillPending? _pendingActiveSkill;
    private long _activeSkillEpoch,_activeSkillCursor;
    private bool _activeSkillOpen;
    private readonly ActiveSkillCooldown _activeSkillCooldown=new(()=>checked((long)Time.GetTicksMsec()));
    private readonly ActiveSkillEventReceipts _activeSkillReceipts=new();
    private sealed record ActiveSkillPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,string MovementSession,long Revision,long Sequence,long Target,int TargetGeneration);
    internal Action<ActiveSkillState>? ActiveSkillObservedForQa {get;set;}
    internal Action<ActiveSkillEvent>? ActiveSkillEventObservedForQa {get;set;}
    private static bool IsActiveSkillRequest(ushort op)=>op is ActiveSkillOp.StateRequest or ActiveSkillOp.Cast;
    private void InitializeActiveSkills()
    {_ui.ActiveSkillsOpenRequested+=OpenActiveSkills;_ui.ActiveSkillsCloseRequested+=CloseActiveSkills;_ui.ActiveSkillCastRequested+=CastActiveSkill;}
    private void CloseActiveSkills()
    {
        _activeSkillEpoch++;_activeSkillOpen=false;
        if(_pendingActiveSkill is{} p)_pending.Remove(p.Id);
        _pendingActiveSkill=null;_activeSkillState=null;_activeSkillCursor=0;_activeSkillReceipts.Clear();_activeSkillCooldown.Clear();
        _adventure?.ClearActiveSkill();_ui?.CloseActiveSkills();
    }
    private bool ActiveSkillInput(InputEvent e)
    {
        if(!_activeSkillOpen||e is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})return false;
        CloseActiveSkills();GetViewport().SetInputAsHandled();return true;
    }
    private bool CanSendActiveSkill(ushort op)=>_activeSkillOpen&&_inAdventure&&_authenticated&&!_leaving&&_selected!=0&&_ui.Page=="adventure"&&
        _cachedBusinessState?.CharacterId==_selected&&_adventureMovement is{Moving:false,Saved:true} m&&m.CharacterGeneration==_cachedBusinessState.Generation&&
        _pendingAdventureMovement is null&&_pendingActiveSkill is null&&_adventure.IsReady&&
        (op==ActiveSkillOp.StateRequest||_activeSkillState is{Enabled:true,IsolatedQaProfile:true,Saved:true,Target.Lifecycle:"alive"} s&&s.PendingCastId.Length==0&&_adventure.ActiveSkillReady&&_activeSkillCooldown.Ready);
    private void OpenActiveSkills()
    {
        if(_activeSkillOpen){CloseActiveSkills();return;}
        CloseCombatSkills();CloseStarterStory();_activeSkillOpen=true;
        if(!CanSendActiveSkill(ActiveSkillOp.StateRequest)){CloseActiveSkills();_ui.SetAdventureNotice("请先停止行走并等待原场景载入，再打开罗汉拳验证");return;}
        _ui.ShowActiveSkills(null,"正在读取真实服务器状态…",true,false);Send(ActiveSkillOp.StateRequest,new EmptyRequest());
    }
    private void CastActiveSkill()
    {
        if(!CanSendActiveSkill(ActiveSkillOp.Cast)||_activeSkillState is not{} s||s.Target is not{} t)return;
        Send(ActiveSkillOp.Cast,new ActiveSkillCastRequest{CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,TargetId=t.EntityId,TargetGeneration=t.Generation,TargetRevision=t.Revision,SkillId=35,SkillLevel=s.SkillLevel});
    }
    private void TrackActiveSkillRequest(string id,ushort opcode)
    {
        if(!IsActiveSkillRequest(opcode))return;
        _pendingActiveSkill=new(id,opcode,_activeSkillEpoch,_selected,_cachedBusinessState!.Generation,_adventureMovement!.Session,_activeSkillState?.Revision??0,_activeSkillState?.NextCastSequence??0,_activeSkillState?.Target?.EntityId??0,_activeSkillState?.Target?.Generation??0);
        _ui.ShowActiveSkills(_activeSkillState,"等待服务器确认…",true,_adventure.ActiveSkillReady);
    }
    private bool ActiveSkillOwnerCurrent(ActiveSkillPending p)=>_activeSkillOpen&&p.Epoch==_activeSkillEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&p.MovementSession==_adventureMovement?.Session;
    private void HandleActiveSkillPacket(Packet packet)
    {
        if(!_activeSkillOpen||!_inAdventure||!_authenticated||_leaving||_ui.Page!="adventure"||_cachedBusinessState is not{} actor||!ActiveSkillEnvelope.TryRead(packet,out var state,out var reply))return;
        bool changed=packet.Opcode==ActiveSkillOp.Changed;var pending=_pendingActiveSkill;
        if(changed)
        {if(state is null||state.RequestId.Length!=0||_activeSkillState is null)return;}
        else
        {
            string id=reply?.RequestId??state?.RequestId??"";ushort op=reply?.RequestOpcode??ActiveSkillOp.StateRequest;
            if(pending is null||pending.Id!=id||pending.Opcode!=op||!ActiveSkillOwnerCurrent(pending)||!Match(id,op,out var owner)||owner.Character!=_selected)return;
        }
        if(state is not null&&!ActiveSkillEnvelope.Follows(state,_activeSkillState,_selected,actor.Generation))return;
        if(reply?.Accepted==true)
        {
            if(state is null||state.Target is not{} t||state.NextCastSequence<=pending!.Sequence||t.EntityId!=pending.Target||t.Generation!=pending.TargetGeneration||!reply.WasReplay&&state.Revision<=pending.Revision)return;
            if(!reply.WasReplay&&(reply.Events.Count!=1||reply.Events[0].Kind!="Cast"||reply.Events[0].CastId!=$"35-{_selected}-{actor.Generation}-{pending.Sequence}"||!state.Events.Contains(reply.Events[0])))return;
        }
        if(state is not null&&!_activeSkillCooldown.Observe(state))return;
        if(!changed){_pending.Remove(pending!.Id);_pendingActiveSkill=null;}
        if(state is null){RefreshActiveSkillUi("服务器拒绝："+reply?.Code);return;}
        bool baseline=_activeSkillState is null;
        var fresh=state.Events.Where(e=>e.EventId>_activeSkillCursor).ToArray();
        bool gap=!baseline&&state.LastEventId>_activeSkillCursor&&(fresh.Length==0||fresh[0].EventId!=_activeSkillCursor+1||fresh[^1].EventId!=state.LastEventId||fresh.Zip(fresh.Skip(1),(a,b)=>b.EventId==a.EventId+1).Any(x=>!x));
        bool prepared=state.Enabled&&_adventure.PrepareActiveSkill(state);
        if(baseline||gap||reply?.WasReplay==true)
        {
            // Retained server history reconciles HP/lifecycle only, never replays a historical cast.
            if(gap||reply?.WasReplay==true){_adventure.ClearActiveSkill();prepared=_adventure.PrepareActiveSkill(state);_activeSkillReceipts.Clear();}
            _activeSkillCursor=state.LastEventId;
            if(prepared)
            {
                _adventure.SyncActiveSkillSnapshot(state,true);
                if(state.PendingCastId.Length>0&&!_activeSkillReceipts.ContainsCast(state.PendingCastId))
                {
                    var seed=state.Events.SingleOrDefault(e=>e.CastId==state.PendingCastId&&e.Kind=="Cast");
                    if(seed is not null&&seed.ServerTimeMs<state.PendingImpactAtMs&&_activeSkillReceipts.SeedPending(state))
                        _adventure.SeedActiveSkillPending(seed,state.Events.Where(e=>e.CastId==seed.CastId).ToArray());
                }
            }
        }
        else
        {
            int runningHp=_activeSkillState!.Target?.Hp??state.Target?.Hp??0;
            foreach(var e in fresh)
            {
                bool liveCast=e.Kind=="Cast"&&reply is{Accepted:true,WasReplay:false}&&reply.Events.Contains(e)&&e.CasterId==_selected&&e.CasterGeneration==actor.Generation;
                bool admitted=_activeSkillReceipts.TryAdmit(e,ref runningHp,liveCast);
                if(admitted&&prepared)
                {
                    if(!_adventure.ApplyActiveSkillEvent(e))GD.PrintErr("ACTIVE_SKILL_PRESENTATION_REJECTED "+e.EventId+" "+_adventure.ActiveSkillDiagnostic);
                    else ActiveSkillEventObservedForQa?.Invoke(e);
                }
                _activeSkillCursor=e.EventId;
            }
            if(prepared)_adventure.SyncActiveSkillSnapshot(state,false);
        }
        _activeSkillState=state;
        RefreshActiveSkillUi(!state.Enabled?"当前账号没有成熟隔离验证配置":!prepared?"原动作暂不支持此角色："+_adventure.ActiveSkillDiagnostic:gap?"事件历史已更新，展示已同步服务器状态":reply is{Accepted:false}?"服务器拒绝："+reply.Code:state.Target?.Lifecycle=="despawned"?"目标已离场 · 服务端确认":state.Target?.Lifecycle=="dead"?"目标已击倒 · 服务端确认":state.PendingCastId.Length>0?"服务器已接受施法":"服务端气血与怒气已同步");
        ActiveSkillObservedForQa?.Invoke(state);
    }
    private void RefreshActiveSkillUi(string message)
    {
        _ui.ShowActiveSkills(_activeSkillState,_activeSkillState is{Saved:false}?"服务器状态尚未保存，等待恢复；暂不可继续施放":message,_pendingActiveSkill is not null,_adventure.ActiveSkillReady);
        ProcessActiveSkillCooldown();
    }
    private void ProcessActiveSkillCooldown()
    {
        if(!_activeSkillOpen)return;
        _ui.UpdateActiveSkillCooldown(_activeSkillCooldown.RemainingMs,CanSendActiveSkill(ActiveSkillOp.Cast));
    }
    private bool ActiveSkillActionMatches(ActionResult result)=>_pendingActiveSkill is{} p&&p.Id==result.RequestId&&p.Opcode==result.RequestOpcode&&ActiveSkillOwnerCurrent(p);
    private void ActiveSkillActionFailure(ActionResult result)
    {if(!IsActiveSkillRequest(result.RequestOpcode)||!ActiveSkillActionMatches(result))return;_pendingActiveSkill=null;RefreshActiveSkillUi("服务器拒绝："+result.Error);}
}
