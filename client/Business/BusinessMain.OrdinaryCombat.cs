using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private OrdinaryCombatState? _ordinaryCombatState;
    private OrdinaryCombatPending? _pendingOrdinaryCombat;
    private StarterStoryMenu? _ordinaryLessonMenu;
    private int? _ordinaryLessonSkillId;
    private bool _ordinaryUpgradeLesson,_ordinaryUpgrade36Lesson;
    private sealed record Ordinary36PaymentFence(OrdinaryCombatPending Pending,Jianxia2.Client.Networking.GameConnection Transport,long Connection,long Authentication);
    private Ordinary36PaymentFence? _ordinary36PaymentFence;

    private bool _ordinaryCombatFresh,_ordinaryCombatNeedsRefresh;
    private bool _ordinaryActiveSkill,_ordinaryTargetSelected,_ordinaryTargetPressed;
    private OwnedRabbitTargetRef? _ordinaryRabbitSelection,_ordinaryPressedRabbit;
    private PracticeTargetRef? _ordinaryPracticeSkillSelection,_ordinaryPressedPractice;
    private bool _ordinaryPressedWasSelected,_ordinaryPointerDown,_ordinaryRepeatedDown;
    private long _ordinaryPressedEpoch,_ordinaryPressedSequence,_ordinaryPressedPlayerRevision,_ordinaryPressedTargetRevision;
    private long _ordinaryCombatEpoch;
    private long _ordinaryTargetSelectionRender;
    private ulong _ordinaryCombatNextRead;
    private readonly SourceClickGesture _ordinaryTargetClick=new();
    private sealed record OrdinaryCombatPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,string MovementSession,long PositionRevision,long ActorRevision,long PlayerRevision,ulong Sent,int? LessonSkillId);
    internal Action<OrdinaryCombatState>? OrdinaryCombatObservedForQa{get;set;}
    private static bool IsOrdinaryCombatRequest(ushort op)=>op is OrdinaryCombatOp.StateRequest or OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or Ordinary35UpgradeOp.Open or Ordinary35UpgradeOp.Commit or Ordinary36UpgradeOp.Open or Ordinary36UpgradeOp.Commit or OrdinaryDummyRenewalOp.Renew or OrdinaryGasRecoveryOp.Recover;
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
        _ui.OrdinaryCombatSkillCastRequested+=CastActiveSkill;
        _ui.OrdinaryCombatSkillLessonRequested+=OpenOrdinaryCombatLesson;
        _ui.OrdinaryDummyRenewalRequested+=RenewOrdinaryDummy;
        _ui.OrdinaryGasRecoveryRequested+=RecoverOrdinaryGas;
        _ui.Ordinary36UpgradeOpenRequested+=OpenOrdinary36Upgrade;_ui.Ordinary36UpgradeRequested+=UpgradeOrdinary36;
        _ui.Ordinary35UpgradeOpenRequested+=OpenOrdinary35Upgrade;_ui.Ordinary35UpgradeRequested+=UpgradeOrdinary35;
    }
    private bool CanSendOrdinaryCombat(ushort op)=>!_combatTestMode&&OrdinarySkillRecoveryAllowsCombat(op)&&QuanzhouGameplayReady&&OrdinaryCombatOwner&&!OrdinaryCombatDeathBlocked&&_pendingOrdinaryCombat is null&&_pendingAdventureMovement is null&&
        _adventureMovement is {Moving:false,Saved:true} m&&m.CharacterGeneration==_cachedBusinessState!.Generation&&
        (op!=OrdinaryCombatOp.Learn||_ordinaryCombatFresh&&_ordinaryCombatState is {Enabled:true,Saved:true,CanLearn:true} s&&
            _ordinaryLessonMenu is {} menu&&CurrentStarterMenuMatches(menu)&&s.MovementSession==m.Session&&s.PositionRevision==m.PositionRevision&&
            s.OfferedSkillId==_ordinaryLessonSkillId&&s.ContactExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&OrdinaryCombatEnvelope.Token(s.LearningToken))&&
        (op!=Ordinary35UpgradeOp.Commit||_ordinaryUpgradeLesson&&_ordinaryCombatFresh&&_ordinaryCombatState is {Saved:true,Upgrade35:{CanUpgrade:true}} u&&
            _ordinaryLessonMenu is {} upgradeMenu&&CurrentStarterMenuMatches(upgradeMenu)&&u.Upgrade35.ContactExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&OrdinaryCombatEnvelope.Token(u.Upgrade35.LearningToken))&&
        (op!=Ordinary36UpgradeOp.Commit||_ordinaryUpgrade36Lesson&&_ordinaryCombatFresh&&_ordinaryCombatState is{Saved:true,Upgrade35:{Completed:true},Upgrade36:{CanUpgrade:true,Completed:false}} v&&
            _ordinaryLessonMenu is{} secondMenu&&CurrentStarterMenuMatches(secondMenu)&&v.MovementSession==m.Session&&v.PositionRevision==m.PositionRevision&&
            v.Upgrade36.ContactExpiresUnixMs>DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()&&OrdinaryCombatEnvelope.Token(v.Upgrade36.LearningToken));
    private void TrackOrdinaryCombatRequest(string id,ushort opcode)
    {
        if(!IsOrdinaryCombatRequest(opcode))return;
        var m=_adventureMovement!;
        _pendingOrdinaryCombat=new(id,opcode,_ordinaryCombatEpoch,_selected,_cachedBusinessState!.Generation,m.Session,m.PositionRevision,
            _ordinaryCombatState?.ActorRevision??0,_ordinaryCombatState?.PlayerRevision??0,Time.GetTicksMsec(),_ordinaryLessonSkillId);
        if(opcode==Ordinary36UpgradeOp.Commit)_ordinary36PaymentFence=new(_pendingOrdinaryCombat,_connection,_connectionGeneration,_authenticationGeneration);
        // A refused request slot must not consume the scheduled authority read.
        if(opcode==OrdinaryCombatOp.StateRequest&&Match(id,opcode,out var owner)&&owner.Character==_selected&&
            _pendingOrdinaryCombat is{} tracked&&tracked.Id==id&&OrdinaryCombatPendingCurrent(tracked))
            _ordinaryCombatNeedsRefresh=false;
        TrackOrdinarySkillRecoveryCombat(id,opcode);
        if(opcode is OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or Ordinary35UpgradeOp.Open or Ordinary35UpgradeOp.Commit or Ordinary36UpgradeOp.Open or Ordinary36UpgradeOp.Commit)RefreshOrdinaryCombatLesson("等待服务器确认…");
    }
    private bool OrdinaryCombatPendingCurrent(OrdinaryCombatPending p)=>OrdinaryCombatOwner&&p.Epoch==_ordinaryCombatEpoch&&p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&
        _adventureMovement is {Moving:false,Saved:true} m&&m.Session==p.MovementSession&&m.PositionRevision==p.PositionRevision;
    private void RetireOrdinaryCombat()
    {
        InvalidateOrdinaryCombat();_ordinaryCombatLife.Reset();_ordinaryCombatState=null;_ordinaryCombatNeedsRefresh=false;_ordinaryCombatNextRead=0;_ui?.ObserveOrdinaryCombat(null);
    }
    private void InvalidateOrdinaryCombat()
    {
        CancelOrdinarySkillPreinput("战斗状态已退休");
        _ordinaryCombatEpoch++;_ordinary36PaymentFence=null;_gasRecoveryPending=null;_ui.SetOrdinaryGasRecoveryBusy(false);_dummyRenewalPending=null;_ui.SetOrdinaryDummyRenewalBusy(false);
        if(_pendingOrdinaryCombat is {} p)_pending.Remove(p.Id);
        _pendingOrdinaryCombat=null;_ordinaryLessonMenu=null;_ordinaryLessonSkillId=null;_ordinaryUpgradeLesson=false;_ordinaryUpgrade36Lesson=false;_ordinaryCombatFresh=false;_ordinaryTargetSelected=false;_ordinaryRabbitSelection=null;_ordinaryPracticeSkillSelection=null;CancelOrdinaryTargetGesture();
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
        ulong now=Time.GetTicksMsec();
        if(now<_ordinaryCombatNextRead||!CanSendOrdinaryCombat(OrdinaryCombatOp.StateRequest))return;
        // Bound admission failures too; no old timer or flag writes after Send callbacks.
        _ordinaryCombatNextRead=now+1000;
        Send(OrdinaryCombatOp.StateRequest,new EmptyRequest());
    }
    private void OpenOrdinarySkills()
    {
        if (_combatTestMode) { CancelCombatTestNpc(); bool handled=false; OpenCombatTestSkills(ref handled); if (!handled) _ui.SetAdventureNotice("测试技能界面正在同步"); return; }
        CancelOrdinaryTargetGesture();
        if(!OrdinaryCombatOwner)return;
        if(_ui.OrdinarySkillsOpen){_ui.CloseModal();return;}
        CloseStarterStory();CloseCombatSkills();
        _ui.ShowOrdinarySkills();_ui.ObserveOrdinaryCombat(_ordinaryCombatFresh?_ordinaryCombatState:null);
        _ordinaryCombatNextRead=0;RequestOrdinaryCombatState();
    }
    private void OpenOrdinaryCombatLesson(StarterStoryMenu menu)=>OpenOrdinaryCombatLesson(menu,35);
    private void OpenOrdinaryCombatLesson(StarterStoryMenu menu,int skillId)
    {
        if(skillId is not(35 or 36))return;
        if(menu.NpcKey!="martial-teacher"||!CurrentStarterMenuMatches(menu)||!CanSendOrdinaryCombat(OrdinaryCombatOp.Open)||
            menu.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
        _ordinaryUpgradeLesson=false;_ordinaryUpgrade36Lesson=false;_ordinaryLessonMenu=menu;_ordinaryLessonSkillId=skillId==36?36:null;
        var m=_adventureMovement!;
        Send(OrdinaryCombatOp.Open,new OrdinaryCombatOpenRequest{LessonSkillId=_ordinaryLessonSkillId,Generation=_cachedBusinessState!.Generation,MovementSession=m.Session,PositionRevision=m.PositionRevision});
    }
    private void OpenOrdinary35Upgrade(StarterStoryMenu menu)
    {
        if(menu.NpcKey!="martial-teacher"||!CurrentStarterMenuMatches(menu)||!CanSendOrdinaryCombat(Ordinary35UpgradeOp.Open)||
            menu.ExpiresUnixMs<=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())return;
        _ordinaryUpgradeLesson=true;_ordinaryUpgrade36Lesson=false;_ordinaryLessonMenu=menu;_ordinaryLessonSkillId=null;
        var m=_adventureMovement!;
        Send(Ordinary35UpgradeOp.Open,new OrdinaryCombatOpenRequest{Generation=_cachedBusinessState!.Generation,MovementSession=m.Session,PositionRevision=m.PositionRevision});
    }
    private void UpgradeOrdinary35()
    {
        if(!CanSendOrdinaryCombat(Ordinary35UpgradeOp.Commit)||_ordinaryCombatState is not{Upgrade35:{} u} s)return;
        Send(Ordinary35UpgradeOp.Commit,new Ordinary35UpgradeRequest{Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,
            LearningToken=u.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision,ExpectedCombatRevision=u.CombatRevision});
    }
    private void LearnOrdinaryCombat()
    {
        if(!CanSendOrdinaryCombat(OrdinaryCombatOp.Learn)||_ordinaryCombatState is not {} s)return;
        Send(OrdinaryCombatOp.Learn,new OrdinaryCombatLearnRequest{LessonSkillId=_ordinaryLessonSkillId,Generation=s.Generation,MovementSession=s.MovementSession,PositionRevision=s.PositionRevision,
            LearningToken=s.LearningToken,ExpectedActorRevision=s.ActorRevision,ExpectedPlayerRevision=s.PlayerRevision});
    }
    private void RefreshOrdinaryCombatLesson(string notice)
    {
        if(_ordinaryLessonMenu is {} menu&&CurrentStarterMenuMatches(menu))
            {if(_ordinaryUpgrade36Lesson)_ui.ShowOrdinary36Upgrade(menu,_ordinaryCombatFresh?_ordinaryCombatState:null,_pendingOrdinaryCombat is not null,notice);
            else if(_ordinaryUpgradeLesson)_ui.ShowOrdinary35Upgrade(menu,_ordinaryCombatFresh?_ordinaryCombatState:null,_pendingOrdinaryCombat is not null,notice);
            else _ui.ShowOrdinaryCombatLesson(menu,_ordinaryCombatFresh?_ordinaryCombatState:null,_pendingOrdinaryCombat is not null,notice,_ordinaryLessonSkillId??35);}
    }
    private void HandleOrdinaryCombatPacket(Packet packet)
    {
        if(!OrdinaryCombatOwner||OrdinaryCombatDeathBlocked||_cachedBusinessState is not {} actor||_adventureMovement is not {} movement||!OrdinaryCombatEnvelope.TryRead(packet,out var state,out var reply))return;
        bool changed=packet.Opcode==OrdinaryCombatOp.Changed;var pending=_pendingOrdinaryCombat;
        if(changed)
        {if(state is null||state.RequestId.Length!=0||_ordinaryCombatState is null||pending is not null)return;}
        else
        {
            string id=reply?.RequestId??state?.RequestId??"";ushort op=reply?.RequestOpcode??OrdinaryCombatOp.StateRequest;
            if(pending is null||pending.Id!=id||pending.Opcode!=op||!OrdinaryCombatPendingCurrent(pending)||!Match(id,op,out var owner)||owner.Character!=_selected)return;
            if(op is OrdinaryCombatOp.Open or OrdinaryCombatOp.Learn or Ordinary35UpgradeOp.Open or Ordinary35UpgradeOp.Commit or Ordinary36UpgradeOp.Open or Ordinary36UpgradeOp.Commit&&(_ordinaryLessonMenu is null||!CurrentStarterMenuMatches(_ordinaryLessonMenu)))return;
        }
        bool ownLearnAdvance=reply is {Accepted:true,WasReplay:false,RequestOpcode:OrdinaryCombatOp.Learn or Ordinary35UpgradeOp.Commit or Ordinary36UpgradeOp.Commit or OrdinaryDummyRenewalOp.Renew or OrdinaryGasRecoveryOp.Recover}&&pending is not null&&state is not null&&
            state.ActorRevision==pending.ActorRevision+1&&state.PlayerRevision==pending.PlayerRevision+1&&state.PositionRevision==state.PlayerRevision;
        if(state is not null&&!OrdinaryCombatEnvelope.Follows(state,_ordinaryCombatState,_selected,actor.Generation,movement.Session,ownLearnAdvance?state.PositionRevision:movement.PositionRevision))return;
        if(state is {Enabled:true}&&!_ordinaryCombatLife.AllowsSnapshot(OrdinaryCombatLifeOwner,state.PlayerRevision))return;
        if(reply is {Accepted:true,WasReplay:false,RequestOpcode:OrdinaryCombatOp.Learn}&&
            (state is null||!OrdinaryCombatEnvelope.Learned(state,pending!.LessonSkillId??35)||state.Learned.Count!=(pending.LessonSkillId==36?2:1)||state.ActorRevision<=pending!.ActorRevision||state.PlayerRevision<=pending.PlayerRevision))return;
        if(reply is {Accepted:true,WasReplay:false,RequestOpcode:Ordinary35UpgradeOp.Commit}&&
            (state is not{Upgrade35:{Completed:true,CurrentLevel:2}}||state.Learned.Count!=2||!ownLearnAdvance))return;
        if(reply is {Accepted:true,WasReplay:false,RequestOpcode:Ordinary36UpgradeOp.Commit}&&
            (state is not{Saved:true,Upgrade36:{Completed:true,CurrentLevel:2}}||state.Learned.Count!=2||state.Learned[1].EffectiveLevel!=2||!ownLearnAdvance))return;
        if(reply is{Accepted:true,WasReplay:false,RequestOpcode:OrdinaryDummyRenewalOp.Renew or OrdinaryGasRecoveryOp.Recover}&&!ownLearnAdvance)return;
        if(!DummyRenewalReplyMatches(reply,state)||!GasRecoveryReplyMatches(reply,state))return;
        if(!changed){_ordinary36PaymentFence=null;_gasRecoveryPending=null;_ui.SetOrdinaryGasRecoveryBusy(false);_dummyRenewalPending=null;_pending.Remove(pending!.Id);_pendingOrdinaryCombat=null;_ui.SetOrdinaryDummyRenewalBusy(false);}
        _ordinaryCombatFresh=state?.Saved==true;
        if(state is not null)
        {
            if(_activeSkillState is {} before&&state.Combat is {} after&&after.LearnedSkills is not null&&(before.LearnedSkills is null||!before.LearnedSkills.SequenceEqual(after.LearnedSkills)))
            {_activeSkillState=null;_activeSkillCursor=0;_activeSkillReceipts.Clear();}
            if(_activeSkillState?.Target is{} oldTarget&&state.Combat?.Target is{} newTarget&&oldTarget.Generation!=newTarget.Generation)
            {CloseActiveSkills();_activeSkillState=null;_activeSkillCursor=0;_activeSkillReceipts.Clear();}
            _ordinaryCombatState=state;OrdinaryCombatObservedForQa?.Invoke(state);
        }
        if(state?.Combat is {} combat&&ObserveOrdinaryCombatSkillLife(combat))return;
        _ui.ObserveOrdinaryCombat(state);
        string notice=reply is {Accepted:false}?OrdinaryCombatNotice(reply.Code):state is {Saved:false}?"状态尚未保存，暂不可学习或施放":
            _ordinaryUpgrade36Lesson&&state is{Saved:true,Upgrade36:{} upgrade36View}?(upgrade36View.Code.Length>0?OrdinaryCombatNotice(upgrade36View.Code):"可确认消耗2000经验与1000现金，将迦叶腿升至2级；尚未提交升级"):
            _ordinaryUpgradeLesson&&state is{Saved:true,Upgrade35:{} upgradeView}?(upgradeView.Code.Length>0?OrdinaryCombatNotice(upgradeView.Code):"可确认消耗1500经验与750现金，将罗汉拳升至2级；尚未提交升级"):
            OrdinaryCombatEnvelope.Owned(state)?$"罗汉拳{state!.Upgrade35?.CurrentLevel??1}级{(OrdinaryCombatEnvelope.Learned(state,36)?$"、迦叶腿{state.Upgrade36?.CurrentLevel??1}级":"")}已学习并保存。点击地面走近目标，选中后点击原技能栏施放。":OrdinaryCombatNotice(state?.Code??"");
        RefreshOrdinaryCombatLesson(notice);
        if(state is {Enabled:true,Saved:false}){_ordinaryCombatNeedsRefresh=true;_ordinaryCombatNextRead=Time.GetTicksMsec()+1000;}
        OrdinarySkillRecoveryCombatObserved(state,pending);
        EnsureOrdinaryActiveSkill();
    }
    private void EnsureOrdinaryActiveSkill()
    {
        if(OrdinaryCombatDeathBlocked||!HasOrdinaryCombatOwnership||_pendingActiveSkill is not null||_activeSkillState is not null||!_adventure.IsReady)return;
        _activeSkillOpen=true;_ordinaryActiveSkill=true;
        Send(ActiveSkillOp.StateRequest,new EmptyRequest());
    }
    private ActiveSkillTarget? CurrentActiveSkillTarget(ActiveSkillState s)=>ActiveSkillEnvelope.TargetFor(s,_ordinaryRabbitSelection,_ordinaryPracticeSkillSelection);
    private bool CanObserveOrdinaryActiveAdvance(ActiveSkillState state)=>_ordinaryCombatState is {} owned&&_activeSkillState is {} old&&
        _adventureMovement is {Moving:false,Saved:true} movement&&state.Saved&&state.MovementSession==movement.Session&&
        state.CasterPosition==movement.Position&&state.PlayerRevision==owned.PlayerRevision+1&&state.PositionRevision==owned.PositionRevision+1&&
        state.Revision==old.Revision+1&&state.LastEventId>old.LastEventId&&state.Events.Any(e=>e.EventId>old.LastEventId&&
            (old.PendingCastId.Length>0&&e.CastId==old.PendingCastId||e.Kind=="FetterExpired"&&(e.RabbitTarget is not null||e.PracticeTarget is not null))&&e.PlayerRevision==state.PlayerRevision);
    private bool CanObserveOrdinaryRabbitProjectionAdvance(ActiveSkillState state)=>_ordinaryCombatState is {} owned&&_activeSkillState is {} old&&
        _adventureMovement is {Moving:false,Saved:true} movement&&state.Saved&&state.MovementSession==movement.Session&&state.CasterPosition==movement.Position&&
        state.PlayerRevision==owned.PlayerRevision+1&&state.PositionRevision==owned.PositionRevision+1&&state.Revision==old.Revision&&
        state.LastEventId==old.LastEventId&&(state.RabbitTargets.Count>0||state.PracticeTargets is{Count:>0})&&
        (_pendingNoviceHunting is {Opcode:NoviceHuntingOp.Attack or NoviceHuntingOp.Pickup} pending&&NoviceHuntingOwnerCurrent(pending)||
         _rabbitSkillHandoff is {} acknowledged&&acknowledged.ActiveEpoch==_activeSkillEpoch&&acknowledged.OrdinaryEpoch==_ordinaryCombatEpoch&&
         acknowledged.Character==state.CharacterId&&acknowledged.Generation==state.Generation&&acknowledged.MovementSession==state.MovementSession&&
         acknowledged.BeforeRevision==old.PlayerRevision&&acknowledged.AfterRevision==state.PlayerRevision);
    private bool OrdinaryActiveSkillCurrent(ActiveSkillState s,bool ownAdvance=false)=>HasOrdinaryCombatOwnership&&ActiveSkillEnvelope.Ordinary(s)&&
        _ordinaryCombatState is {} owned&&s.MovementSession==owned.MovementSession&&(ownAdvance||s.PositionRevision==owned.PositionRevision)&&s.PlayerRevision>=owned.PlayerRevision;
    private void ProcessOrdinaryCombat()
    {
        ProcessOrdinarySkillPreinput();
        if(!OrdinaryCombatOwner)return;
        if(ObserveOrdinaryCombatWorldLife())return;
        if(_ui.ModalOpen||_ui.TextFocused)CancelOrdinaryTargetGesture();
        if(_pendingOrdinaryCombat is {} p&&Time.GetTicksMsec()-p.Sent>10000)
        {
            if(p.Opcode==Ordinary36UpgradeOp.Commit)
            {
                // Unknown payment is not a fresh state cut. Retire only its captured
                // connection; normal login reads authority, never sends another charge.
                if(_ordinary36PaymentFence is{} fence&&ReferenceEquals(fence.Pending,p)&&OrdinaryCombatPendingCurrent(p)&&
                    ReferenceEquals(_connection,fence.Transport)&&_connectionGeneration==fence.Connection&&_authenticationGeneration==fence.Authentication)
                    RetireUnknownLegacyMove(fence.Transport,fence.Connection,fence.Authentication,message:"迦叶腿升级付款结果未确认，已退出原连接。请手动重新登录核对权威技能与余额；不会自动重复扣款。");
                return;
            }
            // Retire lost reply ownership, then read. Never replay a mutation intent.
            _pending.Remove(p.Id);_pendingOrdinaryCombat=null;_ordinaryCombatFresh=false;_ordinaryCombatNeedsRefresh=true;_ordinaryCombatNextRead=Time.GetTicksMsec()+1000;
            if(p.Opcode==OrdinaryGasRecoveryOp.Recover){_gasRecoveryPending=null;_ui.SetOrdinaryGasRecoveryBusy(false);_ui.ObserveOrdinaryCombat(null);_ui.SetAdventureNotice("恢复练习气结果未确认，正在重新读取；不会自动重复操作");}
            if(p.Opcode==OrdinaryDummyRenewalOp.Renew){_dummyRenewalPending=null;_ui.ObserveOrdinaryCombat(null);_ui.SetAdventureNotice("更换木桩结果未确认，正在重新读取；不会自动重复操作");}
            RefreshOrdinaryCombatLesson("回复未取得，正在重新同步；不会自动重复操作");
        }
        if(_ordinaryCombatNeedsRefresh)RequestOrdinaryCombatState();
        EnsureOrdinaryActiveSkill();
        if(_ordinaryActiveSkill)RefreshOrdinaryCombatCast();
    }
    private ActiveSkillRootRangeHint? CurrentOrdinaryRootRange(ActiveSkillState? s,ActiveSkillTarget? target,int skill)
    {
        if(s is not{Saved:true,RootRanges:not null}||!ReferenceEquals(s,_activeSkillState)||
            !_ordinaryActiveSkill||!_ordinaryTargetSelected||!_ordinaryCombatFresh||
            !CanSendActiveSkill(ActiveSkillOp.StateRequest)||!OrdinaryActiveSkillCurrent(s)||
            s.CharacterId!=_selected||s.Generation!=_cachedBusinessState?.Generation||
            _adventureMovement is not{Moving:false,Saved:true} movement||
            s.MovementSession!=movement.Session||s.PositionRevision!=movement.PositionRevision||
            s.PlayerRevision!=movement.PositionRevision||target is not{Hp:>0,Lifecycle:"alive"}||
            !ReferenceEquals(target,CurrentActiveSkillTarget(s)))return null;
        // Index is never retained: resolve only inside the same admitted snapshot,
        // whose target already carries the complete ordinary/rabbit/practice life.
        return s.RootRanges.SingleOrDefault(h=>h.SkillId==skill&&ReferenceEquals(ActiveSkillEnvelope.RangeTarget(s,h),target));
    }
    private void RefreshOrdinaryCombatCast(string notice="")
    {
        var s=_activeSkillState;
        var target=s is null?null:CurrentActiveSkillTarget(s);
        if(target?.Lifecycle!="alive"||s?.Hp<=0)_ordinaryTargetSelected=false;
        long renderEpoch=_activeSkillEpoch,connection=_connectionGeneration,authentication=_authenticationGeneration;
        var movement=_adventureMovement;var ordinary=_ordinaryCombatState;var adventure=_adventure;
        var rabbit=_ordinaryRabbitSelection;var practice=_ordinaryPracticeSkillSelection;bool selected=_ordinaryTargetSelected;
        uint character=_selected;
        bool CurrentRender()=>renderEpoch==_activeSkillEpoch&&connection==_connectionGeneration&&authentication==_authenticationGeneration&&
            character==_selected&&ReferenceEquals(s,_activeSkillState)&&ReferenceEquals(movement,_adventureMovement)&&
            ReferenceEquals(ordinary,_ordinaryCombatState)&&ReferenceEquals(adventure,_adventure)&&
            rabbit==_ordinaryRabbitSelection&&practice==_ordinaryPracticeSkillSelection&&selected==_ordinaryTargetSelected;
        adventure.SetOrdinaryActiveSkillSelection(selected);
        if(!CurrentRender())return;
        long remaining=_activeSkillCooldown.RemainingMs;
        bool canCast=CanSendActiveSkill(ActiveSkillOp.Cast);
        string feedback=OrdinaryCombatCastFeedback(35,s,target,remaining,canCast);
        string jiayeFeedback=OrdinaryCombatCastFeedback(36,s,target,remaining,canCast);
        var range35=CurrentOrdinaryRootRange(s,target,35);
        var range36=CurrentOrdinaryRootRange(s,target,36);
        feedback+="\n"+Jianxia2.Client.UI.GameUi.OrdinarySkillRangeText(range35);
        jiayeFeedback+="\n"+Jianxia2.Client.UI.GameUi.OrdinarySkillRangeText(range36);
        if(notice.Length>0&&notice!=feedback)feedback+="\n"+notice;
        if(notice.Length>0&&notice!=jiayeFeedback)jiayeFeedback+="\n"+notice;
        if(!CurrentRender())return;
        _ui.UpdateOrdinaryCombatCastFeedback(s,remaining,_ordinaryTargetSelected,canCast,feedback,jiayeFeedback,target,CurrentRender,range35,range36);
    }
    private void CancelOrdinaryTargetGesture()
    {_ordinaryTargetPressed=false;_ordinaryPressedRabbit=null;_ordinaryPressedPractice=null;_ordinaryPressedWasSelected=false;_ordinaryTargetClick.Cancel();}
    private void ObserveOrdinaryTargetInput(InputEvent input)
    {
        _ordinaryTargetClick.Observe(input,GetViewport().GetScreenTransform());
        if(input is InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse)
        {
            if(mouse.Pressed){_ordinaryClearedRelease=null;_ordinaryRepeatedDown=_ordinaryPointerDown;_ordinaryPointerDown=true;CancelOrdinaryTargetGesture();}
            else _ordinaryPointerDown=false;
        }
        if(!OrdinaryCombatOwner||_ui.ModalOpen||_ui.TextFocused||input is InputEventMouseButton pointer&&SourceClickGesture.IsPointerOverGui(GetViewport(),pointer.Position))CancelOrdinaryTargetGesture();
    }
    private bool TryOrdinaryRabbitAt(Vector2 screen,ActiveSkillState current,out OwnedRabbitTargetRef? rabbit)
    {
        rabbit=null;
        if(!_adventure.TryNoviceHuntingTarget(screen,out int id)||_rabbitTrainingState is not {Adopted:true} hunting||
            hunting.CharacterId!=current.CharacterId||hunting.CharacterGeneration!=current.Generation||hunting.MovementSession!=current.MovementSession||
            _adventureMovement is not {GsMap:100,ClientMap:10025}||hunting.Targets.SingleOrDefault(t=>t.TargetId==id) is not {Hp:>0} shown)return false;
        var target=current.RabbitTargets.SingleOrDefault(t=>t.EntityId==id&&t.Generation==shown.Generation&&t.Lifecycle=="alive");
        if(target?.RabbitTarget is not {} admitted||hunting.Admission279Revision>0&&admitted.Admission279Revision!=hunting.Admission279Revision)return false;
        rabbit=admitted;return true;
    }
    private bool TryOrdinaryPracticeSkillAt(Vector2 screen,ActiveSkillState current,out PracticeTargetRef? target)
    {
        target=null;
        if(!_adventure.TryNoviceHuntingTarget(screen,out int id)||_rabbitTrainingState is not{Adopted:true,Practice.Version:2} hunting||
            hunting.CharacterId!=current.CharacterId||hunting.CharacterGeneration!=current.Generation||hunting.MovementSession!=current.MovementSession||
            hunting.PositionRevision!=current.PositionRevision||hunting.Targets.SingleOrDefault(t=>t.TargetId==id) is not{Hp:>0,PracticeTarget:not null} shown)return false;
        var admitted=ActiveSkillEnvelope.TargetFor(current,null,shown.PracticeTarget);
        if(admitted is not{Lifecycle:"alive"}||!ActiveSkillEnvelope.ValidPracticeReference(admitted.PracticeTarget))return false;
        target=admitted.PracticeTarget;return true;
    }
    private bool OrdinaryCombatInput(InputEvent input)
    {
        if(OrdinarySkillPreinputKey(input))return true;
        if(OrdinaryTargetClearInput(input))return true;
        if(!OrdinaryCombatOwner||_ui.TextFocused)return false;
        if(PracticeTargetCycleInput(input))return true;
        if(input is InputEventKey{Pressed:true,Echo:false} key)
        {
            if(key.Keycode==Key.F5){OpenOrdinarySkills();GetViewport().SetInputAsHandled();return true;}
            if(key.Keycode==Key.Escape&&_ui.OrdinarySkillsOpen){_ui.CloseModal();GetViewport().SetInputAsHandled();return true;}
            // NEW keyboard adapter for the existing ordinary HUD, not a second
            // binding/target-selection system. Keep all existing cast authority.
            if(!_combatTestMode&&!_ui.ModalOpen&&_ordinaryActiveSkill&&HasOrdinaryCombatOwnership&&
                !key.CtrlPressed&&!key.AltPressed&&!key.ShiftPressed&&!key.MetaPressed)
            {
                int skillId=key.Keycode switch{Key.Key1=>35,Key.Key2=>36,_=>0};
                if(skillId!=0&&OrdinaryCombatEnvelope.Learned(_ordinaryCombatState,skillId))
                {
                    // Own this unmodified key even when the existing cast gate
                    // rejects cooldown, missing target, pending reply or gas.
                    GetViewport().SetInputAsHandled();
                    if(_practiceBasicSelection is not null)
                    {_ui.SetAdventureNotice("当前选中练功兔，仅支持数字3普通攻击；请明确选择技能目标后再施放武功");return true;}
                    CastActiveSkill(skillId);RefreshOrdinaryCombatCast("");return true;
                }
            }
        }
        if(!_ordinaryActiveSkill||input is not InputEventMouseButton{ButtonIndex:MouseButton.Left} mouse||_ui.ModalOpen||SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position))return false;
        // A gesture owned by this feature is consumed even if its owner/target dies
        // between down and up. It must never fall through to an NPC or ground click.
        bool ownedRelease=!mouse.Pressed&&_ordinaryTargetPressed;
        if(!HasOrdinaryCombatOwnership||_activeSkillState is not {} current||!OrdinaryActiveSkillCurrent(current))
        {CancelOrdinaryTargetGesture();if(ownedRelease)GetViewport().SetInputAsHandled();return ownedRelease;}
        if(mouse.Pressed)
        {
            bool isRabbit=TryOrdinaryRabbitAt(mouse.Position,current,out var rabbit);
            bool isPractice=TryOrdinaryPracticeSkillAt(mouse.Position,current,out var practice);
            if(!isRabbit&&!isPractice&&!_adventure.TryOrdinaryActiveSkillTarget(mouse.Position))return false;
            _ordinaryTargetPressed=true;_ordinaryPressedRabbit=rabbit;_ordinaryPressedPractice=practice;_ordinaryPressedEpoch=_activeSkillEpoch;
            _ordinaryPressedSequence=current.NextCastSequence;_ordinaryPressedPlayerRevision=current.PlayerRevision;
            _ordinaryPressedTargetRevision=ActiveSkillEnvelope.TargetFor(current,rabbit,practice)?.Revision??0;
            _ordinaryPressedWasSelected=_ordinaryTargetSelected&&_ordinaryRabbitSelection==rabbit&&_ordinaryPracticeSkillSelection==practice;
            if(!_ordinaryRepeatedDown&&!mouse.DoubleClick&&current.Saved&&current.PendingCastId.Length==0&&_pendingActiveSkill is null&&_pendingNoviceHunting is null)_ordinaryTargetClick.Begin(mouse,GetViewport().GetScreenTransform());
            GetViewport().SetInputAsHandled();return true;
        }
        if(!ownedRelease)return false;
        var pressed=_ordinaryPressedRabbit;var pressedPractice=_ordinaryPressedPractice;bool wasSelected=_ordinaryPressedWasSelected;long epoch=_ordinaryPressedEpoch;
        bool click=_ordinaryTargetClick.TryRelease(mouse);CancelOrdinaryTargetGesture();
        bool matches=pressedPractice is not null?TryOrdinaryPracticeSkillAt(mouse.Position,current,out var releasedPractice)&&releasedPractice==pressedPractice:pressed is null?_adventure.TryOrdinaryActiveSkillTarget(mouse.Position):TryOrdinaryRabbitAt(mouse.Position,current,out var released)&&released==pressed;
        if(click&&matches&&epoch==_activeSkillEpoch&&current.NextCastSequence==_ordinaryPressedSequence&&current.PlayerRevision==_ordinaryPressedPlayerRevision&&ActiveSkillEnvelope.TargetFor(current,pressed,pressedPractice)?.Revision==_ordinaryPressedTargetRevision&&current.Saved&&current.PendingCastId.Length==0&&_pendingActiveSkill is null&&_pendingNoviceHunting is null)
        {
            if((pressed is not null||pressedPractice is not null)&&wasSelected&&_ordinaryPracticeSkillSelection==pressedPractice&&_ordinaryRabbitSelection==pressed)
            {
                // NEW temporary rule: only a separate later gesture invokes basic attack.
                AttackNoviceHuntingTarget(pressed?.LocalId??pressedPractice!.LocalId);
            }
            else
            {
                long render=++_ordinaryTargetSelectionRender,clearRender=_ordinaryTargetClearRender;
                var view=_adventure;var movement=_adventureMovement;var actor=_cachedBusinessState;
                var connection=_connection;long connectionGeneration=_connectionGeneration,authentication=_authenticationGeneration;
                uint character=_selected;var expectedRabbit=_ordinaryRabbitSelection;var expectedPractice=_ordinaryPracticeSkillSelection;
                var expectedBasic=_practiceBasicSelection;bool expectedSelected=_ordinaryTargetSelected;
                var expectedActivePending=_pendingActiveSkill;var expectedHuntingPending=_pendingNoviceHunting;
                bool CurrentSelection()=>ReferenceEquals(expectedActivePending,_pendingActiveSkill)&&ReferenceEquals(expectedHuntingPending,_pendingNoviceHunting)&&
                    render==_ordinaryTargetSelectionRender&&clearRender==_ordinaryTargetClearRender&&epoch==_activeSkillEpoch&&ReferenceEquals(current,_activeSkillState)&&
                    ReferenceEquals(view,_adventure)&&ReferenceEquals(movement,_adventureMovement)&&ReferenceEquals(actor,_cachedBusinessState)&&
                    ReferenceEquals(connection,_connection)&&connectionGeneration==_connectionGeneration&&authentication==_authenticationGeneration&&
                    character==_selected&&OrdinaryCombatOwner&&OrdinaryActiveSkillCurrent(current)&&!_ui.ModalOpen&&!_ui.TextFocused&&
                    expectedRabbit==_ordinaryRabbitSelection&&expectedPractice==_ordinaryPracticeSkillSelection&&
                    ReferenceEquals(expectedBasic,_practiceBasicSelection)&&expectedSelected==_ordinaryTargetSelected;
                if(!view.PrepareActiveSkill(current,pressed,pressedPractice)||!CurrentSelection())
                {GetViewport().SetInputAsHandled();return true;}
                // Retire local basic selection before its UI callback, then require the new exact selection context.
                _practiceBasicSelection=null;expectedBasic=null;
                _ui.ObserveOrdinaryRabbitMinimapSelection(null);
                if(!CurrentSelection()){GetViewport().SetInputAsHandled();return true;}
                _ordinaryRabbitSelection=pressed;_ordinaryPracticeSkillSelection=pressedPractice;_ordinaryTargetSelected=true;_activeSkillReceipts.Clear();
                expectedRabbit=pressed;expectedPractice=pressedPractice;expectedSelected=true;
                view.SyncActiveSkillSnapshot(current,true);
                if(!CurrentSelection()){GetViewport().SetInputAsHandled();return true;}
                RefreshOrdinaryCombatCast();
                if(!CurrentSelection()){GetViewport().SetInputAsHandled();return true;}
                _ui.SetAdventureNotice(pressedPractice is not null?"已选中技能练功兔（NEW） · 键1/2施放已有武功，4选择下一只；再次单独点击普通攻击；0解除目标":pressed is null?"已选中练习目标 · 点击原技能栏武功施放；0解除目标":"已选中小白兔 · 点击原技能栏武功施放；再次单独点击小白兔普通攻击；0解除目标");
            }
        }
        GetViewport().SetInputAsHandled();return true;
    }
    private bool OrdinaryCombatActionMatches(ActionResult r)=>_pendingOrdinaryCombat is {} p&&r.RequestId==p.Id&&r.RequestOpcode==p.Opcode&&OrdinaryCombatPendingCurrent(p);
    private void OrdinaryCombatActionFailure(ActionResult r)
    {
        if(!IsOrdinaryCombatRequest(r.RequestOpcode)||!OrdinaryCombatActionMatches(r))return;
        _pendingOrdinaryCombat=null;_ordinary36PaymentFence=null;_ordinaryCombatFresh=false;_ui.ObserveOrdinaryCombat(null);RefreshOrdinaryCombatLesson(OrdinaryCombatNotice(r.Error));
    }
    private static string OrdinaryCombatNotice(string code)=>code switch
    {
        "ordinary35_player_level_required"=>"罗汉拳2级要求角色15级；已有NEW练功经验来源，实际资格由服务器判断",
        "ordinary36_player_level_required"=>"迦叶腿2级要求角色18级；实际资格由服务器判断",
        "ordinary36_experience_required"=>"需要2000经验，不足时不会升级或赠予经验",
        "ordinary36_cash_required"=>"需要1000现金，不足时不会扣款或升级",
        "ordinary36_paid35_owner_required" or "ordinary36_two_lessons_required"=>"NEW进阶教学：先完成两课并保存罗汉拳2级",
        "ordinary36_already_upgraded"=>"迦叶腿2级已保存，此有限进阶只可完成一次",
        "ordinary35_experience_required"=>"需要1500经验，不足时不会升级或赠予经验",
        "ordinary35_cash_required"=>"需要750现金，不足时不会扣款或升级",
        "ordinary35_two_lessons_required"=>"NEW教学顺序：先完成罗汉拳与迦叶腿两课",
        "ordinary35_already_upgraded"=>"罗汉拳2级已保存，此有限教学只可完成一次",
        "ordinary_combat_male1_only" or "ordinary_combat_body_unavailable"=>"当前仅男性体型1的原动作已接通；其他体型尚未开放",
        "ordinary_combat_prerequisite" or "ordinary_combat_training_required" or "ordinary_combat_complete273_first"=>"请先完成武师的基础训练任务",
        "ordinary_combat_first_lesson_required" or "ordinary_combat_second_prerequisite"=>"请先完成基础训练并学习罗汉拳1级",
        "ordinary_combat_not_enabled"=>"普通罗汉拳教学尚未开放",
        "ordinary_combat_out_of_range" or "ordinary_combat_teacher_out_of_range"=>"请点击地面走近武师，再交谈学习",
        "" or "ok"=>"NEW本地教学：免费学习罗汉拳1级，不加入门派",
        _=>"教学状态："+code
    };
}
