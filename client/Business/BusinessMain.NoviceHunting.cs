using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private NoviceHuntingState? _rabbitTrainingState;
    private NoviceHuntingPending? _pendingNoviceHunting;
    private NoviceHuntingCapability? _rabbitTrainingCapability;
    private sealed record NoviceHuntingCapability(long Connection,long Authentication,uint Character,int Generation);
    private long _rabbitTrainingEpoch;
    private bool _rabbitTrainingNeedsRefresh;
    private ulong _rabbitTrainingNextRefreshMs;
    private int _rabbitPressedTarget;
    private NoviceHuntingClickIntent? _rabbitPressedIntent;
    private sealed record NoviceHuntingClickIntent(long Connection,long Authentication,long Epoch,
        uint Character,int Generation,string MovementSession,int Target,int TargetGeneration,
        PracticeTargetRef? PracticeTarget,bool Alive,bool Loot);
    private NoviceHuntingSkillHandoff? _rabbitSkillHandoff;
    private sealed record NoviceHuntingSkillHandoff(long ActiveEpoch,long OrdinaryEpoch,uint Character,int Generation,string MovementSession,long BeforeRevision,long AfterRevision);
    private readonly SourceClickGesture _rabbitTrainingClick=new();
    private sealed record NoviceHuntingPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,
        string MovementSession,long PositionRevision,long Revision,int TargetId,int TargetGeneration,string Session,ulong SentAtMs);
    internal Action<NoviceHuntingReply>? NoviceHuntingObservedForQa {get;set;}
    private static bool IsNoviceHuntingOpcode(ushort op)=>op is NoviceHuntingOp.StateRequest or NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup or OrdinaryPracticeOp.Begin or OrdinaryPracticeOp.ClaimGrant;
    private bool HasNoviceHuntingCapability=>_rabbitTrainingCapability is {} capability && capability.Connection==_connectionGeneration &&
        capability.Authentication==_authenticationGeneration && capability.Character==_selected && capability.Generation==_cachedBusinessState?.Generation;
    private bool CanSendNoviceHunting(ushort op)=>QuanzhouGameplayReady&&_inAdventure && _authenticated && !_leaving && _selected!=0 && _ui.Page=="adventure" &&
        _cachedBusinessState?.CharacterId==_selected && _adventureMovement is {Moving:false,Saved:true} movement &&
        movement.CharacterGeneration==_cachedBusinessState.Generation && _pendingAdventureMovement is null && _pendingNoviceHunting is null &&
        _pendingStarterStory is null && HasNoviceHuntingCapability &&
        (op==NoviceHuntingOp.StateRequest || _pendingActiveSkill is null&&(_activeSkillState is null||_activeSkillState.PendingCastId.Length==0)&&!_ui.ModalOpen && _adventure.IsReady && _rabbitTrainingState is {Adopted:true} s &&
            s.MovementSession==movement.Session && s.PositionRevision==movement.PositionRevision &&
            (_activeSkillState is null||_activeSkillState.RabbitTargets.Count==0||_activeSkillState.PlayerRevision==s.Revision)&&s.Session.Length==64 &&
            s.SessionExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    private void TrackNoviceHuntingRequest(string id,ushort op,Versioned request)
    {
        if(!IsNoviceHuntingOpcode(op))return;
        var m=_adventureMovement!;var attack=request as NoviceHuntingAttackRequest;
        _pendingNoviceHunting=new(id,op,_rabbitTrainingEpoch,_selected,_cachedBusinessState!.Generation,m.Session,m.PositionRevision,
            _rabbitTrainingState?.Revision??0,attack?.TargetId??0,attack?.TargetGeneration??0,attack?.Session??"",Time.GetTicksMsec());
        // Retire the scheduled read only after this exact owner has a real request slot.
        // No post-Send write: a synchronous response or owner change may schedule a newer read.
        if(op==NoviceHuntingOp.StateRequest&&Match(id,op,out var owner)&&owner.Character==_selected&&
            _pendingNoviceHunting is{} tracked&&tracked.Id==id&&NoviceHuntingOwnerCurrent(tracked))
            _rabbitTrainingNeedsRefresh=false;
        TrackPracticeRepeat(id,op);
    }
    private void RetireNoviceHunting()
    {
        _ui?.ResetOrdinaryRabbitMinimap();
        _ui?.ResetOrdinaryPracticeUi();_rabbitRecoveryMovementId="";
        InvalidateNoviceHunting();_rabbitTrainingState=null;_rabbitTrainingCapability=null;_rabbitTrainingNeedsRefresh=false;_rabbitTrainingNextRefreshMs=0;_adventure?.ClearNoviceHunting();
    }
    private void InvalidateNoviceHunting()
    {
        StopPracticeRepeat();
        ClearPracticeBasicSelection();
        _ui?.ObserveOrdinaryRabbitMinimap(null);
        _ui?.ResetOrdinaryPracticeUi();
        _rabbitTrainingEpoch++;_rabbitSkillHandoff=null;
        if(_pendingNoviceHunting is {} p)_pending.Remove(p.Id);
        _pendingNoviceHunting=null;_rabbitPressedTarget=0;_rabbitTrainingClick.Cancel();
        if(HasNoviceHuntingCapability)_rabbitTrainingNeedsRefresh=true;
        if(_rabbitTrainingState is {} s)_rabbitTrainingState=s with {Session="",SessionExpiresUnixMs=0};
        _adventure?.CancelNoviceHuntingAttack();
    }
    private void NoviceHuntingMovementObserved()
    {
        if(_adventureMovement is not {} movement)return;
        if(movement.Moving || _pendingNoviceHunting is {} p && !NoviceHuntingOwnerCurrent(p))InvalidateNoviceHunting();
        if(_rabbitTrainingState is {} s && (s.MovementSession!=movement.Session || s.PositionRevision<movement.PositionRevision))
        {InvalidateNoviceHunting();_rabbitTrainingNeedsRefresh=true;}
    }
    private bool NoviceHuntingOwnerCurrent(NoviceHuntingPending p)=>p.Epoch==_rabbitTrainingEpoch && p.Character==_selected && p.Generation==_cachedBusinessState?.Generation &&
        _adventureMovement is {Moving:false,Saved:true} m && m.Session==p.MovementSession && m.PositionRevision==p.PositionRevision;
    private void RequestNoviceHuntingState()
    {if(Time.GetTicksMsec()>=_rabbitTrainingNextRefreshMs && CanSendNoviceHunting(NoviceHuntingOp.StateRequest)){Send(NoviceHuntingOp.StateRequest,new EmptyRequest());}}
    private void NoviceHuntingStoryObserved(StarterStoryReply story)
    {
        if(story.State is not {NoviceHunting.Adopted:true} state || !_authenticated || state.CharacterId!=_selected || state.Generation!=_cachedBusinessState?.Generation)return;
        // Persist only the already validated capability to request a fresh
        // snapshot. Movement invalidates every attack token independently.
        _rabbitTrainingCapability=new(_connectionGeneration,_authenticationGeneration,state.CharacterId,state.Generation);
        if(_rabbitTrainingState is null || story.State.Revision>_rabbitTrainingState.Revision)_rabbitTrainingNeedsRefresh=true;
    }
    private void AttackNoviceHuntingTarget(int id)
    {
        if(!CanSendNoviceHunting(NoviceHuntingOp.Attack) || _rabbitTrainingState is not {} s)
        {_ui.SetAdventureNotice("请先停止行走，等待小白兔状态同步");return;}
        var target=s.Targets.SingleOrDefault(t=>t.TargetId==id);
        if(target is null || target.Hp==0&&!target.LootAvailable){_ui.SetAdventureNotice("这座小白兔已击倒");return;}
        if(Vec3.Distance(_adventureMovement!.Position,target.Position)>s.AttackRange){_ui.SetAdventureNotice("请点击地面走近小白兔，再点击小白兔攻击");return;}
        Send(target.LootAvailable?NoviceHuntingOp.Pickup:NoviceHuntingOp.Attack,new NoviceHuntingAttackRequest{Version=s.Practice?.Version==2?2:1,Session=s.Session,ExpectedRevision=s.Revision,TargetId=id,TargetGeneration=target.Generation});
    }
    private void HandleNoviceHuntingPacket(Packet packet)
    {
        if(!NoviceHuntingEnvelope.TryReply(packet,out var reply) || !_inAdventure || !_authenticated || _leaving || _ui.Page!="adventure" ||
            _cachedBusinessState is not {} actor || _adventureMovement is not {} movement)return;
        bool changed=packet.Opcode==NoviceHuntingOp.Changed;var pending=_pendingNoviceHunting;
        if(changed)
        {
            // Unsolicited snapshots can update held authority, never acquire it.
            if(_rabbitTrainingState is null || pending is not null)return;
        }
        else if(pending is null || pending.Id!=reply.RequestId || pending.Opcode!=reply.RequestOpcode || !NoviceHuntingOwnerCurrent(pending) ||
            !Match(reply.RequestId,reply.RequestOpcode,out var owner) || owner.Character!=_selected)return;
        if(reply.Recovery is {} recovery)
        {
            if(changed||pending is not {Opcode:NoviceHuntingOp.Attack}||_rabbitTrainingState is not {Adopted:true,DamagePolicyId:NoviceHuntingEnvelope.DamagePolicy} held||
                held.CharacterId!=pending.Character||held.CharacterGeneration!=pending.Generation||held.Revision!=pending.Revision||
                held.MovementSession!=pending.MovementSession||held.Session!=pending.Session||
                !NoviceHuntingEnvelope.RecoveryMatches(recovery,pending.Character,pending.Generation,pending.Revision,pending.TargetId,pending.TargetGeneration,held.Admission279Revision))return;
            _pending.Remove(reply.RequestId);_pendingNoviceHunting=null;
            NoviceHuntingObservedForQa?.Invoke(reply);
            // The existing connection retirement fences every producer and old
            // callback. Never infer HP/EXP/loot or retry this uncertain attack.
            ConnectionLost("普通攻击的保存结果待核对，已断开连接以防继续操作。请在服务端完成冷恢复后重新登录核对；仅重新连接尚未恢复的服务端不能确认结果。");
            return;
        }
        var state=reply.State;bool ownAttackAdvance=false;
        if(state is not null)
        {
            ownAttackAdvance=!changed && reply.Accepted && !reply.WasReplay && pending is {Opcode:NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup or OrdinaryPracticeOp.Begin or OrdinaryPracticeOp.ClaimGrant} &&
                pending.Revision<long.MaxValue && state.Revision==pending.Revision+1 && state.PositionRevision==state.Revision;
            bool committedSkillAdvance=changed&&_activeSkillState is {Saved:true} active&&active.PlayerRevision==state.Revision&&active.PositionRevision==state.PositionRevision&&
                active.MovementSession==state.MovementSession&&state.PositionRevision==movement.PositionRevision+1;
            if(activeRabbitAdmissionMismatch(state))return;
            if(!NoviceHuntingEnvelope.Follows(state,_rabbitTrainingState,_selected,actor.Generation) ||
                state.MovementSession!=movement.Session || !ownAttackAdvance&&!committedSkillAdvance && state.PositionRevision!=movement.PositionRevision || state.Revision<(pending?.Revision??0))return;
            if(!changed && reply.Accepted && !reply.WasReplay && pending!.Opcode==NoviceHuntingOp.Attack && state.Revision<=pending.Revision)return;
        }
        else if(reply.Accepted || changed)return;
        int replayTarget=0;
        if(!changed && reply.Accepted && !reply.WasReplay && pending!.Opcode==NoviceHuntingOp.Attack && state is not null &&
            _rabbitTrainingState?.Targets.SingleOrDefault(t=>t.TargetId==pending.TargetId) is {} before &&
            state.Targets.SingleOrDefault(t=>t.TargetId==pending.TargetId) is {} after && before.Generation==pending.TargetGeneration && after.Generation==before.Generation &&
            before.Hp>0 && before.Hp-after.Hp==(state.DamagePolicyId==NoviceHuntingEnvelope.DamagePolicy||state.Practice?.Version==2?Math.Min(10,before.Hp):10))replayTarget=pending.TargetId;
        if(ownAttackAdvance&&reply.Saved&&state is not null&&pending is not null)
            _rabbitSkillHandoff=new(_activeSkillEpoch,_ordinaryCombatEpoch,state.CharacterId,state.CharacterGeneration,state.MovementSession,pending.Revision,state.Revision);
        if(!changed){_pending.Remove(reply.RequestId);_pendingNoviceHunting=null;}
        if(state is null && !changed && !reply.Accepted)
        {
            // A matched save-barrier rejection retires any attack token. Keep
            // only this identity's previously granted read capability and retry
            // the snapshot after a monotonic delay; never replay attack intent.
            InvalidateNoviceHunting();
            _rabbitTrainingNeedsRefresh=reply.Enabled && HasNoviceHuntingCapability &&
                (!reply.Saved || reply.Code is "starter_existing_save_pending" or "starter_movement_active" or "starter_movement_session_required");
            _rabbitTrainingNextRefreshMs=Time.GetTicksMsec()+1000;
        }
        if(state is not null)
        {
            long publishEpoch=_rabbitTrainingEpoch;var previousHunting=_rabbitTrainingState;uint publishOwner=_selected;
            _rabbitTrainingNextRefreshMs=0;
            if((state.Practice?.Generation??1)!=(_rabbitTrainingState?.Practice?.Generation??1))
            {_rabbitPressedTarget=0;_rabbitTrainingClick.Cancel();CancelOrdinaryTargetGesture();_ordinaryRabbitSelection=null;_ordinaryPracticeSkillSelection=null;_ordinaryTargetSelected=false;_activeSkillReceipts.Clear();_adventure.SetOrdinaryActiveSkillSelection(false);}
            if(publishEpoch!=_rabbitTrainingEpoch||publishOwner!=_selected||!ReferenceEquals(previousHunting,_rabbitTrainingState))return;
            _rabbitTrainingState=state;ObservePracticeBasicSelection(state);
            long minimapEpoch=_rabbitTrainingEpoch;
            _ui.ObserveOrdinaryRabbitMinimap(state);
            if(minimapEpoch!=_rabbitTrainingEpoch || !ReferenceEquals(_rabbitTrainingState,state))return;
            _ui.ObserveOrdinaryPractice(state,false,reply.Accepted?"":NoviceHuntingNotice(reply.Code));
            if(minimapEpoch!=_rabbitTrainingEpoch||!ReferenceEquals(_rabbitTrainingState,state))return;
            if(!WantedEnvelopeProbeOnly)_adventure.ApplyNoviceHunting(state,replayTarget);
            if(minimapEpoch!=_rabbitTrainingEpoch||!ReferenceEquals(_rabbitTrainingState,state))return;
            if(state.Adopted && !_ui.ModalOpen && _starterStoryReply?.State?.Tasks.Any(t=>t.TaskId==279&&t.Accepted&&!t.Completed)==true)_ui.SetAdventureNotice($"收集兔尾 · 已拾取 {state.Targets.Count(t=>t.PickedUp)}/5 · 临时规则：普通攻击最多10，间隔0.7秒；倒地后点击拾取");
        }
        ObservePracticeRepeatReply(reply,pending,changed);
        NoviceHuntingObservedForQa?.Invoke(reply);
        if(!reply.Accepted&&!changed)_ui.SetAdventureNotice(NoviceHuntingNotice(reply.Code));
    }
    private bool activeRabbitAdmissionMismatch(NoviceHuntingState state)=>_activeSkillState is {} active&&!ActiveSkillEnvelope.AgreesWithHunting(active,state);
    private bool ProcessNoviceHunting()
    {
        var transport=_connection;long connection=_connectionGeneration,authentication=_authenticationGeneration,adventure=_adventureEpoch;uint character=_selected;
        bool Current()=>ReferenceEquals(transport,_connection)&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&adventure==_adventureEpoch&&character==_selected;
        if(!ProcessNoviceMovementRecovery()||!Current())return false;
        ulong now=Time.GetTicksMsec();
        if(_pendingNoviceHunting is{} pending&&now>=pending.SentAtMs&&now-pending.SentAtMs>=30000)
        {
            // An unknown mutation result is not a rejection. Retire only the local intent;
            // a fresh read may discover its saved generation, but never resend Begin/Attack.
            InvalidateNoviceHunting();if(!Current())return false;_rabbitTrainingNeedsRefresh=HasNoviceHuntingCapability;
            _rabbitTrainingNextRefreshMs=now+1000;RefreshNoviceMovementAfterUnknown();if(!Current())return false;
            _ui.SetAdventureNotice("兔子请求结果尚未确认，正在重新读取；不会自动重发开始、攻击或补助领取");if(!Current())return false;
        }
        if(_rabbitTrainingState is {Adopted:true} s && s.Session.Length>0 && s.SessionExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())_rabbitTrainingNeedsRefresh=true;
        if(_rabbitTrainingState?.Practice is{Generation:>1,CanBegin:false,Code:"ordinary_practice_round_wait",NextRoundUnixMs:>0} practice&&
            practice.NextRoundUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&Time.GetTicksMsec()>=_rabbitTrainingNextRefreshMs)
        {_rabbitTrainingNeedsRefresh=true;_rabbitTrainingNextRefreshMs=Time.GetTicksMsec();}
        if(_rabbitTrainingNeedsRefresh && _pendingNoviceHunting is null){RequestNoviceHuntingState();if(!Current())return false;_rabbitTrainingNextRefreshMs=Time.GetTicksMsec()+1000;}
        ProcessPracticeRepeat();if(!Current())return false;
        return true;
    }
    private bool NoviceHuntingActionMatches(ActionResult result)=>_pendingNoviceHunting is {} p && p.Id==result.RequestId && p.Opcode==result.RequestOpcode && NoviceHuntingOwnerCurrent(p);
    private void NoviceHuntingActionFailure(ActionResult result)
    {
        if(IsNoviceHuntingOpcode(result.RequestOpcode)&&NoviceHuntingActionMatches(result))
        {InvalidateNoviceHunting();_rabbitTrainingNeedsRefresh=true;_rabbitTrainingNextRefreshMs=Time.GetTicksMsec()+1000;_ui.SetAdventureNotice(NoviceHuntingNotice(result.Error));}
    }
    private static string NoviceHuntingNotice(string code)=>code switch
    {
        "rabbit_save_failed"=>"本次普通攻击未保存，未造成伤害；状态恢复后可重新点击",
        "rabbit_cooldown"=>"出招过快，请稍候再试",
        "rabbit_out_of_range"=>"请点击地面再走近小白兔",
        "rabbit_dead"=>"这座小白兔已击倒",
        "novice_hunting_not_adopted"=>"请先到物品保管人处接受「开启储物箱」",
        "starter_movement_active"=>"请先停止行走，再点击小白兔攻击",
        "novice_hunting_session_stale" or "novice_hunting_session_expired" or "starter_revision_stale"=>"小白兔状态已变化，请稍候再试",
        _=>"攻击尚未完成，请稍后重试"
    };
    private bool NoviceHuntingInput(InputEvent input)
    {
        if(PracticeBasicShortcut(input))return true;
        if(!_inAdventure || _ui.Page!="adventure")return false;
        if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse || !_adventure.IsReady || _ui.ModalOpen || SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))return false;
        if(mouse.Pressed)
        {
            _rabbitPressedTarget=0;_rabbitPressedIntent=null;_rabbitTrainingClick.Cancel();
            if(!_adventure.TryNoviceHuntingTarget(mouse.Position,out int target))return false;
            var snapshot=_rabbitTrainingState;
            var pressedShown=snapshot?.Targets.SingleOrDefault(t=>t.TargetId==target);
            _rabbitPressedIntent=snapshot is not null&&pressedShown is not null?new(
                _connectionGeneration,_authenticationGeneration,_rabbitTrainingEpoch,snapshot.CharacterId,
                snapshot.CharacterGeneration,snapshot.MovementSession,target,pressedShown.Generation,pressedShown.PracticeTarget,
                pressedShown.Hp>0,pressedShown.LootAvailable):null;
            _rabbitPressedTarget=target;_rabbitTrainingClick.Begin(mouse,GetViewport().GetScreenTransform());GetViewport().SetInputAsHandled();return true;
        }
        if(_rabbitPressedTarget==0)return false;
        int pressed=_rabbitPressedTarget;var intent=_rabbitPressedIntent;
        _rabbitPressedTarget=0;_rabbitPressedIntent=null;
        // A held attack click must not become a pickup when an earlier accepted
        // attack kills this same life. HP/position refreshes alone do not retire it.
        bool sameIntent=intent is not null&&intent.Connection==_connectionGeneration&&
            intent.Authentication==_authenticationGeneration&&intent.Epoch==_rabbitTrainingEpoch&&
            intent.Character==_selected&&intent.Generation==_cachedBusinessState?.Generation&&
            _rabbitTrainingState is{} state&&state.CharacterId==intent.Character&&
            state.CharacterGeneration==intent.Generation&&state.MovementSession==intent.MovementSession&&
            _adventureMovement?.Session==intent.MovementSession&&
            state.Targets.SingleOrDefault(t=>t.TargetId==intent.Target) is{} shown&&
            shown.Generation==intent.TargetGeneration&&shown.PracticeTarget==intent.PracticeTarget&&
            (shown.Hp>0)==intent.Alive&&shown.LootAvailable==intent.Loot;
        if(_rabbitTrainingClick.TryRelease(mouse)&&sameIntent&&_adventure.TryNoviceHuntingTarget(mouse.Position,out int released)&&released==pressed)
        {var previous=_pendingNoviceHunting;AttackNoviceHuntingTarget(pressed);ObservePracticeBasicClick(pressed,previous);}
        GetViewport().SetInputAsHandled();return true;
    }
}
