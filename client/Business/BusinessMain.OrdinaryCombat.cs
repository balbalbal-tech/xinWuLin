using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private OrdinaryCombatState? _ordinaryCombatState;
    private OrdinaryCombatPending? _pendingOrdinaryCombat;
    private StarterStoryMenu? _ordinaryLessonMenu;
    private bool _ordinaryCombatFresh,_ordinaryCombatNeedsRefresh;
    private bool _ordinaryActiveSkill,_ordinaryTargetSelected,_ordinaryTargetPressed;
    private long _ordinaryCombatEpoch;
    private ulong _ordinaryCombatNextRead;
    private readonly SourceClickGesture _ordinaryTargetClick=new();
    private sealed record OrdinaryCombatPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,string MovementSession,long PositionRevision,long ActorRevision,long PlayerRevision,ulong Sent);
    internal Action<OrdinaryCombatState>? OrdinaryCombatObservedForQa{get;set;}
    private static bool IsOrdinaryCombatRequest(ushort op)=>op is OrdinaryCombatOp.StateRequest or OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn;
    private bool OrdinaryCombatOwner=>_inAdventure&&_authenticated&&!_leaving&&_selected!=0&&_ui.Page=="adventure"&&_cachedBusinessState?.CharacterId==_selected;
    private bool HasOrdinaryCombatOwnership=>OrdinaryCombatOwner&&_ordinaryCombatFresh&&OrdinaryCombatEnvelope.Owned(_ordinaryCombatState)&&
        _ordinaryCombatState!.CharacterId==_selected&&_ordinaryCombatState.Generation==_cachedBusinessState?.Generation&&
        _adventureMovement is {Moving:false,Saved:true} m&&m.Session==_ordinaryCombatState.MovementSession&&m.PositionRevision==_ordinaryCombatState.PositionRevision;
    private void InitializeOrdinaryCombat()
    {
        _ui.OrdinarySkillsOpenRequested+=OpenOrdinarySkills;
        _ui.OrdinaryCombatLessonRequested+=OpenOrdinaryCombatLesson;
        _ui.OrdinaryCombatLearnRequested+=LearnOrdinaryCombat;
        _ui.OrdinaryCombatCastRequested+=CastActiveSkill;
    }
    private bool CanSendOrdinaryCombat(ushort op)=>OrdinaryCombatOwner&&_pendingOrdinaryCombat is null&&_pendingAdventureMovement is null&&
        _adventureMovement is {Moving:false,Saved:true} m&&m.CharacterGeneration==_cachedBusinessState!.Generation&&
        (op!=OrdinaryCombatOp.Learn||_ordinaryCombatFresh&&_ordinaryCombatState is {Enabled:true,Saved:true,CanLearn:true} s&&
            _ordinaryLessonMenu is {} menu&&CurrentStarterMenuMatches(menu)&&s.MovementSession==m.Session&&s.PositionRevision==m.PositionRevision&&
            s.ContactExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&OrdinaryCombatEnvelope.Token(s.LearningToken));
    private void TrackOrdinaryCombatRequest(string id,ushort opcode)
    {
        if(!IsOrdinaryCombatRequest(opcode))return;
        var m=_adventureMovement!;
        _pendingOrdinaryCombat=new(id,opcode,_ordinaryCombatEpoch,_selected,_cachedBusinessState!.Generation,m.Session,m.PositionRevision,
            _ordinaryCombatState?.ActorRevision??0,_ordinaryCombatState?.PlayerRevision??0,Time.GetTicksMsec());
        if(opcode is OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn)RefreshOrdinaryCombatLesson("等待服务器确认…");
    }
    private bool OrdinaryCombatPendingCurrent(OrdinaryCombatPending p)=>OrdinaryCombatOwner&&p.Epoch==_ordinaryCombatEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&
        _adventureMovement is {Moving:false,Saved:true} m&&m.Session==p.MovementSession&&m.PositionRevision==p.PositionRevision;
    private void RetireOrdinaryCombat()
    {
        InvalidateOrdinaryCombat();_ordinaryCombatState=null;_ordinaryCombatNeedsRefresh=false;_ordinaryCombatNextRead=0;_ui?.ObserveOrdinaryCombat(null);
    }
    private void InvalidateOrdinaryCombat()
    {
        _ordinaryCombatEpoch++;
        if(_pendingOrdinaryCombat is {} p)_pending.Remove(p.Id);
        _pendingOrdinaryCombat=null;_ordinaryLessonMenu=null;_ordinaryCombatFresh=false;_ordinaryTargetSelected=_ordinaryTargetPressed=false;_ordinaryTargetClick.Cancel();
        if(_ordinaryActiveSkill)CloseActiveSkills();
        if(_ordinaryCombatState?.Enabled==true)_ordinaryCombatNeedsRefresh=true;
        _ui?.ObserveOrdinaryCombat(null);
    }
    private void OrdinaryCombatMovementObserved()
    {
        if(!OrdinaryCombatOwner||_adventureMovement is not {} m)return;
        bool stale=m.Moving||!m.Saved||_ordinaryCombatState is {} s&&(s.MovementSession!=m.Session||s.PositionRevision<m.PositionRevision);
        if(stale&&(_ordinaryCombatFresh||_pendingOrdinaryCombat is not null))InvalidateOrdinaryCombat();
        if(!m.Moving&&m.Saved&&_ordinaryCombatNeedsRefresh)RequestOrdinaryCombatState();
        if(_adventureWorld?.Self is {Hp:<=0}){_ordinaryTargetSelected=false;if(_ordinaryActiveSkill)_adventure.ClearActiveSkill();}
    }
    private void RequestOrdinaryCombatState()
    {
        if(Time.GetTicksMsec()<_ordinaryCombatNextRead||!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest))return;
        _ordinaryCombatNeedsRefresh=false;Send(OrdinaryCombatOp.StateRequest,new EmptyRequest());
    }
    private void OpenOrdinarySkills()
    {
        CancelOrdinaryTargetGesture();
        if(!OrdinaryCombatOwner)return;
        if(_ui.OrdinarySkillsOpen){_ui.CloseModal();return;}
        CloseStarterStory();CloseCombatSkills();
        _ui.ShowOrdinarySkills();_ui.ObserveOrdinaryCombat(_ordinaryCombatFresh?_ordinaryCombatState:null);
        _ordinaryCombatNextRead=0;RequestOrdinaryCombatState();
    }
    private void OpenOrdinaryCombatLesson(StarterStoryMenu menu)
    {
        if(menu.NpcKey!="martial-teacher"||!CurrentStarterMenuMatches(menu)||!CanSendOrdinaryCombat(OrdinaryCombatOp.Open)||
            menu.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
        _ordinaryLessonMenu=menu;
        var m=_adventureMovement!;
        Send(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{Generation=_cachedBusinessState!.Generation,MovementSession=m.Session,PositionRevision=m.PositionRevision});
    }
    private void LearnOrdinaryCombat()
    {
        if(!CanSendOrdinaryCombat(OrdinaryCombatOp.Learn)||_ordinaryCombatState is not {} s)return;
        Send(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,
            LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    }
    private void RefreshOrdinaryCombatLesson(string notice)
    {
        if(_ordinaryLessonMenu is {} menu&&CurrentStarterMenuMatches(menu))
            _ui.ShowOrdinaryCombatLesson(menu,_ordinaryCombatFresh?_ordinaryCombatState:null,_pendingOrdinaryCombat is not null,notice);
    }
    private void HandleOrdinaryCombatPacket(Packet packet)
    {
        if(!OrdinaryCombatOwner||_cachedBusinessState is not {} actor||_adventureMovement is not {} movement||!OrdinaryCombatEnvelope.TryRead(packet,out var state,out var reply))return;
        bool changed=packet.Opcode==OrdinaryCombatOp.Changed;var pending=_pendingOrdinaryCombat;
        if(changed)
        {if(state is null||state.RequestId.Length!=0||_ordinaryCombatState is null||pending is not null)return;}
        else
        {
            string id=reply?.RequestId??state?.RequestId??"";ushort op=reply?.RequestOpcode??OrdinaryCombatOp.StateRequest;
            if(pending is null||pending.Id!=id||pending.Opcode!=op||!OrdinaryCombatPendingCurrent(pending)||!Match(id,op,out var owner)||owner.Character!=_selected)return;
            if(op is OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn&&(_ordinaryLessonMenu is null||!CurrentStarterMenuMatches(_ordinaryLessonMenu)))return;
        }
        bool ownLearnAdvance=reply is {Accepted:true,WasReplay:false,RequestOpcode:OrdinaryCombatOp.Learn}&&pending is not null&&state is not null&&
            state.ActorRevision==pending.ActorRevision+1&&state.PlayerRevision==pending.PlayerRevision+1&&state.PositionRevision==state.PlayerRevision;
        if(state is not null&&!OrdinaryCombatEnvelope.Follows(state,_ordinaryCombatState,_selected,actor.Generation,movement.Session,ownLearnAdvance?state.PositionRevision:movement.PositionRevision))return;
        if(reply is {Accepted:true,WasReplay:false,RequestOpcode:OrdinaryCombatOp.Learn}&&
            (state is null||state.Learned is not {Count:1}||state.ActorRevision<=pending!.ActorRevision||state.PlayerRevision<=pending.PlayerRevision))return;
        if(!changed){_pending.Remove(pending!.Id);_pendingOrdinaryCombat=null;}
        _ordinaryCombatFresh=state?.Saved==true;
        if(state is not null){_ordinaryCombatState=state;OrdinaryCombatObservedForQa?.Invoke(state);}
        _ui.ObserveOrdinaryCombat(state);
        string notice=reply is {Accepted:false}?OrdinaryCombatNotice(reply.Code):state is {Saved:false}?"状态尚未保存，暂不可学习或施放":
            OrdinaryCombatEnvelope.Owned(state)?"罗汉拳1级已学习并保存。点击地面走近练习目标，选中后点击原技能栏施放。":OrdinaryCombatNotice(state?.Code??"");
        RefreshOrdinaryCombatLesson(notice);
        if(state is {Enabled:true,Saved:false}){_ordinaryCombatNeedsRefresh=true;_ordinaryCombatNextRead=Time.GetTicksMsec()+1000;}
        EnsureOrdinaryActiveSkill();
    }
    private void EnsureOrdinaryActiveSkill()
    {
        if(!HasOrdinaryCombatOwnership||_pendingActiveSkill is not null||_activeSkillState is not null||!_adventure.IsReady)return;
        _activeSkillOpen=true;_ordinaryActiveSkill=true;
        Send(ActiveSkillOp.StateRequest,new EmptyRequest());
    }
    private bool OrdinaryActiveSkillCurrent(ActiveSkillState s,bool ownAdvance=false)=>HasOrdinaryCombatOwnership&&ActiveSkillEnvelope.Ordinary(s)&&
        _ordinaryCombatState is {} owned&&s.MovementSession==owned.MovementSession&&(ownAdvance||s.PositionRevision==owned.PositionRevision)&&s.PlayerRevision>=owned.PlayerRevision;
    private void ProcessOrdinaryCombat()
    {
        if(!OrdinaryCombatOwner)return;
        if(_ui.ModalOpen||_ui.TextFocused){_ordinaryTargetPressed=false;_ordinaryTargetClick.Cancel();}
        if(_pendingOrdinaryCombat is {} p&&Time.GetTicksMsec()-p.Sent>10000)
        {
            // Retire lost reply ownership, then read. Never replay a learn intent.
            _pending.Remove(p.Id);_pendingOrdinaryCombat=null;_ordinaryCombatFresh=false;_ordinaryCombatNeedsRefresh=true;_ordinaryCombatNextRead=Time.GetTicksMsec()+1000;
            RefreshOrdinaryCombatLesson("回复未取得，正在重新同步；不会自动重复学习");
        }
        if(_ordinaryCombatNeedsRefresh)RequestOrdinaryCombatState();
        EnsureOrdinaryActiveSkill();
        if(_ordinaryActiveSkill)RefreshOrdinaryCombatCast();
    }
    private void RefreshOrdinaryCombatCast(string notice="")
    {
        var s=_activeSkillState;
        if(s?.Target?.Lifecycle!="alive"||s?.Hp<=0)_ordinaryTargetSelected=false;
        _adventure.SetOrdinaryActiveSkillSelection(_ordinaryTargetSelected);
        if(notice.Length==0)notice=s is null?"正在同步服务器状态":!s.Saved?"等待保存确认":s.Hp<=0?"角色已倒地":s.Target?.Lifecycle=="dead"?"目标已击倒 · 无练习掉落":
            s.Target?.Lifecycle=="despawned"?"目标已离场":s.PendingCastId.Length>0?"服务器已接受施放":!_ordinaryTargetSelected?"请点击练习目标选中":
            !_adventure.ActiveSkillReady?"原动作未就绪："+_adventure.ActiveSkillDiagnostic:s.Gas<=0?"练习怒气不足":"已选中练习目标";
        _ui.UpdateOrdinaryCombatCast(s,_activeSkillCooldown.RemainingMs,_ordinaryTargetSelected,CanSendActiveSkill(ActiveSkillOp.Cast),notice);
    }
    private void CancelOrdinaryTargetGesture(){_ordinaryTargetPressed=false;_ordinaryTargetClick.Cancel();}
    private void ObserveOrdinaryTargetInput(InputEvent input)
    {
        _ordinaryTargetClick.Observe(input,GetViewport().GetScreenTransform());
        if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left,Pressed:true})_ordinaryTargetPressed=false;
        if(!OrdinaryCombatOwner||_ui.ModalOpen||_ui.TextFocused||input is InputEventMouseButton mouse&&SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))
            CancelOrdinaryTargetGesture();
    }
    private bool OrdinaryCombatInput(InputEvent input)
    {
        if(!OrdinaryCombatOwner||_ui.TextFocused)return false;
        if(input is InputEventKey{Pressed:true,Echo:false} key)
        {
            if(key.Keycode==Key.F5){OpenOrdinarySkills();GetViewport().SetInputAsHandled();return true;}
            if(key.Keycode==Key.Escape&&_ui.OrdinarySkillsOpen){_ui.CloseModal();GetViewport().SetInputAsHandled();return true;}
        }
        if(!HasOrdinaryCombatOwnership||_activeSkillState is not {} current||!OrdinaryActiveSkillCurrent(current))
        {CancelOrdinaryTargetGesture();return false;}
        if(!_ordinaryActiveSkill||input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse||_ui.ModalOpen||SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))return false;
        if(mouse.Pressed)
        {
            if(!_adventure.TryOrdinaryActiveSkillTarget(mouse.Position))return false;
            _ordinaryTargetPressed=true;_ordinaryTargetClick.Begin(mouse,GetViewport().GetScreenTransform());GetViewport().SetInputAsHandled();return true;
        }
        if(!_ordinaryTargetPressed)return false;
        _ordinaryTargetPressed=false;
        if(_ordinaryTargetClick.TryRelease(mouse)&&_adventure.TryOrdinaryActiveSkillTarget(mouse.Position))
        {_ordinaryTargetSelected=true;RefreshOrdinaryCombatCast();_ui.SetAdventureNotice("已选中练习目标 · 点击原技能栏罗汉拳施放");}
        GetViewport().SetInputAsHandled();return true;
    }
    private bool OrdinaryCombatActionMatches(ActionResult r)=>_pendingOrdinaryCombat is {} p&&r.RequestId==p.Id&&r.RequestOpcode==p.Opcode&&OrdinaryCombatPendingCurrent(p);
    private void OrdinaryCombatActionFailure(ActionResult r)
    {
        if(!IsOrdinaryCombatRequest(r.RequestOpcode)||!OrdinaryCombatActionMatches(r))return;
        _pendingOrdinaryCombat=null;_ordinaryCombatFresh=false;_ui.ObserveOrdinaryCombat(null);RefreshOrdinaryCombatLesson(OrdinaryCombatNotice(r.Error));
    }
    private static string OrdinaryCombatNotice(string code)=>code switch
    {
        "ordinary_combat_male1_only" or "ordinary_combat_body_unavailable"=>"当前仅男性体型1的原动作已接通；其他体型尚未开放",
        "ordinary_combat_prerequisite" or "ordinary_combat_training_required" or "ordinary_combat_complete273_first"=>"请先完成武师的基础训练任务",
        "ordinary_combat_not_enabled"=>"普通罗汉拳教学尚未开放",
        "ordinary_combat_out_of_range" or "ordinary_combat_teacher_out_of_range"=>"请点击地面走近武师，再交谈学习",
        "" or "ok"=>"NEW本地教学：免费学习罗汉拳1级，不加入门派",
        _=>"教学状态："+code
    };
}
