using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private AdventureView _adventure = null!;
    private readonly SourceClickGesture _adventureClick = new();
    private AdventureMovementState? _adventureMovement;
    private AdventureMovementPending? _pendingAdventureMovement;
    private long _adventureEpoch, _adventureSequence;
    private bool _inAdventure, _adventureStopQueued;
    private sealed record AdventureMovementPending(string Id, ushort Opcode, long Epoch, uint Character, int Generation, string Session);
    private ActiveSkillState? _activeSkillState;
    private ActiveSkillPending? _pendingActiveSkill;
    private long _activeSkillEpoch,_activeSkillCursor;
    private bool _activeSkillOpen;
    private int _activeRequestedSkill=35;
    private readonly ActiveSkillCooldown _activeSkillCooldown=new(()=>checked((long)Time.GetTicksMsec()));
    private readonly ActiveSkillEventReceipts _activeSkillReceipts=new();
    private sealed record ActiveSkillPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,string MovementSession,long PositionRevision,long Revision,long Sequence,long Target,int TargetGeneration,int SkillId,OwnedRabbitTargetRef? RabbitTarget=null,ulong Sent=0);
    internal Action<ActiveSkillState>? ActiveSkillObservedForQa {get;set;}
    internal Action<ActiveSkillEvent>? ActiveSkillEventObservedForQa {get;set;}
    private OrdinaryCombatState? _ordinaryCombatState;
    private OrdinaryCombatPending? _pendingOrdinaryCombat;
    private StarterStoryMenu? _ordinaryLessonMenu;
    private int? _ordinaryLessonSkillId;
    private bool _ordinaryCombatFresh,_ordinaryCombatNeedsRefresh;
    private bool _ordinaryActiveSkill,_ordinaryTargetSelected,_ordinaryTargetPressed;
    private OwnedRabbitTargetRef? _ordinaryRabbitSelection,_ordinaryPressedRabbit;
    private bool _ordinaryPressedWasSelected,_ordinaryPointerDown,_ordinaryRepeatedDown;
    private long _ordinaryPressedEpoch,_ordinaryPressedSequence,_ordinaryPressedPlayerRevision,_ordinaryPressedTargetRevision;
    private long _ordinaryCombatEpoch;
    private ulong _ordinaryCombatNextRead;
    private readonly SourceClickGesture _ordinaryTargetClick=new();
    private sealed record OrdinaryCombatPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,string MovementSession,long PositionRevision,long ActorRevision,long PlayerRevision,ulong Sent,int? LessonSkillId);
    internal Action<OrdinaryCombatState>? OrdinaryCombatObservedForQa{get;set;}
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

    private NoviceHuntingState? _rabbitTrainingState;
    private NoviceHuntingPending? _pendingNoviceHunting;
    private NoviceHuntingSkillHandoff? _rabbitSkillHandoff;
    private sealed record NoviceHuntingSkillHandoff(long ActiveEpoch,long OrdinaryEpoch,uint Character,int Generation,string MovementSession,long BeforeRevision,long AfterRevision);
    private sealed record NoviceHuntingPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,
        string MovementSession,long PositionRevision,long Revision,int TargetId,int TargetGeneration,string Session);
    private static bool IsAdventureMovementOpcode(ushort opcode) => opcode is AdventureMovementOp.StateRequest or AdventureMovementOp.Move or AdventureMovementOp.Stop;

    private bool CanSendAdventureMovement(ushort opcode) => LegacyGameplayEnabled && !CombatTestMutationPending && !PathConnectionFaulted && _authenticated && !_leaving && _selected != 0 &&
        _cachedBusinessState?.CharacterId == _selected && AdventureEnvelope.PlayerValid(_cachedBusinessState.Adventure) && _pendingAdventureMovement is null &&
        (opcode == AdventureMovementOp.StateRequest || _pendingQuest283 is not { Opcode: Quest283Op.Commit } && AdventureGameplayReady && _inAdventure && _adventureMovement is { } movement &&
            movement.CharacterGeneration == _cachedBusinessState.Generation && (opcode == AdventureMovementOp.Stop || movement.Saved));
    private void TrackAdventureMovementRequest(string id, ushort opcode)
    {
        if (!IsAdventureMovementOpcode(opcode)) return;
        if (opcode == AdventureMovementOp.Move) { InvalidateOrdinaryCombat(); CloseStarterStory(); InvalidateStarterTraining(); InvalidateNoviceHunting(); CloseActiveSkills(); }
        _pendingAdventureMovement = new(id, opcode, _adventureEpoch, _selected, _cachedBusinessState!.Generation, _adventureMovement?.Session ?? "");
    }
    private void StopAdventureMovement()
    {
        if (!LegacyGameplayEnabled) return;
        CancelCombatTestClickAttack("explicit_movement_stop");
        CancelCombatTestNpc();
        CancelFactionTravelNavigation();
        CancelNpcApproach();
        if (TryPathStop()) return;
        if (!_inAdventure || _adventureMovement is null) return;
        if (_pendingAdventureMovement is not null) { _adventureStopQueued = true; return; }
        if (!CanSendAdventureMovement(AdventureMovementOp.Stop) || _adventureSequence >= long.MaxValue - 1) return;
        _adventureStopQueued = false; var state = _adventureMovement;
        Send(AdventureMovementOp.Stop, new AdventureStopRequest
        {
            CharacterId = _selected, CharacterGeneration = state.CharacterGeneration, Session = state.Session,
            PolicyId = state.PolicyId, PolicyVersion = state.PolicyVersion, Sequence = ++_adventureSequence
        });
    }
    private void HandleAdventureMovementPacket(Packet packet)
    {
        if (!LegacyGameplayEnabled) return;
        if (TravelGeometrySuppressed || !AdventureEnvelope.TryMovement(packet, out var reply) || !_authenticated || _leaving || _selected == 0 ||
            _cachedBusinessState is not { } actor || actor.CharacterId != _selected || !AdventureEnvelope.PlayerValid(actor.Adventure)) return;
        bool changed = packet.Opcode == AdventureMovementOp.Changed;
        if (changed)
        {
            if (!_inAdventure || reply.RequestId.Length != 0 || reply.RequestOpcode != AdventureMovementOp.Changed ||
                _adventureMovement is null || reply.State is null || reply.State.Session != _adventureMovement.Session) return;
        }
        else
        {
            if (_pendingAdventureMovement is not { } pending || pending.Id != reply.RequestId || pending.Opcode != reply.RequestOpcode ||
                pending.Epoch != _adventureEpoch || pending.Character != _selected || pending.Generation != actor.Generation ||
                !Match(reply.RequestId, reply.RequestOpcode, out var owner) || owner.Character != _selected) return;
            if (pending.Session.Length != 0 && reply.State is { } next && next.Session != pending.Session) return;
        }
        if (reply.State is { } state)
        {
            if (state.CharacterId != _selected || state.CharacterGeneration != actor.Generation || state.GsMap != actor.GsMap) return;
            if (_adventureMovement is { } prior && (!AdventureMapProfiles.Same(state, prior) || state.Session != prior.Session || state.PositionRevision < prior.PositionRevision ||
                state.LastSequence < prior.LastSequence || state.PositionRevision == prior.PositionRevision && state.Position != prior.Position)) return;
        }
        else if (reply.Accepted || changed) return;
        if (!changed) { _pending.Remove(reply.RequestId); _pendingAdventureMovement = null; }
        if (!reply.Accepted) CancelCombatTestClickAttack("matched_movement_rejected");
        if (reply.State is null)
        {
            if (_inAdventure) _ui.SetAdventureNotice("行走状态未取得：" + reply.Code);
            return;
        }
        _adventureMovement = reply.State; _adventureSequence = Math.Max(_adventureSequence, reply.State.LastSequence);
        if (!_inAdventure)
        {
            RetireWanted(); RetireTraining(); _station.Clear(false); _stationClick.Cancel();
            OrdinaryGrowthActorObserved(actor);
            _inAdventure = true; _ui.ShowAdventureWorld(actor); RequestAdventureWorld();
            RequestFactionTravelState();
        }
        _ui.UpdateAdventureWorld(actor, reply.State);
        StarterStoryMovementObserved(); Quest283MovementObserved();
        StarterTrainingMovementObserved(); NoviceHuntingMovementObserved(); OrdinaryCombatMovementObserved();
        if (!WantedEnvelopeProbeOnly) _adventure.Apply(actor, reply.State, _authenticationGeneration, _travelState?.MapEpoch ?? "");
        if (!reply.Accepted) { CancelNpcApproach(); _ui.SetAdventureNotice("行走请求未完成：" + reply.Code); }
        else if (reply.State.Code.Length > 0) _ui.SetAdventureNotice("行走已停止：" + reply.State.Code);
        if (_adventureStopQueued && _pendingAdventureMovement is null) StopAdventureMovement();
    }
    private static bool IsActiveSkillRequest(ushort op)=>op is ActiveSkillOp.StateRequest or ActiveSkillOp.Cast;
    private void CloseActiveSkills()
    {
        RetireOrdinarySkillWait();
        _activeSkillEpoch++;_activeSkillOpen=false;_ordinaryActiveSkill=false;_ordinaryTargetSelected=false;_ordinaryRabbitSelection=null;CancelOrdinaryTargetGesture();
        if(_pendingActiveSkill is{} p)_pending.Remove(p.Id);
        _pendingActiveSkill=null;_activeSkillState=null;_activeSkillCursor=0;_activeSkillReceipts.Clear();_activeSkillCooldown.Clear();
        _adventure?.ClearActiveSkill();_ui?.CloseActiveSkills();
        _ui?.UpdateOrdinaryCombatCast(null,0,false,false,"等待服务器战斗状态重新同步");
    }
    private bool CanSendActiveSkill(ushort op)=>OrdinarySkillRecoveryAllowsActive(op)&&QuanzhouGameplayReady&&_activeSkillOpen&&_inAdventure&&_authenticated&&!_leaving&&_selected!=0&&_ui.Page=="adventure"&&
        _cachedBusinessState?.CharacterId==_selected&&_adventureMovement is{Moving:false,Saved:true} m&&m.CharacterGeneration==_cachedBusinessState.Generation&&
        _pendingAdventureMovement is null&&_pendingActiveSkill is null&&_adventure.IsReady&&(!_ordinaryActiveSkill||!OrdinaryCombatDeathBlocked)&&
        (op==ActiveSkillOp.StateRequest?(!_ordinaryActiveSkill||HasOrdinaryCombatOwnership):
            _activeSkillState is{Enabled:true,Saved:true,Hp:>0} s&&CurrentActiveSkillTarget(s) is {Lifecycle:"alive"}&&s.PendingCastId.Length==0&&_adventure.ActiveSkillReady&&_activeSkillCooldown.Ready&&
            (_ordinaryActiveSkill?OrdinaryActiveSkillCurrent(s)&&_ordinaryTargetSelected&&s.Gas>=1&&!_ui.ModalOpen&&_pendingNoviceHunting is null&&_pendingStarterStory is null:s.IsolatedQaProfile));
    private void CastActiveSkill(int skillId)
    {
        if (_combatTestMode) return; // Retired ordinary HUD listeners cannot issue a test-world cast.
        if(!CanSendActiveSkill(ActiveSkillOp.Cast)||_activeSkillState is not{} s||!ActiveSkillEnvelope.Owns(s,skillId)||CurrentActiveSkillTarget(s) is not{} t)return;
        _activeRequestedSkill=skillId;
        Send(ActiveSkillOp.Cast,new ActiveSkillCastRequest{RabbitTarget=t.RabbitTarget,MovementSession=_ordinaryActiveSkill?s.MovementSession:null,PositionRevision=_ordinaryActiveSkill?s.PositionRevision:0,CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,TargetId=t.EntityId,TargetGeneration=t.Generation,TargetRevision=t.Revision,SkillId=skillId,SkillLevel=skillId==36?1:s.SkillLevel});
    }
    private void TrackActiveSkillRequest(string id,ushort opcode)
    {
        if(!IsActiveSkillRequest(opcode))return;
        _pendingActiveSkill=new(id,opcode,_activeSkillEpoch,_selected,_cachedBusinessState!.Generation,_adventureMovement!.Session,_adventureMovement.PositionRevision,_activeSkillState?.Revision??0,_activeSkillState?.NextCastSequence??0,_activeSkillState is {} s?CurrentActiveSkillTarget(s)?.EntityId??0:0,_activeSkillState is {} g?CurrentActiveSkillTarget(g)?.Generation??0:0,_activeRequestedSkill,_ordinaryRabbitSelection,OrdinarySkillNow);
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
            if(state is null||ActiveSkillEnvelope.TargetFor(state,pending!.RabbitTarget) is not{} t||state.NextCastSequence<=pending!.Sequence||t.EntityId!=pending.Target||t.Generation!=pending.TargetGeneration||t.RabbitTarget!=pending.RabbitTarget||!reply.WasReplay&&state.Revision<=pending.Revision)return;
            if(!reply.WasReplay&&(reply.Events.Count!=1||reply.Events[0].Kind!="Cast"||reply.Events[0].RootSkillId!=pending.SkillId||reply.Events[0].CastId!=$"{pending.SkillId}-{_selected}-{actor.Generation}-{pending.Sequence}"||!state.Events.Contains(reply.Events[0])))return;
        }
        if(state is not null&&!_activeSkillCooldown.Observe(state))return;
        if(!changed){_pending.Remove(pending!.Id);_pendingActiveSkill=null;}
        if(state is null){RefreshActiveSkillUi("服务器拒绝："+reply?.Code);return;}
        if(_ordinaryActiveSkill&&ObserveOrdinaryCombatSkillLife(state)){ActiveSkillObservedForQa?.Invoke(state);return;}
        bool baseline=_activeSkillState is null;
        var fresh=state.Events.Where(e=>e.EventId>_activeSkillCursor).ToArray();
        bool gap=!baseline&&state.LastEventId>_activeSkillCursor&&(fresh.Length==0||fresh[0].EventId!=_activeSkillCursor+1||fresh[^1].EventId!=state.LastEventId||fresh.Zip(fresh.Skip(1),(a,b)=>b.EventId==a.EventId+1).Any(x=>!x));
        if(baseline&&state.PendingCastId.Length>0)
            _ordinaryRabbitSelection=state.Events.Single(e=>e.CastId==state.PendingCastId&&e.Kind=="Cast").RabbitTarget;
        bool prepared=state.Enabled&&_adventure.PrepareActiveSkill(state,_ordinaryRabbitSelection);
        if(baseline||gap||reply?.WasReplay==true)
        {
            // Retained server history reconciles HP/lifecycle only, never replays a historical cast.
            if(gap||reply?.WasReplay==true){_adventure.ClearActiveSkill();prepared=_adventure.PrepareActiveSkill(state,_ordinaryRabbitSelection);_activeSkillReceipts.Clear();}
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
        else if(state.Saved||_ordinaryRabbitSelection is null)
        {
            int runningHp=CurrentActiveSkillTarget(_activeSkillState!)?.Hp??CurrentActiveSkillTarget(state)?.Hp??0;
            foreach(var e in fresh)
            {
                // One selected presentation, but one global server event cursor. Events
                // for another typed target are history and never become visual effects.
                if(e.RabbitTarget!=_ordinaryRabbitSelection){_activeSkillCursor=e.EventId;continue;}
                bool liveCast=e.Kind=="Cast"&&reply is{Accepted:true,WasReplay:false}&&reply.Events.Contains(e)&&e.CasterId==_selected&&e.CasterGeneration==actor.Generation;
                bool admitted=_activeSkillReceipts.TryAdmit(e,ref runningHp,liveCast);
                if(admitted&&prepared)
                {
                    if(!_adventure.ApplyActiveSkillEvent(e))GD.PrintErr("ACTIVE_SKILL_PRESENTATION_REJECTED "+e.EventId+" "+_adventure.ActiveSkillDiagnostic);
                    else
                    {
                        ActiveSkillEventObservedForQa?.Invoke(e);
                        if(_ordinaryActiveSkill&&e.Kind is "Damage" or "Miss" or "Interrupted" or "Death")
                            _ui.SetAdventureNotice(e.Kind switch{"Damage"=>$"{ActiveSkillEnvelope.SkillName(e.RootSkillId)}命中 · 伤害 {e.Damage} · 目标气血 {e.HpAfter}","Miss"=>$"{ActiveSkillEnvelope.SkillName(e.RootSkillId)}未命中 · 服务端确认","Interrupted"=>"施放已中断 · 服务端确认",_=>e.RabbitTarget is not null?"小白兔已击倒 · 点击倒地小白兔查看拾取":"练习目标已击倒 · 无掉落"});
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
            if(seed is not null&&seed.RabbitTarget==_ordinaryRabbitSelection&&_activeSkillReceipts.SeedPending(state))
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
        RefreshActiveSkillUi(notice);
        if(_ordinaryActiveSkill&&reply is {Accepted:false})_ui.SetAdventureNotice(notice);
        ActiveSkillObservedForQa?.Invoke(state);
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
    private static bool IsOrdinaryCombatRequest(ushort op)=>op is OrdinaryCombatOp.StateRequest or OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn;
    private bool OrdinaryCombatOwner=>_inAdventure&&_authenticated&&!_leaving&&_selected!=0&&_ui.Page=="adventure"&&_cachedBusinessState?.CharacterId==_selected;
    private bool HasOrdinaryCombatOwnership=>OrdinaryCombatOwner&&_ordinaryCombatFresh&&OrdinaryCombatEnvelope.Owned(_ordinaryCombatState)&&
        _ordinaryCombatState!.CharacterId==_selected&&_ordinaryCombatState.Generation==_cachedBusinessState?.Generation&&
        _adventureMovement is {Moving:false,Saved:true} m&&m.Session==_ordinaryCombatState.MovementSession&&m.PositionRevision==_ordinaryCombatState.PositionRevision;
    private bool CanSendOrdinaryCombat(ushort op)=>!_combatTestMode&&OrdinarySkillRecoveryAllowsCombat(op)&&QuanzhouGameplayReady&&OrdinaryCombatOwner&&!OrdinaryCombatDeathBlocked&&_pendingOrdinaryCombat is null&&_pendingAdventureMovement is null&&
        _adventureMovement is {Moving:false,Saved:true} m&&m.CharacterGeneration==_cachedBusinessState!.Generation&&
        (op!=OrdinaryCombatOp.Learn||_ordinaryCombatFresh&&_ordinaryCombatState is {Enabled:true,Saved:true,CanLearn:true} s&&
            _ordinaryLessonMenu is {} menu&&CurrentStarterMenuMatches(menu)&&s.MovementSession==m.Session&&s.PositionRevision==m.PositionRevision&&
            s.OfferedSkillId==_ordinaryLessonSkillId&&s.ContactExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&OrdinaryCombatEnvelope.Token(s.LearningToken));
    private void TrackOrdinaryCombatRequest(string id,ushort opcode)
    {
        if(!IsOrdinaryCombatRequest(opcode))return;
        var m=_adventureMovement!;
        _pendingOrdinaryCombat=new(id,opcode,_ordinaryCombatEpoch,_selected,_cachedBusinessState!.Generation,m.Session,m.PositionRevision,
            _ordinaryCombatState?.ActorRevision??0,_ordinaryCombatState?.PlayerRevision??0,Time.GetTicksMsec(),_ordinaryLessonSkillId);
        TrackOrdinarySkillRecoveryCombat(id,opcode);
        if(opcode is OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn)RefreshOrdinaryCombatLesson("等待服务器确认…");
    }
    private void InvalidateOrdinaryCombat()
    {
        _ordinaryCombatEpoch++;
        if(_pendingOrdinaryCombat is {} p)_pending.Remove(p.Id);
        _pendingOrdinaryCombat=null;_ordinaryLessonMenu=null;_ordinaryLessonSkillId=null;_ordinaryCombatFresh=false;_ordinaryTargetSelected=false;_ordinaryRabbitSelection=null;CancelOrdinaryTargetGesture();
        if(_ordinaryActiveSkill)CloseActiveSkills();
        if(_ordinaryCombatState?.Enabled==true)_ordinaryCombatNeedsRefresh=true;
        _ui?.ObserveOrdinaryCombat(null);
    }
    private void OrdinaryCombatMovementObserved()
    {
        if(!OrdinaryCombatOwner||_adventureMovement is not {} m)return;
        if(ObserveOrdinaryCombatWorldLife())return;
        if(_ordinarySkillRecovery is {} recovery&&OrdinarySkillRecoveryCurrent(recovery))
        {
            // The old combat owner intentionally trails the new world barrier.
            // Repeated same-owner worlds must not invalidate the recovery's read
            // IDs or restart its total deadline. Real movement still has to pass
            // existing stopped/saved/revision gates; it cannot buy another read.
            if(!m.Moving&&m.Saved&&_ordinaryCombatNeedsRefresh)RequestOrdinaryCombatState();
            return;
        }
        bool stale=m.Moving||!m.Saved||_ordinaryCombatState is {} s&&(s.MovementSession!=m.Session||s.PositionRevision<m.PositionRevision);
        if(stale&&(_ordinaryCombatFresh||_pendingOrdinaryCombat is not null))InvalidateOrdinaryCombat();
        if(!m.Moving&&m.Saved&&_ordinaryCombatNeedsRefresh)RequestOrdinaryCombatState();
    }
    private void RequestOrdinaryCombatState()
    {
        if(Time.GetTicksMsec()<_ordinaryCombatNextRead||!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest))return;
        _ordinaryCombatNeedsRefresh=false;Send(OrdinaryCombatOp.StateRequest,new EmptyRequest());
    }
    private void EnsureOrdinaryActiveSkill()
    {
        if(OrdinaryCombatDeathBlocked||!HasOrdinaryCombatOwnership||_pendingActiveSkill is not null||_activeSkillState is not null||!_adventure.IsReady)return;
        _activeSkillOpen=true;_ordinaryActiveSkill=true;
        Send(ActiveSkillOp.StateRequest,new EmptyRequest());
    }
    private ActiveSkillTarget? CurrentActiveSkillTarget(ActiveSkillState s)=>ActiveSkillEnvelope.TargetFor(s,_ordinaryRabbitSelection);
    private bool CanObserveOrdinaryActiveAdvance(ActiveSkillState state)=>_ordinaryCombatState is {} owned&&_activeSkillState is {} old&&
        _adventureMovement is {Moving:false,Saved:true} movement&&state.Saved&&state.MovementSession==movement.Session&&
        state.CasterPosition==movement.Position&&state.PlayerRevision==owned.PlayerRevision+1&&state.PositionRevision==owned.PositionRevision+1&&
        state.Revision==old.Revision+1&&state.LastEventId>old.LastEventId&&state.Events.Any(e=>e.EventId>old.LastEventId&&
            (old.PendingCastId.Length>0&&e.CastId==old.PendingCastId||e.Kind=="FetterExpired"&&e.RabbitTarget is not null)&&e.PlayerRevision==state.PlayerRevision);
    private bool CanObserveOrdinaryRabbitProjectionAdvance(ActiveSkillState state)=>_ordinaryCombatState is {} owned&&_activeSkillState is {} old&&
        _adventureMovement is {Moving:false,Saved:true} movement&&state.Saved&&state.MovementSession==movement.Session&&state.CasterPosition==movement.Position&&
        state.PlayerRevision==owned.PlayerRevision+1&&state.PositionRevision==owned.PositionRevision+1&&state.Revision==old.Revision&&
        state.LastEventId==old.LastEventId&&state.RabbitTargets.Count>0&&
        (_pendingNoviceHunting is {Opcode:NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup} pending&&NoviceHuntingOwnerCurrent(pending)||
         _rabbitSkillHandoff is {} acknowledged&&acknowledged.ActiveEpoch==_activeSkillEpoch&&acknowledged.OrdinaryEpoch==_ordinaryCombatEpoch&&
         acknowledged.Character==state.CharacterId&&acknowledged.Generation==state.Generation&&acknowledged.MovementSession==state.MovementSession&&
         acknowledged.BeforeRevision==old.PlayerRevision&&acknowledged.AfterRevision==state.PlayerRevision);
    private bool OrdinaryActiveSkillCurrent(ActiveSkillState s,bool ownAdvance=false)=>HasOrdinaryCombatOwnership&&ActiveSkillEnvelope.Ordinary(s)&&
        _ordinaryCombatState is {} owned&&s.MovementSession==owned.MovementSession&&(ownAdvance||s.PositionRevision==owned.PositionRevision)&&s.PlayerRevision>=owned.PlayerRevision;
    private void RefreshOrdinaryCombatCast(string notice="")
    {
        var s=_activeSkillState;
        var target=s is null?null:CurrentActiveSkillTarget(s);
        if(target?.Lifecycle!="alive"||s?.Hp<=0)_ordinaryTargetSelected=false;
        _adventure.SetOrdinaryActiveSkillSelection(_ordinaryTargetSelected);
        long remaining=_activeSkillCooldown.RemainingMs;
        bool canCast=CanSendActiveSkill(ActiveSkillOp.Cast);
        string feedback=OrdinaryCombatCastFeedback(35,s,target,remaining,canCast);
        string jiayeFeedback=OrdinaryCombatCastFeedback(36,s,target,remaining,canCast);
        if(notice.Length>0&&notice!=feedback)feedback+="\n"+notice;
        if(notice.Length>0&&notice!=jiayeFeedback)jiayeFeedback+="\n"+notice;
        _ui.UpdateOrdinaryCombatCastFeedback(s,remaining,_ordinaryTargetSelected,canCast,feedback,jiayeFeedback,target);
    }
    private void CancelOrdinaryTargetGesture()
    {_ordinaryTargetPressed=false;_ordinaryPressedRabbit=null;_ordinaryPressedWasSelected=false;_ordinaryTargetClick.Cancel();}
    private sealed record Pending(ushort Opcode, long Connection, long Authentication, uint Character);
    private bool Match(string id, ushort opcode, out Pending pending)
    {
        if (_pending.TryGetValue(id, out var found) && found.Opcode == opcode && found.Connection == _connectionGeneration && found.Authentication == _authenticationGeneration)
        { pending = found; return true; }
        pending = null!; return false;
    }
    private bool OrdinarySkillRecoveryCurrent(OrdinarySkillRecovery r)=>OrdinaryCombatOwner&&
        r.Connection==_connectionGeneration&&r.Authentication==_authenticationGeneration&&r.AdventureEpoch==_adventureEpoch&&
        r.ActiveEpoch==_activeSkillEpoch&&r.OrdinaryEpoch==_ordinaryCombatEpoch&&r.Character==_selected&&
        r.Generation==_cachedBusinessState?.Generation&&_adventureMovement is {} m&&r.Session==m.Session&&
        r.GsMap==m.GsMap&&r.ClientMap==m.ClientMap&&r.MapEpoch==(_travelState?.MapEpoch??"");
    private void RetireOrdinarySkillWait(){_ordinarySkillRecovery=null;_ordinarySkillRetired=null;}
    private bool OrdinarySkillRecoveryAllowsCombat(ushort opcode)=>_ordinarySkillRecovery is not {} r||
        OrdinarySkillRecoveryCurrent(r)&&r.Stage==OrdinarySkillRecoveryStage.Ordinary&&r.OrdinaryId is null&&opcode==OrdinaryCombatOp.StateRequest;
    private bool OrdinarySkillRecoveryAllowsActive(ushort opcode)=>_ordinarySkillRecovery is not {} r||
        OrdinarySkillRecoveryCurrent(r)&&r.Stage==OrdinarySkillRecoveryStage.Active&&r.ActiveId is null&&opcode==ActiveSkillOp.StateRequest;
    private string OrdinarySkillRecoveryNotice=>_ordinarySkillRecovery?.Retired.Opcode==ActiveSkillOp.Cast?
        "施放结果未确认，正在重新读取服务器状态；不会自动重复施放":"战斗状态回复未取得，正在重新读取服务器状态";

    private void TrackOrdinarySkillRecoveryCombat(string id,ushort opcode)
    {
        if(_ordinarySkillRecovery is {Stage:OrdinarySkillRecoveryStage.Ordinary,OrdinaryId:null} r&&opcode==OrdinaryCombatOp.StateRequest)
            _ordinarySkillRecovery=r with{OrdinaryId=id};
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

}
