using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private StarterTrainingState? _starterTrainingState;
    private StarterTrainingPending? _pendingStarterTraining;
    private StarterTrainingCapability? _starterTrainingCapability;
    private sealed record StarterTrainingCapability(long Connection,long Authentication,uint Character,int Generation);
    private long _starterTrainingEpoch;
    private bool _starterTrainingNeedsRefresh;
    private ulong _starterTrainingNextRefreshMs;
    private int _starterPressedTarget;
    private readonly SourceClickGesture _starterTrainingClick=new();
    private sealed record StarterTrainingPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,
        string MovementSession,long PositionRevision,long Revision,int TargetId,int TargetGeneration,string Session);
    internal Action<StarterTrainingReply>? StarterTrainingObservedForQa {get;set;}
    private static bool IsStarterTrainingOpcode(ushort op)=>op is StarterTrainingOp.StateRequest or StarterTrainingOp.Attack;
    private bool HasStarterTrainingCapability=>_starterTrainingCapability is {} capability && capability.Connection==_connectionGeneration &&
        capability.Authentication==_authenticationGeneration && capability.Character==_selected && capability.Generation==_cachedBusinessState?.Generation;
    private bool CanSendStarterTraining(ushort op)=>QuanzhouGameplayReady&&_inAdventure && _authenticated && !_leaving && _selected!=0 && _ui.Page=="adventure" &&
        _cachedBusinessState?.CharacterId==_selected && _adventureMovement is {Moving:false,Saved:true} movement &&
        movement.CharacterGeneration==_cachedBusinessState.Generation && _pendingAdventureMovement is null && _pendingStarterTraining is null && _pendingNoviceHunting is null &&
        _pendingStarterStory is null && HasStarterTrainingCapability &&
        (op==StarterTrainingOp.StateRequest || !_ui.ModalOpen && _adventure.IsReady && _starterTrainingState is {QuestAccepted:true} s &&
            s.MovementSession==movement.Session && s.PositionRevision==movement.PositionRevision && s.Session.Length==64 &&
            s.SessionExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    private void TrackStarterTrainingRequest(string id,ushort op,Versioned request)
    {
        if(!IsStarterTrainingOpcode(op))return;
        var m=_adventureMovement!;var attack=request as StarterTrainingAttackRequest;
        _pendingStarterTraining=new(id,op,_starterTrainingEpoch,_selected,_cachedBusinessState!.Generation,m.Session,m.PositionRevision,
            _starterTrainingState?.Revision??0,attack?.TargetId??0,attack?.TargetGeneration??0,attack?.Session??"");
        // Consume the scheduled read only once this exact owner has a real request slot.
        if(op==StarterTrainingOp.StateRequest&&Match(id,op,out var owner)&&owner.Character==_selected&&
            _pendingStarterTraining is{} tracked&&tracked.Id==id&&StarterTrainingOwnerCurrent(tracked))
            _starterTrainingNeedsRefresh=false;
    }
    private void RetireStarterTraining()
    {
        InvalidateStarterTraining();_starterTrainingState=null;_starterTrainingCapability=null;_starterTrainingNeedsRefresh=false;_starterTrainingNextRefreshMs=0;_adventure?.ClearStarterTraining();
    }
    private void InvalidateStarterTraining()
    {
        _starterTrainingEpoch++;
        if(_pendingStarterTraining is {} p)_pending.Remove(p.Id);
        _pendingStarterTraining=null;_starterPressedTarget=0;_starterTrainingClick.Cancel();
        if(HasStarterTrainingCapability)_starterTrainingNeedsRefresh=true;
        if(_starterTrainingState is {} s)_starterTrainingState=s with {Session="",SessionExpiresUnixMs=0};
        _adventure?.CancelStarterTrainingAttack();
    }
    private void StarterTrainingMovementObserved()
    {
        if(_adventureMovement is not {} movement)return;
        if(movement.Moving || _pendingStarterTraining is {} p && !StarterTrainingOwnerCurrent(p))InvalidateStarterTraining();
        if(_starterTrainingState is {} s && (s.MovementSession!=movement.Session || s.PositionRevision<movement.PositionRevision))
        {InvalidateStarterTraining();_starterTrainingNeedsRefresh=true;}
    }
    private bool StarterTrainingOwnerCurrent(StarterTrainingPending p)=>p.Epoch==_starterTrainingEpoch && p.Character==_selected && p.Generation==_cachedBusinessState?.Generation &&
        _adventureMovement is {Moving:false,Saved:true} m && m.Session==p.MovementSession && m.PositionRevision==p.PositionRevision;
    private void RequestStarterTrainingState()
    {
        ulong now=Time.GetTicksMsec();
        if(now<_starterTrainingNextRefreshMs||!CanSendStarterTraining(StarterTrainingOp.StateRequest))return;
        // Bound refused admission attempts too; do not write an old timer after Send callbacks.
        _starterTrainingNextRefreshMs=now+1000;
        Send(StarterTrainingOp.StateRequest,new EmptyRequest());
    }
    private void StarterTrainingStoryObserved(StarterStoryReply story)
    {
        if(story.State is not {StarterTraining.Adopted:true} state || !_authenticated || state.CharacterId!=_selected || state.Generation!=_cachedBusinessState?.Generation)return;
        // Persist only the already validated capability to request a fresh
        // snapshot. Movement invalidates every attack token independently.
        _starterTrainingCapability=new(_connectionGeneration,_authenticationGeneration,state.CharacterId,state.Generation);
        if(_starterTrainingState is null || story.State.Revision>_starterTrainingState.Revision)_starterTrainingNeedsRefresh=true;
    }
    private void AttackStarterTrainingTarget(int id)
    {
        if(!CanSendStarterTraining(StarterTrainingOp.Attack) || _starterTrainingState is not {} s)
        {_ui.SetAdventureNotice("请先停止行走，等待木桩状态同步");return;}
        var target=s.Targets.SingleOrDefault(t=>t.TargetId==id);
        if(target is null || target.Hp==0){_ui.SetAdventureNotice("这座木桩已击倒");return;}
        if(Vec3.Distance(_adventureMovement!.Position,target.Position)>s.AttackRange){_ui.SetAdventureNotice("请点击地面走近木桩，再点击木桩攻击");return;}
        Send(StarterTrainingOp.Attack,new StarterTrainingAttackRequest{Session=s.Session,ExpectedRevision=s.Revision,TargetId=id,TargetGeneration=target.Generation});
    }
    private void HandleStarterTrainingPacket(Packet packet)
    {
        if(!StarterTrainingEnvelope.TryReply(packet,out var reply) || !_inAdventure || !_authenticated || _leaving || _ui.Page!="adventure" ||
            _cachedBusinessState is not {} actor || _adventureMovement is not {} movement)return;
        bool changed=packet.Opcode==StarterTrainingOp.Changed;var pending=_pendingStarterTraining;
        if(changed)
        {
            // Unsolicited snapshots can update held authority, never acquire it.
            if(_starterTrainingState is null || pending is not null)return;
        }
        else if(pending is null || pending.Id!=reply.RequestId || pending.Opcode!=reply.RequestOpcode || !StarterTrainingOwnerCurrent(pending) ||
            !Match(reply.RequestId,reply.RequestOpcode,out var owner) || owner.Character!=_selected)return;
        var state=reply.State;
        if(state is not null)
        {
            bool ownAttackAdvance=!changed && reply.Accepted && !reply.WasReplay && pending is {Opcode:StarterTrainingOp.Attack} &&
                pending.Revision<long.MaxValue && state.Revision==pending.Revision+1 && state.PositionRevision==state.Revision;
            if(!StarterTrainingEnvelope.Follows(state,_starterTrainingState,_selected,actor.Generation) ||
                state.MovementSession!=movement.Session || !ownAttackAdvance && state.PositionRevision!=movement.PositionRevision || state.Revision<(pending?.Revision??0))return;
            if(!changed && reply.Accepted && !reply.WasReplay && pending!.Opcode==StarterTrainingOp.Attack && state.Revision<=pending.Revision)return;
        }
        else if(reply.Accepted || changed)return;
        int replayTarget=0;
        if(!changed && reply.Accepted && !reply.WasReplay && pending!.Opcode==StarterTrainingOp.Attack && state is not null &&
            _starterTrainingState?.Targets.SingleOrDefault(t=>t.TargetId==pending.TargetId) is {} before &&
            state.Targets.SingleOrDefault(t=>t.TargetId==pending.TargetId) is {} after && before.Generation==pending.TargetGeneration && after.Generation==before.Generation &&
            before.Hp>0 && before.Hp-after.Hp==10)replayTarget=pending.TargetId;
        if(!changed){_pending.Remove(reply.RequestId);_pendingStarterTraining=null;}
        if(state is null && !changed && !reply.Accepted)
        {
            // A matched save-barrier rejection retires any attack token. Keep
            // only this identity's previously granted read capability and retry
            // the snapshot after a monotonic delay; never replay attack intent.
            InvalidateStarterTraining();
            _starterTrainingNeedsRefresh=reply.Enabled && HasStarterTrainingCapability &&
                (!reply.Saved || reply.Code is "starter_existing_save_pending" or "starter_movement_active" or "starter_movement_session_required");
            _starterTrainingNextRefreshMs=Time.GetTicksMsec()+1000;
        }
        if(state is not null)
        {
            _starterTrainingNextRefreshMs=0;
            _starterTrainingState=state;
            if(!WantedEnvelopeProbeOnly)_adventure.ApplyStarterTraining(state,replayTarget);
            if(state.QuestAccepted)_ui.SetAdventureNotice($"牛刀小试 · 击倒木桩 {state.KillCount}/3 · "+(state.TriggerCompleted?"返回武师处完成任务":"临时练习：每击10伤害，间隔0.7秒"));
        }
        StarterTrainingObservedForQa?.Invoke(reply);
        if(!reply.Accepted&&!changed)_ui.SetAdventureNotice(StarterTrainingNotice(reply.Code));
    }
    private void ProcessStarterTraining()
    {
        if(_starterTrainingState is {QuestAccepted:true} s && s.Session.Length>0 && s.SessionExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())_starterTrainingNeedsRefresh=true;
        if(_starterTrainingNeedsRefresh && _pendingStarterTraining is null && _pendingNoviceHunting is null)RequestStarterTrainingState();
    }
    private bool StarterTrainingActionMatches(ActionResult result)=>_pendingStarterTraining is {} p && p.Id==result.RequestId && p.Opcode==result.RequestOpcode && StarterTrainingOwnerCurrent(p);
    private void StarterTrainingActionFailure(ActionResult result)
    {
        if(IsStarterTrainingOpcode(result.RequestOpcode)&&StarterTrainingActionMatches(result))
        {InvalidateStarterTraining();_starterTrainingNeedsRefresh=true;_starterTrainingNextRefreshMs=Time.GetTicksMsec()+1000;_ui.SetAdventureNotice(StarterTrainingNotice(result.Error));}
    }
    private static string StarterTrainingNotice(string code)=>code switch
    {
        "starter_training_cooldown"=>"出招过快，请稍候再试",
        "starter_training_contact_required"=>"请点击地面再走近木桩",
        "starter_training_target_dead"=>"这座木桩已击倒",
        "starter_training_quest_required"=>"请先到武师处接受「牛刀小试」",
        "starter_movement_active"=>"请先停止行走，再点击木桩攻击",
        "starter_training_session_stale" or "starter_training_session_expired" or "starter_revision_stale"=>"木桩状态已变化，请稍候再试",
        _=>"攻击尚未完成，请稍后重试"
    };
    private bool StarterTrainingInput(InputEvent input)
    {
        if(!_inAdventure || _ui.Page!="adventure")return false;
        if(input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse || !_adventure.IsReady || _ui.ModalOpen || SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))return false;
        if(mouse.Pressed)
        {
            _starterPressedTarget=0;_starterTrainingClick.Cancel();
            if(!_adventure.TryStarterTrainingTarget(mouse.Position,out int target))return false;
            _starterPressedTarget=target;_starterTrainingClick.Begin(mouse,GetViewport().GetScreenTransform());GetViewport().SetInputAsHandled();return true;
        }
        if(_starterPressedTarget==0)return false;
        int pressed=_starterPressedTarget;_starterPressedTarget=0;
        if(_starterTrainingClick.TryRelease(mouse)&&_adventure.TryStarterTrainingTarget(mouse.Position,out int released)&&released==pressed)AttackStarterTrainingTarget(pressed);
        GetViewport().SetInputAsHandled();return true;
    }
}
