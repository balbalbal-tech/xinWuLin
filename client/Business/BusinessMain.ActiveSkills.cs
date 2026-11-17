using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private ActiveSkillState? _activeSkillState;
    private ActiveSkillPending? _pendingActiveSkill;
    private long _activeSkillEpoch,_activeSkillCursor;
    private bool _activeSkillOpen;
    private int _activeRequestedSkill=35;
    private readonly ActiveSkillCooldown _activeSkillCooldown=new(()=>checked((long)Time.GetTicksMsec()));
    private readonly ActiveSkillEventReceipts _activeSkillReceipts=new();
    private sealed record ActiveSkillPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,string MovementSession,long PositionRevision,long Revision,long Sequence,long Target,int TargetGeneration,int SkillId,OwnedRabbitTargetRef? RabbitTarget=null,ulong Sent=0,PracticeTargetRef? PracticeTarget=null);
    internal Action<ActiveSkillState>? ActiveSkillObservedForQa {get;set;}
    internal Action<ActiveSkillEvent>? ActiveSkillEventObservedForQa {get;set;}
    private static bool IsActiveSkillRequest(ushort op)=>op is ActiveSkillOp.StateRequest or ActiveSkillOp.Cast;
    private void InitializeActiveSkills()
    {_ui.ActiveSkillsOpenRequested+=OpenActiveSkills;_ui.ActiveSkillsCloseRequested+=CloseActiveSkills;_ui.ActiveSkillCastRequested+=CastActiveSkill;}
    private void CloseActiveSkills()
    {
        CancelOrdinarySkillPreinput("技能状态已关闭");
        RetireOrdinarySkillWait();
        _activeSkillEpoch++;_activeSkillOpen=false;_ordinaryActiveSkill=false;_ordinaryTargetSelected=false;_ordinaryRabbitSelection=null;_ordinaryPracticeSkillSelection=null;CancelOrdinaryTargetGesture();
        if(_pendingActiveSkill is{} p)_pending.Remove(p.Id);
        _pendingActiveSkill=null;_activeSkillState=null;_activeSkillCursor=0;_activeSkillReceipts.Clear();_activeSkillCooldown.Clear();
        _adventure?.ClearActiveSkill();_ui?.CloseActiveSkills();
        _ui?.UpdateOrdinaryCombatCast(null,0,false,false,"等待服务器战斗状态重新同步");
    }
    private bool ActiveSkillInput(InputEvent e)
    {
        if(_ordinaryActiveSkill||!_activeSkillOpen||e is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})return false;
        CloseActiveSkills();GetViewport().SetInputAsHandled();return true;
    }
    private bool CanSendActiveSkill(ushort op)=>OrdinarySkillRecoveryAllowsActive(op)&&QuanzhouGameplayReady&&_activeSkillOpen&&_inAdventure&&_authenticated&&!_leaving&&_selected!=0&&_ui.Page=="adventure"&&
        _cachedBusinessState?.CharacterId==_selected&&_adventureMovement is{Moving:false,Saved:true} m&&m.CharacterGeneration==_cachedBusinessState.Generation&&
        _pendingAdventureMovement is null&&_pendingActiveSkill is null&&_adventure.IsReady&&(!_ordinaryActiveSkill||!OrdinaryCombatDeathBlocked)&&
        (op==ActiveSkillOp.StateRequest?(!_ordinaryActiveSkill||HasOrdinaryCombatOwnership):
            _activeSkillState is{Enabled:true,Saved:true,Hp:>0} s&&CurrentActiveSkillTarget(s) is {Lifecycle:"alive"}&&s.PendingCastId.Length==0&&_adventure.ActiveSkillReady&&_activeSkillCooldown.Ready&&
            (_ordinaryActiveSkill?OrdinaryActiveSkillCurrent(s)&&_ordinaryTargetSelected&&s.Gas>=1&&!_ui.ModalOpen&&_pendingNoviceHunting is null&&_pendingStarterStory is null:s.IsolatedQaProfile));
    private void OpenActiveSkills()
    {
        CancelFactionTravelNavigation();
        if(_ordinaryCombatState?.Enabled==true){OpenOrdinarySkills();return;}
        if(_activeSkillOpen){CloseActiveSkills();return;}
        CloseCombatSkills();CloseStarterStory();_activeSkillOpen=true;
        if(!CanSendActiveSkill(ActiveSkillOp.StateRequest)){CloseActiveSkills();_ui.SetAdventureNotice("请先停止行走并等待原场景载入，再打开罗汉拳验证");return;}
        _ui.ShowActiveSkills(null,"正在读取真实服务器状态…",true,false);Send(ActiveSkillOp.StateRequest,new EmptyRequest());
    }
    private void CastActiveSkill()=>CastActiveSkill(35);
    private void CastActiveSkill(int skillId)
    {
        CancelOrdinarySkillPreinput("新的手动施放取代预输入");
        if (_combatTestMode) return; // Retired ordinary HUD listeners cannot issue a test-world cast.
        if(!CanSendActiveSkill(ActiveSkillOp.Cast)||_activeSkillState is not{} s||!ActiveSkillEnvelope.Owns(s,skillId)||CurrentActiveSkillTarget(s) is not{} t)return;
        if(_ordinaryActiveSkill&&!OrdinarySkillRangeHintGate.CanAttempt(skillId,CurrentOrdinaryRootRange(s,t,skillId)))
        {
            _ui.SetAdventureNotice("目标超出该技能上次确认的接取距离，请先走近目标");
            RefreshOrdinaryCombatCast();
            return;
        }
        _activeRequestedSkill=skillId;
        Send(ActiveSkillOp.Cast,new ActiveSkillCastRequest{RabbitTarget=t.RabbitTarget,PracticeTarget=t.PracticeTarget,MovementSession=_ordinaryActiveSkill?s.MovementSession:null,PositionRevision=_ordinaryActiveSkill?s.PositionRevision:0,CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,TargetId=t.EntityId,TargetGeneration=t.Generation,TargetRevision=t.Revision,SkillId=skillId,SkillLevel=skillId==36?s.LearnedSkills!.Single(x=>x.Id==36).EffectiveLevel:s.SkillLevel});
    }
    private void TrackActiveSkillRequest(string id,ushort opcode,OrdinaryCastSendFence? sendFence=null)
    {
        if(!IsActiveSkillRequest(opcode))return;
        _pendingActiveSkill=new(id,opcode,_activeSkillEpoch,_selected,_cachedBusinessState!.Generation,_adventureMovement!.Session,_adventureMovement.PositionRevision,_activeSkillState?.Revision??0,_activeSkillState?.NextCastSequence??0,_activeSkillState is {} s?CurrentActiveSkillTarget(s)?.EntityId??0:0,_activeSkillState is {} g?CurrentActiveSkillTarget(g)?.Generation??0:0,_activeRequestedSkill,_ordinaryRabbitSelection,OrdinarySkillNow,_ordinaryPracticeSkillSelection);
        if(sendFence is not null)sendFence.Pending=_pendingActiveSkill;
        TrackOrdinarySkillRecoveryActive(id,opcode);
        if(_ordinaryActiveSkill)RefreshOrdinaryCombatCast("等待服务器确认…");
        else _ui.ShowActiveSkills(_activeSkillState,"等待服务器确认…",true,_adventure.ActiveSkillReady);
    }
    private bool ActiveSkillOwnerCurrent(ActiveSkillPending p)=>_activeSkillOpen&&p.Epoch==_activeSkillEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&p.MovementSession==_adventureMovement?.Session&&(!_ordinaryActiveSkill||p.PositionRevision==_adventureMovement.PositionRevision);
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
        bool ordinaryOwnAdvance=_ordinaryActiveSkill&&reply is {Accepted:true,WasReplay:false}&&pending is {Opcode:ActiveSkillOp.Cast}&&state is not null&&
            _ordinaryCombatState is {} ordinaryOwner&&state.PlayerRevision==ordinaryOwner.PlayerRevision+1&&state.PositionRevision==pending.PositionRevision+1&&
            state.MovementSession==pending.MovementSession&&state.Revision==pending.Revision+1;
        bool ordinaryStageAdvance=_ordinaryActiveSkill&&changed&&state is not null&&(CanObserveOrdinaryActiveAdvance(state)||CanObserveOrdinaryRabbitProjectionAdvance(state));
        if(state is not null&&(_ordinaryActiveSkill?!OrdinaryActiveSkillCurrent(state,ordinaryOwnAdvance||ordinaryStageAdvance):state.Enabled&&!state.IsolatedQaProfile))return;
        if(state is not null&&!ActiveSkillEnvelope.AgreesWithHunting(state,_rabbitTrainingState))return;
        if(state is not null&&!ActiveSkillEnvelope.Follows(state,_activeSkillState,_selected,actor.Generation))return;
        if(_ordinaryActiveSkill&&state is not null&&!_ordinaryCombatLife.AllowsSnapshot(OrdinaryCombatLifeOwner,state.PlayerRevision))return;
        if(reply?.Accepted==true)
        {
            if(state is null||pending is null||state.NextCastSequence<=pending.Sequence)return;
            if(reply.WasReplay)
            {
                string castId=$"{pending.SkillId}-{_selected}-{actor.Generation}-{pending.Sequence}";
                var starts=reply.Events.Where(e=>e.Kind=="Cast").ToArray();
                if(starts.Length!=1||starts[0].Revision!=pending.Revision+1||reply.Events.Any(e=>e.CastId!=castId||e.RootSkillId!=pending.SkillId||
                    e.CasterId!=pending.Character||e.CasterGeneration!=pending.Generation||e.TargetId!=pending.Target||e.TargetGeneration!=pending.TargetGeneration||
                    e.RabbitTarget!=pending.RabbitTarget||e.PracticeTarget!=pending.PracticeTarget))return;
                // Confirmation belongs to the exact original intent. Its old life
                // need not remain in the bounded current render catalogue.
            }
            else
            {
                if(ActiveSkillEnvelope.TargetFor(state,pending.RabbitTarget,pending.PracticeTarget) is not{} t||t.EntityId!=pending.Target||t.Generation!=pending.TargetGeneration||t.RabbitTarget!=pending.RabbitTarget||t.PracticeTarget!=pending.PracticeTarget||state.Revision<=pending.Revision)return;
                if(reply.Events.Count!=1||reply.Events[0].Kind!="Cast"||reply.Events[0].RootSkillId!=pending.SkillId||reply.Events[0].CastId!=$"{pending.SkillId}-{_selected}-{actor.Generation}-{pending.Sequence}"||!state.Events.Contains(reply.Events[0]))return;
            }
        }
        if(state is not null&&!_activeSkillCooldown.Observe(state))return;
        if(!changed){_pending.Remove(pending!.Id);_pendingActiveSkill=null;}
        if(state is null){RefreshActiveSkillFailure("服务器拒绝："+reply?.Code);return;}
        if(_ordinaryActiveSkill&&ObserveOrdinaryCombatSkillLife(state)){ActiveSkillObservedForQa?.Invoke(state);return;}
        bool baseline=_activeSkillState is null;
        var fresh=state.Events.Where(e=>e.EventId>_activeSkillCursor).ToArray();
        bool gap=!baseline&&state.LastEventId>_activeSkillCursor&&(fresh.Length==0||fresh[0].EventId!=_activeSkillCursor+1||fresh[^1].EventId!=state.LastEventId||fresh.Zip(fresh.Skip(1),(a,b)=>b.EventId==a.EventId+1).Any(x=>!x));
        if(baseline&&state.PendingCastId.Length>0)
        {
            var accepted=state.Events.Single(e=>e.CastId==state.PendingCastId&&e.Kind=="Cast");
            _ordinaryRabbitSelection=accepted.RabbitTarget;_ordinaryPracticeSkillSelection=accepted.PracticeTarget;
        }
        if(reply?.WasReplay==true&&_ordinaryPracticeSkillSelection is{} retiredPractice&&ActiveSkillEnvelope.TargetFor(state,null,retiredPractice) is null)
        {
            _ordinaryPracticeSkillSelection=null;_ordinaryRabbitSelection=null;_ordinaryTargetSelected=false;CancelOrdinaryTargetGesture();
            long retiredEpoch=_activeSkillEpoch;_adventure.SetOrdinaryActiveSkillSelection(false);
            if(retiredEpoch!=_activeSkillEpoch||!_activeSkillOpen||_selected!=state.CharacterId)return;
        }
        bool prepared=state.Enabled&&_adventure.PrepareActiveSkill(state,_ordinaryRabbitSelection,_ordinaryPracticeSkillSelection);
        if(baseline||gap||reply?.WasReplay==true)
        {
            // Retained server history reconciles HP/lifecycle only, never replays a historical cast.
            if(gap||reply?.WasReplay==true){_adventure.ClearActiveSkill();prepared=_adventure.PrepareActiveSkill(state,_ordinaryRabbitSelection,_ordinaryPracticeSkillSelection);_activeSkillReceipts.Clear();}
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
        else if(state.Saved||_ordinaryRabbitSelection is null&&_ordinaryPracticeSkillSelection is null)
        {
            int runningHp=CurrentActiveSkillTarget(_activeSkillState!)?.Hp??CurrentActiveSkillTarget(state)?.Hp??0;
            foreach(var e in fresh)
            {
                // One selected presentation, but one global server event cursor. Events
                // for another typed target are history and never become visual effects.
                if(e.RabbitTarget!=_ordinaryRabbitSelection||e.PracticeTarget!=_ordinaryPracticeSkillSelection){_activeSkillCursor=e.EventId;continue;}
                bool liveCast=e.Kind=="Cast"&&reply is{Accepted:true,WasReplay:false}&&reply.Events.Contains(e)&&e.CasterId==_selected&&e.CasterGeneration==actor.Generation;
                bool admitted=_activeSkillReceipts.TryAdmit(e,ref runningHp,liveCast);
                if(admitted&&prepared)
                {
                    if(!_adventure.ApplyActiveSkillEvent(e))GD.PrintErr("ACTIVE_SKILL_PRESENTATION_REJECTED "+e.EventId+" "+_adventure.ActiveSkillDiagnostic);
                    else
                    {
                        ActiveSkillEventObservedForQa?.Invoke(e);
                        if(_ordinaryActiveSkill&&e.Kind is "Damage" or "Miss" or "Interrupted" or "Death")
                            _ui.SetAdventureNotice(e.Kind switch{"Damage"=>OrdinarySkillStageHitNotice.Format(ActiveSkillEnvelope.SkillName(e.RootSkillId),e.RootSkillId,e.StageSkillId,e.Damage,e.HpAfter),"Miss"=>$"{ActiveSkillEnvelope.SkillName(e.RootSkillId)}未命中 · 服务端确认","Interrupted"=>$"{OrdinaryCastInterruptNotice.ForReason(e.TerminalReason)} · 服务端确认",_=>e.RabbitTarget is not null?"小白兔已击倒 · 点击倒地小白兔查看拾取":"练习目标已击倒 · 无掉落"});
                    }
                }
                _activeSkillCursor=e.EventId;
            }
            if(prepared)_adventure.SyncActiveSkillSnapshot(state,false);
        }
        if(state.Saved&&prepared&&state.PendingCastId.Length>0&&!_activeSkillReceipts.ContainsCast(state.PendingCastId))
        {
            // An admission checkpoint recovered after a save failure may seed only
            // future events. Neither the old Chant nor old impacts are replayed.
            var seed=state.Events.SingleOrDefault(e=>e.CastId==state.PendingCastId&&e.Kind=="Cast");
            if(seed is not null&&seed.RabbitTarget==_ordinaryRabbitSelection&&seed.PracticeTarget==_ordinaryPracticeSkillSelection&&_activeSkillReceipts.SeedPending(state))
                _adventure.SeedActiveSkillPending(seed,state.Events.Where(e=>e.CastId==seed.CastId).ToArray());
        }
        if((ordinaryOwnAdvance||ordinaryStageAdvance)&&_ordinaryCombatState is {} updatedOwner)
            _ordinaryCombatState=updatedOwner with{PlayerRevision=state.PlayerRevision,PositionRevision=state.PositionRevision,Combat=state};
        if(_rabbitSkillHandoff is {} handoff&&state.PlayerRevision>=handoff.AfterRevision)_rabbitSkillHandoff=null;
        _activeSkillState=state;
        bool recovered=CompleteOrdinarySkillRecovery(state,pending);
        string notice=recovered?"服务器战斗状态已重新同步；请重新选中目标":!state.Enabled?"当前账号没有成熟隔离验证配置":!prepared?"原动作暂不支持此角色："+_adventure.ActiveSkillDiagnostic:
            reply is{Accepted:false}?ActiveSkillNotice(reply.Code):gap?"事件历史已更新，展示已同步服务器状态":CurrentActiveSkillTarget(state)?.Lifecycle=="despawned"?"目标已离场 · 服务端确认":
            CurrentActiveSkillTarget(state)?.Lifecycle=="dead"?"目标已击倒 · 服务端确认":state.PendingCastId.Length>0?"服务器已接受施放":_ordinaryActiveSkill? $"NEW本地教学 · 练习怒气 {state.Gas}/{state.MaxGas} · 目标气血 {CurrentActiveSkillTarget(state)?.Hp}/{CurrentActiveSkillTarget(state)?.MaxHp}":"服务端气血与怒气已同步";
        if(_ordinaryActiveSkill&&reply is {Accepted:false})RefreshActiveSkillFailure(notice);
        else RefreshActiveSkillUi(notice);
        ActiveSkillObservedForQa?.Invoke(state);
    }
    private void RefreshActiveSkillFailure(string message)
    {
        if(!_ordinaryActiveSkill){RefreshActiveSkillUi(message);return;}
        var state=_activeSkillState;var pending=_pendingActiveSkill;
        var rabbit=_ordinaryRabbitSelection;var practice=_ordinaryPracticeSkillSelection;
        var basic=_practiceBasicSelection;bool selected=_ordinaryTargetSelected;
        long epoch=_activeSkillEpoch;uint character=_selected;
        int generation=_cachedBusinessState?.Generation??0;
        string? movement=_adventureMovement?.Session;
        // Persist the admitted rejection before rendering. A later callback may
        // write a newer notice; never write this rejection again after refresh.
        var noticeToken=_ui.WriteOwnedAdventureNotice(message);
        if(!_ordinaryActiveSkill||!_activeSkillOpen||!OrdinaryCombatOwner||epoch!=_activeSkillEpoch||character!=_selected||
            generation!=(_cachedBusinessState?.Generation??0)||movement!=_adventureMovement?.Session||
            !ReferenceEquals(state,_activeSkillState)||!ReferenceEquals(pending,_pendingActiveSkill)||
            rabbit!=_ordinaryRabbitSelection||practice!=_ordinaryPracticeSkillSelection||selected!=_ordinaryTargetSelected||
            !ReferenceEquals(basic,_practiceBasicSelection)||!_ui.OwnsAdventureNotice(noticeToken))return;
        RefreshActiveSkillUi(message);
    }
    private void RefreshActiveSkillUi(string message)
    {
        if(_ordinaryActiveSkill){RefreshOrdinaryCombatCast(message);return;}
        _ui.ShowActiveSkills(_activeSkillState,_activeSkillState is{Saved:false}?"服务器状态尚未保存，等待恢复；暂不可继续施放":message,_pendingActiveSkill is not null,_adventure.ActiveSkillReady);
        ProcessActiveSkillCooldown();
    }
    private void ProcessActiveSkillCooldown()
    {
        if(ProcessOrdinarySkillWait())return;
        if(!_activeSkillOpen)return;
        if(_ordinaryActiveSkill){RefreshOrdinaryCombatCast();return;}
        _ui.UpdateActiveSkillCooldown(_activeSkillCooldown.RemainingMs,CanSendActiveSkill(ActiveSkillOp.Cast));
    }
    private static string ActiveSkillNotice(string code)=>code switch
    {
        "active_new_target_range_policy" or "active_target_out_of_range"=>"请点击地面走近练习目标，再施放武功",
        "active_gas_insufficient"=>"练习怒气不足，无法继续施放",
        "active_cooldown"=>"武功共用冷却中，请稍候再点",
        "active_target_dead"=>"练习目标已击倒，不能继续攻击",
        "active_cast_pending"=>"正在施放，请等待服务器确认",
        "active_movement_active" or "ordinary_combat_movement_active"=>"请先停止行走，再施放武功",
        _=>"服务器拒绝："+code
    };
    private bool ActiveSkillActionMatches(ActionResult result)=>_pendingActiveSkill is{} p&&p.Id==result.RequestId&&p.Opcode==result.RequestOpcode&&ActiveSkillOwnerCurrent(p);
    private void ActiveSkillActionFailure(ActionResult result)
    {if(!IsActiveSkillRequest(result.RequestOpcode)||!ActiveSkillActionMatches(result))return;_pendingActiveSkill=null;RefreshActiveSkillFailure("服务器拒绝："+result.Error);}
}
